using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap
{
    /// <summary>
    /// Can be Player or AI or Villages. IPlayingActor basicly defines anyone who can capture Regions, Recruit Troops (This TODO Interface for Recruting, Building, etc. Capabilities) 
    /// </summary>
    public interface IPlayingActor
    {
        public event EventHandler<EventArgs> PlaceBuilding;
        public event EventHandler<EventArgs> DestroyBuilding;
    }
}
