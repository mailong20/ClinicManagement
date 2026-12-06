using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class InputType
    {
        #region Member Variables

        private int intInputTypeID = 0;
        private string strInputTypeName = string.Empty;
        private string strInputTypeNameChar = string.Empty;
        private bool bolIsReturn = false;
        private bool bolIsStoreChange = false;
        private bool bolIsInputNew = false;
        private bool bolIsPromotion = false;
        private bool bolIsAdjusted = false;
        private bool bolIsActive = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private int intVoucherTypeID = 0;
        private bool bolIsCostPrice = false;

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
        /// InputTypeID
        ///
        /// </summary>
        public int InputTypeID
        {
            get { return intInputTypeID; }
            set { intInputTypeID = value; }
        }

        /// <summary>
        /// InputTypeName
        ///
        /// </summary>
        public string InputTypeName
        {
            get { return strInputTypeName; }
            set { strInputTypeName = value; }
        }


        /// <summary>
        /// InputTypeNameChar
        ///
        /// </summary>
        public string InputTypeNameChar
        {
            get { return strInputTypeNameChar; }
            set { strInputTypeNameChar = value; }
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
        /// bolIsStoreChange
        ///
        /// </summary>
        public bool IsStoreChange
        {
            get { return bolIsStoreChange; }
            set { bolIsStoreChange = value; }
        }

        /// <summary>
        /// IsInputNew
        ///
        /// </summary>
        public bool IsInputNew
        {
            get { return bolIsInputNew; }
            set { bolIsInputNew = value; }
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


        public bool IsCostPrice
        {
            get { return bolIsCostPrice; }
            set { bolIsCostPrice = value; }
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

        public const String colInputTypeID = "InputTypeID";
        public const String colInputTypeName = "InputTypeName";
        public const String colInputTypeNameChar = "InputTypeNameChar";
        public const String colIsReturn = "IsReturn";
        public const String colIsStoreChange = "IsStoreChange";
        public const String colIsInputNew = "IsInputNew";
        public const String colIsPromotion = "IsPromotion";
        public const String colIsAdjusted = "IsAdjusted";
        public const String colIsActive = "IsActive";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colVoucherTypeID = "VoucherTypeID";
        public const String colbolIsCostPrice = "IsCostPrice";
        #endregion


    }
}
