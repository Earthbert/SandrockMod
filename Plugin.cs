using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Pathea.ItemContainers;

namespace SandrockCustomValues;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    public static ConfigEntry<bool> modEnabled;
    public static ConfigEntry<bool> isDebug;
    public static ConfigEntry<int> additionalSlots;

    private void Awake()
    {
        Logger = base.Logger;

        modEnabled = Config.Bind("General", "Enabled", true, "Enable this mod");
        isDebug = Config.Bind("General", "IsDebug", false, "Enable debug logs");
        additionalSlots = Config.Bind("Options", "additionalSlots", 1000, "Additional slots");

        Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), null);

        Logger.LogInfo($" Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    [HarmonyPatch(typeof(Bag), nameof(Bag.SetTempBagSlotCount))]
    static class Bag_Patch
    {
        public static void Prefix(ref int count)
        {
            if (!modEnabled.Value)
                return;

            if (isDebug.Value)
                Logger.LogDebug($" {count}");

            count += additionalSlots.Value;
        }
    }
}
