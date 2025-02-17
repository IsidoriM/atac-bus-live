using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Linq;
using Landscape.LogController;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsUserGate")]
    public class AcsUserGateController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsUserGateGet/{AcsUserID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeSN}")]
        //[HttpGet, Route("AcsUserGateGet/{AcsUserID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeSN}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserGateGet(int AcsUserID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN/*, int PageNumber, int PageSize*/)
        {
            try
            {
                List<AcsUserGate> result;
                AcsUserGate_BLL AcsUserGate_bll = new AcsUserGate_BLL();
                result = AcsUserGate_bll.AcsUserGateGet(AcsUserID, AcsBadgeID, DF.Str(AcsBadgeCode), DF.Str(AcsBadgeSN)/*, PageNumber, PageSize*/);
                AcsUserGate_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUserGate.AcsUserGateGet: " + e.Message, "AcsUserGateGet", "AcsUserGate", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUserGate.AcsUserGateGet: " + e.Message, "AcsUserGateGet", "AcsUserGate", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpGet, Route("AcsUserGatePmlGet/{DeviceParentID}")]
        public HttpResponseMessage AcsUserGatePmlGet(int DeviceParentID)
        {
            try
            {
                string lastNullID = "", itemID;
                List<AcsUserGatePml> result, filtered = new List<AcsUserGatePml>();
                AcsUserGate_BLL AcsUserGate_bll = new AcsUserGate_BLL();
                result = AcsUserGate_bll.AcsUserGatePmlGet(DeviceParentID);

                // elimino le fasce ridondanti nei varchi in cui il badge ha la fascia null (sempre)
                if (result.Count > 0)
                {
                    result = result.OrderBy(_ => _.AcsBadgeID + "." + _.DeviceID).ToList();

                    foreach (AcsUserGatePml item in result)
                    {
                        itemID = item.AcsBadgeID + "." + item.DeviceID;

                        if (item.AcsTimeID == 0)
                        {
                            lastNullID = itemID;
                            filtered.Add(item);
                        }
                        else if(itemID != lastNullID)
                        {
                            filtered.Add(item);
                        }
                    }
                }

                AcsUserGate_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, filtered);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUserGate.AcsUserGatePmlGet: " + e.Message, "AcsUserGatePmlGet", "AcsUserGate", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUserGate.AcsUserGatePmlGet: " + e.Message, "AcsUserGatePmlGet", "AcsUserGate", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
