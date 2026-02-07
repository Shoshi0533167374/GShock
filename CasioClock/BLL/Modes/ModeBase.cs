using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Modes
{
    public abstract class ModeBase
    {
        public string Name { get; set; } = string.Empty;
        public List<Button> Buttons { get; set; }
        public ModeBase(string name)
        {
            Name = name;
        }
        public abstract ModeBase Init ();


    }
}
