using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings
{
    public interface IBuildingBase : IBuildingBaseBehavior, IWorldMapAsset
    {
        //My thought was storing the Interactions with the Buildings somewhere here. 
        //Interactions in terms like buttons appearing in Middle Bottom Screen where player can do things. Close Gates in Example. 
        //This allows to have possibly the Same Building but different interactions. This is needed for Multiplayer too. So his Bakers and mine behave diffrent. 
        public List<Action> Interactions { get; set; }


        //Not final here. I need just some Base Implementation Interface for a Buiilding from Start to finish
    }
}
