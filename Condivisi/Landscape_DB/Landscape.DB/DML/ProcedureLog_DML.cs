using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class ProcedureLog
    {
        #region     attributes
        int         _ProcedureLogID;
        int         _ProcedureLogProcedureID;
        int         _ProcedureLogProcedureStatusID;
        int         _ProcedureLogUpdUserID;
        int         _ProcedureLogTicketID;

        String      _ProcedureName;
        String      _ProcedureDescr;
        String      _ProcedureStatusName;
        String      _DeviceName;
        String      _DeviceTypeName;
        String      _DeviceModelName;
        int         _SiteID;
        String      _SiteName;
        String      _LocationName;
        String      _AttribName;
        String      _MultiAttribStateName;
        String      _UserName;
        String      _UserGivenName;
        String      _UserSurname;
        String      _UserEmail;
        String      _UserPhone;
        String      _UserCompany;
        bool        _ProcedureMandatory;

        DateTime    _ProcedureLogUpdDate;
        #endregion

        #region properties
        public int ProcedureLogID
        {
            get { return _ProcedureLogID; }
            set { _ProcedureLogID = value; }
        }
        public int ProcedureLogProcedureID
        {
            get { return _ProcedureLogProcedureID; }
            set { _ProcedureLogProcedureID = value; }
        }
        public int ProcedureLogProcedureStatusID
        {
            get { return _ProcedureLogProcedureStatusID; }
            set { _ProcedureLogProcedureStatusID = value; }
        }
        public int ProcedureLogUpdUserID
        {
            get { return _ProcedureLogUpdUserID; }
            set { _ProcedureLogUpdUserID = value; }
        }
        public int ProcedureLogTicketID
        {
            get { return _ProcedureLogTicketID; }
            set { _ProcedureLogTicketID = value; }
        }
        public String ProcedureName
        {
            get { return _ProcedureName; }
            set { _ProcedureName = value; }
        }
        public String ProcedureDescr
        {
            get { return _ProcedureDescr; }
            set { _ProcedureDescr = value; }
        }
        public String ProcedureStatusName
        {
            get { return _ProcedureStatusName; }
            set { _ProcedureStatusName = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public String UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        public String UserGivenName
        {
            get { return _UserGivenName; }
            set { _UserGivenName = value; }
        }
        public String UserSurname
        {
            get { return _UserSurname; }
            set { _UserSurname = value; }
        }
        public String UserEmail
        {
            get { return _UserEmail; }
            set { _UserEmail = value; }
        }
        public String UserPhone
        {
            get { return _UserPhone; }
            set { _UserPhone = value; }
        }
        public String UserCompany
        {
            get { return _UserCompany; }
            set { _UserCompany = value; }
        }
        public DateTime ProcedureLogUpdDate
        {
            get { return _ProcedureLogUpdDate; }
            set { _ProcedureLogUpdDate = value; }
        }
        public bool ProcedureMandatory
        {
            get { return _ProcedureMandatory; }
            set { _ProcedureMandatory = value; }
        }
        #endregion
    }
}
