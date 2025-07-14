using CallBridge;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.UI.WebControls.WebParts;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsBadgeType")]
    public class AcsBadgeTypeController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeTypeGet/{AcsBadgeTypeID}/{AcsBadgeTypeName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsBadgeTypeGetAsync(int AcsBadgeTypeID, string AcsBadgeTypeName, int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"AcsBadgeType/AcsBadgeTypeGet/{AcsBadgeTypeID.ToString()}/{AcsBadgeTypeName}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsBadgeTypeUpd")]
        public HttpResponseMessage AcsBadgeTypeUpdAsync(AcsBadgeType Item)
        {
            try
            {
                StringContent parameter = core.Content<AcsBadgeType>(Item);
                string command = core.getUrl("AcsBadgeType/AcsBadgeTypeUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeTypeDel/{AcsBadgeTypeID}")]
        public HttpResponseMessage AcsBadgeTypeDelAsync(int AcsBadgeTypeID)
        {
            try
            {
                string command = core.getUrl($"AcsBadgeType/AcsBadgeTypeDel/{AcsBadgeTypeID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }


    }
}
