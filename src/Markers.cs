using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using UnityEngine;
using CU = Il2CppTellersDuty.Runtime.UI;
using Il2CppTellersDuty.Runtime.Core;
using HighlightList = Il2CppSystem.Collections.Generic.List<UnityEngine.GameObject>;

namespace TellerAssistant
{
    // Read the game's invalid-field targets without changing their original active state.
    // Store only screen-space positions for the current frame group.
    internal static class Markers
    {
        internal static readonly List<(Vector2 point,string label)> Positions = new();
        internal static void Collect(GameObject obj, string label)
        {
            try
            {
                if(obj==null || Positions.Count>=24) return;
                var rect=obj.transform.TryCast<RectTransform>();
                var canvas=obj.GetComponentInParent(Il2CppType.Of<Canvas>(),true)?.TryCast<Canvas>();
                if(rect==null || canvas==null || !canvas.isActiveAndEnabled) return;
                var root=canvas.rootCanvas;
                var cam=root.renderMode==RenderMode.ScreenSpaceOverlay? null:root.worldCamera;
                var pos=rect.TransformPoint(rect.rect.center);
                if(cam==null && root.renderMode!=RenderMode.ScreenSpaceOverlay) return;
                var xy=RectTransformUtility.WorldToScreenPoint(cam,pos);
                if(xy.x<0 || xy.x>Screen.width || xy.y<0 || xy.y>Screen.height) return;
                Positions.Add((new Vector2(xy.x, Screen.height-xy.y),label));
            }
            catch(Exception ex) {Assistant.Warn("marker",ex);}
        }
        internal static void Documents(Desk desk)
        {
            if(desk.rules==null || desk.game.currentGameState!=GameManager.GameState.TransactionUI ||
               (desk.normal!=null && desk.normal.useIgnoredValidators)) return;
            try
            {
                var mgr=CU.UIManager.Instance;
                if(mgr==null || mgr.topUIStack==null) return;
                var ui=mgr.topUIStack;
                if(!ui.IsShowing || !ui.gameObject.activeInHierarchy) return;
                HighlightList targets=null;
                var slip=ui.TryCast<CU.SlipUI>();
                if(slip!=null && slip.currentSlipDocument!=null && slip.currentSlipDocument.Pointer==desk.slip.Pointer)
                    targets=slip.GetInvalidFieldHighlights(desk.rules);
                else if(ui.TryCast<CU.IdCardUI>() is CU.IdCardUI id && id.currentIdCardDocument!=null &&
                        desk.PresentedCard?.Pointer==id.currentIdCardDocument.Pointer)
                    targets=id.GetInvalidFieldHighlights(desk.rules);
                else if(ui.TryCast<CU.SavingBookUI>() is CU.SavingBookUI book && desk.RequiresBook && book.currentSavingBook!=null &&
                        desk.PresentedBook?.Pointer==book.currentSavingBook.Pointer)
                    targets=book.GetInvalidFieldHighlights(desk.rules);
                else if(ui.TryCast<CU.ClearanceLetterUI>() is CU.ClearanceLetterUI clearance)
                    targets=clearance.GetInvalidFieldHighlights(desk.rules);
                else if(ui.TryCast<CU.OwnershipLetterUI>() is CU.OwnershipLetterUI owner)
                    targets=owner.GetInvalidFieldHighlights(desk.rules);
                if(targets==null) return;
                for(int i=0;i<targets.Count;i++) Collect(targets[i],"!");
            }
            catch(Exception e){Assistant.Warn("paper",e);}
        }
    }
}
