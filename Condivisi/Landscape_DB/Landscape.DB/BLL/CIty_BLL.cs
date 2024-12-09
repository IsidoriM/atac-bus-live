using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class City_BLL : BLLBase
    {
        private City_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public City_BLL()
        {
            ItemDAL = new City_DAL();
        }

        public List<City> CityGet()
        {
            City _Item = default(City);
            List<City> Lista = new List<City>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.CityGet();
                while (oReader.Read())
                {
                    _Item = new City();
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

        City PopulateFromReader(SqlDataReader dr)
        {
            City Item = new City();
            Item.CityID = Util.NullNumberToZero(dr["CityID"]);
            Item.CityName = Util.NullStringToEmpty(dr["CityName"]);
            return Item;
        }
    }
}
