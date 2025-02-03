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
    [RoutePrefix("MultiAttribState")]
    public class MultiAttribStateController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("MultiAttribStateGet/{MultiAttribStateID}/{MultiAttribID}/{IconID}/{PageNumber}/{PageSize}/{MultiAttribStateName}/{MultiAttribName}")]
        public HttpResponseMessage MultiAttribStateGetAsync(int MultiAttribStateID, int MultiAttribID, int IconID, int PageNumber, int PageSize, String MultiAttribStateName, String MultiAttribName)
        {
            string command = core.getUrl($"MultiAttribState/MultiAttribStateGet/{MultiAttribStateID.ToString()}/{MultiAttribID.ToString()}/{IconID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{MultiAttribStateName}/{MultiAttribName}");
            return bridge.CallGet(command);
            //if (response != null)
            //    HttpResponseMessage response = bridge.CallGet(command);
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
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("MultiAttribStateUpd")]
        public HttpResponseMessage MultiAttribStateUpdAsync(MultiAttribState Item)
        {
            StringContent parameter = core.Content<MultiAttribState>(Item);
            string command = core.getUrl("MultiAttribState/MultiAttribStateUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("MultiAttribStateDel/{MultiAttribStateID}")]
        public HttpResponseMessage MultiAttribStateDelAsync(int MultiAttribStateID)
        {
            string command = core.getUrl($"MultiAttribState/MultiAttribStateDel/{MultiAttribStateID.ToString()}");
            return bridge.CallGet(command);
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