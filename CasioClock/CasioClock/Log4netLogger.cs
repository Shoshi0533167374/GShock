using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI
{
    internal class Log4netLogger : ILogger
    {
        private readonly ILog _log;
        public Log4netLogger(Type type) 
        {
            _log = LogManager.GetLogger(type);
        }
        public void Error(string message)
        {
            _log.Error(message);
        }

        public void Info(string message)
        {
           _log.Info(message);
        }

        public void Warn(string message)
        {
            _log?.Warn(message);
        }
    }
}
