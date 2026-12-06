using System;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace ClinicManagement.DUI.PRINTS
{
    public partial class frmPrints : DevExpress.XtraEditors.XtraForm
    {
        //Library.WebCore.ResultMessage objResultMessage = null;
        public string strFileRdlc = string.Empty;
        public ReportParameter[] reportParameters = null;
        public ReportDataSource reportDataSource = null;
        public string display_name = string.Empty;
        public frmPrints()
        {
            InitializeComponent();
        }

        private void frmPrints_Load(object sender, EventArgs e)
        {
            //this.TopMost = true;
            this.Top = 0;
            this.Height = Screen.PrimaryScreen.WorkingArea.Height;
            InitControl();
        }

        private void InitControl()
        {
            try
            {
                this.reportViewer1.LocalReport.DisplayName = display_name;
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + strFileRdlc;
                this.reportViewer1.LocalReport.EnableExternalImages = true;

                if (reportDataSource != null)
                {
                    this.reportViewer1.LocalReport.DataSources.Clear();
                    this.reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                }
                this.reportViewer1.LocalReport.SetParameters(reportParameters);
                this.reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
                this.reportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.Percent;
                this.reportViewer1.ZoomPercent = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ZoomReport"]);
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, "Lỗi in phiếu", ex.Message);
                this.Close();
            }
        }

        /// <summary>
        /// ListRenderingExtensions: 
        /// 0:Excel 2003(.xls)
        /// 1: Excel(.xlsx)
        /// 2: Image(.TIF)
        /// 3: PDF(.pdf)
        /// 4: Word 2003(.doc)
        /// 5: Word(.docx)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmPrints_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.P)
                this.reportViewer1.PrintDialog();
            else if (e.Control && e.KeyCode == Keys.S)
                this.reportViewer1.ExportDialog(this.reportViewer1.LocalReport.ListRenderingExtensions()[3]);
        }

        private void reportViewer1_ReportExport(object sender, ReportExportEventArgs e)
        {

        }
    }
}
