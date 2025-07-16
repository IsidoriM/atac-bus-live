using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.ConfiguringAttributes.Controllers
{
    [RoutePrefix("MultiAttribStateClass")]
    public class MultiAttribStateClassController : ApiController
    {
        [HttpGet, Route("MultiAttribStateClassGet/{MultiAttribStateClassID}/{MultiAttribStateClassName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage MultiAttribStateClassGet(int MultiAttribStateClassID, String MultiAttribStateClassName, int PageNumber, int PageSize)
        {
            try
            {
                List<MultiAttribStateClass> result;
                MultiAttribStateClass_BLL multiattribstateclass_bll = new MultiAttribStateClass_BLL();
                result = multiattribstateclass_bll.MultiAttribStateClassGet(MultiAttribStateClassID, DF.Str(MultiAttribStateClassName), PageNumber, PageSize);
                multiattribstateclass_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("MultiAttribStateClassUpd")]
        public HttpResponseMessage MultiAttribStateClassUpd(MultiAttribStateClass Item)
        {
            try
            {
                Int32 result;
                MultiAttribStateClass_BLL multiattribstateclass_bll = new MultiAttribStateClass_BLL();
                result = multiattribstateclass_bll.MultiAttribStateClassUpd(Item);
                multiattribstateclass_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("MultiAttribStateClassDel/{MultiAttribStateClassID}")]
        public HttpResponseMessage MultiAttribStateClassDel(int MultiAttribStateClassID)
        {
            try
            {
                Int32 result;
                MultiAttribStateClass_BLL multiattribstateclass_bll = new MultiAttribStateClass_BLL();
                result = multiattribstateclass_bll.MultiAttribStateClassDel(MultiAttribStateClassID);
                multiattribstateclass_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }


    }
}
