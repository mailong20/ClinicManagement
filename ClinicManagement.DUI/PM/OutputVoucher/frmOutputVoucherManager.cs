using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraReports.UI;
using Library.AppCore.LoadControls;
using Microsoft.Reporting.WinForms;

namespace ClinicManagement.DUI.PM
{
    public partial class frmOutputVoucherManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool IsSaleForm = false;
        private enum EPrintType
        {
            Bill_80,
            A5,
            A4,
            BienBanGiaoHang,
            BienBanGiaoHang_KhongGia
        }

        public frmOutputVoucherManager()
        {
            InitializeComponent();
        }

        private void frmOutputVoucherManager_Load(object sender, EventArgs e)
        {
            GridLayoutHelper.Load(this, grdViewData);
            InitControl();
        }


        public void Permission(List<BO.SYS.PermissionUser> permissionUsers, string control_name)
        {
            var permision = permissionUsers.Where(r => r.PermissionType == 2 & r.ControlName == control_name).FirstOrDefault();
            if (permision != null)
            {
                var permissions = permissionUsers.Where(r => r.PermissionType == 3 & r.ParentID == permision.PermissionCode);
                if (permissions != null)
                {
                    foreach (var row in permissions)
                    {
                        switch (row.ControlName)
                        {
                            case "mnuItemPayment":
                                mnuItemPayment.Enabled = row.Active;
                                break;
                            case "btnExportExcel":
                                btnExportExcel.Enabled = row.Active;
                                break;
                        }
                    }
                }
            }
            colAmount.Visible = colTotalAmount.Visible = colVATAmount.Visible =
                colDiscountPercent.Visible = colVAT.Visible =
                colDiscountAmount.Visible = colPaid.Visible = colRemain.Visible =
                //colPaymentFee.Visible = colSurcharge.Visible = colCostTransfer.Visible = 
                colDiscount.Visible =
                Globals.bolViewSalePrice;

            colAmount.OptionsColumn.ShowInCustomizationForm = colTotalAmount.OptionsColumn.ShowInCustomizationForm = colVATAmount.OptionsColumn.ShowInCustomizationForm =
                colDiscountPercent.OptionsColumn.ShowInCustomizationForm = colVAT.OptionsColumn.ShowInCustomizationForm =
                colDiscountAmount.OptionsColumn.ShowInCustomizationForm = colPaid.OptionsColumn.ShowInCustomizationForm = colRemain.OptionsColumn.ShowInCustomizationForm =
                colPaymentFee.OptionsColumn.ShowInCustomizationForm = colSurcharge.OptionsColumn.ShowInCustomizationForm = colDiscount.OptionsColumn.ShowInCustomizationForm =
                colCostTransfer.OptionsColumn.ShowInCustomizationForm =
                Globals.bolViewSalePrice;
        }

        private void InitControl()
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            grdViewData.OptionsLayout.Columns.StoreLayout = true;
            grdViewData.OptionsLayout.StoreAllOptions = false;
            if (IsSaleForm)
            {
                outputTypeControl1.InitControl(false, true);
                outputTypeControl1.Enabled = false;
            }
            else
                outputTypeControl1.InitControl(true, false);
            customerGroupControl1.InitControl(true);
            ucStore.InitControl(true, true);
            repOutputStatus.DataSource = Globals.OutputStatusCache.Copy();
            dteFromDate.EditValue = DateTime.Now.Date;
            dteToDate.EditValue = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            foreach (DevExpress.XtraGrid.Columns.GridColumn col in grdViewData.Columns)
            {
                col.OptionsColumn.AllowEdit = col.FieldName == "OUTPUTSTATUSID";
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
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, string.Format("Chỉ xem báo cáo trong {0} ngày!", Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"])));
                dteFromDate.Focus();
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
            try
            {
                splashScreenManager1.ShowWaitForm();
                DateTime dtFromDate = DateTime.Now.Date;
                DateTime dtToDate = DateTime.Now.Date;
                if (dteFromDate.EditValue != null)
                    dtFromDate = Convert.ToDateTime(dteFromDate.EditValue);
                if (dteToDate.EditValue != null)
                    dtToDate = Convert.ToDateTime(dteToDate.EditValue);

                int intSalesUserID = -1;
                if (Globals.Default.objLoginUser.Office != "KT" && Globals.Default.objLoginUser.Office != "QL")
                    intSalesUserID = Globals.Default.objLoginUser.UserID;

                DataTable dtbData = null;
                object[] objKeyword = new object[] {
                "@IsDeleted", chkIsDeleted.Checked,
                "@KeyWord", Globals.BoDauTiengViet(textKeyword.Text.Trim()),
                "@OutputTypeID", outputTypeControl1.OutputTypeIDList,
                "@CustomerGroupID", customerGroupControl1.CustomerGroupIDList,
                "@StoreID", ucStore.StoreIDList,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
                objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().SearchData(ref dtbData, objKeyword);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                if (dtbData == null)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin phiếu xuất!");
                    return;
                }
                grdControlMain.DataSource = dtbData;
                grdControlMain.RefreshDataSource();
                colReasonDeleted.Visible = chkIsDeleted.Checked;
                colDeletedUser.Visible = chkIsDeleted.Checked;
                colDeletedDate.Visible = chkIsDeleted.Checked;
            }
            finally { splashScreenManager1.CloseWaitForm(); }
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_OutputVoucher_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            //if (!btnEdit.Enabled)
            //    return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu xuất để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            if (Convert.ToBoolean(row["ISSALE"]))
            {
                frmQuickSalesOrder frm = new frmQuickSalesOrder(true);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.IsShowProductSearchControl = true;
                frm.VoucherID = row["OUTPUTVOUCHERID"].ToString();
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
            else {
                frmOutputVoucher frm = new frmOutputVoucher(true);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.IsShowProductSearchControl = true;
                frm.VoucherID = row["OUTPUTVOUCHERID"].ToString();
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();
            
            }
            textKeyword.Focus();
        }

        private void GrdViewData_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "colNo" && e.RowHandle > -1)
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        private void MnuItemAddOutputVoucher_Click(object sender, EventArgs e)
        {
            frmOutputVoucher frm = new frmOutputVoucher();
            if (frm.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void mnuItemPrintInvoice_Click(object sender, EventArgs e)
        {
            if (!mnuItemPrintInvoice.Enabled)
                return;

            PrintOutputVoucher(EPrintType.Bill_80);
        }

        private void mnuItemPrintOutputVoucherA4_Click(object sender, EventArgs e)
        {
            if (!mnuItemPrintOutputVoucherA4.Enabled)
                return;

            PrintOutputVoucher(EPrintType.A4);
        }


        private void PrintOutputVoucher(EPrintType PrintType)
        {
            try
            {
                if (grdViewData.FocusedRowHandle < 0)
                {
                    MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu xuất để in!");
                    return;
                }
                DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
                if (row == null)
                    return;

                BO.PM.OutputVoucher objOutputVoucher = null;
                objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().LoadInfo(ref objOutputVoucher, row["OUTPUTVOUCHERID"].ToString());
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }

                if (objOutputVoucher != null)
                {
                    //Globals.PrintVoucher(objOutputVoucher, "ReportIDInvoice");
                    string reportPath = string.Empty;

                    //ClinicManagement.BO.MD.Report objReport = null;
                    //if (PrintType == EPrintType.Bill_80) // Invoice
                    //    objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDInvoice"]));
                    //else if (PrintType == EPrintType.A4) // OutputVoucher
                    //    objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDOutputVoucher"]));
                    //if (objReport != null)
                    //{
                    //    reportPath = objReport.FileRDLC;
                    //}
                    switch (PrintType)
                    {
                        case EPrintType.Bill_80:
                            reportPath = "\\PRINTS\\rptOutputVoucher_80.rdlc";
                            break;
                        case EPrintType.A5:
                            reportPath = "\\PRINTS\\rptOutputVoucher_A5_F.rdlc";
                            break;
                        case EPrintType.A4:
                            reportPath = "\\PRINTS\\rptOutputVoucher_A4.rdlc";
                            break;
                        case EPrintType.BienBanGiaoHang:
                            reportPath = "\\PRINTS\\rptOutputVoucher_BB_A4.rdlc";
                            break;
                        case EPrintType.BienBanGiaoHang_KhongGia:
                            reportPath = "\\PRINTS\\rptOutputVoucher_BBKG_A4.rdlc";
                            break;
                    }
                    

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    var list = objOutputVoucher.OutputVoucherDetailList.ToList();
                    if (!Globals.bolViewSalePrice)
                        list.ForEach(item => { item.SalePrice = 0; item.DiscountPercent = 0; item.VAT = 0; item.Discount = 0; });
                    dsData.Value = list;

                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "GH_" + objOutputVoucher.OutputVoucherID + "_" + objOutputVoucher.OutputDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objOutputVoucher);
                    frm.reportDataSource = dsData;
                    frm.strFileRdlc = reportPath;
                    frm.Show();

                }
            }
            catch (Exception ex)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, ex.Message);
            }
            finally
            {
            }
        }

        private void frmOutputVoucherManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
            {
                var report = new ClinicManagement.DUI.DEVREPORTS.rptOutputVoucherMannager();
                report.Parameters["REPORT_TITLE"].Value = this.IsSaleForm ? "DANH SÁCH HÓA ĐƠN BÁN HÀNG" : "DANH SÁCH PHIẾU XUẤT KHO";
                report.RequestParameters = false;
                report.DataSource = grdControlMain.DataSource;
                ReportPrintTool printTool = new ReportPrintTool(report);
                printTool.AutoShowParametersPanel = false;
                printTool.ShowPreviewDialog();
            }
        }

        //private void mnuItemBBGH_Click(object sender, EventArgs e)
        //{
        //    if (!mnuItemBBGH.Enabled)
        //        return;

        //    PrintOutputVoucher(EPrintType.BienBanGiaoHang);
        //}

        //private void mnuItemBBGH_KhongGia_Click(object sender, EventArgs e)
        //{
        //    if (!mnuItemBBGH_KhongGia.Enabled)
        //        return;

        //    PrintOutputVoucher(EPrintType.BienBanGiaoHang_KhongGia);
        //}

        private void mnuItemPrintOutputVoucherA5Doc_Click(object sender, EventArgs e)
        {
            if (!mnuItemPrintOutputVoucherA5Doc.Enabled)
                return;

            PrintOutputVoucher(EPrintType.A5);
        }

        private void mnuItemPayment_Click(object sender, EventArgs e)
        {
            if (!mnuItemPayment.Enabled)
                return;

            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu xuất để thanh toán!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            BO.PM.OutputVoucher objOutputVoucher = null;
            objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().LoadInfo(ref objOutputVoucher, row["OUTPUTVOUCHERID"].ToString());
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (objOutputVoucher.PaidOff >= objOutputVoucher.TotalAmount)
            {
                MessageBoxObject.MessagesWarning(this, "Phiếu đã được thanh toán đủ!");
                return;
            }

            ACC.frmVoucher frm = new ACC.frmVoucher();
            frm.bolIsSpend = 1;
            frm.outputVoucher = objOutputVoucher;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void repOutputStatus_EditValueChanged(object sender, EventArgs e)
        {
            if (grdViewData.FocusedRowHandle < 0)
            {
                //MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu xuất để chỉnh sửa!");
                return;
            }
            
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;
            splashScreenManager1.ShowWaitForm();
            DevExpress.XtraEditors.LookUpEdit editor = (sender as DevExpress.XtraEditors.LookUpEdit);
            objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().UpdateStatus(row["OUTPUTVOUCHERID"].ToString(), Convert.ToInt32(editor.EditValue), Globals.Default.objLoginUser.UserID);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
            }
            splashScreenManager1.CloseWaitForm();
        }

        private void frmOutputVoucherManager_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
    }
}
