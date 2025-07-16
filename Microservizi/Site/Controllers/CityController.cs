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

namespace Landscape.WebSite.Controllers
{
	[RoutePrefix("City")]
	public class CityController : ApiController
	{
		[HttpGet, Route("CityGet")]
		public HttpResponseMessage CityGet()
		{
			try
			{
				List<City> result;
				City_BLL City_bll = new City_BLL();
				result = City_bll.CityGet();
				City_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception e)
			{
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

		}

	}
}