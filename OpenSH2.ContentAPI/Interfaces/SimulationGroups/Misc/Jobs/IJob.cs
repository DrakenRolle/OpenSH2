using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc.Jobs
{
    public interface IJob
    {
        public List<IVillagerBase> WorkingOnJob { get; set; }
        public IJobMetaData JobTypeData { get; set; }      
        
        //@TODO here implement EventArgs with RecipeData. Question is how to schedule diffrent Recipes against each other. Like First in First out? Like in example the Fish Pond.
        //There are kinda 2 Counters: Fish ready to Harvest and Goose Ready to Harvest. And when those events happen the game should put those Actions into the Villagers iSimulation Action Pool.
        //As soon as the Villager Starting the the Job one by one this event should be thrown with the Info what Recipe gets crafted right now.
    }
}
