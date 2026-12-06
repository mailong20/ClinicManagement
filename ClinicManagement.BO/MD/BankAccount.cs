using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class BankAccount
    {
        #region Member Variables

        private int intBankID = 0;
        private string strBankAccount = string.Empty;
        private string strBankAccountName = string.Empty;
        private string strBankName = string.Empty;
        private int intSalesUserID = 0;
        private string strDescription = string.Empty;
        private bool bolIsActive = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;

        #endregion

        #region Properties


        /// <summary>
        /// BankID
        ///
        /// </summary>
        public int BankID
        {
            get { return intBankID; }
            set { intBankID = value; }
        }

        /// <summary>
        /// BankAccount
        ///
        /// </summary>
        public string BankAccountNo
        {
            get { return strBankAccount; }
            set { strBankAccount = value; }
        }

        /// <summary>
        /// BankAccountName
        ///
        /// </summary>
        public string BankAccountName
        {
            get { return strBankAccountName; }
            set { strBankAccountName = value; }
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
        /// SalesUserID
        ///
        /// </summary>
        public int SalesUserID
        {
            get { return intSalesUserID; }
            set { intSalesUserID = value; }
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

        #endregion

        #region Column Names

        public const String colBankID = "BankID";
        public const String colBankAccount = "BankAccount";
        public const String colBankAccountName = "BankAccountName";
        public const String colBankName = "BankName";
        public const String colSalesUserID = "SalesUserID";
        public const String colDescription = "Description";
        public const String colIsActive = "IsActive";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";

        #endregion



    }
}
