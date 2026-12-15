using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups
{
    /// <summary>
    /// Super Interface for Generic Simulation Invoke. 50/50 Chance this class could also be named IHallucinating :D
    /// </summary>
    public interface ISimulating
    {
        public event EventHandler<EventArgs> OnSimulation;
        public event EventHandler<EventArgs> OnSimulationStart;
        /// <summary>
        /// Not sure bout this bad boi here. Because this could give Content Possibilities to react on their own Shutdown. Not good Idea. Or it will made sure the ISimulating Object is securely nulled at Ending Stage. 
        /// </summary>
        public event EventHandler<EventArgs> OnSimulationStop;
    }
}
