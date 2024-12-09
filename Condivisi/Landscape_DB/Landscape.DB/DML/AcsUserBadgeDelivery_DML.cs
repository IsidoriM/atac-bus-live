using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsUserBadgeDelivery
    {

        #region attributes
        int _AcsUserBadgeDeliveryID;
        int _AcsUserID;
        string _AcsUserName;
        string _AcsUserLastName;
        int _AcsBadgeID;
        string _AcsBadgeCode;
        DateTime? _AcsDeliveryDate;
 
        string _AcsUserEmail;
        string _AcsDeliveryToken;
        DateTime? _AcsDeliveryTokenExpiredDate;
        string _AcsUserDeviceMobileInfo;
        DateTime? _AcsDeliveryTokenUsedDate;
        int _TenantID;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        public string AcsUserName
        {
            get { return _AcsUserName; }
            set { _AcsUserName = value; }
        }
        public string AcsUserLastName
        {
            get { return _AcsUserLastName; }
            set { _AcsUserLastName = value; }
        }
      
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
        }
        public string AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
        }
     
    
        public string AcsUserEmail
        {
            get { return _AcsUserEmail; }
            set { _AcsUserEmail = value; }
        }
        public int AcsUserBadgeDeliveryID
        {
            get { return _AcsUserBadgeDeliveryID; }
            set { _AcsUserBadgeDeliveryID = value; }
        }
        public DateTime? AcsDeliveryDate
        {
            get { return _AcsDeliveryDate; }
            set { _AcsDeliveryDate = value; }
        }
        public string AcsDeliveryToken
        {
            get { return _AcsDeliveryToken; }
            set { _AcsDeliveryToken = value; }
        }
        public string AcsUserDeviceMobileInfo
        {
            get { return _AcsUserDeviceMobileInfo; }
            set { _AcsUserDeviceMobileInfo = value; }
        }

        public DateTime? AcsDeliveryTokenUsedDate
        {
            get { return _AcsDeliveryTokenUsedDate; }
            set { _AcsDeliveryTokenUsedDate = value; }
        }



        public DateTime? AcsDeliveryTokenExpiredDate
        {
            get { return _AcsDeliveryTokenExpiredDate; }
            set { _AcsDeliveryTokenExpiredDate = value; }
        }

        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        public int TotalPages
        {
            get { return _TotalPages; }
            set { _TotalPages = value; }
        }
        public int TotalCount
        {
            get { return _TotalCount; }
            set { _TotalCount = value; }
        }
        #endregion
    }
}

