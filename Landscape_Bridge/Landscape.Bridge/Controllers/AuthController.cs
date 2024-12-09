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
	[RoutePrefix("Auth")]
	public class AuthController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
		[HttpGet, Route("AuthGet/{AuthID}")]
		public HttpResponseMessage AuthGetAsync(int AuthID)
		{
            string command = core.getUrl($"Auth/AuthGet/{AuthID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("AuthUpd")]
		public HttpResponseMessage AuthUpdAsync(Auth Item)
		{
            StringContent parameter = core.Content<Auth>(Item);
            string command = core.getUrl("Auth/AuthUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("AuthDel/{AuthID}")]
		public HttpResponseMessage AuthDelAsync(int AuthID)
		{
            string command = core.getUrl($"Auth/AuthDel/{AuthID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}