using System;

namespace ClinicManagement.BO.SYS
{
    public partial class User
    {
        #region Member Variables

        private int intUserID = 0;
        private string strFullName = string.Empty;
        private string strUserName = string.Empty;
        private string strPassword = string.Empty;
        private string strOffice = string.Empty;
        private string strPhoneNumber = string.Empty;
        private string strEmail = string.Empty;
        private string strFullNameChar = string.Empty;
        private string strAddress = string.Empty;
        private string strCMND = string.Empty;
        private bool bolIsActive = false;
        private bool bolIsAdmin = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int? intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int? intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private int intDepartmentID = 0;
        private string strDeviceName = string.Empty;
        private string strStorePermission = string.Empty;
        private int intDefaultStoreID = 0;
        #endregion

        #region Properties


        /// <summary>
        /// UserID
        ///
        /// </summary>
        public int UserID
        {
            get { return intUserID; }
            set { intUserID = value; }
        }

        /// <summary>
        /// FullName
        ///
        /// </summary>
        public string FullName
        {
            get { return strFullName; }
            set { strFullName = value; }
        }

        /// <summary>
        /// UserName
        ///
        /// </summary>
        public string UserName
        {
            get { return strUserName; }
            set { strUserName = value; }
        }

        /// <summary>
        /// DefaultStoreID
        ///
        /// </summary>
        public int DefaultStoreID
        {
            get { return intDefaultStoreID; }
            set { intDefaultStoreID = value; }
        }


        /// <summary>
        /// Password
        ///
        /// </summary>
        public string Password
        {
            get { return strPassword; }
            set { strPassword = value; }
        }

        /// <summary>
        /// Office
        ///
        /// </summary>
        public string Office
        {
            get { return strOffice; }
            set { strOffice = value; }
        }

        /// <summary>
        /// PhoneNumber
        ///
        /// </summary>
        public string StorePermission
        {
            get { return strStorePermission; }
            set { strStorePermission = value; }
        }

        /// <summary>
        /// PhoneNumber
        ///
        /// </summary>
        public string PhoneNumber
        {
            get { return strPhoneNumber; }
            set { strPhoneNumber = value; }
        }

        /// <summary>
        /// Email
        ///
        /// </summary>
        public string Email
        {
            get { return strEmail; }
            set { strEmail = value; }
        }

        /// <summary>
        /// FullNameChar
        ///
        /// </summary>
        public string FullNameChar
        {
            get { return strFullNameChar; }
            set { strFullNameChar = value; }
        }

        public string Address
        {
            get { return strAddress; }
            set { strAddress = value; }
        }
        public string CMND
        {
            get { return strCMND; }
            set { strCMND = value; }
        }

        /// <summary>
        /// IsActive
        ///
        /// </summary>
        public bool IsActive
        {
            get { return bolIsActive; }
            set { bolIsActive = value; }
        }

        /// <summary>
        /// IsAdmin
        ///
        /// </summary>
        public bool IsAdmin
        {
            get { return bolIsAdmin; }
            set { bolIsAdmin = value; }
        }

        /// <summary>
        /// CreatedUser
        ///
        /// </summary>
        public int CreatedUser
        {
            get { return intCreatedUser; }
            set { intCreatedUser = value; }
        }

        /// <summary>
        /// CreatedDate
        ///
        /// </summary>
        public DateTime CreatedDate
        {
            get { return dteCreatedDate; }
            set { dteCreatedDate = value; }
        }

        /// <summary>
        /// UpdatedUser
        ///
        /// </summary>
        public int? UpdatedUser
        {
            get { return intUpdatedUser; }
            set { intUpdatedUser = value; }
        }

        /// <summary>
        /// UpdatedDate
        ///
        /// </summary>
        public DateTime? UpdatedDate
        {
            get { return dteUpdatedDate; }
            set { dteUpdatedDate = value; }
        }

        /// <summary>
        /// IsDeleted
        ///
        /// </summary>
        public bool IsDeleted
        {
            get { return bolIsDeleted; }
            set { bolIsDeleted = value; }
        }

        /// <summary>
        /// DeletedUser
        ///
        /// </summary>
        public int? DeletedUser
        {
            get { return intDeletedUser; }
            set { intDeletedUser = value; }
        }

        /// <summary>
        /// DeletedDate
        ///
        /// </summary>
        public DateTime? DeletedDate
        {
            get { return dteDeletedDate; }
            set { dteDeletedDate = value; }
        }

        /// <summary>
        /// DepartmentID
        ///
        /// </summary>
        public int DepartmentID
        {
            get { return intDepartmentID; }
            set { intDepartmentID = value; }
        }

        /// <summary>
        /// DeviceName
        ///
        /// </summary>
        public string DeviceName
        {
            get { return strDeviceName; }
            set { strDeviceName = value; }
        }
        #endregion

        #region Column Names

        public const String colUserID = "UserID";
        public const String colFullName = "FullName";
        public const String colUserName = "UserName";
        public const String colPassword = "Password";
        public const String colOffice = "Office";
        public const String colPhoneNumber = "PhoneNumber";
        public const String colEmail = "Email";
        public const String colFullNameChar = "FullNameChar";
        public const String colIsActive = "IsActive";
        public const String colIsAdmin = "IsAdmin";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colAddress = "Address";
        public const String colCMND = "CMND";
        public const String colDeviceName = "DeviceName";
        public const String colDepartmentID = "DepartmentID";
        public const String colStorePermission = "StorePermission";
        public const String colDefaultStoreID = "DefaultStoreID";
        #endregion


    }
}
