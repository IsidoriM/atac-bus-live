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

namespace Landscape.Server.Controllers
{
	[RoutePrefix("MultiAttrib")]
	public class MultiAttribController : ApiController
	{
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("MultiAttribGet/{MultiAttribID}/{PageNumber}/{PageSize}/{MultiAttribName}")]
        public HttpResponseMessage MultiAttribGetAsync(int MultiAttribID, int PageNumber, int PageSize, String MultiAttribName)
		{
            string command = core.getUrl($"MultiAttrib/MultiAttribGet/{MultiAttribID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{MultiAttribName}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("MultiAttribUpd")]
		public HttpResponseMessage MultiAttribUpdAsync(MultiAttrib Item)
		{
            StringContent parameter = core.Content<MultiAttrib>(Item);
            string command = core.getUrl("MultiAttrib/MultiAttribUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles="Admin")]
        [HttpGet, Route("MultiAttribDel/{MultiAttribID}")]
		public HttpResponseMessage MultiAttribDelAsync(int MultiAttribID)
		{
            string command = core.getUrl($"MultiAttrib/MultiAttribDel/{MultiAttribID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("MultiAttribChkAdd/{MultiAttribID}/{AttribID}")]
        public HttpResponseMessage MultiAttribChkAddAsync(int MultiAttribID, int AttribID)
        {
            string command = core.getUrl($"MultiAttrib/MultiAttribChkAdd/{MultiAttribID.ToString()}/{AttribID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}