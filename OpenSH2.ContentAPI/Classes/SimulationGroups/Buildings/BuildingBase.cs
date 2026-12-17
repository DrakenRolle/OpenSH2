using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Buildings
{
    /// <summary>
    /// Probably will abstract some behavior in a class to for building stuff, as it has heavy overlapping with stuff like bushes and rocks n stuff. so why not also handle those together.
    /// </summary>
    public class BuildingBase: Simulation, IBuildingBaseBehavior, IWorldMapAsset, ISimulating, IAnimateable
    {
        public BuildingActor Owner { get; set; }
        public IAssetMetaData AssetMetaData { get ; set ; }
        public Tile Position { get; set ; }

        public List<Tile> Blocked { get ; set ; }
        public List<Action> Interactions { get; set; }

        public List<AnimationMetaData> Animations { get; set; }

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


        public BuildingBase(BuildingActor _owner)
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
