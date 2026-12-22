using System;
using System.Collections.Generic;
using BloodRails;
using BloodRails.Companion;
using HarmonyLib;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace QuickStack;

// Diagnostic : ce que le jeu charge pour le corps du compagnon (journal seulement, rien n'est modifie).
[HarmonyPatch(typeof(CompanionDirector), "Spawn")]
static class DiagSpawn
{
    static void Postfix()
    {
        try
        {
            Plugin.Logger.LogInfo($"Compagnon Spawn : BodyPrefab='{CompanionTuning.BodyPrefab}' AvatarIndex={CompanionTuning.AvatarIndex} NameKey='{CompanionTuning.NameKey}'");
            var folder = PlayerBodyPrefabs.Folder;
            Plugin.Logger.LogInfo($"PlayerBodyPrefabs : Folder='{folder}' Host='{PlayerBodyPrefabs.HostBodyName}' SlotPrefix='{PlayerBodyPrefabs.SlotBodyPrefix}' Default='{PlayerBodyPrefabs.DefaultBodyName}' DefaultPath='{PlayerBodyPrefabs.DefaultPath}'");
        }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }
}

[HarmonyPatch(typeof(PlayerBodyPrefabs), "Load")]
static class DiagLoad
{
    static readonly HashSet<int> seen = new();
    static void Postfix(int __0, GameObject __result)
    {
        if (seen.Add(__0)) Plugin.Logger.LogInfo($"PlayerBodyPrefabs.Load({__0}) -> {(__result != null ? __result.name : "null")} ({PlayerBodyPrefabs.ResourcePath(__0)})");
    }
}
