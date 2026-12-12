using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces
{
    public interface IBaseAssetBehaviorScript
    {
        public IAssetMetaData AssetMetaData { get; set; }
        public event EventHandler<EventArgs> OnAssetLoaded;
        public event EventHandler<EventArgs> OnAssetUnloaded;

    }
}
