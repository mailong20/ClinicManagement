using System;
using System.Windows.Forms;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmOutputType : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.OutputType objOutputType = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmOutputType()
        {
            InitializeComponent();
        }

        private void frmOutputType_Load(object sender, EventArgs e)
        {
            voucherTypeControl1.InitControl(0, false);

            if (objOutputType != null)
            {
                bolIsUpdated = true;
                textOutputTypeID.Text = objOutputType.OutputTypeID.ToString();
                textOutputTypeName.Text = objOutputType.OutputTypeName;
                chkIsActive.Checked = objOutputType.IsActive;
                voucherTypeControl1.VoucherTypeID = objOutputType.VoucherTypeID;
                checkIsRevenue.Checked = objOutputType.IsRevenue;
                if (objOutputType.IsSale)
                    rdoOutputType.SelectedIndex = 0;
                else if (objOutputType.IsPromotion)
                    rdoOutputType.SelectedIndex = 1;
                else if (objOutputType.IsReturn)
                    rdoOutputType.SelectedIndex = 2;
                else if (objOutputType.IsStoreChange)
                    rdoOutputType.SelectedIndex = 3;
                else if (objOutputType.IsAdjusted)
                    rdoOutputType.SelectedIndex = 4;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textOutputTypeName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên hình thức xuất!");
                textOutputTypeName.Focus();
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
                objOutputType = new BO.MD.OutputType();
            objOutputType.OutputTypeName = textOutputTypeName.Text.Trim();
            objOutputType.OutputTypeNameChar = Globals.BoDauTiengViet(textOutputTypeName.Text.Trim());
            objOutputType.IsActive = chkIsActive.Checked;
            objOutputType.IsSale = rdoOutputType.SelectedIndex == 0;
            objOutputType.IsPromotion = rdoOutputType.SelectedIndex == 1;
            objOutputType.IsReturn = rdoOutputType.SelectedIndex == 2;
            objOutputType.IsStoreChange = rdoOutputType.SelectedIndex == 3;
            objOutputType.IsAdjusted = rdoOutputType.SelectedIndex == 4;
            objOutputType.VoucherTypeID = voucherTypeControl1.VoucherTypeID;
            objOutputType.IsRevenue = checkIsRevenue.Checked;
            if (bolIsUpdated)
            {
                objOutputType.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_OutputType().Update(objOutputType);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objOutputType.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_OutputType().Insert(objOutputType);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu hình thức xuất thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textOutputTypeName.Focus();
                textOutputTypeName.SelectAll();
            }
            Globals.LoadDataCache();
        }

        private void frmOutputType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }
    }
}
