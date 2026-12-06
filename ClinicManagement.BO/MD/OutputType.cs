using System;

namespace ClinicManagement.BO.MD
{
    public partial class OutputType
    {
        #region Member Variables

        private int intOutputTypeID = 0;
        private string strOutputTypeName = string.Empty;
        private string strOutputTypeNameChar = string.Empty;
        private bool bolIsSale = false;
        private bool bolIsPromotion = false;
        private bool bolIsReturn = false;
        private bool bolIsAdjusted = false; 
        private bool bolIsStoreChange = false;
        private bool bolIsActive = false;
        private bool bolIsRevenue = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private int intVoucherTypeID = 0;

        #endregion

        #region Properties
        /// <summary>
        /// intVoucherTypeID
        ///
        /// </summary>
        public int VoucherTypeID
        {
            get { return intVoucherTypeID; }
            set { intVoucherTypeID = value; }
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
        /// OutputTypeName
        ///
        /// </summary>
        public string OutputTypeName
        {
            get { return strOutputTypeName; }
            set { strOutputTypeName = value; }
        }

        /// <summary>
        /// OutputTypeNameChar
        ///
        /// </summary>
        public string OutputTypeNameChar
        {
            get { return strOutputTypeNameChar; }
            set { strOutputTypeNameChar = value; }
        }

        /// <summary>
        /// IsSale
        ///
        /// </summary>
        public bool IsSale
        {
            get { return bolIsSale; }
            set { bolIsSale = value; }
        }

        /// <summary>
        /// IsPromotion
        ///
        /// </summary>
        public bool IsPromotion
        {
            get { return bolIsPromotion; }
            set { bolIsPromotion = value; }
        }

        /// <summary>
        /// IsAdjusted
        ///
        /// </summary>
        public bool IsAdjusted
        {
            get { return bolIsAdjusted; }
            set { bolIsAdjusted = value; }
        }

        /// <summary>
        /// IsStoreChange
        ///
        /// </summary>
        public bool IsStoreChange
        {
            get { return bolIsStoreChange; }
            set { bolIsStoreChange = value; }
        }

        /// <summary>
        /// IsReturn
        ///
        /// </summary>
        public bool IsReturn
        {
            get { return bolIsReturn; }
            set { bolIsReturn = value; }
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

        public const String colOutputTypeID = "OutputTypeID";
        public const String colOutputTypeName = "OutputTypeName";
        public const String colOutputTypeNameChar = "OutputTypeNameChar";
        public const String colIsSale = "IsSale";
        public const String colIsPromotion = "IsPromotion";
        public const String colIsReturn = "IsReturn";
        public const String colIsActive = "IsActive";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colIsAdjusted = "IsAdjusted";
        public const String colIsStoreChange = "IsStoreChange";
        public const String colVoucherTypeID = "VoucherTypeID";
        public const String colbolIsRevenue = "IsRevenue";
        #endregion


    }
}

