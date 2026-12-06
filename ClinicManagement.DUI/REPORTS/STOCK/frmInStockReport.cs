using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.REPORTS.STOCK
{
    public partial class frmInStockReport : DevExpress.XtraEditors.XtraForm
    {
        private Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbSubGroup = null;
        public frmInStockReport()
        {
            InitializeComponent();
        }

        private void frmInStockReport_Load(object sender, EventArgs e)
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
            ucInputType.InitControl(true);

            dteFromDate.EditValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
            dteToDate.EditValue = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            LoadSubGroup();

            colPrice.Visible = colTotalAmount.Visible = Globals.bolViewInputPrice;
            colPrice.OptionsColumn.ShowInCustomizationForm = colTotalAmount.OptionsColumn.ShowInCustomizationForm =
                Globals.bolViewInputPrice;
        }

        private void LoadSubGroup()
        {
            dtbSubGroup = null;
            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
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

            string strSubGroupID = string.Empty;
            Int32[] selectedRowHandles = gridViewSubGroup.GetSelectedRows();
            for (int i = 0; i < selectedRowHandles.Length; i++)
            {
                strSubGroupID += "<" + ((DataRowView)gridViewSubGroup.GetRow(selectedRowHandles[i])).Row["SUBGROUPID"].ToString() + ">";
            }


            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@StoreID", ucStore.StoreID,
                "@CustomerID", customerControl1.CustomerID,
                "@ProductID", productSearchControl1.ProductID,
                "@SubGroupID", strSubGroupID,
                "@InputTypeID", ucInputType.InputTypeIDList,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "INV_INSTOCK_REPORT", objKeyword);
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
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "Report_InStock_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            ////if (!btnEdit.Enabled)
            ////    return;
            //if (grdViewData.FocusedRowHandle < 0)
            //{
            //    MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu để xem!");
            //    return;
            //}
            //DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            //if (row == null)
            //    return;

            //if (Convert.ToInt32(row["ISINPUT"]) == 1)
            //{

            //    ClinicManagement.DUI.PM.frmInputVoucher frm = new ClinicManagement.DUI.PM.frmInputVoucher();
            //    frm.StartPosition = FormStartPosition.CenterScreen;
            //    frm.IsShowFormDialog = true;
            //    frm.IsShowProductSearchControl = false;
            //    frm.VoucherID = row["VOUCHERID"].ToString();
            //    if (frm.ShowDialog() == DialogResult.OK)
            //        LoadData();
            //}
            //else {
            //    ClinicManagement.DUI.PM.frmOutputVoucher frm = new ClinicManagement.DUI.PM.frmOutputVoucher();
            //    frm.StartPosition = FormStartPosition.CenterScreen;
            //    frm.IsShowFormDialog = true;
            //    frm.IsShowProductSearchControl = false;
            //    frm.VoucherID = row["VOUCHERID"].ToString();
            //    if (frm.ShowDialog() == DialogResult.OK)
            //        LoadData();
            //}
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

        private void frmInStockReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
        }
    }
}
