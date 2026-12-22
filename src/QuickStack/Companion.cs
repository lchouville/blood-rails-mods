using System;
using System.Collections.Generic;
using BloodRails;
using BloodRails.Companion;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UIElements;

namespace QuickStack;

static class CompanionName
{
    static readonly Dictionary<TextField, string> fields = new(); // champ -> derniere valeur vue (sans callback)
    static float next;
    internal static void Track(TextField tf) => fields[tf] = tf.value;

    // Remplace le nom dans un texte traduit
    internal static void Rename(ref string s)
    {
        if (string.IsNullOrEmpty(s)) return;
        var name = Plugin.CompanionName.Value;
        if (string.IsNullOrWhiteSpace(name) || name == "Radek") return;
        if (s.IndexOf("Radek", StringComparison.OrdinalIgnoreCase) < 0) return;
        s = s.Replace("RADEK", name.ToUpperInvariant()).Replace("Radek", name).Replace("radek", name);
    }

    // Recopie ce que le joueur tape dans la config, et applique le nom au jeu (2 fois par seconde)
    internal static void Sync()
    {
        var now = Time.realtimeSinceStartup;
        if (now < next) return;
        next = now + 0.5f;
        foreach (var tf in new List<TextField>(fields.Keys))
        {
            try
            {
                if (tf.panel == null) continue; // page masquee : on garde le champ pour la prochaine ouverture
                var v = tf.value?.Trim();
                if (v != fields[tf]) { fields[tf] = v; if (!string.IsNullOrEmpty(v)) Plugin.CompanionName.Value = v; }
            }
            catch { fields.Remove(tf); }
        }
        try { CompanionTuning.NameKey = string.IsNullOrWhiteSpace(Plugin.CompanionName.Value) ? "Radek" : Plugin.CompanionName.Value; }
        catch { }
    }
}

[HarmonyPatch(typeof(Loc), "T", new[] { typeof(string) })]
static class LocT1 { static void Postfix(ref string __result) => CompanionName.Rename(ref __result); }

[HarmonyPatch(typeof(Loc), "T", new[] { typeof(string), typeof(GameLanguage) })]
static class LocT2 { static void Postfix(ref string __result) => CompanionName.Rename(ref __result); }

[HarmonyPatch(typeof(Loc), "Translate", new[] { typeof(string), typeof(bool) })]
static class LocT3 { static void Postfix(ref string __result) => CompanionName.Rename(ref __result); }

// Multijoueur : le jeu desactive le compagnon "en ligne" ; on peut lever cette raison.
[HarmonyPatch(typeof(CompanionDirector), "Wanted")]
static class WantedOnline
{
    static void Postfix(ref CompanionDirector.Want __result)
    {
        if (__result == CompanionDirector.Want.Online && Plugin.CompanionOnline.Value)
            __result = CompanionDirector.Want.Yes;
    }
}

// Apparence : on change le prefab charge pour le corps du compagnon, avant son apparition.
static class Bodies
{
    internal static readonly string[] Choices =
    {
        "", "CoopAvatar", "CoopAvatar_0", "CoopAvatar_1", "CoopAvatar_2", "CoopAvatar_3", "CoopAvatar_4", "CoopAvatar_Prot",
        "SarnovianSoldier", "Sarn_Officer", "Sarn_Guard", "Sarn_Driver", "Sarn_Gunner",
        "Sarn_RifleA", "Sarn_RifleB", "Sarn_RifleC", "Sarn_RifleD", "Sarn_RifleE",
    };
    static string original;

    internal static string Label() => Plugin.CompanionBodyName.Value is { Length: > 0 } n ? n : "Radek (origine)";

    internal static void Step(int d)
    {
        int i = Array.IndexOf(Choices, Plugin.CompanionBodyName.Value);
        i = ((i < 0 ? 0 : i) + (d >= 0 ? 1 : -1) + Choices.Length) % Choices.Length;
        Plugin.CompanionBodyName.Value = Choices[i];
        Apply();
    }

    internal static void Apply()
    {
        try
        {
            original ??= CompanionTuning.BodyPrefab;
            var n = Plugin.CompanionBodyName.Value;
            CompanionTuning.BodyPrefab = string.IsNullOrEmpty(n) ? original : "BloodRails/" + n;
        }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }
}

[HarmonyPatch(typeof(CompanionDirector), "Spawn")]
static class BodySpawn
{
    static void Prefix() => Bodies.Apply();
    static void Postfix() =>
        Plugin.Logger.LogInfo($"Compagnon apparu : prefab '{CompanionTuning.BodyPrefab}' -> {CompanionDirector.Current?.name ?? "AUCUN CORPS"}");
}

[HarmonyPatch(typeof(CompanionDirector), "SpawnForReunion")]
static class BodyReunion
{
    static void Prefix() => Bodies.Apply();
    static void Postfix(ref CompanionBody __result)
    {
        if (__result != null || string.IsNullOrEmpty(Plugin.CompanionBodyName.Value)) return;
        Plugin.Logger.LogWarning("Apparence '" + Plugin.CompanionBodyName.Value + "' impossible, retour a Radek");
        Plugin.CompanionBodyName.Value = "";
        Bodies.Apply();
    }
}
