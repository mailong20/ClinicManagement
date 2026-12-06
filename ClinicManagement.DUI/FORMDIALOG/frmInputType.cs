using System;
using System.Windows.Forms;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmInputType : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.InputType objInputType = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmInputType()
        {
            InitializeComponent();
        }

        private void frmInputType_Load(object sender, EventArgs e)
        {
            voucherTypeControl1.InitControl(0, false);

            if (objInputType != null)
            {
                bolIsUpdated = true;
                textInputTypeID.Text = objInputType.InputTypeID.ToString();
                textInputTypeName.Text = objInputType.InputTypeName;
                chkIsActive.Checked = objInputType.IsActive;
                voucherTypeControl1.VoucherTypeID = objInputType.VoucherTypeID;
                checkIsCostPrice.Checked = objInputType.IsCostPrice;
                if (objInputType.IsInputNew)
                    radioGroup1.SelectedIndex = 0;
                else if (objInputType.IsReturn)
                    radioGroup1.SelectedIndex = 1;
                else if (objInputType.IsStoreChange)
                    radioGroup1.SelectedIndex = 2;
                else if (objInputType.IsPromotion)
                    radioGroup1.SelectedIndex = 3;
                else if (objInputType.IsAdjusted)
                    radioGroup1.SelectedIndex = 4;

                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textInputTypeName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên hình thức nhập!");
                textInputTypeName.Focus();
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
                objInputType = new BO.MD.InputType();
            objInputType.InputTypeName = textInputTypeName.Text.Trim();
            objInputType.InputTypeNameChar = Globals.BoDauTiengViet(textInputTypeName.Text.Trim());
            objInputType.IsActive = chkIsActive.Checked;
            objInputType.IsInputNew = radioGroup1.SelectedIndex == 0;
            objInputType.IsReturn = radioGroup1.SelectedIndex == 1;
            objInputType.IsStoreChange = radioGroup1.SelectedIndex == 2;
            objInputType.IsPromotion = radioGroup1.SelectedIndex == 3;
            objInputType.IsAdjusted = radioGroup1.SelectedIndex == 4;
            objInputType.VoucherTypeID = voucherTypeControl1.VoucherTypeID;
            objInputType.IsCostPrice = checkIsCostPrice.Checked;
            if (bolIsUpdated)
            {
                objInputType.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_InputType().Update(objInputType);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objInputType.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_InputType().Insert(objInputType);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu hình thức nhập thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textInputTypeName.Focus();
                textInputTypeName.SelectAll();
            }
            Globals.LoadDataCache();
        }

        private void frmInputType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }
    }
}
