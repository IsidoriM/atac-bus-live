using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class AreaDevice_BLL : BLLBase
    {
        private AreaDevice_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AreaDevice_BLL()
        {
            ItemDAL = new AreaDevice_DAL();
        }

        public List<AreaDevice> AreaDeviceGet(int AreaDeviceID, int PageNumber, int PageSize, String AreaName, String DeviceName)
        {
            AreaDevice _Item = default(AreaDevice);
            List<AreaDevice> Lista = new List<AreaDevice>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AreaDeviceGet(AreaDeviceID, PageNumber, PageSize, AreaName, DeviceName);
                while (oReader.Read())
                {
                    _Item = new AreaDevice();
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

        public int AreaDeviceUpd(AreaDevice Item)
        {
            return ItemDAL.AreaDeviceUpd(Item);
        }

        public int AreaDeviceDel(int AreaDeviceID)
        {
            return ItemDAL.AreaDeviceDel(AreaDeviceID);
        }

        AreaDevice PopulateFromReader(SqlDataReader dr)
        {
            AreaDevice Item = new AreaDevice();
            Item.AreaDeviceID = Util.NullNumberToZero(dr["AreaDeviceID"]);
            Item.AreaDeviceAreaID = Util.NullNumberToZero(dr["AreaDeviceAreaID"]);
            Item.AreaDeviceDeviceID = Util.NullNumberToZero(dr["AreaDeviceDeviceID"]);
            Item.AreaName = Util.NullStringToEmpty(dr["AreaName"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
