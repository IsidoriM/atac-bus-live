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
    public class AcsRole_BLL : BLLBase
    {
        private AcsRole_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsRole_BLL()
        {
            ItemDAL = new AcsRole_DAL();
        }

        public List<AcsRole> AcsRoleGet(int AcsRoleID, string AcsRoleName, string AcsRoleDescription, int PageNumber, int PageSize)
        {
            AcsRole _Item = default(AcsRole);
            List<AcsRole> Lista = new List<AcsRole>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsRoleGet(AcsRoleID, AcsRoleName, AcsRoleDescription, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsRole();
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

        public int AcsRoleUpd(AcsRole Item)
        {
            return ItemDAL.AcsRoleUpd(Item);
        }

        public int AcsRoleDel(int AcsBadgeTypeID)
        {
            return ItemDAL.AcsRoleDel(AcsBadgeTypeID);
        }

        AcsRole PopulateFromReader(SqlDataReader dr)
        {
            AcsRole Item = new AcsRole();
            Item.AcsRoleID = Util.NullNumberToZero(dr["AcsRoleID"]);
            Item.AcsRoleName = Util.NullStringToEmpty(dr["AcsRoleName"]);
            Item.AcsRoleDescription = Util.NullStringToEmpty(dr["AcsRoleDescription"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
