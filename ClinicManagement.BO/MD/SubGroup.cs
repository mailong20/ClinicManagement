using System;

namespace ClinicManagement.BO.MD
{
    public partial class SubGroup
    {
        #region Member Variables

        private int intSubGroupID = 0;
        private string strSubGroupCode = string.Empty;
        private string strSubGroupCodeChar = string.Empty;
        private string strSubGroupName = string.Empty;
        private string strSubGroupNameChar = string.Empty;
        private string strDescription = string.Empty;
        private bool bolIsActive = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private int intCategoryId = 0;

        #endregion

        #region Properties

        /// <summary>
        /// CategoryId
        ///
        /// </summary>
        public int CategoryId
        {
            get { return intCategoryId; }
            set { intCategoryId = value; }
        }

        /// <summary>
        /// SubGroupID
        ///
        /// </summary>
        public int SubGroupID
        {
            get { return intSubGroupID; }
            set { intSubGroupID = value; }
        }

        /// <summary>
        /// SubGroupCode
        ///
        /// </summary>
        public string SubGroupCode
        {
            get { return strSubGroupCode; }
            set { strSubGroupCode = value; }
        }

        /// <summary>
        /// SubGroupCodeChar
        ///
        /// </summary>
        public string SubGroupCodeChar
        {
            get { return strSubGroupCodeChar; }
            set { strSubGroupCodeChar = value; }
        }

        /// <summary>
        /// SubGroupName
        ///
        /// </summary>
        public string SubGroupName
        {
            get { return strSubGroupName; }
            set { strSubGroupName = value; }
        }

        /// <summary>
        /// SubGroupNameChar
        ///
        /// </summary>
        public string SubGroupNameChar
        {
            get { return strSubGroupNameChar; }
            set { strSubGroupNameChar = value; }
        }

        /// <summary>
        /// Description
        ///
        /// </summary>
        public string Description
        {
            get { return strDescription; }
            set { strDescription = value; }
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
        /// UpdatedUser
        ///
        /// </summary>
        public int UpdatedUser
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
        public int DeletedUser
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

        #endregion

        #region Column Names
        public const String colCategoryId = "CategoryId";
        public const String colSubGroupID = "SubGroupID";
        public const String colSubGroupCode = "SubGroupCode";
        public const String colSubGroupCodeChar = "SubGroupCodeChar";
        public const String colSubGroupName = "SubGroupName";
        public const String colSubGroupNameChar = "SubGroupNameChar";
        public const String colDescription = "Description";
        public const String colIsActive = "IsActive";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";

        #endregion


    }
}
