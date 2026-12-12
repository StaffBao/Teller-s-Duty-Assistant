using static TellerAssistant.HudLanguage;
using System;
using System.Linq;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppTellersDuty.Runtime.Core;
using Il2CppTellersDuty.Runtime.Interactable;
using Il2CppTellersDuty.Runtime.Core.Transaction.Documents;
using Il2CppInterop.Runtime;
using UnityEngine;
using UObj = UnityEngine.Object;
using Doc = Il2CppTellersDuty.Runtime.Core.Transaction.Documents;
using CU = Il2CppTellersDuty.Runtime.UI;
using Strings = Il2CppSystem.Collections.Generic.List<string>;
using Items = Il2CppSystem.Collections.Generic.List<Il2Cpp.IValidatable>;

namespace TellerAssistant
{
    // Lifetime is a single observation on Unity's main thread. No transaction or customer
    // references are retained between frames. Never call a node's Accept/Reject methods.
    internal sealed class Desk
    {
        internal GameManager game;
        internal TransactionManager tx;
        internal BasicTransaction normal;
        internal PawnshopTransaction pawn;
        internal RequestMoneyStateNode request;
        CashDrawer requestDrawer;
        internal Doc.Slip slip;
        internal Cash cash;
        internal ValidationRulesSO rules;
        internal int total, target;
        internal bool withdrawal;
        IntPtr customer,graphId,nodeId;
        internal bool PaysCash => request!=null || pawn!=null || withdrawal;
        internal (long slip, int kind, long customer) Key =>
            ((request!=null ? nodeId : slip.Pointer).ToInt64(), request!=null ? 3 : pawn!=null ? 2 : withdrawal ? 0 : 1, customer.ToInt64());
        internal PayoutKey Payment => new PayoutKey(tx.Pointer,graphId,nodeId,customer,slip?.Pointer ?? IntPtr.Zero,
            cash==null ? IntPtr.Zero : cash.Pointer,Key.kind,target,total);
        internal string Head => request!=null ? T("剧情付款   ·   目标 ", "Story payment   ·   Target ") + target :
            (pawn!=null ? T("典当", "Pawn") : withdrawal ? T("取款", "Withdrawal") : T("存款", "Deposit")) + T("   ·   单据 ", "   ·   Slip ") + target;
        internal string CashText => cash == null ? T("等待柜台现金", "Waiting for cash on the counter") : (total==target ? "+ " : "! ")+total+"    "+Change.Delta(total,target,English).Substring(2);
        internal static Desk Read() => From(GameManager.Instance);
        // Log decisions only on F3, never customer data, account or cash amounts.
        internal static void LogF3(Desk desk,string result)
        {
            try
            {
                var g=desk?.game ?? GameManager.Instance;
                var t=g==null ? null : g.transactionManager;
                var graph=t==null || t.cutsceneManager==null ? null : t.CurrentTransactionGraph;
                var node=graph==null ? null : graph.current;
                string reason=result.StartsWith("+") ? "ready" :
                    System.Text.RegularExpressions.Regex.Replace(result,"[0-9]+","#");
                MelonLoader.MelonLogger.Msg($"F3 | state={g?.currentGameState} node={node?.GetIl2CppType()?.Name} " +
                    $"type={desk?.slip?.SlipType} customer={t!=null && t.CurrentCustomer!=null} " +
                    $"withdrawalFlag={t!=null && t.IsWithdrawalTransaction} | {reason}");
            }
            catch(Exception ex) { Assistant.Warn("F3 status",ex); }
        }
        internal static Desk From(GameManager g)
        {
            if (g==null || (g.currentGameState!=GameManager.GameState.Transaction &&
                g.currentGameState!=GameManager.GameState.TransactionUI)) return null;
            var t = g.transactionManager;
            if (t==null || t.cutsceneManager==null) return null;
            var graph = t.CurrentTransactionGraph;
            if (graph==null || graph.current==null) return null;
            var node=graph.current;
            var b=node.TryCast<BasicTransaction>();
            var p=b==null ? node.TryCast<PawnshopTransaction>() : null;
            // A scripted visitor can be represented by the graph alone. Keep a
            // null customer as part of the identity and never reuse the prior one.
            var who=t.CurrentCustomer;
            var d=new Desk {game=g,tx=t,customer=who==null ? IntPtr.Zero : who.Pointer,
                graphId=graph.Pointer,nodeId=node.Pointer,normal=b,pawn=p};
            if (b==null && p==null)
            {
                var req=node.TryCast<RequestMoneyStateNode>();
                if(req==null || req.targetMoneyAmount<=0) return null;
                d.request=req; d.requestDrawer=req.cashDrawer;
                d.target=req.targetMoneyAmount; d.cash=req.cash;
                d.total=d.cash==null ? 0 : d.cash.GetAmount();
                return d;
            }
            Doc.Slip s = b!=null ? b.slipDocument : p.slipDocument;
            if (s==null || s.Amount<=0 || (p==null && s.SlipType!=Sliptype.Withdrawal && s.SlipType!=Sliptype.Deposit)) return null;
            d.cash=b!=null ? b.cash : p.cash;
            d.total=d.cash==null ? 0 : d.cash.GetAmount();
            d.slip=s; d.target=s.Amount;
            d.withdrawal=p==null && s.SlipType==Sliptype.Withdrawal;
            var dm = g.dayManager;
            d.rules=dm==null ? null : dm.CurrentValidationRules;
            return d;
        }

        internal static T One<T>() where T : Component =>
            UObj.FindFirstObjectByType(Il2CppType.Of<T>(), FindObjectsInactive.Include)?.TryCast<T>();

        bool CanAdd(CashPile pile,int value) =>
            pile!=null && pile.CashAmount==value && pile.cash!=null && pile.cash.Pointer==cash.Pointer &&
            !pile.addDisabled && pile.isActiveAndEnabled && pile.IsActive() &&
            (pile.Button==null || pile.Button.IsInteractable());

        Dictionary<int,CashPile> Drawer(bool usableOnly)
        {
            var result=new Dictionary<int,CashPile>();
            void AddPiles(CashDrawer drawer)
            {
                if (drawer==null || drawer.cashPiles==null) return;
                foreach (var pile in drawer.cashPiles)
                    if (pile!=null && pile.CashAmount>0 && pile.cash!=null && pile.cash.Pointer==cash.Pointer &&
                        (!usableOnly || CanAdd(pile,pile.CashAmount)))
                        result[pile.CashAmount]=pile;
            }
            if(request!=null) AddPiles(requestDrawer);
            else foreach(var obj in UObj.FindObjectsByType(Il2CppType.Of<CashDrawer>(),FindObjectsInactive.Include,FindObjectsSortMode.None))
                AddPiles(obj?.TryCast<CashDrawer>());
            return result;
        }

        // Re-check the live node before each AddAmount. A callback can close the
        // desk, change the slip, or move to another customer between two notes.
        bool AtCounter()
        {
            if(game==null || game.currentGameState!=GameManager.GameState.Transaction || tx==null ||
                game.transactionManager!=tx || tx.cutsceneManager==null) return false;
            var who=tx.CurrentCustomer;
            if((who==null ? IntPtr.Zero : who.Pointer)!=customer) return false;
            var graph=tx.CurrentTransactionGraph;
            if(graph==null || graph.Pointer!=graphId || graph.current==null || graph.current.Pointer!=nodeId) return false;
            if(cash==null || !cash.isActiveAndEnabled) return false;
            var paper=tx.CurrentSlip;
            if(paper!=null && (paper.IsSlipShowed || paper.IsStampShowing)) return false;
            if(request!=null)
                return request.Pointer==nodeId && request.targetMoneyAmount==target && request.cash==cash &&
                    requestDrawer!=null && request.cashDrawer==requestDrawer;
            Doc.Slip live;
            Cash tray;
            if(pawn!=null)
            {
                if(nodeId!=pawn.Pointer) return false;
                live=pawn.slipDocument;
                tray=pawn.cash;
            }
            else
            {
                if(normal==null || nodeId!=normal.Pointer) return false;
                live=normal.slipDocument;
                // Scripted BasicTransaction nodes may not initialise the manager's
                // bank flag. The current document must explicitly say Withdrawal.
                if(live==null || live.SlipType!=Sliptype.Withdrawal) return false;
                tray=normal.cash;
            }
            return live!=null && live.Pointer==slip.Pointer && live.Amount==target &&
                tray!=null && tray.Pointer==cash.Pointer;
        }

        internal bool DrawerReady() => AtCounter() && Drawer(true).Count!=0;

        // A deliberate F3 keypress is the only route that can add notes. No SetAmount,
        // no editing balances, no deposit changes, no automatic reversal or transaction.
        internal string Suggest(bool fill)
        {
            if (!PaysCash) return fill ? T("存款不改动桌面现金", "Deposit. Cash left untouched.") : "";
            if (cash==null || total<0 || target<=0) return T("等待钱柜", "Waiting for the cash drawer");
            if (target==total) return T("+ 已配齐", "+ Payout ready");
            if (target<total) return (English ? $"Take back {total-target} first" : $"请先收回 {total-target}");
            if(fill && !AtCounter()) return T("柜台未就绪，请收起单据后再按 F3", "Close the form, then press F3 at the counter.");
            var drawer=Drawer(fill);
            if(drawer.Count==0) return fill ? T("请打开当前钱柜后再按 F3", "Open the drawer and press F3 again.") : T("未找到当前钱柜", "Cash drawer unavailable");
            var plan=Change.Plan(target-total, drawer.Keys);
            if(plan==null) return T("现有面额无法配齐", "No exact combination available.");
            var preview=Change.Describe(plan);
            if(!fill) return preview;
            if (plan.Length>100 || plan.Any(v=>!CanAdd(drawer[v],v)))
                return T("钱柜未开放或张数过多，请手动配钞", "Drawer closed or too many notes. Count out cash by hand.");
            int expected=total;
            foreach(int value in plan)
            {
                var pile=drawer[value];
                if (!AtCounter() || cash.GetAmount()!=expected || !CanAdd(pile,value))
                    return T("状态改变，已停止加钞", "Transaction changed. Payout stopped.");
                pile.AddAmount();
                expected+=value;
                // Some requests advance the graph synchronously on the last note.
                // Never read a released cash tray or add into the next scene.
                if(request!=null && !AtCounter())
                    return expected==target ? T("剧情已切换，请确认付款结果", "Scene changed. Verify the payout.") : T("剧情状态已改变，已停止加钞", "Scene changed. Payout stopped.");
                total=cash.GetAmount();
                if(total!=expected) return T("钱柜响应异常，已停止加钞", "Unexpected drawer total. Payout stopped.");
            }
            return T("+ 已配齐  ", "+ Payout ready  ")+preview;
        }

        bool Ignored(Validator v)
        {
            if(normal==null || !normal.useIgnoredValidators || normal.ignoredValidators==null) return false;
            var ignored=normal.ignoredValidators;
            for(int i=0;i<ignored.Count;i++) if (ignored[i]!=null && ignored[i].Pointer==v.Pointer) return true;
            return false;
        }

        // Pawn tickets can inherit a deposit slip type. Require the customer's
        // ID on both kinds of pawn node without applying withdrawal book rules.
        internal bool RequiresCard
        {
            get
            {
                if(pawn!=null) return true;
                if(normal==null || !withdrawal) return false;
                if(!normal.useIgnoredValidators || normal.ignoredValidators==null) return true;
                var exemptions=normal.ignoredValidators;
                for(int i=0;i<exemptions.Count;i++)
                {
                    var v=exemptions[i];
                    if(v==null) continue;
                    var check=v.TryCast<IdCardValidator>();
                    if(check!=null && check.sliptype!=Sliptype.Deposit) return false;
                }
                return true;
            }
        }
        // A retained card object alone is not evidence of delivery.
        bool CardDelivered => pawn!=null ? pawn.isBringIdCard : normal!=null && normal.isBringIdCard;
        internal Doc.IdCard PresentedCard => RequiresCard && CardDelivered
            ? (pawn!=null ? pawn.idCard : normal.idCard) : null;
        internal string CardWarning
        {
            get
            {
                if(!RequiresCard) return null;
                string action=pawn!=null ? T("典当","pawn transactions") : T("取款","withdrawals");
                if(!CardDelivered) return English ? "! ID required for "+action : "! "+action+"缺少身份证";
                return PresentedCard==null ? (English ? "! Unreadable ID for "+action+". Check manually." : "! "+action+"身份证未能读取，请复核") : null;
            }
        }
        internal long CardKey => PresentedCard?.Pointer.ToInt64() ??
            (!RequiresCard ? 0L : CardDelivered ? -2L : -1L);

        // The daily list also covers endless mode. Story exemptions apply to
        // specific validators. A book saved on the node is not proof of delivery.
        internal bool RequiresBook
        {
            get
            {
                if(!withdrawal || normal==null || rules==null || rules.ValidatorList==null) return false;
                var list=rules.ValidatorList;
                for(int i=0;i<list.Count;i++)
                {
                    var v=list[i];
                    if(v!=null && v.TryCast<SavingBookValidator>()!=null && !Ignored(v)) return true;
                }
                return false;
            }
        }
        // Deposits can carry an extra or stale book. Only a withdrawal with an
        // active book rule may expose it to checks, highlights and the UI cache.
        internal Doc.SavingBook PresentedBook => RequiresBook && normal.isBringSavingBook
            ? normal.savingBook : null;
        internal string BookWarning => !RequiresBook ? null :
            !normal.isBringSavingBook ? T("! 取款缺少存折", "! Passbook required for withdrawal") :
            normal.savingBook==null ? T("! 取款存折未能读取，请复核", "! Unreadable passbook. Check manually.") : null;
        internal string DocumentWarning
        {
            get
            {
                string id=CardWarning, book=BookWarning;
                return id==null ? book : book==null ? id : id+"\n"+book;
            }
        }
        internal readonly record struct BookState(bool Required,long Document,int Balance,bool Stamp,bool Fake,int Amount);
        internal BookState BookKey
        {
            get
            {
                var book=PresentedBook;
                bool required=RequiresBook;
                long pointer=book?.Pointer.ToInt64() ?? (!required ? 0L : normal.isBringSavingBook ? -2L : -1L);
                return new BookState(required,pointer,book?.Balance ?? 0,book?.HasStamp ?? false,
                    book?.HasFakeStamp ?? false,target);
            }
        }

        static string Name(string first,string last) => ((first??"").Trim()+" "+(last??"").Trim()).Trim();
        static bool Different(string a,string b) => !string.IsNullOrWhiteSpace(a) &&
            !string.IsNullOrWhiteSpace(b) && a.Trim()!=b.Trim();

        // Also usable when native localization or a day's translated warning is unavailable.
        internal IEnumerable<string> BookIssues()
        {
            string missing=BookWarning;
            if(missing!=null) { yield return missing; yield break; }
            var book=PresentedBook;
            if(book==null) yield break;
            if(Different(Name(slip.FirstName,slip.LastName),Name(book.FirstName,book.LastName)))
                yield return T("! 单据与存折姓名不一致", "! Slip and passbook names differ");
            if(Different(slip.CustomerID,book.AccountNumber)) yield return T("! 单据与存折账号不一致", "! Slip and passbook account numbers differ");
            if(book.Balance<target) yield return T("! 存折余额不足", "! Insufficient passbook balance");
            if(!book.HasStamp && !book.HasFakeStamp) yield return T("! 存折缺少印章", "! Missing passbook stamp");
            if(book.HasFakeStamp && Uses<FakeStampValidator>()) yield return T("! 存折印章可疑", "! Suspicious passbook stamp");
        }

        internal bool SkipRule(Validator v)
        {
            if (v==null || Ignored(v)) return true;
            // The native book validator can also emit a warning from the slip.
            // Exclude the rule itself when the book is irrelevant or unavailable.
            if(v.TryCast<SavingBookValidator>()!=null) return PresentedBook==null;
            var check=v.TryCast<IdCardValidator>();
            return check!=null && (PresentedCard==null || (normal!=null && check.sliptype==Sliptype.Deposit));
        }
        bool Uses<T>() where T:Validator
        {
            if(rules==null || rules.ValidatorList==null) return false;
            var list=rules.ValidatorList;
            for(int i=0;i<list.Count;i++)
            {
                var v=list[i];
                if(v!=null && v.TryCast<T>()!=null && !SkipRule(v)) return true;
            }
            return false;
        }

        internal string Inspect()
        {
            if(request!=null) return T("剧情指定金额，无单据可核对", "Story payment. No slip to check.");
            var id=PresentedCard;
            var book=PresentedBook;
            var clear=normal!=null && normal.isBringClearanceLetter ? normal.clearanceLetter : null;
            var own=pawn!=null && pawn.isBringOwnershipLetter ? pawn.ownershipLetterDocument : null;
            var result=new List<string>();
            bool limited=false;
            void Add(string s) { if (!string.IsNullOrWhiteSpace(s) && !result.Contains(s)) result.Add(s); }
            Add(CardWarning);
            foreach(string issue in BookIssues()) Add(issue);
            // Use actual day-specific validators with transient output lists. Do not call
            // BasicTransaction.ValidateDocuments: it writes the game's warningMessages.
            if (rules!=null && rules.ValidatorList!=null && rules.ValidatorList.Count>0)
            {
                try
                {
                    var docs=new Items();
                    void Item(Doc.Document doc) { if(doc!=null) docs.Add(doc.Cast<IValidatable>()); }
                    Item(slip); Item(id); Item(book); Item(clear); Item(own);
                    if(cash!=null) docs.Add(cash.Cast<IValidatable>());
                    var messages=new Strings();
                    // Some validators can report a missing ID from the slip itself.
                    // Omit the actual rule, not just the card in the document list.
                    var list=rules.ValidatorList;
                    bool filtered=false;
                    for (int i=0;i<list.Count && !filtered;i++) filtered=SkipRule(list[i]);
                    if (!filtered)
                        rules.ValidateDocuments(docs,out messages);
                    else
                    {
                        for(int i=0;i<list.Count;i++)
                        {
                            var v=list[i];
                            if (SkipRule(v)) continue;
                            for(int j=0;j<docs.Count;j++) v.Validate(docs[j],ref messages);
                        }
                    }
                    if (messages!=null) for(int i=0;i<messages.Count;i++)
                        if(!string.IsNullOrWhiteSpace(messages[i])) Add(T("! 游戏 · ","! Game · ")+System.Text.RegularExpressions.Regex.Replace(messages[i],"<[^>]*>","").Trim());
                }
                catch(Exception ex) { Assistant.Warn("rules",ex); limited=true; }
            }
            else limited=true;

            // Cross-check visible documents independently, also when localization is unavailable.
            void Compare(string label,string a,string b)
            {
                if(Different(a,b))
                    Add("! "+label+T("不一致", " mismatch"));
            }
            var full=Name(slip.FirstName,slip.LastName);
            if(id!=null)
            {
                string label=pawn!=null ? T("当票与身份证", "Pawn ticket / ID") : T("单据与身份证", "Slip / ID");
                Compare(label+T("姓名", " name"),full,Name(id.FirstName,id.LastName));
                Compare(label+T("号码", " number"),slip.CustomerID,id.CustomerId);
                if(id.HasFakeStamp && Uses<FakeStampValidator>()) Add(T("! 身份证印章可疑", "! Suspicious ID stamp"));
            }
            if(clear!=null && Uses<ClearanceLetterValidator>())
            {
                Compare(T("释放证明姓名", "Release letter name"),full,Name(clear.FirstName,clear.LastName));
                Compare(T("释放证明号码", "Release letter ID number"),slip.CustomerID,clear.CustomerId);
                if(clear.HasFakeStamp && Uses<FakeStampValidator>()) Add(T("! 释放证明印章可疑", "! Suspicious release letter stamp"));
            }
            if(own!=null)
            {
                Compare(T("物权证明姓名", "Ownership certificate name"),full,Name(own.OwnerFirstName,own.OwnerLastName));
                Compare(T("物权证明号码", "Ownership certificate ID number"),slip.CustomerID,own.OwnerId);
                Compare(T("典当品类别", "Pawn item category"),pawn.itemCategory,own.ItemCategory);
                if(own.HasFakeStamp && Uses<FakeStampValidator>()) Add(T("! 物权证明印章可疑", "! Suspicious ownership stamp"));
            }
            var cust=tx.CurrentCustomer;
            if (cust!=null && Uses<SlipValidator>())
            {
                Compare(T("顾客与单据姓名", "Customer / slip name"),full,Name(cust.firstName,cust.lastName));
                Compare(T("顾客与单据号码", "Customer / slip ID number"),slip.CustomerID,cust.id);
            }
            try
            {
                var dm=game.dayManager;
                UDateTime today=dm==null ? null : GameManager.IsEndlessMode ? dm.GameDataEndless?.currentDate : dm.GameData?.currentDate;
                long Date(UDateTime d) => d==null ? 0 : d.dateTime.Ticks/864000000000L;
                long now=Date(today);
                if(now>0 && Date(slip.SlipDate)>0 && Date(slip.SlipDate)!=now && Uses<SlipValidator>()) Add(T("! 单据日期与今天不符", "! Slip date is not today's date"));
                if(id!=null && cust!=null && Uses<IdCardValidator>() && !cust.isExpDateLifetime && Date(id.ExpirationDate)>0 && Date(id.ExpirationDate)<now)
                    Add(T("! 身份证已过期", "! ID expired"));
            }
            catch(Exception ex) { Assistant.Warn("date",ex); limited=true; }
            if(limited) Add(T("部分规则未读取，请复核当日要求", "Some rules unavailable. Check today’s requirements."));
            if(result.Count==0) Add(T("+ 已检查项未发现差异", "+ No discrepancies found in checks run"));
            if(pawn!=null && id!=null) Add(T("典当需身份证，已出示", "Pawn · Required ID presented"));
            if(RequiresBook && book!=null) Add(T("取款需存折，已出示", "Withdrawal · Passbook presented"));
            return string.Join("\n",result);
        }

        internal string VerifyNotes(bool requested)
        {
            if(PaysCash) return requested ? T("请在收款时打开手动点钞", "Open manual counting when receiving cash.") : "";
            if(!requested && !Uses<FakeMoneyValidator>()) return "";
            var ui=One<ManualCountUI>();
            if(ui==null || !ui.IsShowing || ui.moneyDenominations==null || ui.moneyDenominations.Count==0)
                return T("打开手动点钞后逐张检查", "Open manual counting to check each note.");
            var bills=ui.moneyDenominations;
            int count=0,checkedCount=0,sum=0;
            var bad=new List<string>();
            for(int i=0;i<bills.Count;i++)
            {
                var go=bills[i];
                if(go==null || !go.activeInHierarchy) continue;
                count++;
                var info=go.GetComponentInChildren(Il2CppType.Of<MoneyCash>(),true)?.TryCast<MoneyCash>();
                var fake=go.GetComponentInChildren(Il2CppType.Of<MoneyFaker>(),true)?.TryCast<MoneyFaker>();
                if(info!=null) sum+=info.DenominationValue;
                if(fake==null) continue;
                checkedCount++;
                if(fake.isFakeMoney)
                {
                    bad.Add((English ? "Note #"+(i+1) : "第"+(i+1)+"张")+(info!=null?" ("+info.DenominationValue+")":""));
                    Markers.Collect(go,T("假", "!"));
                }
            }
            if(bad.Count>0) return (English ? "! Suspect notes: "+bad.Count : "! 疑似假钞 "+bad.Count+" 张")+"\n! "+string.Join(T("、",", "),bad);
            if(count==0 || checkedCount!=count || sum!=total) return English ? $"Checked {checkedCount}/{count} notes. Review needed." : $"已核验 {checkedCount}/{count} 张，待复核";
            return English ? $"+ Notes checked: {count}. None flagged." : $"+ {count} 张未见假钞标记";
        }
    }
}
