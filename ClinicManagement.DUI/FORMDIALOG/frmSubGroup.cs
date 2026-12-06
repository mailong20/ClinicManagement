using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Security.Cryptography;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmSubGroup : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.SubGroup objSubGroup = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        private DataTable dtbCategory = null;
        public frmSubGroup()
        {
            InitializeComponent();
        }

        private void frmSubGroup_Load(object sender, EventArgs e)
        {
            ucCategory.InitControl(false, false);
            if (objSubGroup != null)
            {
                bolIsUpdated = true;
                textSubGroupCode.Text = objSubGroup.SubGroupCode;
                textSubGroupName.Text = objSubGroup.SubGroupName;
                textDescription.Text = objSubGroup.Description;
                chkIsActive.Checked = objSubGroup.IsActive;
                ucCategory.CategoryID = objSubGroup.CategoryId;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private bool ValidData()
        {
            if (ucCategory.CategoryID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn ngành hàng!");
                ucCategory.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textSubGroupCode.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mã nhóm hàng!");
                textSubGroupCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textSubGroupName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên nhóm hàng!");
                textSubGroupName.Focus();
                return false;
            }
            return true;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;
            if (!ValidData())
                return;
            if (!bolIsUpdated)
                objSubGroup = new BO.MD.SubGroup();
            objSubGroup.SubGroupCode = textSubGroupCode.Text.Trim();
            objSubGroup.SubGroupCodeChar = Globals.BoDauTiengViet(textSubGroupCode.Text);
            objSubGroup.SubGroupName = textSubGroupName.Text.Trim();
            objSubGroup.SubGroupNameChar = Globals.BoDauTiengViet(textSubGroupName.Text);
            objSubGroup.Description = textDescription.Text.Trim();
            objSubGroup.IsActive = chkIsActive.Checked;
            objSubGroup.CategoryId = ucCategory.CategoryID;
            if (bolIsUpdated)
            {
                objSubGroup.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_SubGroup().Update(objSubGroup);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objSubGroup.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_SubGroup().Insert(objSubGroup);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu nhóm hàng thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textSubGroupCode.Focus();
                textSubGroupCode.SelectAll();
            }
        }

        private void frmSubGroup_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void textSubGroupID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }
    }
}
