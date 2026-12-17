//using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap
//{
//    public interface IBuildingActor : IActor
//    {
//        /// <summary>
//        /// Null when none selected to do something
//        /// </summary>
//        public IBuildingBase? Building { get; set; }

//        public event EventHandler<BuildingEventArgs> SelectedBuildingType;
//        public event EventHandler<BuildingEventArgs> UnselectedBuildingType;
//        public event EventHandler<BuildingEventArgs> PlaceBuilding;
//        public event EventHandler<BuildingEventArgs> DestroyBuilding;
//        /// <summary>
//        ///EventArgs should deliver also some Kind of Region Relevant Data for checking that only valid Building.
//        /// </summary>
//        public event EventHandler<BuildingEventArgs> InteractWithBuilding;

//        public class BuildingEventArgs : EventArgs
//        {
//            public IBuildingBase Building { get; set; }
//            public IBuildingActor Sender { get; set; }
            

//            public BuildingEventArgs(IBuildingBase _building,IBuildingActor _sender)
//            {            
                
//            }

//        }
//    }
//}
