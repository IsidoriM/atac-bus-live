using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.ProcessService.Controllers
{
	[RoutePrefix("Icon")]
	public class IconController : ApiController
	{
        [HttpGet, Route("IconGet/{IconID}/{GetImage}/{PageNumber}/{PageSize}/{IconName}")]
        public HttpResponseMessage IconGet(int IconID, int GetImage, int PageNumber, int PageSize, String IconName)
		{
			try
			{
				List<Icon> result;
				Icon_BLL icon_bll = new Icon_BLL();
                result = icon_bll.IconGet(IconID, GetImage==1, PageNumber, PageSize, DF.Str(IconName));
				icon_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("IconUpd")]
		public HttpResponseMessage IconUpd(Icon Item)
		{
			try
			{
				Int32 result;
				Icon_BLL icon_bll = new Icon_BLL();
				result = icon_bll.IconUpd(Item);
				icon_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("IconDel/{IconID}")]
		public HttpResponseMessage IconDel(int IconID)
		{
			try
			{
				Int32 result;
				Icon_BLL icon_bll = new Icon_BLL();
				result = icon_bll.IconDel(IconID);
				icon_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}