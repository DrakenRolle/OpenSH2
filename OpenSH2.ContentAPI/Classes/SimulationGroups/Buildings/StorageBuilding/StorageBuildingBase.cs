using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings.Storage;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Buildings.StorageBuilding
{
    public class StorageBuildingBase : IStorageBuilding
    {
        public List<Action> Interactions { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IPlayingActor Owner { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IAssetMetaData AssetMetaData { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Tile Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<Tile> Blocked { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<IBaseItemType> AllowedItemTypes { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int StorageSize { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<StorageContainer> StorageContainers { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<IBehaviorAction> ActionSteps { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<AnimationMetaData> Animations { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public event EventHandler<EventArgs> Placed;
        public event EventHandler<EventArgs> Destroyed;
        public event EventHandler<EventArgs> Constructing;
        public event EventHandler<EventArgs> Updated;
        public event EventHandler<EventArgs> OnAssetLoaded;
        public event EventHandler<EventArgs> OnAssetUnloaded;
        public event EventHandler<EventArgs> OnSimulation;
        public event EventHandler<EventArgs> OnSimulationStart;
        public event EventHandler<EventArgs> OnSimulationStop;
        public event EventHandler<EventArgs> Clicked;
        public event EventHandler<EventArgs> MouseDown;
        public event EventHandler<EventArgs> MouseUp;
        public event EventHandler<EventArgs> KeyPress;
        public event EventHandler<EventArgs> Selected;
        public event EventHandler<EventArgs> Deselected;
    }
}
