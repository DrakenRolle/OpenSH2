using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap
{
    /// <summary>
    /// Yes this is a bit far fetched at first. But this way we can make sure, Modders needing access to such stuff dont have to ref on Unity or Core Data. Because this should run for itself.
    /// </summary>
    public class TileMap
    {
        /// <summary>
        /// Simple data for now. Added it so i can properly represent Buildings Data
        /// </summary>
        public List<Tile> AllTiles { get; set; } = new List<Tile>();

        public KeyValuePair<int,int> Worldmap = new KeyValuePair<int,int>();
    }
}
