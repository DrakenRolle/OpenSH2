using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap
{
    public class RegionActor : IActor
    {
        public List<Region> RegionsControlled { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public event EventHandler<EventArgs> LostRegion;
        public event EventHandler<EventArgs> GainedRegion;
        public event EventHandler<EventArgs> InteractionHappend;

        public RegionActor()
        {
            
        }
    }
}
