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
    [RoutePrefix("MultiAttribStateClass")]
    public class MultiAttribStateClassController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("MultiAttribStateClassGet/{MultiAttribStateClassID}/{MultiAttribStateClassName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage MultiAttribStateClassGetAsync(int MultiAttribStateClassID, String MultiAttribStateClassName, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"MultiAttribStateClass/MultiAttribStateClassGet/{MultiAttribStateClassID.ToString()}/{MultiAttribStateClassName}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("MultiAttribStateClassUpd")]
        public HttpResponseMessage MultiAttribStateClassUpdAsync(MultiAttribStateClass Item)
        {
            StringContent parameter = core.Content<MultiAttribStateClass>(Item);
            string command = core.getUrl("MultiAttribStateClass/MultiAttribStateClassUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("MultiAttribStateClassDel/{MultiAttribStateClassID}")]
        public HttpResponseMessage MultiAttribStateClassDelAsync(int MultiAttribStateClassID)
        {
            string command = core.getUrl($"MultiAttribStateClass/MultiAttribStateClassDel/{MultiAttribStateClassID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}
