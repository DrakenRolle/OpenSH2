using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces
{
    /// <summary>
    /// Super Interface for Generic Simulation Invoke. 50/50 Chance this class could also be named IHallucinating :D
    /// </summary>
    public interface ISimulating
    {
        /// <summary>
        /// The Actions based on Simulation Data. Like Stonequarry start timer 10 Seconds, then give Player, Rock, then Go to Church or something like that
        /// To make this also Visually happening you have to implement the IAnimateable Interface and its functionallity.
        /// </summary>
        public List<IBehaviorAction> ActionSteps { get; set; }

        /// <summary>
        /// Need to add here some kind of Counter whatever as EventArgs....
        /// </summary>
        public event EventHandler<EventArgs> OnSimulation;
        public event EventHandler<EventArgs> OnSimulationStart;
        /// <summary>
        /// Not sure bout this bad boi here. Because this could give Content Possibilities to react on their own Shutdown. Not good Idea. Or it will made sure the ISimulating Object is securely nulled at Ending Stage. 
        /// </summary>
        public event EventHandler<EventArgs> OnSimulationStop;
    }
}
