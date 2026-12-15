using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Misc;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace OpenSH2.ContentAPI.Classes.SimulationGroups.Misc
{
    public class Villager : IVillagerBase
    {
        public Dictionary<int, Action> ActionSteps { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Dictionary<int, Action> AnimationSteps { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IProductionBuilding Jobsite { get; set; }
        List<Action> ISimulating.ActionSteps { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<AnimationMetaData> Animations { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public event EventHandler<EventArgs> OnSimulation;
        public event EventHandler<EventArgs> OnSimulationStart;
        public event EventHandler<EventArgs> OnSimulationStop;

        public Villager()
        {
            OnSimulation += Villager_OnSimulation;
            OnSimulationStart += Villager_OnSimulationStart;
            OnSimulationStop += Villager_OnSimulationStop;


        }

        private void Villager_OnSimulationStop(object sender, EventArgs e)
        {            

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
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.Death", isDefaultAnimation = true, AnimationAction = () => {  } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.StartJob", isDefaultAnimation =true, AnimationAction = () => { } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.StopJob", isDefaultAnimation = true, AnimationAction = () => { } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.Transport", isDefaultAnimation = true, AnimationAction = () => { } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.Sit", isDefaultAnimation = true, AnimationAction = () => { } });
            Animations.Add(new AnimationMetaData() { AnimationName = "Villager.Idle", isDefaultAnimation = true, AnimationAction = () => { } });

        }

        private void Villager_OnSimulation(object sender, EventArgs e)
        {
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
