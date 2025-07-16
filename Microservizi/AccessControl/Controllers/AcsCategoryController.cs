using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.CategoryFilter;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsCategory")]
    public class AcsCategoryController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCategoryGet/{AcsCategoryID}/{AcsCategoryName}/{AcsCategoryDateStart}/{AcsCategoryDateEnd}/{AcsCategoryFreeAccess}/{PageNumber}/{PageSize}/{UserID}")]
        public HttpResponseMessage AcsCategoryGet(int AcsCategoryID, string AcsCategoryName, string AcsCategoryDateStart, string AcsCategoryDateEnd, string AcsCategoryFreeAccess, int PageNumber, int PageSize, int UserID)
        {
            try
            {
                List<AcsCategory> result;
                AcsCategory_BLL AcsCategory_bll = new AcsCategory_BLL();

                result = AcsCategory_bll.AcsCategoryGet(UserID, AcsCategoryID, DF.Str(AcsCategoryName), DF.Dt(AcsCategoryDateStart), DF.Dt(AcsCategoryDateEnd),DF.Bl(AcsCategoryFreeAccess), PageNumber, PageSize);
                AcsCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("AcsCategoryUpd")]
        public HttpResponseMessage AcsCategoryUpd(acsCategory Item)
        {
            try
            {
                int result;
                AcsCategory_BLL AcsCategory_bll = new AcsCategory_BLL();
                bool add = Item.UserID == 0;

                result = AcsCategory_bll.AcsCategoryUpd(Item.UserID, Item.item);
                AcsCategory category = AcsCategory_bll.AcsCategoryGet(-1, result, null, null, null, null, 0, 0).FirstOrDefault();
                AdtClient.Add(add ? AdtAction.ADD : AdtAction.UPD, AdtType.INFO, 0, AdtEntityType.CATEGORY, Request, category);

                AcsCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCategoryDel/{AcsCategoryID}/{UserID}/{RoleID}")]
        public HttpResponseMessage AcsCategoryDel(int AcsCategoryID, int UserID, int RoleID)
        {
            try
            {
                int result;
                AcsCategory_BLL AcsCategory_bll = new AcsCategory_BLL();

                AcsCategory category = AcsCategory_bll.AcsCategoryGet(-1, AcsCategoryID, null, null, null, null, 0, 0).FirstOrDefault();
                result = AcsCategory_bll.AcsCategoryDel(UserID, AcsCategoryID);
                AdtClient.Add(AdtAction.DEL, AdtType.INFO, 0, AdtEntityType.CATEGORY, Request, category);

                AcsCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("AcsCategoryFilterGet")]
        public HttpResponseMessage AcsCategoryFilterGet(AcsCategoryFilterRequest request)
        {
            AcsCategory_BLL AcsCategory_bll = new AcsCategory_BLL();
            
            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                int totalPages;
                int totalCount;

                List<AcsCategoryFilterResultDTO> result = AcsCategory_bll.AcsCategoryFilterGet(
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
                if (AcsCategory_bll != null)
                    AcsCategory_bll.CloseConnection();
            }
        }


    }
}
