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
    public partial class frmChoosePrinter : DevExpress.XtraEditors.XtraForm
    {
        private DataTable dtbPrinter = null;
        public string strPrinterName = string.Empty;
        public frmChoosePrinter()
        {
            InitializeComponent();
        }

        private void frmChoosePrinter_Load(object sender, EventArgs e)
        {
            dtbPrinter = new DataTable();
            dtbPrinter.Columns.Add(new DataColumn("PRINTERNAME", typeof(String)));
            foreach (var item in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                DataRow row = dtbPrinter.NewRow();
                row["PRINTERNAME"] = item.ToString();
                dtbPrinter.Rows.Add(row);
            }
            luuChoosePrinter.Properties.DataSource = dtbPrinter;
            luuChoosePrinter.Properties.ValueMember = "PRINTERNAME";
            luuChoosePrinter.Properties.DisplayMember = "PRINTERNAME";
            if (!string.IsNullOrWhiteSpace(strPrinterName))
                luuChoosePrinter.SelectedText = strPrinterName;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            strPrinterName = luuChoosePrinter.Text;
            if (strPrinterName == "-- Chọn máy in --" || string.IsNullOrWhiteSpace(strPrinterName))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Vui lòng chọn máy in!");
                
                return;
            }
            this.DialogResult = DialogResult.OK;
        }
    }
}