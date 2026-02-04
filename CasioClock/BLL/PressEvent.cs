using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    internal class PressEvent
    {
        public string Description { get; set; } = string.Empty;
        public event EventHandler? Action ;
    }
}
