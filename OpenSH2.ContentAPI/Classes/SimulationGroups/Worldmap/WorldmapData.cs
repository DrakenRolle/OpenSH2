using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap
{
    public class WorldmapData
    {
        public TileMap TileMap;
        public List<IWorldMapAsset> AllMapAssets;

        public List<T> SearchMapAssetsByType<T>(Func<T, bool> action) where T : IWorldMapAsset
        {
            List<T> retVal = new List<T>();
            return retVal.Where(action).ToList();
        }
    }
}
