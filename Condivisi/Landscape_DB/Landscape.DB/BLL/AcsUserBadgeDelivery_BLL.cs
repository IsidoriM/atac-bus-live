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
    public class AcsUserBadgeDelivery_BLL : BLLBase
    {
        private AcsUserBadgeDelivery_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsUserBadgeDelivery_BLL()
        {
            ItemDAL = new AcsUserBadgeDelivery_DAL();
        }

        public List<AcsUserBadgeDelivery> AcsUserBadgeDeliveryGet(int TenantID, int AcsUserBadgeDeliveryID, int AcsBadgeID, string AcsBadgeCode, string AcsUserName,
            int AcsUserID, string AcsUserLastName, string AcsUserEmail, string AcsDeliveryToken, DateTime? DateFrom,DateTime? DateTo, DateTime? DateToExpired, int PageNumber, int PageSize)
        {
            AcsUserBadgeDelivery _Item = default(AcsUserBadgeDelivery);
            List<AcsUserBadgeDelivery> Lista = new List<AcsUserBadgeDelivery>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserBadgeDeliveryGet(TenantID, AcsUserBadgeDeliveryID,  AcsBadgeID,  AcsBadgeCode,  AcsUserName,
                                                    AcsUserID,  AcsUserLastName, AcsUserEmail, AcsDeliveryToken,  DateFrom,  DateTo, DateToExpired,  PageNumber,  PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsUserBadgeDelivery();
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


        public List<AcsUserBadgeDelivery> AcsUserBadgeMobileGet( string AcsUserEmail, int PageNumber, int PageSize)
        {
            AcsUserBadgeDelivery _Item = default(AcsUserBadgeDelivery);
            List<AcsUserBadgeDelivery> Lista = new List<AcsUserBadgeDelivery>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserBadgeMobileGet( AcsUserEmail, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsUserBadgeDelivery();
                    _Item = PopulateFromReaderMobile(oReader);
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



        public int AcsUserBadgeDeliveryUpd(int TenantID, AcsUserBadgeDelivery Item)
        {
            return ItemDAL.AcsUserBadgeDeliveryUpd(TenantID, Item);
        }

        public int AcsUserBadgeDeliveryDel(int TenantID, int AcsBadgeID)
        {
            return ItemDAL.AcsUserBadgeDeliveryDel(TenantID, AcsBadgeID);
        }



        AcsUserBadgeDelivery PopulateFromReader(SqlDataReader dr)
        {
            AcsUserBadgeDelivery Item = new AcsUserBadgeDelivery();
            Item.AcsUserBadgeDeliveryID = Util.NullNumberToZero(dr["AcsUserBadgeDeliveryID"]);
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsUserID = Util.NullNumberToZero(dr["AcsUserID"]);
            Item.AcsUserName = Util.NullStringToEmpty(dr["AcsUserName"]);
            Item.AcsUserLastName = Util.NullStringToEmpty(dr["AcsUserLastName"]);
            Item.AcsUserEmail = Util.NullStringToEmpty(dr["AcsUserEmail"]);
            Item.AcsDeliveryToken = Util.NullStringToEmpty(dr["AcsDeliveryToken"]);
            Item.AcsDeliveryDate = Util.NullDateTimeToDBNull(dr["AcsDeliveryDate"]);
           Item.AcsDeliveryTokenExpiredDate= Util.NullDateTimeToDBNull(dr["AcsDeliveryTokenExpiredDate"]);
            Item.AcsDeliveryTokenUsedDate= Util.NullDateTimeToDBNull(dr["AcsDeliveryTokenUsedDate"]);
            Item.AcsUserDeviceMobileInfo = Util.NullStringToEmpty(dr["AcsUserDeviceMobileInfo"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }

        AcsUserBadgeDelivery PopulateFromReaderMobile(SqlDataReader dr)
        {
            AcsUserBadgeDelivery Item = new AcsUserBadgeDelivery();
            Item.AcsUserBadgeDeliveryID = 0;
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsUserID = Util.NullNumberToZero(dr["AcsUserID"]);
            Item.AcsUserName = Util.NullStringToEmpty(dr["AcsUserName"]);
            Item.AcsUserLastName = Util.NullStringToEmpty(dr["AcsUserLastName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
