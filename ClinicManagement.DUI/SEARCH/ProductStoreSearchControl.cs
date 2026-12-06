using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ClinicManagement.DUI.SEARCH
{
    public partial class ProductStoreSearchControl : UserControl
    {
        public delegate int SelectionProduct(DataRow rowProduct, decimal quantity, bool isSum);

        public event SelectionProduct SelectedProduct;

        private DataTable dtbProductUnit;
        private Library.WebCore.ResultMessage objResultMessage = null;
        private bool bolIsSum = Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["SelectedIsSum"]);

        public ProductStoreSearchControl()
        {
            InitializeComponent();
        }
        private int _StoreID = 0;
        public int StoreID
        {
            get { return _StoreID; }
            set { 
                _StoreID = value;
                if (dtbProductUnit != null)
                {
                    dtbProductUnit.Rows.Clear();
                    grdMain.DataSource = dtbProductUnit;
                    grdMain.RefreshDataSource();
                }
            }
        }

        private int _PriceMode = 0; // 0 hiện tất cả: 1: Saleprice, 2 InputPrice
        public int PriceMode
        {
            get { return _PriceMode; }
            set
            {
                _PriceMode = value;
                colSalePrice.Visible = (_PriceMode == 0 | _PriceMode == 1) & Globals.bolViewSalePrice;
                colInputPrice.Visible = (_PriceMode == 0 | _PriceMode == 2) & Globals.bolViewInputPrice;
            }
        }

        private void textKeyword_TextChanged(object sender, EventArgs e)
        {
            if (lkuSearchBy.SelectedIndex != 2)
                timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            SearchProduct();
        }

        private void textKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (lkuSearchBy.SelectedIndex != 2)
                    vndQuantity.Focus();
                else
                    SearchProduct();
            }
            else if (e.KeyCode == Keys.Up)
            {
                int index = grvMain.FocusedRowHandle;
                if (index <= 0)
                    index = 0;
                else
                    index -= 1;

                grvMain.FocusedRowHandle = index;
            }
            else if (e.KeyCode == Keys.Down)
            {
                int index = grvMain.FocusedRowHandle;
                if (index >= grvMain.RowCount - 1)
                    index = grvMain.RowCount - 1;
                else
                    index += 1;
                grvMain.FocusedRowHandle = index;
            }
        }

        private void ProductStoreSearchControl_Load(object sender, EventArgs e)
        {
            textKeyword.Enter += TextEdit_Enter;
            vndQuantity.Enter += TextEdit_Enter;
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grvMain);
            lkuSearchBy.SelectedIndex = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ProductSearchType"]);
        }

        public void ClearSearch()
        {
            textKeyword.Text = string.Empty;
            vndQuantity.EditValue = 1.00;
            SearchProduct();
        }

        public void ResetQuantity()
        {
            vndQuantity.EditValue = 1.00;
        }

        public bool SearchProduct()
        {
            object[] objKeyword = new object[] {
                "@STOREID", StoreID,
                "@SEARCHTYPE", lkuSearchBy.SelectedIndex,
                "@BARCODE", textKeyword.Text.Trim(),
                "@KEYWORD", Globals.BoDauTiengViet(textKeyword.Text.Trim())
            };

            objResultMessage = new ClinicManagement.DA.MD.DA_ProductStore().SearchData(ref dtbProductUnit, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }
            if (dtbProductUnit != null)
            {
                grdMain.DataSource = dtbProductUnit;
                grdMain.RefreshDataSource();

                if (lkuSearchBy.SelectedIndex == 2) // BARCODE
                {
                    if (dtbProductUnit.Rows.Count == 1)
                        btnUpdate_Click(null, null);
                }
                return true;
            }
            else
            {
                textKeyword.Properties.Appearance.ForeColor = Color.Red;
            }
            return false;
        }

        private void lkuSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            vndQuantity.EditValue = 1.00;
            ClinicManagement.DUI.Properties.Settings.Default["ProductSearchType"] = lkuSearchBy.SelectedIndex;
            ClinicManagement.DUI.Properties.Settings.Default.Save();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (grvMain.FocusedRowHandle > -1)
            {
                if (this.SelectedProduct != null)
                    this.SelectedProduct((DataRow)grvMain.GetDataRow(grvMain.FocusedRowHandle), Convert.ToDecimal(vndQuantity.EditValue), bolIsSum);

                if (lkuSearchBy.SelectedIndex == 2)
                    vndQuantity.EditValue = 1.00;

                textKeyword.Focus();
            }
        }


        private void vndQuantity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnUpdate_Click(null, null);
        }

        private void vndQuantity_GotFocus(object sender, System.EventArgs e)
        {
            this.BeginInvoke(new Action(() => ((TextEdit)sender).SelectAll()));
        }

        public void FocusSearchProduct()
        {
            textKeyword.Focus();
        }

        public void ChangeFilterMode()
        {
            int count = lkuSearchBy.Properties.Items.Count;
            if (count == 0) return;

            int currentIndex = lkuSearchBy.SelectedIndex;
            lkuSearchBy.SelectedIndex = currentIndex < 0 ? 0 : (currentIndex + 1) % count;
        }

        private void vndQuantity_EditValueChanged(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(vndQuantity.EditValue) < 0)
                vndQuantity.EditValue = 1.00;
        }

        private void mnuItemSelectNotSum_Click(object sender, EventArgs e)
        {
            if (grvMain.FocusedRowHandle > -1)
            {
                if (this.SelectedProduct != null)
                    this.SelectedProduct((DataRow)grvMain.GetDataRow(grvMain.FocusedRowHandle), Convert.ToDecimal(vndQuantity.EditValue), false);

                if (lkuSearchBy.SelectedIndex == 1)
                    vndQuantity.EditValue = 1.00;

                textKeyword.Focus();
            }
        }


        private void grvMain_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.Clicks == 2 && e.Button == MouseButtons.Left)
            {
                btnUpdate_Click(null, null);
            }
        }

        private void TextEdit_Enter(object sender, EventArgs e)
        {
            ((TextEdit)sender).SelectAll();
        }
    }
}
