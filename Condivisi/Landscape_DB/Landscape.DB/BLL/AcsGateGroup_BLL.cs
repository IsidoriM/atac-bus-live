using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsGateGroupFilter;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsGateGroup_BLL : BLLBase
    {
        private AcsGateGroup_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsGateGroup_BLL()
        {
            ItemDAL = new AcsGateGroup_DAL();
        }

        public List<AcsGateGroup> AcsGateGroupGet(int UserID, int TenantID, int AcsGateGroupID, string AcsGateGroupName, int AcsGateGroupLocationID, string AcsGateGroupLocationName, int PageNumber, int PageSize)
        {
            AcsGateGroup _Item = default(AcsGateGroup);
            List<AcsGateGroup> Lista = new List<AcsGateGroup>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsGateGroupGet(UserID, TenantID, AcsGateGroupID, AcsGateGroupName, AcsGateGroupLocationID, AcsGateGroupLocationName, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsGateGroup();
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

        public int AcsGateGroupUpd(int UserID, int TenantID, AcsGateGroup Item)
        {
            return ItemDAL.AcsGateGroupUpd(UserID, TenantID, Item);
        }

        public List<AcsGateGroupFilterResultDTO> AcsGateGroupFilterGet(int userId, AcsGateGroupFilter filter, out int totalPages, out int totalCount)
        {
            totalPages = 0;
            totalCount = 0;

            List<AcsGateGroupFilterResultDTO> result = new List<AcsGateGroupFilterResultDTO>();

            try
            {
                using (SqlDataReader reader = ItemDAL.AcsGateGroupFilterGet(userId, filter))
                {
                    while (reader.Read())
                    {
                        AcsGateGroupFilterResultDTO dto = new AcsGateGroupFilterResultDTO
                        {
                            AcsGateGroupID = Util.NullNumberToZero(reader["AcsGateGroupID"]),
                            AcsGateGroupName = Util.NullStringToEmpty(reader["AcsGateGroupName"]),
                            AcsGateGroupLocationID = Util.NullNumberToZero(reader["AcsGateGroupLocationID"]),

                            LocationName = Util.NullStringToEmpty(reader["LocationName"]),
                            LocationSiteID = Util.NullNumberToZero(reader["LocationSiteID"]), 
                            SiteName = Util.NullStringToEmpty(reader["SiteName"]),
                            CityID = Util.NullNumberToZero(reader["CityID"]),             
                            CityName = Util.NullStringToEmpty(reader["CityName"]),
                            ProvinceID = Util.NullNumberToZero(reader["ProvinceID"]),     
                            ProvinceName = Util.NullStringToEmpty(reader["ProvinceName"]),
                            RegionID = Util.NullNumberToZero(reader["RegionID"]),         
                            RegionName = Util.NullStringToEmpty(reader["RegionName"]),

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
                throw new Exception("Errore nel BLL durante il recupero dei dati di AcsGateGroup.", ex);
            }

            return result;
        }

        public int AcsGateGroupDel(int TenantID, int AcsGateGroupID)
        {
            return ItemDAL.AcsGateGroupDel(TenantID, AcsGateGroupID);
        }

        AcsGateGroup PopulateFromReader(SqlDataReader dr)
        {
            AcsGateGroup Item = new AcsGateGroup();
            Item.AcsGateGroupID = Util.NullNumberToZero(dr["AcsGateGroupID"]);
            Item.AcsGateGroupName = Util.NullStringToEmpty(dr["AcsGateGroupName"]);
            Item.AcsGateGroupLocationID = Util.NullNumberToZero(dr["AcsGateGroupLocationID"]);
            Item.AcsGateGroupLocationName = Util.NullStringToEmpty(dr["AcsGateGroupLocationName"]);
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
