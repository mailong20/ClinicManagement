using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.SM
{
    public partial class SaleOrderDetail
    {
        #region Member Variables

        private string strSaleOrderDetailID = string.Empty;
        private string strSaleOrderID = string.Empty;
        private int intProductUnitID = 0;
        private string strProductName = string.Empty;
        private decimal decQuantity = 0;
        private decimal decSalePrice = 0;
        private string strDescription = string.Empty;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private string strQuantityUnitName = string.Empty;
        private int intCampaignID = 0;
        private int intOrderIndex = 0;
        #endregion

        #region Properties
        /// <summary>
        /// OrderIndex
        ///
        /// </summary>
        public int OrderIndex
        {
            get { return intOrderIndex; }
            set { intOrderIndex = value; }
        }


        /// <summary>
        /// SaleOrderDetailID
        ///
        /// </summary>
        public string SaleOrderDetailID
        {
            get { return strSaleOrderDetailID; }
            set { strSaleOrderDetailID = value; }
        }

        /// <summary>
        /// SaleOrderID
        ///
        /// </summary>
        public string SaleOrderID
        {
            get { return strSaleOrderID; }
            set { strSaleOrderID = value; }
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
        /// ProductName
        ///
        /// </summary>
        public string ProductName
        {
            get { return strProductName; }
            set { strProductName = value; }
        }

        /// <summary>
        /// Quantity
        ///
        /// </summary>
        public decimal Quantity
        {
            get { return decQuantity; }
            set { decQuantity = value; }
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
        /// Description
        ///
        /// </summary>
        public string Description
        {
            get { return strDescription; }
            set { strDescription = value; }
        }

        /// <summary>
        /// Description
        ///
        /// </summary>
        public string QuantityUnitName
        {
            get { return strQuantityUnitName; }
            set { strQuantityUnitName = value; }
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
        /// CampaignID
        ///
        /// </summary>
        public int CampaignID
        {
            get { return intCampaignID; }
            set { intCampaignID = value; }
        }
        #endregion

        #region Column Names

        public const String colSaleOrderDetailID = "SaleOrderDetailID";
        public const String colSaleOrderID = "SaleOrderID";
        public const String colProductUnitID = "ProductUnitID";
        public const String colProductName = "ProductName";
        public const String colQuantity = "Quantity";
        public const String colQuantityUnitName = "QuantityUnitName";
        public const String colSalePrice = "SalePrice";
        public const String colDescription = "Description";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colCampaignID = "CampaignID";
        public const String colOrderIndex = "OrderIndex";
        #endregion


    }
}
