using System;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmConfirmPassword : DevExpress.XtraEditors.XtraForm
    {
        public frmConfirmPassword()
        {
            InitializeComponent();
        }

        private void frmConfirmPassword_Load(object sender, EventArgs e)
        {
        }

        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textConfirmPassword.Text))
            {
                textConfirmPassword.Focus();
                return;
            }

            using (MD5 md5 = MD5.Create())
            {
                string password = MD5Encryptor.Encrypt(md5, this.textConfirmPassword.Text);
                if (Globals.Default.objLoginUser.Password != password)
                {
                    //Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Mật khẩu không đúng!");
                    labelWarning.Visible = true;
                    textConfirmPassword.Focus();
                    textConfirmPassword.SelectAll();
                    return;
                }
            }

            this.DialogResult = DialogResult.OK;
        }

        private void frmConfirmPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textConfirmPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnUpdate.Focus();
                if (!string.IsNullOrWhiteSpace(textConfirmPassword.Text))
                    btnUpdate_Click(null, null);
            }
        }

        private void textConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            labelWarning.Visible = false;
        }
    }
}
