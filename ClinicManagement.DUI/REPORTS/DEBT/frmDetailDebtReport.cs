using System;
using System.Data;
using System.Windows.Forms;

namespace ClinicManagement.DUI.REPORTS.DEBT
{
    public partial class frmDetailDebtReport : DevExpress.XtraEditors.XtraForm
    {
        //private Library.WebCore.ResultMessage objResultMessage = null;
        public DataTable dtbData = null;
        public frmDetailDebtReport()
        {
            InitializeComponent();
        }

        private void frmDetailDebtReport_Load(object sender, EventArgs e)
        {
            this.InitControl();
        }

        private void InitControl()
        {
            grdViewData.OptionsLayout.Columns.StoreLayout = true;
            grdViewData.OptionsLayout.StoreAllOptions = false;
            GridLayoutHelper.Load(this, grdViewData);

            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
            gridColumn1.SortIndex= 0;
        }

       
        private void mnuItemExportExcel_Click(object sender, EventArgs e)
        {
            if (!mnuItemExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "Report_DetailDebt_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdViewData_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "colNo" && e.RowHandle > -1)
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        private void mnuItemPrint_Click(object sender, EventArgs e)
        {
            if (!mnuItemPrint.Enabled)
                return;
            mnuItemPrint.Enabled = false;
            Globals.PrintGrid(grdControlMain);
            mnuItemPrint.Enabled = true;
        }

        private void frmDetailDebtReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                mnuItemExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
        }


    }
}
