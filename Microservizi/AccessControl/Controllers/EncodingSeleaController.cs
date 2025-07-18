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
using Landscape.LogController;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("EncodingSelea")]
    public class EncodingSeleaController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("Hash/{licensePlate}")]
        public HttpResponseMessage Hash(String licensePlate)
        {
            try
            {
                licensePlate = licensePlate.ToUpper();
                byte[] a = Encoding.ASCII.GetBytes(licensePlate);
                string b = BitConverter.ToString(Encoding.ASCII.GetBytes(licensePlate));
                string c = b.Replace("-", string.Empty);

                // per evitare che JSON.Parse lo interpreti come un numero decimale
                c = "\"" + c + "\"";

                return Request.CreateResponse(HttpStatusCode.OK, c);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }
    }
}
