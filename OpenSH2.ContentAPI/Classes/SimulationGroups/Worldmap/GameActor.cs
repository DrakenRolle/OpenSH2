using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap
{
    public class GameActor : Simulation, IActor
    {
        public List<IActor> ActiveSubActors { get; set; }

        public event EventHandler<EventArgs> InteractionHappend;

        public GameActor(List<IActor> SubOrders)
        {
            ActiveSubActors = SubOrders;
        }
    }
}
