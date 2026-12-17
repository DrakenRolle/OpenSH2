using OpenSH2.ContentAPI.Classes.SimulationGroups.Misc;
using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
//using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings.Food;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc.Jobs;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Buildings.Food
{

    public class FoodBuildingBase : BuildingBase
    {


        /// <summary>
        /// The Big Question here is, on which level should the Game validate if the Job that gets executed here is valid at this building. 
        /// By DependencyInjecting the JobType i can make sure only people with same job can execute it. 
        /// In Example all Apple Gatherers can gather also on neigbouring Treefarms. But not Cheesers.
        /// </summary>
        public IJob JobTypeMetaData { get; set; }

        public List<Villager> WorkersEmployedAtBuilding = new List<Villager>();
        public List<Villager> WorkersCurrentlyInsideBuilding = new List<Villager>();

        public bool WorkAllowed { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool Accessable { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int WorkersRequiredCount { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsHarvestOnGoing { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public event EventHandler<EventArgs> CanGetHarvested;
        public event EventHandler<EventArgs> StartingHarvest;
        public event EventHandler<EventArgs> EndingHarvest;
        public event EventHandler<EventArgs> CancelHarvest;

        public FoodBuildingBase(BuildingActor _owner)
        {
            Owner = _owner;

            Placed += BaseFoodBuilding_Placed;
            Destroyed += BaseFoodBuilding_Destroyed;
            Constructing += BaseFoodBuilding_Constructing;
            Updated += BaseFoodBuilding_Updated;
            OnAssetLoaded += BaseFoodBuilding_OnAssetLoaded;
            OnAssetUnloaded += BaseFoodBuilding_OnAssetUnloaded;
            Clicked += BaseFoodBuilding_Clicked;
            MouseDown += BaseFoodBuilding_MouseDown;
            MouseUp += BaseFoodBuilding_MouseUp;
            KeyPress += BaseFoodBuilding_KeyPress;
            Selected += BaseFoodBuilding_Selected;
            Deselected += BaseFoodBuilding_Deselected;
            OnSimulation += BaseFoodBuilding_OnSimulation;
        }

        private void BaseFoodBuilding_OnSimulation(object sender, EventArgs e)
        {
            if(IsHarvestOnGoing == false && WorkAllowed && WorkersCurrentlyInsideBuilding.Count == WorkersRequiredCount)
            {
                //Check Ressource Depot if enough is somewhere to pick up. Lookup to Playerlevel Up and Down to BuildingCollection.Where(x => x.IsStorage && x.StorageFilter.Contains(....)
                
                //Run Default Harvesting Animation, or how i imagine this at some point.
                
                Animations.Where(x => x.AnimationName == "StartJob").FirstOrDefault().Run();
            }

            
        }

        private void BaseFoodBuilding_Deselected(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_Selected(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_KeyPress(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_MouseUp(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_MouseDown(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_Clicked(object sender, EventArgs e)
        {
            //Execute Animation/Unity Function to activate Highlighted
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_OnAssetUnloaded(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_OnAssetLoaded(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_Updated(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_Constructing(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_Destroyed(object sender, EventArgs e)
        {
            foreach(var curWorker in WorkersCurrentlyInsideBuilding)
            {
                curWorker.KillVillager();
            }
        }

        private void BaseFoodBuilding_Placed(object sender, EventArgs e)
        {

        }
    }
}
