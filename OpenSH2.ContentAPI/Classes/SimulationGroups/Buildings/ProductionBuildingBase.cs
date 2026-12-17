using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Buildings
{
    public class ProductionBuildingBase : BuildingBase
    {
        public ProductionBuildingBase(BuildingActor _owner) : base(_owner)
        {
            OnSimulation += ProductionBuildingBase_OnSimulation;
        }

        private void ProductionBuildingBase_OnSimulation(object sender, EventArgs e)
        {

            if (currentProductionProgress <= GrowDuration) 
            {
                currentProductionProgress++;
                if (currentProductionProgress == GrowDuration)
                {
                    ProductHarvestable.Invoke(this, new EventArgs());
                    //Can't grow some cheese if bucket still full
                    if (RepeatingWithoutHarvest == false)
                    {
                        currentProductionProgress = 0;
                    }
                }
            }            
        }
        
        public void ChangeWorkAllowedState(bool state)
        {
            WorkAllowed = state;
        }

        private int currentProductionProgress { get; set; }
        public int GrowDuration { get; set; }
        public int HarvestDuration { get; set; }
        public bool RepeatingWithoutHarvest { get; set; }
        public bool WorkAllowed { get; set; }
        public bool Accessable { get; set; }
        public bool IsHarvestOnGoing { get; set; }
        public int WorkersRequiredCount { get; set; }
        /// <summary>
        /// Those Steps are Simulation Step Counter Values bound to Actions to be executed on each step. 
        /// This could be extended into a parellel system that also executes Animations at those steps. 
        /// Should they get executed in sync or independent from each other? 
        /// AnimationStepsBinding mostly comes down to binding a Script to any GameObject can be even code created, which then has some kind of Function execute all Animations due. 
        /// The thought of me is, that the Unity Event Invoker gets passed down to there, from here just an invoke happens that gets redirected into unity. This makes the whole System really good reusable in Unity Itself
        /// 
        /// /// </summary>
        public event EventHandler<EventArgs> ProductHarvestable;
        public event EventHandler<EventArgs> HarvestingProduct;
        public event EventHandler<EventArgs> EndHarvestingProduct;
        public event EventHandler<EventArgs> CancelHarvestingProduct;


    }
}
