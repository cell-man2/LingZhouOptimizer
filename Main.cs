using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace LingZhouOptimizer
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
    public class Main : BaseUnityPlugin
    {
        public static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;

            // 配置
            ModConfig.Init(Config);

            // 补丁
            Harmony harmony = new(PluginInfo.GUID);
            harmony.PatchAll();

            Log.LogInfo($"[{PluginInfo.NAME}] Mod 已加载，版本：{PluginInfo.VERSION}");
        }
    }
}
