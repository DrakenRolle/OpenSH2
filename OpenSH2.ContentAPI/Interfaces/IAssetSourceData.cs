using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces
{
    public interface IAssetSourceData
    {
        public string Name { get; set; }
        public string ModelFileData  { get; set; }
        
        /// <summary>
        /// This is placeholder don't know exactly what to put in here. My general idea was whenever the AssetSource like a UnitType or Building gets loaded this object is already kinda ready to use to draw on Unity TileMap Bridges the Rendering part a bit
        /// </summary>
        public object AssetModel { get; set; }


    }
}
