using CallBridge;
using CallingClasses;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
	[RoutePrefix("Auth")]
	public class AuthController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
		[HttpGet, Route("AuthGet/{AuthID}")]
		public HttpResponseMessage AuthGetAsync(int AuthID)
		{
            try
            {
                string command = core.getUrl($"Auth/AuthGet/{AuthID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("AuthUpd")]
		public HttpResponseMessage AuthUpdAsync(Auth Item)
		{
            try
            {
                StringContent parameter = core.Content<Auth>(Item);
                string command = core.getUrl("Auth/AuthUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("AuthDel/{AuthID}")]
		public HttpResponseMessage AuthDelAsync(int AuthID)
		{
            try
            {
                string command = core.getUrl($"Auth/AuthDel/{AuthID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }
    }
}