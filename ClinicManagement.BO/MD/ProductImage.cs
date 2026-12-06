using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class ProductImage
    {
        #region Member Variables

        private string strImageID = string.Empty;
        private int intProductID = 0;
        private int intQuantityUnitID = 0;
        private string strImageName = string.Empty;
        private string strLocalPath = string.Empty;
        private string strUrlPath = string.Empty;
        private string strDescription = string.Empty;
        private string strImageNameChar = string.Empty;
        private bool bolIsActive = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private string strCreatedUserName = string.Empty;
        private string strUpdatedUserName = string.Empty;
        private string strDeletedUserName = string.Empty;

        #endregion

        #region Properties


        /// <summary>
        /// ImageID
        ///
        /// </summary>
        public string ImageID
        {
            get { return strImageID; }
            set { strImageID = value; }
        }

        /// <summary>
        /// ProductID
        ///
        /// </summary>
        public int ProductID
        {
            get { return intProductID; }
            set { intProductID = value; }
        }

        /// <summary>
        /// QuantityUnitID
        ///
        /// </summary>
        public int QuantityUnitID
        {
            get { return intQuantityUnitID; }
            set { intQuantityUnitID = value; }
        }

        /// <summary>
        /// ImageName
        ///
        /// </summary>
        public string ImageName
        {
            get { return strImageName; }
            set { strImageName = value; }
        }

        /// <summary>
        /// LocalPath
        ///
        /// </summary>
        public string LocalPath
        {
            get { return strLocalPath; }
            set { strLocalPath = value; }
        }

        /// <summary>
        /// UrlPath
        ///
        /// </summary>
        public string UrlPath
        {
            get { return strUrlPath; }
            set { strUrlPath = value; }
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
        /// ImageNameChar
        ///
        /// </summary>
        public string ImageNameChar
        {
            get { return strImageNameChar; }
            set { strImageNameChar = value; }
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

        ///
        /// </summary>
        public string CreatedUserName
        {
            get { return strCreatedUserName; }
            set { strCreatedUserName = value; }
        }

        /// <summary>
        /// UpdatedUserName
        ///
        /// </summary>
        public string UpdatedUserName
        {
            get { return strUpdatedUserName; }
            set { strUpdatedUserName = value; }
        }

        /// <summary>
        /// DeletedUserName
        ///
        /// </summary>
        public string DeletedUserName
        {
            get { return strDeletedUserName; }
            set { strDeletedUserName = value; }
        }
        #endregion

        #region Column Names

        public const String colImageID = "ImageID";
        public const String colProductID = "ProductID";
        public const String colQuantityUnitID = "QuantityUnitID";
        public const String colImageName = "ImageName";
        public const String colLocalPath = "LocalPath";
        public const String colUrlPath = "UrlPath";
        public const String colDescription = "Description";
        public const String colImageNameChar = "ImageNameChar";
        public const String colIsActive = "IsActive";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colCreatedUserName = "CreatedUserName";
        public const String colUpdatedUserName = "UpdatedUserName";
        public const String colDeletedUserName = "DeletedUserName";
        #endregion


    }
}
