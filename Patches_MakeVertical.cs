using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using EFT.Hideout;
using TMPro;

namespace tarkin.hideoutuirevamp
{
    internal class Patch_HideoutScreenRear_ShowAsync : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(HideoutScreenRear), nameof(HideoutScreenRear.ShowAsync));

        [PatchPostfix]
        private static void PatchPostfix(HideoutScreenRear __instance)
        {
            // hide hideout logo

            if (__instance._hideoutText == null) return;
            if (__instance._hideoutText.transform.parent == null) return;

            __instance._hideoutText.transform.parent.gameObject.SetActive(false);
        }
    }

    internal class Patch_AreaIcon_Show : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(AreaIcon), nameof(AreaIcon.Show));

        [PatchPostfix]
        private static void PatchPostfix(AreaIcon __instance)
        {
            // fix cursor overlap when stacked in a row
            if (__instance.BackgroundImage != null)
                __instance.BackgroundImage.raycastPadding = new Vector4(0, 20, 0, 20);
        }
    }

    internal class Patch_AreaPanel_Init : ModulePatch
    {
        protected override MethodBase GetTargetMethod() => 
            AccessTools.Method(typeof(AreaPanel), nameof(AreaPanel.Init));
        
        [PatchPostfix]
        private static void PatchPostfix(AreaPanel __instance)
        {
            // make rows have the same width
            if (__instance.gameObject.TryGetComponent<HorizontalLayoutGroup>(out var group))
                group.childForceExpandWidth = false;
        }
    }

    internal class Patch_AreasPanel_DoScroll : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(AreasPanel), nameof(AreasPanel.DoScroll));

        [PatchPrefix]
        private static bool PatchPrefix(AreasPanel __instance)
        {
            // prevent DOTween scrolling animation logic when selecting a module
            return false;
        }
    }
}
