using System;
using BloodRails.UI;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UIElements;

namespace QuickStack;

// Ajoute nos reglages dans Options > Jeu (menu Echap), avec les lignes standard du jeu.
[HarmonyPatch(typeof(OptionsPanel), "BuildGame")]
static class OptionsUi
{
    static void Postfix(OptionsPanel __instance, VisualElement __0)
    {
        try
        {
            // Les lignes du jeu sont dans le ScrollView de la page : y ajouter les notres (sinon elles flottent hors de la liste)
            var sv = __0.Q<ScrollView>(null, null);
            var page = sv != null ? sv.contentContainer : __0;
            Plugin.Logger.LogInfo(sv != null ? "Options Jeu : ScrollView trouve" : "Options Jeu : pas de ScrollView, page utilisee");
            var first = Slider(__instance, page, "MOD · TAILLE MAX DES PILES", 1f, 20f, Plugin.StackMult, () => Sync.Stack);
            ModScroll.Register(__instance.Pointer, sv, first);
            Slider(__instance, page, "MOD · CAPACITE DES COFFRES", 1f, 10f, Plugin.ChestMult, () => Sync.Chest);
            __instance.AddToggle(page, "MOD · COMPAGNON EN MULTIJOUEUR (essai)",
                (Il2CppSystem.Func<bool>)(() => Plugin.CompanionOnline.Value),
                (Il2CppSystem.Action<bool>)(v => Plugin.CompanionOnline.Value = v));
            var tf = new TextField { label = "MOD · NOM DU COMPAGNON", value = Plugin.CompanionName.Value, maxLength = 20 };
            Style(tf);
            page.Add(tf);
            CompanionName.Track(tf);
            __instance.AddChoice(page, "MOD · APPARENCE DU COMPAGNON",
                (Il2CppSystem.Func<string>)(() => Bodies.Label()),
                (Il2CppSystem.Action<int>)(d => Bodies.Step(d)));
            __instance.AddToggle(page, "MOD · RADEK : COFFRES SANS FILTRE SEULEMENT",
                (Il2CppSystem.Func<bool>)(() => Plugin.RadekUnfilteredOnly.Value),
                (Il2CppSystem.Action<bool>)(v => Plugin.RadekUnfilteredOnly.Value = v));
        }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }

    // Champ de saisie : fond sombre, texte clair, comme les autres lignes
    static void Style(TextField tf)
    {
        var light = new StyleColor(new Color(0.93f, 0.89f, 0.80f, 1f));
        tf.style.color = light;
        var input = tf.Q(null, "unity-base-text-field__input");
        if (input == null) return;
        input.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 0.35f));
        input.style.color = light;
        input.style.fontSize = 24;
        input.style.borderLeftWidth = 0; input.style.borderRightWidth = 0; input.style.borderTopWidth = 0; input.style.borderBottomWidth = 1;
        input.style.borderBottomColor = new StyleColor(new Color(0.93f, 0.89f, 0.80f, 0.5f));
    }

    static VisualElement Slider(OptionsPanel o, VisualElement page, string label, float min, float max, BepInEx.Configuration.ConfigEntry<float> cfg, Func<float> eff)
    {
        return o.AddSlider(page, label, min, max,
            (Il2CppSystem.Func<float>)(() => eff()),
            // invite : les valeurs de l'hote s'imposent, le curseur ne change rien
            (Il2CppSystem.Action<float>)(v => { if (!Sync.Following) cfg.Value = (float)Math.Round(v * 2) / 2; }),
            (Il2CppSystem.Func<float, string>)(v => "x" + (Math.Round(v * 2) / 2).ToString("0.#")));
    }
}
