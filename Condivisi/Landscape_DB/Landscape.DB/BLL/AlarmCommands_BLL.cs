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
    public class AlarmCommands_BLL : BLLBase
    {
        private AlarmCommands_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AlarmCommands_BLL()
        {
            ItemDAL = new AlarmCommands_DAL();
        }

       

        public int AlarmCommandsUpd( AlarmsCommand Item)
        {
            return ItemDAL.AlarmCommandsUpd( Item);
        }

        public int AlarmCommandsDel( int AlarmCommandID)
        {
            return ItemDAL.AlarmCommandsDel( AlarmCommandID);
        }

        public List<AlarmsCommand> AlarmCommandsGet(int tenantID,int SiteID, int DeviceID, int AttribID, int MultiAttribStateID, int PageNumber, int PageSize)
        {
            AlarmsCommand _Item = default(AlarmsCommand);
            List<AlarmsCommand> Lista = new List<AlarmsCommand>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AlarmCommandsGet( tenantID, SiteID, DeviceID, AttribID, MultiAttribStateID,  PageNumber,  PageSize);
                while (oReader.Read())
                {
                    _Item = new AlarmsCommand();
                    _Item = PopulateFromReaderAlarms(oReader);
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

        
        AlarmsCommand PopulateFromReaderAlarms(SqlDataReader dr)
        {
            AlarmsCommand Item = new AlarmsCommand();

            Item.AlarmCommandsID = Util.NullNumberToZero(dr["AlarmCommandsID"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.MultiAttribStateID = Util.NullNumberToZero(dr["MultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.CommandDeviceID = Util.NullNumberToZero(dr["CommandDeviceID"]);
            Item.CommandDeviceName = Util.NullStringToEmpty(dr["CommandDeviceName"]);
            Item.CommandTypeID = Util.NullNumberToZero(dr["CommandTypeID"]);
            Item.CommandTypeName = Util.NullStringToEmpty(dr["CommandTypeName"]);
            Item.CommandButtonText = Util.NullStringToEmpty(dr["CommandButtonText"]);
            Item.CommandInfoText = Util.NullStringToEmpty(dr["CommandInfoText"]);
            Item.CommandConfirmText = Util.NullStringToEmpty(dr["CommandConfirmText"]);

            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);

            return Item;
        }
    }
}
