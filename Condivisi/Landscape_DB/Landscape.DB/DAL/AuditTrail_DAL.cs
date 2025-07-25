using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Landscape.DB.DML.AuditTrailFilter;
using Landscape.DB.Utility;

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
            oComm.Parameters.Add("@AuditTrailUserName", SqlDbType.VarChar).Value = (object)item.AuditTrailUserName ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailUserGivenName", SqlDbType.VarChar).Value = (object)item.AuditTrailUserGivenName ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailUserSurname", SqlDbType.VarChar).Value = (object)item.AuditTrailUserSurname ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailIPAddress", SqlDbType.VarChar).Value = (object)item.AuditTrailIPAddress ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailController", SqlDbType.VarChar).Value = (object)item.AuditTrailController ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailEntityID", SqlDbType.Int).Value = item.AuditTrailEntityID;
            oComm.Parameters.Add("@AuditTrailFunction", SqlDbType.VarChar).Value = (object)item.AuditTrailFunction ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailTenantID", SqlDbType.Int).Value = item.AuditTrailTenantID;
            oComm.Parameters.Add("@AuditTrailItemID", SqlDbType.Int).Value = item.AuditTrailItemID;
            oComm.Parameters.Add("@AuditTrailActionTypeID", SqlDbType.Int).Value = item.AuditTrailActionTypeID;
            oComm.Parameters.Add("@AuditTrailMessage", SqlDbType.VarChar).Value = (object)item.AuditTrailMessage ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailSessionID", SqlDbType.VarChar).Value = (object)item.AuditTrailSessionID ?? DBNull.Value;
            oComm.Parameters.Add("@AuditTrailGroupID", SqlDbType.VarChar).Value = (object)item.AuditTrailGroupID ?? DBNull.Value;

            try
            {
                oComm.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento dell'AuditTrail: " + ex.Message, ex);
            }
        }

        public SqlDataReader AuditTrailFilterGet(int userId, AuditTrailFilter filter)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AuditTrailFilterGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                oComm.Parameters.Add("@AuditTrailID", SqlDbType.Int).Value = filter.AuditTrailID != null ? (object)filter.AuditTrailID : DBNull.Value;
                oComm.Parameters.Add("@AuditTrailUserName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AuditTrailUserName) ? (object)filter.AuditTrailUserName : DBNull.Value;
                oComm.Parameters.Add("@AuditTrailUserGivenName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AuditTrailUserGivenName) ? (object)filter.AuditTrailUserGivenName : DBNull.Value;
                oComm.Parameters.Add("@AuditTrailUserSurname", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AuditTrailUserSurname) ? (object)filter.AuditTrailUserSurname : DBNull.Value;
                oComm.Parameters.Add("@AuditTrailIPAddress", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AuditTrailIPAddress) ? (object)filter.AuditTrailIPAddress : DBNull.Value;

                oComm.Parameters.Add("@AuditTrailController", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AuditTrailController) ? (object)filter.AuditTrailController : DBNull.Value;
                oComm.Parameters.Add("@AuditTrailFunction", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AuditTrailFunction) ? (object)filter.AuditTrailFunction : DBNull.Value;
                oComm.Parameters.Add("@AuditTrailGroupID", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AuditTrailGroupID) ? (object)filter.AuditTrailGroupID : DBNull.Value;

                oComm.Parameters.Add("@AuditTrailDateStart", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AuditTrailDateStart)
                        ? (object)(Util.StringToDate(filter.AuditTrailDateStart) ?? (object)DBNull.Value) : DBNull.Value;

                oComm.Parameters.Add("@AuditTrailDateEnd", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AuditTrailDateEnd)
                        ? (object)(Util.StringToDate(filter.AuditTrailDateEnd) ?? (object)DBNull.Value) : DBNull.Value;

                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = filter.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = filter.PageSize;

                oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar, 100).Value = !string.IsNullOrEmpty(filter.OrderByField) ? (object)filter.OrderByField : "AuditTrailDate";
                oComm.Parameters.Add("@OrderByDir", SqlDbType.VarChar, 4).Value = !string.IsNullOrEmpty(filter.OrderByDir) ? (object)filter.OrderByDir.ToUpper() : "DESC";

                // AuditTrailIDs
                DataTable tvpIDs = new DataTable();
                tvpIDs.Columns.Add("Value", typeof(int));
                if (filter.AuditTrailTypeIDs != null)
                {
                    foreach (int id in filter.AuditTrailTypeIDs)
                        tvpIDs.Rows.Add(id);
                }
                SqlParameter tvpIDsParam = oComm.Parameters.Add("@AuditTrailTypeIDs", SqlDbType.Structured);
                tvpIDsParam.TypeName = "dbo.Table_INT";
                tvpIDsParam.Value = tvpIDs;

                // AuditTrailEntityIDs
                DataTable tvpEntity = new DataTable();
                tvpEntity.Columns.Add("Value", typeof(int));
                if (filter.AuditTrailEntityIDs != null)
                {
                    foreach (int id in filter.AuditTrailEntityIDs)
                        tvpEntity.Rows.Add(id);
                }
                SqlParameter tvpEntityParam = oComm.Parameters.Add("@AuditTrailEntityIDs", SqlDbType.Structured);
                tvpEntityParam.TypeName = "dbo.Table_INT";
                tvpEntityParam.Value = tvpEntity;

                // AuditTrailActionTypeIDs
                DataTable tvpAction = new DataTable();
                tvpAction.Columns.Add("Value", typeof(int));
                if (filter.AuditTrailActionTypeIDs != null)
                {
                    foreach (int id in filter.AuditTrailActionTypeIDs)
                        tvpAction.Rows.Add(id);
                }
                SqlParameter tvpActionParam = oComm.Parameters.Add("@AuditTrailActionTypeIDs", SqlDbType.Structured);
                tvpActionParam.TypeName = "dbo.Table_INT";
                tvpActionParam.Value = tvpAction;

                // AuditTrailTenantIDs (NUOVO)
                DataTable tvpTenant = new DataTable();
                tvpTenant.Columns.Add("Value", typeof(int));
                if (filter.AuditTrailTenantIDs != null)
                {
                    foreach (int id in filter.AuditTrailTenantIDs)
                        tvpTenant.Rows.Add(id);
                }
                SqlParameter tvpTenantParam = oComm.Parameters.Add("@AuditTrailTenantIDs", SqlDbType.Structured);
                tvpTenantParam.TypeName = "dbo.Table_INT";
                tvpTenantParam.Value = tvpTenant;

                oReader = oComm.ExecuteReader();

                return oReader;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
