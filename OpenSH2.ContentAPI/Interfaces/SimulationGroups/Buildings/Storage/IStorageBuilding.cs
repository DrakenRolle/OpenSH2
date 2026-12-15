using OpenSH2.ContentAPI.Classes.SimulationGroups.Buildings.Food;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings.Storage
{
    public interface IStorageBuilding : IBuildingBase
    {
        public List<IBaseItemType> AllowedItemTypes { get; set; }

        /// <summary>
        /// For Simulation Purposes we only need the Maximum Storage Size. In Example the Stacks as they exist in the granary just display. So should the simlulation keep it. 
        /// </summary>
        public int StorageSize { get; set; }

        /// <summary>
        /// Idea is this way we can represent the Diffrent Stacks in Granary or Stockpile like only Wood or Only Stone and so on.
        /// </summary>
        public List<StorageContainer> StorageContainers { get; set; }
    }

    public class StorageContainer
    {

        public int StorageContainerSize { get; set; }
        
        public int StorageContainerContent {  get; set; }

        public IBaseItemType StorageContainerItemType { get; set; }
    }
}
