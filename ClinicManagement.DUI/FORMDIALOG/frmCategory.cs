using System;
using System.Windows.Forms;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmCategory : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.Category objCategory = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmCategory()
        {
            InitializeComponent();
        }

        private void frmCategory_Load(object sender, EventArgs e)
        {
            if (objCategory != null)
            {
                bolIsUpdated = true;
                textCategoryCode.Text = objCategory.CategoryCode;
                textCategoryName.Text = objCategory.CategoryName;
                textDescription.Text = objCategory.Description;
                chkIsActive.Checked = objCategory.IsActive;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textCategoryCode.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mã ngành hàng!");
                textCategoryCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textCategoryName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên ngành hàng!");
                textCategoryName.Focus();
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
                objCategory = new BO.MD.Category();
            objCategory.CategoryCode = textCategoryCode.Text.Trim();
            objCategory.CategoryCodeChar = Globals.BoDauTiengViet(textCategoryCode.Text);
            objCategory.CategoryName = textCategoryName.Text.Trim();
            objCategory.CategoryNameChar = Globals.BoDauTiengViet(textCategoryName.Text);
            objCategory.Description = textDescription.Text.Trim();
            objCategory.IsActive = chkIsActive.Checked;
            if (bolIsUpdated)
            {
                objCategory.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Category().Update(objCategory);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objCategory.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Category().Insert(objCategory);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu ngành hàng thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textCategoryCode.Focus();
                textCategoryCode.SelectAll();
            }
        }

        private void frmCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void textCategoryID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }
    }
}
