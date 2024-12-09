
using CallBridge;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.Server.Models;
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
    [RoutePrefix("AcsMDG")]
    public class AcsMDGController : ApiController
    {

        [Authorize(Roles = "System")]
        [HttpPost, Route("AcsMDGUserBadgeUpd")]
        public HttpResponseMessage AcsMDGUserBadgeUpdAsync(ModelMDGUserBadge Param)
        {
            StringContent parameter = core.Content<ModelMDGUserBadge>(Param);
            string command = core.getUrl("AcsMDG/AcsMDGUserBadgeUpd");
            return bridge.CallPost(command, parameter);
        }
    }
}
