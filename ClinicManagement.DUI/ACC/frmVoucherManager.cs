using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.ACC
{
    public partial class frmVoucherManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        private bool bolIsAllowEdit = false;
        private bool bolIsAllowDeleted = false;

        private int intIsSpend = 1;
        public int IsSpend
        {
            get { return intIsSpend; }
            set
            {
                intIsSpend = value;
                if (IsSpend == 1)
                {
                    colPayer.Caption = "Người nộp tiền";
                    colCashier.Caption = "Người thu tiền";
                }
                else {
                    colPayer.Caption = "Người nhận tiền";
                    colCashier.Caption = "Người chi tiền";
                }
            }
        }
        public frmVoucherManager()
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
                            case "btnAdd":
                                btnAdd.Enabled = row.Active;
                                break;
                            case "btnEdit":
                                btnEdit.Enabled = bolIsAllowEdit = row.Active;
                                break;
                            case "btnDeleted":
                                btnDeleted.Enabled = bolIsAllowDeleted = row.Active;
                                break;
                            case "btnExportExcel":
                                btnExportExcel.Enabled = row.Active;
                                break;
                        }
                    }
                }
            }
        }


        private void frmVoucherManager_Load(object sender, EventArgs e)
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            dteFromDate.EditValue = DateTime.Now.Date;
            dteToDate.EditValue = DateTime.Now;
            voucherTypeControl1.InitControl(IsSpend, true);
            customerGroupControl1.InitControl(true);
            ucStore.InitControl(true, true);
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
                dtFromDate = Convert.ToDateTime(dteFromDate.EditValue).Date;
            if (dteToDate.EditValue != null)
                dtToDate = Convert.ToDateTime(dteToDate.EditValue).Date;

            int intSalesUserID = -1;
            if (Globals.Default.objLoginUser.Office != "KT" && Globals.Default.objLoginUser.Office != "QL")
                intSalesUserID = Globals.Default.objLoginUser.UserID;

            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@IsSpend", IsSpend,
                "@IsDeleted", chkIsDeleted.Checked,
                "@KeyWord", Globals.BoDauTiengViet(textKeyword.Text.Trim()),
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate,
                "@VoucherTypeID", voucherTypeControl1.VoucherTypeIDList,
                "@CustomerGroupID", customerGroupControl1.CustomerGroupIDList,
                "@StoreID", ucStore.StoreIDList
            };
            objResultMessage = new ClinicManagement.DA.ACC.DA_Voucher().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin phiếu!");
                return;
            }
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
            colReasonDeleted.Visible = chkIsDeleted.Checked;
            colDeletedUser.Visible = chkIsDeleted.Checked;
            colDeletedDate.Visible = chkIsDeleted.Checked;
            btnEdit.Enabled = !chkIsDeleted.Checked & bolIsAllowEdit;
            btnDeleted.Enabled = !chkIsDeleted.Checked & bolIsAllowDeleted;
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_Voucher_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            BtnEdit_Click(null, null);
        }

        private void GrdViewData_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "colNo" && e.RowHandle > -1)
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!btnAdd.Enabled)
                return;
            ACC.frmVoucher frm = new frmVoucher();
            frm.bolIsSpend = IsSpend;
            frm.ShowDialog();
            if (frm.bolIsReloadPage)
                LoadData();
            textKeyword.Focus();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (!btnEdit.Enabled)
                return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            ACC.frmVoucher frm = new frmVoucher();
            frm.bolIsSpend = IsSpend;
            frm.voucherID = row["VOUCHERID"].ToString();
            frm.ShowDialog();
            if (frm.bolIsReloadPage)
                LoadData();
            textKeyword.Focus();
        }

        private void BtnDeleted_Click(object sender, EventArgs e)
        {
            if (!btnDeleted.Enabled)
                return;

            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu để hủy!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy phiếu?", 1) == DialogResult.No)
            {
                return;
            }

            BO.ACC.Voucher objVoucher = new BO.ACC.Voucher();
            objVoucher.VoucherID = row["VOUCHERID"].ToString();
            objVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;
            objResultMessage = new ClinicManagement.DA.ACC.DA_Voucher().Delete(objVoucher);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy phiếu thành công!");
            LoadData();

            //SYSFORM.frmInputString frm = new SYSFORM.frmInputString();
            //frm.IsAllowEmpty = false;
            //frm.Text = "Lý do hủy phiếu";
            //frm.ShowDialog();
            //if (!string.IsNullOrEmpty(frm.ContentString))
            //{
                
            //}
        }

        private void mnuItemPrintVoucher_Click(object sender, EventArgs e)
        {
            if (!mnuItemPrintVoucher.Enabled)
                return;

            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu để in!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            BO.ACC.Voucher objVoucher = null;
            objResultMessage = new ClinicManagement.DA.ACC.DA_Voucher().LoadInfo(ref objVoucher, row["VOUCHERID"].ToString());
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }

            if (objVoucher != null)
            {
                string reportPath = string.Empty;

                ClinicManagement.BO.MD.Report objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDVoucher"]));
                
                if (objReport != null)
                {
                    reportPath = objReport.FileRDLC;
                }
                else
                    reportPath = "\\PRINTS\\rptVoucher_A5_D.rdlc";

                try
                {
                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.reportParameters = Globals.SetReportParameters(objVoucher);
                    frm.strFileRdlc = reportPath;
                    frm.Show();
                }
                catch (Exception ex)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, ex.Message);
                }
                finally
                {
                }
            }
        }

        private void frmVoucherManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
                BtnAdd_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.E)
                BtnEdit_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.D)
                BtnDeleted_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
            else if (e.Control && e.KeyCode == Keys.F)
            {
                textKeyword.Focus();
                textKeyword.SelectAll();
            }
        }
    }
}
