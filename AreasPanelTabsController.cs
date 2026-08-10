using EFT;
using EFT.Hideout;
using EFT.UI;
using EFT.Utilities;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.huir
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

            foreach (var (category, tab) in _tabs)
                tab.UpdateVisual(selected: _currentCategory == category);
        }

        private void OnEnable()
        {
            Patch_HideoutScreenOverlay_SetSelectedArea.OnPostfix += OnSetSelectedArea;
        }

        private void OnDisable()
        {
            Patch_HideoutScreenOverlay_SetSelectedArea.OnPostfix -= OnSetSelectedArea;
        }

        private void OnSetSelectedArea(AreaData area)
        {
            if (area?.Template == null)
                return;

            OnTabSelect(GetHideoutModuleCategory(area.Template.Type));
        }

        private void OnTabSelect(Category newCategory)
        {
            _currentCategory = newCategory;

            foreach (var (category, tab) in _tabs)
                tab.UpdateVisual(selected: _currentCategory == category);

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

            return GetHideoutModuleCategory(data.Template.Type) == _currentCategory;
        }

        private static Category GetHideoutModuleCategory(EAreaType areaType)
        {
            switch (areaType)
            {
                // -- PASSIVE
                // You only look at these to upgrade them
                case EAreaType.Vents:
                case EAreaType.Security:
                case EAreaType.Stash:
                case EAreaType.Heating:
                case EAreaType.RestSpace:
                case EAreaType.Illumination:
                case EAreaType.Library:
                case EAreaType.SolarPower:

                // Physical interactions only (first person view required)
                case EAreaType.Gym:
                case EAreaType.ShootingRange:

                // Containers/Display
                case EAreaType.WeaponStand:
                case EAreaType.WeaponStandSecondary:
                case EAreaType.EquipmentPresetsStand:
                case EAreaType.PlaceOfFame:
                    return Category.Passive;

                // -- ACTIVE MANAGEMENT
                // Crafting, Fueling, Gambling
                case EAreaType.Generator:
                case EAreaType.WaterCollector:
                case EAreaType.ScavCase:
                case EAreaType.AirFilteringUnit:
                case EAreaType.BoozeGenerator:
                case EAreaType.BitcoinFarm:
                case EAreaType.EmergencyWall:
                case EAreaType.CircleOfCultists:

                // The Big Crafting Stations
                case EAreaType.WaterCloset:
                case EAreaType.MedStation:
                case EAreaType.Kitchen:
                case EAreaType.Workbench:
                case EAreaType.IntelligenceCenter:
                    return Category.Operatable;

                default:
                    return Category.Operatable;
            }
        }

        private class Patch_HideoutScreenOverlay_SetSelectedArea : ModulePatch
        {
            public static event Action<AreaData> OnPostfix;

            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(HideoutScreenOverlay), nameof(HideoutScreenOverlay.SetSelectedArea));
            }

            [PatchPostfix]
            private static void PatchPostfix(AreaData area)
            {
                OnPostfix?.Invoke(area);
            }
        }
    }
}
