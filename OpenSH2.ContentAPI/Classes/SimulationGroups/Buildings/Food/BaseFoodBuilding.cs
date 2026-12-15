using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings.Food;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Buildings.Food
{
    public class BaseFoodBuilding : IFoodBuilding
    {
        public IPlayingActor Owner { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IAssetMetaData AssetMetaData { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Tile Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<Tile> Blocked { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<Action> Interactions { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Dictionary<int, Action> ProductionStepsBindings { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        /// <summary>
        /// Important to say, that those are the AnimationSteps for the Building
        /// </summary>
        public Dictionary<int, object> AnimationStepsBinding { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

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
        public event EventHandler<EventArgs> CanGetHarvested;
        public event EventHandler<EventArgs> StartingHarvest;
        public event EventHandler<EventArgs> EndingHarvest;
        public event EventHandler<EventArgs> CancelHarvest;

        public BaseFoodBuilding(IPlayingActor _owner)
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
            throw new NotImplementedException();
        }

        private void BaseFoodBuilding_Placed(object sender, EventArgs e)
        {

        }
    }
}
