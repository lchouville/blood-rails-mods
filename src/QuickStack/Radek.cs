using System;
using System.Collections.Generic;
using System.Linq;
using BloodRails.Building;
using BloodRails.Companion;
using BloodRails.UI;
using HarmonyLib;
using Il2CppInterop.Runtime;
using UnityEngine.UIElements;

namespace QuickStack;

// Limite les coffres que Radek peut choisir pour ranger son sac.
static class RadekChests
{
    static readonly HashSet<string> seen = new();

    internal static bool Allowed(StorageBox box)
    {
        var title = box.title ?? "";
        var filtered = ReadBool(box, "FilterEnabled");
        var ok = true;
        if (Plugin.RadekUnfilteredOnly.Value && filtered) ok = false;
        var names = Plugin.RadekChestNames.Value;
        if (ok && !string.IsNullOrWhiteSpace(names))
            ok = names.Split(',').Any(n => n.Trim().Length > 0 && title.IndexOf(n.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);
        if (seen.Add(title + "|" + filtered + "|" + ok))
            Plugin.Logger.LogInfo($"Radek coffre '{title}' filtre={filtered} -> {(ok ? "autorise" : "refuse")}");
        return ok;
    }

    static unsafe bool ReadBool(StorageBox box, string field)
    {
        var f = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StorageBox>.NativeClassPtr, field);
        byte v = 0;
        IL2CPP.il2cpp_field_get_value(box.Pointer, f, &v);
        return v != 0;
    }
}

[HarmonyPatch(typeof(CompanionBody), "BoxFor", new[] { typeof(bool) }, new[] { ArgumentType.Ref })]
static class BoxFor1
{
    static void Postfix(ref StorageBox __result)
    {
        try { if (__result != null && !RadekChests.Allowed(__result)) __result = null; }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }
}

[HarmonyPatch(typeof(CompanionBody), "BoxFor", new[] { typeof(bool), typeof(bool) }, new[] { ArgumentType.Ref, ArgumentType.Ref })]
static class BoxFor2
{
    static void Postfix(ref StorageBox __result)
    {
        try { if (__result != null && !RadekChests.Allowed(__result)) __result = null; }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }
}
