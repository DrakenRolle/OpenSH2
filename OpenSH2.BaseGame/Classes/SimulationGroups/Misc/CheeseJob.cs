using OpenSH2.ContentAPI.Classes.SimulationGroups.Misc;
using OpenSH2.ContentAPI.Classes.SimulationGroups.Misc.Jobs;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc.Jobs;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.BaseGame.Classes.SimulationGroups.Misc
{
    public class CheeseJob<Recipe> : FoodJobBaseMetaData<Recipe> where Recipe : IRecipe
    {
        public CheeseJob(List<Recipe> _recipes) : base("Cheese Recipe", _recipes)
        {

        }
    }
}
