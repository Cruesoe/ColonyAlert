using Verse;

namespace ColonyAlert
{
    public class AlertSettings : ModSettings
    {
        public bool areas = true;
        public bool schedules = true;
        public bool work = true;
        public bool apparel = true;
        public bool food = true;
        public bool drugs = true;
        public bool reading = true;
        public bool hostility = true;
        public bool animals = true;
        public bool mechanoids = true;
        public bool newArrivals = true;
        public bool border = true;
        public int borderWidth = AlertBorder.DefaultWidth;
        public float borderOpacity = AlertBorder.DefaultOpacity;
        public BorderStyle borderStyle = BorderStyle.Solid;
        public bool borderPulse = true;
        public IndicatorStyle indicator = IndicatorStyle.Banner;
        public bool tabMarker = true;
        public bool sound = true;
        public bool message = true;

        public bool SwitchesAreDefault => areas && schedules && work && apparel && food && drugs && reading && hostility && animals && mechanoids && newArrivals;

        public bool BorderIsDefault => border && borderWidth == AlertBorder.DefaultWidth && borderOpacity == AlertBorder.DefaultOpacity && borderStyle == BorderStyle.Solid && borderPulse;

        public bool IndicatorIsDefault => indicator == IndicatorStyle.Banner && tabMarker && sound && message;

        public void ResetSwitches()
        {
            areas = schedules = work = apparel = food = drugs = reading = hostility = animals = mechanoids = newArrivals = true;
        }

        public void ResetBorder()
        {
            border = true;
            borderWidth = AlertBorder.DefaultWidth;
            borderOpacity = AlertBorder.DefaultOpacity;
            borderStyle = BorderStyle.Solid;
            borderPulse = true;
        }

        public void ResetIndicator()
        {
            indicator = IndicatorStyle.Banner;
            tabMarker = sound = message = true;
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref areas, "areas", true);
            Scribe_Values.Look(ref schedules, "schedules", true);
            Scribe_Values.Look(ref work, "work", true);
            Scribe_Values.Look(ref apparel, "apparel", true);
            Scribe_Values.Look(ref food, "food", true);
            Scribe_Values.Look(ref drugs, "drugs", true);
            Scribe_Values.Look(ref reading, "reading", true);
            Scribe_Values.Look(ref hostility, "hostility", true);
            Scribe_Values.Look(ref animals, "animals", true);
            Scribe_Values.Look(ref mechanoids, "mechanoids", true);
            Scribe_Values.Look(ref newArrivals, "newArrivals", true);
            Scribe_Values.Look(ref border, "border", true);
            Scribe_Values.Look(ref borderWidth, "borderWidth", AlertBorder.DefaultWidth);
            Scribe_Values.Look(ref borderOpacity, "borderOpacity", AlertBorder.DefaultOpacity);
            Scribe_Values.Look(ref borderStyle, "borderStyle", BorderStyle.Solid);
            Scribe_Values.Look(ref borderPulse, "borderPulse", true);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                borderWidth = UnityEngine.Mathf.Clamp(borderWidth, AlertBorder.MinWidth, AlertBorder.MaxWidth);
                borderOpacity = UnityEngine.Mathf.Clamp(borderOpacity, AlertBorder.MinOpacity, 1f);
            }
            Scribe_Values.Look(ref indicator, "indicator", IndicatorStyle.Banner);
            // Settings saved before the indicator choice had only a banner on/off switch
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                bool banner = true;
                Scribe_Values.Look(ref banner, "banner", true);
                if (!banner && indicator == IndicatorStyle.Banner)
                {
                    indicator = IndicatorStyle.Off;
                }
            }
            Scribe_Values.Look(ref tabMarker, "tabMarker", true);
            Scribe_Values.Look(ref sound, "sound", true);
            Scribe_Values.Look(ref message, "message", true);
        }
    }
}
