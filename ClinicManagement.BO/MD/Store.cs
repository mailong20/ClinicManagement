using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class Store
    {
        #region Member Variables

        private int intStoreID = 0;
        private string strStoreCode = string.Empty;
        private string strStoreName = string.Empty;
        private string strStoreShortName = string.Empty;
        private string strStoreNameChar = string.Empty;
        private string strStoreInfo = string.Empty;
        private string strStorePhone = string.Empty;
        private string strFax = string.Empty;
        private string strStoreAddress = string.Empty;
        private string strEmail = string.Empty;
        private string strWebsite = string.Empty;
        private string strBankAccountID = string.Empty;
        private string strBankName = string.Empty;
        private string strManagerName = string.Empty;
        private string strChiefAccountantName = string.Empty;
        private string strCompanyName = string.Empty;
        private string strTaxID = string.Empty;
        private string strInvoiceAddress = string.Empty;
        private string strCompanyPhone = string.Empty;
        private bool bolIsActive = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private Byte[] byteLogo = null;
        private string strSalesAccountant = string.Empty;
        private string strStorekeeper1 = string.Empty;
        private string strStorekeeper2 = string.Empty;
        #endregion

        #region Properties

        /// <summary>
        /// CompanyPhone
        ///
        /// </summary>
        public string CompanyPhone
        {
            get { return strCompanyPhone; }
            set { strCompanyPhone = value; }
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
        /// StoreCode
        ///
        /// </summary>
        public string StoreCode
        {
            get { return strStoreCode; }
            set { strStoreCode = value; }
        }

        /// <summary>
        /// StoreName
        ///
        /// </summary>
        public string StoreName
        {
            get { return strStoreName; }
            set { strStoreName = value; }
        }

        /// <summary>
        /// StoreShortName
        ///
        /// </summary>
        public string StoreShortName
        {
            get { return strStoreShortName; }
            set { strStoreShortName = value; }
        }

        /// <summary>
        /// StoreNameChar
        ///
        /// </summary>
        public string StoreNameChar
        {
            get { return strStoreNameChar; }
            set { strStoreNameChar = value; }
        }

        /// <summary>
        /// StoreInfo
        ///
        /// </summary>
        public string StoreInfo
        {
            get { return strStoreInfo; }
            set { strStoreInfo = value; }
        }

        /// <summary>
        /// StorePhone
        ///
        /// </summary>
        public string StorePhone
        {
            get { return strStorePhone; }
            set { strStorePhone = value; }
        }

        /// <summary>
        /// Fax
        ///
        /// </summary>
        public string Fax
        {
            get { return strFax; }
            set { strFax = value; }
        }

        /// <summary>
        /// StoreAddress
        ///
        /// </summary>
        public string StoreAddress
        {
            get { return strStoreAddress; }
            set { strStoreAddress = value; }
        }

        /// <summary>
        /// Email
        ///
        /// </summary>
        public string Email
        {
            get { return strEmail; }
            set { strEmail = value; }
        }

        /// <summary>
        /// Website
        ///
        /// </summary>
        public string Website
        {
            get { return strWebsite; }
            set { strWebsite = value; }
        }

        /// <summary>
        /// BankAccountID
        ///
        /// </summary>
        public string BankAccountID
        {
            get { return strBankAccountID; }
            set { strBankAccountID = value; }
        }

        /// <summary>
        /// BankName
        ///
        /// </summary>
        public string BankName
        {
            get { return strBankName; }
            set { strBankName = value; }
        }

        /// <summary>
        /// ManagerName
        ///
        /// </summary>
        public string ManagerName
        {
            get { return strManagerName; }
            set { strManagerName = value; }
        }

        /// <summary>
        /// ChiefAccountantName
        ///
        /// </summary>
        public string ChiefAccountantName
        {
            get { return strChiefAccountantName; }
            set { strChiefAccountantName = value; }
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
        /// TaxID
        ///
        /// </summary>
        public string TaxID
        {
            get { return strTaxID; }
            set { strTaxID = value; }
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

        public Byte[] Logo
        {
            get { return byteLogo; }
            set { byteLogo = value; }
        }


        /// <summary>
        /// SalesAccountant
        ///
        /// </summary>
        public string SalesAccountant
        {
            get { return strSalesAccountant; }
            set { strSalesAccountant = value; }
        }

        /// <summary>
        /// Storekeeper1
        ///
        /// </summary>
        public string Storekeeper1
        {
            get { return strStorekeeper1; }
            set { strStorekeeper1 = value; }
        }

        /// <summary>
        /// Storekeeper2
        ///
        /// </summary>
        public string Storekeeper2
        {
            get { return strStorekeeper2; }
            set { strStorekeeper2 = value; }
        }


        #endregion

        #region Column Names
        public const String colCompanyPhone = "CompanyPhone";
        public const String colStoreID = "StoreID";
        public const String colStoreCode = "StoreCode";
        public const String colStoreName = "StoreName";
        public const String colStoreShortName = "StoreShortName";
        public const String colStoreNameChar = "StoreNameChar";
        public const String colStoreInfo = "StoreInfo";
        public const String colStorePhone = "StorePhone";
        public const String colFax = "Fax";
        public const String colStoreAddress = "StoreAddress";
        public const String colEmail = "Email";
        public const String colWebsite = "Website";
        public const String colBankAccountID = "BankAccountID";
        public const String colBankName = "BankName";
        public const String colManagerName = "ManagerName";
        public const String colChiefAccountantName = "ChiefAccountantName";
        public const String colCompanyName = "CompanyName";
        public const String colTaxID = "TaxID";
        public const String colInvoiceAddress = "InvoiceAddress";
        public const String colIsActive = "IsActive";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colLogo = "Logo";
        public const String colSalesAccountant = "SalesAccountant";
        public const String colStorekeeper1 = "Storekeeper1";
        public const String colStorekeeper2 = "Storekeeper2";

        #endregion


    }
}
