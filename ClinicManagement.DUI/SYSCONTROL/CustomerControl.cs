using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ClinicManagement.DUI.SYSCONTROL
{
    public partial class CustomerControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbCustomer;
        private int _CustomerID = -1;
        public int CustomerID
        {
            get { return _CustomerID; }
            set
            {
                _CustomerID = value;
                if (_CustomerID > 0)
                {
                    LoadCustomerInfo(_CustomerID);
                    if (this.ValueChanged != null)
                        this.ValueChanged(this, null);
                }
            }
        }

        private string _CustomerName;
        public string CustomerName
        {
            get { return _CustomerName; }
            set
            {
                _CustomerName = value;
                textCustomerName.Text = _CustomerName;
            }
        }

        private BO.MD.Customer _objCustomer;
        public BO.MD.Customer objCustomer
        {
            get { return _objCustomer; }
            set { _objCustomer = value; }
        }

        private bool _IsCustomer;
        public bool IsCustomer
        {
            get { return _IsCustomer; }
            set { _IsCustomer = value; }
        }

        private bool _IsSupplier;
        public bool IsSupplier
        {
            get { return _IsSupplier; }
            set { _IsSupplier = value; }
        }

        public CustomerControl()
        {
            InitializeComponent();
        }

        public void InitControl(bool bolIsCustomer, bool bolIsSupplier)
        {
            this.IsCustomer = bolIsCustomer;
            this.IsSupplier = bolIsSupplier;
        }

        public bool SearchCustomer(string keyword)
        {
            object[] objKeyword = new object[] {
                "@CustomerCode", textCustomerCode.Text.Trim(),
                "@IsCustomer", IsCustomer,
                "@IsSupplier", IsSupplier,
                "@KEYWORD", Globals.BoDauTiengViet(keyword.Trim())
            };


            objResultMessage = new ClinicManagement.DA.MD.DA_Customer().SearchByCode(ref dtbCustomer, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }
            if (dtbCustomer != null && dtbCustomer.Rows.Count > 0)
            {
                objCustomer = new BO.MD.Customer();
                objCustomer.CustomerID = Convert.ToInt32(dtbCustomer.Rows[0]["CUSTOMERID"]);
                objCustomer.CustomerCode = Convert.ToString(dtbCustomer.Rows[0]["CUSTOMERCODE"]);
                objCustomer.CustomerName = Convert.ToString(dtbCustomer.Rows[0]["CUSTOMERNAME"]);
                objCustomer.CustomerAddress = Convert.ToString(dtbCustomer.Rows[0]["CUSTOMERADDRESS"]);
                objCustomer.CustomerPhone = Convert.ToString(dtbCustomer.Rows[0]["CUSTOMERPHONE"]);
                objCustomer.CustomerEmail = Convert.ToString(dtbCustomer.Rows[0]["CUSTOMEREMAIL"]);
                objCustomer.CustomerTaxID = Convert.ToString(dtbCustomer.Rows[0]["CUSTOMERTAXID"]);
                this.CustomerName = textCustomerName.Text = objCustomer.CustomerName;
                this.CustomerID = objCustomer.CustomerID;
                textCustomerCode.Text = objCustomer.CustomerCode;
                textCustomerCode.Properties.Appearance.ForeColor = Color.Empty;
                return true;
            }
            else
            {
                if (keyword == "")
                {
                    textCustomerCode.Properties.Appearance.ForeColor = Color.Red;
                }
            }


            return false;
        }

        public bool LoadCustomerInfo(int intCustomerID)
        {
            BO.MD.Customer customer = null;
            objResultMessage = new ClinicManagement.DA.MD.DA_Customer().LoadInfo(ref customer, intCustomerID);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }
            if (customer != null)
            {
                textCustomerCode.Text = customer.CustomerCode;
                textCustomerName.Text = customer.CustomerName;
                objCustomer = customer;
                return true;
            }
            return false;
        }

        private void textCustomerCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrEmpty(textCustomerCode.Text) && SearchCustomer(""))
                {
                    if (this.ValueChanged != null)
                        this.ValueChanged(this, e);
                }
            }

        }

        private void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            ClinicManagement.DUI.SEARCH.frmCustomerSearch frm = new SEARCH.frmCustomerSearch();
            frm.IsCustomer = this.IsCustomer;
            frm.IsSupplier = this.IsSupplier;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.customer != null)
                {
                    objCustomer = frm.customer;
                    this.CustomerName = textCustomerName.Text = objCustomer.CustomerName;
                    this.CustomerID = objCustomer.CustomerID;
                    textCustomerCode.Text = objCustomer.CustomerCode;

                    if (this.ValueChanged != null)
                        this.ValueChanged(this, e);
                }
            }
        }

        private void textCustomerCode_TextChanged(object sender, EventArgs e)
        {
            if (textCustomerCode.Text.Trim() == "")
            {
                this.objCustomer = null;
                textCustomerName.Text = string.Empty;
                CustomerID = -1;
                CustomerName = string.Empty;
                if (this.ValueChanged != null)
                    this.ValueChanged(this, e);
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            if (!btnAddCustomer.Enabled)
                return;
            FORMDIALOG.frmCustomer frm = new FORMDIALOG.frmCustomer();
            frm.bolIsCustomer = this.IsCustomer;
            frm.ShowDialog();
            if (frm.objCustomer != null && frm.objCustomer.CustomerID > 0)
            {
                objCustomer = frm.objCustomer;
                this.CustomerName = textCustomerName.Text = objCustomer.CustomerName;
                this.CustomerID = objCustomer.CustomerID;
                textCustomerCode.Text = objCustomer.CustomerCode;

                if (this.ValueChanged != null)
                    this.ValueChanged(this, e);
            }
        }

        public void FindCustomerByKeyword(string keyword)
        {
            ClinicManagement.DUI.SEARCH.frmCustomerSearch frm = new SEARCH.frmCustomerSearch();
            frm.IsCustomer = this.IsCustomer;
            frm.IsSupplier = this.IsSupplier;
            frm.strKeyWord = keyword;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.customer != null)
                {
                    objCustomer = frm.customer;
                    this.CustomerName = textCustomerName.Text = objCustomer.CustomerName;
                    this.CustomerID = objCustomer.CustomerID;
                    textCustomerCode.Text = objCustomer.CustomerCode;

                    //if (this.ValueChanged != null)
                    //    this.ValueChanged(this, e);
                }
            }
        }

        private void textCustomerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(textCustomerName.Text))
            {
                FindCustomerByKeyword(textCustomerName.Text);
            }
        }

        public void FocusCustomer()
        {
            textCustomerName.Focus();
        }

        public void OpenDialogFindCustomer()
        {
            FindCustomerByKeyword("");
        }


        private void textCustomerCode_GotFocus(object sender, System.EventArgs e)
        {
            this.BeginInvoke(new Action(() => ((TextEdit)sender).SelectAll()));
        }
    }
}
