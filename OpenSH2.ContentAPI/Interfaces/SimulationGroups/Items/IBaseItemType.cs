using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items
{
    public interface IBaseItemType : IBaseAssetBehaviorScript
    {
        public string ItemName { get; set; }
        public bool canBeTraded { get; set; }
        public bool allowedTrading { get; set; }

    }
}
