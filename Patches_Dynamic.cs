using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.hideoutuirevamp
{
    internal class Patch_AreaPanel_Show : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(AreaPanel), nameof(AreaPanel.Show));

        [PatchPostfix]
        private static void PatchPostfix(AreaPanel __instance)
        {
            // make rows have the same width
            if (__instance.gameObject.TryGetComponent<HorizontalLayoutGroup>(out var group))
                group.childForceExpandWidth = false;

            // fix cursor overlap when stacked in a row
            var background = __instance.AreaIconCreated?.BackgroundImage;
            if (background != null)
            {
                background.raycastPadding = new Vector4(0, 20, 0, 20);
            }
        }
    }

    internal class Patch_AreasPanel_DoScroll : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(AreasPanel), nameof(AreasPanel.DoScroll));

        [PatchPrefix]
        private static bool PatchPrefix(AreasPanel __instance)
        {
            // prevent DOTween carousel scrolling animation logic when selecting a module
            return false;
        }
    }
}
