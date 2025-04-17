using CallingClasses;
using System;
using System.Collections.Generic;
using WriteLog.Models;
using static WriteLog.Models.Enumerators;

namespace WriteLog.Core
{
    public class WriteLog4Db
    {
        static LogLandscapeLogic log;

        public static void Init(string connectionString)
        {
            log = new LogLandscapeLogic(connectionString);
        }

        public static void Write(LogPar logPar, LogParCom logCom, int Tipo, Exception Err)
        {
            String Exc = null;

            if (Err != null)
                Exc = Err.ToString();

            LogLandscape logResult = new LogLandscape()
            {
                id = 0,
                DateLog = DateTime.Now,
                LevelLog = ((LevelVar)Tipo).ToString(),
                Message = logPar.Message,
                IpAdress = logCom.IpAdress,
                UserLog = logCom.User,
                Logger = logPar.Logger,
                Thread = logCom.Thread,
                Microservice= logCom.Microservizio,
                Exception = Exc
            };

            log.Insert(logResult);
        }

        public static LogLandscape ReadByID(long id)
        {
            return log.readByID(id);
        }

        public static List<LogLandscape> GetAll()
        {
            return log.GetAll();
        }
    }
}
