using System;

namespace ClinicManagement.BO.MD
{
    public partial class Customer
    {
        #region Member Variables

        private int intCustomerID = 0;
        private int intCustomerGroupID = 0;
        private string strCustomerCode = string.Empty;
        private string strCustomerCodeChar = string.Empty;
        private string strCustomerName = string.Empty;
        private string strCustomerNameChar = string.Empty;
        private string strCustomerPhone = string.Empty;
        private string strCustomerAddress = string.Empty;
        private string strCustomerAddressChar = string.Empty;
        private string strCustomerFax = string.Empty;
        private string strCustomerEmail = string.Empty;
        private int intPriceTypeID = 0;
        private string strCustomerNo = string.Empty;
        private decimal decBeginDebt = 0;
        private string strContactName = string.Empty;
        private string strContactNameChar = string.Empty;
        private string strCompanyName = string.Empty;
        private string strCompanyNameChar = string.Empty;
        private string strCustomerTaxID = string.Empty;
        private string strInvoiceAddress = string.Empty;
        private string strInvoiceAddressChar = string.Empty;
        private string strCustomerBankAccountID = string.Empty;
        private string strCustomerBankName = string.Empty;
        private string strCustomerGroupName = string.Empty;
        private decimal decMaxDebt = 0;
        private DateTime? dteBirthDay;
        private DateTime dteCreatedDate;
        private int intCreatedUser = 0;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsActive = false;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private int intLimitPaymentDate = 15;
        private bool bolIsCustomer = false;
        private bool bolIsVendor = false;
        private string strContactPhone = string.Empty;
        private string strDeliveryAddress = string.Empty;
        private int intGender = 1;
        private string strJob = string.Empty;
        private string strFacebook = string.Empty;
        private int intSalesUserID = 0;
        #endregion

        #region Properties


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
        /// CustomerGroupID
        ///
        /// </summary>
        public int CustomerGroupID
        {
            get { return intCustomerGroupID; }
            set { intCustomerGroupID = value; }
        }
        public int SalesUserID
        {
            get { return intSalesUserID; }
            set { intSalesUserID = value; }
        }
        /// <summary>
        /// CustomerCode
        ///
        /// </summary>
        public string CustomerCode
        {
            get { return strCustomerCode; }
            set { strCustomerCode = value; }
        }

        /// <summary>
        /// CustomerCodeChar
        ///
        /// </summary>
        public string CustomerCodeChar
        {
            get { return strCustomerCodeChar; }
            set { strCustomerCodeChar = value; }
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
        /// CustomerNameChar
        ///
        /// </summary>
        public string CustomerNameChar
        {
            get { return strCustomerNameChar; }
            set { strCustomerNameChar = value; }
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
        /// CustomerAddressChar
        ///
        /// </summary>
        public string CustomerAddressChar
        {
            get { return strCustomerAddressChar; }
            set { strCustomerAddressChar = value; }
        }

        /// <summary>
        /// CustomerFax
        ///
        /// </summary>
        public string CustomerFax
        {
            get { return strCustomerFax; }
            set { strCustomerFax = value; }
        }

        /// <summary>
        /// CustomerEmail
        ///
        /// </summary>
        public string CustomerEmail
        {
            get { return strCustomerEmail; }
            set { strCustomerEmail = value; }
        }

        /// <summary>
        /// PriceTypeID
        ///
        /// </summary>
        public int PriceTypeID
        {
            get { return intPriceTypeID; }
            set { intPriceTypeID = value; }
        }

        /// <summary>
        /// CustomerNo
        ///
        /// </summary>
        public string CustomerNo
        {
            get { return strCustomerNo; }
            set { strCustomerNo = value; }
        }

        /// <summary>
        /// BeginDebt
        ///
        /// </summary>
        public decimal BeginDebt
        {
            get { return decBeginDebt; }
            set { decBeginDebt = value; }
        }

        /// <summary>
        /// ContactName
        ///
        /// </summary>
        public string ContactName
        {
            get { return strContactName; }
            set { strContactName = value; }
        }

        /// <summary>
        /// ContactNameChar
        ///
        /// </summary>
        public string ContactNameChar
        {
            get { return strContactNameChar; }
            set { strContactNameChar = value; }
        }

        /// <summary>
        /// CompanyName
        ///
        /// </summary>
        public string CompanyName
        {
            get { return strCompanyName; }
            set { strCompanyName = value; }
        }

        /// <summary>
        /// CompanyNameChar
        ///
        /// </summary>
        public string CompanyNameChar
        {
            get { return strCompanyNameChar; }
            set { strCompanyNameChar = value; }
        }

        /// <summary>
        /// CustomerTaxID
        ///
        /// </summary>
        public string CustomerTaxID
        {
            get { return strCustomerTaxID; }
            set { strCustomerTaxID = value; }
        }

        /// <summary>
        /// CustomerTaxID
        ///
        /// </summary>
        public string CustomerGroupName
        {
            get { return strCustomerGroupName; }
            set { strCustomerGroupName = value; }
        }

        /// <summary>
        /// InvoiceAddress
        ///
        /// </summary>
        public string InvoiceAddress
        {
            get { return strInvoiceAddress; }
            set { strInvoiceAddress = value; }
        }

        /// <summary>
        /// InvoiceAddressChar
        ///
        /// </summary>
        public string InvoiceAddressChar
        {
            get { return strInvoiceAddressChar; }
            set { strInvoiceAddressChar = value; }
        }

        /// <summary>
        /// CustomerBankAccountID
        ///
        /// </summary>
        public string CustomerBankAccountID
        {
            get { return strCustomerBankAccountID; }
            set { strCustomerBankAccountID = value; }
        }

        /// <summary>
        /// CustomerBankName
        ///
        /// </summary>
        public string CustomerBankName
        {
            get { return strCustomerBankName; }
            set { strCustomerBankName = value; }
        }

        /// <summary>
        /// MaxDebt
        ///
        /// </summary>
        public decimal MaxDebt
        {
            get { return decMaxDebt; }
            set { decMaxDebt = value; }
        }

        /// <summary>
        /// BirthDay
        ///
        /// </summary>
        public DateTime? BirthDay
        {
            get { return dteBirthDay; }
            set { dteBirthDay = value; }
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
        /// CreatedUser
        ///
        /// </summary>
        public int CreatedUser
        {
            get { return intCreatedUser; }
            set { intCreatedUser = value; }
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
        /// IsActive
        ///
        /// </summary>
        public bool IsActive
        {
            get { return bolIsActive; }
            set { bolIsActive = value; }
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
        /// LimitPaymentDate
        ///
        /// </summary>
        public int LimitPaymentDate
        {
            get { return intLimitPaymentDate; }
            set { intLimitPaymentDate = value; }
        }

        /// <summary>
        /// IsCustomer
        ///
        /// </summary>
        public bool IsCustomer
        {
            get { return bolIsCustomer; }
            set { bolIsCustomer = value; }
        }

        /// <summary>
        /// IsVendor
        ///
        /// </summary>
        public bool IsVendor
        {
            get { return bolIsVendor; }
            set { bolIsVendor = value; }
        }


        /// <summary>
        /// ContactPhone
        ///
        /// </summary>
        public string ContactPhone
        {
            get { return strContactPhone; }
            set { strContactPhone = value; }
        }

        /// <summary>
        /// DeliveryAddress
        ///
        /// </summary>
        public string DeliveryAddress
        {
            get { return strDeliveryAddress; }
            set { strDeliveryAddress = value; }
        }

        /// <summary>
        /// Gender
        ///
        /// </summary>
        public int Gender
        {
            get { return intGender; }
            set { intGender = value; }
        }

        /// <summary>
        /// Job
        ///
        /// </summary>
        public string Job
        {
            get { return strJob; }
            set { strJob = value; }
        }

        /// <summary>
        /// Facebook
        ///
        /// </summary>
        public string Facebook
        {
            get { return strFacebook; }
            set { strFacebook = value; }
        }
        #endregion

        #region Column Names

        public const String colCustomerID = "CustomerID";
        public const String colCustomerGroupID = "CustomerGroupID";
        public const String colCustomerCode = "CustomerCode";
        public const String colCustomerCodeChar = "CustomerCodeChar";
        public const String colCustomerName = "CustomerName";
        public const String colCustomerNameChar = "CustomerNameChar";
        public const String colCustomerPhone = "CustomerPhone";
        public const String colCustomerAddress = "CustomerAddress";
        public const String colCustomerAddressChar = "CustomerAddressChar";
        public const String colCustomerFax = "CustomerFax";
        public const String colCustomerEmail = "CustomerEmail";
        public const String colPriceTypeID = "PriceTypeID";
        public const String colCustomerNo = "CustomerNo";
        public const String colBeginDebt = "BeginDebt";
        public const String colContactName = "ContactName";
        public const String colContactNameChar = "ContactNameChar";
        public const String colCompanyName = "CompanyName";
        public const String colCompanyNameChar = "CompanyNameChar";
        public const String colCustomerTaxID = "CustomerTaxID";
        public const String colInvoiceAddress = "InvoiceAddress";
        public const String colInvoiceAddressChar = "InvoiceAddressChar";
        public const String colCustomerBankAccountID = "CustomerBankAccountID";
        public const String colCustomerBankName = "CustomerBankName";
        public const String colMaxDebt = "MaxDebt";
        public const String colBirthDay = "BirthDay";
        public const String colCreatedDate = "CreatedDate";
        public const String colCreatedUser = "CreatedUser";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsActive = "IsActive";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colLimitPaymentDate = "LimitPaymentDate";
        public const String colIsCustomer = "IsCustomer";
        public const String colIsVendor = "IsVendor";
        public const String colContactPhone = "ContactPhone";
        public const String colDeliveryAddress = "DeliveryAddress";
        public const String colGender = "Gender";
        public const String colJob = "Job";
        public const String colFacebook = "Facebook";
        public const String colSalesUserID = "SalesUserID";
        public const String colCustomerGroupName = "CustomerGroupName";

        #endregion
    }
}
