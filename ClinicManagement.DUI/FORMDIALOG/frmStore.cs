using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmStore : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.Store objStore = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        private string strUrlLogo = string.Empty;
        public frmStore()
        {
            InitializeComponent();
        }

        private void frmStore_Load(object sender, EventArgs e)
        {
            if (objStore != null)
            {
                bolIsUpdated = true;
                textStoreCode.Text = objStore.StoreCode;
                //textStoreCode.ReadOnly = true;
                textStoreName.Text = objStore.StoreName;
                textShortName.Text = objStore.StoreShortName;
                textStoreAddress.Text = objStore.StoreAddress;
                textStorePhone.Text = objStore.StorePhone;
                textFax.Text = objStore.Fax;
                textStoreEmail.Text = objStore.Email;
                textWebstie.Text = objStore.Website;
                textStoreInfo.Text = objStore.StoreInfo;

                // thong tin cong ty
                textCompanyName.Text = objStore.CompanyName;
                textTaxID.Text = objStore.TaxID;
                textInvoiceAddress.Text = objStore.InvoiceAddress;
                textBankAccountID.Text = objStore.BankAccountID;
                textBankName.Text = objStore.BankName;
                textManagerName.Text = objStore.ManagerName;
                textCheifAccountaintName.Text = objStore.ChiefAccountantName;
                textCompanyPhone.Text = objStore.CompanyPhone;
                textStoreKeeper1.Text = objStore.Storekeeper1;
                textStoreKeeper2.Text = objStore.Storekeeper2;
                textSalesAccountant.Text = objStore.SalesAccountant;

                chkIsActive.Checked = objStore.IsActive;
                try
                {
                    if (objStore.Logo != null)
                    {
                        MemoryStream mStream = new MemoryStream();
                        byte[] pData = objStore.Logo;
                        mStream.Write(pData, 0, Convert.ToInt32(pData.Length));
                        Bitmap bm = new Bitmap(mStream, false);
                        mStream.Dispose();
                        picLogoStore.Image = bm;
                    }
                }
                catch
                { }
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textStoreCode.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mã kho!");
                textStoreCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textStoreName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên kho!");
                textStoreName.Focus();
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
                objStore = new BO.MD.Store();
            objStore.StoreCode = textStoreCode.Text.Trim();
            objStore.StoreName = textStoreName.Text.Trim();
            objStore.StoreNameChar = Globals.BoDauTiengViet(textStoreName.Text.Trim());
            objStore.StoreShortName = textShortName.Text.Trim();
            objStore.StoreAddress = textStoreAddress.Text.Trim();
            objStore.StorePhone = textStorePhone.Text.Trim();
            objStore.CompanyPhone = textCompanyPhone.Text.Trim();
            objStore.Fax = textFax.Text.Trim();
            objStore.Email = textStoreEmail.Text.Trim();
            objStore.Website = textWebstie.Text.Trim();
            objStore.StoreInfo = textStoreInfo.Text.Trim();
            
            objStore.CompanyName = textCompanyName.Text.Trim();
            objStore.InvoiceAddress = textInvoiceAddress.Text.Trim();
            objStore.TaxID = textTaxID.Text.Trim();
            objStore.BankAccountID = textBankAccountID.Text.Trim();
            objStore.BankName = textBankName.Text.Trim();

            objStore.ManagerName = textManagerName.Text.Trim();
            objStore.ChiefAccountantName = textCheifAccountaintName.Text.Trim();
            objStore.SalesAccountant = textSalesAccountant.Text.Trim();
            objStore.Storekeeper1 = textStoreKeeper1.Text.Trim();
            objStore.Storekeeper2 = textStoreKeeper2.Text.Trim();
            objStore.IsActive = chkIsActive.Checked;
            try
            {
                Byte[] imgBytes = null;
                ImageConverter imgConverter = new ImageConverter();
                imgBytes = (System.Byte[])imgConverter.ConvertTo(picLogoStore.Image, Type.GetType("System.Byte[]"));
                objStore.Logo = imgBytes;
            }
            catch { }
            if (bolIsUpdated)
            {
                objStore.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Store().Update(objStore);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objStore.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Store().Insert(objStore);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu kho thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textStoreCode.Focus();
                textStoreCode.SelectAll();
            }
            Globals.LoadDataCache();
        }

        private void frmStore_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void textStoreCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textStorePhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textStoreEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textFax_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textStoreTaxID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textStoreBankAccountID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void lnkAddLogo_Click(object sender, EventArgs e)
        {
            if (!lnkAddLogo.Enabled)
                return;
            OpenFileDialog openFileAnh = new System.Windows.Forms.OpenFileDialog();
            openFileAnh.Title = "Chọn file ảnh";
            openFileAnh.Filter = "Image Files (*.bmp, *.jpg, *.jpeg, *.png)|*.bmp;*.jpg;*.jpeg;*.png";
            if (openFileAnh.ShowDialog() == DialogResult.OK)
            {
                picLogoStore.Image = Image.FromFile(openFileAnh.FileName);
                strUrlLogo = openFileAnh.FileName;
            }
        }

        private void lnkDeleteLogo_Click(object sender, EventArgs e)
        {
            picLogoStore.Image = null;
        }

        private void pictureEdit1_Click(object sender, EventArgs e)
        {
            lnkAddLogo_Click(null, null);
        }
    }
}
