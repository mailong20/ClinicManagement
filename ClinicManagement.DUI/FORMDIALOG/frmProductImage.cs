using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmProductImage : DevExpress.XtraEditors.XtraForm
    {
        public List<ClinicManagement.BO.MD.ProductImage> lstProductImage = new List<BO.MD.ProductImage>();
        public frmProductImage()
        {
            InitializeComponent();
        }

        private void frmProductImage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void frmProductImage_Load(object sender, EventArgs e)
        {
            ctrlProductImage1.SetHideButton(false);
            ctrlProductImage1.lstProductImage = lstProductImage.ToList();
            ctrlProductImage1.RefreshGrid();
        }
    }
}