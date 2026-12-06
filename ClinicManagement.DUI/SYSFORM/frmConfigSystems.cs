using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmConfigSystems : DevExpress.XtraEditors.XtraForm
    {
        BO.SYS.ConfigSystems configSystems = null;
        Library.WebCore.ResultMessage objResultMessage = null;
        public frmConfigSystems()
        {
            InitializeComponent();
        }

        public void Permission(List<BO.SYS.PermissionUser> permissionUsers, string control_name)
        {
            var permision = permissionUsers.Where(r => r.PermissionType == 2 & r.ControlName == control_name).FirstOrDefault();
            if (permision != null)
            {
                var permissions = permissionUsers.Where(r => r.PermissionType == 3 & r.ParentID == permision.PermissionCode);
                if (permissions != null)
                {
                    foreach (var row in permissions)
                    {
                        switch (row.ControlName)
                        {
                            case "btnDeleteData":
                                buttonDeletedProduct.Enabled = buttonDeletedVoucher.Enabled = row.Active;
                                groupDeletedData.Visible = row.Active;
                                break;
                            case "btnUpdate":
                                btnUpdate.Enabled = row.Active;
                                break;
                        }
                    }
                }
            }
        }

        private void InitControl()
        {
            ucVATType.IsLoad = true;
            customerDefault.IsCustomer = true;
            configSystems = null;
            objResultMessage = new ClinicManagement.DA.SYS.DA_ConfigSystems().LoadInfo(ref configSystems, -1);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (configSystems != null)
            {
                rdoVATType.SelectedIndex = configSystems.VATType;
                ucVATType.VatTypeID = configSystems.DefaultVATType;
                checkAllowsNegetiveValueOuput.Checked = configSystems.AllowsNegativeValuesOutput;
                customerDefault.CustomerID = configSystems.CustomerIDDefault;
                productDefault.ProductID= configSystems.ProductIDDefault;
            }
            checkIsSum.Checked = Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["SelectedIsSum"]);
            chkConfirmCreatedVoucher.Checked = Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["ConfirmCreatedVoucher"]);
            checkAutoInputPayment.Checked = Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["AutoInputPayment"]);
            decLimitDayReport.EditValue = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"]);
            radioWindowState.SelectedIndex = Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["WindowsState"]) ? 0: 1;
        }

        private void frmConfigSystems_Load(object sender, EventArgs e)
        {
            InitControl();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ClinicManagement.DUI.Properties.Settings.Default["SelectedIsSum"] = checkIsSum.Checked;
            if (decLimitDayReport.EditValue != null)
                ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"] = Convert.ToInt32(decLimitDayReport.EditValue) < 1 ? 1 : Convert.ToInt32(decLimitDayReport.EditValue);
            else
                ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"] = 90;
            ClinicManagement.DUI.Properties.Settings.Default["WindowsState"] = radioWindowState.SelectedIndex == 0;
            ClinicManagement.DUI.Properties.Settings.Default["AutoInputPayment"] = checkAutoInputPayment.Checked;
            ClinicManagement.DUI.Properties.Settings.Default["ConfirmCreatedVoucher"] = chkConfirmCreatedVoucher.Checked;
            ClinicManagement.DUI.Properties.Settings.Default.Save();

            if (configSystems == null)
                configSystems = new BO.SYS.ConfigSystems();
            
            configSystems.VATType = rdoVATType.SelectedIndex;
            configSystems.DefaultVATType = ucVATType.VatTypeID;
            configSystems.AllowsNegativeValuesOutput = checkAllowsNegetiveValueOuput.Checked;
            configSystems.CustomerIDDefault = customerDefault.CustomerID;
            configSystems.ProductIDDefault = productDefault.ProductID;
            configSystems.ProductUnitIDDefault = productDefault.ProductUnitID;
            configSystems.UpdatedUser = Globals.Default.objLoginUser.UserID;
            objResultMessage = new ClinicManagement.DA.SYS.DA_ConfigSystems().Update(configSystems);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }

            Globals.LoadDataCache();
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu cấu hình thành công!");
        }

        private void frmConfigSystems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        #region DELETE DATA
        private void buttonDeletedVoucher_Click(object sender, EventArgs e)
        {
            if (!buttonDeletedVoucher.Enabled)
                return;
            buttonDeletedVoucher.Enabled = false;
            DeletedData(false);
            buttonDeletedVoucher.Enabled = true;
        }

        private void buttonDeletedProduct_Click(object sender, EventArgs e)
        {
            if (!buttonDeletedProduct.Enabled)
                return;
            buttonDeletedProduct.Enabled = false;
            DeletedData(true);
            buttonDeletedProduct.Enabled = true;
        }

        private void DeletedData(bool IsDeletedProduct = false)
        {
            frmConfirmPassword frm = new frmConfirmPassword();
            if (frm.ShowDialog() != DialogResult.OK)
                return;

            objResultMessage = new ClinicManagement.DA.DA_SystemCore().DeletedData(Globals.Default.objLoginUser.UserID, IsDeletedProduct);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Xóa dữ liệu thành công!\nVui lòng khởi động lại phần mềm.");
        }

        #endregion
    }
}
