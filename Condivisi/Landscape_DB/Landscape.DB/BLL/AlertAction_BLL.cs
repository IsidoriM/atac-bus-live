using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class AlertAction_BLL : BLLBase
    {
        private AlertAction_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AlertAction_BLL()
        {
            ItemDAL = new AlertAction_DAL();
        }

        public List<AlertAction> AlertActionGet(int AlertActionID, int AlertActionAlertID)
        {
            AlertAction _Item = default(AlertAction);
            List<AlertAction> Lista = new List<AlertAction>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AlertActionGet(AlertActionID, AlertActionAlertID);
                while (oReader.Read())
                {
                    _Item = new AlertAction();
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

        public int AlertActionUpd(AlertAction Item)
        {
            return ItemDAL.AlertActionUpd(Item);
        }

        public int AlertActionDel(int AlertActionID)
        {
            return ItemDAL.AlertActionDel(AlertActionID);
        }

        AlertAction PopulateFromReader(SqlDataReader dr)
        {
            AlertAction Item = new AlertAction();
            Item.AlertActionID = Util.NullNumberToZero(dr["AlertActionID"]);
            Item.AlertActionAlertID = Util.NullNumberToZero(dr["AlertActionAlertID"]);
            Item.AlertActionText = Util.NullStringToEmpty(dr["AlertActionText"]);
            Item.AlertActionCommandTypeID = Util.NullNumberToZero(dr["AlertActionCommandTypeID"]);
            return Item;
        }
    }
}
