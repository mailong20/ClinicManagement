using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class VatType
    {
        #region Member Variables

        private int intVatTypeID = 0;
        private string strVatTypeName = string.Empty;
        private int intVAT = 0;

        #endregion

        #region Properties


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
        /// VatTypeName
        ///
        /// </summary>
        public string VatTypeName
        {
            get { return strVatTypeName; }
            set { strVatTypeName = value; }
        }

        /// <summary>
        /// VAT
        ///
        /// </summary>
        public int VAT
        {
            get { return intVAT; }
            set { intVAT = value; }
        }

        #endregion

        #region Column Names

        public const String colVatTypeID = "VatTypeID";
        public const String colVatTypeName = "VatTypeName";
        public const String colVAT = "VAT";

        #endregion


    }
}
