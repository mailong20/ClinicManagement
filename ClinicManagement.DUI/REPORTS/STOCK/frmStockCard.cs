using System;
using System.Data;
using System.Windows.Forms;
using DevExpress.XtraReports.UI;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.REPORTS.STOCK
{
    public partial class frmStockCard : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        private string filter = string.Empty;
        private BO.MD.Product Product = null;
        public frmStockCard()
        {
            InitializeComponent();
        }

        public BO.MD.Product objProduct = null;

        private void frmStockCard_Load(object sender, EventArgs e)
        {
            grdViewData.OptionsLayout.Columns.StoreLayout = true;
            grdViewData.OptionsLayout.StoreAllOptions = false;
            GridLayoutHelper.Load(this, grdViewData);
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            ucStore.InitControl(false, true);
            dteFromDate.EditValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
            dteToDate.EditValue = DateTime.Now.Date.AddDays(1).AddSeconds(-1);

            colPrice.Visible = Globals.bolViewInputPrice;
            colPrice.OptionsColumn.ShowInCustomizationForm = Globals.bolViewInputPrice;

            InitControl();
        }

        private void InitControl()
        {
            if (objProduct != null)
            {
                ucProduct.ProductID = objProduct.ProductID;
                this.FormBorderStyle = FormBorderStyle.Sizable;

                BtnSearch_Click(null, null);
                this.StartPosition = FormStartPosition.CenterScreen;
            }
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
            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                ucStore.Focus();
                return false;
            }
            if (ucProduct.ProductID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hàng hóa, dịch vụ!");
                ucProduct.Focus();
                ucProduct.FocusProduct();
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
                dtFromDate = Convert.ToDateTime(dteFromDate.EditValue);
            if (dteToDate.EditValue != null)
                dtToDate = Convert.ToDateTime(dteToDate.EditValue);

            filter = $"Từ ngày {dtFromDate:dd/MM/yyyy} đến {dtToDate:dd/MM/yyyy}";
            Product = ucProduct.objProduct;

            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@ProductID", ucProduct.ProductID,
                "@StoreID", ucStore.StoreID,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "INV_WAREHOUSE_CARD", objKeyword);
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

            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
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

            if (Convert.ToInt32(row["ISINPUT"]) == 1)
            {

                ClinicManagement.DUI.PM.frmInputVoucher frm = new ClinicManagement.DUI.PM.frmInputVoucher(true);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.IsShowProductSearchControl = false;
                frm.VoucherID = row["VOUCHERID"].ToString();
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
            else {
                ClinicManagement.DUI.PM.frmOutputVoucher frm = new ClinicManagement.DUI.PM.frmOutputVoucher(true);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.IsShowProductSearchControl = false;
                frm.VoucherID = row["VOUCHERID"].ToString();
                if (frm.ShowDialog() == DialogResult.OK)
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
            var report = new rptStockCard();
            report.Parameters["REPORT_TITLE"].Value = "SỔ CHI TIẾT SẢN PHẨM";
            report.Parameters["FILTER"].Value = filter;
            report.Parameters["PRODUCT_NAME"].Value = Product.ProductName;
            report.Parameters["PRODUCT_CODE"].Value = Product.ProductCode;
            if (grdControlMain.DataSource is DataTable dataTable && dataTable.Rows.Count > 0)
            {
                DataRow lastRow = dataTable.Rows[dataTable.Rows.Count - 1];
                report.Parameters["END_STOCK"].Value = lastRow["STOCK"];
            }
            report.RequestParameters = false;
            report.DataSource = grdControlMain.DataSource;
            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.AutoShowParametersPanel = false;
            printTool.ShowPreviewDialog();
            buttonPrint.Enabled = true;
        }

        private void frmStockCard_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
        }
    }
}
