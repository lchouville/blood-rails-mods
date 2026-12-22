using System;
using System.Collections.Generic;
using BloodRails;
using BloodRails.Building;
using BloodRails.Train;
using BloodRails.UI;
using HarmonyLib;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace QuickStack;

static class Tweaks
{
    static readonly Dictionary<IntPtr, int> original = new(); // pile max d'origine par ItemDefinition
    static float next;

    // Applique le multiplicateur aux ItemDefinition charges. Repart toujours de la valeur d'origine (pas de cumul).
    internal static void ApplyStacks()
    {
        var now = Time.realtimeSinceStartup;
        if (now < next) return;
        next = now + 3f;
        try
        {
            foreach (var o in Resources.FindObjectsOfTypeAll(Il2CppType.Of<ItemDefinition>()))
            {
                var d = o.TryCast<ItemDefinition>();
                if (d == null) continue;
                if (!original.TryGetValue(d.Pointer, out var m)) original[d.Pointer] = m = d.maxStack;
                int v = m <= 1 && !Plugin.Unstackable.Value ? m : (int)Math.Clamp(Math.Round(m * Sync.Stack), 1, 9999);
                if (d.maxStack != v) d.maxStack = v;
            }
        }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }

    internal static int Scale(int slots) => Math.Max(1, (int)Math.Round(slots * Sync.Chest));
}

[HarmonyPatch(typeof(Inventory), "Add")]
static class StackOnAdd { static void Prefix() => Tweaks.ApplyStacks(); }

[HarmonyPatch(typeof(InventoryScreen), "OnOpen")]
static class StackOnInventory { static void Prefix() => Tweaks.ApplyStacks(); }

[HarmonyPatch(typeof(TransferScreen), "Show")]
static class StackOnTransfer { static void Prefix() => Tweaks.ApplyStacks(); }

[HarmonyPatch(typeof(StorageBox), "SlotsNow")]
static class BoxCapacity { static void Postfix(ref int __result) => __result = Tweaks.Scale(__result); }

[HarmonyPatch(typeof(CabLocker), "Init")]
static class LockerCapacity
{
    static readonly HashSet<IntPtr> done = new();
    static void Prefix(CabLocker __instance)
    {
        if (done.Add(__instance.Pointer)) __instance.slots = Tweaks.Scale(__instance.slots);
    }
}
