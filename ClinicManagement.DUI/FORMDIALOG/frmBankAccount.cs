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
    public partial class frmBankAccount : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.BankAccount objBankAccount = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        private DataTable dtbUser = null;
        public frmBankAccount()
        {
            InitializeComponent();
        }

        private void frmBankAccount_Load(object sender, EventArgs e)
        {
            InitControl();
            if (objBankAccount != null)
            {
                bolIsUpdated = true;
                if (objBankAccount.SalesUserID > 0)
                    lkuUser.EditValue = objBankAccount.SalesUserID;
                textBankAccount.Text = objBankAccount.BankAccountNo;
                textBankAccountName.Text = objBankAccount.BankAccountName;
                textBankName.Text = objBankAccount.BankName;
                textDescription.Text = objBankAccount.Description;
                chkIsActive.Checked = objBankAccount.IsActive;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private void InitControl()
        {

            if (dtbUser == null)
            {
                dtbUser = new DataTable();
                dtbUser.Columns.Add(new DataColumn("USERID", typeof(Int32)));
                dtbUser.Columns.Add(new DataColumn("USERNAME", typeof(String)));
                dtbUser.Columns.Add(new DataColumn("FULLNAME", typeof(String)));
            }
            else
                dtbUser.Clear();

            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty
            };
            new DA.SYS.DA_User().SearchData(ref dtbUser, objKeyword);
            lkuUser.Properties.DataSource = dtbUser;
            lkuUser.Properties.ValueMember = "USERID";
            lkuUser.Properties.DisplayMember = "FULLNAME";
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textBankAccount.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập số tài khoản!");
                textBankAccount.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBankAccountName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên chủ tài khoản!");
                textBankAccountName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBankName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên ngân hàng!");
                textBankName.Focus();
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
                objBankAccount = new BO.MD.BankAccount();
            objBankAccount.SalesUserID = (int)lkuUser.EditValue;
            objBankAccount.BankAccountNo = textBankAccount.Text.Trim();
            objBankAccount.BankAccountName = textBankAccountName.Text.Trim();
            objBankAccount.BankName = textBankName.Text.Trim();
            objBankAccount.Description = textDescription.Text.Trim();
            objBankAccount.IsActive = chkIsActive.Checked;
            
            if (bolIsUpdated)
            {
                objBankAccount.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_BankAccount().Update(objBankAccount);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objBankAccount.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_BankAccount().Insert(objBankAccount);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu số tài khoản thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textBankAccountName.Focus();
                textBankAccountName.SelectAll();
            }
        }

        private void frmBankAccount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

    }
}
