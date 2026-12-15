using OpenSH2.ContentAPI.Classes.SimulationGroups;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IAnimateable
    {
        /// <summary>
        /// Contains all Animations. The Action Datatype is a placeholder for now. The Current Question is how to determine when to execute which Animation. 
        /// Best Solution i would prefer would be via the Action Steps executing those Animations
        /// </summary>
        public List<AnimationMetaData> Animations { get; set; }

        public 
    }
}
