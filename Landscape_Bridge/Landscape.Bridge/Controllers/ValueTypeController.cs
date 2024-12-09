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
    [RoutePrefix("ValueType")]
    public class ValueTypeController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ValueTypeGet/{ValueTypeID}/{PageNumber}/{PageSize}/{ValueTypeName}")]
        public HttpResponseMessage ValueTypeGetAsync(int ValueTypeID, int PageNumber, int PageSize, String ValueTypeName)
        {
            string command = core.getUrl($"ValueType/ValueTypeGet/{ValueTypeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{ValueTypeName}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("ValueTypeUpd")]
        public HttpResponseMessage ValueTypeUpdAsync(Landscape.DB.DML.ValueType Item)
        {
            StringContent parameter = core.Content<Landscape.DB.DML.ValueType>(Item);
            string command = core.getUrl("ValueType/ValueTypeUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("ValueTypeDel/{ValueTypeID}")]
        public HttpResponseMessage ValueTypeDelAsync(int ValueTypeID)
        {
            string command = core.getUrl($"ValueType/ValueTypeDel/{ValueTypeID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}