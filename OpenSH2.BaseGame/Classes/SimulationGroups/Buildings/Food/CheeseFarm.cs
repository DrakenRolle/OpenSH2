using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.BaseGame.Classes.SimulationGroups.Buildings.Food
{
    public class CheeseFarm : IBuildingBase
    {
        public IPlayingActor Owner { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IAssetMetaData AssetMetaData { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Tile Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<Tile> Blocked { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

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

        public CheeseFarm(IPlayingActor _owner)
        {
            Owner = _owner;

            Placed += CheeseFarm_Placed;
            Destroyed += CheeseFarm_Destroyed;
            Constructing += CheeseFarm_Constructing;
            Updated += CheeseFarm_Updated;
            OnAssetLoaded += CheeseFarm_OnAssetLoaded;
            OnAssetUnloaded += CheeseFarm_OnAssetUnloaded;
            Clicked += CheeseFarm_Clicked;
            MouseDown += CheeseFarm_MouseDown;
            MouseUp += CheeseFarm_MouseUp;
            KeyPress += CheeseFarm_KeyPress;
            Selected += CheeseFarm_Selected;
            Deselected += CheeseFarm_Deselected;
        }

        private void CheeseFarm_Deselected(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_Selected(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_KeyPress(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_MouseUp(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_MouseDown(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_Clicked(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_OnAssetUnloaded(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_OnAssetLoaded(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_Updated(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_Constructing(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_Destroyed(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheeseFarm_Placed(object sender, EventArgs e)
        {
            
        }
    }
}
