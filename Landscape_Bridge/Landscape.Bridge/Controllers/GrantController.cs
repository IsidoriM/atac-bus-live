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
            try
            {
                string command = core.getUrl($"Grant/GrantGet/{GrantID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("GrantUpd")]
		public HttpResponseMessage GrantUpdAsync(Grant Item)
		{
            try
            {
                StringContent parameter = core.Content<Grant>(Item);
                string command = core.getUrl("Grant/GrantUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("GrantDel/{GrantID}")]
		public HttpResponseMessage GrantDelAsync(int GrantID)
		{
            try
            {
                string command = core.getUrl($"Grant/GrantDel/{GrantID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}