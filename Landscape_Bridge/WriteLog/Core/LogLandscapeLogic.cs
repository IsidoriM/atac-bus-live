using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WriteLog.Models;

namespace WriteLog.Core
{
    public class LogLandscapeLogic : IDisposable
    {
        string ConnectionString;

        public void Dispose()
        {
           
        }

        public LogLandscapeLogic(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public LogLandscape Insert(LogLandscape _request)
        {
            try
            {
                using (var context = new appDbContext(ConnectionString))
                {
                    context.LogLandscape.Add(_request);

                    if (context.SaveChanges() > 0)
                        return _request;
                }
            }
            catch (Exception e)
            {
                 Debug.WriteLine($"LogLandscapeLogic.Insert ERROR: {e.Message}");
            }

             return null;
        }

        public LogLandscape readByID(long id)
        {
            try
            {
                using (var context = new appDbContext(ConnectionString))
                { 
                    return context.LogLandscape.Where(tab => tab.id == id).FirstOrDefault();
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine($"LogLandscapeLogic.readByID ERROR: {e.Message}");
            }

            return null;
        }

        public List<LogLandscape> GetAll()
        {
            try
            {
                using (var context = new appDbContext(ConnectionString))
                { 
                    return context.LogLandscape.Where(tab => true).ToList();
                }
            }
            catch (Exception e)
            {
                 Debug.WriteLine($"LogLandscapeLogic.GetAll ERROR: {e.Message}");
            }

            return null;
        }

    }
}
