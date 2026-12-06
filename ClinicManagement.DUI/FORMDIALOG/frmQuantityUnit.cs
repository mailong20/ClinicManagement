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
    public partial class frmQuantityUnit : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.QuantityUnit objQuantityUnit = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmQuantityUnit()
        {
            InitializeComponent();
        }

        private void frmQuantityUnit_Load(object sender, EventArgs e)
        {
            if (objQuantityUnit != null)
            {
                bolIsUpdated = true;
                textQuantityUnitID.Text = objQuantityUnit.QuantityUnitID.ToString();
                textQuantityUnitName.Text = objQuantityUnit.QuantityUnitName;
                chkIsActive.Checked = objQuantityUnit.IsActive;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textQuantityUnitName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên đơn vị tính!");
                textQuantityUnitName.Focus();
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
                objQuantityUnit = new BO.MD.QuantityUnit();
            objQuantityUnit.QuantityUnitName = textQuantityUnitName.Text.Trim();
            objQuantityUnit.QuantityUnitNameChar = Globals.BoDauTiengViet(textQuantityUnitName.Text.Trim());
            objQuantityUnit.IsActive = chkIsActive.Checked;
            if (bolIsUpdated)
            {
                objQuantityUnit.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_QuantityUnit().Update(objQuantityUnit);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objQuantityUnit.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_QuantityUnit().Insert(objQuantityUnit);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu đơn vị tính thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textQuantityUnitName.Focus();
                textQuantityUnitName.SelectAll();
            }
        }

        private void frmQuantityUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }
    }
}
