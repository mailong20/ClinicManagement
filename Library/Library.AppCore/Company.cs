using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Library.AppCore
{
    /// <summary>
    ///  Thông tin công ty
    /// </summary>
    public class Company
    {
        #region Members

        private int intCompanyID = 0;
        private string strCompanyName = string.Empty;
        private string strDescription = string.Empty;
        private string strAddress = string.Empty;
        private string strTaxAddress = string.Empty;
        private string strPhone = string.Empty;
        private string strFax = string.Empty;
        private string strEmail = string.Empty;
        private string strWebsite = string.Empty;
        private string strTaxID = string.Empty;
        private string strInvoiceBankAccountNumber = string.Empty;
        private string strInvoiceBankName = string.Empty;
        private string strGeneralDirector = string.Empty;
        private string strFinanceDirector = string.Empty;
        private string strChiefAccountant = string.Empty;
        private string strCashier = string.Empty;
        private bool bolIsActive = true;
        private bool bolIsSystem = false;
        private bool bolIsDeleted = false;
        private string strDeletedUser = string.Empty;
        private DateTime? bolDeletedDate;
        private string strGeneralDirectorUserName = string.Empty;
        private string strFinanceDirectorUserName = string.Empty;
        private string strChiefAccountantUserName = string.Empty;

        #endregion


        #region Properties

        /// <summary>
        /// Mã công ty
        /// </summary>
        public int CompanyID
        {
            get { return intCompanyID; }
            set { intCompanyID = value; }
        }

        /// <summary>
        /// Tên công ty
        /// </summary>
        public string CompanyName
        {
            get { return strCompanyName; }
            set { strCompanyName = value; }
        }

        /// <summary>
        /// Mô tả
        /// </summary>
        public string Description
        {
            get { return strDescription; }
            set { strDescription = value; }
        }

        /// <summary>
        /// Địa chỉ(giao dịch)
        /// </summary>
        public string Address
        {
            get { return strAddress; }
            set { strAddress = value; }
        }

        /// <summary>
        /// Địa chỉ khai báo thuế
        /// </summary>
        public string TaxAddress
        {
            get { return strTaxAddress; }
            set { strTaxAddress = value; }
        }

        /// <summary>
        /// Số điện thoại
        /// </summary>
        public string Phone
        {
            get { return strPhone; }
            set { strPhone = value; }
        }

        /// <summary>
        /// Số Fax
        /// </summary>
        public string Fax
        {
            get { return strFax; }
            set { strFax = value; }
        }

        /// <summary>
        /// Địa chỉ Email
        /// </summary>
        public string Email
        {
            get { return strEmail; }
            set { strEmail = value; }
        }

        /// <summary>
        /// Địa chỉ website
        /// </summary>
        public string Website
        {
            get { return strWebsite; }
            set { strWebsite = value; }
        }

        /// <summary>
        /// Mã số thuế
        /// </summary>
        public string TaxID
        {
            get { return strTaxID; }
            set { strTaxID = value; }
        }

        /// <summary>
        /// Số tài khoản in trên hóa đơn
        /// </summary>
        public string InvoiceBankAccountNumber
        {
            get { return strInvoiceBankAccountNumber; }
            set { strInvoiceBankAccountNumber = value; }
        }

        /// <summary>
        /// Ngân hàng in trên hóa đơn
        /// </summary>
        public string InvoiceBankName
        {
            get { return strInvoiceBankName; }
            set { strInvoiceBankName = value; }
        }

        /// <summary>
        /// Tổng giám đốc
        /// </summary>
        public string GeneralDirector
        {
            get { return strGeneralDirector; }
            set { strGeneralDirector = value; }
        }

        /// <summary>
        /// Giám đốc tài chính
        /// </summary>
        public string FinanceDirector
        {
            get { return strFinanceDirector; }
            set { strFinanceDirector = value; }
        }

        /// <summary>
        /// Kế toán trưởng
        /// </summary>
        public string ChiefAccountant
        {
            get { return strChiefAccountant; }
            set { strChiefAccountant = value; }
        }

        /// <summary>
        /// Thủ quỷ
        /// </summary>
        public string Cashier
        {
            get { return strCashier; }
            set { strCashier = value; }
        }

        public bool IsActive
        {
            get { return bolIsActive; }
            set { bolIsActive = value; }
        }

        public bool IsSystem
        {
            get { return bolIsSystem; }
            set { bolIsSystem = value; }
        }

        public bool IsDeleted
        {
            get { return bolIsDeleted; }
            set { bolIsDeleted = value; }
        }

        public string DeletedUser
        {
            get { return strDeletedUser; }
            set { strDeletedUser = value; }
        }

        public DateTime? DeletedDate
        {
            get { return bolDeletedDate; }
            set { bolDeletedDate = value; }
        }

        /// <summary>
        /// Tổng giám đốc
        /// </summary>
        public string GeneralDirectorUserName
        {
            get { return strGeneralDirectorUserName; }
            set { strGeneralDirectorUserName = value; }
        }

        /// <summary>
        /// Giám đốc tài chính
        /// </summary>
        public string FinanceDirectorUserName
        {
            get { return strFinanceDirectorUserName; }
            set { strFinanceDirectorUserName = value; }
        }

        /// <summary>
        /// Kế toán trưởng
        /// </summary>
        public string ChiefAccountantUserName
        {
            get { return strChiefAccountantUserName; }
            set { strChiefAccountantUserName = value; }
        }

        #endregion


        #region Constructors

        public Company()
        {
        }

        public Company(DataRow objRowInfo)
        {
            this.LoadInfo(objRowInfo);
        }



        #endregion


        #region Methods

        private bool LoadInfo(DataRow objRowInfo)
        {
            if (objRowInfo == null) return false;
            if (!this.IsDBNull(objRowInfo["CompanyID"])) this.CompanyID = Convert.ToInt32(objRowInfo["CompanyID"]);
            if (!this.IsDBNull(objRowInfo["CompanyName"])) this.CompanyName = Convert.ToString(objRowInfo["CompanyName"]).Trim();
            if (!this.IsDBNull(objRowInfo["Description"])) this.Description = Convert.ToString(objRowInfo["Description"]).Trim();
            if (!this.IsDBNull(objRowInfo["Address"])) this.Address = Convert.ToString(objRowInfo["Address"]).Trim();
            if (!this.IsDBNull(objRowInfo["TaxAddress"])) this.TaxAddress = Convert.ToString(objRowInfo["TaxAddress"]).Trim();
            if (!this.IsDBNull(objRowInfo["Phone"])) this.Phone = Convert.ToString(objRowInfo["Phone"]).Trim();
            if (!this.IsDBNull(objRowInfo["Fax"])) this.Fax = Convert.ToString(objRowInfo["Fax"]).Trim();
            if (!this.IsDBNull(objRowInfo["Email"])) this.Email = Convert.ToString(objRowInfo["Email"]).Trim();
            if (!this.IsDBNull(objRowInfo["Website"])) this.Website = Convert.ToString(objRowInfo["Website"]).Trim();
            if (!this.IsDBNull(objRowInfo["TaxID"])) this.TaxID = Convert.ToString(objRowInfo["TaxID"]).Trim();
            if (!this.IsDBNull(objRowInfo["InvoiceBankAccountNumber"])) this.InvoiceBankAccountNumber = Convert.ToString(objRowInfo["InvoiceBankAccountNumber"]).Trim();
            if (!this.IsDBNull(objRowInfo["InvoiceBankName"])) this.InvoiceBankName = Convert.ToString(objRowInfo["InvoiceBankName"]).Trim();
            if (!this.IsDBNull(objRowInfo["GeneralDirector"])) this.GeneralDirector = Convert.ToString(objRowInfo["GeneralDirector"]).Trim();
            if (!this.IsDBNull(objRowInfo["FinanceDirector"])) this.FinanceDirector = Convert.ToString(objRowInfo["FinanceDirector"]).Trim();
            if (!this.IsDBNull(objRowInfo["ChiefAccountant"])) this.ChiefAccountant = Convert.ToString(objRowInfo["ChiefAccountant"]).Trim();
            if (!this.IsDBNull(objRowInfo["Cashier"])) this.Cashier = Convert.ToString(objRowInfo["Cashier"]).Trim();
            if (!this.IsDBNull(objRowInfo["IsActive"])) this.IsActive = Convert.ToBoolean(objRowInfo["IsActive"]);
            if (!this.IsDBNull(objRowInfo["IsSystem"])) this.IsSystem = Convert.ToBoolean(objRowInfo["IsSystem"]);
            if (!this.IsDBNull(objRowInfo["ISDELETED"])) this.IsDeleted = Convert.ToBoolean(objRowInfo["ISDELETED"]);
            if (!this.IsDBNull(objRowInfo["DELETEDUSER"])) this.DeletedUser = Convert.ToString(objRowInfo["DELETEDUSER"]);
            if (!this.IsDBNull(objRowInfo["DELETEDDATE"])) this.DeletedDate = Convert.ToDateTime(objRowInfo["DELETEDDATE"]);
            if (!this.IsDBNull(objRowInfo["GeneralDirectorUserName"])) this.GeneralDirectorUserName = Convert.ToString(objRowInfo["GeneralDirectorUserName"]).Trim();
            if (!this.IsDBNull(objRowInfo["FinanceDirectorUserName"])) this.FinanceDirectorUserName = Convert.ToString(objRowInfo["FinanceDirectorUserName"]).Trim();
            if (!this.IsDBNull(objRowInfo["ChiefAccountantUserName"])) this.ChiefAccountantUserName = Convert.ToString(objRowInfo["ChiefAccountantUserName"]).Trim();

            return true;
        }

        #endregion

        private bool IsDBNull(object objObject)
        {
            return Convert.IsDBNull(objObject);
        }
    }
}
