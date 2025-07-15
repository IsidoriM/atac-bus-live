using CallBridge;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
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
            try
            {
                string command = core.getUrl($"MultiAttribStateClass/MultiAttribStateClassGet/{MultiAttribStateClassID.ToString()}/{MultiAttribStateClassName}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("MultiAttribStateClassUpd")]
        public HttpResponseMessage MultiAttribStateClassUpdAsync(MultiAttribStateClass Item)
        {
            try
            {
                StringContent parameter = core.Content<MultiAttribStateClass>(Item);
                string command = core.getUrl("MultiAttribStateClass/MultiAttribStateClassUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("MultiAttribStateClassDel/{MultiAttribStateClassID}")]
        public HttpResponseMessage MultiAttribStateClassDelAsync(int MultiAttribStateClassID)
        {
            try
            {
                string command = core.getUrl($"MultiAttribStateClass/MultiAttribStateClassDel/{MultiAttribStateClassID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
}
