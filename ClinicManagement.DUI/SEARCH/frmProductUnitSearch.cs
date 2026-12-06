using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.SEARCH
{
    public partial class frmProductUnitSearch : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public BO.MD.ProductUnit ProductUnit = null;
        public int StoreID = -1;
        public string ProductStoreID = string.Empty;
        public string strKeyWord = string.Empty;

        public delegate void ProductUnitSelectedHandler(
            BO.MD.ProductUnit productUnit,
            string productStoreId
            );
        private bool IsCloseForm = true;


        public event ProductUnitSelectedHandler OnProductUnitSelected;

        public frmProductUnitSearch(bool _isCloseForm = true)
        {
            InitializeComponent();
            IsCloseForm = _isCloseForm;
        }

        private void frmProductUnitSearch_Load(object sender, EventArgs e)
        {
            InitControl();
        }

        public void LoadData()
        {
            timer1.Stop();
            ProductUnit = null;
            DataTable dtbProductUnit = null;

            object[] objKeyword = new object[] {
                "@STOREID", StoreID,
                "@ISBARCODE", false,
                "@BARCODE", textKeyword.Text.Trim(),
                "@KEYWORD", Globals.BoDauTiengViet(textKeyword.Text.Trim())
            };

            objResultMessage = new ClinicManagement.DA.MD.DA_ProductStore().SearchData(ref dtbProductUnit, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbProductUnit != null)
            {
                grdControlMain.DataSource = dtbProductUnit;
                grdControlMain.RefreshDataSource();
            }
            else
            {
                textKeyword.Properties.Appearance.ForeColor = Color.Red;
            }
        }

        private void InitControl()
        {
            //if (!Globals.bolViewInputPrice)
            //{
            //    colInputPrice.Visible = false;
            //}
            colInputPrice.Visible = Globals.bolViewInputPrice;
            colSalePrice.Visible = Globals.bolViewSalePrice;

            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            if (StoreID < 1)
                StoreID = Globals.Default.objLoginUser.DefaultStoreID;
            textKeyword.Focus();
            if (!string.IsNullOrEmpty(strKeyWord))
            {
                textKeyword.Text = strKeyWord;
            }
            else
                timer1.Start();
        }

        private bool ValidData()
        {
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn sản phẩm!");
                return false;
            }

            return true;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;
            if (!ValidData())
                return;

            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            ProductUnit = null;
            objResultMessage = new ClinicManagement.DA.MD.DA_ProductUnit().LoadInfo(ref ProductUnit, Convert.ToInt32(row["PRODUCTUNITID"]));
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (ProductUnit != null)
            {
                ProductStoreID = row["PRODUCTSTOREID"].ToString().Trim();
                ProductUnit.Vat = Convert.ToDecimal(row["VAT"]);
                ProductUnit.VatTypeID = Convert.ToInt32(row["VATTYPEID"]);
                ProductUnit.CostPrice = Convert.ToDecimal(row["COSTPRICE"]);

                OnProductUnitSelected?.Invoke(ProductUnit, ProductStoreID);
                if (IsCloseForm)
                    this.DialogResult = DialogResult.OK;
            }
        }

        private void frmProductUnitSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }


        private void Timer1_Tick(object sender, EventArgs e)
        {
            LoadData();
        }

        private void TextKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnUpdate_Click(null, null);
            else if (e.KeyCode == Keys.Up)
            {
                int index = grdViewData.FocusedRowHandle;
                if (index <= 0)
                    index = 0;
                else
                    index -= 1;

                grdViewData.FocusedRowHandle = index;
            }
            else if (e.KeyCode == Keys.Down)
            {
                int index = grdViewData.FocusedRowHandle;
                if (index >= grdViewData.RowCount - 1)
                    index = grdViewData.RowCount - 1;
                else
                    index += 1;
                grdViewData.FocusedRowHandle = index;
            }
        }

        private void TextKeyword_TextChanged(object sender, EventArgs e)
        {
            timer1.Start();
        }


        private void grdControlMain_DoubleClick_1(object sender, EventArgs e)
        {
            btnUpdate_Click(null, null);
        }
    }
}
