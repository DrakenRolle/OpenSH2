using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap
{
    public interface IWorldMapAsset : IWorldInteractable
    {
        public Tile Position { get; set; }
        
        public List<Tile> Blocked { get; set; }

    }
}
