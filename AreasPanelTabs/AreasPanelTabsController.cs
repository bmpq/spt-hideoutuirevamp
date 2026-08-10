using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using EFT;
using EFT.Hideout;
using EFT.UI;
using EFT.Utilities;

namespace tarkin.hideoutuirevamp.AreasPanelTabs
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

            OnTabSelect(Definition.GetHideoutModuleCategory(area.Template.Type));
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
            foreach (Transform child in _areasPanel._areaPanelsContainer)
            {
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

            return Definition.GetHideoutModuleCategory(data.Template.Type) == _currentCategory;
        }

        private class Patch_AreasPanel_Show : ModulePatch
        {
            public static event Action OnPostfix;
            protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(AreasPanel), nameof(AreasPanel.Show));
            [PatchPostfix] static void PatchPostfix() => OnPostfix?.Invoke();
        }

        private class Patch_HideoutScreenOverlay_SetSelectedArea : ModulePatch
        {
            public static event Action<AreaData> OnPostfix;
            protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(HideoutScreenOverlay), nameof(HideoutScreenOverlay.SetSelectedArea));
            [PatchPostfix] static void PatchPostfix(AreaData area) => OnPostfix?.Invoke(area);
        }
    }
}
