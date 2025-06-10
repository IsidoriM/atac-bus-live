using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsBadgeFilter;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsBadge_BLL : BLLBase
    {
        private AcsBadge_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsBadge_BLL()
        {
            ItemDAL = new AcsBadge_DAL();
        }

        public int AcsBadgeExists(int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN)
        {
            return ItemDAL.AcsBadgeExists(AcsBadgeID, AcsBadgeCode, AcsBadgeSN);
        }

        public List<AcsBadge> AcsBadgeGet(int UserID, int TenantID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeCode2, string AcsBadgeSN, int AcsBadgeTypeID, string AcsBadgeTypeName,int AcsBadgeClassificationID, int PageNumber, int PageSize)
        {
            AcsBadge _Item = default(AcsBadge);
            List<AcsBadge> Lista = new List<AcsBadge>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsBadgeGet(UserID, TenantID, AcsBadgeID, AcsBadgeCode, AcsBadgeCode2, AcsBadgeSN, AcsBadgeTypeID, AcsBadgeTypeName, AcsBadgeClassificationID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsBadge();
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

        public int AcsBadgeUpd(int TenantID, AcsBadge Item)
        {
            return ItemDAL.AcsBadgeUpd(TenantID, Item);
        }

        public int AcsBadgeDel(int TenantID, int AcsBadgeID)
        {
            return ItemDAL.AcsBadgeDel(TenantID, AcsBadgeID);
        }

        public int AcsBadgePendingUpdatesGet(int AcsBadgeID)
        {
            return ItemDAL.AcsBadgePendingUpdatesGet(AcsBadgeID);
        }

        public int AcsBadgePendingUpdatesUpd(int AcsBadgeID, bool PendingUpdates)
        {
            return ItemDAL.AcsBadgePendingUpdatesUpd(AcsBadgeID, PendingUpdates);
        }

        public List<AcsBadgeFilterResultDTO> AcsBadgeFilterGet(int userId, AcsBadgeFilter filter, out int totalPages, out int totalCount)
        {
            totalPages = 0;
            totalCount = 0;

            List<AcsBadgeFilterResultDTO> result = new List<AcsBadgeFilterResultDTO>();

            try
            {
                using (SqlDataReader reader = ItemDAL.AcsBadgeFilterGet(userId, filter))
                {
                    while (reader.Read())
                    {
                        AcsBadgeFilterResultDTO dto = new AcsBadgeFilterResultDTO
                        {
                            AcsBadgeID = Util.NullNumberToZero(reader["AcsBadgeID"]),
                            AcsBadgeCode = Util.NullStringToEmpty(reader["AcsBadgeCode"]),
                            AcsBadgeSN = Util.NullStringToEmpty(reader["AcsBadgeSN"]),
                            AcsBadgeTenantID = Util.NullNumberToZero(reader["AcsBadgeTenantID"]),
                            TenantName = Util.NullStringToEmpty(reader["TenantName"]),

                            AcsBadgeTypeID = Util.NullNumberToZero(reader["AcsBadgeTypeID"]),
                            AcsBadgeClassificationID = Util.NullNumberToZero(reader["AcsBadgeClassificationID"]),
                            AcsBadgeTypeName = Util.NullStringToEmpty(reader["AcsBadgeTypeName"]),
                            AcsBadgeClassificationName = Util.NullStringToEmpty(reader["AcsBadgeClassificationName"]),

                            AcsBadgeAssigned = Util.NullBooleanToFalse(reader["AcsBadgeAssigned"]),
                            AcsUserBadgeActive = Util.NullBooleanToFalse(reader["AcsUserBadgeActive"]),

                            AcsUserBadgeRevalHours = Util.NullNumberToZero(reader["AcsUserBadgeRevalHours"]),
                            AcsUserBadgeDateStart = reader.IsDBNull(reader.GetOrdinal("AcsUserBadgeDateStart")) ? "" : reader.GetDateTime(reader.GetOrdinal("AcsUserBadgeDateStart")).ToString("dd/MM/yyyy"),
                            AcsUserBadgeDateEnd = reader.IsDBNull(reader.GetOrdinal("AcsUserBadgeDateEnd")) ? "" : reader.GetDateTime(reader.GetOrdinal("AcsUserBadgeDateEnd")).ToString("dd/MM/yyyy"),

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


        AcsBadge PopulateFromReader(SqlDataReader dr)
        {
            AcsBadge Item = new AcsBadge();
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsBadgeCode2 = Util.NullStringToEmpty(dr["AcsBadgeCode2"]);
            Item.AcsBadgeSN = Util.NullStringToEmpty(dr["AcsBadgeSN"]);
            Item.AcsBadgeTypeID = Util.NullNumberToZero(dr["AcsBadgeTypeID"]);
            Item.AcsBadgeTypeName = Util.NullStringToEmpty(dr["AcsBadgeTypeName"]);
            Item.AcsBadgeClassificationID = Util.NullNumberToZero(dr["AcsBadgeClassificationID"]);
            Item.AcsBadgeTenantID = Util.NullNumberToZero(dr["AcsBadgeTenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
