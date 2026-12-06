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

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmConfigReport : DevExpress.XtraEditors.XtraForm
    {
        public frmConfigReport()
        {
            InitializeComponent();
        }


        private void InitControl()
        {
            ucVoucher.InitControl(false);
            ucInvoice.InitControl(false);
            ucInputVoucher.InitControl(false);
            ucOutputVoucher.InitControl(false);
            ucQuote.InitControl(false);
            ucReportPurchaseOrder.InitControl(false);

            ucVoucher.ReportID = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDVoucher"]);
            ucInputVoucher.ReportID = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDInputVoucher"]);
            ucOutputVoucher.ReportID = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDOutputVoucher"]);
            ucInvoice.ReportID = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDInvoice"]);
            ucQuote.ReportID = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDQuoteVoucher"]);
            ucReportPurchaseOrder.ReportID = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDPurchaseOrder"]);
            comboZoomReport.SelectedItem = ClinicManagement.DUI.Properties.Settings.Default["ZoomReport"].ToString() + "%";
        }

        private void frmConfigReport_Load(object sender, EventArgs e)
        {
            InitControl();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ClinicManagement.DUI.Properties.Settings.Default["ReportIDVoucher"] = ucVoucher.ReportID;
            ClinicManagement.DUI.Properties.Settings.Default["ReportIDInputVoucher"] = ucInputVoucher.ReportID;
            ClinicManagement.DUI.Properties.Settings.Default["ReportIDOutputVoucher"] = ucOutputVoucher.ReportID;
            ClinicManagement.DUI.Properties.Settings.Default["ReportIDInvoice"] = ucInvoice.ReportID;
            ClinicManagement.DUI.Properties.Settings.Default["ReportIDQuoteVoucher"] = ucQuote.ReportID;
            ClinicManagement.DUI.Properties.Settings.Default["ReportIDPurchaseOrder"] = ucReportPurchaseOrder.ReportID;
            ClinicManagement.DUI.Properties.Settings.Default["ZoomReport"] = Convert.ToInt32(comboZoomReport.EditValue.ToString().Replace("%", ""));
            ClinicManagement.DUI.Properties.Settings.Default.Save();
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu cấu hình thành công!");
        }

        private void frmConfigReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }
    }
}
