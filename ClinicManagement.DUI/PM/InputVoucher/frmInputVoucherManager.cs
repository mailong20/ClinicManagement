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
    public partial class frmInputVoucherManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public frmInputVoucherManager()
        {
            InitializeComponent();
        }

        private void frmInputVoucherManager_Load(object sender, EventArgs e)
        {
            grdViewData.OptionsLayout.Columns.StoreLayout = true;
            grdViewData.OptionsLayout.StoreAllOptions = false;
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
                colSurcharge.Visible = colDiscount.Visible =
                Globals.bolViewInputPrice;

            colAmount.OptionsColumn.ShowInCustomizationForm = colTotalAmount.OptionsColumn.ShowInCustomizationForm = colVATAmount.OptionsColumn.ShowInCustomizationForm =
                colDiscountPercent.OptionsColumn.ShowInCustomizationForm = colVAT.OptionsColumn.ShowInCustomizationForm =
                colDiscountAmount.OptionsColumn.ShowInCustomizationForm = colPaid.OptionsColumn.ShowInCustomizationForm = colRemain.OptionsColumn.ShowInCustomizationForm =
                colSurcharge.OptionsColumn.ShowInCustomizationForm = colDiscount.OptionsColumn.ShowInCustomizationForm =
                Globals.bolViewInputPrice;
        }

        private void InitControl()
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            inputTypeControl1.InitControl(true);
            ucStore.InitControl(true, true);
            dteFromDate.EditValue = DateTime.Now.Date;
            dteToDate.EditValue = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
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
                "@InputTypeID", inputTypeControl1.InputTypeIDList,
                "@StoreID", ucStore.StoreIDList,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucher().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin phiếu nhập!");
                return;
            }
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
            colReasonDeleted.Visible = chkIsDeleted.Checked;
            colDeletedUser.Visible = chkIsDeleted.Checked;
            colDeletedDate.Visible = chkIsDeleted.Checked;
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_InputVoucher_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            //if (!btnEdit.Enabled)
            //    return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu nhập để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            frmInputVoucher frm = new frmInputVoucher(true);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.IsShowProductSearchControl = false;
            frm.VoucherID = row["INPUTVOUCHERID"].ToString();
            if (frm.ShowDialog() == DialogResult.OK)
                LoadData();
            textKeyword.Focus();
        }

        private void GrdViewData_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "colNo" && e.RowHandle > -1)
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }


        private void mnuItemPrintInputVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                if (!mnuItemPrintInputVoucher.Enabled)
                    return;

                if (grdViewData.FocusedRowHandle < 0)
                {
                    MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu nhập để in!");
                    return;
                }
                DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
                if (row == null)
                    return;

                BO.PM.InputVoucher objInputVoucher = null;
                objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucher().LoadInfo(ref objInputVoucher, row["INPUTVOUCHERID"].ToString());
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }

                if (objInputVoucher != null)
                {
                    string reportPath = string.Empty;

                    ClinicManagement.BO.MD.Report objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDInputVoucher"]));
                    if (objReport != null)
                    {
                        reportPath = objReport.FileRDLC;
                    }
                    else
                        reportPath = "\\PRINTS\\rptInputVoucher_A4.rdlc";

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    var list = objInputVoucher.InputVoucherDetailList.ToList();
                    if (!Globals.bolViewSalePrice)
                        list.ForEach(item => { item.InputPrice = 0; item.DiscountPercent = 0; item.VAT = 0;});
                    dsData.Value = list;

                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "NH_" + objInputVoucher.InputVoucherID + "_" + objInputVoucher.InputDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objInputVoucher);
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

        private void frmInputVoucherManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
            {
                var report = new ClinicManagement.DUI.DEVREPORTS.rptInputVoucherManager();
                report.Parameters["REPORT_TITLE"].Value = "DANH SÁCH PHIẾU NHẬP KHO";
                report.RequestParameters = false;
                report.DataSource = grdControlMain.DataSource;

                ReportPrintTool printTool = new ReportPrintTool(report);
                printTool.AutoShowParametersPanel = false;
                printTool.ShowPreviewDialog();
            }
        }

        private void mnuItemPayment_Click(object sender, EventArgs e)
        {
            if (!mnuItemPayment.Enabled)
                return;

            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu nhập để thanh toán!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            BO.PM.InputVoucher objInputVoucher = null;
            objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucher().LoadInfo(ref objInputVoucher, row["INPUTVOUCHERID"].ToString());
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (objInputVoucher.PaidOff >= objInputVoucher.TotalAmount)
            {
                MessageBoxObject.MessagesWarning(this, "Phiếu đã được thanh toán đủ!");
                return;
            }

            ACC.frmVoucher frm = new ACC.frmVoucher();
            frm.bolIsSpend = -1;
            frm.inputVoucher = objInputVoucher;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void frmInputVoucherManager_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
    }
}
