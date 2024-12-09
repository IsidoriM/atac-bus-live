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
	[RoutePrefix("DeviceStatusIcon")]
	public class DeviceStatusIconController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("DeviceStatusIconGet/{DeviceStatusIconID}/{PageNumber}/{PageSize}/{DeviceTypeName}")]
        public HttpResponseMessage DeviceStatusIconGetAsync(int DeviceStatusIconID, int PageNumber, int PageSize, String DeviceTypeName)
		{
            string command = core.getUrl($"DeviceStatusIcon/DeviceStatusIconGet/{DeviceStatusIconID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceTypeName}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("DeviceStatusIconUpd")]
		public HttpResponseMessage DeviceStatusIconUpdAsync(DeviceStatusIcon Item)
		{
            StringContent parameter = core.Content<DeviceStatusIcon>(Item);
            string command = core.getUrl("DeviceStatusIcon/DeviceStatusIconUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("DeviceStatusIconDel/{DeviceStatusIconID}")]
		public HttpResponseMessage DeviceStatusIconDelAsync(int DeviceStatusIconID)
		{
            string command = core.getUrl($"DeviceStatusIcon/DeviceStatusIconDel/{DeviceStatusIconID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}