using System;
using System.Globalization;
using BloodRails;
using BloodRails.Net;
using HarmonyLib;
using UnityEngine;

namespace QuickStack;

// Reglages imposes par l'hote : l'hote les envoie dans le chat sous forme d'une ligne speciale,
// les invites l'interceptent (jamais affichee) et l'appliquent a la place de leur config locale.
static class Sync
{
    const string Marker = "qsmod ";
    static NetSession.Phase phase = NetSession.Phase.Idle;
    static float remoteStack, remoteChest, expires, nextSend;
    static string lastSent;

    internal static bool IsHost => phase == NetSession.Phase.Hosting;
    // Invite : l'hote nous a envoye ses valeurs recemment
    internal static bool Following => !IsHost && Time.realtimeSinceStartup < expires;

    internal static float Stack => Following ? remoteStack : Plugin.StackMult.Value;
    internal static float Chest => Following ? remoteChest : Plugin.ChestMult.Value;

    internal static void SetPhase(NetSession.Phase p)
    {
        phase = p;
        if (p == NetSession.Phase.Idle) expires = 0;
    }

    // Appele a chaque frame par NetSession.Update : l'hote renvoie ses valeurs (changement ou toutes les 20 s)
    internal static void Tick()
    {
        if (!IsHost) return;
        var now = Time.realtimeSinceStartup;
        var msg = Marker + Plugin.StackMult.Value.ToString("0.##", CultureInfo.InvariantCulture) + " " + Plugin.ChestMult.Value.ToString("0.##", CultureInfo.InvariantCulture);
        if (msg == lastSent && now < nextSend) return;
        if (now < nextSend - 15f) return; // au plus un envoi toutes les 5 s, meme en cas de changements rapides
        lastSent = msg;
        nextSend = now + 20f;
        try { Chat.Say(msg); }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }

    // Renvoie true si la ligne est la notre (et doit etre cachee)
    internal static bool Handle(int slot, string text)
    {
        if (text == null || !text.StartsWith(Marker, StringComparison.Ordinal)) return false;
        if (IsHost) return true; // echo local de l'hote
        try
        {
            if (!PlayerBodyPrefabs.IsHostBody(slot)) return true; // seul l'hote peut imposer des valeurs
            var p = text.Substring(Marker.Length).Split(' ');
            var s = float.Parse(p[0], CultureInfo.InvariantCulture);
            var c = float.Parse(p[1], CultureInfo.InvariantCulture);
            remoteStack = Math.Clamp(s, 0.1f, 100f);
            remoteChest = Math.Clamp(c, 0.1f, 20f);
            expires = Time.realtimeSinceStartup + 45f;
        }
        catch (Exception e) { Plugin.Logger.LogWarning("qsmod invalide : " + e.Message); }
        return true;
    }
}

[HarmonyPatch(typeof(NetSession), "SetPhase")]
static class SyncPhase { static void Prefix(NetSession.Phase __0) => Sync.SetPhase(__0); }

[HarmonyPatch(typeof(NetSession), "Update")]
static class SyncTick { static void Postfix() => Sync.Tick(); }

[HarmonyPatch(typeof(Chat), "Add")]
static class SyncChat
{
    static bool Prefix(int __0, string __2) => !Sync.Handle(__0, __2);
}
