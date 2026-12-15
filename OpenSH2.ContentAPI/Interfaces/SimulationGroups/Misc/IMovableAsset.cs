using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc
{
    /// <summary>
    /// Not sure about this Naming Scheme. IMoving is to stupid, IMovingEntity is symantically not fitting to the Other data Structures.
    /// IMovingAsset is some kind of in the Middle. 
    /// </summary>
    public interface IMovableAsset
    {
        public bool IsMoving { get; }
        public void MoveAssetToPos(Vector2 pos);
        public void TurnAsset(Vector2 rotation);
    }
}
