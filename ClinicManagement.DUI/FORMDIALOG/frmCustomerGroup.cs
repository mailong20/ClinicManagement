using System;
using System.Windows.Forms;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmCustomerGroup : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.CustomerGroup objCustomerGroup = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmCustomerGroup()
        {
            InitializeComponent();
        }

        private void frmCustomerGroup_Load(object sender, EventArgs e)
        {
            if (objCustomerGroup != null)
            {
                bolIsUpdated = true;
                textGroupCode.Text = objCustomerGroup.CustomerGroupCode;
                textGroupName.Text = objCustomerGroup.CustomerGroupName;
                chkIsActive.Checked = objCustomerGroup.IsActive;
                labelLevel.Visible = labelType.Visible = radioCustomerType.Visible = radioPriceLevel.Visible = objCustomerGroup.CustomerType > -1;
                if (objCustomerGroup.CustomerType > -1)
                {
                    radioCustomerType.SelectedIndex = objCustomerGroup.CustomerType;
                    radioPriceLevel.SelectedIndex = objCustomerGroup.PriceLevel - 1;
                }
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textGroupCode.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mã nhóm!");
                textGroupCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textGroupName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên nhóm!");
                textGroupName.Focus();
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
                objCustomerGroup = new BO.MD.CustomerGroup();
            objCustomerGroup.CustomerGroupCode = textGroupCode.Text.Trim();
            objCustomerGroup.CustomerGroupName = textGroupName.Text.Trim();
            objCustomerGroup.CustomerGroupNameChar = Globals.BoDauTiengViet(textGroupName.Text.Trim());
            objCustomerGroup.CustomerType = radioCustomerType.SelectedIndex;
            objCustomerGroup.PriceLevel = radioPriceLevel.SelectedIndex + 1;
          
            objCustomerGroup.IsActive = chkIsActive.Checked;
            
            if (bolIsUpdated)
            {
                objCustomerGroup.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_CustomerGroup().Update(objCustomerGroup);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objCustomerGroup.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_CustomerGroup().Insert(objCustomerGroup);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu nhóm thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textGroupCode.Focus();
                textGroupCode.SelectAll();
            }
            Globals.LoadDataCache();
        }

        private void frmCustomerGroup_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void textGroupCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void radioCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            radioPriceLevel.Visible = labelLevel.Visible = radioCustomerType.SelectedIndex == 1;
        }
    }
}
