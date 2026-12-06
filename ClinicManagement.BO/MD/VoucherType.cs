using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class VoucherType
    {
        #region Member Variables

        private int intVoucherTypeID = 0;
        private string strVoucherTypeName = string.Empty;
        private string strVoucherTypeNameChar = string.Empty;
        private string strDescription = string.Empty;
        private int intIsSpend = 0;
        private bool bolIsActive = false;
        private bool bolIsRevenue = false;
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
        /// VoucherTypeID
        ///
        /// </summary>
        public int VoucherTypeID
        {
            get { return intVoucherTypeID; }
            set { intVoucherTypeID = value; }
        }

        /// <summary>
        /// VoucherTypeName
        ///
        /// </summary>
        public string VoucherTypeName
        {
            get { return strVoucherTypeName; }
            set { strVoucherTypeName = value; }
        }

        /// <summary>
        /// VoucherTypeNameChar
        ///
        /// </summary>
        public string VoucherTypeNameChar
        {
            get { return strVoucherTypeNameChar; }
            set { strVoucherTypeNameChar = value; }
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
        /// IsSpend
        ///
        /// </summary>
        public int IsSpend
        {
            get { return intIsSpend; }
            set { intIsSpend = value; }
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
        /// IsActive
        ///
        /// </summary>
        public bool IsRevenue
        {
            get { return bolIsRevenue; }
            set { bolIsRevenue = value; }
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

        public const String colVoucherTypeID = "VoucherTypeID";
        public const String colVoucherTypeName = "VoucherTypeName";
        public const String colVoucherTypeNameChar = "VoucherTypeNameChar";
        public const String colDescription = "Description";
        public const String colIsSpend = "IsSpend";
        public const String colIsActive = "IsActive";
        public const String colIsRevenue = "IsRevenue";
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
