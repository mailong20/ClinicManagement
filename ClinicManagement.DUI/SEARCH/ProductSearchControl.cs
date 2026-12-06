using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ClinicManagement.DUI.SEARCH
{
    public partial class ProductSearchControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbProduct;
        private int _ProductID = -1;
        public int ProductID
        {
            get { return _ProductID; }
            set
            {
                _ProductID = value;
                if (_ProductID > 0)
                    LoadProductInfo(_ProductID);
            }
        }

        private int _ProductUnitID = -1;
        public int ProductUnitID
        {
            get { return _ProductUnitID; }
            set
            {
                _ProductUnitID = value;
            }
        }

        private string _ProductName;
        public string ProductName
        {
            get { return _ProductName; }
            set
            {
                _ProductName = value;
                textProductName.Text = _ProductName;
            }
        }

        private BO.MD.Product _objProduct;
        public BO.MD.Product objProduct
        {
            get { return _objProduct; }
            set { _objProduct = value; }
        }


        public ProductSearchControl()
        {
            InitializeComponent();
        }

        public void InitControl()
        {
        }

        public bool SearchProduct(string keyword)
        {
            object[] objKeyword = new object[] {
                "@IsActive", true,
                "@ProductCode", textProductCode.Text.Trim(),
                "@KEYWORD", Globals.BoDauTiengViet(keyword.Trim())
            };


            objResultMessage = new ClinicManagement.DA.MD.DA_Product().SearchByCode(ref dtbProduct, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }
            if (dtbProduct != null && dtbProduct.Rows.Count > 0)
            {
                objProduct = new BO.MD.Product();
                objProduct.ProductID = Convert.ToInt32(dtbProduct.Rows[0]["PRODUCTID"]);
                objProduct.ProductUnitID = Convert.ToInt32(dtbProduct.Rows[0]["PRODUCTUNITID"]);
                objProduct.ProductCode = Convert.ToString(dtbProduct.Rows[0]["PRODUCTCODE"]);
                objProduct.ProductName = Convert.ToString(dtbProduct.Rows[0]["PRODUCTNAME"]);
                objProduct.SubGroupID = Convert.ToInt32(dtbProduct.Rows[0]["SUBGROUPID"]);
                objProduct.VatTypeID = Convert.ToInt32(dtbProduct.Rows[0]["VATTYPEID"]);
                objProduct.Vat = Convert.ToDecimal(dtbProduct.Rows[0]["VAT"]);

                this.ProductName = textProductName.Text = objProduct.ProductName;
                this.ProductID = objProduct.ProductID;
                this.ProductUnitID = objProduct.ProductUnitID;
                textProductCode.Text = objProduct.ProductCode;
                textProductCode.Properties.Appearance.ForeColor = Color.Empty;
                return true;
            }
            else
            {
                if (keyword == "")
                {
                    textProductCode.Properties.Appearance.ForeColor = Color.Red;
                }
            }


            return false;
        }

        public bool LoadProductInfo(int intProductID)
        {
            BO.MD.Product Product = null;
            objResultMessage = new ClinicManagement.DA.MD.DA_Product().LoadInfo(ref Product, intProductID);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }
            if (Product != null)
            {
                textProductCode.Text = Product.ProductCode;
                this.ProductName = textProductName.Text = Product.ProductName;
                this.ProductUnitID = Product.ProductUnitID;
                objProduct = Product;
                return true;
            }
            return false;
        }

        private void textProductCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrEmpty(textProductCode.Text) && SearchProduct(""))
                {
                    if (this.ValueChanged != null)
                        this.ValueChanged(this, e);
                }
            }

        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            ClinicManagement.DUI.SEARCH.frmProductSearch frm = new SEARCH.frmProductSearch();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.Product != null)
                {
                    objProduct = frm.Product;
                    this.ProductName = textProductName.Text = objProduct.ProductName;
                    this.ProductID = objProduct.ProductID;
                    this.ProductUnitID = objProduct.ProductUnitID;
                    textProductCode.Text = objProduct.ProductCode;

                    if (this.ValueChanged != null)
                        this.ValueChanged(this, e);
                }
            }
        }

        private void textProductCode_TextChanged(object sender, EventArgs e)
        {
            if (textProductCode.Text.Trim() == "")
            {
                this.objProduct = null;
                this.ProductID = -1;
                this.ProductUnitID = -1;
                textProductName.Text = string.Empty;

                if (this.ValueChanged != null)
                    this.ValueChanged(this, e);
            }
        }

        private void textProductName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(textProductName.Text))
            {
                ClinicManagement.DUI.SEARCH.frmProductSearch frm = new SEARCH.frmProductSearch();
                frm.strKeyWord = textProductName.Text;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.Product != null)
                    {
                        objProduct = frm.Product;
                        this.ProductName = textProductName.Text = objProduct.ProductName;
                        this.ProductID = objProduct.ProductID;
                        this.ProductUnitID = objProduct.ProductUnitID;
                        textProductCode.Text = objProduct.ProductCode;

                        if (this.ValueChanged != null)
                            this.ValueChanged(this, e);
                    }
                }
            }
        }

        public void FocusProduct()
        {
            textProductCode.Focus();
        }

        private void textProductCode_GotFocus(object sender, System.EventArgs e)
        {
            this.BeginInvoke(new Action(() => ((TextEdit)sender).SelectAll()));
        }
    }
}
