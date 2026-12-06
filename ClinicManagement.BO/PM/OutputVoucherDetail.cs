using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.PM
{
    public partial class OutputVoucherDetail
    {
        #region Member Variables

        private string strOutputVoucherDetailID = string.Empty;
        private string strOutputVoucherID = string.Empty;
        private string strProductStoreID = string.Empty;
        private int intProductUnitID = 0;
        private bool bolIsPromotion = false;
        private decimal decCostPrice = 0;
        private decimal decQuantity = 0;
        private decimal decOldQuantity = 0;
        private decimal decSalePrice = 0;
        private decimal decDiscountPercent = 0;
        private decimal decDiscount = 0;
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
        private int intOrderIndex = 0;
        private string strBarCode = string.Empty;
        private decimal decNewPrice = 0;
        #endregion

        #region Properties
        /// <summary>
        /// OldQuantity
        ///
        /// </summary>
        public decimal OldQuantity
        {
            get { return decOldQuantity; }
            set { decOldQuantity = value; }
        }


        /// <summary>
        /// NewPrice
        ///
        /// </summary>
        public decimal NewPrice
        {
            get { return decNewPrice; }
            set { decNewPrice = value; }
        }
        /// <summary>
        /// BarCode
        ///
        /// </summary>
        public string BarCode
        {
            get { return strBarCode; }
            set { strBarCode = value; }
        }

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
        /// OutputVoucherDetailID
        ///
        /// </summary>
        public string OutputVoucherDetailID
        {
            get { return strOutputVoucherDetailID; }
            set { strOutputVoucherDetailID = value; }
        }

        /// <summary>
        /// OutputVoucherID
        ///
        /// </summary>
        public string OutputVoucherID
        {
            get { return strOutputVoucherID; }
            set { strOutputVoucherID = value; }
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
        /// IsPromotion
        ///
        /// </summary>
        public bool IsPromotion
        {
            get { return bolIsPromotion; }
            set { bolIsPromotion = value; }
        }

        /// <summary>
        /// CostPrice
        ///
        /// </summary>
        public decimal CostPrice
        {
            get { return decCostPrice; }
            set { decCostPrice = value; }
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
        /// SalePrice
        ///
        /// </summary>
        public decimal SalePrice
        {
            get { return decSalePrice; }
            set { decSalePrice = value; }
        }

        /// <summary>
        /// SalePrice
        ///
        /// </summary>
        public decimal DiscountPercent
        {
            get { return decDiscountPercent; }
            set { decDiscountPercent = value; }
        }

        /// <summary>
        /// Discount
        ///
        /// </summary>
        public decimal Discount
        {
            get { return decDiscount; }
            set { decDiscount = value; }
        }

        /// <summary>
        /// SalePrice
        ///
        /// </summary>
        public decimal VAT
        {
            get { return decVAT; }
            set { decVAT = value; }
        }

        ///// <summary>
        ///// TotalAmount
        /////
        ///// </summary>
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
                    SalePrice * Quantity * (100 - DiscountPercent) / 100,
                    0,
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
        public const String colNewPrice = "NewPrice";
        public const String colOutputVoucherDetailID = "OutputVoucherDetailID";
        public const String colOutputVoucherID = "OutputVoucherID";
        public const String colProductUnitID = "ProductUnitID";
        public const String colVATTypeID = "VATTypeID";
        public const String colVAT = "VAT";
        public const String colRatio = "Ratio";
        public const String colProductStoreID = "ProductStoreID";
        public const String colQuantity = "Quantity";
        public const String colSalePrice = "SalePrice";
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
        public const String colIsPromotion = "IsPromotion";
        public const String colCostPrice = "CostPrice";
        public const String colDiscount = "Discount";
        public const String colOrderIndex = "OrderIndex";
        public const String colBarCode = "BarCode";
        public const String colOldQuantity = "OldQuantity";
        #endregion

    }
}
