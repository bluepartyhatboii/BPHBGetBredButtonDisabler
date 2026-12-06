using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace BPHBGetBredButtonDisabler
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class BPHBGetBredButtonDisablerPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.bphb.getbredbuttondisabler";
        public const string PluginName = "BPHBGetBredButtonDisabler";
        public const string PluginVersion = "1.0.0";

        internal static Harmony harmony;

        private void Awake()
        {
            harmony = new Harmony(PluginGuid);
            harmony.PatchAll();

            Logger.LogInfo("GetBredBUttonDisabler Loaded!");
        }
    }
}
