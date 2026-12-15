using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Items;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Misc
{
    public class RecipeBase : IRecipe, ISimulating
    {
        public List<IBaseItemType> RecipeItems { get; set; }
        public List<IBaseItemType> OutputItems { get; set; }
        public int CurrentCooldown { get; set; }
        public int CoolDownDuration { get; set; }
        public List<IBehaviorAction> ActionSteps { get; set; }
        public event EventHandler<EventArgs> OnSimulation;
        public event EventHandler<EventArgs> OnSimulationStart;
        public event EventHandler<EventArgs> OnSimulationStop;

        public RecipeBase()
        {
            OnSimulation += RecipeBase_OnSimulation;
        }

        private void RecipeBase_OnSimulation(object sender, EventArgs e)
        {
            if (CurrentCooldown >= 1)
            {
                CurrentCooldown = CurrentCooldown - 1;
            }
        }
    }
}
