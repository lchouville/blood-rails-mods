using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.UIElements;

namespace QuickStack;

// Composant Unity : Update() chaque frame, meme menu ouvert. Sert a lire le champ du nom
// et a faire defiler la liste des options jusqu'a nos lignes.
public class Runner : MonoBehaviour
{
    public Runner(IntPtr ptr) : base(ptr) { }

    internal static void Create()
    {
        ClassInjector.RegisterTypeInIl2Cpp<Runner>();
        var go = new GameObject("QuickStackRunner");
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.hideFlags = HideFlags.HideAndDontSave;
        go.AddComponent<Runner>();
    }

    void Update()
    {
        try { CompanionName.Sync(); ModScroll.Tick(); }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }
}

// Retient, pour chaque panneau d'options, la liste defilante et notre premiere ligne.
static class ModScroll
{
    static readonly Dictionary<IntPtr, (ScrollView sv, VisualElement row)> panels = new();
    static IntPtr pending;
    static int frames;

    internal static void Register(IntPtr panel, ScrollView sv, VisualElement row)
    {
        if (sv != null && row != null) panels[panel] = (sv, row);
    }

    // Demande de defiler vers nos lignes (apres affichage de l'onglet : la mise en page prend quelques frames)
    internal static void Request(IntPtr panel) { pending = panel; frames = 0; }

    internal static void Tick()
    {
        if (pending == IntPtr.Zero) return;
        frames++;
        if (frames != 3 && frames != 8) return; // deux essais, une fois la mise en page faite
        if (panels.TryGetValue(pending, out var p))
        {
            try { p.sv.ScrollTo(p.row); }
            catch (Exception e) { Plugin.Logger.LogWarning("ScrollTo : " + e.Message); }
        }
        if (frames >= 8) pending = IntPtr.Zero;
    }
}
