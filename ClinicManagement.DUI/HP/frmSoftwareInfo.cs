using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.HP
{
    public partial class frmSoftwareInfo : DevExpress.XtraEditors.XtraForm
    {
        public frmSoftwareInfo()
        {
            InitializeComponent();
            
        }

        private void frmSoftwareInfo_Load(object sender, EventArgs e)
        {
            labelVersion.Text = "Version: " + Application.ProductVersion;
        }

        
        private void frmSoftwareInfo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void FrmSoftwareInfo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmSoftwareInfo_DoubleClick(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PanelControl1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LabelControl15_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
