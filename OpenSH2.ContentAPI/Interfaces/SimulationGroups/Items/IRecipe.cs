using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items
{
    public interface IRecipe
    {

        public List<IBaseItemType> RecipeItems { get; set; }
        public List<IBaseItemType> OutputItems { get; set; }
        public int CurrentCooldown { get; set; }
    }
}
