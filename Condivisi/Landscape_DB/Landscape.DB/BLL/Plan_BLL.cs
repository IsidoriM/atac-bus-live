using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Plan_BLL : BLLBase
    {
        private Plan_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Plan_BLL()
        {
            ItemDAL = new Plan_DAL();
        }

        public List<Plan> PlanGet(int UserID, int PlanID, int SiteID, int PageNumber, int PageSize, String PlanName, String SiteName)
        {
            Plan _Item = default(Plan);
            List<Plan> Lista = new List<Plan>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.PlanGet(UserID, PlanID, SiteID, PageNumber, PageSize, PlanName, SiteName);
                while (oReader.Read())
                {
                    _Item = new Plan();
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

        public List<Plan> PlanImgGet(int UserID, int PlanID, int SiteID)
        {
            Plan _Item = default(Plan);
            List<Plan> Lista = new List<Plan>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.PlanImgGet(UserID, PlanID, SiteID);
                while (oReader.Read())
                {
                    _Item = new Plan();
                    _Item = PopulateFromReaderImg(oReader);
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


        public List<Plan> PlanThumbGet(int UserID, int PlanID, int SiteID)
        {
            Plan _Item = default(Plan);
            List<Plan> Lista = new List<Plan>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.PlanThumbGet(UserID, PlanID, SiteID);
                while (oReader.Read())
                {
                    _Item = new Plan();
                    _Item = PopulateFromReaderThumb(oReader);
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

        public int PlanUpd(Plan Item)
        {
            return ItemDAL.PlanUpd(Item);
        }

        public int PlanDel( int PlanID)
        {
            return ItemDAL.PlanDel(PlanID);
        }

        Plan PopulateFromReader(SqlDataReader dr)
        {
            Plan Item = new Plan();
            Item.PlanID = Util.NullNumberToZero(dr["PlanID"]);
            Item.PlanName = Util.NullStringToEmpty(dr["PlanName"]);
            Item.PlanDescr = Util.NullStringToEmpty(dr["PlanDescr"]);
            Item.PlanSiteID = Util.NullNumberToZero(dr["PlanSiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }

        Plan PopulateFromReaderImg(SqlDataReader dr)
        {
            Plan Item = new Plan();
            Item.PlanID = Util.NullNumberToZero(dr["PlanID"]);
            Item.PlanName = Util.NullStringToEmpty(dr["PlanName"]);
            Item.PlanDescr = Util.NullStringToEmpty(dr["PlanDescr"]);
            Item.PlanSiteID = Util.NullNumberToZero(dr["PlanSiteID"]);
            Item.PlanImage = !dr.IsDBNull(dr.GetOrdinal("PlanImage")) ? dr.GetSqlBinary(dr.GetOrdinal("PlanImage")).Value : null;
            Item.PlanFileName = Util.NullStringToEmpty(dr["PlanFileName"]);
            return Item;
        }

        Plan PopulateFromReaderThumb(SqlDataReader dr)
        {
            Plan Item = new Plan();
            Item.PlanID = Util.NullNumberToZero(dr["PlanID"]);
            Item.PlanName = Util.NullStringToEmpty(dr["PlanName"]);
            Item.PlanDescr = Util.NullStringToEmpty(dr["PlanDescr"]);
            Item.PlanSiteID = Util.NullNumberToZero(dr["PlanSiteID"]);
            Item.PlanThumb = !dr.IsDBNull(dr.GetOrdinal("PlanThumb")) ? dr.GetSqlBinary(dr.GetOrdinal("PlanThumb")).Value : null;
            return Item;
        }
    }
}
