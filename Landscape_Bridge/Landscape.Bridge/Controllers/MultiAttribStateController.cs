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
using System.Drawing;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("MultiAttribState")]
    public class MultiAttribStateController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("MultiAttribStateGet/{MultiAttribStateID}/{MultiAttribID}/{IconID}/{PageNumber}/{PageSize}/{MultiAttribStateName}/{MultiAttribName}")]
        public HttpResponseMessage MultiAttribStateGetAsync(int MultiAttribStateID, int MultiAttribID, int IconID, int PageNumber, int PageSize, String MultiAttribStateName, String MultiAttribName)
        {
           
            //if (response != null)
            //    HttpResponseMessage response = this.CallGet(command);
            //if (response != null)
            //{
            //    var _response = response.Content.ReadAsStringAsync();

            //    if (response.StatusCode.Equals(HttpStatusCode.OK))
            //    {
            //        var generatedcsResponce = JsonConvert.DeserializeObject<List<datiMAS>>(_response.Result);
            //        return Request.CreateResponse(HttpStatusCode.OK, generatedcsResponce);
            //    }
            //}
            //return response;
            try
            {
                string command = core.getUrl($"MultiAttribState/MultiAttribStateGet/{MultiAttribStateID.ToString()}/{MultiAttribID.ToString()}/{IconID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{MultiAttribStateName}/{MultiAttribName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpPost, Route("MultiAttribStateUpd")]
        public HttpResponseMessage MultiAttribStateUpdAsync(MultiAttribState Item)
        {
            try
            {
                StringContent parameter = core.Content<MultiAttribState>(Item);
                string command = core.getUrl("MultiAttribState/MultiAttribStateUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin")]
        [CustomAuthorize]
        [HttpGet, Route("MultiAttribStateDel/{MultiAttribStateID}")]
        public HttpResponseMessage MultiAttribStateDelAsync(int MultiAttribStateID)
        {
            try
            {
                string command = core.getUrl($"MultiAttribState/MultiAttribStateDel/{MultiAttribStateID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
    //public class datiMAS
    //{
    //    public int MultiAttribStateID { get; set; }
    //    public string MultiAttribStateName { get; set; }
    //    public string MultiAttribName { get; set; }
    //    public string MultiAttribStateDescr { get; set; }
    //    public int MultiAttribStateMultiAttribID { get; set; }
    //    public int MultiAttribStatePriorityID { get; set; }
    //    public int MultiAttribStateIconID { get; set; }
    //    public bool MultiAttribStateToChildren { get; set; }
    //    public string MultiAttribStateColorText { get; set; }
    //    public string MultiAttribStateColorBg { get; set; }
    //    public string MultiAttribStateColorMarker { get; set; }
    //    public string StatePriorityName { get; set; }
    //    public int AttribID { get; set; }
    //    public bool MultiAttribStateNoHide { get; set; }
    //    public int TotalPages { get; set; }
    //    public int TotalCount { get; set; }
    //}
}