using System;
using System.Data;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmUser : DevExpress.XtraEditors.XtraForm
    {
        private DataTable dtbOffice = null;
        private DataTable dtbStore = null;
        private bool bolIsUpdated = false;
        private Library.WebCore.ResultMessage objResultMessage = null;

        public ClinicManagement.BO.SYS.User objUser = null;
        public bool bolIsReloadPage = false;

        public frmUser()
        {
            InitializeComponent();
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            departmentControl1.IsLoad = true;
            chkIsAdmin.Enabled = Globals.Default.objLoginUser.IsAdmin;
            groupStore.Enabled = Globals.Default.objLoginUser.IsAdmin;
            InitControl();
            if (objUser != null)
            {
                bolIsUpdated = true;
                textUserName.Text = objUser.UserName;
                textFullName.Text = objUser.FullName;
                textPhoneNumber.Text = objUser.PhoneNumber;
                textAddress.Text = objUser.Address;
                textCMND.Text = objUser.CMND;
                textEmail.Text = objUser.Email;
                chkIsActive.Checked = objUser.IsActive;
                chkIsAdmin.Checked = objUser.IsAdmin;
                lkuOffice.EditValue = objUser.Office;
                departmentControl1.DepartmentID = objUser.DepartmentID;
                ucStoreDefault.StoreID = objUser.DefaultStoreID;
                chkIsCloseForm.Visible = false;
                if (!string.IsNullOrEmpty(objUser.StorePermission))
                {
                    for (int i = 0; i < checkListStore.ItemCount; i++)
                    {
                        if (objUser.StorePermission.Contains("<" + ((DataRowView)checkListStore.GetItem(i))["STOREID"].ToString() + ">"))
                        {
                            checkListStore.SetItemChecked(i, true);
                        }
                    }
                }
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private void InitControl()
        {
            ucStoreDefault.ValueChanged += UcStoreDefault_ValueChanged;
            ucStoreDefault.InitControl(false, true);

            LoadStore();
            LoadOffice();
        }

        private void UcStoreDefault_ValueChanged(object sender, EventArgs e)
        {
            if (ucStoreDefault.StoreID > 0)
            {
                for (int i = 0; i < checkListStore.ItemCount; i++)
                {
                    if (ucStoreDefault.StoreID == Convert.ToInt32(((DataRowView)checkListStore.GetItem(i))["STOREID"]))
                    {
                        checkListStore.SetItemChecked(i, true);
                    }
                }
            }
        }

        private void LoadStore()
        {
            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@KeyWord", "",
                "@IsActive", -1
            };

            new DA.MD.DA_Store().SearchData(ref dtbStore, objKeyword);
            checkListStore.DataSource = dtbStore;
            checkListStore.ValueMember = "STOREID";
            checkListStore.DisplayMember = "STORENAME";
        }

        private void LoadOffice()
        {
            new DA.SYS.DA_User().ViewOffice_Cache(ref dtbOffice);
            lkuOffice.Properties.DataSource = dtbOffice;
            lkuOffice.Properties.ValueMember = "OFFICEID";
            lkuOffice.Properties.DisplayMember = "OFFICENAME";
        }
        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textUserName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tài khoản!");
                textUserName.Focus();
                return false;
            }

            if (Globals.Default.objLoginUser.UserName.ToLower() != "administrator" && textUserName.Text.ToLower() == "administrator")
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Tài khoản đã tồn tại!");
                textUserName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textFullName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập họ tên!");
                textFullName.Focus();
                return false;
            }
            if (!bolIsUpdated && string.IsNullOrWhiteSpace(textPassword.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mật khẩu!");
                textPassword.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(textPassword.Text) && textPassword.Text.Trim().Length < 6)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Mật khẩu tối thiểu 6 ký tự!");
                textPassword.Focus();
                return false;
            }
            if (ucStoreDefault.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh mặc định!");
                ucStoreDefault.Focus();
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
                objUser = new BO.SYS.User();
            objUser.UserName = textUserName.Text.Trim();
            objUser.FullName = textFullName.Text.Trim();
            objUser.FullNameChar = Globals.BoDauTiengViet(textFullName.Text.Trim());
            objUser.PhoneNumber = textPhoneNumber.Text.Trim();
            objUser.Address = textAddress.Text.Trim();
            objUser.CMND = textCMND.Text.Trim();
            objUser.Email = textEmail.Text.Trim();
            objUser.IsActive = chkIsActive.Checked;
            objUser.IsAdmin = chkIsAdmin.Checked;
            objUser.Office = lkuOffice.EditValue?.ToString() ?? string.Empty;
            objUser.DepartmentID = departmentControl1.DepartmentID;
            objUser.DefaultStoreID = ucStoreDefault.StoreID;
            string strStorePermission = string.Empty;
            foreach (DataRowView item in checkListStore.CheckedItems)
            {
                strStorePermission += item["STOREID"].ToString() + ",";
            }
            objUser.StorePermission = strStorePermission;

            if (!string.IsNullOrWhiteSpace(textPassword.Text.Trim()))
            {
                using (MD5 md5 = MD5.Create())
                {
                    objUser.Password = MD5Encryptor.Encrypt(md5, this.textPassword.Text);
                }
            }

            
            if (bolIsUpdated)
            {
                objUser.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.SYS.DA_User().Update(objUser);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objUser.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.SYS.DA_User().Insert(objUser);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu nhân viên thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textUserName.Focus();
                textUserName.SelectAll();
            }
            Globals.LoadDataCache();
        }

        private void frmUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void textUserName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textCMND_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }
    }
}
