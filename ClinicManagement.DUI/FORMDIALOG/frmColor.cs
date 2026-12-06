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
    public partial class frmColor : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.Color objColor = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmColor()
        {
            InitializeComponent();
        }

        private void frmColor_Load(object sender, EventArgs e)
        {
            if (objColor != null)
            {
                bolIsUpdated = true;
                textColorID.Text = objColor.ColorID.ToString();
                textColorName.Text = objColor.ColorName;
                textDescription.Text = objColor.Description;
                chkIsActive.Checked = objColor.IsActive;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textColorName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên màu!");
                textColorName.Focus();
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
                objColor = new BO.MD.Color();
            objColor.ColorName = textColorName.Text.Trim();
            objColor.Description = textDescription.Text.Trim();
            objColor.ColorNameChar = Globals.BoDauTiengViet(textColorName.Text.Trim());
            objColor.IsActive = chkIsActive.Checked;
            
            if (bolIsUpdated)
            {
                objColor.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Color().Update(objColor);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objColor.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Color().Insert(objColor);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu màu sắc thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textColorName.Focus();
                textColorName.SelectAll();
            }
        }

        private void frmColor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

    }
}
