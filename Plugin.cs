using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;

namespace tarkin.hideoutuirevamp
{
    [BepInPlugin("com.tarkin.huir", MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    internal class Plugin : BasePlugin
    {
        public static new ManualLogSource Log;

        internal static ConfigEntry<bool> AnchorToEdge;

        public override void Load()
        {
            Log = base.Log;

            AnchorToEdge = Config.Bind("", "AnchorToEdge", false, "Optional for ultrawide monitors");

            ClassInjector.RegisterTypeInIl2Cpp<AreasPanelTabsController>();
            ClassInjector.RegisterTypeInIl2Cpp<StaircaseLayoutHelper>();

            Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, "com.tarkin.huir");
        }
    }
}