using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DAL
{
    public class Gender : DALBase
    {
        public Gender()
        {
        }

        public SqlDataReader GenderGet()
        {
            SqlCommand cmd = new SqlCommand("GenderGet", DAL_Conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            return cmd.ExecuteReader();
        }
    }
}
