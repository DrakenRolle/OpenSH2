using OpenSH2.ContentAPI.Classes.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;
//using static OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap.IBuildingActor;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap
{
    public class BuildingActor : Simulation,IActor
    {
        public BuildingBase? Building { get; set; }
        public List<IBehaviorAction> ActionSteps { get; set; }

        public event EventHandler<EventArgs> InteractionHappend;
        public event EventHandler<BuildingEventArgs> SelectedBuildingType;
        public event EventHandler<BuildingEventArgs> UnselectedBuildingType;
        public event EventHandler<BuildingEventArgs> PlaceBuilding;
        public event EventHandler<BuildingEventArgs> DestroyBuilding;
        public event EventHandler<BuildingEventArgs> InteractWithBuilding;
        public BuildingActor()
        {
            InteractWithBuilding += BuildingActorBase_InteractWithBuilding;   

        }
        /// <summary>
        /// Not sure about this whole stuff here. But should actually enable easier mangement of interactions....
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BuildingActorBase_InteractWithBuilding(object sender, BuildingEventArgs e)
        {
            if(e.Sender == e.Building.Owner)
            {
                
            }
        }
        public class BuildingEventArgs : EventArgs
        {
            public BuildingBase Building { get; set; }
            public BuildingActor Sender { get; set; }


            public BuildingEventArgs(BuildingBase _building, BuildingActor _sender)
            {

            }

        }
    }
}
