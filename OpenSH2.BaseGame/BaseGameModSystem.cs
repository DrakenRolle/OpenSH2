using OpenSH2.ContentAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.BaseGame
{
    public class BaseGameModSystem : IOpenSH2ContentAPI
    {
        public event EventHandler<EventArgs> OnStart;
        public event EventHandler<EventArgs> OnClosing;

        public BaseGameModSystem()
        {
            
        }

        public void Inititialize()
        {
            throw new Exception("YEEEEET");
        }
    }
}
