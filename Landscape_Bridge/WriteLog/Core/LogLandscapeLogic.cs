using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WriteLog.Models;

namespace WriteLog.Core
{
    public class LogLandscapeLogic : IDisposable
    {
        appDbContext _db;

        public void Dispose()
        {
            if (_db != null)
            {
                _db.Dispose();
                _db = null;
            }
        }

        public LogLandscapeLogic(string connectionString)
        {
            _db = new appDbContext(connectionString);
        }

        public LogLandscape Insert(LogLandscape _request)
        {
            _db.LogLandscape.Add(_request);
            if (_db.SaveChanges() > 0) return _request;
            return null;
        }

        public LogLandscape readByID(long id)
        {
            return _db.LogLandscape.Where(tab => tab.id == id).FirstOrDefault();
        }

        public List<LogLandscape> GetAll()
        {
            return _db.LogLandscape.Where(tab => true).ToList();
        }

    }
}
