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
using System.Web;
using System.Web.Http;
using System.Web.UI.WebControls.WebParts;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsArea")]
    public class AcsAreaController : ApiController
    {
        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpGet, Route("AcsAreaGet/{AcsAreaID}/{AcsAreaName}/{AcsLocationID}/{AcsAreaIsOutside}/{PageNumber}/{PageSize}")]
        //public HttpResponseMessage AcsAreaGet(int AcsAreaID, string AcsAreaName, int AcsLocationID, bool? AcsAreaIsOutside, int PageNumber, int PageSize)
        //{
        //    string AreaIsOutside = (AcsAreaIsOutside == null) ? "null" : AcsAreaIsOutside.ToString().ToUpper();
        //    int TenantID = Global.GetCurrentTenantID(this);
        //    string command = core.getUrl($"AcsArea/AcsAreaGet/{AcsAreaID.ToString()}/{AcsAreaName}/{AcsLocationID.ToString()}/{AreaIsOutside}/{PageNumber.ToString()}/{PageSize.ToString()}/{TenantID.ToString()}");
        //    return this.CallGet(command);
        //}

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("AcsAreaUpd")]
        public HttpResponseMessage AcsAreaUpd(AcsArea Item)
        {

            try
            {
                StringContent parameter = core.Content<AcsArea>(Item);
                string command = core.getUrl("AcsAccess/AcsAreaAccessGet");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin,  Operator")]
        [HttpGet, Route("AcsAreaDel/{AcsAreaID}")]
        public HttpResponseMessage AcsAreaDel(int AcsAreaID)
        {
            try
            {
                string command = core.getUrl($"AcsAreaDel/{AcsAreaID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           

        }
    }
}