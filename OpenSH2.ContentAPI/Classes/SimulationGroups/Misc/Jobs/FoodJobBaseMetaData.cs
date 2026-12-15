using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc.Jobs;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Misc.Jobs
{
    public class FoodJobBaseMetaData<T> : IJobMetaData<T> where T : IRecipe
    {
        public string Name { get ; set ; }
        public List<T> PossibleRecipies { get; set; }

        public FoodJobBaseMetaData(string _name,List<T> recipes)
        {
            Name = _name;
            PossibleRecipies = recipes;
        }
    }
}
