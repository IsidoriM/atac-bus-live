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

namespace Landscape.Server.Controllers
{
	[RoutePrefix("DeviceBrand")]
	public class DeviceBrandController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("DeviceBrandGet/{DeviceBrandID}/{PageNumber}/{PageSize}/{DeviceBrandName}")]
        public HttpResponseMessage DeviceBrandGetAsync(int DeviceBrandID, int PageNumber, int PageSize, String DeviceBrandName)
		{
            try
            {
                string command = core.getUrl($"DeviceBrand/DeviceBrandGet/{DeviceBrandID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceBrandName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("DeviceBrandUpd")]
		public HttpResponseMessage DeviceBrandUpdAsync(DeviceBrand Item)
		{
            try
            {
                StringContent parameter = core.Content<DeviceBrand>(Item);
                string command = core.getUrl("DeviceBrand/DeviceBrandUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("DeviceBrandDel/{DeviceBrandID}")]
		public HttpResponseMessage DeviceBrandDelAsync(int DeviceBrandID)
		{
            try
            {
                string command = core.getUrl($"DeviceBrand/DeviceBrandDel/{DeviceBrandID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }


    }
}