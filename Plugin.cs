using BepInEx;
using HarmonyLib;
using System.Reflection;

[BepInPlugin("com.y17r.unbreakable", "y17r - Unbreakable Blades", "1.0.0")]
public class y17rPlugin : BaseUnityPlugin
{
    void Awake()
    {
        var harmony = new Harmony("com.y17r.unbreakable");
        harmony.PatchAll();
        Logger.LogInfo("y17r Unbreakable Blades Mod Loaded!");
    }
}

// Patch for Network Blades
[HarmonyPatch(typeof(NetworkBlades), "Update")]
public class PatchNetworkBlades
{
    static void Prefix(NetworkBlades __instance)
    {
        // 1. Maintain health to prevent the damage logic from even starting
        StaticVariables.leftBladeHealth = 100;
        StaticVariables.rightBladeHealth = 100;

        // 2. Force private 'broken' flags to false using Reflection
        var leftField = typeof(NetworkBlades).GetField("brokenLeftBlade", BindingFlags.NonPublic | BindingFlags.Instance);
        var rightField = typeof(NetworkBlades).GetField("brokenRightBlade", BindingFlags.NonPublic | BindingFlags.Instance);

        if (leftField != null) leftField.SetValue(__instance, false);
        if (rightField != null) rightField.SetValue(__instance, false);
    }
}

// Patch for Single-player Blades
[HarmonyPatch(typeof(Blades), "Update")]
public class PatchBlades
{
    static void Prefix(Blades __instance)
    {
        // 1. Maintain health
        StaticVariables.leftBladeHealth = 100;
        StaticVariables.rightBladeHealth = 100;

        // 2. Force private 'broken' flags to false using Reflection
        var leftField = typeof(Blades).GetField("brokenLeftBlade", BindingFlags.NonPublic | BindingFlags.Instance);
        var rightField = typeof(Blades).GetField("brokenRightBlade", BindingFlags.NonPublic | BindingFlags.Instance);

        if (leftField != null) leftField.SetValue(__instance, false);
        if (rightField != null) rightField.SetValue(__instance, false);
    }
}
