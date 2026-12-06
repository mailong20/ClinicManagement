using System;
using System.Data;
using System.Windows.Forms;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmConfirmStock : DevExpress.XtraEditors.XtraForm
    {
        #region Variable
        public DataTable dtbData = null;
        private bool bolIsAccept = false;
        public bool IsAccept
        {
            get { return bolIsAccept; }
        }
  
        #endregion

        public frmConfirmStock()
        {
            InitializeComponent();
        }

        private void frmConfirmStock_Load(object sender, EventArgs e)
        {
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
        }

        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void frmConfirmStock_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
