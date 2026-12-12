namespace OpenSH2.ContentAPI.Interfaces
{
    public interface IAssetMetaData
    {
        public string AssetName { get; set; }

        /// <summary>
        /// This is Visual Data Granny and fbx Data stored in a Generic Type       
        /// </summary>
        public IModelMetaData Asset3DData { get; set; }

        /// <summary>
        /// This the Simulation Class Information
        /// </summary>
        public IBehaviorMetaData BehvaiorMetaData { get; set; }

    }
}