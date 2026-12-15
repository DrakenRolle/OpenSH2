using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap
{
    /// <summary>
    /// Can be Player, Can be AI Lord. Basicly just the Owning Character. But not in Example the Village Autobuilder. IOwnerData basicly defines anyone who can capture Regions.
    /// </summary>
    public interface IOwnerData
    {

        public event EventHandler<EventArgs> PlaceBuilding;
        public event EventHandler<EventArgs> DestroyBuilding;

        /// <summary>
        /// Needs to be here for like Transport Wagons, Storage, Weaponsmaker to select what type. Extension of base game could be taxation rate for villages
        /// Args should contain info if home region or village Building. This is only the Event for Buildings a player owns not general World Buildings.
        /// </summary>
        public event EventHandler<EventArgs> InteractBuilding;

        /// <summary>
        /// TODO: Eventargs should contain the Region he just lost
        /// </summary>
        public event EventHandler<EventArgs> LostRegion;

        /// <summary>
        /// Same Eventargs thing
        /// </summary>
        public event EventHandler<EventArgs> GainedRegion;



    }
}
