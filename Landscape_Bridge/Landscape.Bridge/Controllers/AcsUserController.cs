using CallBridge;
using CallingClasses;
using corespace;
using CsvHelper;
using CsvHelper.Configuration;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.Dashboard.Request;
using Landscape.DB.DML.PersonFilter;
using Landscape.Server.Models.CSVModels;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsUser")]
    public class AcsUserController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsUserGet/{AcsUserID}/{AcsUserName}/{AcsUserLastName}/{AcsUserBirthDate}" +
            "/{AcsUserBirthPlace}/{AcsUserFiscalCode}/{AcsUserDocumentNumber}/{AcsUserNote}" +
            "/{AcsUserEmail}/{AcsUserPhone}/{AcsBadge}/{AcsUserIdentCode}/{AcsUserStartWorkDate}/{AcsUserEndWorkDate}/{AcsUserCompanyID}/{AcsUserRoleID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserGetAsync(int AcsUserID, string AcsUserName, string AcsUserLastName,
            string AcsUserBirthDate, string AcsUserBirthPlace, string AcsUserFiscalCode, string AcsUserDocumentNumber,
            string AcsUserNote, string AcsUserEmail, string AcsUserPhone, string AcsBadge, string AcsUserIdentCode, string AcsUserStartWorkDate, string AcsUserEndWorkDate, int AcsUserCompanyID, int AcsUserRoleID, int PageNumber, int PageSize)
        {
           

            try
            {
                string command = core.getUrl($"AcsUser/AcsUserGet/{AcsUserID.ToString()}/{AcsUserName}/{AcsUserLastName}/{AcsUserBirthDate}" +
           $"/{AcsUserBirthPlace}/{AcsUserFiscalCode}/{AcsUserDocumentNumber}/{AcsUserNote}" +
           $"/{AcsUserEmail}/{AcsUserPhone}/{AcsBadge}/{AcsUserIdentCode}/{AcsUserStartWorkDate}/{AcsUserEndWorkDate}/{AcsUserCompanyID.ToString()}/{AcsUserRoleID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsUserUpd")]
        public HttpResponseMessage AcsUserUpdAsync(AcsUser Item)
        {
           
            try
            {
                acsUser acs = new acsUser()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<acsUser>(acs);
                string command = core.getUrl("AcsUser/AcsUserUpd");
                return this.CallPost(command, parameter);

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsUserUpd_ALL")]
        public HttpResponseMessage AcsUserUpd_ALLAsync(AcsUser_ALL Item)
        {
           

            try
            {
                acsUser_ALL acs = new acsUser_ALL()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<acsUser_ALL>(acs);
                string command = core.getUrl("AcsUser/AcsUserUpd_ALL");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsUserDel/{AcsUserID}")]
        public HttpResponseMessage AcsUserDelAsync(int AcsUserID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"AcsUser/AcsUserDel/{AcsUserID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsUserCSVUpload")]
        public HttpResponseMessage AcsUserCSVUploadAsync(byte[] fileCsv)
        {
            try
            {
                badgeCSVUpl acs = new badgeCSVUpl()
                {
                    file = fileCsv,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<badgeCSVUpl>(acs);
                string command = core.getUrl("AcsUser/AcsUserCSVUpload");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsUserFilterGet")]
        public HttpResponseMessage AcsUserFilterGet(AcsUserFilter param)
        {
            try
            {
                AcsUserFilterRequest request = new AcsUserFilterRequest()
                {
                    Param = param,
                    UserID = Global.GetCurrentUserID(this)
                };

                StringContent parameter = core.Content<AcsUserFilterRequest>(request);

                string command = core.getUrl("AcsUser/AcsUserFilterGet");

                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }



        }

    }
}

