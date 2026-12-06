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
using Microsoft.Reporting.WinForms;
using DevExpress.XtraCharts;

namespace ClinicManagement.DUI.REPORTS.REVENUE
{
    public partial class frmProfitReport : DevExpress.XtraEditors.XtraForm
    {
        private Library.WebCore.ResultMessage objResultMessage = null;
        private DateTime dtFromDate = DateTime.Now;
        private DateTime dtToDate = DateTime.Now;
        private string format = "dd/MM/yyyy";
        public frmProfitReport()
        {
            InitializeComponent();
        }

        private void frmProfitReport_Load(object sender, EventArgs e)
        {
            this.InitControl();
            
        }

        private void InitControl()
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            ucStore.InitControl(false, true);
            dteFromDate.EditValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
            dteToDate.EditValue = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            comboTimes.SelectedIndex = 0;
        }


        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (!btnSearch.Enabled)
                return;
            btnSearch.Enabled = false;
            if (!ValidData())
            {
                btnSearch.Enabled = true;
                return;
            }
            LoadData();

            btnSearch.Enabled = true;
        }

        private bool ValidData()
        {
            if (dteFromDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn từ ngày!");
                dteFromDate.Focus();
                return false;
            }
            if (dteToDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn đến ngày!");
                dteToDate.Focus();
                return false;
            }

            DateTime fromDate = Convert.ToDateTime(dteFromDate.EditValue);
            DateTime toDate = Convert.ToDateTime(dteToDate.EditValue);

            if (toDate.Date < fromDate.Date)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Từ ngày không được lớn hơn đến ngày!");
                dteFromDate.Focus();
                return false;
            }
            TimeSpan tspan = Convert.ToDateTime(toDate) - Convert.ToDateTime(fromDate);
            switch (comboTimes.SelectedIndex)
            {
                case 0: // NGAY
                    if (tspan.TotalDays > Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"]))
                    {
                        Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, string.Format("Chỉ xem báo cáo trong {0} ngày!", Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"])));
                        dteFromDate.Focus();
                        return false;
                    }
                    break;
                case 1: // THANG
                    int intTotalMonth = (toDate.Month - fromDate.Month) + 12 * (toDate.Year - fromDate.Year);
                    if (intTotalMonth > 11)
                    {
                        Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chỉ xem báo cáo trong 12 tháng!");
                        dteFromDate.Focus();
                        return false;
                    }
                    break;
                case 2: // NAM
                    if (toDate.Year - fromDate.Year > 4)
                    {
                        Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chỉ xem báo cáo trong 5 năm!");
                        dteFromDate.Focus();
                        return false;
                    }
                    break;
            }



            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                ucStore.Focus();
                return false;
            }
            return true;
        }
        private void TextKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                LoadData();
        }

        private void LoadData()
        {
            dtFromDate = DateTime.Now.Date;
            dtToDate = DateTime.Now.Date;
            if (dteFromDate.EditValue != null)
                dtFromDate = Convert.ToDateTime(dteFromDate.EditValue);
            if (dteToDate.EditValue != null)
                dtToDate = Convert.ToDateTime(dteToDate.EditValue);

            switch (comboTimes.SelectedIndex)
            {
                case 0: // NGAY
                    dtToDate = dtToDate.Date.AddDays(1);
                    break;
                case 1: // THANG
                    dtToDate = new DateTime(dtToDate.Year, dtToDate.Month, 1).AddMonths(1);
                    break;
                case 2: // NAM
                    dtToDate = new DateTime(dtToDate.Year, 1, 1).AddYears(1);
                    break;
            }

            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@GroupBy", comboTimes.SelectedIndex,
                "@StoreID", ucStore.StoreID,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "INV_PROFIT_REPORT", objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin dữ liệu báo cáo!");
                return;
            }
            dtbData.Rows.RemoveAt(dtbData.Rows.Count - 1);
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();

            CreatedSummaryChart(dtbData, format);
        }

        private void CreatedSummaryChart(DataTable data, string format)
        {
            chartControl1.Series.Clear();
            
            // PROFIT
            Series series = new Series("LỢI NHUẬN", ViewType.Bar);
            chartControl1.Series.Add(series);
            
            series.DataSource = data;
            if (format == "yyyy")
                series.ArgumentScaleType = ScaleType.Numerical;
            else
                series.ArgumentScaleType = ScaleType.DateTime;
            series.ArgumentDataMember = "VOUCHERDATE";
            series.ValueScaleType = ScaleType.Numerical;
            series.ValueDataMembers.AddRange(new string[] { "PROFIT" });
            //// Disable a crosshair cursor.
            //chartControl1.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.False;
            //// Enable chart tooltips. 
            //chartControl1.ToolTipEnabled = DevExpress.Utils.DefaultBoolean.True;
            //if (format == "yyyy")
            //    series.ToolTipPointPattern = "{A}: { V:N0}";
            //else
            //    series.ToolTipPointPattern = "{A:" + format + "}: { V:N0}";


            series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            SideBySideBarSeriesLabel label = (series.Label as SideBySideBarSeriesLabel);
            label.Position = BarSeriesLabelPosition.Center;
            label.TextPattern = "{V:N0}";

            SideBySideBarSeriesView view = series.View as SideBySideBarSeriesView;
            view.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            if (comboTimes.SelectedIndex ==1)
                view.BarWidth = 5;
            

            XYDiagram diagram = chartControl1.Diagram as XYDiagram;
            NumericScaleOptions scaleOptions = diagram.AxisX.NumericScaleOptions;
            diagram.AxisX.QualitativeScaleOptions.AutoGrid = false;

            AxisLabel axisLabel = diagram.AxisX.Label;
            axisLabel.ResolveOverlappingOptions.AllowHide = true;
            axisLabel.ResolveOverlappingOptions.AllowRotate = true;
            axisLabel.ResolveOverlappingOptions.AllowStagger = true;
            axisLabel.ResolveOverlappingOptions.MinIndent = 5;
            scaleOptions.ScaleMode = ScaleMode.Automatic;
            if (format == "dd/MM/yyyy")
            {
                diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Day;
                diagram.AxisX.Label.TextPattern = "{A:" + format + "}";
            }
            else if (format == "MM/yyyy")
            {
                diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Month;
                diagram.AxisX.Label.TextPattern = "{A:" + format + "}";
            }
            else
                diagram.AxisX.Label.TextPattern = "{A}";

            diagram.AxisY.Label.TextPattern = "{A:N0}";
            diagram.AxisX.GridLines.Visible = true;

            // REVENUE
            Series series1 = new Series("DOANH THU", ViewType.Line);
            if (format == "yyyy")
                series1.ArgumentScaleType = ScaleType.Numerical;
            else
                series1.ArgumentScaleType = ScaleType.DateTime;
            series1.ArgumentDataMember = "VOUCHERDATE";

            series1.ValueDataMembers.AddRange(new string[] { "REVENUE" });
            chartControl1.Series.Add(series1);
            // Bind the series to data.
            series1.DataSource = data;

            series1.Label.TextPattern = "{VP:p0} ({V:N0})";
            series1.LegendTextPattern = "{A}";
            ((LineSeriesView)series1.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
            ((LineSeriesView)series1.View).LineStyle.DashStyle = DashStyle.Solid;


            //COST
            Series series2 = new Series("VỐN", ViewType.Line);
            if (format == "yyyy")
                series2.ArgumentScaleType = ScaleType.Numerical;
            else
                series2.ArgumentScaleType = ScaleType.DateTime;
            series2.ArgumentDataMember = "VOUCHERDATE";

            series2.ValueDataMembers.AddRange(new string[] { "COST" });
            chartControl1.Series.Add(series2);
            // Bind the series to data.
            series2.DataSource = data;

            series2.Label.TextPattern = "{VP:p0} ({V:N0})";
            series2.LegendTextPattern = "{A}";
            ((LineSeriesView)series2.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
            ((LineSeriesView)series2.View).LineStyle.DashStyle = DashStyle.Solid;


            chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chartControl1.Legend.Title.Visible = false;
        }


        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "Report_Profit_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            
        }

        private void GrdViewData_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "colNo" && e.RowHandle > -1)
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (!buttonPrint.Enabled)
                return;
            buttonPrint.Enabled = false;
            Globals.PrintGrid(grdControlMain);
            buttonPrint.Enabled = true;
        }

        private void frmProfitReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
        }

    
        private void InitGridView()
        {
            
        }
        private void comboTimes_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            switch (comboTimes.SelectedIndex)
            {
                case 0: // ngày
                    format = "dd/MM/yyyy";
                    break;
                case 1: // tháng
                    format = "MM/yyyy";
                    break;
                case 2: // name
                    format = "yyyy";
                    break;
            }

            dteFromDate.Properties.DisplayFormat.FormatString = format;
            dteFromDate.Properties.EditFormat.FormatString = format;
            dteFromDate.Properties.Mask.EditMask = format;

            dteToDate.Properties.DisplayFormat.FormatString = format;
            dteToDate.Properties.EditFormat.FormatString = format;
            dteToDate.Properties.Mask.EditMask = format;

            if (format == "yyyy")
            {
                colVoucherDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                colVoucherDate.DisplayFormat.FormatString = "";
            }
            else
                colVoucherDate.DisplayFormat.FormatString = format;
            grdControlMain.DataSource = null;
            grdControlMain.RefreshDataSource();
        }

        private void rdoObjectView_SelectedIndexChanged(object sender, EventArgs e)
        {
            InitGridView();
            grdControlMain.DataSource = null;
            grdControlMain.RefreshDataSource();
        }
    }

}
