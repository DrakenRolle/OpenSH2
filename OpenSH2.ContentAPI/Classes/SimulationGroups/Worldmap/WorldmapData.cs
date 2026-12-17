using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap
{
    public class WorldmapData : Simulation
    {
        public TileMap TileMap;

        /// <summary>
        /// Everything that kinda gets drawn ontop of Tilemap Draw Data, like height or ground texture
        /// </summary>
        public List<IWorldMapAsset> AllMapAssets;

        /// <summary>
        /// All the AIs,Village AI or Players active on the Worldmap.
        /// </summary>
        public List<GameActor> GameSessionActors { get; set; } = new List<GameActor>();


        public WorldmapData(List<GameActor> _actors)
        {
            GameSessionActors = _actors;
        }



        public List<T> SearchMapAssetsByType<T>(Func<T, bool> action) where T : IWorldMapAsset
        {
            List<T> retVal = new List<T>();
            return retVal.Where(action).ToList();
        }


    }
}
