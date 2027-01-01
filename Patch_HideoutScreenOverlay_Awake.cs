using Comfort.Common;
using EFT.Hideout;
using EFT.UI;
using HarmonyLib;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.hideoutuirevamp
{
    [HarmonyPatch(typeof(HideoutScreenOverlay), nameof(HideoutScreenOverlay.Awake))]
    internal static class Patch_HideoutScreenOverlay_Awake
    {
        [HarmonyPostfix]
        private static void PatchPostfix(HideoutScreenOverlay __instance)
        {
            try
            {
                Tab tabPrefab = Singleton<CommonUI>.Instance.InventoryScreen._tabDictionary[EInventoryTab.Overall];

                ArrangeHideoutControlButtonsHorizontal(__instance);
                MakeLightsControlDiagonal(__instance._changeLightPanel);

                var areaSubstrate = __instance.GetComponentInChildren<AreaScreenSubstrate>(true);
                if (areaSubstrate != null)
                    MakeModuleSubstrateTaller(areaSubstrate);

                AreasPanel carousel = __instance._areasPanel;
                MakeVertical(carousel);

                carousel._leftButton.gameObject.SetActive(false);
                carousel._rightButton.gameObject.SetActive(false);

                var controller = carousel.gameObject.AddComponent<AreasPanelTabsController>();
                controller.Construct(carousel, tabPrefab);

                __instance.transform.parent.Find("HideoutIcon").gameObject.SetActive(false);

                if (Plugin.AnchorToEdge.Value)
                {
                    RectTransform rear = __instance.transform.parent.GetComponent<RectTransform>();
                    rear.anchorMin = new Vector2(0, 0);
                    rear.anchorMax = new Vector2(1, 1);
                    rear.sizeDelta = Vector2.zero;
                }
            }
            catch (Exception e) { Plugin.Log.LogError(e); }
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
            UnityEngine.Object.DestroyImmediate(areasPanel._scrollView.content.GetComponent<HorizontalLayoutGroup>());
            var vertical = areasPanel._scrollView.content.gameObject.AddComponent<VerticalLayoutGroup>();
            vertical.spacing = 3;
            vertical.padding = new RectOffset(20, 10, 15, 10);
        }

        private static void ArrangeHideoutControlButtonsHorizontal(HideoutScreenOverlay overlay)
        {
            const float startX = 380f;
            const float startY = 40f;
            const float spacing = 68f;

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

                buttons[i].GetComponent<Image>().raycastPadding = new Vector4(20f, 20f, 20f, 20f);
            }
        }
        private static void MakeLightsControlDiagonal(ChangeLightPanel changeLightPanel)
        {
            if (changeLightPanel.TryGetComponent<HorizontalLayoutGroup>(out var layout))
            {
                UnityEngine.Object.DestroyImmediate(layout);

                changeLightPanel.RectTransform.pivot = Vector2.zero;
                changeLightPanel.RectTransform.anchorMin = Vector2.zero;
                changeLightPanel.transform.SetAsLastSibling();
                changeLightPanel.RectTransform.anchoredPosition = new Vector2(35f, 54f);

                var staircase = changeLightPanel.gameObject.AddComponent<StaircaseLayoutHelper>();
                staircase.spacing = -45f;
                staircase.staircaseOffset = 30f;
                staircase.UpdatePositions();
            }
        }

        private static void MakeModuleSubstrateTaller(AreaScreenSubstrate substrate)
        {
            substrate.RectTransform.anchoredPosition = new Vector2(substrate.RectTransform.anchoredPosition.x, 60f);
            substrate._maxHeight = 890f;

            if (substrate._areaPanel != null)
            {
                substrate._areaPanel.transform.parent.GetComponent<LayoutElement>().preferredHeight = 37f;
                substrate._areaPanel.RectTransform.anchorMin = new Vector2(0, 0.5f);
                substrate._areaPanel.RectTransform.anchorMax = new Vector2(0, 0.5f);
                substrate._areaPanel.RectTransform.anchoredPosition = new Vector2(15f, 0);

                substrate._areaPanel.AreaName.fontSize = 18f;
                substrate._areaPanel.AreaName.fontStyle = TMPro.FontStyles.Bold;
            }

            substrate.RectTransform.Find("Border").SetSiblingIndex(1);
        }
    }
}