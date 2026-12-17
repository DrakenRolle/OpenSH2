//using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings
//{
//    public interface IProductionBuilding: IBuildingBase
//    {
//        public bool WorkAllowed { get; set; }
//        public bool Accessable { get; set; }                
//        public bool IsHarvestOnGoing { get; set; }
//        public int WorkersRequiredCount { get; set; }
//        /// <summary>
//        /// Those Steps are Simulation Step Counter Values bound to Actions to be executed on each step. 
//        /// This could be extended into a parellel system that also executes Animations at those steps. 
//        /// Should they get executed in sync or independent from each other? 
//        /// AnimationStepsBinding mostly comes down to binding a Script to any GameObject can be even code created, which then has some kind of Function execute all Animations due. 
//        /// The thought of me is, that the Unity Event Invoker gets passed down to there, from here just an invoke happens that gets redirected into unity. This makes the whole System really good reusable in Unity Itself
//        /// 
//        /// /// </summary>
//        public event EventHandler<EventArgs> CanGetHarvested;
//        public event EventHandler<EventArgs> StartingHarvest;
//        public event EventHandler<EventArgs> EndingHarvest;
//        public event EventHandler<EventArgs> CancelHarvest; //<-- In mind for when Building gets destroyed he should cancel the Harvesting Animations. 

//    }
//}
 