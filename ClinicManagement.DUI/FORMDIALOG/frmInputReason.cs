using System;
using System.Windows.Forms;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmInputReason : DevExpress.XtraEditors.XtraForm
    {
        private string strReason = string.Empty;
        private int intMaxLenght = 150;

        public string Reason
        {
            get { return strReason; }
            set { strReason = value; }
        }

        public int MaxLenght
        {
            set { intMaxLenght = value; }
        }
        public frmInputReason()
        {
            InitializeComponent();
        }

        private void frmInputReason_Load(object sender, EventArgs e)
        {
            textReason.Properties.MaxLength = intMaxLenght;
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textReason.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập nội dung!");
                textReason.Focus();
                return false;
            }
            return true;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!buttonAccept.Enabled)
                return;
            if (!ValidData())
                return;
            Reason = textReason.Text.Trim();
            this.DialogResult = DialogResult.OK;
        }

        private void frmInputReason_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
