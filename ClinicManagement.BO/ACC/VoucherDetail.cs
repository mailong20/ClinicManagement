using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.ACC
{
    public partial class VoucherDetail
    {
        #region Member Variables

        private string strVoucherDetailID = string.Empty;
        private string strVoucherID = string.Empty;
        private decimal decAmount = 0;
        private string strDescription = string.Empty;
        private string strSaleOrderDetailID = string.Empty;
        private string strOutputVoucherDetailID = string.Empty;
        private string strInputVoucherDetailID = string.Empty;
        private string strContentChar = string.Empty;
        private decimal decPaid = 0;
        private string strContent = string.Empty;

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
        #endregion

        #region Properties


        /// <summary>
        /// VoucherDetailID
        ///
        /// </summary>
        public string VoucherDetailID
        {
            get { return strVoucherDetailID; }
            set { strVoucherDetailID = value; }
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
        /// Amount
        ///
        /// </summary>
        public decimal Amount
        {
            get { return decAmount; }
            set { decAmount = value; }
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
        /// ContentChar
        ///
        /// </summary>
        public string ContentChar
        {
            get { return strContentChar; }
            set { strContentChar = value; }
        }

        /// <summary>
        /// SaleOrderDetailID
        ///
        /// </summary>
        public string SaleOrderDetailID
        {
            get { return strSaleOrderDetailID; }
            set { strSaleOrderDetailID = value; }
        }

        /// <summary>
        /// OutputVoucherDetailID
        ///
        /// </summary>
        public string OutputVoucherDetailID
        {
            get { return strOutputVoucherDetailID; }
            set { strOutputVoucherDetailID = value; }
        }

        /// <summary>
        /// InputVoucherDetailID
        ///
        /// </summary>
        public string InputVoucherDetailID
        {
            get { return strInputVoucherDetailID; }
            set { strInputVoucherDetailID = value; }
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
        /// Content
        ///
        /// </summary>
        public string Content
        {
            get { return strContent; }
            set { strContent = value; }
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
        #endregion

        #region Column Names

        public const String colVoucherDetailID = "VoucherDetailID";
        public const String colVoucherID = "VoucherID";
        public const String colAmount = "Amount";
        public const String colDescription = "Description";
        public const String colSaleOrderDetailID = "SaleOrderDetailID";
        public const String colOutputVoucherDetailID = "OutputVoucherDetailID";
        public const String colInputVoucherDetailID = "InputVoucherDetailID";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colPaid = "Paid";
        public const String colContent = "Content";
        public const String colContentChar = "ContentChar";

        public const String colCreatedUserName = "CreatedUserName";
        public const String colUpdatedUserName = "UpdatedUserName";
        public const String colDeletedUserName = "DeletedUserName";
        #endregion


    }
}
