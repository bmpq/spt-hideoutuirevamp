using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using SPT.Reflection.Patching;

namespace tarkin.hideoutuirevamp
{
    [BepInPlugin("com.tarkin.huir", MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    internal class Plugin : BaseUnityPlugin
    {
        public static new ManualLogSource Logger;

        internal static ConfigEntry<bool> AnchorToEdge;

        private void Start()
        {
            Logger = base.Logger;

            AnchorToEdge = Config.Bind("", "AnchorToEdge", false, "Optional for ultrawide monitors");

            var patchManager = new PatchManager(this, autoPatch: true);
            patchManager.EnablePatches();
        }
    }
}
