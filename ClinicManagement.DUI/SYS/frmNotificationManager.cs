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

namespace ClinicManagement.DUI.SYS
{
    public partial class frmNotificationManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public frmNotificationManager()
        {
            InitializeComponent();
        }

        private void frmNotificationManager_Load(object sender, EventArgs e)
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            dteFromDate.EditValue = DateTime.Now.Date.AddDays(-1);
            dteToDate.EditValue = DateTime.Now;
            LoadData();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (!btnSearch.Enabled)
                return;

            btnSearch.Enabled = false;
            LoadData();
            btnSearch.Enabled = true;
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

            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@KeyWord", Globals.BoDauTiengViet(textKeyword.Text.Trim()),
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate,
                "@UserID", Globals.Default.objLoginUser.UserID
            };
            objResultMessage = new ClinicManagement.DA.SYS.DA_Notification().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin thông báo!");
                return;
            }
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_Notification_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            MnuItemWatched_Click(null, null);
        }

        private void GrdViewData_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "colNo" && e.RowHandle > -1)
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        private void MnuItemWatched_Click(object sender, EventArgs e)
        {
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn đơn hàng để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            BO.SYS.Notification objNoti = new BO.SYS.Notification();
            objNoti.NotificationID = row["NOTIFICATIONID"].ToString();
            objNoti.IsActive = false;
            objResultMessage = new DA.SYS.DA_Notification().Update(objNoti);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
            }
            else
            {
                LoadData();
            }

        }

        private void frmNotificationManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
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
