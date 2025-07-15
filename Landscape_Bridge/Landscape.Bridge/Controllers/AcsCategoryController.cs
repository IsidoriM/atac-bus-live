using CallBridge;
using CallingClasses;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsGateGroupFilter;
using Landscape.DB.DML.CategoryFilter;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsCategory")]
    public class AcsCategoryController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCategoryGet/{AcsCategoryID}/{AcsCategoryName}/{AcsCategoryDateStart}/{AcsCategoryDateEnd}/{AcsCategoryFreeAccess}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsCategoryGetAsync(int AcsCategoryID, string AcsCategoryName, string AcsCategoryDateStart, string AcsCategoryDateEnd, string AcsCategoryFreeAccess, int PageNumber, int PageSize)
        {
           

            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"AcsCategory/AcsCategoryGet/{AcsCategoryID}/{AcsCategoryName}/{AcsCategoryDateStart}/{AcsCategoryDateEnd}/{AcsCategoryFreeAccess}/{PageNumber}/{PageSize}/{UserID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsCategoryUpd")]
        public HttpResponseMessage AcsCategoryUpdAsync(AcsCategory Item)
        {
            

            try
            {
                acsCategory category = new acsCategory()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                }
            ;
                StringContent parameter = core.Content<acsCategory>(category);
                string command = core.getUrl("AcsCategory/AcsCategoryUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCategoryDel/{AcsCategoryID}")]
        public HttpResponseMessage AcsCategoryDelAsync(int AcsCategoryID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"AcsCategory/AcsCategoryDel/{AcsCategoryID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsCategoryFilterGet")]
        public HttpResponseMessage AcsCategoryFilterGet(AcsCategoryFilter param)
        {

            try
            {
                AcsCategoryFilterRequest request = new AcsCategoryFilterRequest()
                {
                    Param = param,
                    UserID = Global.GetCurrentUserID(this)
                };

                StringContent parameter = core.Content<AcsCategoryFilterRequest>(request);

                string command = core.getUrl("AcsCategory/AcsCategoryFilterGet");

                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           

        }
    }
}
