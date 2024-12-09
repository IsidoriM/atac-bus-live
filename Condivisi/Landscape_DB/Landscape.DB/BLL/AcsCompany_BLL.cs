using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.BLL
{
    public class AcsCompany_BLL : BLLBase
    {
        private AcsCompany_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsCompany_BLL()
        {
            ItemDAL = new AcsCompany_DAL();
        }

        public List<AcsCompany> AcsCompanyGet(int AcsCompanyID, string AcsCompanyName, string AcsCompanyDescription, int PageNumber, int PageSize)
        {
            AcsCompany _Item = default(AcsCompany);
            List<AcsCompany> Lista = new List<AcsCompany>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsCompanyGet(AcsCompanyID, AcsCompanyName, AcsCompanyDescription, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsCompany();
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

        public int AcsCompanyUpd(AcsCompany Item)
        {
            return ItemDAL.AcsCompanyUpd(Item);
        }

        public int AcsCompanyDel(int AcsBadgeTypeID)
        {
            return ItemDAL.AcsCompanyDel(AcsBadgeTypeID);
        }

        AcsCompany PopulateFromReader(SqlDataReader dr)
        {
            AcsCompany Item = new AcsCompany();
            Item.AcsCompanyID = Util.NullNumberToZero(dr["AcsCompanyID"]);
            Item.AcsCompanyName = Util.NullStringToEmpty(dr["AcsCompanyName"]);
            Item.AcsCompanyDescription = Util.NullStringToEmpty(dr["AcsCompanyDescription"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
