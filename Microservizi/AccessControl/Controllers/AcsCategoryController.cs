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
            int result, authID, timeID;
            SqlTransaction tran;
            AcsCategory item = Item.item;
            bool add = Item.item.AcsCategoryID == 0;
            string adtGroupID = AdtClient.NewGroupID();
            AcsAuthCategoryGroup group;
            AcsTimeCategoryGroup time;
            AcsCategory_BLL acsCategory_bll = new AcsCategory_BLL();;
            AcsTimeCategoryGroup_BLL timeCat_bll = new AcsTimeCategoryGroup_BLL();
            AcsAuthCategoryGroup_BLL authGroup_bll = new AcsAuthCategoryGroup_BLL();

            try
            {
                tran = acsCategory_bll.BeginTran();
                timeCat_bll.SetTran(tran);
                authGroup_bll.SetTran(tran);

                item.Times = item.Times == null ? new AcsTimeCategoryGroup[0] : item.Times;
                item.Groups = item.Groups == null ? new int[0] : item.Groups;

                result = acsCategory_bll.AcsCategoryUpd(Item.UserID, Item.item);
                AdtClient.Add(add ? AdtAction.ADD : AdtAction.UPD, AdtType.INFO, item.TenantID, AdtEntityType.ACS_CATEGORY, Request, item, adtGroupID);

                foreach (int g in item.Groups)
                {
                    authID = authGroup_bll.AcsAuthCategoryGroupUpd( Item.UserID,
                                                                    new AcsAuthCategoryGroup()
                                                                    { AcsCategoryID = result,
                                                                    AcsGateGroupID = g });

                    group = authGroup_bll.AcsAuthCategoryGroupGet(authID, 0, 0, 0, 0).FirstOrDefault();
                    group.AcsCategoryName = item.AcsCategoryName;
                    AdtClient.Add(AdtAction.UPD, AdtType.INFO, item.TenantID, AdtEntityType.ACS_CATEGORY_GROUP, Request, group, adtGroupID);

                    foreach(AcsTimeCategoryGroup t in item.Times.Where(_ => _.AcsGateGroupID == g) )
                    {
                        t.AcsAuthCategoryGroupID = authID;
                        timeID = timeCat_bll.AcsTimeCategoryGroupUpd(t);

                        time = timeCat_bll.AcsTimeCategoryGroupGet(timeID, 0, 0, 0, 0, 0, 0).FirstOrDefault();
                        AdtClient.Add(AdtAction.UPD, AdtType.INFO, item.TenantID, AdtEntityType.ACS_TIME_CATEGORY, Request, time, adtGroupID);
                    }
                }

                acsCategory_bll.CommitTran();
                acsCategory_bll.CloseConnection();
                timeCat_bll.CloseConnection();
                authGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                acsCategory_bll.RollbackTran();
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
                AdtClient.Add(AdtAction.DEL, AdtType.INFO, category.TenantID, AdtEntityType.ACS_CATEGORY, Request, category);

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
