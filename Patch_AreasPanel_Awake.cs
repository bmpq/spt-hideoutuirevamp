using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using Comfort.Common;
using EFT.Hideout;
using EFT.UI;

namespace tarkin.hideoutuirevamp
{
    /// <summary>
    /// Make the module list vertical, entry point for tabs logic state
    /// </summary>
    internal class Patch_AreasPanel_Awake : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AreasPanel), nameof(AreasPanel.Awake));
        }

        private static void MakeVertical(AreasPanel areasPanel)
        {
            RectTransform rect = areasPanel.RectTransform;
            rect.pivot = new Vector2(0, 0);
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0, 1);
            rect.anchoredPosition = Vector2.zero;
            rect.offsetMin = new Vector2(10, 30f);
            rect.offsetMax = new Vector2(360f, -50f);

            areasPanel._scrollView.vertical = true;
            areasPanel._scrollView.horizontal = false;
            areasPanel._scrollView.movementType = ScrollRect.MovementType.Clamped;
            areasPanel._scrollView.scrollSensitivity = 50;

            areasPanel._scrollView.viewport.anchorMin = new Vector2(0, 0);
            areasPanel._scrollView.viewport.anchorMax = new Vector2(1, 1);
            areasPanel._scrollView.viewport.offsetMin = new Vector2(0, 0);
            areasPanel._scrollView.viewport.offsetMax = new Vector2(0, 0);

            areasPanel._scrollView.content.pivot = new Vector2(0, 1);
            Component.DestroyImmediate(areasPanel._scrollView.content.GetComponent<HorizontalLayoutGroup>());
            var vertical = areasPanel._scrollView.content.gameObject.AddComponent<VerticalLayoutGroup>();
            vertical.spacing = 3;
            vertical.padding = new RectOffset(20, 10, 15, 10);
        }

        [PatchPostfix]
        private static void PatchPostfix(AreasPanel __instance)
        {
            try
            {
                Tab tabPrefab = Singleton<CommonUI>.Instance.InventoryScreen._tabDictionary[EInventoryTab.Overall];

                MakeVertical(__instance);

                __instance._leftButton.gameObject.SetActive(false);
                __instance._rightButton.gameObject.SetActive(false);

                var controller = __instance.gameObject.AddComponent<AreasPanelTabsController>();
                controller.Construct(__instance, tabPrefab);
            }
            catch (Exception e) { Plugin.Logger.LogError(e); }
        }
    }
}
