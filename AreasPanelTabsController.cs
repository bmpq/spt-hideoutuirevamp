using EFT;
using EFT.Hideout;
using EFT.UI;
using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.hideoutuirevamp
{
    internal class AreasPanelTabsController : MonoBehaviour
    {
        private AreasPanel _areasPanel;
        private Dictionary<Category, Tab> _tabs;
        private Category _currentCategory = Category.Operatable;

        public void Construct(AreasPanel areasPanel, Tab tabPrefab)
        {
            _areasPanel = areasPanel;
            _tabs = UIFactory.CreateTabs(transform, tabPrefab, (Category[])Enum.GetValues(typeof(Category)), OnTabSelect);
        }

        private void OnEnable()
        {
            Patch_AreasPanel_Show.OnPostfix += OnModulesInitialPopulate;
            Patch_HideoutScreenOverlay_SetSelectedArea.OnPostfix += OnSetSelectedArea;
        }

        private void OnDisable()
        {
            Patch_AreasPanel_Show.OnPostfix -= OnModulesInitialPopulate;
            Patch_HideoutScreenOverlay_SetSelectedArea.OnPostfix -= OnSetSelectedArea;
        }

        private void OnModulesInitialPopulate() => OnTabSelect(_currentCategory);

        private void OnSetSelectedArea(AreaData area)
        {
            if (area?.Template == null)
                return;

            OnTabSelect(AreaCategoryMap.GetHideoutModuleCategory(area.Template.Type));
        }

        private void OnTabSelect(Category newCategory)
        {
            _currentCategory = newCategory;

            foreach (var (category, tab) in _tabs)
            {
                bool selected = _currentCategory == category;
                tab.UpdateVisual(selected);
                if (selected) tab.transform.SetAsLastSibling();
            }

            RefreshVisibilityOfModules();
        }

        private void RefreshVisibilityOfModules()
        {
            for (int i = 0; i < _areasPanel._areaPanelsContainer.childCount; i++)
            {
                Transform child = _areasPanel._areaPanelsContainer.GetChild(i);
                var view = child.GetComponent<AreaPanel>();
                if (view != null && view.Data != null)
                {
                    bool shouldBeVisible = ShouldShow(view.Data);

                    if (view.gameObject.activeSelf != shouldBeVisible)
                    {
                        view.gameObject.SetActive(shouldBeVisible);
                    }
                }
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_areasPanel._areaPanelsContainer);
        }

        private bool ShouldShow(AreaData data)
        {
            if (data == null)
                return false;

            if (!data.DisplayInterface)
                return false;

            return AreaCategoryMap.GetHideoutModuleCategory(data.Template.Type) == _currentCategory;
        }

        [HarmonyPatch(typeof(AreasPanel), nameof(AreasPanel.Show))]
        private static class Patch_AreasPanel_Show
        {
            public static event Action OnPostfix;
            [HarmonyPostfix]
            private static void PatchPostfix() => OnPostfix?.Invoke();
        }

        [HarmonyPatch(typeof(HideoutScreenOverlay), nameof(HideoutScreenOverlay.SetSelectedArea))]
        private static class Patch_HideoutScreenOverlay_SetSelectedArea
        {
            public static event Action<AreaData> OnPostfix;
            [HarmonyPostfix]
            private static void PatchPostfix(AreaData area) => OnPostfix?.Invoke(area);
        }
    }
}