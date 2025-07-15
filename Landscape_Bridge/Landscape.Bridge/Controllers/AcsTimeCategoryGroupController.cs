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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsTimeCategoryGroup")]
    public class AcsTimeCategoryGroupController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsTimeCategoryGroupGet/{AcsTimeCategoryGroupID}/{AcsAuhtCategoryGroupID}/{AcsTimeID}/{AcsGateGroupID}/{AcsCategoryID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsTimeCategoryGroupGetAsync(int AcsTimeCategoryGroupID, int AcsAuhtCategoryGroupID, int AcsTimeID, int AcsGateGroupID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            

            try
            {
                string command = core.getUrl($"AcsTimeCategoryGroup/AcsTimeCategoryGroupGet/{AcsTimeCategoryGroupID.ToString()}/{AcsAuhtCategoryGroupID.ToString()}/{AcsTimeID.ToString()}/{AcsGateGroupID.ToString()}/{AcsCategoryID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsTimeCategoryGroupUpd")]
        public HttpResponseMessage AcsTimeCategoryGroupUpdAsync(AcsTimeCategoryGroup Item)
        {
            

            try
            {
                StringContent parameter = core.Content<AcsTimeCategoryGroup>(Item);
                string command = core.getUrl("AcsTimeCategoryGroup/AcsTimeCategoryGroupUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsTimeCategoryGroupDel/{AcsTimeCategoryGroupID}")]
        public HttpResponseMessage AcsTimeCategoryGroupDelAsync(int AcsTimeCategoryGroupID)
        {
            

            try
            {
                string command = core.getUrl($"AcsTimeCategoryGroup/AcsTimeCategoryGroupDel/{AcsTimeCategoryGroupID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }


    }
}
