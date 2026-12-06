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
using Microsoft.Reporting.WinForms;

namespace ClinicManagement.DUI.SALE
{
    public partial class frmQuoteVoucherManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public frmQuoteVoucherManager()
        {
            InitializeComponent();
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
                            case "mnuItemAddOutputVoucher":
                                mnuItemAddOutputVoucher.Enabled = row.Active;
                                break;
                            case "btnExportExcel":
                                btnExportExcel.Enabled = row.Active;
                                break;
                            case "mnuItemCopyQuotation":
                                mnuItemCopyQuotation.Enabled = row.Active;
                                break;
                        }
                    }
                }
            }

            colAmount.Visible = colTotalAmount.Visible = colVATAmount.Visible =
                colDiscountPercent.Visible = colVAT.Visible =
                colDiscountAmount.Visible = colSurcharge.Visible = colDiscount.Visible =
                Globals.bolViewSalePrice;

            colAmount.OptionsColumn.ShowInCustomizationForm = colTotalAmount.OptionsColumn.ShowInCustomizationForm = colVATAmount.OptionsColumn.ShowInCustomizationForm =
                colDiscountPercent.OptionsColumn.ShowInCustomizationForm = colVAT.OptionsColumn.ShowInCustomizationForm =
                colDiscountAmount.OptionsColumn.ShowInCustomizationForm =
                colSurcharge.OptionsColumn.ShowInCustomizationForm = colDiscount.OptionsColumn.ShowInCustomizationForm =
                Globals.bolViewSalePrice;
        }

        private void frmQuoteVoucherManager_Load(object sender, EventArgs e)
        {
            grdViewData.OptionsLayout.Columns.StoreLayout = true;
            grdViewData.OptionsLayout.StoreAllOptions = false;
            GridLayoutHelper.Load(this, grdViewData);
            InitControl();
        }

        private void InitControl()
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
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
                "@StoreID", ucStore.StoreIDList,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.SM.DA_QuoteVoucher().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin phiếu đặt hàng!");
                return;
            }
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
            colReasonDeleted.Visible = chkIsDeleted.Checked;
            colDeletedUser.Visible = chkIsDeleted.Checked;
            colDeletedDate.Visible = chkIsDeleted.Checked;
            mnuItemPrint.Enabled = !chkIsDeleted.Checked;
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_QuoteVoucher_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            //if (!btnEdit.Enabled)
            //    return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu đặt hàng để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;
            if (grdViewData.FocusedColumn.FieldName == "OUTPUTVOUCHERID" && row["OUTPUTVOUCHERID"].ToString() != "")
            {
                PM.frmQuickSalesOrder frm = new PM.frmQuickSalesOrder(true);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.IsShowProductSearchControl = false;
                frm.VoucherID = row["OUTPUTVOUCHERID"].ToString();
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();
                textKeyword.Focus();
            }
            else
            {
                frmQuoteVoucher frm = new frmQuoteVoucher(true);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.IsShowProductSearchControl = false;
                frm.VoucherID = row["QUOTEVOUCHERID"].ToString();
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

        private void mnuItemAddOutputVoucher_Click(object sender, EventArgs e)
        {
            if (!mnuItemAddOutputVoucher.Enabled)
                return;

            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu đặt hàng!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            BO.SM.QuoteVoucher objQuoteVoucher = null;
            objResultMessage = new ClinicManagement.DA.SM.DA_QuoteVoucher().LoadInfo(ref objQuoteVoucher, row["QUOTEVOUCHERID"].ToString());
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }

            if (objQuoteVoucher != null)
            {
                PM.frmQuickSalesOrder frm = new PM.frmQuickSalesOrder();
                frm.IsShowProductSearchControl = false;
                frm.quoteVoucher = objQuoteVoucher;
                frm.IsSalesForm = true;
                frm.ShowDialog();

                LoadData();
            }
        }


        private void PrintQuoteVoucher(int intReportType)
        {
            try
            {
                if (grdViewData.FocusedRowHandle < 0)
                {
                    MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu đặt hàng để in!");
                    return;
                }
                DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
                if (row == null)
                    return;

                BO.SM.QuoteVoucher objQuoteVoucher = null;
                objResultMessage = new ClinicManagement.DA.SM.DA_QuoteVoucher().LoadInfo(ref objQuoteVoucher, row["QUOTEVOUCHERID"].ToString());
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }

                if (objQuoteVoucher != null)
                {
                    string reportPath = string.Empty;

                    ClinicManagement.BO.MD.Report objReport = null;
                    if (intReportType == 1) // Quotation
                        objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDQuoteVoucher"]));
                    else if (intReportType == 2) // OutputVoucher
                        objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDOutputVoucher"]));
                    if (objReport != null)
                    {
                        reportPath = objReport.FileRDLC;
                    }
                    else
                        reportPath = "\\PRINTS\\rptQuoteVoucher_A4.rdlc";

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    dsData.Value = objQuoteVoucher.QuoteVoucherDetailList.ToList();

                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "BG_" + objQuoteVoucher.QuoteVoucherID + "_" + objQuoteVoucher.QuoteDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objQuoteVoucher);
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

        private void frmQuoteVoucherManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
        }


        private void mnuItemPrintQuotation_Click(object sender, EventArgs e)
        {
            PrintQuoteVoucher(1);
        }

        private void mnuItemPrintOutputVoucher_Click(object sender, EventArgs e)
        {
            PrintOutputVoucher(2);
        }

        private void PrintOutputVoucher(int intReportType)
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

                if (row["OUTPUTVOUCHERID"].ToString() == "")
                {
                    MessageBoxObject.MessagesWarning(this, "đặt hàng chưa được tạo phiếu xuất kho!");
                    return;
                }
                BO.PM.OutputVoucher objOutputVoucher = null;
                objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().LoadInfo(ref objOutputVoucher, row["OUTPUTVOUCHERID"].ToString());
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }

                if (objOutputVoucher != null)
                {
                    string reportPath = string.Empty;

                    ClinicManagement.BO.MD.Report objReport = null;
                    if (intReportType == 1) // Invoice
                        objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDInvoice"]));
                    else if (intReportType == 2) // OutputVoucher
                        objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDOutputVoucher"]));
                    if (objReport != null)
                    {
                        reportPath = objReport.FileRDLC;
                    }
                    else
                        reportPath = "\\PRINTS\\rptOutputVoucher_A5_F.rdlc";

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    dsData.Value = objOutputVoucher.OutputVoucherDetailList.ToList();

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

        private void mnuItemCopyQuotation_Click(object sender, EventArgs e)
        {
            if (!mnuItemCopyQuotation.Enabled)
                return;
            mnuItemCopyQuotation.Enabled = false;

            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu đặt hàng để sao chép!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            BO.SM.QuoteVoucher objQuoteVoucher = null;
            objResultMessage = new ClinicManagement.DA.SM.DA_QuoteVoucher().LoadInfo(ref objQuoteVoucher, row["QUOTEVOUCHERID"].ToString());
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }

            if (objQuoteVoucher != null && !objQuoteVoucher.IsDeleted)
            {
                SALE.frmQuoteVoucher frm = new frmQuoteVoucher();
                frm.objQuoteVoucherCopy = objQuoteVoucher;
                //frm.IsSalesForm = true;
                frm.ShowDialog();
            }
            mnuItemCopyQuotation.Enabled = true;
        }

        private void mnuItemPrint_Click(object sender, EventArgs e)
        {
            PrintQuoteVoucher(1);
        }
    }
}
