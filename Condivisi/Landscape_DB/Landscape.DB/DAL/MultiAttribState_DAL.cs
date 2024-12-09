using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class MultiAttribState_DAL : DALBase
    {
        public MultiAttribState_DAL()
        {
        }

        public SqlDataReader MultiAttribStateGet(int MultiAttribStateID, int MultiAttribID, int IconID, int PageNumber, int PageSize, String MultiAttribStateName, String MultiAttribName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "MultiAttribStateGet";
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = MultiAttribStateID;
                oComm.Parameters.Add("@MultiAttribID", SqlDbType.Int).Value = MultiAttribID;
                oComm.Parameters.Add("@IconID", SqlDbType.Int).Value = IconID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@MultiAttribStateName", SqlDbType.VarChar).Value = MultiAttribStateName;
                oComm.Parameters.Add("@MultiAttribName", SqlDbType.VarChar).Value = MultiAttribName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int MultiAttribStateUpd(MultiAttribState Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "MultiAttribStateUpd";

            oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = Item.MultiAttribStateID;
            oComm.Parameters.Add("@MultiAttribStateName", SqlDbType.VarChar).Value = Item.MultiAttribStateName;
            oComm.Parameters.Add("@MultiAttribStateDescr", SqlDbType.VarChar).Value = Item.MultiAttribStateDescr;
            oComm.Parameters.Add("@MultiAttribStateMultiAttribID", SqlDbType.Int).Value = Item.MultiAttribStateMultiAttribID;
            oComm.Parameters.Add("@MultiAttribStatePriorityID", SqlDbType.Int).Value = Item.MultiAttribStatePriorityID;

            if (Item.MultiAttribStateColorText.Length > 0)
                oComm.Parameters.Add("@MultiAttribStateColorText", SqlDbType.VarChar).Value = Item.MultiAttribStateColorText;

            if (Item.MultiAttribStateColorBg.Length > 0)
                oComm.Parameters.Add("@MultiAttribStateColorBg", SqlDbType.VarChar).Value = Item.MultiAttribStateColorBg;

            if (Item.MultiAttribStateColorMarker.Length > 0)
                oComm.Parameters.Add("@MultiAttribStateColorMarker", SqlDbType.VarChar).Value = Item.MultiAttribStateColorMarker;

            if (Item.MultiAttribStateIconID > 0)
                oComm.Parameters.Add("@MultiAttribStateIconID", SqlDbType.Int).Value = Item.MultiAttribStateIconID;

            oComm.Parameters.Add("@MultiAttribStateToChildren", SqlDbType.Bit).Value = Item.MultiAttribStateToChildren;
            oComm.Parameters.Add("@MultiAttribStateNoHide", SqlDbType.Bit).Value = Item.MultiAttribStateNoHide;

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

        public int MultiAttribStateDel(int MultiAttribStateID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "MultiAttribStateDel";
            oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = MultiAttribStateID;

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
