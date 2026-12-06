using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using ColonyAlert;
using HarmonyLib;
using RimWorld;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace ColonyAlertUIRethemed;

// Shows the tab marker next to the title on UI Rethemed - Work, Schedule, Assign and Animals, which draw their own footer.
[StaticConstructorOnStartup]
public static class TitleBarMarker
{
    private const float ButtonSize = 24f;
    private const float Gap = 4f;
    private const float TitleGap = 12f;
    private const float IconSize = 14f;
    private const float IconGap = 6f;
    private const float PadLeft = 8f;
    private const float PadRight = 10f;

    // Session lifetime: the label is translated once
    private static float labelWidth;

    private static readonly Texture2D Icon = CoreWidgets.Icon("warning");
    private static readonly AccessTools.FieldRef<MainTabWindow_PawnTable, PawnTable> TableField = AccessTools.FieldRefAccess<MainTabWindow_PawnTable, PawnTable>("table");
    private static readonly AccessTools.FieldRef<PawnTable, PawnTableDef> TableDef = AccessTools.FieldRefAccess<PawnTable, PawnTableDef>("def");

    // The tab drawing its title bar; set only for that call
    private static Type? drawing;
    private static bool failed;

    static TitleBarMarker()
    {
        Harmony harmony = new Harmony("cruesoe.colonyalert.uirethemed");
        HarmonyMethod postfix = new HarmonyMethod(typeof(TitleBarMarker), nameof(TitleBarPostfix));
        int patched = 0;

        // The private overload does the drawing; the public ones are patched too in case it is inlined into them. Whichever runs first draws.
        foreach (MethodInfo method in typeof(CoreWidgets).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
        {
            if (method.Name == "TitleBar" && method.ReturnType == typeof(Rect) && method.GetParameters().Length >= 7)
            {
                harmony.Patch(method, postfix: postfix);
                patched++;
            }
        }

        if (patched == 0)
        {
            Log.Warning("[Colony Alert] UI Rethemed - Core's title bar was not found; the tab marker is not shown on UI Rethemed tabs.");
            return;
        }

        Hook(harmony, "UIRethemed.Work.WorkTab", nameof(EnterWork));
        Hook(harmony, "UIRethemed.Schedule.ScheduleTab", nameof(EnterSchedule));
        Hook(harmony, "UIRethemed.Assign.AssignTab", nameof(EnterAssign));
        Hook(harmony, "UIRethemed.Animals.AnimalsTab", nameof(EnterAnimals));
    }

    private static void Hook(Harmony harmony, string typeName, string prefix)
    {
        Type? type = AccessTools.TypeByName(typeName);
        MethodInfo? method = type != null ? AccessTools.Method(type, "TitleBar") : null;
        if (method != null)
        {
            harmony.Patch(method, prefix: new HarmonyMethod(typeof(TitleBarMarker), prefix), finalizer: new HarmonyMethod(typeof(TitleBarMarker), nameof(Leave)));
        }
    }

    private static void EnterWork()
    {
        drawing = typeof(MainTabWindow_Work);
    }

    private static void EnterSchedule()
    {
        drawing = typeof(MainTabWindow_Schedule);
    }

    private static void EnterAssign()
    {
        drawing = typeof(MainTabWindow_Assign);
    }

    private static void EnterAnimals()
    {
        drawing = typeof(MainTabWindow_Animals);
    }

    private static Exception? Leave(Exception? __exception)
    {
        drawing = null;
        return __exception;
    }

    private static void TitleBarPostfix(ref Rect __result)
    {
        Type? type = drawing;
        drawing = null;
        if (failed || type == null || __result.width < TitleGap + ButtonSize + Gap)
        {
            return;
        }

        try
        {
            if (!TabMarker.Shows(TableOf(type)))
            {
                return;
            }
            if (labelWidth == 0f)
            {
                labelWidth = CoreWidgets.Width(TabMarker.Label);
            }
            float width = PadLeft + IconSize + IconGap + labelWidth + PadRight;
            bool withLabel = __result.width >= TitleGap + width + Gap;
            if (!withLabel)
            {
                width = ButtonSize;
            }
            Rect pill = new Rect(__result.x + TitleGap, Mathf.Round(__result.center.y - ButtonSize / 2f), width, ButtonSize);
            Draw(pill, withLabel);
            __result.xMin = pill.xMax + Gap;
        }
        catch (Exception ex)
        {
            failed = true;
            Log.Error("[Colony Alert] The tab marker on UI Rethemed tabs failed and is off for this session: " + ex);
        }
    }

    private static PawnTableDef? TableOf(Type type)
    {
        IList<Window> windows = Find.WindowStack.Windows;
        for (int i = 0; i < windows.Count; i++)
        {
            if (windows[i].GetType() == type && windows[i] is MainTabWindow_PawnTable window)
            {
                PawnTable? table = TableField(window);
                return table != null ? TableDef(table) : null;
            }
        }
        return null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Draw(Rect rect, bool withLabel)
    {
        Rounded.Fill(rect, Theme.BGRed);
        Rounded.Border(rect, Theme.WarningHard);
        GUI.color = Theme.WarningHard;
        if (withLabel)
        {
            CoreWidgets.CenteredIcon(new Rect(rect.x + PadLeft, rect.y, IconSize, rect.height), Icon, IconSize);
            GUI.color = Color.white;
            Theme.Label(new Rect(rect.x + PadLeft + IconSize + IconGap, rect.y, labelWidth + 2f, rect.height), TabMarker.Label, TextAnchor.MiddleLeft, Theme.TextBright);
        }
        else
        {
            CoreWidgets.CenteredIcon(rect, Icon, IconSize);
            GUI.color = Color.white;
        }
        CoreWidgets.Tip(rect, TabMarker.Label);
    }
}
