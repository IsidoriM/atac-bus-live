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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("EncodingSelea")]
    public class EncodingSeleaController : ApiController
    {
        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("Hash/{licensePlate}")]
        public HttpResponseMessage HashAsync(String licensePlate)
        {
            string command = core.getUrl($"EncodingSelea/Hash/{licensePlate}");
            return bridge.CallGet(command);
        }
    }
}
