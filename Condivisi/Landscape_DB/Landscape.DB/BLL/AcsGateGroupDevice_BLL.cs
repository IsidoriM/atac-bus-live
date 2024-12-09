using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsGateGroupDevice_BLL : BLLBase
    {
        private AcsGateGroupDevice_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsGateGroupDevice_BLL()
        {
            ItemDAL = new AcsGateGroupDevice_DAL();
        }

        public List<AcsGateGroupDevice> AcsGateGroupDeviceGet(int AcsGateGroupDeviceID, int DeviceID, int AcsGateGroupID, int PageNumber, int PageSize)
        {
            AcsGateGroupDevice _Item = default(AcsGateGroupDevice);
            List<AcsGateGroupDevice> Lista = new List<AcsGateGroupDevice>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsGateGroupDeviceGet(AcsGateGroupDeviceID, DeviceID, AcsGateGroupID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsGateGroupDevice();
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

        public int AcsGateGroupDeviceUpd(int TenantID, AcsGateGroupDevice Item)
        {
            return ItemDAL.AcsGateGroupDeviceUpd(TenantID, Item);
        }

        public int AcsGateGroupDeviceDel(int TenantID, int AcsGateGroupDeviceID)
        {
            return ItemDAL.AcsGateGroupDeviceDel(TenantID, AcsGateGroupDeviceID);
        }

        AcsGateGroupDevice PopulateFromReader(SqlDataReader dr)
        {
            AcsGateGroupDevice Item = new AcsGateGroupDevice();
            Item.AcsGateGroupDeviceID = Util.NullNumberToZero(dr["AcsGateGroupDeviceID"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.AcsGateGroupID = Util.NullNumberToZero(dr["AcsGateGroupID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
