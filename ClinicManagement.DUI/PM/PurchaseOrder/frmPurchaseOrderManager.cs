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

namespace ClinicManagement.DUI.PM
{
    public partial class frmPurchaseOrderManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public frmPurchaseOrderManager()
        {
            InitializeComponent();
        }

        private void frmPurchaseOrderManager_Load(object sender, EventArgs e)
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
                            case "mnuItemAddInputVoucher":
                                mnuItemAddInputVoucher.Enabled = row.Active;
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
            ucStore.InitControl(true, true);
            dteFromDate.EditValue = DateTime.Now.AddDays(-7).Date;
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
            objResultMessage = new ClinicManagement.DA.PM.DA_PurchaseOrder().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin đơn đặt hàng!");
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
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_PurchaseOrder_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            //if (!btnEdit.Enabled)
            //    return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn đơn đặt hàng để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            frmPurchaseOrder frm = new frmPurchaseOrder(true);
            frm.StartPosition = FormStartPosition.CenterScreen;
            //frm.IsShowFormDialog = true;
            frm.IsShowProductSearchControl = false;
            frm.VoucherID = row["PURCHASEORDERID"].ToString();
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


        private void mnuItemPrintPurchaseOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (!mnuItemPrintPurchaseOrder.Enabled)
                    return;

                if (grdViewData.FocusedRowHandle < 0)
                {
                    MessageBoxObject.MessagesWarning(this, "Vui lòng chọn đơn đặt hàng để in!");
                    return;
                }
                DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
                if (row == null)
                    return;

                BO.PM.PurchaseOrder objPurchaseOrder = null;
                objResultMessage = new ClinicManagement.DA.PM.DA_PurchaseOrder().LoadInfo(ref objPurchaseOrder, row["PURCHASEORDERID"].ToString());
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }

                if (objPurchaseOrder != null)
                {
                    string reportPath = string.Empty;

                    ClinicManagement.BO.MD.Report objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDPurchaseOrder"]));
                    if (objReport != null)
                    {
                        reportPath = objReport.FileRDLC;
                    }
                    else
                        reportPath = "\\PRINTS\\rptPurchaseOrder_A4.rdlc";

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    
                    var list = objPurchaseOrder.PurchaseOrderDetailList.ToList();
                    if (!Globals.bolViewSalePrice)
                        list.ForEach(item => { item.InputPrice = 0; item.DiscountPercent = 0; item.VAT = 0;});
                    dsData.Value = list;

                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "NH_" + objPurchaseOrder.PurchaseOrderID + "_" + objPurchaseOrder.OrderDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objPurchaseOrder);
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

        private void frmPurchaseOrderManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
        }

        private void mnuItemAddInputVoucher_Click(object sender, EventArgs e)
        {
            if (!mnuItemAddInputVoucher.Enabled)
                return;

            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn đơn đặt hàng để nhập kho!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            BO.PM.PurchaseOrder objPurchaseOrder = null;
            objResultMessage = new ClinicManagement.DA.PM.DA_PurchaseOrder().LoadInfo(ref objPurchaseOrder, row["PURCHASEORDERID"].ToString());
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }

            // get data
            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@PURCHASEORDERID", objPurchaseOrder.PurchaseOrderID.Trim()
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "PM_PURCHASEORDER_GETINPUT", objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null || dtbData.Rows.Count == 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Đơn đặt hàng đã được nhập kho đủ!");
                return;
            }

            frmInputVoucher frm = new frmInputVoucher();
            frm.dtbDataOrder = dtbData;
            frm.objPurchaseOrder = objPurchaseOrder;
            frm.Show();
        }

        //private void mnuItemAddInputVoucher_Click(object sender, EventArgs e)
        //{
        //    if (!mnuItemAddInputVoucher.Enabled)
        //        return;

        //    if (grdViewData.FocusedRowHandle < 0)
        //    {
        //        MessageBoxObject.MessagesWarning(this, "Vui lòng chọn đơn đặt hàng để thanh toán!");
        //        return;
        //    }
        //    DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
        //    if (row == null)
        //        return;

        //    BO.PM.PurchaseOrder objPurchaseOrder = null;
        //    objResultMessage = new ClinicManagement.DA.PM.DA_PurchaseOrder().LoadInfo(ref objPurchaseOrder, row["PURCHASEORDERID"].ToString());
        //    if (objResultMessage.IsError)
        //    {
        //        Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
        //        return;
        //    }
        //    if (objPurchaseOrder.Remain <= 0)
        //    {
        //        MessageBoxObject.MessagesWarning(this, "Phiếu đã được thanh toán đủ!");
        //        return;
        //    }

        //    ACC.frmVoucher frm = new ACC.frmVoucher();
        //    frm.bolIsSpend = -1;
        //    //frm.PurchaseOrder = objPurchaseOrder;
        //    if (frm.ShowDialog() == DialogResult.OK)
        //    {
        //        LoadData();
        //    }
        //}
    }
}
