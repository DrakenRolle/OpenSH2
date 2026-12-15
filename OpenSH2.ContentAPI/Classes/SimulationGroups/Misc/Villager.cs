using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Misc
{
    public class Villager : IVillagerBase
    {
        public IProductionBuilding Jobsite { get; set; }
        public List<AnimationMetaData> Animations { get; set; }

        public bool IsDead { get; set; }

        public List<IBehaviorAction> ActionSteps { get; set; }

        private bool m_IsMoving;



        public bool IsMoving
        {
            get{ return m_IsMoving; }
        }

        public event EventHandler<EventArgs> OnSimulation;
        public event EventHandler<EventArgs> OnSimulationStart;
        public event EventHandler<EventArgs> OnSimulationStop;

        public Villager()
        {
            OnSimulation += Villager_OnSimulation;
            OnSimulationStart += Villager_OnSimulationStart;
            OnSimulationStop += Villager_OnSimulationStop;


        }
        /// <summary>
        /// He got YEEEETED
        /// </summary>
        public void KillVillager()
        {

        }
        private void Villager_OnSimulationStop(object sender, EventArgs e)
        {

        }

        public List<IBehaviorAction> GetDefaultActions()
        {
            return ActionSteps.Where(x => x.IsDefaultStep).ToList();
        }

        /// <summary>
        /// If now a Villager json is created, in order to get the basic stuff going he just have to define a json kinda like: 
        /// Animations{
        ///     name:"MyCustomJobAnim",
        ///     AnimationTrigger: "StartJob",
        ///     AnimationModelName: "MyCustomJobModelName" <-- I See here an even fancier reimplementation. my thought is that the Game checks at start all Possible Animation States and Searches for Name Convention Fitting Animation Files. 
        ///                                                    Like in here when the JobModels
        /// 
        /// }
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Villager_OnSimulationStart(object sender, EventArgs e)
        {
            Animations = new List<AnimationMetaData>();
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.Death", isDefaultAnimation = true, AnimationAction = () => { } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.StartJob", isDefaultAnimation = true, AnimationAction = () => { } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.StopJob", isDefaultAnimation = true, AnimationAction = () => { } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.Transport", isDefaultAnimation = true, AnimationAction = () => { } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.Sit", isDefaultAnimation = true, AnimationAction = () => { } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.Idle", isDefaultAnimation = true, AnimationAction = () => { } });





        }

        private void Villager_OnSimulation(object sender, EventArgs e)
        {
            //Still not sure on how to handle Job and Action Scheduling

            //Stuff that has to happen here is recalculation of Happiness Buildings / Torture Buildings Ratio to Percentage for Production Buffs and Freetime percentage (Production = Torture, Freetime = Flowers and stuff

        }




        public void MoveAssetToPos(Vector2 pos)
        {
            throw new NotImplementedException();
        }

        public void TurnAsset(Vector2 rotation)
        {
            throw new NotImplementedException();
        }
    }
}
