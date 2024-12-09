using System;

using log4net;
using log4net.Config;
[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.xml", Watch = true)]


namespace Landscape.PML
{
    public enum LogLevel : int
    {
        INFO,
        WARN,
        ERROR,
        DEBUG,
        FATAL
    }

    public enum TextMode
    {
        NORMAL,
        ALERT,
        SUCCESS,
        INFO,
        INFO2,
        ERROR
    }

    public static class Log
    {
        static ILog log;
        

        static Log()
        {
            log = log4net.LogManager.GetLogger("ONE_PML");
        }

        public static void WriteWarning(String text)
        {
            log.Warn(text);
            Console.WriteLine(text);
        }

        public static void WriteDebug(String text)
        {
            log.Debug(text);
            Console.WriteLine(text);
        }

        public static void WriteError(String text)
        {
            log.Error(text);
            Console.WriteLine(text);
        }

        public static void WriteErrorNoPrint(String text)
        {
            log.Error(text);
        }

        public static void WriteInfo(String text)
        {
            log.Info(text);
            Console.WriteLine(text);
        }

        public static void WriteInfo(String text, ConsoleColor color)
        {
            log.Info(text);
            Landscape.PML.PML_Utils.WriteTextColor(text, color);
        }

        public static void WriteInfo(String text, TextMode mode)
        {
            log.Info(text);

            if (mode == TextMode.ALERT)
                Landscape.PML.PML_Utils.WriteAlertText(text);
            else if (mode == TextMode.SUCCESS)
                Landscape.PML.PML_Utils.WriteSuccessText(text);
            else if (mode == TextMode.INFO)
                Landscape.PML.PML_Utils.WriteInfoText(text);
            else if (mode == TextMode.INFO2)
                Landscape.PML.PML_Utils.WriteInfo2Text(text);
            else if (mode == TextMode.ERROR)
                Landscape.PML.PML_Utils.WriteErrorText(text);
            else
                Console.WriteLine(text);
        }

        public static void WriteFatal(String text)
        {
            log.Fatal(text);
            Console.WriteLine(text);
        }
    }
}

