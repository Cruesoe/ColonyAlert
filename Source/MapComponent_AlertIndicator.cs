using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace ColonyAlert
{
    /// <summary>Draws the alert indicator after thing overlays, so it sits on top of pawn labels.</summary>
    public class MapComponent_AlertIndicator : MapComponent
    {
        public MapComponent_AlertIndicator(Map map) : base(map)
        {
        }

        public override void MapComponentOnGUI()
        {
            if (Event.current.type == EventType.Repaint && WorldRendererUtility.DrawingMap)
            {
                Current.Game.GetComponent<GameComponent_Alert>()?.DrawIndicatorIfActive();
            }
        }
    }
}
