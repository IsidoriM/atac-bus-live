using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DAL
{
    public class AcsUserType_DAL : DALBase
    {
        public AcsUserType_DAL()
        {
        }


        public SqlDataReader AcsUserTypeGet()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("AcsUserTypeGet", DAL_Conn);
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
