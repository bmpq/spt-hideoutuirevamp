using EFT.Hideout;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.hideoutuirevamp
{
    /// <summary>
    /// Modify the main module window, because the module list is now on the left and bottom of the screen looks empty
    /// </summary>
    internal class Patch_AreaScreenSubstrate_Awake : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AreaScreenSubstrate), nameof(AreaScreenSubstrate.Awake));
        }

        [PatchPostfix]
        private static void PatchPostfix(AreaScreenSubstrate __instance)
        {
            // move lower, make taller
            __instance.RectTransform.anchoredPosition = new Vector2(__instance.RectTransform.anchoredPosition.x, 60f);
            __instance._maxHeight = 890f;

            // header smaller
            if (__instance._areaPanel != null)
            {
                __instance._areaPanel.transform.parent.GetComponent<LayoutElement>().preferredHeight = 37f;
                __instance._areaPanel.RectTransform.anchorMin = new Vector2(0, 0.5f);
                __instance._areaPanel.RectTransform.anchorMax = new Vector2(0, 0.5f);
                __instance._areaPanel.RectTransform.anchoredPosition = new Vector2(15f, 0);

                __instance._areaPanel.AreaName.fontSize = 18f;
                __instance._areaPanel.AreaName.fontStyle = TMPro.FontStyles.Bold;
            }

            // move substrate border below module icon
            __instance.RectTransform.Find("Border").SetSiblingIndex(1);
        }
    }
}