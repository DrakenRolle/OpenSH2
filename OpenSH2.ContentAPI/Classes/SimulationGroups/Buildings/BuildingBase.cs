using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Buildings
{
    public class BuildingBase: IBuildingBase
    {
        public IPlayingActor Owner { get; set; }
        public IAssetMetaData AssetMetaData { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Tile Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public List<Tile> Blocked { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<Action> Interactions { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public List<IBehaviorAction> ActionSteps { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<AnimationMetaData> Animations { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public event EventHandler<EventArgs> Placed;
        public event EventHandler<EventArgs> Destroyed;
        public event EventHandler<EventArgs> Constructing;
        public event EventHandler<EventArgs> Updated;
        public event EventHandler<EventArgs> OnAssetLoaded;
        public event EventHandler<EventArgs> OnAssetUnloaded;
        public event EventHandler<EventArgs> Clicked;
        public event EventHandler<EventArgs> MouseDown;
        public event EventHandler<EventArgs> MouseUp;
        public event EventHandler<EventArgs> KeyPress;
        public event EventHandler<EventArgs> Selected;
        public event EventHandler<EventArgs> Deselected;
        public event EventHandler<EventArgs> OnSimulation;
        public event EventHandler<EventArgs> OnSimulationStart;
        public event EventHandler<EventArgs> OnSimulationStop;

        public BuildingBase(IPlayingActor _owner)
        {
            Owner = _owner;

            Placed += BaseBuilding_Placed;
            Destroyed += BaseBuilding_Destroyed;
            Constructing += BaseBuilding_Constructing;
            Updated += BaseBuilding_Updated;
            OnAssetLoaded += BaseBuilding_OnAssetLoaded;
            OnAssetUnloaded += BaseBuilding_OnAssetUnloaded;
            Clicked += BaseBuilding_Clicked;
            MouseDown += BaseBuilding_MouseDown;
            MouseUp += BaseBuilding_MouseUp;
            KeyPress += BaseBuilding_KeyPress;
            Selected += BaseBuilding_Selected;
            Deselected += BaseBuilding_Deselected;
            OnSimulation += BuildingBase_OnSimulation;
            OnSimulationStart += BuildingBase_OnSimulationStart;
            OnSimulationStop += BuildingBase_OnSimulationStop;
        }

        private void BuildingBase_OnSimulationStop(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BuildingBase_OnSimulationStart(object sender, EventArgs e)
        {
            //Runs basicly after an Building was placed but as the First action after it. Like Spawn this or do that. 
        }

        private void BuildingBase_OnSimulation(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_Deselected(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_Selected(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_KeyPress(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_MouseUp(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_MouseDown(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_Clicked(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_OnAssetUnloaded(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_OnAssetLoaded(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_Updated(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_Constructing(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_Destroyed(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BaseBuilding_Placed(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
