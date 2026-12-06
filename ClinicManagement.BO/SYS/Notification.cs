using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.SYS
{
    public partial class Notification
    {
        #region Member Variables

        private string strNotificationID = string.Empty;
        private int intUserID = 0;
        private string strTitleText = string.Empty;
        private string strContentText = string.Empty;
        private int intNotiType = 0;
        private string strFormName = string.Empty;
        private bool bolIsActive = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private bool bolIsAllUser = false;
        private string strOffice = string.Empty;

        #endregion

        #region Properties


        /// <summary>
        /// NotificationID
        ///
        /// </summary>
        public string NotificationID
        {
            get { return strNotificationID; }
            set { strNotificationID = value; }
        }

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
        /// TitleText
        ///
        /// </summary>
        public string TitleText
        {
            get { return strTitleText; }
            set { strTitleText = value; }
        }

        /// <summary>
        /// ContentText
        ///
        /// </summary>
        public string ContentText
        {
            get { return strContentText; }
            set { strContentText = value; }
        }

        /// <summary>
        /// NotiType
        ///
        /// </summary>
        public int NotiType
        {
            get { return intNotiType; }
            set { intNotiType = value; }
        }

        /// <summary>
        /// FormName
        ///
        /// </summary>
        public string FormName
        {
            get { return strFormName; }
            set { strFormName = value; }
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
        /// IsAllUser
        ///
        /// </summary>
        public bool IsAllUser
        {
            get { return bolIsAllUser; }
            set { bolIsAllUser = value; }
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

        #endregion

        #region Column Names

        public const String colNotificationID = "NotificationID";
        public const String colUserID = "UserID";
        public const String colTitleText = "TitleText";
        public const String colContentText = "ContentText";
        public const String colNotiType = "NotiType";
        public const String colFormName = "FormName";
        public const String colIsActive = "IsActive";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colIsAllUser = "IsAllUser";
        public const String colOffice = "Office";

        #endregion


    }
}
