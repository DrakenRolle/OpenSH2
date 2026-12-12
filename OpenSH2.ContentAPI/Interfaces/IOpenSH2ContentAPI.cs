using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces
{
    public interface IOpenSH2ContentAPI
    {
        /// <summary>
        /// EntryPoint for a SH2Mod. Per DLL only the first one gets loaded. 
        /// </summary>
        public event EventHandler<EventArgs> OnStart;
        public event EventHandler<EventArgs> OnClosing;

        public void Inititialize();

    }
}
