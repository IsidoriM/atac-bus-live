using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Alert_BLL : BLLBase
    {
        private Alert_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Alert_BLL()
        {
            ItemDAL = new Alert_DAL();
        }

        public List<Alert> AlertGet(int AlertID, int AlertSiteID, int PageNumber, int PageSize)
        {
            Alert _Item = default(Alert);
            List<Alert> Lista = new List<Alert>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AlertGet(AlertID, AlertSiteID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new Alert();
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

        public int AlertUpd(Alert Item)
        {
            return ItemDAL.AlertUpd(Item);
        }

        public int AlertDel(int AlertID)
        {
            return ItemDAL.AlertDel(AlertID);
        }

        Alert PopulateFromReader(SqlDataReader dr)
        {
            Alert Item = new Alert();
            Item.AlertID = Util.NullNumberToZero(dr["AlertID"]);
            Item.AlertName = Util.NullStringToEmpty(dr["AlertName"]);
            Item.AlertDescr = Util.NullStringToEmpty(dr["AlertDescr"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.AlertDeviceID = Util.NullNumberToZero(dr["AlertDeviceID"]);
            Item.AlertDeviceTypeID = Util.NullNumberToZero(dr["AlertDeviceTypeID"]);
            Item.AlertDeviceModelID = Util.NullNumberToZero(dr["AlertDeviceModelID"]);
            Item.AlertAttribID = Util.NullNumberToZero(dr["AlertAttribID"]);
            Item.AlertMultiAttribStateID = Util.NullNumberToZero(dr["AlertMultiAttribStateID"]);
            Item.AlertCloseMultiAttribStateID = Util.NullNumberToZero(dr["AlertCloseMultiAttribStateID"]);
            Item.AlertMessage = Util.NullStringToEmpty(dr["AlertMessage"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
