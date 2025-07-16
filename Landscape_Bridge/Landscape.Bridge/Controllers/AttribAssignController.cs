using CallBridge;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WebGrease.Css.Ast.Selectors;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AttribAssign")]
    public class AttribAssignController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AttribAssignGet/{AttribAssignID}/{PageNumber}/{PageSize}/{AttribName}/{DeviceTypeName}/{DeviceModelName}")]
        public HttpResponseMessage AttribAssignGetAsync(int AttribAssignID, int PageNumber, int PageSize, String AttribName, String DeviceTypeName, String DeviceModelName)
        {
            try
            {
                string command = core.getUrl($"AttribAssign/AttribAssignGet/{AttribAssignID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{AttribName}/{DeviceTypeName}/{DeviceModelName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("AttribAssignDeviceModelGet/{DeviceModelID}/{HidePML}")]
        public HttpResponseMessage AttribAssignDeviceModelGetAsync(int DeviceModelID, int HidePML)
        {
            try
            {
                string command = core.getUrl($"AttribAssign/AttribAssignDeviceModelGet/{DeviceModelID.ToString()}/{HidePML.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


            

            //HttpResponseMessage response = this.CallGet(command);
            //if (response != null)
            //{
            //    var _response = response.Content.ReadAsStringAsync();

            //    if (response.StatusCode.Equals(HttpStatusCode.OK))
            //    {
            //        var generatedcsResponce = JsonConvert.DeserializeObject<List<datiAttr>>(_response.Result);
            //        return Request.CreateResponse(HttpStatusCode.OK, generatedcsResponce);
            //    }
            //}
            //return response;
        }

        [CustomAuthorize]
        [HttpGet, Route("AttribAssignDeviceTypeGet/{DeviceTypeID}/{HidePML}")]
        public HttpResponseMessage AttribAssignDeviceTypeGetAsync(int DeviceTypeID, int HidePML)
        {
            try
            {
                string command = core.getUrl($"AttribAssign/AttribAssignDeviceTypeGet/{DeviceTypeID.ToString()}/{HidePML.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }



        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AttribAssignUpd")]
        public HttpResponseMessage AttribAssignUpdAsync(AttribAssign Item)
        {
            try
            {
                StringContent parameter = core.Content<AttribAssign>(Item);
                string command = core.getUrl("AttribAssign/AttribAssignUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("AttribAssignDel/{AttribAssignID}")]
        public HttpResponseMessage AttribAssignDelAsync(int AttribAssignID)
        {
            try
            {
                string command = core.getUrl($"AttribAssign/AttribAssignDel/{AttribAssignID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
    //public class datiAttr
    //{
    //    public int AttribID { get; set; }
    //    public string AttribName { get; set; }
    //    public string AttribDescr { get; set; }
    //    public int DeviceModelID { get; set; }
    //    public int DeviceTypeID { get; set; }
    //    public int AttribValueTypeID { get; set; }
    //    public int AttribMultiAttribID { get; set; }
    //    public int AttribValueTextMaxLength { get; set; }
    //    public bool AttribFromPML { get; set; }
    //    public bool AttribValueStat { get; set; }
    //    public int AttribAssignID { get; set; }
    //    public int AttribAssignAttribID { get; set; }
    //    public int AttribAssignDeviceModelID { get; set; }
    //    public int AttribAssignDeviceTypeID { get; set; }
    //    public bool AttribAssignValueMandatory { get; set; }
    //    public bool AttribAssignValueNullable { get; set; }
    //    public bool AttribAssignToolTip { get; set; }
    //    public int AttribAssignToolTipOrder { get; set; }
    //    public string ValueTypeName { get; set; }
    //    public string ValueTypeFormat { get; set; }
    //    public string ValueTypeSymbol { get; set; }
    //    public int ValueTypeDataTypeID { get; set; }
    //    public string ValueTypeRegEx { get; set; }
    //    public string ValueTypeTrue { get; set; }
    //    public string ValueTypeFalse { get; set; }


    //}
}