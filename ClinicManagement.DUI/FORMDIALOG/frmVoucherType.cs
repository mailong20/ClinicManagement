using System;
using System.Windows.Forms;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmVoucherType : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.VoucherType objVoucherType = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmVoucherType()
        {
            InitializeComponent();
        }

        private void frmVoucherType_Load(object sender, EventArgs e)
        {
            if (objVoucherType != null)
            {
                bolIsUpdated = true;
                textVoucherTypeID.Text = objVoucherType.VoucherTypeID.ToString();
                textVoucherTypeName.Text = objVoucherType.VoucherTypeName;
                textDescription.Text = objVoucherType.Description;
                chkIsActive.Checked = objVoucherType.IsActive;
                checkIsRevenue.Checked = objVoucherType.IsRevenue;
                if (objVoucherType.IsSpend == 1)
                    radioIsSpend.SelectedIndex = 0;
                else if (objVoucherType.IsSpend == -1)
                    radioIsSpend.SelectedIndex = 1;

                chkIsCloseForm.Visible = false;
            }
            else
            {
                radioIsSpend.SelectedIndex = 0;
                chkIsActive.Checked = true;
                textVoucherTypeName.Focus();
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textVoucherTypeName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên loại phiếu!");
                textVoucherTypeName.Focus();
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
                objVoucherType = new BO.MD.VoucherType();
            objVoucherType.VoucherTypeName = textVoucherTypeName.Text.Trim();
            objVoucherType.Description = textDescription.Text.Trim();
            objVoucherType.VoucherTypeNameChar = Globals.BoDauTiengViet(textVoucherTypeName.Text.Trim());
            if (radioIsSpend.SelectedIndex == 0)
                objVoucherType.IsSpend = 1;
            else
                objVoucherType.IsSpend = -1;
            objVoucherType.IsActive = chkIsActive.Checked;
            objVoucherType.IsRevenue = checkIsRevenue.Checked;
            if (bolIsUpdated)
            {
                objVoucherType.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_VoucherType().Update(objVoucherType);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objVoucherType.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_VoucherType().Insert(objVoucherType);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu loại phiếu thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textVoucherTypeName.Focus();
                textVoucherTypeName.SelectAll();
            }
            Globals.LoadDataCache();
        }

        private void frmVoucherType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

    }
}
