using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI
{
    internal class Log4netFactory<T> : ILoggerFactory<T>
    {

        public ILogger CreateLogger()
        {
            return new Log4netLogger(typeof(T));
        }
    }
}
