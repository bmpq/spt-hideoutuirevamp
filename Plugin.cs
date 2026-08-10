using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using Comfort.Common;
using EFT.Hideout;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.huir
{
    public enum Category
    {
        Operatable,
        Passive
    }

    [BepInPlugin("com.tarkin.huir", MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    internal class Plugin : BaseUnityPlugin
    {
        public static new ManualLogSource Logger;

        private void Start()
        {
            Logger = base.Logger;

            var patchManager = new PatchManager(this, autoPatch: true);
            patchManager.EnablePatches();
        }

        private class Patch_AreasPanel_Awake : ModulePatch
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
                    MakeVertical(__instance);

                    __instance._leftButton.gameObject.SetActive(false);
                    __instance._rightButton.gameObject.SetActive(false);

                    Singleton<CommonUI>.Instance.InventoryScreen._tabDictionary.TryGetValue(EInventoryTab.Overall, out Tab tabPrefab);
                    var controller = __instance.gameObject.AddComponent<AreasPanelTabsController>();
                    controller.Construct(__instance, tabPrefab);
                }
                catch (Exception e) { Plugin.Logger.LogError(e); }
            }
        }
    }
}
