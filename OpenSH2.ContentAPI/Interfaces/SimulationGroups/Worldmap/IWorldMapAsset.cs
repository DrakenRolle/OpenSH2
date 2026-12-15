using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap
{
    public interface IWorldMapAsset : IWorldInteractable
    {
        /// <summary>
        /// Describes a object placed on the Worldmap. Units on the other hand have to be cleared how exactly they behave. This is important at this place, because the SaveGame most likely will store Data of IWorldMapAsset Type for Save Game. 
        /// So depending on the Unit Representation Solution we will have to implement diffrent Storage. Probably some kind of Dependency Injection if the WorldmapAsset is a Unit/Flow Moving in example Units, Peasents  or Static like Rocks or Buildings
        /// </summary>
        public Tile Position { get; set; }
        
        public List<Tile> Blocked { get; set; }

    }
}
