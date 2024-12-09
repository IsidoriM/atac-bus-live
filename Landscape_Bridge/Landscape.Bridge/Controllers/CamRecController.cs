using CallBridge;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("CamRec")]
    public class CamRecController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("CamRecGet/{DeviceID}")]
        public HttpResponseMessage CamRecGetAsync(int DeviceID)
        {
            string command = core.getUrl($"CamRec/CamRecGet/{DeviceID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}