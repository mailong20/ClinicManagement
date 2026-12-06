using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.ACC
{
    public partial class Voucher
    {
        #region Member Variables
        private string strPaymentMethod = "TM";
        private string strVoucherID = string.Empty;
        private int intVoucherTypeID = 0;
        private DateTime dteVoucherDate;
        private int intStoreID = 0;
        private int intSerialNo = 0;
        private string strPayer = string.Empty;
        private string strPayerChar = string.Empty;
        private int intIsSpend = 1; // 1_Phiếu thu; -1_Phiếu chi
        private string strAddress = string.Empty;
        private string strPayFor = string.Empty;
        private string strPayForChar = string.Empty;
        private decimal decAmount = 0;
        private string strInCluding = string.Empty;
        private string strDocuments = string.Empty;
        private string strDebitAccount = string.Empty;
        private string strCreditAccount = string.Empty;
        private string strExchangeRate = string.Empty;
        private string strConvertTo = string.Empty;
        private string strDescription = string.Empty;
        private int intCustomerID = 0;
        private int intCashier = 0;
        private string strCashierName = string.Empty;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private string strReasonDeleted = string.Empty;
        private string strExecutiveDirector = string.Empty;
        private string strChiefAccountant = string.Empty;
        private string strRelatedVoucherID = string.Empty;

        private List<VoucherDetail> _lstVoucherDetail = null;
        #endregion

        #region Properties
        /// <summary>
        /// PaymentMethod
        ///
        /// </summary>
        public string PaymentMethod
        {
            get { return strPaymentMethod; }
            set { strPaymentMethod = value; }
        }


        public List<VoucherDetail> VoucherDetailList
        {
            get { return _lstVoucherDetail; }
            set { _lstVoucherDetail = value; }
        }

        /// <summary>
        /// VoucherID
        ///
        /// </summary>
        public string VoucherID
        {
            get { return strVoucherID; }
            set { strVoucherID = value; }
        }

        /// <summary>
        /// VoucherDate
        ///
        /// </summary>
        public DateTime VoucherDate
        {
            get { return dteVoucherDate; }
            set { dteVoucherDate = value; }
        }


        /// <summary>
        /// RelatedVoucherID
        ///
        /// </summary>
        public string RelatedVoucherID
        {
            get { return strRelatedVoucherID; }
            set { strRelatedVoucherID = value; }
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
        /// StoreID
        ///
        /// </summary>
        public int SerialNo
        {
            get { return intSerialNo; }
            set { intSerialNo = value; }
        }
        
        /// <summary>
        /// Payer
        ///
        /// </summary>
        public string Payer
        {
            get { return strPayer; }
            set { strPayer = value; }
        }

        /// <summary>
        /// PayerChar
        ///
        /// </summary>
        public string PayerChar
        {
            get { return strPayerChar; }
            set { strPayerChar = value; }
        }

        /// <summary>
        /// IsSpend
        /// 1_Phiếu thu; -1_Phiếu chi
        /// </summary>
        public int IsSpend
        {
            get { return intIsSpend; }
            set { intIsSpend = value; }
        }

        /// <summary>
        /// Address
        ///
        /// </summary>
        public string Address
        {
            get { return strAddress; }
            set { strAddress = value; }
        }

        /// <summary>
        /// PayFor
        ///
        /// </summary>
        public string PayFor
        {
            get { return strPayFor; }
            set { strPayFor = value; }
        }

        /// <summary>
        /// PayForChar
        ///
        /// </summary>
        public string PayForChar
        {
            get { return strPayForChar; }
            set { strPayForChar = value; }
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
        /// InCluding
        ///
        /// </summary>
        public string InCluding
        {
            get { return strInCluding; }
            set { strInCluding = value; }
        }

        /// <summary>
        /// Documents
        ///
        /// </summary>
        public string Documents
        {
            get { return strDocuments; }
            set { strDocuments = value; }
        }

        /// <summary>
        /// Debit
        ///
        /// </summary>
        public string DebitAccount
        {
            get { return strDebitAccount; }
            set { strDebitAccount = value; }
        }

        /// <summary>
        /// Credit
        ///
        /// </summary>
        public string CreditAccount
        {
            get { return strCreditAccount; }
            set { strCreditAccount = value; }
        }

        /// <summary>
        /// ExchangeRate
        ///
        /// </summary>
        public string ExchangeRate
        {
            get { return strExchangeRate; }
            set { strExchangeRate = value; }
        }

        /// <summary>
        /// ConvertTo
        ///
        /// </summary>
        public string ConvertTo
        {
            get { return strConvertTo; }
            set { strConvertTo = value; }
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
        /// CustomerID
        ///
        /// </summary>
        public int CustomerID
        {
            get { return intCustomerID; }
            set { intCustomerID = value; }
        }

        /// <summary>
        /// Cashier
        ///
        /// </summary>
        public int Cashier
        {
            get { return intCashier; }
            set { intCashier = value; }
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

        /// <summary>
        /// CashierName
        ///
        /// </summary>
        public string CashierName
        {
            get { return strCashierName; }
            set { strCashierName = value; }
        }

        /// <summary>
        /// ExecutiveDirector
        ///
        /// </summary>
        public string ExecutiveDirector
        {
            get { return strExecutiveDirector; }
            set { strExecutiveDirector = value; }
        }

        /// <summary>
        /// ChiefAccountant
        ///
        /// </summary>
        public string ChiefAccountant
        {
            get { return strChiefAccountant; }
            set { strChiefAccountant = value; }
        }

        /// <summary>
        /// VoucherTypeID
        ///
        /// </summary>
        public int VoucherTypeID
        {
            get { return intVoucherTypeID; }
            set { intVoucherTypeID = value; }
        }

        #endregion

        #region Column Names

        public const String colVoucherID = "VoucherID";
        public const String colSerialNo = "SerialNo";
        public const String colVoucherDate = "VoucherDate";
        public const String colStoreID = "StoreID";
        public const String colPayer = "Payer";
        public const String colPayerChar = "PayerChar";
        public const String colIsSpend = "IsSpend";
        public const String colAddress = "Address";
        public const String colPayFor = "PayFor";
        public const String colPayForChar = "PayForChar";
        public const String colAmount = "Amount";
        public const String colInCluding = "InCluding";
        public const String colDocuments = "Documents";
        public const String colDebitAccount = "DebitAccount";
        public const String colCreditAccount = "CreditAccount";
        public const String colExchangeRate = "ExchangeRate";
        public const String colConvertTo = "ConvertTo";
        public const String colDescription = "Description";
        public const String colCustomerID = "CustomerID";
        public const String colCashier = "Cashier";
        public const String colCashierName = "CashierName";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colReasonDeleted = "ReasonDeleted";
        public const String colExecutiveDirector = "ExecutiveDirector";
        public const String colChiefAccountant = "ChiefAccountant";
        public const String colVoucherTypeID = "VoucherTypeID";
        public const String colRelatedVoucherID = "RelatedVoucherID";
        public const String colPaymentMethod = "PaymentMethod";
        
        #endregion


    }
}
