using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class Product
    {
        #region Member Variables
        private List<ProductImage> _lstProductImage = null;
        private List<ProductUnit> _lstProductUnit = null;

        #endregion

        #region Properties
        public List<ProductImage> ProductImageList
        {
            get { return _lstProductImage; }
            set { _lstProductImage = value; }
        }

        public List<ProductUnit> ProductUnitList
        {
            get { return _lstProductUnit; }
            set { _lstProductUnit = value; }
        }
        #endregion

        #region Column Names


        #endregion


    }
}
