using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using System;
using System.Text;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("EncodingSelea")]
    public class EncodingSeleaController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("Hash/{licensePlate}")]
        public HttpResponseMessage HashAsync(String licensePlate)
        {
            try
            {
                string command = core.getUrl($"EncodingSelea/Hash/{licensePlate}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}
