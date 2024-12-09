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
    [RoutePrefix("Tag")]
    public class TagController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("TagGet/{TagID}/{PageNumber}/{PageSize}/{TagName}")]
        public HttpResponseMessage TagGetAsync(int TagID, int PageNumber, int PageSize, String TagName)
        {
            string command = core.getUrl($"Tag/TagGet/{TagID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{TagName.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("TagUpd")]
        public HttpResponseMessage TagUpdAsync(Tag Item)
        {
            StringContent parameter = core.Content<Tag>(Item);
            string command = core.getUrl("Tag/TagUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("TagDel/{TagID}")]
        public HttpResponseMessage TagDelAsync(int TagID)
        {
            string command = core.getUrl($"Tag/TagDel/{TagID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}