using System;
using System.Collections.Generic;
namespace ClinicManagement.BO.PM
{
    public partial class OutputVoucher
    {
        #region Member Variables

        private string strOutputVoucherID = string.Empty;
        private DateTime dteOutputDate;
        private int intOutputTypeID = 0;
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
        private decimal decPaidOff = 0;
        private decimal decCostTransfer = 0; // phí cố định
        private decimal decPaymentFee = 0; // phí thanh toán
        private string strQuoteVoucherID = string.Empty;
        private int intSalesUserID = 0;
        private string strSalesUserName = string.Empty;
        private string strVoucherNo = string.Empty;
        private string strCreatedUserName = string.Empty;
        private string strUpdatedUserName = string.Empty;
        private string strDeletedUserName = string.Empty;
        private string strCustomerGroupCode = string.Empty;
        private int intOutputStatusID = 0;
        private string strLoadingTeam = string.Empty;
        private string strLicensePlate = string.Empty;
        private string strPaymentMethod = "TM";
        private List<OutputVoucherDetail> _lstOutputVoucherDetail = null;
        private BO.ACC.Voucher _voucher = null;
        private BO.PM.InputVoucher _inputVoucher = null;

        private int intOutputType = 0;
        #endregion

        #region Properties

        /// <summary>
        /// OutputType
        ///
        /// </summary>
        public int OutputType
        {
            get { return intOutputType; }
            set { intOutputType = value; }
        }


        public List<OutputVoucherDetail> OutputVoucherDetailList
        {
            get { return _lstOutputVoucherDetail; }
            set { _lstOutputVoucherDetail = value; }
        }

        public BO.ACC.Voucher ACCVoucher
        {
            get { return _voucher; }
            set { _voucher = value; }
        }

        public BO.PM.InputVoucher InputVoucher
        {
            get { return _inputVoucher; }
            set { _inputVoucher = value; }
        }

        /// <summary>
        /// CustomerGroupCode
        ///
        /// </summary>
        public string CustomerGroupCode
        {
            get { return strCustomerGroupCode; }
            set { strCustomerGroupCode = value; }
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
        /// QuoteVoucherID
        ///
        /// </summary>
        public string QuoteVoucherID
        {
            get { return strQuoteVoucherID; }
            set { strQuoteVoucherID = value; }
        }

        /// <summary>
        /// CostTransfer
        ///
        /// </summary>
        public decimal CostTransfer
        {
            get { return decCostTransfer; }
            set { decCostTransfer = value; }
        }

        public decimal PaymentFee
        {
            get { return decPaymentFee; }
            set { decPaymentFee = value; }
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
        /// LoadingTeam
        ///
        /// </summary>
        public string LoadingTeam
        {
            get { return strLoadingTeam; }
            set { strLoadingTeam = value; }
        }

        /// <summary>
        /// LicensePlate
        ///
        /// </summary>
        public string LicensePlate
        {
            get { return strLicensePlate; }
            set { strLicensePlate = value; }
        }



        /// <summary>
        /// OutputDate
        ///
        /// </summary>
        public DateTime OutputDate
        {
            get { return dteOutputDate; }
            set { dteOutputDate = value; }
        }

        /// <summary>
        /// OutputTypeID
        ///
        /// </summary>
        public int OutputTypeID
        {
            get { return intOutputTypeID; }
            set { intOutputTypeID = value; }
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

        /// <summary>
        /// PaidOff
        ///
        /// </summary>
        public decimal PaidOff
        {
            get { return decPaidOff; }
            set { decPaidOff = value; }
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


        public int SalesUserID
        {
            get { return intSalesUserID; }
            set { intSalesUserID = value; }
        }

        public string SalesUserName
        {
            get { return strSalesUserName; }
            set { strSalesUserName = value; }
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
        /// UpdatedUser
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
        /// OutputStatusID
        ///
        /// </summary>
        public int OutputStatusID
        {
            get { return intOutputStatusID; }
            set { intOutputStatusID = value; }
        }

        /// <summary>
        /// PaymentMethod
        ///
        /// </summary>
        public string PaymentMethod
        {
            get { return strPaymentMethod; }
            set { strPaymentMethod = value; }
        }
        #endregion

        #region Column Names

        public const String colOutputVoucherID = "OutputVoucherID";
        public const String colOutputDate = "OutputDate";
        public const String colOutputTypeID = "OutputTypeID";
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
        public const String colPaidOff = "PaidOff";
        public const String colQuoteVoucherID = "QuoteVoucherID";
        public const String colLoadingTeam = "LoadingTeam";
        public const String colLicensePlate = "LicensePlate";

        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colReasonDeleted = "ReasonDeleted";
        public const String colSalesUserID = "SalesUserID";
        public const String colSalesUserName = "SalesUserName";

        public const String colCreatedUserName = "CreatedUserName";
        public const String colUpdatedUserName = "UpdatedUserName";
        public const String colDeletedUserName = "DeletedUserName";
        public const String colCostTransfer = "CostTransfer";
        public const String colPaymentFee = "PaymentFee";
        public const String colOutputStatusID = "OutputStatusID";
        public const String colVoucherNo = "VoucherNo";
        public const String colCustomerGroupCode = "CustomerGroupCode";
        public const String colPaymentMethod = "PaymentMethod";
        public const String colOutputType = "OutputType";
        #endregion


    }
}
