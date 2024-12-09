using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Ticket_DAL : DALBase
    {
        public Ticket_DAL()
        {
        }

        public SqlDataReader TicketGet( int UserID,
                                        int TicketID,
                                        int SiteID,
                                        int TicketDeviceID,
                                        int TicketAttribID,
                                        int TicketMultiAttribStateID,
                                        int TicketOwnerUserID,
                                        int TicketAssignedUserID,
                                        int TicketTicketMinStatusID,
                                        int TicketTicketMaxStatusID,
                                        int PageNumber,
                                        int PageSize,
                                        String TicketDescr)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "TicketGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TicketID", SqlDbType.Int).Value = TicketID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oComm.Parameters.Add("@TicketDescr", SqlDbType.VarChar).Value = TicketDescr;
                oComm.Parameters.Add("@TicketDeviceID", SqlDbType.Int).Value = TicketDeviceID;
                oComm.Parameters.Add("@TicketAttribID", SqlDbType.Int).Value = TicketAttribID;
                oComm.Parameters.Add("@TicketMultiAttribStateID", SqlDbType.Int).Value = TicketMultiAttribStateID;
                oComm.Parameters.Add("@TicketOwnerUserID", SqlDbType.Int).Value = TicketOwnerUserID;
                oComm.Parameters.Add("@TicketAssignedUserID", SqlDbType.Int).Value = TicketAssignedUserID;
                oComm.Parameters.Add("@TicketTicketMinStatusID", SqlDbType.Int).Value = TicketTicketMinStatusID;
                oComm.Parameters.Add("@TicketTicketMaxStatusID", SqlDbType.Int).Value = TicketTicketMaxStatusID;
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

        public int TicketUpd(int UserID, Ticket Item, ref bool StatusChanged)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "TicketUpd";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

            if (Item.TicketID>0)
                oComm.Parameters.Add("@TicketID", SqlDbType.Int).Value = Item.TicketID;

            oComm.Parameters.Add("@TicketUpdateComment", SqlDbType.VarChar).Value = Item.TicketUpdateComment;
            oComm.Parameters.Add("@TicketDescr", SqlDbType.VarChar).Value = Item.TicketDescr;
            oComm.Parameters.Add("@TicketDeviceID", SqlDbType.Int).Value = Item.TicketDeviceID;
            oComm.Parameters.Add("@TicketAttribID", SqlDbType.Int).Value = Item.TicketAttribID;
            oComm.Parameters.Add("@TicketMultiAttribStateID", SqlDbType.Int).Value = Item.TicketMultiAttribStateID;

            if (Item.TicketAssignedUserID>0)
                oComm.Parameters.Add("@TicketAssignedUserID", SqlDbType.Int).Value = Item.TicketAssignedUserID;

            oComm.Parameters.Add("@TicketTicketStatusID", SqlDbType.Int).Value = Item.TicketTicketStatusID;
            oComm.Parameters.Add("@TicketTicketPriorityID", SqlDbType.Int).Value = Item.TicketTicketPriorityID;
            
            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            SqlParameter oParamOutput2 = new SqlParameter("@StatusChanged", SqlDbType.Bit);
            oParamOutput2.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput2);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                StatusChanged = (bool)oParamOutput2.Value;
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int TicketDel(int UserID, int TicketID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "TicketDel";
            oComm.Parameters.Add("@TicketID", SqlDbType.Int).Value = TicketID;
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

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
