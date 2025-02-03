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
using Newtonsoft.Json;

namespace Landscape.Server.Controllers
{
	[RoutePrefix("CommandType")]
	public class CommandTypeController : ApiController
	{
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("CommandTypeGet/{CommandTypeID}/{PageNumber}/{PageSize}/{CommandTypeName}")]
        public HttpResponseMessage CommandTypeGetAsync(int CommandTypeID, int PageNumber, int PageSize, String CommandTypeName)
		{
            string command = core.getUrl($"CommandType/CommandTypeGet/{CommandTypeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{CommandTypeName}");
            return bridge.CallGet(command);
            //HttpResponseMessage response = bridge.CallGet(command);
            //if (response != null)
            //{
            //    var _response = response.Content.ReadAsStringAsync();

            //    if (response.StatusCode.Equals(HttpStatusCode.OK))
            //    {
            //        var generatedcsResponce = JsonConvert.DeserializeObject<List<datiCmdType>>(_response.Result);
            //        return Request.CreateResponse(HttpStatusCode.OK, generatedcsResponce);
            //    }
            //}
            //return response;

        }

        [Authorize(Roles="Admin")]
		[HttpPost, Route("CommandTypeUpd")]
		public HttpResponseMessage CommandTypeUpdAsync(Landscape.DB.DML.CommandType Item)
		{
            StringContent parameter = core.Content<CommandType>(Item);
            string command = core.getUrl("CommandType/CommandTypeUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("CommandTypeDel/{CommandTypeID}")]
		public HttpResponseMessage CommandTypeDelAsync(int CommandTypeID)
		{
            string command = core.getUrl($"CommandType/CommandTypeDel/{CommandTypeID.ToString()}");
            return bridge.CallGet(command);
        }
    }
    //public class datiCmdType
    //{
    //    public int CommandTypeID { get; set; }
    //    public string CommandTypeName { get; set; }
    //    public string CommandTypeDescr { get; set; }
    //    public int TotalPages { get; set; }
    //    public int TotalCount { get; set; }
    //}
}