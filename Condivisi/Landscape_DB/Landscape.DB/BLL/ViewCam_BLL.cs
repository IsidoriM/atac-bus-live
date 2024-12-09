using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class ViewCam_BLL : BLLBase
    {
        private ViewCam_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public ViewCam_BLL()
        {
            ItemDAL = new ViewCam_DAL();
        }

        public List<ViewCam> ViewCamGet(int ViewID)
        {
            ViewCam _Item = default(ViewCam);
            List<ViewCam> Lista = new List<ViewCam>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ViewCamGet(ViewID);
                while (oReader.Read())
                {
                    _Item = new ViewCam();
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

        public int ViewCamUpd(ViewCam Item)
        {
            return ItemDAL.ViewCamUpd(Item);
        }

        public int ViewCamDel(int ViewCamID)
        {
            return ItemDAL.ViewCamDel(ViewCamID);
        }

        ViewCam PopulateFromReader(SqlDataReader dr)
        {
            ViewCam Item = new ViewCam();
            Item.ViewCamID = Util.NullNumberToZero(dr["ViewCamID"]);
            Item.ViewCamViewID = Util.NullNumberToZero(dr["ViewCamViewID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.ViewCamViewLayoutRectID = Util.NullNumberToZero(dr["ViewCamViewLayoutRectID"]);
            Item.ViewCamCamDeviceID = Util.NullNumberToZero(dr["ViewCamCamDeviceID"]);
            Item.ViewLayoutRectWidth = (float)Util.NullDecimalToZero(dr["ViewLayoutRectWidth"]);
            Item.ViewLayoutRectHeight = (float)Util.NullDecimalToZero(dr["ViewLayoutRectHeight"]);
            Item.ViewLayoutRectX = (float)Util.NullDecimalToZero(dr["ViewLayoutRectX"]);
            Item.ViewLayoutRectY = (float)Util.NullDecimalToZero(dr["ViewLayoutRectY"]);
            Item.Ptz = Util.NullBooleanToFalse(dr["Ptz"]);
            return Item;
        }
    }
}
