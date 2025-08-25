using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsBadgeFilter;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsUserBadge_BLL : BLLBase
    {
        private AcsUserBadge_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsUserBadge_BLL()
        {
            ItemDAL = new AcsUserBadge_DAL();
        }

        public List<AcsUserBadge> AcsUserBadgeGet(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserBadgeDateStart,
            string AcsUserBadgeDateEnd, bool? AcsUserBadgeActive, bool? AcsUserBadgeOffline, int PageNumber, int PageSize)
        {
            AcsUserBadge _Item = default(AcsUserBadge);
            List<AcsUserBadge> Lista = new List<AcsUserBadge>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserBadgeGet(AcsUserBadgeID, AcsUserID, AcsBadgeID,
             AcsUserBadgeDateStart, AcsUserBadgeDateEnd, AcsUserBadgeActive, AcsUserBadgeOffline,
             PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsUserBadge();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }
        public List<AcsUserBadgeAssignment> AcsUserBadgeAssignmentGet(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserName, string AcsUserLastName,
                                         string AcsUserFiscalCode,int AcsUserTenantID, string AcsBadgeCode, string AcsBadgeSN, string AcsBadgeCode2,int AcsBadgeTenantID, int PageNumber, int PageSize)
        {
            AcsUserBadgeAssignment _Item = default(AcsUserBadgeAssignment);
            List<AcsUserBadgeAssignment> Lista = new List<AcsUserBadgeAssignment>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserBadgeAssignmentGet(AcsUserBadgeID, AcsUserID, AcsBadgeID, AcsUserName, AcsUserLastName, AcsUserFiscalCode,
                    AcsUserTenantID, AcsBadgeCode, AcsBadgeSN, AcsBadgeCode2, AcsBadgeTenantID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsUserBadgeAssignment();
                    _Item = PopulateFromReaderAssignment(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }
        public int AcsUserBadgeUpd(int UserID, AcsUserBadge Item)
        {
            return ItemDAL.AcsUserBadgeUpd(UserID, Item);
        }

        public int AcsUserBadgeDel(int AcsUserBadgeID)
        {
            return ItemDAL.AcsUserBadgeDel(AcsUserBadgeID);
        }

        public List<AcsUserBadgeFilterResultDTO> AcsUserBadgeFilterGet(int userId, AcsUserBadgeFilter filter, out int totalPages, out int totalCount)
        {
            totalPages = 0;
            totalCount = 0;

            List<AcsUserBadgeFilterResultDTO> result = new List<AcsUserBadgeFilterResultDTO>();

            try
            {
                using (SqlDataReader reader = ItemDAL.AcsUserBadgeFilterGet(userId, filter))
                {
                    while (reader.Read())
                    {
                        AcsUserBadgeFilterResultDTO dto = new AcsUserBadgeFilterResultDTO
                        {
                            AcsUserBadgeID = Util.NullNumberToZero(reader["AcsUserBadgeID"]),
                            AcsUserID = Util.NullNumberToZero(reader["AcsUserID"]),
                            AcsBadgeID = Util.NullNumberToZero(reader["AcsBadgeID"]),

                            AcsUserBadgeDateStart = reader.IsDBNull(reader.GetOrdinal("AcsUserBadgeDateStart")) ? "" : reader.GetDateTime(reader.GetOrdinal("AcsUserBadgeDateStart")).ToString("dd/MM/yyyy"),
                            AcsUserBadgeDateEnd = reader.IsDBNull(reader.GetOrdinal("AcsUserBadgeDateEnd")) ? "" : reader.GetDateTime(reader.GetOrdinal("AcsUserBadgeDateEnd")).ToString("dd/MM/yyyy"),

                            AcsUserBadgeActive = Util.NullBooleanToFalse(reader["AcsUserBadgeActive"]),

                            AcsUserName = Util.NullStringToEmpty(reader["AcsUserName"]),
                            AcsUserLastName = Util.NullStringToEmpty(reader["AcsUserLastName"]),
                            AcsUserFiscalCode = Util.NullStringToEmpty(reader["AcsUserFiscalCode"]),

                            AcsCompanyName = Util.NullStringToEmpty(reader["AcsCompanyName"]),

                            AcsBadgeCode = Util.NullStringToEmpty(reader["AcsBadgeCode"]),
                            AcsBadgeSN = Util.NullStringToEmpty(reader["AcsBadgeSN"]),

                            TenantName = Util.NullStringToEmpty(reader["TenantName"])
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


        AcsUserBadge PopulateFromReader(SqlDataReader dr)
        {
            AcsUserBadge Item = new AcsUserBadge();
            Item.AcsUserBadgeID = Util.NullNumberToZero(dr["AcsUserBadgeID"]);
            Item.AcsUserID = Util.NullNumberToZero(dr["AcsUserID"]);
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsUserBadgeDateStart = Util.DateTimeToString(Util.NullDateTimeToDBNull(dr["AcsUserBadgeDateStart"]));
            Item.AcsUserBadgeDateEnd = Util.DateTimeToString(Util.NullDateTimeToDBNull(dr["AcsUserBadgeDateEnd"]));
            Item.AcsUserBadgeActive = Util.NullBooleanToFalse(dr["AcsUserBadgeActive"]);
            Item.AcsUserBadgeOffline = Util.NullBooleanToFalse(dr["AcsUserBadgeOffline"]);
            Item.AcsUserBadgeRevalHours = Util.NullNumberToZero(dr["AcsUserBadgeRevalHours"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsUserName = Util.NullStringToEmpty(dr["AcsUserName"]);
            Item.AcsUserLastName = Util.NullStringToEmpty(dr["AcsUserLastName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
        AcsUserBadgeAssignment PopulateFromReaderAssignment(SqlDataReader dr)
        {
            AcsUserBadgeAssignment Item = new AcsUserBadgeAssignment();

            Item.AcsUserID = Util.NullNumberToZero(dr["AcsUserID"]);
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsUserName = Util.NullStringToEmpty(dr["AcsUserName"]);
            Item.AcsUserLastName = Util.NullStringToEmpty(dr["AcsUserLastName"]);
            Item.AcsUserFiscalCode = Util.NullStringToEmpty(dr["AcsUserFiscalCode"]);
            Item.AcsUserTenantID = Util.NullNumberToZero(dr["AcsUserTenantID"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsBadgeCode2 = Util.NullStringToEmpty(dr["AcsBadgeCode2"]);
            Item.AcsBadgeSN = Util.NullStringToEmpty(dr["AcsBadgeSN"]);
            Item.AcsBadgeTenantID = Util.NullNumberToZero(dr["AcsBadgeTenantID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
