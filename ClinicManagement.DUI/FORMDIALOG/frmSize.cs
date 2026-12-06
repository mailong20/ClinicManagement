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
    public partial class frmSize : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.Size objSize = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmSize()
        {
            InitializeComponent();
        }

        private void frmSize_Load(object sender, EventArgs e)
        {
            if (objSize != null)
            {
                bolIsUpdated = true;
                textSizeID.Text = objSize.SizeID.ToString();
                textSizeName.Text = objSize.SizeName;
                textDescription.Text = objSize.Description;
                chkIsActive.Checked = objSize.IsActive;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textSizeName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên size!");
                textSizeName.Focus();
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
                objSize = new BO.MD.Size();
            objSize.SizeName = textSizeName.Text.Trim();
            objSize.Description = textDescription.Text.Trim();
            objSize.SizeNameChar = Globals.BoDauTiengViet(textSizeName.Text.Trim());
            objSize.IsActive = chkIsActive.Checked;
            
            if (bolIsUpdated)
            {
                objSize.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Size().Update(objSize);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objSize.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Size().Insert(objSize);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu size/kích thước thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textSizeName.Focus();
                textSizeName.SelectAll();
            }
        }

        private void frmSize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

    }
}
