using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Stream_BLL : BLLBase
    {
        private Stream_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Stream_BLL()
        {
            ItemDAL = new Stream_DAL();
        }

        public int StreamClean()
        {
            return ItemDAL.StreamClean();
        }

        public List<StreamDest> StreamDestGet(int CamDeviceID, int ViewID, int DispatcherDeviceID)
        {
            StreamDest _Item = default(StreamDest);
            List<StreamDest> Lista = new List<StreamDest>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StreamDestGet(CamDeviceID, ViewID, DispatcherDeviceID);
                while (oReader.Read())
                {
                    _Item = new StreamDest();
                    _Item = PopulateFromReaderDest(oReader);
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

        public List<StreamPmlDest> StreamPmlDestGet(int PmlDeviceID)
        {
            StreamPmlDest _Item = default(StreamPmlDest);
            List<StreamPmlDest> Lista = new List<StreamPmlDest>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StreamPmlDestGet(PmlDeviceID);
                while (oReader.Read())
                {
                    _Item = new StreamPmlDest();
                    _Item = PopulateFromReaderPmlDest(oReader);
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

        public StreamUrl StreamAlive(CamAlive Alive, out int UpdatedRows)
        {
            SqlParameter Result;
            StreamUrl _Item = default(StreamUrl);
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StreamAlive(Alive, out Result);

                while (oReader.Read())
                {
                    _Item = new StreamUrl();
                    _Item = PopulateFromReaderUrl(oReader);
                }

                oReader.Close();
                UpdatedRows = int.Parse(Result.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _Item;
        }

        StreamDest PopulateFromReaderDest(SqlDataReader dr)
        {
            StreamDest Item = new StreamDest();
            Item.CamDeviceID = Util.NullNumberToZero(dr["CamDeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.ViewID = Util.NullNumberToZero(dr["ViewID"]);
            Item.ViewName = Util.NullStringToEmpty(dr["ViewName"]);
            Item.ViewLayoutWidth = Util.NullNumberToZero(dr["ViewLayoutWidth"]);
            Item.ViewLayoutHeight = Util.NullNumberToZero(dr["ViewLayoutHeight"]);
            Item.UdpIP = Util.NullStringToEmpty(dr["UdpIP"]);
            Item.UdpPort = Util.NullNumberToZero(dr["UdpPort"]);
            Item.ScaledIP = Util.NullStringToEmpty(dr["ScaledIP"]);
            Item.ScaledPort = Util.NullNumberToZero(dr["ScaledPort"]);
            Item.X = Util.NullNumberToZero(dr["X"]);
            Item.Y = Util.NullNumberToZero(dr["Y"]);
            Item.Width = Util.NullNumberToZero(dr["Width"]);
            Item.Height = Util.NullNumberToZero(dr["Height"]);
            Item.CamWidth = Util.NullNumberToZero(dr["CamWidth"]);
            Item.CamHeight = Util.NullNumberToZero(dr["CamHeight"]);
            Item.ScaledX = Util.NullNumberToZero(dr["ScaledX"]);
            Item.ScaledY = Util.NullNumberToZero(dr["ScaledY"]);
            Item.ScaledWidth = Util.NullNumberToZero(dr["ScaledWidth"]);
            Item.ScaledHeight = Util.NullNumberToZero(dr["ScaledHeight"]);
            Item.StreamPort = Util.NullNumberToZero(dr["StreamPort"]);
            Item.Active = Util.NullBooleanToFalse(dr["Active"]);
            Item.ClientID = Util.EmptyStringToNull(dr["ClientID"]);
            Item.Playback = Util.NullBooleanToFalse(dr["Playback"]);
            return Item;
        }

        StreamPmlDest PopulateFromReaderPmlDest(SqlDataReader dr)
        {
            StreamPmlDest Item = new StreamPmlDest();
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.UdpIP = Util.NullStringToEmpty(dr["UdpIP"]);
            Item.UdpPort = Util.NullNumberToZero(dr["UdpPort"]);
            Item.Active = Util.NullBooleanToFalse(dr["Active"]);
            Item.ClientID = Util.EmptyStringToNull(dr["ClientID"]);
            Item.Playback = Util.NullBooleanToFalse(dr["Playback"]);
            Item.DeviceCamStreamID = Util.NullNumberToZero(dr["DeviceCamStreamID"]);
            return Item;
        }

        StreamUrl PopulateFromReaderUrl(SqlDataReader dr)
        {
            StreamUrl Item = new StreamUrl();
            Item.StreamName = Util.NullStringToEmpty(dr["StreamName"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.Url = Util.NullStringToEmpty(dr["Url"]);
            Item.Width = Util.NullNumberToZero(dr["Width"]);
            Item.Height = Util.NullNumberToZero(dr["Height"]);
            Item.Fps = Util.NullNumberToZero(dr["Fps"]);
            Item.Ptz = Util.NullBooleanToFalse(dr["Ptz"]);
            return Item;
        }
    }
}
