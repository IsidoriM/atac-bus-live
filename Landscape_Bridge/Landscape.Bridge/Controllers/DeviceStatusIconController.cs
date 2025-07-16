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
	[RoutePrefix("DeviceStatusIcon")]
	public class DeviceStatusIconController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("DeviceStatusIconGet/{DeviceStatusIconID}/{PageNumber}/{PageSize}/{DeviceTypeName}")]
        public HttpResponseMessage DeviceStatusIconGetAsync(int DeviceStatusIconID, int PageNumber, int PageSize, String DeviceTypeName)
		{
            try
            {
                string command = core.getUrl($"DeviceStatusIcon/DeviceStatusIconGet/{DeviceStatusIconID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceTypeName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("DeviceStatusIconUpd")]
		public HttpResponseMessage DeviceStatusIconUpdAsync(DeviceStatusIcon Item)
		{
            try
            {
                StringContent parameter = core.Content<DeviceStatusIcon>(Item);
                string command = core.getUrl("DeviceStatusIcon/DeviceStatusIconUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("DeviceStatusIconDel/{DeviceStatusIconID}")]
		public HttpResponseMessage DeviceStatusIconDelAsync(int DeviceStatusIconID)
		{
            try
            {
                string command = core.getUrl($"DeviceStatusIcon/DeviceStatusIconDel/{DeviceStatusIconID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
}