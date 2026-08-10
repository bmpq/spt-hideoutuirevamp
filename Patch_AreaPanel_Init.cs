using EFT.Hideout;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine.UI;

namespace tarkin.huir
{
    internal class Patch_AreaPanel_Init : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AreaPanel), nameof(AreaPanel.Init));
        }

        [PatchPostfix]
        private static void PatchPostfix(AreaPanel __instance)
        {
            if (__instance.gameObject.TryGetComponent<HorizontalLayoutGroup>(out var group))
                group.childForceExpandWidth = false;
        }
    }
}