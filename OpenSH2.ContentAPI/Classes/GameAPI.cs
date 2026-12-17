using OpenSH2.ContentAPI.Classes.SimulationGroups;
using OpenSH2.ContentAPI.Classes.SimulationGroups.Worldmap;
using OpenSH2.ContentAPI.Interfaces;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Buildings;
using OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace OpenSH2.ContentAPI.Classes
{
    public class GameAPI : Simulation
    {
        private static GameAPI instance;

        private Thread SimulationThread;

        public static GameAPI GetGameAPI()
        {
            if (instance == null)
            {
                instance = new GameAPI();
            }
            return instance;
        }

        public WorldmapData Worldmap { get; set; }

        private GameAPI()
        {

        }

        public void StartNewWorld(object Worlddata)
        {
            WorldmapData worldmap = new WorldmapData();
            //StartSimulation();
        }


        //private void StartSimulation()
        //{
        //    //Here Data for Loading has to be invoked.
        //    WorldmapData worldmap = new WorldmapData();
        //    //I KNOW! But for starting stuff up- This can be cleaned Later :D. When Stopping Game just kill the Sim Thread.
        //    SimulationThread = new Thread(new ThreadStart(() => { do { RunSimulation(); } while (true); }));
        //    SimulationThread.Start();

        //}

        //private void RunSimulation()
        //{
        //}
        //private void CloseSimulation()
        //{
        //    if (SimulationThread.IsAlive)
        //    {
        //        SimulationThread.Abort();
        //    }
        //}
        /// <summary>
        /// Could be String or whatever. For now just Tilemap
        /// </summary>
        /// <param name="map"></param>
        public void OpenMap(WorldmapData map)
        {
            Worldmap = map;
        }

        public void CloseMap()
        {
            //In Case some numbnut wants to mangle with Worldmap after closing it. Close means it ends to exist here. 
            //Games Authority
            Worldmap = null;
        }

        /// <summary>
        /// @Nox We should Consider, that a Single "Game" / "Match" can have multiple Tilemaps / Gameworlds. This will help a lot with Future Implementation of Large Multi Stage Game Worlds. 
        /// Update: For Start only Big Tilemap. Stored in GameAPI / Future Match Object. For now not needed. 
        /// </summary>
        /// <param name="position"></param>
        /// <param name="Owner"></param>
        /// <returns></returns>
        public IBuildingBase PlaceBuildingAtTile<T>(Tile position, TileMap map, BuildingActor Owner) where T : IBuildingBase
        {
            List<object> paramsList = new List<object>() { Owner, position };
            T building = (T)Activator.CreateInstance(typeof(T), paramsList.ToArray());
            return building;
            //The Question here is how the Syncronization have to happen. Like for multithreading to make sure PlaceBuildingAtTile doesn't conflict with other actions. 
        }
    }
}
