using EFT.UI;
using EFT.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.hideoutuirevamp
{
    internal static class UIFactory
    {
        private static Sprite GetCategoryIcon(Category category)
        {
            string GetTarkovResourcePath(Category category)
            {
                switch (category)
                {
                    case Category.Operatable:
                        return "characteristics/icons/Repair";
                    case Category.Passive:
                        return "characteristics/icons/ricochet";
                    default:
                        return "characteristics/icon_info_containerparams";
                }
            }

            string tarkovResourcePath = GetTarkovResourcePath(category);

            return ResourcesCache.Pop<Sprite>(tarkovResourcePath);
        }

        public static Dictionary<Category, Tab> CreateTabs(Transform parent, Tab tabPrefab, Category[] categories, Action<Category> onSelected)
        {
            GameObject container = new GameObject("ModTabContainer");
            container.AddComponent<RectTransform>();
            container.transform.SetParent(parent, false);

            container.AddComponent<LayoutElement>().ignoreLayout = true;

            RectTransform rt = container.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 0);
            rt.offsetMin = new Vector2(0, 9);
            rt.offsetMax = new Vector2(0, 41);

            HorizontalLayoutGroup layout = container.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = -25f;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            Dictionary<Category, Tab> result = new();
            foreach (var category in categories)
            {
                Tab newTab = CreateTab(container, tabPrefab, category, onSelected);
                result.Add(category, newTab);
            }

            // when bringing a tab to front visually by reordering hierarchy, layoutgroup will also reorder positions, don't want that,
            // so I delete it immediately after its done initial positioning
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            UnityEngine.Component.DestroyImmediate(layout);

            return result;
        }

        private static Tab CreateTab(GameObject container, Tab tabPrefab, Category category, Action<Category> onSelected)
        {
            GameObject tabObj = UnityEngine.Object.Instantiate(tabPrefab.gameObject, container.transform);
            tabObj.name = $"Tab_{category}";

            var localizedText = tabObj.GetComponent<LocalizedText>();
            localizedText.LocalizationKey = string.Empty;
            localizedText.SetLabelText(category.ToString().ToUpper());

            Sprite tabIcon = GetCategoryIcon(category);

            tabObj.transform.Find("Normal/Icon").GetComponent<Image>().sprite = tabIcon;
            Image iconImageSelected = tabObj.transform.Find("Selected/Icon").GetComponent<Image>();
            iconImageSelected.sprite = tabIcon;
            iconImageSelected.color = Color.black;

            Tab tab = tabObj.GetComponent<Tab>();

            tab.OnSelectionChanged += (t, selected) =>
            {
                if (selected)
                    onSelected?.Invoke(category);
            };

            tabObj.SetActive(true);

            return tab;
        }
    }
}
