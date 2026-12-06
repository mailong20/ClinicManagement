using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.PM
{
    public partial class PurchaseOrderDetail
    {
        #region Member Variables

        private string strPurchaseOrderDetailID = string.Empty;
        private string strPurchaseOrderID = string.Empty;
        private string strProductStoreID = string.Empty;
        private int intProductUnitID = 0;
        private decimal decQuantity = 0;
        private decimal decInputPrice = 0;
        private decimal decDiscountPercent = 0;
        private decimal decVAT = 0;
        private int intVATTypeID = 0;
        private decimal decRatio = 0;
        private decimal decTotalAmount = 0;
        private string strDescription = string.Empty;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private string strProductCode = string.Empty;
        private string strProductName = string.Empty;
        private string strQuantityUnitName = string.Empty;

        #endregion

        #region Properties


        /// <summary>
        /// PurchaseOrderDetailID
        ///
        /// </summary>
        public string PurchaseOrderDetailID
        {
            get { return strPurchaseOrderDetailID; }
            set { strPurchaseOrderDetailID = value; }
        }

        /// <summary>
        /// PurchaseOrderID
        ///
        /// </summary>
        public string PurchaseOrderID
        {
            get { return strPurchaseOrderID; }
            set { strPurchaseOrderID = value; }
        }

        /// <summary>
        /// VATTypeID
        ///
        /// </summary>
        public int VATTypeID
        {
            get { return intVATTypeID; }
            set { intVATTypeID = value; }
        }

        /// <summary>
        /// Ratio
        ///
        /// </summary>
        public decimal Ratio
        {
            get { return decRatio; }
            set { decRatio = value; }
        }

        /// <summary>
        /// ProductStoreID
        ///
        /// </summary>
        public string ProductStoreID
        {
            get { return strProductStoreID; }
            set { strProductStoreID = value; }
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
        /// Quantity
        ///
        /// </summary>
        public decimal Quantity
        {
            get { return decQuantity; }
            set { decQuantity = value; }
        }

        /// <summary>
        /// InputPrice
        ///
        /// </summary>
        public decimal InputPrice
        {
            get { return decInputPrice; }
            set { decInputPrice = value; }
        }

        /// <summary>
        /// InputPrice
        ///
        /// </summary>
        public decimal DiscountPercent
        {
            get { return decDiscountPercent; }
            set { decDiscountPercent = value; }
        }

        /// <summary>
        /// InputPrice
        ///
        /// </summary>
        public decimal VAT
        {
            get { return decVAT; }
            set { decVAT = value; }
        }

        /// <summary>
        /// TotalAmount
        ///
        /// </summary>
        //public decimal TotalAmount
        //{
        //    get { return decTotalAmount; }
        //    set { decTotalAmount = value; }
        //}

        public decimal TotalAmount
        {
            get
            {
                return Math.Round(
                    InputPrice * Quantity * (100 - DiscountPercent) / 100,
                    4,
                    MidpointRounding.AwayFromZero
                );
            }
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
        /// ProductCode
        ///
        /// </summary>
        public string ProductCode
        {
            get { return strProductCode; }
            set { strProductCode = value; }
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
        /// QuantityUnitName
        ///
        /// </summary>
        public string QuantityUnitName
        {
            get { return strQuantityUnitName; }
            set { strQuantityUnitName = value; }
        }

        #endregion

        #region Column Names

        public const String colPurchaseOrderDetailID = "PurchaseOrderDetailID";
        public const String colPurchaseOrderID = "PurchaseOrderID";
        public const String colProductUnitID = "ProductUnitID";
        public const String colVATTypeID = "VATTypeID";
        public const String colVAT = "VAT";
        public const String colRatio = "Ratio";
        public const String colProductStoreID = "ProductStoreID";
        public const String colQuantity = "Quantity";
        public const String colInputPrice = "InputPrice";
        public const String colDiscountPercent = "DiscountPercent";
        public const String colTotalAmount = "TotalAmount";
        public const String colDescription = "Description";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colProductCode = "ProductCode";
        public const String colProductName = "ProductName";
        public const String colQuantityUnitName = "QuantityUnitName";

        #endregion

    }
}
