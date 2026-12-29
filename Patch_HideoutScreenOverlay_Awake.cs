using Comfort.Common;
using EFT.Hideout;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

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
            try
            {
                Tab tabPrefab = FindInventoryTabPrefab();

                ArrangeHideoutControlButtonsHorizontal(__instance);
                MakeLightsControlDiagonal(__instance._changeLightPanel);

                MakeModuleSubstrateTaller(__instance._areaSubstrate);

                AreasPanel carousel = __instance._areasPanel;
                MakeVertical(carousel);

                carousel._leftButton.gameObject.SetActive(false);
                carousel._rightButton.gameObject.SetActive(false);

                if (tabPrefab != null)
                {
                    var controller = carousel.gameObject.AddComponent<AreasPanelTabsController>();
                    controller.Construct(carousel, tabPrefab);
                }
                else
                {
                    Plugin.Logger.LogError("Could not find an inventory tab prefab for hideout category tabs");
                }

                var hideoutIcon = __instance.transform.parent?.Find("HideoutIcon");
                if (hideoutIcon != null)
                {
                    hideoutIcon.gameObject.SetActive(false);
                }

                if (Plugin.AnchorToEdge.Value)
                {
                    RectTransform rear = __instance.transform.parent.RectTransform();
                    rear.anchorMin = new Vector2(0, 0);
                    rear.anchorMax = new Vector2(1, 1);
                    rear.sizeDelta = Vector2.zero;
                }
            }
            catch (Exception e) { Plugin.Logger.LogError(e); }
        }

        private static Tab FindInventoryTabPrefab()
        {
            var inventory = Singleton<CommonUI>.Instance?.InventoryScreen;
            var tabs = inventory?._tabDictionary;
            if (tabs != null && tabs.TryGetValue(EInventoryTab.Overall, out var overallTab) && overallTab != null)
            {
                return overallTab;
            }

            foreach (var tab in Resources.FindObjectsOfTypeAll<Tab>())
            {
                if (tab != null && tab.gameObject != null && tab.gameObject.name.Contains("Overall"))
                {
                    return tab;
                }
            }

            return Resources.FindObjectsOfTypeAll<Tab>().FirstOrDefault();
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

        private static void ArrangeHideoutControlButtonsHorizontal(HideoutScreenOverlay overlay)
        {
            const float startX = 380f;
            const float startY = 40f;
            const float spacing = 75f;

            var buttons = new[]
            {
                overlay._nightVisionButton,
                overlay._changeLightButton,
                overlay._customizationButton,
                overlay._generatorButton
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

        private static void MakeLightsControlDiagonal(ChangeLightPanel changeLightPanel)
        {
            if (changeLightPanel.TryGetComponent<HorizontalLayoutGroup>(out var layout))
            {
                Component.DestroyImmediate(layout);

                changeLightPanel.RectTransform.pivot = Vector2.zero;
                changeLightPanel.RectTransform.anchorMin = Vector2.zero;
                changeLightPanel.RectTransform.anchorMax = Vector2.zero;
                changeLightPanel.RectTransform.anchoredPosition = new Vector2(35f, 60f);

                var staircase = changeLightPanel.gameObject.AddComponent<StaircaseVerticalLayoutGroup>();
                staircase.spacing = -45f;
                staircase.staircaseOffset = 30;
                staircase.childControlWidth = true;
                staircase.childControlHeight = true;
                staircase.childForceExpandWidth = false;
                staircase.childForceExpandHeight = false;
                staircase.reverseArrangement = true;
            }
        }

        /// Modify the main module window, because when the module list is on the left, bottom of the screen looks empty
        private static void MakeModuleSubstrateTaller(AreaScreenSubstrate substrate)
        {
            if (substrate == null)
                return;

            // move lower, make taller
            substrate.RectTransform.anchoredPosition = new Vector2(substrate.RectTransform.anchoredPosition.x, 60f);
            substrate._maxHeight = 890f;

            // header smaller
            if (substrate._areaPanel != null)
            {
                substrate._areaPanel.transform.parent.GetComponent<LayoutElement>().preferredHeight = 37f;
                substrate._areaPanel.RectTransform.anchorMin = new Vector2(0, 0.5f);
                substrate._areaPanel.RectTransform.anchorMax = new Vector2(0, 0.5f);
                substrate._areaPanel.RectTransform.anchoredPosition = new Vector2(15f, 0);

                substrate._areaPanel.AreaName.fontSize = 18f;
                substrate._areaPanel.AreaName.fontStyle = FontStyles.Bold;
            }

            // move substrate border below module icon
            substrate.RectTransform.Find("Border").SetSiblingIndex(1);
        }
    }
}
