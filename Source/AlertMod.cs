using UnityEngine;
using Verse;

namespace ColonyAlert
{
    public class AlertMod : Mod
    {
        public static AlertSettings Settings = null!;
        public static AlertMod Instance = null!;
        // Set by the UI Rethemed add-on; cleared for the session if it throws
        public static System.Action<Rect>? ThemedPage;

        private const float SubIndent = 24f;
        private const float SliderRowHeight = 30f;
        private const float SliderLabelPct = 0.45f;

        // Slider labels, rebuilt only when their value changes
        private static string widthLabel = "", opacityLabel = "";
        private static int widthLabelValue = -1;
        private static float opacityLabelValue = -1f;

        public AlertMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<AlertSettings>();
            Instance = this;
        }

        private static void DrawThemed(Rect inRect)
        {
            try
            {
                ThemedPage!(inRect);
            }
            catch (System.Exception ex)
            {
                ThemedPage = null;
                Log.Error("[Colony Alert] The UI Rethemed settings page failed and the vanilla page is used for this session: " + ex);
            }
        }

        public override string SettingsCategory() => "Colony Alert";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            SettingsText.Load();
            if (ThemedPage != null)
            {
                DrawThemed(inRect);
                return;
            }
            Listing_Standard listing = new Listing_Standard();
            listing.ColumnWidth = (inRect.width - Listing.ColumnSpacing) / 2f;
            listing.Begin(inRect);

            listing.Label(SettingsText.switchHeader);
            listing.CheckboxLabeled(SettingsText.areas, ref Settings.areas);
            listing.CheckboxLabeled(SettingsText.schedules, ref Settings.schedules);
            listing.CheckboxLabeled(SettingsText.work, ref Settings.work);
            listing.CheckboxLabeled(SettingsText.apparel, ref Settings.apparel);
            listing.CheckboxLabeled(SettingsText.food, ref Settings.food);
            listing.CheckboxLabeled(SettingsText.drugs, ref Settings.drugs);
            listing.CheckboxLabeled(SettingsText.reading, ref Settings.reading);
            listing.CheckboxLabeled(SettingsText.hostility, ref Settings.hostility);
            listing.CheckboxLabeled(SettingsText.animals, ref Settings.animals);
            CheckboxRow(listing, 0f, SettingsText.mechanoids, ref Settings.mechanoids, !ModsConfig.BiotechActive, SettingsText.mechanoidsBiotech);
            listing.CheckboxLabeled(SettingsText.newArrivals, ref Settings.newArrivals, SettingsText.newArrivalsTip);

            listing.NewColumn();
            listing.Label(SettingsText.displayHeader);
            listing.CheckboxLabeled(SettingsText.border, ref Settings.border);
            // Pulse applies to the glow only.
            bool noBorder = !Settings.border;
            if (Settings.borderWidth != widthLabelValue)
            {
                widthLabelValue = Settings.borderWidth;
                widthLabel = "ColonyAlert_SettingBorderWidth".Translate(widthLabelValue);
            }
            Settings.borderWidth = Mathf.RoundToInt(SliderRow(listing, widthLabel, Settings.borderWidth, AlertBorder.MinWidth, AlertBorder.MaxWidth, 1f, noBorder));
            if (Settings.borderOpacity != opacityLabelValue)
            {
                opacityLabelValue = Settings.borderOpacity;
                opacityLabel = "ColonyAlert_SettingBorderOpacity".Translate(opacityLabelValue.ToStringPercent());
            }
            Settings.borderOpacity = SliderRow(listing, opacityLabel, Settings.borderOpacity, AlertBorder.MinOpacity, 1f, 0.05f, noBorder);
            LabelRow(listing, SettingsText.borderStyle, noBorder);
            if (listing.RadioButton(SettingsText.borderSolid, Settings.borderStyle == BorderStyle.Solid, SubIndent * 2f, noBorder ? SettingsText.borderNeedsBorder : null, null, noBorder))
            {
                Settings.borderStyle = BorderStyle.Solid;
            }
            if (listing.RadioButton(SettingsText.borderGlow, Settings.borderStyle == BorderStyle.Glow, SubIndent * 2f, noBorder ? SettingsText.borderNeedsBorder : null, null, noBorder))
            {
                Settings.borderStyle = BorderStyle.Glow;
            }
            CheckboxRow(listing, SubIndent, SettingsText.borderPulse, ref Settings.borderPulse, noBorder || Settings.borderStyle != BorderStyle.Glow, noBorder ? SettingsText.borderNeedsBorder : SettingsText.borderPulseNeedsGlow);

            listing.Gap();
            listing.Label(SettingsText.indicator);
            if (listing.RadioButton(SettingsText.indicatorBanner, Settings.indicator == IndicatorStyle.Banner, SubIndent))
            {
                Settings.indicator = IndicatorStyle.Banner;
            }
            if (listing.RadioButton(SettingsText.indicatorNotification, Settings.indicator == IndicatorStyle.Notification, SubIndent))
            {
                Settings.indicator = IndicatorStyle.Notification;
            }
            if (listing.RadioButton(SettingsText.indicatorOff, Settings.indicator == IndicatorStyle.Off, SubIndent))
            {
                Settings.indicator = IndicatorStyle.Off;
            }
            listing.CheckboxLabeled(SettingsText.tabMarker, ref Settings.tabMarker, SettingsText.tabMarkerTip);
            listing.CheckboxLabeled(SettingsText.sound, ref Settings.sound);
            listing.CheckboxLabeled(SettingsText.message, ref Settings.message);
            listing.End();
        }

        private static void CheckboxRow(Listing_Standard listing, float indent, string? label, ref bool value, bool disabled, string? disabledTip)
        {
            Rect row = listing.GetRect(Text.LineHeight);
            listing.Gap(listing.verticalSpacing);
            row.xMin += indent;
            Widgets.CheckboxLabeled(row, label, ref value, disabled);
            if (disabled)
            {
                TooltipHandler.TipRegion(row, disabledTip);
            }
        }

        private static void LabelRow(Listing_Standard listing, string? label, bool disabled)
        {
            Rect row = listing.GetRect(Text.LineHeight);
            listing.Gap(listing.verticalSpacing);
            row.xMin += SubIndent;
            GUI.color = disabled ? Widgets.InactiveColor : Color.white;
            Widgets.Label(row, label);
            GUI.color = Color.white;
            if (disabled)
            {
                TooltipHandler.TipRegion(row, SettingsText.borderNeedsBorder);
            }
        }

        private static float SliderRow(Listing_Standard listing, string label, float value, float min, float max, float roundTo, bool disabled)
        {
            Rect row = listing.GetRect(SliderRowHeight);
            listing.Gap(listing.verticalSpacing);
            row.xMin += SubIndent;
            GUI.color = disabled ? Widgets.InactiveColor : Color.white;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(row.LeftPart(SliderLabelPct), label);
            Text.Anchor = TextAnchor.UpperLeft;
            float result = Widgets.HorizontalSlider(row.RightPart(1f - SliderLabelPct), value, min, max, middleAlignment: true, roundTo: roundTo);
            GUI.color = Color.white;
            if (disabled)
            {
                TooltipHandler.TipRegion(row, SettingsText.borderNeedsBorder);
                return value;
            }
            return result;
        }
    }
}
