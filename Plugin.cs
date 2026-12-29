using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace tarkin.hideoutuirevamp
{
    [BepInPlugin("com.tarkin.huir", "Hideout UI Revamp", "2.0.0")]
    [BepInDependency("com.sptushonka.core")]
    internal class Plugin : BasePlugin
    {
        public static ManualLogSource Logger;

        internal static ConfigEntry<bool> AnchorToEdge;

        public override void Load()
        {
            Logger = Log;

            AnchorToEdge = Config.Bind("", "AnchorToEdge", false, "Optional for ultrawide monitors");

            Il2CppInjection.RegisterAll(typeof(Plugin).Assembly, Log);

            new Patch_HideoutScreenOverlay_Awake().Enable();
            new Patch_AreaPanel_Show().Enable();
            new Patch_AreasPanel_DoScroll().Enable();
            AreasPanelTabsController.EnablePatches();

            ModulePatch.Summarise("Hideout UI Revamp");
        }
    }
}
