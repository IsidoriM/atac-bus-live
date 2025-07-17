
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
using Landscape.Bridge.Helpers;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsMDG")]
    public class AcsMDGController : ApiController
    {

        [CustomAuthorize]
        [HttpPost, Route("AcsMDGUserBadgeUpd")]
        public HttpResponseMessage AcsMDGUserBadgeUpdAsync(ModelMDGUserBadge Param)
        {
            try
            {
                StringContent parameter = core.Content<ModelMDGUserBadge>(Param);
                string command = core.getUrl("AcsMDG/AcsMDGUserBadgeUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
}
