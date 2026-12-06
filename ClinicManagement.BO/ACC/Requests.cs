using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.ACC
{
    public partial class Requests
    {
        #region Member Variables

        private int intRequestID = 0;
        private int intRequestUser = 0;
        private DateTime dteRequestDate;
        private decimal decAmount = 0;
        private string strBankAccountName = string.Empty;
        private int intBankID = 0;
        private string strBankAccount = string.Empty;
        private string strBankName = string.Empty;
        private int intReviewedUser = 0;
        private DateTime? dteReviewedDate;
        private string strStatus = string.Empty;
        private string strStatusChar = string.Empty;
        private string strReviewedNote = string.Empty;
        private int intTransfUser = 0;
        private decimal decTransfAmount = 0;
        private DateTime? dteTransfDate;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;

        private string strRequestUserName = string.Empty;
        private string strReviewedUserName = string.Empty;
        private string strTransfUserName = string.Empty;

        #endregion

        #region Properties


        /// <summary>
        /// RequestID
        ///
        /// </summary>
        public int RequestID
        {
            get { return intRequestID; }
            set { intRequestID = value; }
        }

        /// <summary>
        /// RequestUser
        ///
        /// </summary>
        public int RequestUser
        {
            get { return intRequestUser; }
            set { intRequestUser = value; }
        }

        /// <summary>
        /// RequestDate
        ///
        /// </summary>
        public DateTime RequestDate
        {
            get { return dteRequestDate; }
            set { dteRequestDate = value; }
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
        /// BankAccountName
        ///
        /// </summary>
        public string BankAccountName
        {
            get { return strBankAccountName; }
            set { strBankAccountName = value; }
        }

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
        public string BankAccount
        {
            get { return strBankAccount; }
            set { strBankAccount = value; }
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
        /// ReviewedUser
        ///
        /// </summary>
        public int ReviewedUser
        {
            get { return intReviewedUser; }
            set { intReviewedUser = value; }
        }

        /// <summary>
        /// ReviewedDate
        ///
        /// </summary>
        public DateTime? ReviewedDate
        {
            get { return dteReviewedDate; }
            set { dteReviewedDate = value; }
        }

        /// <summary>
        /// Status
        ///
        /// </summary>
        public string Status
        {
            get { return strStatus; }
            set { strStatus = value; }
        }

        /// <summary>
        /// StatusChar
        ///
        /// </summary>
        public string StatusChar
        {
            get { return strStatusChar; }
            set { strStatusChar = value; }
        }

        /// <summary>
        /// ReviewedNote
        ///
        /// </summary>
        public string ReviewedNote
        {
            get { return strReviewedNote; }
            set { strReviewedNote = value; }
        }

        /// <summary>
        /// TransfUser
        ///
        /// </summary>
        public int TransfUser
        {
            get { return intTransfUser; }
            set { intTransfUser = value; }
        }

        /// <summary>
        /// TransfAmount
        ///
        /// </summary>
        public decimal TransfAmount
        {
            get { return decTransfAmount; }
            set { decTransfAmount = value; }
        }

        /// <summary>
        /// TransfDate
        ///
        /// </summary>
        public DateTime? TransfDate
        {
            get { return dteTransfDate; }
            set { dteTransfDate = value; }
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
        /// RequestUserName
        ///
        /// </summary>
        public string RequestUserName
        {
            get { return strRequestUserName; }
            set { strRequestUserName = value; }
        }

        /// <summary>
        /// ReviewedUserName
        ///
        /// </summary>
        public string ReviewedUserName
        {
            get { return strReviewedUserName; }
            set { strReviewedUserName = value; }
        }

        /// <summary>
        /// TransfUserName
        ///
        /// </summary>
        public string TransfUserName
        {
            get { return strTransfUserName; }
            set { strTransfUserName = value; }
        }

        #endregion

        #region Column Names

        public const String colRequestID = "RequestID";
        public const String colRequestUser = "RequestUser";
        public const String colRequestDate = "RequestDate";
        public const String colAmount = "Amount";
        public const String colBankID = "BankID";
        public const String colBankAccount = "BankAccount";
        public const String colBankAccountName = "BankAccountName";
        public const String colBankName = "BankName";
        public const String colReviewedUser = "ReviewedUser";
        public const String colReviewedDate = "ReviewedDate";
        public const String colStatus = "Status";
        public const String colStatusChar = "StatusChar";
        public const String colReviewedNote = "ReviewedNote";
        public const String colTransfUser = "TransfUser";
        public const String colTransfAmount = "TransfAmount";
        public const String colTransfDate = "TransfDate";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";

        public const String colRequestUserName = "RequestUserName";
        public const String colReviewedUserName = "ReviewedUserName";
        public const String colTransfUserName = "TransfUserName";

        #endregion




    }
}
