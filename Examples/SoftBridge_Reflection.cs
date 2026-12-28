using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace MyMod.Compat;

/// <summary>
/// Soft C# integration example using reflection (no hard reference to UltimateQOL.dll required).
/// Safe to call in [StaticConstructorOnStartup] regardless of load order.
/// </summary>
[StaticConstructorOnStartup]
public static class UltimateQOLSoftBridge
{
    static UltimateQOLSoftBridge()
    {
        if (ModLister.GetActiveModWithIdentifier("Venenum.UltimateQOL", ignorePostfix: true) == null)
        {
            return;
        }

        Type? apiType = AccessTools.TypeByName("UltimateQOL.API.UltimateQOLAPI");
        if (apiType == null)
        {
            return;
        }

        // 1. Register a custom lamp/device exempt from QoL.SmartPowerSaving
        MethodInfo? regLightsOut = AccessTools.Method(apiType, "RegisterLightsOutExempt", new[] { typeof(string) });
        regLightsOut?.Invoke(null, new object[] { "MyMod_AlwaysOnBeacon" });

        // 2. Register a custom non-burnable metal for Balance.FireproofMetals
        MethodInfo? regMetal = AccessTools.Method(apiType, "RegisterNonBurnableMetal", new[] { typeof(string) });
        regMetal?.Invoke(null, new object[] { "MyMod_Titanium" });

        // 3. Check whether a specific module is currently active (returns false if yielded or all sub-features yielded)
        MethodInfo? isActiveMethod = AccessTools.Method(apiType, "IsModuleActive", new[] { typeof(string) });
        bool chairModuleActive = isActiveMethod?.Invoke(null, new object[] { "QoL.ChairOwnership" }) is true;
        if (chairModuleActive)
        {
            Log.Message("[MyMod] Detected active Ultimate QOL ChairOwnership module.");
        }
    }
}