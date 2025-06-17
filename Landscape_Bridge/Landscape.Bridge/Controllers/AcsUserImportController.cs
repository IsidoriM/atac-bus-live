using CallBridge;
using corespace;
using Landscape.DB.DML;
using Landscape.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Bridge.Controllers
{
    [RoutePrefix("AcsUserImport")]
    public class AcsUserImportController : ApiController
    {

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("ImportFile")]
        public HttpResponseMessage ImportFile(AcsFile Item)
        {
            Item.UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl("AcsUserImport/ImportFile");
            return bridge.CallPost(command, core.Content<AcsFile>(Item));

        }
    }
}
    