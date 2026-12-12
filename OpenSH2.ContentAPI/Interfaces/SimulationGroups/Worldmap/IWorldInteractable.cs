using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSH2.ContentAPI.Interfaces.SimulationGroups.Worldmap
{
    /// <summary>
    /// Basicly anything that can be interacted with goes through here. For now basic Events. Uncertain about Mouse Up adn Down if needed. Also Confusion between Clicked and Selected. Its a question of when is a unit selected and when clicked? 
    /// Can a building be just Clickable or Selectable?
    /// </summary>
    public interface IWorldInteractable
    {
        public event EventHandler<EventArgs> Clicked;
        public event EventHandler<EventArgs> MouseDown;
        public event EventHandler<EventArgs> MouseUp;
        public event EventHandler<EventArgs> KeyPress;
        public event EventHandler<EventArgs> Selected;
        public event EventHandler<EventArgs> Deselected;
    }
}
