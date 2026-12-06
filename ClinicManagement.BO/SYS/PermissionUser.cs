using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.SYS
{
    public partial class PermissionUser
    {
        #region Member Variables

        private int intUserID = 0;
        private int intPermissionID = 0;
        private int intParentID = 0;
        private string strPermissionName = string.Empty;
        private int intPermissionType = 0;
        private string strControlName = string.Empty;
        private int intAction = 0;
        private bool bolActive = false;
        private int intUpdatedUser = 0;
        private int intPermissionCode = 0;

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
        /// PermissionID
        ///
        /// </summary>
        public int PermissionID
        {
            get { return intPermissionID; }
            set { intPermissionID = value; }
        }


        /// <summary>
        /// PermissionCode
        ///
        /// </summary>
        public int PermissionCode
        {
            get { return intPermissionCode; }
            set { intPermissionCode = value; }
        }

        /// <summary>
        /// ParentID
        ///
        /// </summary>
        public int ParentID
        {
            get { return intParentID; }
            set { intParentID = value; }
        }

        /// <summary>
        /// PermissionName
        ///
        /// </summary>
        public string PermissionName
        {
            get { return strPermissionName; }
            set { strPermissionName = value; }
        }

        /// <summary>
        /// PermissionType
        ///
        /// </summary>
        public int PermissionType
        {
            get { return intPermissionType; }
            set { intPermissionType = value; }
        }

        /// <summary>
        /// ControlName
        ///
        /// </summary>
        public string ControlName
        {
            get { return strControlName; }
            set { strControlName = value; }
        }

        /// <summary>
        /// Action
        ///
        /// </summary>
        public int Action
        {
            get { return intAction; }
            set { intAction = value; }
        }

        /// <summary>
        /// Active
        ///
        /// </summary>
        public bool Active
        {
            get { return bolActive; }
            set { bolActive = value; }
        }

        /// <summary>
        /// UpdatedUser
        ///
        /// </summary>
        public int UpdatedUser
        {
            get { return intUpdatedUser; }
            set { intUpdatedUser = value; }
        }

        #endregion

        #region Column Names

        public const String colUserID = "UserID";
        public const String colPermissionID = "PermissionID";
        public const String colPermissionCode = "PermissionCode";
        public const String colParentID = "ParentID";
        public const String colPermissionName = "PermissionName";
        public const String colPermissionType = "PermissionType";
        public const String colControlName = "ControlName";
        public const String colAction = "Action";
        public const String colActive = "Active";
        public const String colUpdatedUser = "UpdatedUser";
        #endregion

    }
}
