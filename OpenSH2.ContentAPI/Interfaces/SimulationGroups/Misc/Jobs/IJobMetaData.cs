using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc.Jobs
{
    /// <summary>
    /// A Job Represents the Recipes Possible from a Building and how they behave
    /// But not sure on the necessity of this. SOmehow this whole construct sounds off...
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IJobMetaData<T> where T : IRecipe
    {

        public string Name { get; set; }
        public List<T> PossibleRecipies { get; set; }
        
    }
}
