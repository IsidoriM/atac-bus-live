using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.DeviceConfiguration.Controllers
{
    [RoutePrefix("Tag")]
    public class TagController : ApiController
    {
        [HttpGet, Route("TagGet/{TagID}/{PageNumber}/{PageSize}/{TagName}")]
        public HttpResponseMessage TagGet(int TagID, int PageNumber, int PageSize, String TagName)
        {
            try
            {
                List<Tag> result;
                Tag_BLL Tag_bll = new Tag_BLL();
                result = Tag_bll.TagGet(TagID, PageNumber, PageSize, DF.Str(TagName));
                Tag_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("TagUpd")]
        public HttpResponseMessage TagUpd(Tag Item)
        {
            try
            {
                Int32 result;
                Tag_BLL Tag_bll = new Tag_BLL();
                result = Tag_bll.TagUpd(Item);
                Tag_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("TagDel/{TagID}")]
        public HttpResponseMessage TagDel(int TagID)
        {
            try
            {
                Int32 result;
                Tag_BLL Tag_bll = new Tag_BLL();
                result = Tag_bll.TagDel(TagID);
                Tag_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}