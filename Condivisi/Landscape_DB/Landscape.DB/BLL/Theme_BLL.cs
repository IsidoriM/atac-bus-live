using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Theme_BLL : BLLBase
    {
        private Theme_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Theme_BLL()
        {
            ItemDAL = new Theme_DAL();
        }

        public List<Theme> ThemeGet()
        {
            Theme _Item = default(Theme);
            List<Theme> Lista = new List<Theme>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ThemeGet();
                while (oReader.Read())
                {
                    _Item = new Theme();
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

        Theme PopulateFromReader(SqlDataReader dr)
        {
            Theme Item = new Theme();
            Item.ThemeID = Util.NullNumberToZero(dr["ThemeID"]);
            Item.ThemeName = Util.NullStringToEmpty(dr["ThemeName"]);
            return Item;
        }
    }
}
