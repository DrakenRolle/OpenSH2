using OpenSH2.ContentAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups
{
    public class Simulation : ISimulating
    {
        public List<IBehaviorAction> ActionSteps { get; set; }

        public event EventHandler<EventArgs> OnSimulation;
        public event EventHandler<EventArgs> OnSimulationStart;
        public event EventHandler<EventArgs> OnSimulationStop;

        private bool m_SimulationActive;

        public bool SimulationActive
        {
            get { return m_SimulationActive; }
            set { 
                m_SimulationActive = value; 
                SetSimuationSettings();
            }
        }


        public Simulation(bool _simulationActive = true)
        {
            SimulationActive = _simulationActive;
            ActionSteps = new List<IBehaviorAction>();          
        }

        private void SetSimuationSettings()
        {
            if (SimulationActive)
            {
                GameAPI.GetGameAPI().OnSimulation += OnSimulation;
            }
            else 
            { 
                OnSimulation -= GameAPI.GetGameAPI().OnSimulation;
            }
        }

    }
}
