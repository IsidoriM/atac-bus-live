using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
	[RoutePrefix("Attrib")]
	public class AttribController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AttribGet/{AttribID}/{FromPmlOnly}/{PageNumber}/{PageSize}/{AttribName}")]
        public HttpResponseMessage AttribGetAsync(int AttribID, int FromPmlOnly, int PageNumber, int PageSize, String AttribName)
		{
            string command = core.getUrl($"Attrib/AttribGet/{AttribID.ToString()}/{FromPmlOnly.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{AttribName}");
            return this.CallGet(command);
        }

        [CustomAuthorize]
		[HttpPost, Route("AttribUpd")]
		public HttpResponseMessage AttribUpdAsync(Attrib Item)
		{
            StringContent parameter = core.Content<Attrib>(Item);
            string command = core.getUrl("Attrib/AttribUpd");
            return this.CallPost(command, parameter);
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("AttribDel/{AttribID}")]
		public HttpResponseMessage AttribDelAsync(int AttribID)
		{
            string command = core.getUrl($"Attrib/AttribDel/{AttribID.ToString()}");
            return this.CallGet(command);
        }
    }
}