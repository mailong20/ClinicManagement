using System;

namespace ClinicManagement.BO.MD
{
    public partial class CustomerGroup
    {
        #region Member Variables

        private int intCustomerGroupID = 0;
        private string strCustomerGroupCode = string.Empty;
        private string strCustomerGroupName = string.Empty;
        private string strCustomerGroupNameChar = string.Empty;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private bool bolIsActive = false;
        private int intCustomerType = -1;
        private int intPriceLevel = 0;

        #endregion

        #region Properties


        /// <summary>
        /// CustomerGroupID
        ///
        /// </summary>
        public int CustomerGroupID
        {
            get { return intCustomerGroupID; }
            set { intCustomerGroupID = value; }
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
        /// CustomerGroupName
        ///
        /// </summary>
        public string CustomerGroupName
        {
            get { return strCustomerGroupName; }
            set { strCustomerGroupName = value; }
        }

        /// <summary>
        /// CustomerGroupNameChar
        ///
        /// </summary>
        public string CustomerGroupNameChar
        {
            get { return strCustomerGroupNameChar; }
            set { strCustomerGroupNameChar = value; }
        }

        /// <summary>
        /// CustomerType
        ///
        /// </summary>
        public int CustomerType
        {
            get { return intCustomerType; }
            set { intCustomerType = value; }
        }

        /// <summary>
        /// PriceLevel
        ///
        /// </summary>
        public int PriceLevel
        {
            get { return intPriceLevel; }
            set { intPriceLevel = value; }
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
        /// IsActive
        ///
        /// </summary>
        public bool IsActive
        {
            get { return bolIsActive; }
            set { bolIsActive = value; }
        }

        #endregion

        #region Column Names

        public const String colCustomerGroupID = "CustomerGroupID";
        public const String colCustomerGroupCode = "CustomerGroupCode";
        public const String colCustomerGroupName = "CustomerGroupName";
        public const String colCustomerGroupNameChar = "CustomerGroupNameChar";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colIsActive = "IsActive";
        public const String colCustomerType = "CustomerType";
        public const String colPriceLevel = "PriceLevel";

        #endregion
    }
}
