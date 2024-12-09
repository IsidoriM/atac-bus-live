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
	[RoutePrefix("Grant")]
	public class GrantController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
		[HttpGet, Route("GrantGet/{GrantID}")]
		public HttpResponseMessage GrantGetAsync(int GrantID)
		{
            string command = core.getUrl($"Grant/GrantGet/{GrantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("GrantUpd")]
		public HttpResponseMessage GrantUpdAsync(Grant Item)
		{
            StringContent parameter = core.Content<Grant>(Item);
            string command = core.getUrl("Grant/GrantUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("GrantDel/{GrantID}")]
		public HttpResponseMessage GrantDelAsync(int GrantID)
		{
            string command = core.getUrl($"Grant/GrantDel/{GrantID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}