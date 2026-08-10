using EFT.Hideout;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine;

namespace tarkin.huir
{
    internal class Patch_AreaIcon_Show : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AreaIcon), nameof(AreaIcon.Show));
        }

        [PatchPostfix]
        private static void PatchPostfix(AreaIcon __instance)
        {
            if (__instance.BackgroundImage != null)
                __instance.BackgroundImage.raycastPadding = new Vector4(0, 20, 0, 20);
        }
    }
}