using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap
{
    public class Region
    {
        public List<Tile> RegionTiles { get; set; }
        public bool IsPlayable { get; set; }   
        
        /// <summary>
        /// TODO: 
        /// </summary>
        public IPlayingActor Owner {  get; set; }

    }
}
