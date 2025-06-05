using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;
using Landscape.DB.DML.DeviceFilter;

namespace Landscape.DB.BLL
{
    public class Device_BLL : BLLBase
    {
        private Device_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Device_BLL()
        {
            ItemDAL = new Device_DAL();
        }

        public List<Device> DeviceGet(          int UserID,
                                                int TenantID,
                                                int DeviceID,
                                                int DeviceClassID,
                                                int SiteID,
                                                int LocationID,
                                                int DeviceBrandID,
                                                int DeviceTypeID,
                                                int DeviceModelID,
                                                int PageNumber,
                                                int PageSize,
                                                String DeviceName,
                                                String DeviceTypeName,
                                                String DeviceSerialNumb)
        {
            Device _Item = default(Device);
            List<Device> Lista = new List<Device>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DeviceGet(    UserID,
                                                TenantID,
                                                DeviceID,
                                                DeviceClassID,
                                                SiteID,
                                                LocationID,
                                                DeviceBrandID,
                                                DeviceTypeID,
                                                DeviceModelID,
                                                PageNumber,
                                                PageSize,
                                                DeviceName,
                                                DeviceTypeName,
                                                DeviceSerialNumb);
                while (oReader.Read())
                {
                    _Item = new Device();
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

        public int DeviceUpd(int TenantID, Device Item)
        {
            return ItemDAL.DeviceUpd(TenantID, Item);
        }

        public int DevicePosUpd(int DeviceID, int DevicePlanPosX, int DevicePlanPosY, bool IsSubPlan)
        {
            return ItemDAL.DevicePosUpd(DeviceID, DevicePlanPosX, DevicePlanPosY, IsSubPlan);
        }

        public int DeviceModelSet(int DeviceID, int DeviceModelID)
        {
            return ItemDAL.DeviceModelSet(DeviceID, DeviceModelID);
        }

        public int DeviceLinkUpd(int DeviceID, int DeviceLinkID)
        {
            return ItemDAL.DeviceLinkUpd(DeviceID, DeviceLinkID);
        }

        public int DeviceDel(int DeviceID)
        {
            return ItemDAL.DeviceDel(DeviceID);
        }

        public List<DeviceFilterResultDTO> DeviceFilterGet(int userId, DeviceFilter filter, out int totalPages, out int totalCount)
        {
            totalPages = 0;
            totalCount = 0;

            List<DeviceFilterResultDTO> result = new List<DeviceFilterResultDTO>();

            try
            {
                using (SqlDataReader reader = ItemDAL.DeviceFilterGet(userId, filter))
                {
                    while (reader.Read())
                    {
                        DeviceFilterResultDTO dto = new DeviceFilterResultDTO
                        {
                            DeviceID = Util.NullNumberToZero(reader["DeviceID"]),
                            DeviceName = Util.NullStringToEmpty(reader["DeviceName"]),
                            DeviceDescr = Util.NullStringToEmpty(reader["DeviceDescr"]),
                            DeviceSerialNumb = Util.NullStringToEmpty(reader["DeviceSerialNumb"]),
                            DeviceDeviceModelID = Util.NullNumberToZero(reader["DeviceDeviceModelID"]),
                            DeviceLocationID = Util.NullNumberToZero(reader["DeviceLocationID"]),
                            DeviceLocationName = Util.NullStringToEmpty(reader["DeviceLocationName"]),
                            
                            DevicePlanPosX = Util.NullNumberToZero(reader["DevicePlanPosX"]),
                            DevicePlanPosY = Util.NullNumberToZero(reader["DevicePlanPosY"]),
                            DeviceSubPlanPosX = Util.NullNumberToZero(reader["DeviceSubPlanPosX"]),
                            DeviceSubPlanPosY = Util.NullNumberToZero(reader["DeviceSubPlanPosY"]),
                            DeviceShowPlan = Util.NullBooleanToFalse(reader["DeviceShowPlan"]),
                            DeviceShowTree = Util.NullBooleanToFalse(reader["DeviceShowTree"]),
                            DeviceSkipParentAttribs = Util.NullBooleanToFalse(reader["DeviceSkipParentAttribs"]),

                            DeviceBrandName = Util.NullStringToEmpty(reader["DeviceBrandName"]),
                            DeviceModelImgIconID = Util.NullNumberToZero(reader["DeviceModelImgIconID"]),
                            DeviceTypeImgIconID = Util.NullNumberToZero(reader["DeviceTypeImgIconID"]),
                            DeviceModelDeviceTypeID = Util.NullNumberToZero(reader["DeviceModelDeviceTypeID"]),

                            IconImgId = Util.NullNumberToZero(reader["IconImgId"]),

                            DeviceParentID = Util.NullNumberToZero(reader["DeviceParentID"]),
                            Device2ParentID = Util.NullNumberToZero(reader["Device2ParentID"]),
                            DeviceSubLocationID = Util.NullNumberToZero(reader["DeviceSubLocationID"]),
                            DevicePmlDeviceID = Util.NullNumberToZero(reader["DevicePmlDeviceID"]),
                            DeviceTagID = Util.NullNumberToZero(reader["DeviceTagID"]),

                            DeviceClassID = Util.NullNumberToZero(reader["DeviceClassID"]),
                            DeviceSiteID = Util.NullNumberToZero(reader["DeviceSiteID"]),
                            SiteName = Util.NullStringToEmpty(reader["SiteName"]),

                            CityID = Util.NullNumberToZero(reader["CityID"]),
                            ProvinceID = Util.NullNumberToZero(reader["ProvinceID"]),
                            RegionID = Util.NullNumberToZero(reader["RegionID"]),
                            CityName = Util.NullStringToEmpty(reader["CityName"]),
                            ProvinceName = Util.NullStringToEmpty(reader["ProvinceName"]),
                            RegionName = Util.NullStringToEmpty(reader["RegionName"]),

                            DeviceOnMaintenance = Util.NullBooleanToFalse(reader["DeviceOnMaintenance"]),

                            DeviceModelName = Util.NullStringToEmpty(reader["DeviceModelName"]),
                            DeviceTypeName = Util.NullStringToEmpty(reader["DeviceTypeName"]),

                            DeviceTenantID = Util.NullNumberToZero(reader["DeviceTenantID"]),
                            TenantName = Util.NullStringToEmpty(reader["TenantName"]),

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


        public int PmlParent(int DeviceID)
        {
            return ItemDAL.PmlParent(DeviceID);
        }

        Device PopulateFromReader(SqlDataReader dr)
        {
            Device Item = new Device();
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DeviceDescr = Util.NullStringToEmpty(dr["DeviceDescr"]);
            Item.DeviceSerialNumb = Util.NullStringToEmpty(dr["DeviceSerialNumb"]);
            Item.DeviceParentID = Util.NullNumberToZero(dr["DeviceParentID"]);
            Item.Device2ParentID = Util.NullNumberToZero(dr["Device2ParentID"]);
            Item.DeviceDeviceModelID = Util.NullNumberToZero(dr["DeviceDeviceModelID"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceBrandName = Util.NullStringToEmpty(dr["DeviceBrandName"]);
            Item.DeviceTenantID = Util.NullNumberToZero(dr["DeviceTenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.DeviceLocationID = Util.NullNumberToZero(dr["DeviceLocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.DeviceSiteID = Util.NullNumberToZero(dr["DeviceSiteID"]);
            Item.DeviceSubLocationID = Util.NullNumberToZero(dr["DeviceSubLocationID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.IconImgId = Util.NullNumberToZero(dr["IconImgId"]);
            Item.DevicePlanPosX = Util.NullNumberToZero(dr["DevicePlanPosX"]);
            Item.DevicePlanPosY = Util.NullNumberToZero(dr["DevicePlanPosY"]);
            Item.DeviceSubPlanPosX = Util.NullNumberToZero(dr["DevicePlanPosX"]);
            Item.DeviceSubPlanPosY = Util.NullNumberToZero(dr["DevicePlanPosY"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.DeviceTypeImgIconID = Util.NullNumberToZero(dr["DeviceTypeImgIconID"]);
            Item.DeviceModelImgIconID = Util.NullNumberToZero(dr["DeviceModelImgIconID"]);
            Item.DeviceModelDeviceTypeID = Util.NullNumberToZero(dr["DeviceModelDeviceTypeID"]);
            Item.DevicePmlDeviceID = Util.NullNumberToZero(dr["DevicePmlDeviceID"]);
            Item.DeviceTagID = Util.NullNumberToZero(dr["DeviceTagID"]);
            Item.DeviceShowPlan = Util.NullBooleanToFalse(dr["DeviceShowPlan"]);
            Item.DeviceShowTree = Util.NullBooleanToFalse(dr["DeviceShowTree"]);
            Item.DeviceSkipParentAttribs = Util.NullBooleanToFalse(dr["DeviceSkipParentAttribs"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
