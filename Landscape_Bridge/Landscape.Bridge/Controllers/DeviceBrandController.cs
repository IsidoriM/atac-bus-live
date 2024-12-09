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
	[RoutePrefix("DeviceBrand")]
	public class DeviceBrandController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("DeviceBrandGet/{DeviceBrandID}/{PageNumber}/{PageSize}/{DeviceBrandName}")]
        public HttpResponseMessage DeviceBrandGetAsync(int DeviceBrandID, int PageNumber, int PageSize, String DeviceBrandName)
		{
            string command = core.getUrl($"DeviceBrand/DeviceBrandGet/{DeviceBrandID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceBrandName}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("DeviceBrandUpd")]
		public HttpResponseMessage DeviceBrandUpdAsync(DeviceBrand Item)
		{
            StringContent parameter = core.Content<DeviceBrand>(Item);
            string command = core.getUrl("DeviceBrand/DeviceBrandUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("DeviceBrandDel/{DeviceBrandID}")]
		public HttpResponseMessage DeviceBrandDelAsync(int DeviceBrandID)
		{
            string command = core.getUrl($"DeviceBrand/DeviceBrandDel/{DeviceBrandID.ToString()}");
            return bridge.CallGet(command);
        }


    }
}