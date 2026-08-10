using EFT.Hideout;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.hideoutuirevamp
{
    internal class Patch_HideoutScreenOverlay_Awake : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutScreenOverlay), nameof(HideoutScreenOverlay.Awake));
        }

        [PatchPostfix]
        private static void PatchPostfix(HideoutScreenOverlay __instance)
        {
            const float startX = 380f;
            const float startY = 40f;
            const float spacing = 75f;

            var buttons = new[]
            {
                __instance._nightVisionButton,
                __instance._changeLightButton,
                __instance._customizationButton,
                __instance._generatorButton
            };

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].RectTransform.anchorMin = Vector2.zero;
                buttons[i].RectTransform.anchorMax = Vector2.zero;
                buttons[i].RectTransform.pivot = Vector2.zero;

                buttons[i].RectTransform.anchoredPosition = new Vector2(startX + (spacing * i), startY);

                buttons[i].GetComponent<Image>().raycastPadding = new Vector4(20, 20, 20, 20);
            }
        }
    }
}
