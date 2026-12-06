using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class CampaignDetail
    {
        #region Member Variables

        private int intCampaignDetailID = 0;
        private int intCampaignID = 0;
        private int intProductUnitID = 0;
        private decimal decSalePrice = 0;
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
        private string strProductName = string.Empty;
        private int intProductID = 0;
        private string strProductCode = string.Empty;
        private string strQuantityUnitName = string.Empty;
        
        #endregion

        #region Properties


        /// <summary>
        /// CampaignDetailID
        ///
        /// </summary>
        public int CampaignDetailID
        {
            get { return intCampaignDetailID; }
            set { intCampaignDetailID = value; }
        }

        /// <summary>
        /// CampaignID
        ///
        /// </summary>
        public int CampaignID
        {
            get { return intCampaignID; }
            set { intCampaignID = value; }
        }

        /// <summary>
        /// ProductUnitID
        ///
        /// </summary>
        public int ProductUnitID
        {
            get { return intProductUnitID; }
            set { intProductUnitID = value; }
        }

        /// <summary>
        /// ProductUnitID
        ///
        /// </summary>
        public string ProductName
        {
            get { return strProductName; }
            set { strProductName = value; }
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
        /// ProductCode
        ///
        /// </summary>
        public string ProductCode
        {
            get { return strProductCode; }
            set { strProductCode = value; }
        }

        /// <summary>
        /// ProductUnitID
        ///
        /// </summary>
        public string QuantityUnitName
        {
            get { return strQuantityUnitName; }
            set { strQuantityUnitName = value; }
        }

        /// <summary>
        /// SalePrice
        ///
        /// </summary>
        public decimal SalePrice
        {
            get { return decSalePrice; }
            set { decSalePrice = value; }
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

        /// <summary>
        /// CreatedUserName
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

        public const String colCampaignDetailID = "CampaignDetailID";
        public const String colCampaignID = "CampaignID";
        public const String colProductUnitID = "ProductUnitID";
        public const String colSalePrice = "SalePrice";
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
        public const String colProductName = "ProductName";
        public const String colProductCode = "ProductCode";
        public const String colProductID = "ProductID";
        public const String colQuantityUnitName = "QuantityUnitName";
        #endregion


    }
}
