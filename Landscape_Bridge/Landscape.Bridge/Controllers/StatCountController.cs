using CallBridge;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("StatCount")]
    public class StatCountController : ApiController
    {
        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("StatCountGet/{StatCountID}/{StatCountEvent}/{StatCountDeviceID}/{StatCountAttributeID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage StatCountGetAsync(int StatCountID, string StatCountEvent, int StatCountDeviceID, int StatCountAttributeID, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"StatCount/StatCountGet/{StatCountID.ToString()}/{StatCountEvent}/{StatCountDeviceID.ToString()}/{StatCountAttributeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("StatCountUpd")]
        public HttpResponseMessage StatCountUpdAsync(StatCount Item)
        {
            StringContent parameter = core.Content<StatCount>(Item);
            string command = core.getUrl("StatCount/StatCountUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("StatCountEvent")]
        public HttpResponseMessage StatCountEventAsync(StatCount Item)
        {
            StringContent parameter = core.Content<StatCount>(Item);
            string command = core.getUrl("StatCount/StatCountEvent");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("StatCountDel/{StatCountID}")]
        public HttpResponseMessage StatCountDelAsync(int StatCountID)
        {
            string command = core.getUrl($"StatCount/StatCountDel/{StatCountID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpPost, Route("StatCountRGet")]
        public HttpResponseMessage StatCountRGetAsync(StatCountParam Params)
        {
            StringContent parameter = core.Content<StatCountParam>(Params);
            string command = core.getUrl("StatCount/StatCountRGet");
            return bridge.CallPost(command, parameter);
        }
    }
}
