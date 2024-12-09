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
    public class AcsBadgeClassification_BLL : BLLBase
    {
        private AcsBadgeClassification_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsBadgeClassification_BLL()
        {
            ItemDAL = new AcsBadgeClassification_DAL();
        }

        public List<AcsBadgeClassification> AcsBadgeClassificationGet(int UserID, int AcsBadgeClassificationID, string AcsBadgeClassificationName,int PageNumber, int PageSize)
        {
            AcsBadgeClassification _Item = default(AcsBadgeClassification);
            List<AcsBadgeClassification> Lista = new List<AcsBadgeClassification>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsBadgeClassificationGet(UserID, AcsBadgeClassificationID, AcsBadgeClassificationName,  PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsBadgeClassification();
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

        public List<AcsBadgeClassification> AcsUserBadgeClassificationGet(int UserID)
        {
            AcsBadgeClassification _Item = default(AcsBadgeClassification);
            List<AcsBadgeClassification> Lista = new List<AcsBadgeClassification>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserBadgeClassificationGet(UserID);
                while (oReader.Read())
                {
                    _Item = new AcsBadgeClassification();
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


        AcsBadgeClassification PopulateFromReader(SqlDataReader dr)
        {
            AcsBadgeClassification Item = new AcsBadgeClassification();
            Item.AcsBadgeClassificationID = Util.NullNumberToZero(dr["AcsBadgeClassificationID"]);
            Item.AcsBadgeClassificationName = Util.NullStringToEmpty(dr["AcsBadgeClassificationName"]);
            Item.AcsBadgeClassificationDescription = Util.NullStringToEmpty(dr["AcsBadgeClassificationDescription"]);
            Item.AcsBadgeClassificationColor = Util.NullStringToEmpty(dr["AcsBadgeClassificationColor"]);

            if (Util.ColumnExists(dr, "Managed"))
                Item.Managed = Util.NullBooleanToFalse(dr["Managed"]);

            if (Util.ColumnExists(dr, "TotalCount"))
                Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);

            if (Util.ColumnExists(dr, "TotalPages"))
                Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);

            return Item;
        }
    }
}
