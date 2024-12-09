using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class TicketUpdate_DAL : DALBase
    {
        public TicketUpdate_DAL()
        {
        }

        public SqlDataReader TicketUpdateGet(int UserID,
                                            int TicketUpdateID,
                                            int TicketUpdateTicketID,
                                            String TicketUpdateComment,
                                            int TicketUpdateStatusID,
                                            int PageNumber,
                                            int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "TicketUpdateGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TicketUpdateID", SqlDbType.Int).Value = TicketUpdateID;
                oComm.Parameters.Add("@TicketUpdateTicketID", SqlDbType.Int).Value = TicketUpdateTicketID;
                oComm.Parameters.Add("@TicketUpdateComment", SqlDbType.VarChar).Value = TicketUpdateComment;
                oComm.Parameters.Add("@TicketUpdateStatusID", SqlDbType.Int).Value = TicketUpdateStatusID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int TicketUpdateUpd(TicketUpdate Item)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "TicketUpdateUpd";

            oComm.Parameters.Add("@TicketUpdateID", SqlDbType.Int).Value = Item.TicketUpdateID;
            oComm.Parameters.Add("@TicketUpdateTicketID", SqlDbType.Int).Value = Item.TicketUpdateTicketID;
            oComm.Parameters.Add("@TicketUpdateComment", SqlDbType.VarChar).Value = Item.TicketUpdateComment;
            oComm.Parameters.Add("@TicketUpdateUserID", SqlDbType.Int).Value = Item.TicketUpdateUserID;
            oComm.Parameters.Add("@TicketUpdateAssignedUserID", SqlDbType.Int).Value = Item.TicketUpdateAssignedUserID;
            oComm.Parameters.Add("@TicketUpdateStatusID", SqlDbType.Int).Value = Item.TicketUpdateStatusID;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int TicketUpdateDel(int UserID, int TicketUpdateID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "TicketUpdateDel";
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@TicketUpdateID", SqlDbType.Int).Value = TicketUpdateID;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }

}
