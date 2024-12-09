using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class SkedJob_BLL : BLLBase
    {
        private SkedJob_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public SkedJob_BLL()
        {
            ItemDAL = new SkedJob_DAL();
        }

        //SkedDayJobGet

        public List<SkedJob> SkedDayJobGet(DateTime? SkedStartDate, DateTime? SkedEndDate, int SkedJobSiteID)
        {
            SkedJob _Item = default(SkedJob);
            List<SkedJob> Lista = new List<SkedJob>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SkedDayJobGet(SkedStartDate, SkedEndDate, SkedJobSiteID);
                while (oReader.Read())
                {
                    _Item = new SkedJob();
                    _Item = PopulateFromReaderDay(oReader);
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

        public List<SkedJob> SkedJobGet(int SkedJobID, int SkedJobSiteID, String SkedJobName, int PageNumber, int PageSize)
        {
            SkedJob _Item = default(SkedJob);
            List<SkedJob> Lista = new List<SkedJob>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SkedJobGet(SkedJobID, SkedJobSiteID, SkedJobName, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new SkedJob();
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

        public int SkedCloneDay(SkedCloneDay Item)
        {
            return ItemDAL.SkedCloneDay(Item);
        }

        public int SkedJobUpd(SkedJob Item)
        {
            return ItemDAL.SkedJobUpd(Item);
        }

        public int SkedJobDel(int SkedJobID)
        {
            return ItemDAL.SkedJobDel(SkedJobID);
        }

        SkedJob PopulateFromReader(SqlDataReader dr)
        {
            SkedJob Item = new SkedJob();
            Item.SkedJobID = Util.NullNumberToZero(dr["SkedJobID"]);
            Item.SkedJobDescr = Util.NullStringToEmpty(dr["SkedJobDescr"]);
            Item.SkedJobName = Util.NullStringToEmpty(dr["SkedJobName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }

        SkedJob PopulateFromReaderDay(SqlDataReader dr)
        {
            SkedJob Item = new SkedJob();
            Item.SkedID = Util.NullNumberToZero(dr["SkedID"]);
            Item.SkedJobID = Util.NullNumberToZero(dr["SkedJobID"]);
            Item.SkedExecuted = Util.NullBooleanToFalse(dr["SkedExecuted"]);
            Item.SkedDate = Util.NullDateTimeToMin(dr["SkedDate"]);
            Item.SkedJobDescr = Util.NullStringToEmpty(dr["SkedJobDescr"]);
            Item.SkedJobName = Util.NullStringToEmpty(dr["SkedJobName"]);
            return Item;
        }
    }
}
