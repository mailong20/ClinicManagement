using System;
using System.Data;
using System.Windows.Forms;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.SEARCH
{
    public partial class frmProductSearch : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public BO.MD.Product Product = null;
        public string strKeyWord = string.Empty;
        public frmProductSearch()
        {
            InitializeComponent();
        }

        private void frmProductSearch_Load(object sender, EventArgs e)
        {
            InitControl();
            
        }

        public void LoadData()
        {
            timer1.Stop();
            Product = null;
            DataTable dtbData = null;

            object[] objKeyword = new object[] {
                "@IsDeleted", false,
                "@IsActive", -1,
                "@SubGroupID", -1,
                "@SubGroupIDList", string.Empty,
                "@KeyWord", Globals.BoDauTiengViet(textKeyword.Text.Trim()),
                "@TakeNumber", 100
            };

            objResultMessage = new ClinicManagement.DA.MD.DA_Product().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
        }

        private void InitControl()
        {
            grdViewData.OptionsLayout.Columns.StoreLayout = true;
            grdViewData.OptionsLayout.StoreAllOptions = false;
            GridLayoutHelper.Load(this, grdViewData);

            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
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

            Product = null;
            objResultMessage = new ClinicManagement.DA.MD.DA_Product().LoadInfo(ref Product, Convert.ToInt32(row["PRODUCTID"]));
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (Product != null)
            {
                this.DialogResult = DialogResult.OK;
            }
        }

        private void frmProductSearch_KeyDown(object sender, KeyEventArgs e)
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

        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            btnUpdate_Click(null, null);
        }
    }
}
