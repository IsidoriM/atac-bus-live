using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Tenant_BLL : BLLBase
    {
        private Tenant_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Tenant_BLL()
        {
            ItemDAL = new Tenant_DAL();
        }

        public List<Tenant> TenantGet(int UserID, int TenantID, string TenantName, int PageNumber, int PageSize)
        {
            Tenant _Item = default(Tenant);
            List<Tenant> Lista = new List<Tenant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TenantGet(UserID, TenantID, TenantName, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new Tenant();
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
        public List<Tenant> TenantImgGet(int TenantID)
        {
            Tenant _Item = default(Tenant);
            List<Tenant> Lista = new List<Tenant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TenantImgGet(TenantID);
                while (oReader.Read())
                {
                    _Item = new Tenant();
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


        public List<Tenant> TenantThumbGet(int TenantID)
        {
            Tenant _Item = default(Tenant);
            List<Tenant> Lista = new List<Tenant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TenantThumbGet(TenantID);
                while (oReader.Read())
                {
                    _Item = new Tenant();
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

        public int TenantUpd(Tenant Item)
        {
            return ItemDAL.TenantUpd(Item);
        }

        public int TenantDel(int TenantID)
        {
            return ItemDAL.TenantDel(TenantID);
        }

        public int UserTenantUpd(int CurrentUserID, int UserID, int[] Tenants)
        {
            return ItemDAL.UserTenantUpd(CurrentUserID, UserID, Tenants);
        }

        Tenant PopulateFromReader(SqlDataReader dr)
        {
            Tenant Item = new Tenant();
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.ThemeName = Util.NullStringToEmpty(dr["ThemeName"]);
            Item.TenantDescr = Util.NullStringToEmpty(dr["TenantDescr"]);
            Item.TenantThemeID = Util.NullNumberToZero(dr["TenantThemeID"]);
            return Item;
        }
        Tenant PopulateFromReaderImg(SqlDataReader dr)
        {
            Tenant Item = new Tenant();
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.TenantDescr = Util.NullStringToEmpty(dr["TenantDescr"]);
            Item.TenantThemeID = Util.NullNumberToZero(dr["TenantThemeID"]);
            Item.TenantImage = !dr.IsDBNull(dr.GetOrdinal("TenantImage")) ? dr.GetSqlBinary(dr.GetOrdinal("TenantImage")).Value : null;
            return Item;
        }

        Tenant PopulateFromReaderThumb(SqlDataReader dr)
        {
            Tenant Item = new Tenant();
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.TenantDescr = Util.NullStringToEmpty(dr["TenantDescr"]);
            Item.TenantThemeID = Util.NullNumberToZero(dr["TenantThemeID"]);
            Item.TenantThumb = !dr.IsDBNull(dr.GetOrdinal("TenantThumb")) ? dr.GetSqlBinary(dr.GetOrdinal("TenantThumb")).Value : null;
            return Item;
        }
    }
}
