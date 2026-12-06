using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class Product
    {
        #region Member Variables

        private int intProductID = 0;
        private int intProductUnitID = 0;
        private string strProductCode = string.Empty;
        private string strProductCodeChar = string.Empty;
        private string strProductName = string.Empty;
        private string strProductNameChar = string.Empty;
        private int intSubGroupID = 0;
        private int intVatTypeID = -1;
        private decimal intVat = 0;
        private string strVatTypeName = string.Empty;
        private int intQuantityUnitID = 0;
        private string strInvoiceProductName = string.Empty;
        private decimal decMinQuantityInStock = 0;
        private bool bolIsScale = false;
        private bool bolIsInvoice = false;
        private string strDescription = string.Empty;
        private string strColorName = string.Empty;
        private int intColorID = 0;
        private int intSizeID = 0;
        private bool bolIsService = false;

        private string strSizeName = string.Empty;
        private string strDescriptionChar = string.Empty;
        private bool bolIsActive = false;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;

        private int intCustomerID = 0;
        private decimal decCommission = 0;
        private bool bolAttribute01 = false;
        private int intAttribute02 = -1;
        private decimal decAttribute03 = -1;
        private string strAttribute04 = string.Empty;
        private string strAttributeName01 = string.Empty;
        private string strAttributeName02 = string.Empty;
        private string strAttributeName03 = string.Empty;
        private string strAttributeName04 = string.Empty;
        #endregion

        #region Properties

        public int CustomerID
        {
            get { return intCustomerID; }
            set { intCustomerID = value; }
        }

        public decimal Commision
        {
            get { return decCommission; }
            set { decCommission = value; }
        }

        public bool Attribute01
        {
            get { return bolAttribute01; }
            set { bolAttribute01 = value; }
        }

        public int Attribute02
        {
            get { return intAttribute02; }
            set { intAttribute02 = value; }
        }

        public decimal Attribute03
        {
            get { return decAttribute03; }
            set { decAttribute03 = value; }
        }

        public string Attribute04
        {
            get { return strAttribute04; }
            set { strAttribute04= value; }
        }

        public string AttributeName01
        {
            get { return strAttributeName01; }
            set { strAttributeName01 = value; }
        }

        public string AttributeName02
        {
            get { return strAttributeName02; }
            set { strAttributeName02 = value; }
        }

        public string AttributeName03
        {
            get { return strAttributeName03; }
            set { strAttributeName03 = value; }
        }

        public string AttributeName04
        {
            get { return strAttributeName04; }
            set { strAttributeName04 = value; }
        }

        /// <summary>
        /// ProductID
        ///
        /// </summary>
        public int ProductID
        {
            get { return intProductID; }
            set { intProductID = value; }
        }

        /// <summary>
        /// ProductUnitID
        ///
        /// </summary>
        public int ProductUnitID
        {
            get { return intProductUnitID; }
            set { intProductUnitID = value; }
        }

        /// <summary>
        /// ProductCode
        ///
        /// </summary>
        public string ProductCode
        {
            get { return strProductCode; }
            set { strProductCode = value; }
        }

        /// <summary>
        /// ProductCodeChar
        ///
        /// </summary>
        public string ProductCodeChar
        {
            get { return strProductCodeChar; }
            set { strProductCodeChar = value; }
        }

        /// <summary>
        /// ProductName
        ///
        /// </summary>
        public string ProductName
        {
            get { return strProductName; }
            set { strProductName = value; }
        }

        /// <summary>
        /// ProductNameChar
        ///
        /// </summary>
        public string ProductNameChar
        {
            get { return strProductNameChar; }
            set { strProductNameChar = value; }
        }

        /// <summary>
        /// SubGroupID
        ///
        /// </summary>
        public int SubGroupID
        {
            get { return intSubGroupID; }
            set { intSubGroupID = value; }
        }

        /// <summary>
        /// VatTypeID
        ///
        /// </summary>
        public int VatTypeID
        {
            get { return intVatTypeID; }
            set { intVatTypeID = value; }
        }

        /// <summary>
        /// Vat
        ///
        /// </summary>
        public decimal Vat
        {
            get { return intVat; }
            set { intVat = value; }
        }

        /// <summary>
        /// VatTypeName
        ///
        /// </summary>
        public string VatTypeName
        {
            get { return strVatTypeName; }
            set { strVatTypeName = value; }
        }

        /// <summary>
        /// QuantityUnitID
        ///
        /// </summary>
        public int QuantityUnitID
        {
            get { return intQuantityUnitID; }
            set { intQuantityUnitID = value; }
        }

        /// <summary>
        /// InvoiceProductName
        ///
        /// </summary>
        public string InvoiceProductName
        {
            get { return strInvoiceProductName; }
            set { strInvoiceProductName = value; }
        }

        /// <summary>
        /// MinQuantityInStock
        ///
        /// </summary>
        public decimal MinQuantityInStock
        {
            get { return decMinQuantityInStock; }
            set { decMinQuantityInStock = value; }
        }

        /// <summary>
        /// IsScale
        ///
        /// </summary>
        public bool IsScale
        {
            get { return bolIsScale; }
            set { bolIsScale = value; }
        }

        /// <summary>
        /// IsInvoice
        ///
        /// </summary>
        public bool IsInvoice
        {
            get { return bolIsInvoice; }
            set { bolIsInvoice = value; }
        }

        /// <summary>
        /// IsService
        ///
        /// </summary>
        public bool IsService
        {
            get { return bolIsService; }
            set { bolIsService = value; }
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
        /// ColorID
        ///
        /// </summary>
        public int ColorID
        {
            get { return intColorID; }
            set { intColorID = value; }
        }

        /// <summary>
        /// SizeID
        ///
        /// </summary>
        public int SizeID
        {
            get { return intSizeID; }
            set { intSizeID = value; }
        }


        /// <summary>
        /// Color
        ///
        /// </summary>
        public string ColorName
        {
            get { return strColorName; }
            set { strColorName = value; }
        }

        

        /// <summary>
        /// Size
        ///
        /// </summary>
        public string SizeName
        {
            get { return strSizeName; }
            set { strSizeName = value; }
        }

        /// <summary>
        /// DescriptionChar
        ///
        /// </summary>
        public string DescriptionChar
        {
            get { return strDescriptionChar; }
            set { strDescriptionChar = value; }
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

        public const String colProductID = "ProductID";
        public const String colProductUnitID = "ProductUnitID";
        public const String colProductCode = "ProductCode";
        public const String colProductCodeChar = "ProductCodeChar";
        public const String colProductName = "ProductName";
        public const String colProductNameChar = "ProductNameChar";
        public const String colSubGroupID = "SubGroupID";
        public const String colVatTypeID = "VatTypeID";
        public const String colVat = "Vat";
        public const String colVatTypeName = "VatTypeName";
        public const String colQuantityUnitID = "QuantityUnitID";
        public const String colInvoiceProductName = "InvoiceProductName";
        public const String colMinQuantityInStock = "MinQuantityInStock";
        public const String colIsScale = "IsScale";
        public const String colIsInvoice = "IsInvoice";
        public const String colDescription = "Description";
        public const String colColorID = "ColorID";
        public const String colSizeID = "SizeID";
        public const String colColorName = "ColorName";
        public const String colSizeName = "SizeName";
        public const String colDescriptionChar = "DescriptionChar";
        public const String colIsActive = "IsActive";
        public const String colIsService = "IsService";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";



        public const String colCustomerID = "CustomerID";
        public const String colCommission = "Commission";
        public const String colAttribute01 = "Attribute01";
        public const String colAttribute02 = "Attribute02";
        public const String colAttribute03 = "Attribute03";
        public const String colAttribute04 = "Attribute04";
        public const String colAttributeName01 = "AttributeName01";
        public const String colAttributeName02 = "AttributeName02";
        public const String colAttributeName03 = "AttributeName03";
        public const String colAttributeName04 = "AttributeName04";
        #endregion


    }
}
