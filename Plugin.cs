using BepInEx;
using BepInEx.Logging;
using SPT.Reflection.Patching;

namespace tarkin.hideoutuirevamp
{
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
    }
}
