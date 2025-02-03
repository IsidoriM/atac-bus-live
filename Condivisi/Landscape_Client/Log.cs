using System;
using log4net;
using log4net.Config;

[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.xmx", Watch = true)]

namespace Landscape.Client
{
    public enum LogLevel : int
    {
        INFO,
        WARN,
        ERROR,
        DEBUG,
        FATAL
    }

    public static class Log
    {
        static ILog log;

        static Log()
        {
            log = log4net.LogManager.GetLogger("SiKuro");
        }

        public static void WriteWarning(String text)
        {
            log.Warn(text);
            System.Diagnostics.Debug.WriteLine(text);
        }

        public static void WriteDebug(String text)
        {
            log.Debug(text);
            System.Diagnostics.Debug.WriteLine(text);
        }

        public static void WriteError(String text)
        {
            log.Error(text);
            System.Diagnostics.Debug.WriteLine(text);
        }

        public static void WriteInfo(String text)
        {
            log.Info(text);
            System.Diagnostics.Debug.WriteLine(text);
        }

        public static void WriteFatal(String text)
        {
            log.Fatal(text);
            System.Diagnostics.Debug.WriteLine(text);
        }
    }
}