using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.BO.MD
{
    public partial class Promotion
    {
        #region Member Variables

        private int intPromotionID = 0;
        private string strPromotionName = string.Empty;
        private int intApplyType = 0;
        private DateTime dteFromDate;
        private DateTime dteToDate;
        private bool bolApplyOnBill = false;
        private bool bolIsDiscountPercent = false;
        private decimal decDiscount = 0;
        private int intRoundMode = 0;
        private string strDescription = string.Empty;

        private bool bolIsActive = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;

        private List<PromotionDetail> _lstPromotionDetail = null;

        #endregion

        #region Properties

        public List<PromotionDetail> PromotionDetailList
        {
            get { return _lstPromotionDetail; }
            set { _lstPromotionDetail = value; }
        }

        /// <summary>
        /// PromotionID
        ///
        /// </summary>
        public int PromotionID
        {
            get { return intPromotionID; }
            set { intPromotionID = value; }
        }

        /// <summary>
        /// PromotionName
        ///
        /// </summary>
        public string PromotionName
        {
            get { return strPromotionName; }
            set { strPromotionName = value; }
        }

        /// <summary>
        /// ApplyType
        ///
        /// </summary>
        public int ApplyType
        {
            get { return intApplyType; }
            set { intApplyType = value; }
        }

        /// <summary>
        /// FromDate
        ///
        /// </summary>
        public DateTime FromDate
        {
            get { return dteFromDate; }
            set { dteFromDate = value; }
        }

        /// <summary>
        /// ToDate
        ///
        /// </summary>
        public DateTime ToDate
        {
            get { return dteToDate; }
            set { dteToDate = value; }
        }

        /// <summary>
        /// ApplyOnBill
        ///
        /// </summary>
        public bool ApplyOnBill
        {
            get { return bolApplyOnBill; }
            set { bolApplyOnBill = value; }
        }

        /// <summary>
        /// IsDiscountPercent
        ///
        /// </summary>
        public bool IsDiscountPercent
        {
            get { return bolIsDiscountPercent; }
            set { bolIsDiscountPercent = value; }
        }

        /// <summary>
        /// Discount
        ///
        /// </summary>
        public decimal Discount
        {
            get { return decDiscount; }
            set { decDiscount = value; }
        }

        /// <summary>
        /// RoundMode
        ///
        /// </summary>
        public int RoundMode
        {
            get { return intRoundMode; }
            set { intRoundMode = value; }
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

        public const String colPromotionID = "PromotionID";
        public const String colPromotionName = "PromotionName";
        public const String colApplyType = "ApplyType";
        public const String colFromDate = "FromDate";
        public const String colToDate = "ToDate";
        public const String colApplyOnBill = "ApplyOnBill";
        public const String colIsDiscountPercent = "IsDiscountPercent";
        public const String colDiscount = "Discount";
        public const String colRoundMode = "RoundMode";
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
