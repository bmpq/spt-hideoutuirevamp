using EFT.Hideout;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.hideoutuirevamp
{
    [HarmonyPatch(typeof(AreaPanel), nameof(AreaPanel.Show))]
    internal static class Patch_AreaPanel_Show
    {
        [HarmonyPostfix]
        private static void PatchPostfix(AreaPanel __instance)
        {
            if (__instance.gameObject.TryGetComponent<HorizontalLayoutGroup>(out var group))
                group.childForceExpandWidth = false;

            __instance.AreaIconCreated.BackgroundImage.raycastPadding = new Vector4(0, 20, 0, 20);
        }
    }

    [HarmonyPatch(typeof(AreasPanel), nameof(AreasPanel.DoScroll))]
    internal static class Patch_AreasPanel_DoScroll
    {
        [HarmonyPrefix]
        private static bool PatchPrefix(AreasPanel __instance)
        {
            return false;
        }
    }
}
