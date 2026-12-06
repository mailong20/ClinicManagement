using System;
namespace ClinicManagement.BO.SYS
{
    public partial class ConfigSystems
    {
        #region Member Variables

        private int intConfigID = 0;
        private int intVATType = 0;
        private int intDefaultVATType = 0;
        private bool bolInactiveWhenClickClose = false;
        private bool bolAllowsNegativeValuesOutput = true;
        private int intUpdatedUser = 0;
        private int intCustomerIDDefault = 0;
        private int intProductIDDefault = 0;
        private int intProductUnitIDDefault = 0;
        #endregion

        #region Properties
        /// <summary>
        /// CustomerIDDefault
        ///
        /// </summary>
        public int CustomerIDDefault
        {
            get { return intCustomerIDDefault; }
            set { intCustomerIDDefault = value; }
        }

        /// <summary>
        /// CustomerIDDefault
        ///
        /// </summary>
        public int ProductIDDefault
        {
            get { return intProductIDDefault; }
            set { intProductIDDefault = value; }
        }

        /// <summary>
        /// ProductUnitIDDefault
        ///
        /// </summary>
        public int ProductUnitIDDefault
        {
            get { return intProductUnitIDDefault; }
            set { intProductUnitIDDefault = value; }
        }

        /// <summary>
        /// UserID
        ///
        /// </summary>
        public int ConfigID
        {
            get { return intConfigID; }
            set { intConfigID = value; }
        }

        /// <summary>
        /// TitleText
        ///
        /// </summary>
        public int VATType
        {
            get { return intVATType; }
            set { intVATType = value; }
        }
         /// <summary>
        /// TitleText
        ///
        /// </summary>
        public int DefaultVATType
        {
            get { return intDefaultVATType; }
            set { intDefaultVATType = value; }
        }

        /// <summary>
        /// ContentText
        ///
        /// </summary>
        public bool InactiveWhenClickClose
        {
            get { return bolInactiveWhenClickClose; }
            set { bolInactiveWhenClickClose = value; }
        }
        /// <summary>
        /// ContentText
        ///
        /// </summary>
        public bool AllowsNegativeValuesOutput
        {
            get { return bolAllowsNegativeValuesOutput; }
            set { bolAllowsNegativeValuesOutput = value; }
        }

        
        /// <summary>
        /// CreatedUser
        ///
        /// </summary>
        public int UpdatedUser
        {
            get { return intUpdatedUser; }
            set { intUpdatedUser = value; }
        }

        #endregion

        #region Column Names

        public const String colConfigID = "ConfigID";
        public const String colVATType = "VATType";
        public const String colDefaultVATType = "DefaultVATType";
        public const String colInactiveWhenClickClose = "InactiveWhenClickClose";
        public const String colAllowsNegativeValuesOutput = "AllowsNegativeValuesOutput";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colCustomerIDDefault = "CustomerIDDefault";
        public const String colProductIDDefault = "ProductIDDefault";
        public const String colProductUnitIDDefault = "ProductUnitIDDefault";
        #endregion


    }
}
