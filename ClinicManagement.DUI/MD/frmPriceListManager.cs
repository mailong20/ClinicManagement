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
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.Data.OleDb;
using System.IO;
using System.Text.RegularExpressions;

namespace ClinicManagement.DUI.MD
{
    public partial class frmPriceListManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        private bool bolIsAllowEdit = false;
        private bool bolIsAllowDeleted = false;

        public frmPriceListManager()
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

        private void frmPriceListManager_Load(object sender, EventArgs e)
        {
            InitControl();
        }

        private void InitControl()
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            textKeyword.Focus();
        }


        private void LoadData()
        {
            DataTable dtbData = null;
            object[] objKeyword = new object[]
            {
                "@IsDeleted", chkIsDeleted.Checked,
                "@IsActive", -1,
                "@KeyWord", Globals.BoDauTiengViet(textKeyword.Text.Trim())
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_PriceList().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin bảng giá!");
                return;
            }
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
            btnEdit.Enabled = bolIsAllowEdit && !chkIsDeleted.Checked;
            btnDeleted.Enabled = bolIsAllowDeleted && !chkIsDeleted.Checked;
            colDeletedUser.Visible = chkIsDeleted.Checked;
            colDeletedDate.Visible = chkIsDeleted.Checked;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!btnSearch.Enabled)
                return;
            btnSearch.Enabled = false;
            LoadData();
            btnSearch.Enabled = true;
        }

        private void textKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSearch_Click(null, null);
        }




        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_ListList_" + string.Format("{0:yyMMdd}",DateTime.Now));
        }

        private void grdControlMain_DoubleClick(object sender, EventArgs e)
        {
            btnEdit_Click(null, null);
        }

        private void frmPriceListManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
                btnAdd_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.E)
                btnEdit_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.D)
                btnDeleted_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.S)
                btnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
            else if (e.Control && e.KeyCode == Keys.F)
            {
                textKeyword.Focus();
                textKeyword.SelectAll();
            }
        }


        private void frmPriceListManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!btnAdd.Enabled)
                return;
            FORMDIALOG.frmPriceList frm = new FORMDIALOG.frmPriceList();
            frm.ShowDialog();
            if (frm.bolIsReloadPage)
                LoadData();
            textKeyword.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!btnEdit.Enabled)
                return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn bảng giá để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            ClinicManagement.BO.MD.PriceList objPriceList = null;
            objResultMessage = new ClinicManagement.DA.MD.DA_PriceList().LoadInfo(ref objPriceList, Convert.ToInt32(row["PRICELISTID"]));
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (objPriceList != null)
            {
                FORMDIALOG.frmPriceList frm = new FORMDIALOG.frmPriceList();
                frm.objPriceList = objPriceList;
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();
                textKeyword.Focus();
            }
        }

        private void btnDeleted_Click(object sender, EventArgs e)
        {
            if (!btnDeleted.Enabled)
                return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn bảng giá để hủy!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;
            string strPriceListName = row["PriceList"].ToString();
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy bảng giá [" + strPriceListName.Trim() + "]?", 2) == DialogResult.Yes)
            {
                ClinicManagement.BO.MD.PriceList objPriceList = new BO.MD.PriceList();
                objPriceList.PriceListID = Convert.ToInt32(row["PRICELISTID"]);
                objPriceList.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_PriceList().Delete(objPriceList);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy bảng giá thành công!");

                LoadData();
                textKeyword.Focus();
            }
        }
    }
}
