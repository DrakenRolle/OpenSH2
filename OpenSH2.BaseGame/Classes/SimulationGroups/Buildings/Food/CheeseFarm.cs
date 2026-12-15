using OpenSH2.ContentAPI.Classes.SimulationGroups.Buildings.Food;
using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc.Jobs;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.BaseGame.Classes.SimulationGroups.Buildings.Food
{
    /// <summary>
    /// This is the behavior Script for the Cheese Building. The JobType Generic gets filled by the JSON Loader. The loads all the diffrent Jobs beforehand. 
    /// </summary>
    /// <typeparam name="JobType"></typeparam>
    public class CheeseFarm<JobType> : BaseFoodBuilding<JobType> where JobType : IJob
    {
        
        public CheeseFarm(IPlayingActor _owner) : base(_owner)
        {
           
        }

    }
}
