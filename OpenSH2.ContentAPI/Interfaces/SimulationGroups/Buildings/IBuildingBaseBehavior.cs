using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings
{
    public interface IBuildingBaseBehavior : IBaseAssetBehaviorScript, ISimulating
    {
        /// <summary>
        /// This is to check for Multiplayer if we need this Property at all. But quite Possible especially regarding animation on host and client side
        /// </summary>
        public IPlayingActor Owner { get; set; }

        public event EventHandler<EventArgs> Placed;
        public event EventHandler<EventArgs> Destroyed;

        /// <summary>
        /// Not needed right now but i had the Idea, that Stronghold Buildings Could construct themself in a fast matter similar to how manor lord does it but less detaile
        /// The Eventargs are simplified. Later idea could be coupling EventArgs Types and ArgumentValues to certain Animations. Like when Constructing with ProgressStep = 3; gets invoked the Animation for this step gets played. This makes playing animations super easy
        /// The Data Bindings for this have to be put into the json probably. Could be code to i guess dont know. 
        /// </summary>
        public event EventHandler<EventArgs> Constructing;

        /// <summary>
        /// Simulation trigger. What could be important at Eventargs. Probably some kind of Building Meta Data.
        /// </summary>
        public event EventHandler<EventArgs> Updated;

        
    }
}
