using System;
using System.Data;
using System.Windows.Forms;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.REPORTS.CASHBOOK
{
    public partial class frmCashBookReport : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public frmCashBookReport()
        {
            InitializeComponent();
        }

        private void frmCashBookReport_Load(object sender, EventArgs e)
        {
            grdViewData.OptionsLayout.Columns.StoreLayout = true;
            grdViewData.OptionsLayout.StoreAllOptions = false;
            GridLayoutHelper.Load(this, grdViewData);

            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            ucStore.InitControl(false, true);
            dteFromDate.EditValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
            dteToDate.EditValue = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            comboPaymentMethod.SelectedItem = "TM";
            if (!Globals.bolViewInputPrice)
                colPrice.Visible = false;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (!btnSearch.Enabled)
                return;
            btnSearch.Enabled = false;
            if (!ValidData())
            {
                btnSearch.Enabled = true;
                return;
            }
            LoadData();

            btnSearch.Enabled = true;
        }

        private bool ValidData()
        {
            if (dteFromDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn từ ngày!");
                dteFromDate.Focus();
                return false;
            }
            if (dteToDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn đến ngày!");
                dteToDate.Focus();
                return false;
            }
            if (Convert.ToDateTime(dteToDate.EditValue) < Convert.ToDateTime(dteFromDate.EditValue))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Từ ngày không được lớn hơn đến ngày!");
                dteFromDate.Focus();
                return false;
            }

            TimeSpan tspan = Convert.ToDateTime(dteToDate.EditValue) - Convert.ToDateTime(dteFromDate.EditValue);
            if (tspan.TotalDays > Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"]))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, $"Chỉ xem báo cáo trong {Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"])} ngày!");
                dteFromDate.Focus();
                return false;
            }
            //if (ucStore.StoreID < 1)
            //{
            //    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
            //    ucStore.Focus();
            //    return false;
            //}
            if (comboPaymentMethod.SelectedItem is null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Quỹ tiền");
                comboPaymentMethod.Focus();
                return false;
            }
            return true;
        }
        private void TextKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                LoadData();
        }

        private void LoadData()
        {
            DateTime dtFromDate = DateTime.Now.Date;
            DateTime dtToDate = DateTime.Now.Date;
            if (dteFromDate.EditValue != null)
                dtFromDate = Convert.ToDateTime(dteFromDate.EditValue).Date;
            if (dteToDate.EditValue != null)
                dtToDate = Convert.ToDateTime(dteToDate.EditValue).Date;

            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@PaymentMethod", comboPaymentMethod.SelectedItem.ToString(),
                "@StoreID", ucStore.StoreID,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "INV_CASHBOOK_REPORT", objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin dữ liệu báo cáo!");
                return;
            }

            //for (int i = 0; i < dtbData.Rows.Count; i++)
            //{
            //    if (i > 0)
            //        dtbData.Rows[i]["STOCK"] = Convert.ToDecimal(dtbData.Rows[i - 1]["STOCK"]) + (Convert.ToDecimal(dtbData.Rows[i]["ISINPUT"]) * Convert.ToDecimal(dtbData.Rows[i]["QUANTITYUNIT"]));
            //}
            
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();

            try
            {
                vndAmount.EditValue = Decimal.Parse(dtbData.Rows[dtbData.Rows.Count-1]["BALANCE"].ToString());
            }
            catch { }
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "Report_StockCard_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            //if (!btnEdit.Enabled)
            //    return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu để xem!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            if (Convert.ToInt32(row["ISSPEND"]) != 0) // phiếu thu
            {

                ACC.frmVoucher frm = new ACC.frmVoucher();
                frm.bolIsSpend = Convert.ToInt32(row["ISSPEND"]);
                frm.voucherID = row["VOUCHERID"].ToString();
                frm.ShowDialog();
                if (frm.bolIsReloadPage)
                    LoadData();
            }
        }

        private void GrdViewData_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "colNo" && e.RowHandle > -1)
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (!buttonPrint.Enabled)
                return;
            buttonPrint.Enabled = false;
            Globals.PrintGrid(grdControlMain);
            buttonPrint.Enabled = true;
        }

        private void frmCashBookReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
        }
    }
}
