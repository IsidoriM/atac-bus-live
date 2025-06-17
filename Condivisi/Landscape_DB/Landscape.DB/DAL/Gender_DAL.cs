using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DAL
{
    public class Gender_DAL : DALBase
    {
        public Gender_DAL()
        {
        }

        public SqlDataReader GenderGet()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("GenderGet", DAL_Conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                return cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                throw ex;
            }
           
        }
    }
}
