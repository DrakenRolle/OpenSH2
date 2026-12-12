using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings
{
    public interface IProductionBuilding
    {
        public event EventHandler<EventArgs> CanGetHarvested;
        public event EventHandler<EventArgs> StartingHarvest;
        public event EventHandler<EventArgs> EndingHarvest;
        public event EventHandler<EventArgs> CancelHarvest; //<-- In mind for when Building gets destroyed he should cancel the Harvesting Animations. 

    }
}
