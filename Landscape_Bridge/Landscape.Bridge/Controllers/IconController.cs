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
	[RoutePrefix("Icon")]
	public class IconController : ApiController
	{
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("IconGet/{IconID}/{GetImage}/{PageNumber}/{PageSize}/{IconName}")]
        public HttpResponseMessage IconGetAsync(int IconID, int GetImage, int PageNumber, int PageSize, String IconName)
		{
            try
            {
                string command = core.getUrl($"Icon/IconGet/{IconID.ToString()}/{GetImage.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{IconName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("IconUpd")]
		public HttpResponseMessage IconUpdAsync(Icon Item)
		{
            try
            {
                StringContent parameter = core.Content<Icon>(Item);
            string command = core.getUrl("Icon/IconUpd");
            return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("IconDel/{IconID}")]
		public HttpResponseMessage IconDelAsync(int IconID)
		{
            try
            {
                string command = core.getUrl($"Icon/IconDel/{IconID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }


    }
}