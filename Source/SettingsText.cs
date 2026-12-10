using Verse;

namespace ColonyAlert
{
    // Settings page text, translated on first draw and kept for the session
    public static class SettingsText
    {
        public static bool loaded;
        public static string switchHeader = "", areas = "", schedules = "", work = "", apparel = "", food = "", drugs = "", reading = "", hostility = "", animals = "";
        public static string mechanoids = "", mechanoidsBiotech = "", newArrivals = "", newArrivalsTip = "", displayHeader = "", border = "", borderStyle = "";
        public static string borderSolid = "", borderGlow = "", borderPulse = "", borderNeedsBorder = "", borderPulseNeedsGlow = "";
        public static string indicator = "", indicatorBanner = "", indicatorNotification = "", indicatorOff = "", tabMarker = "", tabMarkerTip = "", sound = "", message = "";
        public static string switchTitle = "", borderTitle = "", indicatorTitle = "", borderStyleName = "", borderWidthName = "", borderOpacityName = "";
        public static string allOn = "", changed = "", reset = "", resetTip = "", resetNothing = "";

        public static void Load()
        {
            if (loaded)
            {
                return;
            }
            loaded = true;
            switchHeader = "ColonyAlert_SettingsSwitch".Translate();
            areas = "ColonyAlert_SettingAreas".Translate();
            schedules = "ColonyAlert_SettingSchedules".Translate();
            work = "ColonyAlert_SettingWork".Translate();
            apparel = "ColonyAlert_SettingApparel".Translate();
            food = "ColonyAlert_SettingFood".Translate();
            drugs = "ColonyAlert_SettingDrugs".Translate();
            reading = "ColonyAlert_SettingReading".Translate();
            hostility = "ColonyAlert_SettingHostility".Translate();
            animals = "ColonyAlert_SettingAnimals".Translate();
            mechanoids = "ColonyAlert_SettingMechanoids".Translate();
            mechanoidsBiotech = "ColonyAlert_SettingMechanoidsBiotech".Translate();
            newArrivals = "ColonyAlert_SettingNewArrivals".Translate();
            newArrivalsTip = "ColonyAlert_SettingNewArrivalsTip".Translate();
            displayHeader = "ColonyAlert_SettingsDisplay".Translate();
            border = "ColonyAlert_SettingBorder".Translate();
            borderStyle = "ColonyAlert_SettingBorderStyle".Translate();
            borderSolid = "ColonyAlert_SettingBorderStyleSolid".Translate();
            borderGlow = "ColonyAlert_SettingBorderStyleGlow".Translate();
            borderPulse = "ColonyAlert_SettingBorderPulse".Translate();
            borderNeedsBorder = "ColonyAlert_SettingBorderNeedsBorder".Translate();
            borderPulseNeedsGlow = "ColonyAlert_SettingBorderPulseNeedsGlow".Translate();
            indicator = "ColonyAlert_SettingIndicator".Translate();
            indicatorBanner = "ColonyAlert_SettingIndicatorBanner".Translate();
            indicatorNotification = "ColonyAlert_SettingIndicatorNotification".Translate();
            indicatorOff = "ColonyAlert_SettingIndicatorOff".Translate();
            tabMarker = "ColonyAlert_SettingTabMarker".Translate();
            tabMarkerTip = "ColonyAlert_SettingTabMarkerTip".Translate();
            sound = "ColonyAlert_SettingSound".Translate();
            message = "ColonyAlert_SettingMessage".Translate();
            switchTitle = "ColonyAlert_SettingsSwitchTitle".Translate();
            borderTitle = "ColonyAlert_SettingsBorderTitle".Translate();
            indicatorTitle = "ColonyAlert_SettingsIndicatorTitle".Translate();
            borderStyleName = "ColonyAlert_SettingBorderStyleName".Translate();
            borderWidthName = "ColonyAlert_SettingBorderWidthName".Translate();
            borderOpacityName = "ColonyAlert_SettingBorderOpacityName".Translate();
            allOn = "ColonyAlert_SettingsAllOn".Translate();
            changed = "ColonyAlert_SettingsChanged".Translate();
            reset = "ColonyAlert_SettingsReset".Translate();
            resetTip = "ColonyAlert_SettingsResetTip".Translate();
            resetNothing = "ColonyAlert_SettingsResetNothing".Translate();
        }
    }
}
