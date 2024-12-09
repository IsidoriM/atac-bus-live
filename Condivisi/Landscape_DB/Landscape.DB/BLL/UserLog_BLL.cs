using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class UserLog_BLL : BLLBase
    {
        private UserLog_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public UserLog_BLL()
        {
            ItemDAL = new UserLog_DAL();
        }

        public List<UserLog> UserLogGet(    int UserID,
                                            int TenantID,
                                            UserLogGetParam Params)
        {
            UserLog _Item = default(UserLog);
            List<UserLog> Lista = new List<UserLog>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.UserLogGet(UserID, TenantID, Params);
                while (oReader.Read())
                {
                    _Item = new UserLog();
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

        UserLog PopulateFromReader(SqlDataReader dr)
        {
            UserLog Item = new UserLog();
            Item.UserLogUserID = Util.NullNumberToZero(dr["EventUserLogUserID"]);
            Item.UserLogDate = Util.NullDateTimeToMin(dr["EventUserLogDate"]);
            Item.UserLogDeviceID = Util.NullNumberToZero(dr["EventUserLogDeviceID"]);
            Item.UserLogName = Util.NullStringToEmpty(dr["EventUserLogName"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.UserName = Util.NullStringToEmpty(dr["UserName"]);
            Item.UserDescr = Util.NullStringToEmpty(dr["UserDescr"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
