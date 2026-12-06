using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class Category
    {
        #region Member Variables

        private int intCategoryId = 0;
        private string strCategoryCode = string.Empty;
        private string strCategoryName = string.Empty;
        private string strDescription = string.Empty;
        private bool bolIsActive = false;
        private string strCategoryCodeChar = string.Empty;
        private string strCategoryNameChar = string.Empty;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;

        #endregion

        #region Properties


        /// <summary>
        /// CategoryId
        ///
        /// </summary>
        public int CategoryID
        {
            get { return intCategoryId; }
            set { intCategoryId = value; }
        }

        /// <summary>
        /// CategoryCode
        ///
        /// </summary>
        public string CategoryCode
        {
            get { return strCategoryCode; }
            set { strCategoryCode = value; }
        }

        /// <summary>
        /// CategoryName
        ///
        /// </summary>
        public string CategoryName
        {
            get { return strCategoryName; }
            set { strCategoryName = value; }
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
        /// CategoryCodeChar
        ///
        /// </summary>
        public string CategoryCodeChar
        {
            get { return strCategoryCodeChar; }
            set { strCategoryCodeChar = value; }
        }

        /// <summary>
        /// CategoryNameChar
        ///
        /// </summary>
        public string CategoryNameChar
        {
            get { return strCategoryNameChar; }
            set { strCategoryNameChar = value; }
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

        public const String colCategoryID = "CategoryId";
        public const String colCategoryCode = "CategoryCode";
        public const String colCategoryName = "CategoryName";
        public const String colDescription = "Description";
        public const String colIsActive = "IsActive";
        public const String colCategoryCodeChar = "CategoryCodeChar";
        public const String colCategoryNameChar = "CategoryNameChar";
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
