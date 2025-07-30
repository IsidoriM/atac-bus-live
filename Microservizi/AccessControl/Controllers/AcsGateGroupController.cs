using CallingClasses;
using DocumentFormat.OpenXml.Office.CustomUI;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsGateGroupFilter;

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsGateGroup")]
    public class AcsGateGroupController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsGateGroupGet/{AcsGateGroupID}/{AcsGateGroupName}/{AcsGateGroupLocationID}/{AcsGateGroupLocationName}/{PageNumber}/{PageSize}/{UserID}")]
        public HttpResponseMessage AcsGateGroupGet(int AcsGateGroupID, string AcsGateGroupName, int AcsGateGroupLocationID, string AcsGateGroupLocationName, int PageNumber, int PageSize, int UserID)
        {
            try
            {
                List<AcsGateGroup> result;
                AcsGateGroup_BLL AcsGateGroup_bll = new AcsGateGroup_BLL();
                result = AcsGateGroup_bll.AcsGateGroupGet(UserID, AcsGateGroupID, DF.Str(AcsGateGroupName), AcsGateGroupLocationID, DF.Str(AcsGateGroupLocationName), PageNumber, PageSize);
                AcsGateGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AcsGateGroupUpd")]
        public HttpResponseMessage AcsGateGroupUpd(acsGateGroup Item)
        {
            try
            {
                int result;
                AcsGateGroup_BLL AcsGateGroup_bll = new AcsGateGroup_BLL();
                bool add = Item.UserID == 0;
                string adtGroupID = AdtClient.NewGroupID();

                result = AcsGateGroup_bll.AcsGateGroupUpd(Item.UserID, Item.item);
                AcsGateGroup group = AcsGateGroup_bll.AcsGateGroupGet(-1, result, null, 0, null, 0, 0).FirstOrDefault();
                AdtClient.Add(add ? AdtAction.ADD : AdtAction.UPD, AdtType.INFO, group.TenantID, AdtEntityType.ACS_GROUP, Request, group, adtGroupID);

                foreach(var device in  Item.item.Devices)
                {
                    device.AcsGateGroupID = Item.item.AcsGateGroupID;
                    device.AcsGateGroupName = Item.item.AcsGateGroupName;
                    AdtClient.Add(AdtAction.UPD, AdtType.INFO, group.TenantID, AdtEntityType.ACS_DEVICE_GROUP, Request, device, adtGroupID);
                }

                AcsGateGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost]
        [Route("AcsGateGroupFilterGet")]
        public HttpResponseMessage AcsGateGroupFilterGet(AcsGateGroupFilterRequest request)
        {
            AcsGateGroup_BLL acsGateGroup_bll = new AcsGateGroup_BLL();  

            try
            {
                if (request == null || request.Param == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida. Il corpo della richiesta o i parametri sono mancanti.");
                }

           
                int totalPages;
                int totalCount;

                List<AcsGateGroupFilterResultDTO> result = acsGateGroup_bll.AcsGateGroupFilterGet(
                    request.UserID,
                    request.Param, 
                    out totalPages,
                    out totalCount
                );

                var response = new
                {
                    List = result,
                    _TotalPages = totalPages,
                    _TotalCount = totalCount
                };

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (acsGateGroup_bll != null)
                    acsGateGroup_bll.CloseConnection(); 
                
            }
        }

        [HttpGet, Route("AcsGateGroupDel/{AcsGateGroupID}/{UserID}/{RoleID}")]
        public HttpResponseMessage AcsGateGroupDel(int AcsGateGroupID, int UserID, int RoleID)
        {
            try
            {
                int result;
                AcsGateGroup_BLL AcsGateGroup_bll = new AcsGateGroup_BLL();

                AcsGateGroup group = AcsGateGroup_bll.AcsGateGroupGet(-1, AcsGateGroupID, null, 0, null, 0, 0).FirstOrDefault();
                result = AcsGateGroup_bll.AcsGateGroupDel(UserID, AcsGateGroupID);
                AdtClient.Add(AdtAction.DEL, AdtType.INFO, group.TenantID, AdtEntityType.ACS_GROUP, Request, group);

                AcsGateGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}
