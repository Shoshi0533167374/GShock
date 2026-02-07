using Common.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Button
    {
        public String Name { get; set; } = string.Empty;
        public Dictionary<Press,PressEvent> Actions { get; set; } 

        public Button(string name, Dictionary<Press, PressEvent> actions)
        {
            Name = name;
            Actions = actions;   
        }
    }
        
}
