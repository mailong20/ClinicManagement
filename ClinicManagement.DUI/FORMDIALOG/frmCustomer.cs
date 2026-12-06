using System;
using System.Data;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmCustomer : DevExpress.XtraEditors.XtraForm
    {
        private DataTable dtbCustomerGroup = null;
        private bool bolIsUpdated = false;
        private Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsCustomer = true;

        public bool bolIsReloadPage = false;
        public ClinicManagement.BO.MD.Customer objCustomer = null;
        public int intCustomerGroupID = 0;

        public frmCustomer()
        {
            InitializeComponent();
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            LoadCustomerGroup();
            ucSalesUser.InitControl(false, false, false);
            if (objCustomer != null)
            {
                bolIsUpdated = true;
                textCustomerCode.Text = objCustomer.CustomerCode;
                textCustomerName.Text = objCustomer.CustomerName;
                textCustomerPhone.Text = objCustomer.CustomerPhone;
                textCustomerAddress.Text = objCustomer.CustomerAddress;
                textCustomerEmail.Text = objCustomer.CustomerEmail;
                textCMND.Text = objCustomer.CustomerNo;
                textJob.Text = objCustomer.Job;
                textFacebook.Text = objCustomer.Facebook;
                comboGender.SelectedIndex = objCustomer.Gender;
                if (objCustomer.BirthDay != null)
                    dateBirthDay.EditValue = Convert.ToDateTime(objCustomer.BirthDay);
                lkuCustomerGroup.EditValue = objCustomer.CustomerGroupID;

                // thong tin cong ty
                textCompanyName.Text = objCustomer.CompanyName;
                textCustomerTaxID.Text = objCustomer.CustomerTaxID;
                textInvoiceAddress.Text = objCustomer.InvoiceAddress;
                textCustomerBankAccountID.Text = objCustomer.CustomerBankAccountID;
                textCustomerBankName.Text = objCustomer.CustomerBankName;

                // THONG TIN GIAO HANG
                textContactName.Text = objCustomer.ContactName;
                textContactPhone.Text = objCustomer.ContactPhone;
                textDeleviryAddress.Text = objCustomer.DeliveryAddress;

                chkIsActive.Checked = objCustomer.IsActive;
                rdoIsCustomer.SelectedIndex = objCustomer.IsCustomer ? 0 : 1;

                vndBeginDebt.EditValue = objCustomer.BeginDebt;
                vndMaxDebt.EditValue = objCustomer.MaxDebt;
                ucSalesUser.UserID = objCustomer.SalesUserID;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                string strCustomerCode = string.Empty;
                objResultMessage = new DA.MD.DA_Customer().GetNewCode(ref strCustomerCode);
                if (!objResultMessage.IsError)
                    textCustomerCode.Text = strCustomerCode;


                chkIsActive.Checked = true;
                if (bolIsCustomer)
                {
                    rdoIsCustomer.SelectedIndex = 0;
                }
                else
                {
                    rdoIsCustomer.SelectedIndex = 1;
                }
                comboGender.SelectedIndex = 1;
                if (intCustomerGroupID > 0)
                    lkuCustomerGroup.EditValue = intCustomerGroupID;
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textCustomerCode.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mã khách hàng!");
                textCustomerCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textCustomerName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên khách hàng!");
                textCustomerName.Focus();
                return false;
            }

            if (Convert.ToInt32(lkuCustomerGroup.EditValue) < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn nhóm khách hàng!");
                lkuCustomerGroup.Focus();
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
                objCustomer = new BO.MD.Customer();
            objCustomer.CustomerCode = textCustomerCode.Text.Trim();
            objCustomer.CustomerCodeChar = Globals.BoDauTiengViet(textCustomerCode.Text.Trim());
            objCustomer.CustomerName = textCustomerName.Text.Trim();
            objCustomer.CustomerNameChar = Globals.BoDauTiengViet(textCustomerName.Text.Trim());
            objCustomer.CustomerPhone = textCustomerPhone.Text.Trim();
            objCustomer.CustomerAddress = textCustomerAddress.Text.Trim();
            objCustomer.CustomerAddressChar = Globals.BoDauTiengViet(textCustomerAddress.Text.Trim());
            objCustomer.CustomerEmail = textCustomerEmail.Text.Trim();
            objCustomer.Job = textJob.Text.Trim();
            objCustomer.Facebook = textFacebook.Text.Trim();
            if (dateBirthDay.EditValue != null)
                objCustomer.BirthDay = Convert.ToDateTime(dateBirthDay.EditValue);
            else
                objCustomer.BirthDay = null;
            objCustomer.Gender = comboGender.SelectedIndex;
            objCustomer.IsCustomer = rdoIsCustomer.SelectedIndex == 0;
            objCustomer.IsVendor = rdoIsCustomer.SelectedIndex == 1;

            objCustomer.CompanyName = textCompanyName.Text.Trim();
            objCustomer.CompanyNameChar = Globals.BoDauTiengViet(textCompanyName.Text.Trim());
            objCustomer.InvoiceAddress = textInvoiceAddress.Text.Trim();
            objCustomer.InvoiceAddressChar = Globals.BoDauTiengViet(textInvoiceAddress.Text.Trim());
            objCustomer.CustomerTaxID = textCustomerTaxID.Text.Trim();
            objCustomer.CustomerBankAccountID = textCustomerBankAccountID.Text.Trim();
            objCustomer.CustomerBankName = textCustomerBankName.Text.Trim();

            objCustomer.ContactName = textContactName.Text.Trim();
            objCustomer.ContactNameChar = Globals.BoDauTiengViet(textContactName.Text.Trim());
            objCustomer.ContactPhone = textContactPhone.Text.Trim();
            objCustomer.DeliveryAddress = textDeleviryAddress.Text.Trim();
            objCustomer.CustomerGroupID = Convert.ToInt32(lkuCustomerGroup.EditValue);
            objCustomer.IsActive = chkIsActive.Checked;

            objCustomer.MaxDebt = Convert.ToDecimal(vndMaxDebt.EditValue);
            objCustomer.BeginDebt = Convert.ToDecimal(vndBeginDebt.EditValue);
            objCustomer.SalesUserID = ucSalesUser.UserID;
            if (bolIsUpdated)
            {
                objCustomer.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Customer().Update(objCustomer);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objCustomer.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Customer().Insert(ref objCustomer);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu khách hàng thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                try
                {
                    string strCode = Regex.Match(textCustomerCode.Text, @"\d+").Value;
                    int intCode = Convert.ToInt32(strCode);
                    textCustomerCode.Text = (intCode + 1).ToString().PadLeft(6, '0');
                }
                catch
                { }

                textCustomerName.Focus();
                textCustomerName.SelectAll();
            }
        }

        private void LoadCustomerGroup()
        {
            if (dtbCustomerGroup == null)
            {
                dtbCustomerGroup = new DataTable();
                dtbCustomerGroup.Columns.Add(new DataColumn("CUSTOMERGROUPID", typeof(String)));
                dtbCustomerGroup.Columns.Add(new DataColumn("CUSTOMERGROUPNAME", typeof(String)));
            }
            else
                dtbCustomerGroup.Clear();

            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty
            };
            new DA.MD.DA_CustomerGroup().SearchData(ref dtbCustomerGroup, objKeyword);
            lkuCustomerGroup.Properties.DataSource = dtbCustomerGroup;
            lkuCustomerGroup.Properties.ValueMember = "CUSTOMERGROUPID";
            lkuCustomerGroup.Properties.DisplayMember = "CUSTOMERGROUPNAME";
        }
        private void frmCustomer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void textCustomerCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textCustomerPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textCustomerEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textCMND_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textContactPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textCustomerTaxID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textCustomerBankAccountID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textCustomerTaxID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textCustomerTaxID.Text))
            {
                HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
                try
                {
                    HtmlAgilityPack.HtmlWeb web = new HtmlAgilityPack.HtmlWeb();
                    doc = web.Load("https://www.tratencongty.com/search/" + textCustomerTaxID.Text.Trim());
                    HtmlAgilityPack.HtmlNodeCollection htmlNodeColection = doc.DocumentNode.SelectNodes("/html/body/div/div[1]/div[3]/div/a");
                    if (htmlNodeColection != null)
                    {
                        textCustomerName.Text = textCompanyName.Text = htmlNodeColection[0].InnerText.Trim();
                        htmlNodeColection = doc.DocumentNode.SelectNodes("/html/body/div/div[1]/div[3]/div/p/text()[3]");
                        if (htmlNodeColection != null)
                            textCustomerAddress.Text = textInvoiceAddress.Text = htmlNodeColection[0].InnerText.Trim().Replace("Địa chỉ: ", "");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
