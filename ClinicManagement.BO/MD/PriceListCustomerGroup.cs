using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class PriceListCustomerGroup
    {
        #region Member Variables

        private int intPriceListID = 0;
        private int intCustomerGroupID = 0;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;

        #endregion

        #region Properties


        /// <summary>
        /// PriceListID
        ///
        /// </summary>
        public int PriceListID
        {
            get { return intPriceListID; }
            set { intPriceListID = value; }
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

        public const String colPriceListID = "PriceListID";
        public const String colCustomerGroupID = "CustomerGroupID";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";

        #endregion
    }
}
