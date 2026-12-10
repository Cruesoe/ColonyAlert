using System;
using System.Collections.Generic;
using ColonyAlert;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace ColonyAlertUIRethemed;

[StaticConstructorOnStartup]
public static class CoreSettingsPage
{
    private const string SwitchKey = "Switch";
    private const string BorderKey = "Border";
    private const string IndicatorKey = "Indicator";
    private const float Gap = 12f;
    private const float Inert = 0.35f;

    private static readonly Texture2D SwitchTex = CoreWidgets.Icon("arrows-left-right");
    private static readonly Texture2D BorderTex = CoreWidgets.Icon("frame-corners");
    private static readonly Texture2D IndicatorTex = CoreWidgets.Icon("siren");
    private static readonly Texture2D ArrivalTex = CoreWidgets.Icon("user-plus");
    private static readonly Texture2D WarningTex = CoreWidgets.Icon("warning");
    private static readonly Texture2D SoundTex = CoreWidgets.Icon("speaker-high");
    private static readonly Texture2D MessageTex = CoreWidgets.Icon("chat-text");

    // Every card starts open; a player's collapse lasts for the session
    private static readonly HashSet<string> open = new HashSet<string> { SwitchKey, BorderKey, IndicatorKey };
    private static readonly SettingsCards cards = new SettingsCards("ColonyAlert", () => open);
    private static readonly Func<float, float, float> leftCards = LeftCards;
    private static readonly Func<float, float, float> rightCards = RightCards;
    private static readonly Action<Listing_Standard> switchCard = SwitchCard;
    private static readonly Action<Listing_Standard> borderCard = BorderCard;
    private static readonly Action<Listing_Standard> indicatorCard = IndicatorCard;
    private static readonly Func<float, string> pixels = Pixels;
    private static readonly Func<float, string> percent = SettingsCards.Percent;
    private static readonly Action<float> setWidth = v => AlertMod.Settings.borderWidth = Mathf.RoundToInt(v);
    private static readonly Action<float> setOpacity = v => AlertMod.Settings.borderOpacity = v;
    private static readonly Func<List<ChoiceSection>> styleChoices = StyleChoices;
    private static readonly Func<List<ChoiceSection>> indicatorChoices = IndicatorChoices;

    private static Vector2 leftScroll;
    private static float leftHeight;
    private static Vector2 rightScroll;
    private static float rightHeight;
    private static readonly string?[] pixelsText = new string?[AlertBorder.MaxWidth + 1];

    private static AlertSettings Settings => AlertMod.Settings;

    static CoreSettingsPage()
    {
        AlertMod.ThemedPage = Draw;
        SettingsWindow.UseTheme(AlertMod.Instance);
    }

    private static void Draw(Rect rect)
    {
        float half = Mathf.Floor((rect.width - Gap) / 2f);
        try
        {
            leftHeight = cards.Column(new Rect(rect.x, rect.y, half, rect.height), ref leftScroll, leftHeight, leftCards);
            rightHeight = cards.Column(new Rect(rect.xMax - half, rect.y, half, rect.height), ref rightScroll, rightHeight, rightCards);
        }
        finally
        {
            Theme.CloseScrolls();
            Theme.Reset();
        }
        cards.Finish();
    }

    private static float LeftCards(float y, float width) => cards.Card(y, width, SwitchKey, SwitchTex, SettingsText.switchTitle, Settings.SwitchesAreDefault ? SettingsText.allOn : SettingsText.changed, switchCard);

    private static float RightCards(float y, float width)
    {
        string borderSummary = !Settings.border ? SettingsText.indicatorOff : Settings.borderStyle == BorderStyle.Glow ? SettingsText.borderGlow : SettingsText.borderSolid;
        y = cards.Card(y, width, BorderKey, BorderTex, SettingsText.borderTitle, borderSummary, borderCard);
        return cards.Card(y + SettingsCards.CardGap, width, IndicatorKey, IndicatorTex, SettingsText.indicatorTitle, IndicatorName(Settings.indicator), indicatorCard);
    }

    private static void SwitchCard(Listing_Standard listing)
    {
        listing.ColumnWidth -= 2f;
        AlertSettings settings = Settings;
        SettingsCards.Tick(listing, SettingsText.areas, ref settings.areas, "");
        SettingsCards.Tick(listing, SettingsText.schedules, ref settings.schedules, "");
        SettingsCards.Tick(listing, SettingsText.work, ref settings.work, "");
        SettingsCards.Tick(listing, SettingsText.apparel, ref settings.apparel, "");
        SettingsCards.Tick(listing, SettingsText.food, ref settings.food, "");
        SettingsCards.Tick(listing, SettingsText.drugs, ref settings.drugs, "");
        SettingsCards.Tick(listing, SettingsText.reading, ref settings.reading, "");
        SettingsCards.Tick(listing, SettingsText.hostility, ref settings.hostility, "");
        SettingsCards.Tick(listing, SettingsText.animals, ref settings.animals, "");
        bool biotech = ModsConfig.BiotechActive;
        SettingsCards.Tick(listing, null, Theme.TextDim, SettingsText.mechanoids, ref settings.mechanoids, biotech ? "" : SettingsText.mechanoidsBiotech, biotech);
        SettingsCards.Tick(listing, ArrivalTex, Theme.TextDim, SettingsText.newArrivals, ref settings.newArrivals, SettingsText.newArrivalsTip, true);
        if (SettingsCards.ResetButton(listing, SettingsText.reset, !settings.SwitchesAreDefault, SettingsText.resetTip, SettingsText.resetNothing)) settings.ResetSwitches();
    }

    private static void BorderCard(Listing_Standard listing)
    {
        listing.ColumnWidth -= 2f;
        AlertSettings settings = Settings;
        SettingsCards.Tick(listing, BorderTex, Theme.TextDim, SettingsText.border, ref settings.border, "", true);
        bool on = settings.border;
        bool glow = settings.borderStyle == BorderStyle.Glow;
        string style = glow ? SettingsText.borderGlow : SettingsText.borderSolid;
        if (on)
        {
            cards.Slider(listing, SettingsText.borderWidthName, "", settings.borderWidth, AlertBorder.MinWidth, AlertBorder.MaxWidth, 1f, pixels, AlertBorder.DefaultWidth, setWidth);
            cards.Slider(listing, SettingsText.borderOpacityName, "", settings.borderOpacity, AlertBorder.MinOpacity, 1f, 0.05f, percent, AlertBorder.DefaultOpacity, setOpacity);
            Rect line = listing.GetRect(SettingsCards.LineHeight);
            listing.Gap(2f);
            cards.Dropdown(line, SettingsText.borderStyleName, style, BorderTex, "", styleChoices);
        }
        else
        {
            InertSlider(listing, SettingsText.borderWidthName, settings.borderWidth, AlertBorder.MinWidth, AlertBorder.MaxWidth, pixels);
            InertSlider(listing, SettingsText.borderOpacityName, settings.borderOpacity, AlertBorder.MinOpacity, 1f, percent);
            InertDropdown(listing, SettingsText.borderStyleName, style);
        }
        SettingsCards.Tick(listing, null, Theme.TextDim, SettingsText.borderPulse, ref settings.borderPulse, !on ? SettingsText.borderNeedsBorder : glow ? "" : SettingsText.borderPulseNeedsGlow, on && glow);
        if (SettingsCards.ResetButton(listing, SettingsText.reset, !settings.BorderIsDefault, SettingsText.resetTip, SettingsText.resetNothing)) settings.ResetBorder();
    }

    // Drawn faded; the slider's result is discarded
    private static void InertSlider(Listing_Standard listing, string name, float value, float min, float max, Func<float, string> text)
    {
        float top = listing.CurHeight;
        float opacity = Theme.Opacity;
        Rect reset;
        Theme.Opacity = opacity * Inert;
        GUI.color = Faces.Fade(Color.white, Inert);
        try
        {
            SettingsCards.SliderLine(listing, name, "", value, min, max, 0f, text, out reset);
        }
        finally
        {
            GUI.color = Color.white;
            Theme.Opacity = opacity;
        }
        CoreWidgets.IconButton(reset, CoreWidgets.ResetTex, null, null, false, null, false, 14f);
        CoreWidgets.Tip(new Rect(reset.xMax - listing.ColumnWidth, top, listing.ColumnWidth, SettingsCards.LineHeight), name, SettingsText.borderNeedsBorder);
    }

    private static void InertDropdown(Listing_Standard listing, string name, string current)
    {
        Rect line = listing.GetRect(SettingsCards.LineHeight);
        listing.Gap(2f);
        Theme.Label(SettingsCards.NameOf(line), name, TextAnchor.MiddleLeft, Faces.Fade(Theme.TextBright, Inert));
        Rect control = SettingsCards.ControlOf(line);
        CoreWidgets.Button(control, current, BorderTex, null, false);
        CoreWidgets.DrawIcon(new Rect(control.xMax - 20f, Mathf.Round(control.center.y - 6f), 12f, 12f), CoreWidgets.ExpandedTex, Faces.Fade(Theme.TextDim, Inert));
        CoreWidgets.Tip(line, name, SettingsText.borderNeedsBorder);
    }

    private static void IndicatorCard(Listing_Standard listing)
    {
        listing.ColumnWidth -= 2f;
        AlertSettings settings = Settings;
        Rect line = listing.GetRect(SettingsCards.LineHeight);
        listing.Gap(2f);
        cards.Dropdown(line, SettingsText.indicatorTitle, IndicatorName(settings.indicator), IndicatorTex, "", indicatorChoices);
        SettingsCards.Tick(listing, WarningTex, Theme.TextDim, SettingsText.tabMarker, ref settings.tabMarker, SettingsText.tabMarkerTip, true);
        SettingsCards.Tick(listing, SoundTex, Theme.TextDim, SettingsText.sound, ref settings.sound, "", true);
        SettingsCards.Tick(listing, MessageTex, Theme.TextDim, SettingsText.message, ref settings.message, "", true);
        if (SettingsCards.ResetButton(listing, SettingsText.reset, !settings.IndicatorIsDefault, SettingsText.resetTip, SettingsText.resetNothing)) settings.ResetIndicator();
    }

    private static string IndicatorName(IndicatorStyle style) => style switch
    {
        IndicatorStyle.Notification => SettingsText.indicatorNotification,
        IndicatorStyle.Off => SettingsText.indicatorOff,
        _ => SettingsText.indicatorBanner
    };

    private static string Pixels(float value)
    {
        int shown = Mathf.Clamp(Mathf.RoundToInt(value), 0, AlertBorder.MaxWidth);
        return pixelsText[shown] ??= "ColonyAlert_SettingPixels".Translate(shown);
    }

    private static List<ChoiceSection> StyleChoices()
    {
        ChoiceSection section = new ChoiceSection();
        section.items.Add(StyleItem(BorderStyle.Solid, SettingsText.borderSolid));
        section.items.Add(StyleItem(BorderStyle.Glow, SettingsText.borderGlow));
        return new List<ChoiceSection> { section };
    }

    private static ChoiceItem StyleItem(BorderStyle style, string label) => new ChoiceItem
    {
        label = label,
        tick = true,
        on = Settings.borderStyle == style,
        action = () => Settings.borderStyle = style
    };

    private static List<ChoiceSection> IndicatorChoices()
    {
        ChoiceSection section = new ChoiceSection();
        foreach (IndicatorStyle style in new[] { IndicatorStyle.Banner, IndicatorStyle.Notification, IndicatorStyle.Off })
        {
            IndicatorStyle chosen = style;
            section.items.Add(new ChoiceItem
            {
                label = IndicatorName(style),
                tick = true,
                on = Settings.indicator == style,
                action = () => Settings.indicator = chosen
            });
        }
        return new List<ChoiceSection> { section };
    }
}
