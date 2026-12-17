using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap
{
    /// <summary>
    /// I Think Naturally an actor is also Simulated in Game World i guess.
    /// </summary>
    public interface  IActor
    {
        /// <summary>
        /// Player placed Building, sent troops, interacted with a Building, Same with AI Lord or a Village Keeper whenever they do something.
        /// </summary>
        public event EventHandler<EventArgs> InteractionHappend;
    }
}
