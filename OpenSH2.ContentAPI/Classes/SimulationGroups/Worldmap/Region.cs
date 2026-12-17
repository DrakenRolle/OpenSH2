using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc;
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
        public RegionActor Owner {  get; set; }
        public List<IBuildingBase> BuildingsInRegion { get; set; }
        public List<IVillagerBase> VillagersInRegion { get; set; }
    }
}
