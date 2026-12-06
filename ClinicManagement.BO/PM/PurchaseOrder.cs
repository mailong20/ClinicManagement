using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.PM
{
    public partial class PurchaseOrder
    {
        #region Member Variables

        private string strPurchaseOrderID = string.Empty;
        private DateTime dteOrderDate;
        private DateTime? dteEstimatedTimeOfDeli; //ESTIMATEDTIMEOFDELI
        private int intCustomerID = 0;
        private string strCustomerName = string.Empty;
        private string strCustomerPhone = string.Empty;
        private string strCustomerAddress = string.Empty;
        private string strDescription = string.Empty;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private string strReasonDeleted = string.Empty;
        private int intStoreID = 0;
        private int intVATTypeID = -1;
        private decimal decVAT = 0;
        private decimal decDiscountPercent = 0;
        private decimal decDiscount = 0;
        private decimal decSurcharge = 0;
        private decimal decAmount = 0;
        private decimal decDiscountAmount = 0;
        private decimal decVATAmount = 0;
        private decimal decTotalAmount = 0;
        private decimal decPaid = 0;
        private string strVoucherNo = string.Empty;
        private List<PurchaseOrderDetail> _lstPurchaseOrderDetail = null;
        private BO.ACC.Voucher _voucher = null;
        #endregion

        #region Properties

        public List<PurchaseOrderDetail> PurchaseOrderDetailList
        {
            get { return _lstPurchaseOrderDetail; }
            set { _lstPurchaseOrderDetail = value; }
        }

        public BO.ACC.Voucher ACCVoucher
        {
            get { return _voucher; }
            set { _voucher = value; }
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
        /// OrderDate
        ///
        /// </summary>
        public DateTime OrderDate
        {
            get { return dteOrderDate; }
            set { dteOrderDate = value; }
        }

        /// <summary>
        /// EstimatedTimeOfDeli
        ///
        /// </summary>
        public DateTime? EstimatedTimeOfDeli
        {
            get { return dteEstimatedTimeOfDeli; }
            set { dteEstimatedTimeOfDeli = value; }
        }
        /// <summary>
        /// StoreID
        ///
        /// </summary>
        public int StoreID
        {
            get { return intStoreID; }
            set { intStoreID = value; }
        }

        /// <summary>
        /// VoucherNo
        ///
        /// </summary>
        public string VoucherNo
        {
            get { return strVoucherNo; }
            set { strVoucherNo = value; }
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
        /// VAT
        ///
        /// </summary>
        public decimal VAT
        {
            get { return decVAT; }
            set { decVAT = value; }
        }

        /// <summary>
        /// DiscountPercent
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
        /// Surcharge
        ///
        /// </summary>
        public decimal Surcharge
        {
            get { return decSurcharge; }
            set { decSurcharge = value; }
        }

        /// <summary>
        /// Amount
        ///
        /// </summary>
        public decimal Amount
        {
            get { return decAmount; }
            set { decAmount = value; }
        }

        /// <summary>
        /// DiscountAmount
        ///
        /// </summary>
        public decimal DiscountAmount
        {
            get { return decDiscountAmount; }
            set { decDiscountAmount = value; }
        }

        /// <summary>
        /// VATAmount
        ///
        /// </summary>
        public decimal VATAmount
        {
            get { return decVATAmount; }
            set { decVATAmount = value; }
        }

        /// <summary>
        /// TotalAmount
        ///
        /// </summary>
        public decimal TotalAmount
        {
            get { return decTotalAmount; }
            set { decTotalAmount = value; }
        }

        /// <summary>
        /// Paid
        ///
        /// </summary>
        public decimal Paid
        {
            get { return decPaid; }
            set { decPaid = value; }
        }

        public decimal Remain
        {
            get { return decTotalAmount - decPaid; }
            //set { decPaid = value; }
        }

        /// <summary>
        /// CustomerID
        ///
        /// </summary>
        public int CustomerID
        {
            get { return intCustomerID; }
            set { intCustomerID = value; }
        }

        /// <summary>
        /// CustomerName
        ///
        /// </summary>
        public string CustomerName
        {
            get { return strCustomerName; }
            set { strCustomerName = value; }
        }

        /// <summary>
        /// CustomerPhone
        ///
        /// </summary>
        public string CustomerPhone
        {
            get { return strCustomerPhone; }
            set { strCustomerPhone = value; }
        }

        /// <summary>
        /// CustomerAddress
        ///
        /// </summary>
        public string CustomerAddress
        {
            get { return strCustomerAddress; }
            set { strCustomerAddress = value; }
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
        /// ReasonDeleted
        ///
        /// </summary>
        public string ReasonDeleted
        {
            get { return strReasonDeleted; }
            set { strReasonDeleted = value; }
        }


        #endregion

        #region Column Names

        public const String colPurchaseOrderID = "PurchaseOrderID";
        public const String colOrderDate = "OrderDate";
        public const String colEstimatedTimeOfDeli = "EstimatedTimeOfDeli";
        public const String colCustomerID = "CustomerID";
        public const String colCustomerName = "CustomerName";
        public const String colCustomerPhone = "CustomerPhone";
        public const String colCustomerAddress = "CustomerAddress";
        public const String colDescription = "Description";
        public const String colStoreID = "StoreID";
        public const String colVATTypeID = "VATTypeID";
        public const String colVAT = "VAT";
        public const String colDiscountPercent = "DiscountPercent";
        public const String colDiscount = "Discount";
        public const String colSurcharge = "Surcharge";
        public const String colAmount = "Amount";
        public const String colDiscountAmount = "DiscountAmount";
        public const String colVATAmount = "VATAmount";
        public const String colTotalAmount = "TotalAmount";
        public const String colPaid = "Paid";

        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colReasonDeleted = "ReasonDeleted";
        public const String colVoucherNo = "VoucherNo";
        #endregion


    }
}
