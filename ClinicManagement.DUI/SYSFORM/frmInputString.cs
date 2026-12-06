using System;
using System.Windows.Forms;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmInputString : DevExpress.XtraEditors.XtraForm
    {
        #region Variable
        private string strContentString = string.Empty;
        private bool bolIsAccept = false;
        private int intMaxLengthString = 500;
        private bool bolIsAllowEmpty = false;

        #endregion
        #region Property
        public string ContentString
        {
            get { return strContentString; }
            set { strContentString = value; }
        }
        public bool IsAccept
        {
            get { return bolIsAccept; }
        }
        public int MaxLengthString
        {
            set { intMaxLengthString = value; }
        }

        public bool IsAllowEmpty
        {
            set { bolIsAllowEmpty = value; }
        }
        #endregion
        public frmInputString()
        {
            InitializeComponent();
        }

        private void frmInputString_Load(object sender, EventArgs e)
        {
            this.textContent.Properties.MaxLength = intMaxLengthString;
            this.textContent.Text = strContentString;
            this.textContent.Focus();
        }

        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textContent.Text.Trim()) && !bolIsAllowEmpty)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập " + this.Text + "!");
                textContent.Focus();
                return;
            }
            this.strContentString = textContent.Text.Trim();
            this.bolIsAccept = true;
            this.Close();
        }

        private void frmInputString_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            this.bolIsAccept = false;
            this.Close();
        }
    }
}
