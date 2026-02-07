using log4net;
using log4net.Config;
using System.Reflection;
using UI;

namespace CasioClock
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            XmlConfigurator.Configure(
                LogManager.GetRepository(Assembly.GetEntryAssembly()), new FileInfo("log4net.config")
                );
            ILoggerFactory<Class1> LoggerFactory = new Log4netFactory<Class1>(); 


            Class1 class1 = new(LoggerFactory);
            class1.WriteLogs();
        }
    }
}