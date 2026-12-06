using Microsoft.Reporting.WinForms;
using System;
using System.Data;
using System.Windows.Forms;

namespace ClinicManagement.DUI.REPORTS.STOCK
{
    public partial class frmSummaryStockReport : DevExpress.XtraEditors.XtraForm
    {
        private Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbSubGroup = null;
        private DataTable dtbCategory = null;
        private string reportDate = null;

        public frmSummaryStockReport()
        {
            InitializeComponent();
        }

        private void frmSummaryStockReport_Load(object sender, EventArgs e)
        {
            this.InitControl();            
        }

        private void InitControl()
        {
            grdViewData.OptionsLayout.Columns.StoreLayout = true;
            grdViewData.OptionsLayout.StoreAllOptions = false;
            GridLayoutHelper.Load(this, grdViewData);

            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(gridViewSubGroup);
            ucStore.InitControl(false, true);
            dteFromDate.EditValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
            dteToDate.EditValue = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            LoadDataCategory();
            
            colBeginAmt.Visible = colInputAmt.Visible =
                colOutputAmt.Visible = colEndAmt.Visible = 
                Globals.bolViewInputPrice;
            colBeginAmt.OptionsColumn.ShowInCustomizationForm = colInputAmt.OptionsColumn.ShowInCustomizationForm =
                colOutputAmt.OptionsColumn.ShowInCustomizationForm = colEndAmt.OptionsColumn.ShowInCustomizationForm =
                Globals.bolViewInputPrice;

            gridViewCategory_FocusedRowChanged(null, null);
        }

        private void LoadDataCategory()
        {
            dtbSubGroup = null;
            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@IsActive", -1,
                "@KeyWord", string.Empty
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_Category().SearchData(ref dtbCategory, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            grdCategory.DataSource = dtbCategory;
            grdCategory.Refresh();

        }


        private void LoadSubGroup()
        {
            DataRow row = (DataRow)gridViewCategory.GetDataRow(gridViewCategory.FocusedRowHandle);
            int intCateId = -1;
            if (row != null)
                intCateId = Convert.ToInt32(row["CATEGORYID"]);
            dtbSubGroup = null;
            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@IsActive", -1,
                "@CategoryId", intCateId,
                "@KeyWord", string.Empty
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_SubGroup().SearchData(ref dtbSubGroup, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            grdSubGroup.DataSource = dtbSubGroup;
            grdSubGroup.Refresh();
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
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, string.Format("Chỉ xem báo cáo trong {0} ngày!", Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"])));
                dteFromDate.Focus();
                return false;
            }
            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                ucStore.Focus();
                return false;
            }
            //if (productSearchControl1.ProductID < 1)
            //{
            //    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hàng hóa, dịch vụ!");
            //    productSearchControl1.Focus();
            //    productSearchControl1.FocusProduct();
            //    return false;
            //}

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

            reportDate = $"Từ ngày {dtFromDate:dd/MM/yyyy} đến ngày {dtToDate:dd/MM/yyyy}";

            string strSubGroupID = string.Empty;
            
            Int32[] selectedRowHandles = gridViewSubGroup.GetSelectedRows();

            for (int i = 0; i < selectedRowHandles.Length; i++)
            {
                strSubGroupID += "<" + ((DataRowView)gridViewSubGroup.GetRow(selectedRowHandles[i])).Row["SUBGROUPID"].ToString() + ">";
            }
            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@ProductID", productSearchControl1.ProductID,
                "@StoreID", ucStore.StoreID,
                "@SubGroupID", strSubGroupID,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "INV_SUMMARYSTOCK_REPORT", objKeyword);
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
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "Report_SummaryStock_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            if (grdViewData.FocusedRowHandle < 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Vui lòng chọn sản phẩm để xem!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            frmStockCard frm = new frmStockCard();
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.objProduct = new BO.MD.Product();
            frm.objProduct.ProductID = Convert.ToInt32(row["PRODUCTID"]);
            frm.Show();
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
            ReportDataSource dsData = new ReportDataSource();
            dsData.Name = "dsTonKho";
            dsData.Value = grdControlMain.DataSource;

            string rptName = "\\PRINTS\\rptSummaryStock.rdlc";
            PRINTS.frmPrints frm = new PRINTS.frmPrints();
            frm.display_name = "Báo cáo xuất-nhập-tồn";
            frm.reportParameters = Globals.SetReportParameters(1, "BÁO CÁO TỔNG HỢP XUẤT-NHẬP-TỒN", reportDate);
            frm.reportDataSource = dsData;
            frm.strFileRdlc = rptName;
            frm.Show();
            buttonPrint.Enabled = true;
        }

        private void frmSummaryStockReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                buttonPrint_Click(null, null);
        }

        private void gridViewCategory_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            LoadSubGroup();
        }
    }
}
