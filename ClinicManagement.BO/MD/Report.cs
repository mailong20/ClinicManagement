using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class Report
    {
        #region Member Variables

        private int intReportID = 0;
        private string strReportName = string.Empty;
        private string strReportNameChar = string.Empty;
        private string strFileRDLC = string.Empty;
        private string strDescription = string.Empty;
        private string strPageSize = string.Empty;
        private decimal decSizeWidth = 0;
        private decimal decSizeHeigth = 0;
        private decimal decPixelWidth = 0;
        private decimal decPixelHeigth = 0;
        private decimal decMarginTop = 0;
        private decimal decMarginBottom = 0;
        private decimal decMarginLeft = 0;
        private decimal decMarginRigth = 0;
        private string strPrinterName = string.Empty;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int? intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int? intDeletedUser = 0;
        private DateTime? dteDeletedDate;
        private bool bolIsActive = false;
        private int intCopies = 1;
        private bool bolLandscape = false;

        #endregion

        #region Properties


        /// <summary>
        /// ReportID
        ///
        /// </summary>
        public int ReportID
        {
            get { return intReportID; }
            set { intReportID = value; }
        }

        /// <summary>
        /// Landscape
        ///
        /// </summary>
        public bool Landscape
        {
            get { return bolLandscape; }
            set { bolLandscape = value; }
        }

        /// <summary>
        /// ReportName
        ///
        /// </summary>
        public string ReportName
        {
            get { return strReportName; }
            set { strReportName = value; }
        }

        /// <summary>
        /// ReportNameChar
        ///
        /// </summary>
        public string ReportNameChar
        {
            get { return strReportNameChar; }
            set { strReportNameChar = value; }
        }

        /// <summary>
        /// FileRDLC
        ///
        /// </summary>
        public string FileRDLC
        {
            get { return strFileRDLC; }
            set { strFileRDLC = value; }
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
        /// PageSize
        ///
        /// </summary>
        public string PageSize
        {
            get { return strPageSize; }
            set { strPageSize = value; }
        }

        /// <summary>
        /// SizeWidth
        ///
        /// </summary>
        public decimal SizeWidth
        {
            get { return decSizeWidth; }
            set { decSizeWidth = value; }
        }

        /// <summary>
        /// SizeHeigth
        ///
        /// </summary>
        public decimal SizeHeigth
        {
            get { return decSizeHeigth; }
            set { decSizeHeigth = value; }
        }

        /// <summary>
        /// PixelWidth
        ///
        /// </summary>
        public decimal PixelWidth
        {
            get { return decPixelWidth; }
            set { decPixelWidth = value; }
        }

        /// <summary>
        /// PixelHeigth
        ///
        /// </summary>
        public decimal PixelHeigth
        {
            get { return decPixelHeigth; }
            set { decPixelHeigth = value; }
        }

        /// <summary>
        /// MarginTop
        ///
        /// </summary>
        public decimal MarginTop
        {
            get { return decMarginTop; }
            set { decMarginTop = value; }
        }

        /// <summary>
        /// MarginBottom
        ///
        /// </summary>
        public decimal MarginBottom
        {
            get { return decMarginBottom; }
            set { decMarginBottom = value; }
        }

        /// <summary>
        /// MarginLeft
        ///
        /// </summary>
        public decimal MarginLeft
        {
            get { return decMarginLeft; }
            set { decMarginLeft = value; }
        }

        /// <summary>
        /// MarginRigth
        ///
        /// </summary>
        public decimal MarginRigth
        {
            get { return decMarginRigth; }
            set { decMarginRigth = value; }
        }

        /// <summary>
        /// PrinterName
        ///
        /// </summary>
        public string PrinterName
        {
            get { return strPrinterName; }
            set { strPrinterName = value; }
        }

        /// <summary>
        /// Copies
        ///
        /// </summary>
        public int Copies
        {
            get { return intCopies; }
            set { intCopies = value; }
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
        public int? UpdatedUser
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
        public int? DeletedUser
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

        public const String colReportID = "ReportID";
        public const String colReportName = "ReportName";
        public const String colReportNameChar = "ReportNameChar";
        public const String colFileRDLC = "FileRDLC";
        public const String colDescription = "Description";
        public const String colPageSize = "PageSize";
        public const String colSizeWidth = "SizeWidth";
        public const String colSizeHeigth = "SizeHeigth";
        public const String colPixelWidth = "PixelWidth";
        public const String colPixelHeigth = "PixelHeigth";
        public const String colMarginTop = "MarginTop";
        public const String colMarginBottom = "MarginBottom";
        public const String colMarginLeft = "MarginLeft";
        public const String colMarginRigth = "MarginRigth";
        public const String colPrinterName = "PrinterName";
        public const String colIsActive = "IsActive";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";
        public const String colCopies = "Copies";
        public const String colLandscape = "Landscape";
        #endregion


    }
}
