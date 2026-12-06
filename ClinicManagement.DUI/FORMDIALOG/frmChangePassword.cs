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
    public partial class frmChangePassword : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.SYS.User objUser = null;
        Library.WebCore.ResultMessage objResultMessage = null;
        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            labelUser.Text = Globals.Default.objLoginUser.UserName + " - " + Globals.Default.objLoginUser.FullName;
            textOldPassword.Focus();
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textOldPassword.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mật khẩu cũ!");
                textOldPassword.Focus();
                return false;
            }

            string strNewPassword = string.Empty;
            if (!string.IsNullOrWhiteSpace(textOldPassword.Text.Trim()))
            {
                using (MD5 md5 = MD5.Create())
                {
                    strNewPassword = MD5Encryptor.Encrypt(md5, this.textOldPassword.Text);
                }
            }

            if (strNewPassword != Globals.Default.objLoginUser.Password)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Mật khẩu cũ không đúng!");
                textOldPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textNewPassword.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mật khẩu mới!");
                textNewPassword.Focus();
                return false;
            }

            if (textNewPassword.Text.Trim().Length < 6)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Mật khẩu tối thiểu 6 ký tự!");
                textNewPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textConfirmPassword.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập xác nhận mật khẩu!");
                textConfirmPassword.Focus();
                return false;
            }

            if (textNewPassword.Text.Trim() != textConfirmPassword.Text.Trim())
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Xác nhận mật khẩu không trùng khớp!");
                textConfirmPassword.Focus();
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

            string strNewPassword = string.Empty;
            if (!string.IsNullOrWhiteSpace(textNewPassword.Text.Trim()))
            {
                using (MD5 md5 = MD5.Create())
                {
                    strNewPassword = MD5Encryptor.Encrypt(md5, this.textNewPassword.Text);
                }
            }

            objResultMessage = new ClinicManagement.DA.SYS.DA_User().ChangePassword(Globals.Default.objLoginUser.UserID, strNewPassword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Đổi mật khẩu thành công!");
        }

        private void frmChangePassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }


        private void textPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }
    }
}
