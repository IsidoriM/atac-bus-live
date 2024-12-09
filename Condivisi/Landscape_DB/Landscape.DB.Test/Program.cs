using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ONE.DB.DML;
using ONE.DB.DAL;
using ONE.DB.BLL;

namespace PSIM2.DB.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            ONE_Config.ConnectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=PSIM2;" +
                                            "Persist Security Info=True;User ID=psim2_user;Password=psim2";

            /*List<StatusDevice> ret;
            StatusDeviceParam p = new StatusDeviceParam();
            Status_BLL a = new Status_BLL();
            ret = a.StatusDeviceGet(1, p);
            a.CloseConnection();*/

            /*List<StatusAlarm> ret;
            StatusAlarmParam p = new StatusAlarmParam();
            Status_BLL a = new Status_BLL();

            p.TopPriorityOnly = true;
            p.MaxAlarmStateID = 5;

            ret = a.StatusAlarmGet(1, p);
            a.CloseConnection();*/

            //List<StatusAttrib> ret;
            //StatusAttribParam p = new StatusAttribParam();
            //Status_BLL a = new Status_BLL();
            //ret = a.StatusAttribGet(1, p);
            //a.CloseConnection();

            /*List<StatusHistory> ret;
            StatusHistoryParam p = new StatusHistoryParam();
            Status_BLL a = new Status_BLL();
            ret = a.StatusHistoryGet(1, p);
            a.CloseConnection();*/
        }
    }
}
