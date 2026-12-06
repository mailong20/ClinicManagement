using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.SM
{
    public partial class SaleOrder
    {
        #region Member Variables

        private string strSaleOrderID = string.Empty;
        private DateTime dteSaleOrderDate;
        private string strSaleOrderCode = string.Empty;
        private int intCustomerID = 0;
        private string strCustomerName = string.Empty;
        private string strCustomerPhone = string.Empty;
        private string strCustomerAddress = string.Empty;
        private int intSalesUserID = 0;
        private int intCampaignID = 0;
        private int intStatusID = 0;
        private bool bolIsMultiple = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private string strDescription = string.Empty;
        private int intSalesStatusID = 0;
        private string strSalesStatusName = string.Empty;
        private string strMobileNetwork = string.Empty;
        private int intDepartmentID = 0;
        private string strReasonDeleted = string.Empty;
        private string strSpreadSheetID = string.Empty;
        private List<SaleOrderDetail> _lstSaleOrderDetail = null;
        #endregion

        #region Properties
        public List<SaleOrderDetail> SaleOrderDetailList
        {
            get { return _lstSaleOrderDetail; }
            set { _lstSaleOrderDetail = value; }
        }


        /// <summary>
        /// SpreadSheetID
        ///
        /// </summary>
        public string SpreadSheetID
        {
            get { return strSpreadSheetID; }
            set { strSpreadSheetID = value; }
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
        /// SaleOrderID
        ///
        /// </summary>
        public string SaleOrderID
        {
            get { return strSaleOrderID; }
            set { strSaleOrderID = value; }
        }

        /// <summary>
        /// SaleOrderDate
        ///
        /// </summary>
        public DateTime SaleOrderDate
        {
            get { return dteSaleOrderDate; }
            set { dteSaleOrderDate = value; }
        }

        /// <summary>
        /// SaleOrderCode
        ///
        /// </summary>
        public string SaleOrderCode
        {
            get { return strSaleOrderCode; }
            set { strSaleOrderCode = value; }
        }

        /// <summary>
        /// CustomerID
        ///
        /// </summary>
        public int CustomerID
        {
            get { return intCustomerID; }
            set { intCustomerID = value; }
        }

        /// <summary>
        /// CustomerName
        ///
        /// </summary>
        public string CustomerName
        {
            get { return strCustomerName; }
            set { strCustomerName = value; }
        }

        /// <summary>
        /// CustomerPhone
        ///
        /// </summary>
        public string CustomerPhone
        {
            get { return strCustomerPhone; }
            set { strCustomerPhone = value; }
        }

        /// <summary>
        /// CustomerAddress
        ///
        /// </summary>
        public string CustomerAddress
        {
            get { return strCustomerAddress; }
            set { strCustomerAddress = value; }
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
        /// CampaignID
        ///
        /// </summary>
        public int CampaignID
        {
            get { return intCampaignID; }
            set { intCampaignID = value; }
        }

        /// <summary>
        /// StatusID
        ///
        /// </summary>
        public int StatusID
        {
            get { return intStatusID; }
            set { intStatusID = value; }
        }

        /// <summary>
        /// IsMultiple
        ///
        /// </summary>
        public bool IsMultiple
        {
            get { return bolIsMultiple; }
            set { bolIsMultiple = value; }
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
        /// SalesStatusID
        ///
        /// </summary>
        public int SalesStatusID
        {
            get { return intSalesStatusID; }
            set { intSalesStatusID = value; }
        }

        /// <summary>
        /// SalesStatusName
        ///
        /// </summary>
        public string SalesStatusName
        {
            get { return strSalesStatusName; }
            set { strSalesStatusName = value; }
        }


        /// <summary>
        /// MobileNetwork
        ///
        /// </summary>
        public string MobileNetwork
        {
            get { return strMobileNetwork; }
            set { strMobileNetwork = value; }
        }

        /// <summary>
        /// DepartmentID
        ///
        /// </summary>
        public int DepartmentID
        {
            get { return intDepartmentID; }
            set { intDepartmentID = value; }
        }

        /// <summary>
        /// ReasonDeleted
        ///
        /// </summary>
        public string ReasonDeleted
        {
            get { return strReasonDeleted; }
            set { strReasonDeleted = value; }
        }

        #endregion

        #region Column Names

        public const String colSaleOrderID = "SaleOrderID";
        public const String colSaleOrderDate = "SaleOrderDate";
        public const String colSaleOrderCode = "SaleOrderCode";
        public const String colCustomerID = "CustomerID";
        public const String colCustomerName = "CustomerName";
        public const String colCustomerPhone = "CustomerPhone";
        public const String colCustomerAddress = "CustomerAddress";
        public const String colSalesUserID = "SalesUserID";
        public const String colCampaignID = "CampaignID";
        public const String colStatusID = "StatusID";
        public const String colIsMultiple = "IsMultiple";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colDescription = "Description";
        public const String colSalesStatusID = "SalesStatusID";
        public const String colSalesStatusName = "SalesStatusName";
        public const String colDepartmentID = "DepartmentID";
        public const String colReasonDeleted = "ReasonDeleted";
        public const String colSpreadSheetID = "SpreadSheetID";
        #endregion


    }
}
