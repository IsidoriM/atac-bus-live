using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class CamRec_BLL : BLLBase
    {
        private CamRec_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public CamRec_BLL()
        {
            ItemDAL = new CamRec_DAL();
        }

        public List<CamRec> CamRecGet()
        {
            CamRec _Item = default(CamRec);
            List<CamRec> Lista = new List<CamRec>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.CamRecGet();
                while (oReader.Read())
                {
                    _Item = new CamRec();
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

        public int CamRecRequestAdd(int StatusHistoryID)
        {
            return ItemDAL.CamRecRequestAdd(StatusHistoryID);
        }

        CamRec PopulateFromReader(SqlDataReader dr)
        {
            CamRec Item = new CamRec();
            Item.CamRecCamDeviceID = Util.NullNumberToZero(dr["CamRecCamDeviceID"]);
            Item.CamRecDeviceID = Util.NullNumberToZero(dr["CamRecDeviceID"]);
            return Item;
        }
    }
}
