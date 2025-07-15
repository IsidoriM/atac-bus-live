using CallBridge;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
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

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using Landscape.Bridge.Helpers;


namespace Landscape.Server.Controllers
{
	[RoutePrefix("MultiAttrib")]
	public class MultiAttribController : ApiController
	{
        [CustomAuthorize]
        [HttpGet, Route("MultiAttribGet/{MultiAttribID}/{PageNumber}/{PageSize}/{MultiAttribName}")]
        public HttpResponseMessage MultiAttribGetAsync(int MultiAttribID, int PageNumber, int PageSize, String MultiAttribName)
		{
            try
            {
                string command = core.getUrl($"MultiAttrib/MultiAttribGet/{MultiAttribID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{MultiAttribName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("MultiAttribUpd")]
		public HttpResponseMessage MultiAttribUpdAsync(MultiAttrib Item)
		{
            try
            {
                StringContent parameter = core.Content<MultiAttrib>(Item);
                string command = core.getUrl("MultiAttrib/MultiAttribUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles="Admin")]
        [HttpGet, Route("MultiAttribDel/{MultiAttribID}")]
		public HttpResponseMessage MultiAttribDelAsync(int MultiAttribID)
		{
            try
            {
                string command = core.getUrl($"MultiAttrib/MultiAttribDel/{MultiAttribID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("MultiAttribChkAdd/{MultiAttribID}/{AttribID}")]
        public HttpResponseMessage MultiAttribChkAddAsync(int MultiAttribID, int AttribID)
        {
           

            try
            {
                string command = core.getUrl($"MultiAttrib/MultiAttribChkAdd/{MultiAttribID.ToString()}/{AttribID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}