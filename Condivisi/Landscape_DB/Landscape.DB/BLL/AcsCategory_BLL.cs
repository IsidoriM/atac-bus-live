using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.CategoryFilter;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsCategory_BLL : BLLBase
    {
        private AcsCategory_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsCategory_BLL()
        {
            ItemDAL = new AcsCategory_DAL();
        }

        public List<AcsCategory> AcsCategoryGet(int UserID, int TenantID,int AcsCategoryID, string AcsCategoryName, DateTime? AcsCategoryDateStart, DateTime? AcsCategoryDateEnd,bool? AcsCategoryFreeAccess, int PageNumber, int PageSize)
        {
            AcsCategory _Item = default(AcsCategory);
            List<AcsCategory> Lista = new List<AcsCategory>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsCategoryGet(UserID, TenantID, AcsCategoryID, AcsCategoryName, AcsCategoryDateStart, AcsCategoryDateEnd, AcsCategoryFreeAccess, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsCategory();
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

        public int AcsCategoryUpd(int UserID, int TenantID, AcsCategory Item)
        {
            return ItemDAL.AcsCategoryUpd(UserID, TenantID, Item);
        }

        public List<AcsCategoryFilterResultDTO> AcsCategoryFilterGet(int userId, AcsCategoryFilter filter, out int totalPages, out int totalCount)
        {
            totalPages = 0;
            totalCount = 0;

            List<AcsCategoryFilterResultDTO> result = new List<AcsCategoryFilterResultDTO>();

            try
            {
                using (SqlDataReader reader = ItemDAL.AcsCategoryFilterGet(userId, filter))
                {
                    while (reader.Read())
                    {
                        AcsCategoryFilterResultDTO dto = new AcsCategoryFilterResultDTO
                        {
                            AcsCategoryID = Util.NullNumberToZero(reader["AcsCategoryID"]),
                            AcsCategoryName = Util.NullStringToEmpty(reader["AcsCategoryName"]),
                            AcsCategoryDateStart = reader.IsDBNull(reader.GetOrdinal("AcsCategoryDateStart")) ? "" : reader.GetDateTime(reader.GetOrdinal("AcsCategoryDateStart")).ToString("dd/MM/yyyy"),
                            AcsCategoryDateEnd = reader.IsDBNull(reader.GetOrdinal("AcsCategoryDateEnd")) ? "" : reader.GetDateTime(reader.GetOrdinal("AcsCategoryDateEnd")).ToString("dd/MM/yyyy"),
                            AcsCategoryFreeAccess = Util.NullBooleanToFalse(reader["AcsCategoryFreeAccess"]),
                            AcsCategoryColor = Util.NullStringToEmpty(reader["AcsCategoryColor"]),
                            TenantName = Util.NullStringToEmpty(reader["TenantName"]),
                            TenantID = Util.NullNumberToZero(reader["TenantID"]),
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
                throw new Exception("Errore nel BLL durante il recupero delle AcsCategory.", ex);
            }

            return result;
        }

        public int AcsCategoryDel(int AcsCategoryID)
        {
            return ItemDAL.AcsCategoryDel(AcsCategoryID);
        }

        AcsCategory PopulateFromReader(SqlDataReader dr)
        {
            AcsCategory Item = new AcsCategory();
            Item.AcsCategoryID = Util.NullNumberToZero(dr["AcsCategoryID"]);
            Item.AcsCategoryName = Util.NullStringToEmpty(dr["AcsCategoryName"]);
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.AcsCategoryDateStart = Util.DateTimeToString(Util.NullDateTimeToDBNull(dr["AcsCategoryDateStart"]));
            Item.AcsCategoryDateEnd = Util.DateTimeToString(Util.NullDateTimeToDBNull(dr["AcsCategoryDateEnd"]));
            Item.AcsCategoryColor = Util.NullStringToEmpty(dr["AcsCategoryColor"]);
            Item.AcsCategoryFreeAccess = Util.NullBooleanToFalse(dr["AcsCategoryFreeAccess"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
