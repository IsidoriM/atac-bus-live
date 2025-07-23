using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AuditTrailFilter;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.BLL
{
    public class AuditTrail_BLL : BLLBase
    {
        private AuditTrail_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AuditTrail_BLL()
        {
            ItemDAL = new AuditTrail_DAL();
        }

        public void AuditTrailAdd(AuditTrail item)
        {
            try
            {
                ItemDAL.AuditTrailAdd(item);
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento dell'AuditTrail", ex);
            }
        }

        public List<AuditTrailFilterResultDTO> AuditTrailFilterGet(int userId, AuditTrailFilter filter, out int totalPages, out int totalCount)
        {
            totalPages = 0;
            totalCount = 0;

            List<AuditTrailFilterResultDTO> result = new List<AuditTrailFilterResultDTO>();

            try
            {
                using (SqlDataReader reader = ItemDAL.AuditTrailFilterGet(userId, filter))
                {
                    while (reader.Read())
                    {
                        AuditTrailFilterResultDTO dto = new AuditTrailFilterResultDTO
                        {
                            AuditTrailID = Util.NullNumberToZero(reader["AuditTrailID"]),
                            AuditTrailTypeID = Util.NullNumberToZero(reader["AuditTrailTypeID"]),
                            AuditTrailTypeName = Util.NullStringToEmpty(reader["AuditTrailTypeName"]),
                            AuditTrailUserName = Util.NullStringToEmpty(reader["AuditTrailUserName"]),
                            AuditTrailUserGivenName = Util.NullStringToEmpty(reader["AuditTrailUserGivenName"]),
                            AuditTrailUserSurname = Util.NullStringToEmpty(reader["AuditTrailUserSurname"]),
                            AuditTrailIPAddress = Util.NullStringToEmpty(reader["AuditTrailIPAddress"]),
                            AuditTrailDate = reader.IsDBNull(reader.GetOrdinal("AuditTrailDate")) ? "" : reader.GetDateTime(reader.GetOrdinal("AuditTrailDate")).ToString("dd/MM/yyyy HH:mm"),

                            AuditTrailController = Util.NullStringToEmpty(reader["AuditTrailController"]),
                            AuditTrailFunction = Util.NullStringToEmpty(reader["AuditTrailFunction"]),

                            AuditTrailEntityID = Util.NullNumberToZero(reader["AuditTrailEntityID"]),
                            AuditTrailEntityName = Util.NullStringToEmpty(reader["AuditTrailEntityName"]),
                            AuditTrailActionTypeID = Util.NullNumberToZero(reader["AuditTrailActionTypeID"]),
                            AuditTrailActionTypeName = Util.NullStringToEmpty(reader["AuditTrailActionTypeName"]),

                            AuditTrailTenantID = reader.IsDBNull(reader.GetOrdinal("AuditTrailTenantID")) ? (int?)null : Convert.ToInt32(reader["AuditTrailTenantID"]),
                            AuditTrailTenantName = Util.NullStringToEmpty(reader["AuditTrailTenantName"]),       

                            AuditTrailGroupID = Util.NullStringToEmpty(reader["AuditTrailGroupID"]),

                            AuditTrailMessage = Util.NullStringToEmpty(reader["AuditTrailMessage"]),
                            
                            RowNum = Util.NullNumberToZero(reader["RowNum"])
                        };

                        if (totalCount == 0)
                        {
                            totalCount = Util.NullNumberToZero(reader["_TotalCount"]);
                            totalPages = Util.NullNumberToZero(reader["_TotalPages"]);
                        }

                        result.Add(dto);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }
    }
}
