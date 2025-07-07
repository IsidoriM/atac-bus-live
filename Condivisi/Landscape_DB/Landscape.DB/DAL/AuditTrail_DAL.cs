using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DAL
{
    public class AuditTrail_DAL : DALBase   
    {
        public AuditTrail_DAL()
        {
        }

        public void AuditTrailAdd(AuditTrail item)
        {
            SqlCommand oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AuditTrailAdd";

            oComm.Parameters.Add("@AuditTrailTypeID", SqlDbType.Int).Value = item.AuditTrailTypeID;
            oComm.Parameters.Add("@AuditTrailUserID", SqlDbType.Int).Value = item.AuditTrailUserID;
            oComm.Parameters.Add("@AuditTrailUserName", SqlDbType.VarChar, 255).Value = (object)item.AuditTrailUserName ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailUserGivenName", SqlDbType.VarChar, 255).Value = (object)item.AuditTrailUserGivenName ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailUserSurname", SqlDbType.VarChar, 255).Value = (object)item.AuditTrailUserSurname ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailIPAddress", SqlDbType.VarChar, 255).Value = (object)item.AuditTrailIPAddress ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailController", SqlDbType.VarChar, 255).Value = (object)item.AuditTrailController ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailEntityID", SqlDbType.Int).Value = item.AuditTrailEntityID;
            oComm.Parameters.Add("@AuditTrailEntityName", SqlDbType.VarChar, 255).Value = (object)item.AuditTrailEntityName ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailFunction", SqlDbType.VarChar, 255).Value = (object)item.AuditTrailFunction ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailTenantID", SqlDbType.Int).Value = item.AuditTrailTenantID;
            oComm.Parameters.Add("@AuditTrailItemName", SqlDbType.VarChar, 255).Value = (object)item.AuditTrailItemName ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailItemID", SqlDbType.Int).Value = item.AuditTrailItemID;
            oComm.Parameters.Add("@AuditTrailActionTypeID", SqlDbType.Int).Value = item.AuditTrailActionTypeID;
            oComm.Parameters.Add("@AuditTrailMessage", SqlDbType.VarChar).Value = (object)item.AuditTrailMessage ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailSessionID", SqlDbType.VarChar, 100).Value = (object)item.AuditTrailSessionID ?? DBNull.Value;

            try
            {
                oComm.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento dell'AuditTrail: " + ex.Message, ex);
            }
        }

    }
}
