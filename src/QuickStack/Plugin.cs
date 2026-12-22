using System;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace QuickStack;

[BepInPlugin("lchouville.bloodrails.quickstack", "QuickStack", "1.9.0")]
public class Plugin : BasePlugin
{
    internal static BepInEx.Logging.ManualLogSource Logger;
    internal static BepInEx.Configuration.ConfigEntry<float> StackMult, ChestMult;
    internal static BepInEx.Configuration.ConfigEntry<bool> Unstackable;
    internal static BepInEx.Configuration.ConfigEntry<bool> RadekUnfilteredOnly;
    internal static BepInEx.Configuration.ConfigEntry<string> RadekChestNames;
    internal static BepInEx.Configuration.ConfigEntry<string> CompanionName;
    internal static BepInEx.Configuration.ConfigEntry<bool> CompanionOnline;
    internal static BepInEx.Configuration.ConfigEntry<string> CompanionBodyName;

    public override void Load()
    {
        Logger = Log;
        Runner.Create();
        StackMult = Config.Bind("General", "StackMultiplier", 1f, new BepInEx.Configuration.ConfigDescription("Multiplie la taille max des piles (2 = piles deux fois plus grosses). A mettre pareil chez tous les joueurs.", new BepInEx.Configuration.AcceptableValueRange<float>(0.1f, 100f)));
        Unstackable = Config.Bind("General", "AffectUnstackable", false, "Si true, les objets non empilables (pile max 1) deviennent aussi empilables.");
        RadekUnfilteredOnly = Config.Bind("Radek", "UnfilteredChestsOnly", false, "Si true, Radek range seulement dans les coffres sans filtre d'objets (pas les coffres reserves aux armes, munitions, etc.).");
        RadekChestNames = Config.Bind("Radek", "AllowedChestNames", "", "Noms de coffres autorises pour Radek, separes par des virgules (ex: Caisse,Casier). Vide = tous. Les noms vus en jeu sont ecrits dans LogOutput.log ('Radek coffre').");
        CompanionName = Config.Bind("Radek", "CompanionName", "Radek", "Nom du compagnon (remplace Radek dans les textes ; les voix ne changent pas).");
        CompanionOnline = Config.Bind("Radek", "CompanionInMultiplayer", false, "Si true, le compagnon apparait aussi en multijoueur : chaque joueur a le sien, visible seulement par lui (experimental).");
        CompanionBodyName = Config.Bind("Radek", "CompanionBody", "", "Apparence du compagnon : nom d'un prefab du jeu (ex: CoopAvatar_0, Sarn_Officer). Vide = Radek d'origine. Pris en compte a la prochaine apparition.");
        ChestMult = Config.Bind("General", "ChestCapacityMultiplier", 1f, new BepInEx.Configuration.ConfigDescription("Multiplie le nombre d'emplacements des coffres (caisses de stockage, casiers de cabine). A mettre pareil chez tous les joueurs.", new BepInEx.Configuration.AcceptableValueRange<float>(0.1f, 20f)));
        new Harmony("lchouville.bloodrails.quickstack").PatchAll();
        Log.LogInfo("QuickStack charge");
    }
}

