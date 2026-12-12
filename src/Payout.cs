using static TellerAssistant.HudLanguage;
using System;
using Il2CppInterop.Runtime;
using Il2CppTellersDuty.Runtime.Core;
using CU = Il2CppTellersDuty.Runtime.UI;

namespace TellerAssistant
{
    // Never retain a Unity object between frames. A request is good for one
    // specific transaction, document, amount and cash tray only.
    internal readonly record struct PayoutKey(IntPtr Manager, IntPtr Graph, IntPtr Node,
        IntPtr Customer, IntPtr Document, IntPtr Cash, int Kind, int Target, int Total);

    internal sealed class Payout
    {
        PayoutKey key;
        IntPtr paper;
        double deadline,closingUntil;
        internal bool Pending { get; private set; }
        internal void Cancel() { Pending=false; key=default; paper=IntPtr.Zero; deadline=closingUntil=0; }

        internal static CU.BaseUI VisibleForm(Desk d)
        {
            if(d.game.currentGameState!=GameManager.GameState.TransactionUI) return null;
            var mgr=CU.UIManager.Instance;
            var top=mgr==null ? null : mgr.topUIStack;
            if(top==null || !top.IsShowing || !top.gameObject.activeInHierarchy) return null;
            return top;
        }

        static bool SamePaper(Desk d,CU.SlipUI ui)
        {
            var item=d.tx.CurrentSlip;
            if(d.slip==null || item==null || !item.IsSlipShowed || item.IsStampShowing ||
                ui==null || !ui.IsShowing || ui.isStampCurrentlyActive || ui.currentSlipDocument==null ||
                ui.currentSlipDocument.Pointer!=d.slip.Pointer) return false;
            if(d.pawn!=null)
            {
                var pawnUI=ui.TryCast<Il2Cpp.PawnShopSlipUI>();
                return pawnUI!=null && pawnUI.slipInteractable==item;
            }
            var bankUI=ui.TryCast<CU.BasicSlipUI>();
            return bankUI!=null && bankUI.slipInteractable==item &&
                bankUI.currentSlipType==Il2CppTellersDuty.Runtime.Core.Transaction.Documents.Sliptype.Withdrawal;
        }

        // Called once on a keypress, then on every frame until the same slip closes.
        // Any interruption consumes the request. A preview never enters this method.
        internal string Step(Desk d, bool pressed, double now, CU.BaseUI top)
        {
            string wait=T("收起本单后配钞，再按 F3 取消", "Close this form to count out cash. F3 cancels.");
            string stopped=T("已取消配钞，请重新按 F3", "Canceled. Press F3 to retry.");
            if(!pressed && !Pending) return null;
            if(d==null) { Cancel(); return stopped; }
            var state=d.game.currentGameState;
            var item=d.tx.CurrentSlip;
            var ui=top==null ? null : top.TryCast<CU.SlipUI>();
            if(Pending)
            {
                if(pressed || now>=deadline || d.Payment!=key ||
                    (item!=null && (item.Pointer!=paper || item.IsStampShowing)) ||
                    (closingUntil!=0 && now>=closingUntil))
                {
                    Cancel(); return stopped;
                }
                if(state==GameManager.GameState.TransactionUI && top!=null)
                {
                    if(closingUntil==0 && SamePaper(d,ui)) return wait;
                    Cancel(); return stopped;
                }
                if(state!=GameManager.GameState.Transaction && state!=GameManager.GameState.TransactionUI)
                {
                    Cancel(); return stopped;
                }
                // UI, paper and cash controls may finish closing on different frames.
                // Allow a short transition only. Never continue behind another form.
                if(state==GameManager.GameState.TransactionUI || (item!=null && item.IsSlipShowed) || !d.DrawerReady())
                {
                    if(closingUntil==0) closingUntil=now+0.6;
                    return T("正在等钱柜就绪，再按 F3 取消", "Waiting for the drawer. F3 cancels.");
                }
                Cancel();
                return d.Suggest(true);
            }
            if(!d.PaysCash || d.cash==null || d.total<0 || d.target<=d.total ||
               state!=GameManager.GameState.TransactionUI) return d.Suggest(true);
            if(!SamePaper(d,ui)) return T("请收起单据和印章，回到柜台按 F3", "Put away the form and stamp. Press F3 at the counter.");
            key=d.Payment; paper=item.Pointer; deadline=now+10; Pending=true;
            return wait;
        }
    }
}
