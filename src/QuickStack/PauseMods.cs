using System;
using BloodRails.UI;
using HarmonyLib;
using Il2CppInterop.Runtime;
using UnityEngine.UIElements;

namespace QuickStack;

// Bouton "MODS" dans le menu Pause : ouvre Parametres sur l'onglet Jeu, ou sont nos reglages.
[HarmonyPatch(typeof(PauseScreen), "OnOpen")]
static class PauseMods
{
    const string Name = "quickstack-mods";

    static void Postfix(PauseScreen __instance)
    {
        try
        {
            var quit = __instance.quitBtn;
            var parent = quit?.parent;
            if (parent == null || parent.Q<Button>(Name, null) != null) return;
            int at = parent.IndexOf(quit);
            var settings = at > 0 ? parent[at - 1].TryCast<Button>() : null; // bouton PARAMETRES, juste avant QUITTER

            var act = (Il2CppSystem.Action)(() => Open(__instance, settings));
            Button btn;
            try { btn = UiKit.Button("MODS", act, "br-btn", null); }
            catch (Exception e)
            {
                Plugin.Logger.LogWarning("UiKit.Button indisponible : " + e.Message);
                btn = new Button { text = "MODS" };
                btn.clickable.clicked = act;
            }
            btn.name = Name;
            parent.Insert(at, btn);
        }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }

    static void Open(PauseScreen pause, Button settings)
    {
        try
        {
            settings?.clickable?.clicked?.Invoke(); // ouvre le panneau Parametres
            var tab = GameTab();
            if (tab >= 0) { pause.options.ShowTab(tab, true); ModScroll.Request(pause.options.Pointer); }
            else Plugin.Logger.LogWarning("Onglet Jeu introuvable : cherchez nos reglages en bas de Parametres > Jeu");
        }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }

    // OptionsPanel.GameTab (constante du jeu)
    static unsafe int GameTab()
    {
        try
        {
            var f = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPanel>.NativeClassPtr, "GameTab");
            int v = -1;
            IL2CPP.il2cpp_field_static_get_value(f, &v);
            return v;
        }
        catch { return -1; }
    }
}
