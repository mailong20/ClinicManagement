using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmSelectedCell : DevExpress.XtraEditors.XtraForm
    {
        public int ReportType = 0;
        public string SelectedCell = "1x1";
        public frmSelectedCell()
        {
            InitializeComponent();
        }

        private void btnViewPrint_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.OK;
        }

        private void frmSelectedCell_Load(object sender, EventArgs e)
        {
            switch (ReportType)
            {
                case 0: // 2 tem
                    panel1113.Enabled = false;
                    panel510.Enabled = false;
                    panel210.Enabled = false;
                    panel14.Enabled = false;
                    panel13.Enabled = false;
                    panel12.Enabled = true;
                    break;
                case 1: // 3 tem
                    panel1113.Enabled = false;
                    panel510.Enabled = false;
                    panel210.Enabled = false;
                    panel14.Enabled = false;
                    panel13.Enabled = true;
                    panel12.Enabled = true;
                    break;
                case 2: // a5 4 x 10
                    panel1113.Enabled = false;
                    panel510.Enabled = false;
                    panel210.Enabled = true;
                    panel14.Enabled = true;
                    panel13.Enabled = true;
                    panel12.Enabled = true;
                    break;
                case 3: // a4 5 x 13
                    panel1113.Enabled = true;
                    panel510.Enabled = true;
                    panel210.Enabled = true;
                    panel14.Enabled = true;
                    panel13.Enabled = true;
                    panel12.Enabled = true;
                    break;
            }
            GetControls();
        }

        private List<CheckButton> checkButtons = new List<CheckButton>();

        public void GetControls()
        {
            foreach (Control control in this.Controls)
            {
                if (control.GetType().Name == "PanelControl" && control.Enabled)
                    foreach (Control child_control in control.Controls)
                    {
                        if (child_control.GetType().Name == "CheckButton")
                            checkButtons.Add((CheckButton)child_control);
                    }
            }
            
        }

        private void checkButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (!((CheckButton)sender).Checked)
                return;
            foreach (CheckButton checkButton in checkButtons)
            {
                if (checkButton.Name != ((CheckButton)sender).Name)
                    checkButton.Checked = false;
                //else
                //    ((CheckButton)sender).Checked = true;
            }
            SelectedCell = ((CheckButton)sender).Text;
        }
    }
}