using System;

namespace ClinicManagement.BO.MD
{
    public partial class ProductUnit
    {
        #region Member Variables

        private int intProductUnitID = 0;
        private int intProductID = 0;
        private int intQuantityUnitID = 0;
        private bool bolIsDefault = false;
        private decimal decRatio = 0;
        private string strBarCode = string.Empty;
        private decimal decSalePrice = 0;
        private decimal decSalePrice2 = 0;
        private decimal decSalePrice3 = 0;
        private decimal decSalePrice4 = 0;
        private decimal decSalePrice5 = 0;
        private decimal decCostPrice = 0;
        private decimal decInputPrice = 0;
        private decimal decWeight = 0;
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
        private string strQuantityUnitName = string.Empty;
        private string strProductCode = string.Empty;
        private string strProductName = string.Empty;
        private string strSubGroupName = string.Empty;
        private int intVatTypeID = -1;
        private decimal intVat = 0;
        #endregion

        #region Properties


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
        /// ProductName
        ///
        /// </summary>
        public string ProductName
        {
            get { return strProductName; }
            set { strProductName = value; }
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
        /// QuantityUnitID
        ///
        /// </summary>
        public int QuantityUnitID
        {
            get { return intQuantityUnitID; }
            set { intQuantityUnitID = value; }
        }

        /// <summary>
        /// IsDefault
        ///
        /// </summary>
        public bool IsDefault
        {
            get { return bolIsDefault; }
            set { bolIsDefault = value; }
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
        /// BarCode
        ///
        /// </summary>
        public string BarCode
        {
            get { return strBarCode; }
            set { strBarCode = value; }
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
        /// SalePrice2
        ///
        /// </summary>
        public decimal SalePrice2
        {
            get { return decSalePrice2; }
            set { decSalePrice2 = value; }
        }

        /// <summary>
        /// SalePrice3
        ///
        /// </summary>
        public decimal SalePrice3
        {
            get { return decSalePrice3; }
            set { decSalePrice3 = value; }
        }

        /// <summary>
        /// SalePrice4
        ///
        /// </summary>
        public decimal SalePrice4
        {
            get { return decSalePrice4; }
            set { decSalePrice4 = value; }
        }

        /// <summary>
        /// SalePrice5
        ///
        /// </summary>
        public decimal SalePrice5
        {
            get { return decSalePrice5; }
            set { decSalePrice5 = value; }
        }


        /// <summary>
        /// CostPrice
        /// </summary>
        public decimal CostPrice
        {
            get { return decCostPrice; }
            set { decCostPrice = value; }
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
        /// Weight
        ///
        /// </summary>
        public decimal Weight
        {
            get { return decWeight; }
            set { decWeight = value; }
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

        /// <summary>
        /// QuantityUnitName
        ///
        /// </summary>
        public string QuantityUnitName
        {
            get { return strQuantityUnitName; }
            set { strQuantityUnitName = value; }
        }

        /// <summary>
        /// VatTypeID
        ///
        /// </summary>
        public int VatTypeID
        {
            get { return intVatTypeID; }
            set { intVatTypeID = value; }
        }

        /// <summary>
        /// Vat
        ///
        /// </summary>
        public decimal Vat
        {
            get { return intVat; }
            set { intVat = value; }
        }

        #endregion

        #region Column Names

        public const String colProductUnitID = "ProductUnitID";
        public const String colProductID = "ProductID";
        public const String colQuantityUnitID = "QuantityUnitID";
        public const String colIsDefault = "IsDefault";
        public const String colRatio = "Ratio";
        public const String colBarCode = "BarCode";
        public const String colSalePrice = "SalePrice";
        public const String colSalePrice2 = "SalePrice2";
        public const String colSalePrice3 = "SalePrice3";
        public const String colSalePrice4 = "SalePrice4";
        public const String colSalePrice5 = "SalePrice5";
        public const String colInputPrice = "InputPrice";
        public const String colWeight = "Weight";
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
        public const String colQuantityUnitName = "QuantityUnitName";
        public const String colProductCode = "ProductCode";
        public const String colProductName = "ProductName";
        public const String colSubGroupName = "SubGroupName";
        #endregion


    }
}
