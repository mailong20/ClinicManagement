using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class PriceList
    {
        #region Member Variables

        private int intPriceListID = 0;
        private string strPriceListName = string.Empty;
        private DateTime dteFromDate;
        private DateTime dteToDate;
        private bool bolIsActive = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private bool bolIsDecreased = false;
        private bool bolIsDiscountPercent = false;
        private decimal decDiscount = 0;

        private string strCustomerGroupIDList = string.Empty;
        private string strJsonData = string.Empty;
        #endregion

        #region Properties


        /// <summary>
        /// PriceListID
        ///
        /// </summary>
        public int PriceListID
        {
            get { return intPriceListID; }
            set { intPriceListID = value; }
        }

        /// <summary>
        /// PriceListName
        ///
        /// </summary>
        public string PriceListName
        {
            get { return strPriceListName; }
            set { strPriceListName = value; }
        }

        /// <summary>
        /// FromDate
        ///
        /// </summary>
        public DateTime FromDate
        {
            get { return dteFromDate; }
            set { dteFromDate = value; }
        }

        /// <summary>
        /// ToDate
        ///
        /// </summary>
        public DateTime ToDate
        {
            get { return dteToDate; }
            set { dteToDate = value; }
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
        /// CustomerGroupIDList
        ///
        /// </summary>
        public string CustomerGroupIDList
        {
            get { return strCustomerGroupIDList; }
            set { strCustomerGroupIDList = value; }
        }
        
        /// <summary>
        /// CustomerGroupIDList
        ///
        /// </summary>
        public string JsonData
        {
            get { return strJsonData; }
            set { strJsonData = value; }
        }


        /// <summary>
        /// IsDecreased
        ///
        /// </summary>
        public bool IsDecreased
        {
            get { return bolIsDecreased; }
            set { bolIsDecreased = value; }
        }

        /// <summary>
        /// IsDiscountPercent
        ///
        /// </summary>
        public bool IsDiscountPercent
        {
            get { return bolIsDiscountPercent; }
            set { bolIsDiscountPercent = value; }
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


        #endregion

        #region Column Names

        public const String colPriceListID = "PriceListID";
        public const String colPriceListName = "PriceListName";
        public const String colFromDate = "FromDate";
        public const String colToDate = "ToDate";
        public const String colIsActive = "IsActive";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colCustomerGroupIDList = "CustomerGroupIDList";
        public const String colJsonData = "JsonData";
        public const String colIsDecreased = "IsDecreased";
        public const String colIsDiscountPercent = "IsDiscountPercent";
        public const String colDiscount = "Discount";
        #endregion

    }
}
