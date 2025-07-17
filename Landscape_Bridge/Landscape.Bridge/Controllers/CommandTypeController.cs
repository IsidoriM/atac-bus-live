using CallBridge;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Newtonsoft.Json;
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
using Newtonsoft.Json;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
	[RoutePrefix("CommandType")]
	public class CommandTypeController : ApiController
	{
        [CustomAuthorize]
        [HttpGet, Route("CommandTypeGet/{CommandTypeID}/{PageNumber}/{PageSize}/{CommandTypeName}")]
        public HttpResponseMessage CommandTypeGetAsync(int CommandTypeID, int PageNumber, int PageSize, String CommandTypeName)
		{
            

            try
            {
                string command = core.getUrl($"CommandType/CommandTypeGet/{CommandTypeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{CommandTypeName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            //HttpResponseMessage response = this.CallGet(command);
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
            try
            {
                StringContent parameter = core.Content<CommandType>(Item);
                string command = core.getUrl("CommandType/CommandTypeUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


            
        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("CommandTypeDel/{CommandTypeID}")]
		public HttpResponseMessage CommandTypeDelAsync(int CommandTypeID)
		{
            try
            {
                string command = core.getUrl($"CommandType/CommandTypeDel/{CommandTypeID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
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