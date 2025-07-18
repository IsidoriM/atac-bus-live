using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;
using Landscape.DB.DML.SiteFilter;
using System.Runtime.Remoting.Messaging;

namespace Landscape.DB.BLL
{
    public class Site_BLL : BLLBase
    {
        private Site_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Site_BLL()
        {
            ItemDAL = new Site_DAL();
        }

        public List<Site> SiteGet(int UserID, int SiteID, String SiteName, string ProvinceName, string RegionName, string OrderBy, int PageNumber, int PageSize)
        {
            Site _Item = default(Site);
            List<Site> Lista = new List<Site>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteGet(UserID, SiteID, SiteName, ProvinceName, RegionName, OrderBy, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new Site();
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

        public List<SiteSubtype> SiteSubtypeGet()
        {
            SiteSubtype _Item = default(SiteSubtype);
            List<SiteSubtype> Lista = new List<SiteSubtype>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteSubtypeGet();
                while (oReader.Read())
                {
                    _Item = new SiteSubtype();
                    _Item = PopulateFromReaderType(oReader);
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

        public List<SiteType> SiteTypeGet()
        {
            SiteType item = null;
            List<SiteType> lista = new List<SiteType>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteTypeGet();

                while (oReader.Read())
                {
                    item = new SiteType();

                    item.SiteTypeID = oReader["SiteTypeID"] != DBNull.Value ? Convert.ToInt32(oReader["SiteTypeID"]) : 0;
                    item.SiteTypeName = oReader["SiteTypeName"] != DBNull.Value ? oReader["SiteTypeName"].ToString() : string.Empty;

                    lista.Add(item);
                }

                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return lista;
        }

        public List<Site> SiteUserGet(int UserID)
        {
            Site _Item = default(Site);
            List<Site> Lista = new List<Site>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteUserGet(UserID);
                while (oReader.Read())
                {
                    _Item = new Site();
                    _Item = PopulateFromReaderUser(oReader);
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

        public List<SiteInfo> SiteInfoGet(int UserID, int TenantID, int SiteID)
        {
            SiteInfo _Item = default(SiteInfo);
            List<SiteInfo> Lista = new List<SiteInfo>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteInfoGet(UserID, TenantID, SiteID);
                while (oReader.Read())
                {
                    _Item = new SiteInfo();
                    _Item = PopulateInfoFromReader(oReader);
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

        public List<Region> RegionGet()
        {
            Region _Item = default(Region);
            List<Region> Lista = new List<Region>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RegionGet();
                while (oReader.Read())
                {
                    _Item = new Region();
                    _Item = PopulateRegionFromReader(oReader);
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

        public List<SiteTenant> SiteTenantGet(int SiteID)
        {
            SiteTenant _Item = default(SiteTenant);
            List<SiteTenant> Lista = new List<SiteTenant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteTenantGet(SiteID);
                while (oReader.Read())
                {
                    _Item = new SiteTenant();
                    _Item = PopulateTenantsFromReader(oReader);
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

        public int SiteUpd(int UserID, Site Item)
        {
            return ItemDAL.SiteUpd(UserID, Item);
        }

        public int SitePositionUpd(Site Item)
        {
            return ItemDAL.SitePositionUpd(Item);
        }

        public int SiteDel(int UserID, int SiteID)
        {
            return ItemDAL.SiteDel(UserID, SiteID);
        }

        public List<SiteFilterResultDTO> SiteFilterGet(int userId, SiteFilter filter, out int totalPages, out int totalCount)
        {
            totalPages = 0;
            totalCount = 0;

            List<SiteFilterResultDTO> result = new List<SiteFilterResultDTO>();

            try
            {
                using (SqlDataReader reader = ItemDAL.SiteFilterGet(userId, filter))
                {
                    while (reader.Read())
                    {
                        SiteFilterResultDTO dto = new SiteFilterResultDTO
                        {
                            SiteID = Util.NullNumberToZero(reader["SiteID"]),
                            SiteName = Util.NullStringToEmpty(reader["SiteName"]),
                            SiteDescr = Util.NullStringToEmpty(reader["SiteDescr"]),
                            
                            EnelSaitID = Util.NullStringToEmpty(reader["EnelSaitID"]),
                            EnelSourceID = Util.NullStringToEmpty(reader["EnelSourceID"]),

                            SiteAddress = Util.NullStringToEmpty(reader["SiteAddress"]),

                            SiteLongitude = Util.NullDoubleToZero(reader["SiteLongitude"]),
                            SiteLatitude = Util.NullDoubleToZero(reader["SiteLatitude"]),

                            SiteSubtypeID = Util.NullNumberToZero(reader["SiteSubtypeID"]),
                            SiteSubtypeName = Util.NullStringToEmpty(reader["SiteSubtypeName"]),
                            SiteTypeID = Util.NullNumberToZero(reader["SiteSubtypeSiteTypeID"]),
                            SiteTypeName = Util.NullStringToEmpty(reader["SiteTypeName"]),

                            TenantID = Util.NullNumberToZero(reader["TenantID"]),
                            TenantName = Util.NullStringToEmpty(reader["TenantName"]),

                            RegionID = Util.NullNumberToZero(reader["RegionID"]),
                            RegionName = Util.NullStringToEmpty(reader["RegionName"]),
                            ProvinceID = Util.NullNumberToZero(reader["ProvinceID"]),
                            ProvinceName = Util.NullStringToEmpty(reader["ProvinceName"]),
                            CityID = Util.NullNumberToZero(reader["CityID"]),
                            CityName = Util.NullStringToEmpty(reader["CityName"]),

                            RowNum = Util.NullNumberToZero(reader["RowNum"])
                        };

                        // Imposta i totali solo dalla prima riga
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



        Site PopulateFromReader(SqlDataReader dr)
        {
            Site Item = new Site();
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.SiteDescr = Util.NullStringToEmpty(dr["SiteDescr"]);
            Item.SiteLongitude = Util.NullDoubleToZero(dr["SiteLongitude"]);
            Item.SiteLatitude = Util.NullDoubleToZero(dr["SiteLatitude"]);
            Item.SiteImgIconID = Util.NullNumberToZero(dr["SiteImgIconID"]);
            Item.SiteCityID = Util.NullNumberToZero(dr["SiteCityID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.SiteCityID = Util.NullNumberToZero(dr["SiteCityID"]);
            Item.SiteTenantID = Util.NullNumberToZero(dr["SiteTenantID"]);
            Item.SiteTenantName = Util.NullStringToEmpty(dr["SiteTenantName"]);
            Item.CityName = Util.NullStringToEmpty(dr["CityName"]);
            Item.RegionID = Util.NullNumberToZero(dr["RegionID"]);
            Item.RegionName = Util.NullStringToEmpty(dr["RegionName"]);
            Item.CityProvinceID = Util.NullNumberToZero(dr["CityProvinceID"]);
            Item.ProvinceName = Util.NullStringToEmpty(dr["ProvinceName"]);
            Item.SiteSubtypeID = Util.NullNumberToZero(dr["SiteSubtypeID"]);
            Item.SiteSubtypeName = Util.NullStringToEmpty(dr["SiteSubtypeName"]);
            Item.EnelSaitID = Util.NullStringToEmpty(dr["EnelSaitID"]);
            Item.EnelSourceID = Util.NullStringToEmpty(dr["EnelSourceID"]);
            return Item;
        }

        Site PopulateFromReaderUser(SqlDataReader dr)
        {
            Site Item = new Site();
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteTenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.SiteDescr = Util.NullStringToEmpty(dr["SiteDescr"]);
            Item.SiteLongitude = Util.NullDoubleToZero(dr["SiteLongitude"]);
            Item.SiteLatitude = Util.NullDoubleToZero(dr["SiteLatitude"]);
            Item.SiteImgIconID = Util.NullNumberToZero(dr["SiteImgIconID"]);
            Item.SiteCityID = Util.NullNumberToZero(dr["SiteCityID"]);
            return Item;
        }

        Region PopulateRegionFromReader(SqlDataReader dr)
        {
            Region Item = new Region();
            Item.RegionID = Util.NullNumberToZero(dr["RegionID"]);
            Item.RegionName = Util.NullStringToEmpty(dr["RegionName"]);
            Item.RegionDescr = Util.NullStringToEmpty(dr["RegionDescr"]);
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.TenantCodTerr = Util.NullStringToEmpty(dr["TenantCodTerr"]);
            return Item;
        }

        SiteSubtype PopulateFromReaderType(SqlDataReader dr)
        {
            SiteSubtype Item = new SiteSubtype();
            Item.SiteSubtypeID = Util.NullNumberToZero(dr["SiteSubtypeID"]);
            Item.SiteSubtypeName = Util.NullStringToEmpty(dr["SiteSubtypeName"]);
            Item.SiteTypeID = Util.NullNumberToZero(dr["SiteTypeID"]);
            Item.SiteTypeName = Util.NullStringToEmpty(dr["SiteTypeName"]);
            return Item;
        }

        SiteInfo PopulateInfoFromReader(SqlDataReader dr)
        {
            SiteInfo Item = new SiteInfo();
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.SiteDescr = Util.NullStringToEmpty(dr["SiteDescr"]);
            Item.SiteLongitude = Util.NullDoubleToZero(dr["SiteLongitude"]);
            Item.SiteLatitude = Util.NullDoubleToZero(dr["SiteLatitude"]);
            Item.SiteImgIconID = Util.NullNumberToZero(dr["SiteImgIconID"]);
            Item.Areas = Util.NullNumberToZero(dr["Area"]);
            Item.Devices = Util.NullNumberToZero(dr["Device"]);
            Item.Sensors = Util.NullNumberToZero(dr["Sensor"]);
            Item.PMLs = Util.NullNumberToZero(dr["PML"]);
            Item.Alarms = Util.NullNumberToZero(dr["Alarm"]);
            Item.MultiAttribStatePriorityID = Util.NullNumberToZero(dr["MultiAttribStatePriorityID"]);
            Item.StatePriorityColorBg = Util.NullStringToEmpty(dr["StatePriorityColorBg"]);
            return Item;
        }

        SiteTenant PopulateTenantsFromReader(SqlDataReader dr)
        {
            SiteTenant Item = new SiteTenant();
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteTenantID = Util.NullNumberToZero(dr["SiteTenantID"]);
            return Item;
        }
    }
}
