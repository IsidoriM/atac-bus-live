using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public static class ONE_Config
    {
        #region attributes
        private static string       _ConnectionString = "";
        private static bool         _DebugMode = false;
        #endregion

        #region properties
        public static string ConnectionString
        {
            get
            {
                return _ConnectionString;
            }
            set
            {
                _ConnectionString = value;
            }
        }
        public static bool DebugMode
        {
            get
            {
                return _DebugMode;
            }
            set
            {
                _DebugMode = value;
            }
        }
        #endregion
    }
}
