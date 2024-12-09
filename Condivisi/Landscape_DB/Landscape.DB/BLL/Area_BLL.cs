using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Area_BLL : BLLBase
    {
        private Area_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Area_BLL()
        {
            ItemDAL = new Area_DAL();
        }

        public List<Area> AreaGet(int UserID, int AreaID, int AreaSiteID, int PageNumber, int PageSize, String AreaName)
        {
            Area _Item = default(Area);
            List<Area> Lista = new List<Area>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AreaGet(UserID, AreaID, AreaSiteID, PageNumber, PageSize, AreaName);
                while (oReader.Read())
                {
                    _Item = new Area();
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

        public int AreaUpd(Area Item)
        {
            return ItemDAL.AreaUpd(Item);
        }

        public int AreaPolygonUpd(int AreaID, String AreaPolygon)
        {
            return ItemDAL.AreaPolygonUpd(AreaID, AreaPolygon);
        }

        public int AreaDel(int AreaID)
        {
            return ItemDAL.AreaDel(AreaID);
        }

        Area PopulateFromReader(SqlDataReader dr)
        {
            Area Item = new Area();
            Item.AreaID = Util.NullNumberToZero(dr["AreaID"]);
            Item.AreaName = Util.NullStringToEmpty(dr["AreaName"]);
            Item.AreaDescr = Util.NullStringToEmpty(dr["AreaDescr"]);
            Item.AreaIsPhysical = Util.NullBooleanToFalse(dr["AreaIsPhysical"]);
            Item.AreaLocationID = Util.NullNumberToZero(dr["AreaLocationID"]);
            Item.AreaSiteID = Util.NullNumberToZero(dr["AreaSiteID"]);
            Item.AreaPolygon = Util.NullStringToEmpty(dr["AreaPolygon"]);
            Item.AreaIconID = Util.NullNumberToZero(dr["AreaIconID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
