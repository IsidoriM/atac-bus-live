using System;
using System.Net;
using System.Data;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Drawing;

using System.Windows.Forms.DataVisualization.Charting;
using System.Linq;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("StatusHistoryStat")]
    public class StatStateController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusHistoryStatGet")]
        public HttpResponseMessage StatusHistoryStatGetAsync(StatusHistoryStatParam Params)
        {
            try
            {
                statusHistoryStatParam acs = new statusHistoryStatParam()
                {
                    item = Params,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<statusHistoryStatParam>(acs);
                string command = core.getUrl("StatusHistoryStat/StatusHistoryStatGet");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusHistoryStatChartGet")]
        public HttpResponseMessage StatusHistoryStatChartGetAsync(StatusHistoryStatParam Params)
        {
            try
            {
                statusHistoryStatParam acs = new statusHistoryStatParam()
                {
                    item = Params,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<statusHistoryStatParam>(acs);
                string command = core.getUrl("StatusHistoryStat/StatusHistoryStatChartGet");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}