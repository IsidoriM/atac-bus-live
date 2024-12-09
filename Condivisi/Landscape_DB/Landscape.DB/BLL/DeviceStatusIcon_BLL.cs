using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class DeviceStatusIcon_BLL : BLLBase
    {
        private DeviceStatusIcon_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public DeviceStatusIcon_BLL()
        {
            ItemDAL = new DeviceStatusIcon_DAL();
        }

        public List<DeviceStatusIcon> DeviceStatusIconGet(int DeviceStatusIconID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            DeviceStatusIcon _Item = default(DeviceStatusIcon);
            List<DeviceStatusIcon> Lista = new List<DeviceStatusIcon>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DeviceStatusIconGet(DeviceStatusIconID, PageNumber, PageSize, DeviceTypeName);
                while (oReader.Read())
                {
                    _Item = new DeviceStatusIcon();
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

        public int DeviceStatusIconUpd(DeviceStatusIcon Item)
        {
            return ItemDAL.DeviceStatusIconUpd(Item);
        }

        public int DeviceStatusIconDel(int DeviceStatusIconID)
        {
            return ItemDAL.DeviceStatusIconDel(DeviceStatusIconID);
        }

        DeviceStatusIcon PopulateFromReader(SqlDataReader dr)
        {
            DeviceStatusIcon Item = new DeviceStatusIcon();
            Item.DeviceStatusIconID = Util.NullNumberToZero(dr["DeviceStatusIconID"]);
            Item.DeviceStatusIconDeviceTypeID = Util.NullNumberToZero(dr["DeviceStatusIconDeviceTypeID"]);
            Item.DeviceStatusIconMultiAttribStateID = Util.NullNumberToZero(dr["DeviceStatusIconMultiAttribStateID"]);
            Item.DeviceStatusIconIconID = Util.NullNumberToZero(dr["DeviceStatusIconIconID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.IconName = Util.NullStringToEmpty(dr["IconName"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
