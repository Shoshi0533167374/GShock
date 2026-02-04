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
        Dictionary<Press,PressEvent> Actions = new Dictionary<Press,PressEvent>();
    }
        
}
