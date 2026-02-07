using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI
{
    internal class Class1
    {
        private readonly ILogger logger;
      
        public Class1(ILoggerFactory<Class1> loggerFactory)
        {
           logger = loggerFactory.CreateLogger();
        }

        public void WriteLogs()
        {
            logger.Info("second");
        }
    }
}
