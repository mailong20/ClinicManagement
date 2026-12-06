using DevExpress.LookAndFeel;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ClinicManagement.DUI
{
    public partial class frmLoginForm : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool IsAutoLogin = true;
        public frmLoginForm()
        {
            InitializeComponent();
        }

  
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!btnLogin.Enabled)
                return;

            if (string.IsNullOrWhiteSpace(textUserName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tài khoản!");
                textUserName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textPassword.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mật khẩu!");
                textPassword.Focus();
                return;
            }
            try
            {
                splashScreen.ShowWaitForm();
                string strUserName = textUserName.Text.Trim();
                string strPassword = textPassword.Text.Trim();

                ComputerInfo computer = new ComputerInfo();
                string deviceName = computer.OSFullName + " [" + System.Environment.MachineName + "]";

                ClinicManagement.BO.SYS.User objUser = null;
                objResultMessage = new ClinicManagement.DA.SYS.DA_User().UserLogin(ref objUser, strUserName, deviceName);
                if (objResultMessage.IsError)
                {
                    splashScreen.CloseWaitForm();
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                if (objUser == null || objUser.IsDeleted)
                {
                    splashScreen.CloseWaitForm();
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy tài khoản!");
                    textUserName.Focus();
                    textUserName.SelectAll();
                    return;
                }
                using (MD5 md5 = MD5.Create())
                {
                    string password = MD5Encryptor.Encrypt(md5, this.textPassword.Text);
                    if (objUser.Password != password)
                    {
                        splashScreen.CloseWaitForm();
                        Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Mật khẩu không đúng!");
                        textPassword.Focus();
                        textPassword.SelectAll();
                        return;
                    }

                }
                if (!objUser.IsActive)
                {
                    splashScreen.CloseWaitForm();
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Tài khoản đã bị khóa!");
                    textUserName.Focus();
                    textUserName.SelectAll();
                    return;
                }

                string strEncryptUserName = string.Empty;
                string strEncryptPass = string.Empty;
                if (chkRememberMe.Checked)
                {
                    strEncryptUserName = Library.AppCore.EncryptDecrypt.Encrypt(strUserName, "");
                    strEncryptPass = Library.AppCore.EncryptDecrypt.Encrypt(strPassword, "");
                }
                ClinicManagement.DUI.Properties.Settings.Default["UserName"] = strEncryptUserName;
                ClinicManagement.DUI.Properties.Settings.Default["Password"] = strEncryptPass;
                ClinicManagement.DUI.Properties.Settings.Default.Save();
                Globals.Create(objUser);
                splashScreen.CloseWaitForm();
                this.DialogResult = DialogResult.OK;
            }
            catch 
            {
                splashScreen.CloseWaitForm();
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Đăng nhập thất bại. Vui lòng thử lại!");
            }
            finally {
            }
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textPassword.Focus();
                textPassword.SelectAll();
            }
        }

        private void textPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.Focus();
                if (!string.IsNullOrWhiteSpace(textUserName.Text))
                    btnLogin_Click(null, null);
            }
        }

        private void frmLoginForm_Load(object sender, EventArgs e)
        {
            try
            {
                GetServerName();
                string strDecryptUserName = ClinicManagement.DUI.Properties.Settings.Default["UserName"].ToString();
                string strDecryptPass = ClinicManagement.DUI.Properties.Settings.Default["Password"].ToString();
                if (!string.IsNullOrWhiteSpace(strDecryptUserName) && !string.IsNullOrWhiteSpace(strDecryptPass))
                {
                    string strUserName = Library.AppCore.EncryptDecrypt.Decrypt(strDecryptUserName, "");
                    string strPassword = Library.AppCore.EncryptDecrypt.Decrypt(strDecryptPass, "");
                    textUserName.Text = strUserName;
                    textPassword.Text = strPassword;
                    chkRememberMe.Checked = true;

                    if (IsAutoLogin)
                        btnLogin_Click(null, null);
                }
                else
                {
                    chkRememberMe.Checked = false;
                    textUserName.Text = string.Empty;
                    textPassword.Text = string.Empty;
                }
                textUserName.Focus();
            }
            catch { }
        }

        private void FrmLoginForm_Shown(object sender, EventArgs e)
        {
            UserLookAndFeel.Default.SetSkinStyle(ClinicManagement.DUI.Properties.Settings.Default["skinRibbonGalleryBarItemIndex"].ToString());
        }

        private void GetServerName()
        {
            String strConn = string.Empty;
            if (System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionString"] != null)
                strConn = System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            strConn = Library.DataAccess.Data.Decrypt(strConn);
            System.Data.SqlClient.SqlConnectionStringBuilder builder = new System.Data.SqlClient.SqlConnectionStringBuilder(strConn);
            labelServerName.Text = builder.DataSource; // + " [" + builder.InitialCatalog + "]";
            labelCatalog.Text = builder.InitialCatalog;
        }

        private void labelServerName_DoubleClick(object sender, EventArgs e)
        {
            SYSFORM.frmConfigDatabase frm = new SYSFORM.frmConfigDatabase();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                GetServerName();
            }
        }

        private void labelServerName_Click(object sender, EventArgs e)
        {

        }

        private void panelControl2_DoubleClick(object sender, EventArgs e)
        {
            SYSFORM.frmConfigDatabase frm = new SYSFORM.frmConfigDatabase();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                GetServerName();
            }
        }
    }
}
