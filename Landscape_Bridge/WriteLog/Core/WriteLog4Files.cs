using CallingClasses;
using log4net;
using log4net.Appender;
using log4net.Config;
using log4net.Layout;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Web.Hosting;
using WriteLog.Models;


namespace WriteLog.Core
{
    public class WriteLog4Files
    {
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static void Write(LogPar App, LogParCom logCom, int Tipo, Exception Err)
        {
            log4net.GlobalContext.Properties["IpAdress"] = logCom.IpAdress;
            log4net.GlobalContext.Properties["User"] = logCom.User;
            log4net.ThreadContext.Properties["Thread"] = logCom.Thread;
            log4net.ThreadContext.Properties["Logger"] = App.Logger;
            log4net.ThreadContext.Properties["Microservice"] = logCom.Microservizio;

            string path = string.Empty;
            try
            {
                path = Path.Combine(HostingEnvironment.ApplicationPhysicalPath, "Log4File.config");
            }
            catch
            {
                path = Path.Combine(Environment.CurrentDirectory, "Log4File.config");
            }
            XmlConfigurator.Configure(new FileInfo(path));

            switch (Tipo)
            {
                case 1:
                    Log.Fatal(App.Message, Err);
                    break;
                case 2:
                    Log.Error(App.Message, Err);
                    break;
                case 3:
                    Log.Warn(App.Message, Err);
                    break;
                case 4:
                    Log.Info(App.Message);
                    break;
                case 5:
                    Log.Debug(App.Message);
                    break;
            }
        }



    }

}


namespace LoggingNew
{
    public class HeaderOnceAppender : RollingFileAppender
    {
        protected override void WriteHeader()
        {
            try
            {
                if (LockingModel.AcquireLock().Length == 0)
                {
                    base.WriteHeader();
                }
            }
            finally
            {
                LockingModel.ReleaseLock();
            }
        }
    }
}


namespace HeaderNew
{
    public class SetPatternLayout : PatternLayout
    {

        public override string Header => DefHeader;
        private string DefHeader { get => DefHead(); }
        private string DefHead()
        {
            string NomeDll = string.Empty;
            NomeDll = "\t ___\r\n";
            NomeDll += "\t|   |       ____        ____     __   _______    ______      ______        ____         _______       _______   \r\n";
            NomeDll += "\t|   |      /    \\      |    \\   |  | |   __  \\  /   ___|    /  ____|      /    \\       |   __  \\     /  ___  \\  \r\n";
            NomeDll += "\t|   |     /  /\\  \\     |     \\  |  | |  |  \\  \\ |  |____   /  /          /  /\\  \\      |  |  \\  \\   /  /   \\  \\ \r\n";
            NomeDll += "\t|   |    /  /__\\  \\    |  |\\  \\ |  | |  |  |  | \\_____  \\ |  |          /  /__\\  \\     |  |  |  |  /  /_____\\  \\\r\n";
            NomeDll += "\t|   |   /  _____   \\   |  | \\  \\|  | |  |  |  |      |  | |  |         /  _____   \\    |  |  |  |  |  _________/\r\n";
            NomeDll += "\t|   |  /  /     \\   \\  |  |  \\     | |  |__/  / _____/  |  \\  \\____   /  /     \\   \\   |  |__/  /  \\  \\_______  \r\n";
            NomeDll += "\t|   | /__/       \\___\\ |__|   \\____| |_______/ |_______/    \\______| /__/       \\___\\  |   ____/    \\_________| \r\n";
            NomeDll += "\t\\   \\_______________    __       __                                                    |  |\r\n";
            NomeDll += "\t \\                  |  |_  |\\ | |_  |                                                  |__|\r\n";
            NomeDll += "\t  \\_________________|  |__ | \\| |__ |__\t\t***  " + DateTime.Now.ToShortDateString() + "  ***   Log delle Operazioni \r\n\r\n\r\n";
            return NomeDll;
        }
    }
}
