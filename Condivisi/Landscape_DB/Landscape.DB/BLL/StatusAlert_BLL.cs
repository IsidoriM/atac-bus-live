using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class StatusAlert_BLL : BLLBase
    {
        private StatusAlert_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public StatusAlert_BLL()
        {
            ItemDAL = new StatusAlert_DAL();
        }

        public List<StatusAlert> StatusAlertGet(int TenantID)
        {
            StatusAlert _Item = default(StatusAlert);
            List<StatusAlert> Lista = new List<StatusAlert>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusAlertGet(TenantID);
                while (oReader.Read())
                {
                    _Item = new StatusAlert();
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

        StatusAlert PopulateFromReader(SqlDataReader dr)
        {
            StatusAlert Item = new StatusAlert();
            Item.StatusUpdate = Util.NullDateTimeToMin(dr["StatusUpdate"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.AlertID = Util.NullNumberToZero(dr["AlertID"]);
            Item.AlertName = Util.NullStringToEmpty(dr["AlertName"]);
            Item.AlertDescr = Util.NullStringToEmpty(dr["AlertDescr"]);
            Item.AlertMessage = Util.NullStringToEmpty(dr["AlertMessage"]);
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            //Item.AlertMultiAttribID = Util.NullNumberToZero(dr["AlertMultiAttribID"]);
            Item.AlertMultiAttribStateID = Util.NullNumberToZero(dr["AlertMultiAttribStateID"]);
            Item.AlertCloseMultiAttribStateID = Util.NullNumberToZero(dr["AlertCloseMultiAttribStateID"]);
            Item.AlertActionID = Util.NullNumberToZero(dr["AlertActionID"]);
            Item.AlertActionText = Util.NullStringToEmpty(dr["AlertActionText"]);
            Item.AlertActionCommandTypeID = Util.NullNumberToZero(dr["AlertActionCommandTypeID"]);
            Item.StatusDescr = Util.NullStringToEmpty(dr["StatusDescr"]);
            Item.ProcedureID = Util.NullNumberToZero(dr["ProcedureID"]);
            Item.ProcedureName = Util.NullStringToEmpty(dr["ProcedureName"]);
            Item.StatusID = Util.NullNumberToZero(dr["StatusID"]);
            return Item;
        }
    }
}
