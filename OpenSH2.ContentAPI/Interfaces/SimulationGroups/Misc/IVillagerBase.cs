using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc
{
    public interface IVillagerBase : IMovableAsset,INonControllableBehavior, IAnimateable
    {
        public bool IsDead {  get; set; }
    }
}
