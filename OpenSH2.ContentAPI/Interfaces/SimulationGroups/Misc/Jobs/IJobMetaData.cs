using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc.Jobs
{
    public interface IJobMetaData<T> where T : IRecipe
    {

        public string Name { get; set; }
        public List<T> PossibleRecipies { get; set; }
        
    }
}
