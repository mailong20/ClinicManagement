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
    public partial class frmSummaryVoucherReport : DevExpress.XtraEditors.XtraForm
    {
        private Library.WebCore.ResultMessage objResultMessage = null;
        private DateTime dtFromDate = DateTime.Now;
        private DateTime dtToDate = DateTime.Now;
        private string format = "dd/MM/yyyy";
        public frmSummaryVoucherReport()
        {
            InitializeComponent();
        }

        private void frmSummaryVoucherReport_Load(object sender, EventArgs e)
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
            if (rdoMode.SelectedIndex == 0) // TONG HOP
            {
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
            }
            else // CHI TIET
            {
                switch (comboTimes.SelectedIndex)
                {
                    case 0: // NGAY
                        if (tspan.TotalDays > 90)
                        {
                            Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chỉ xem báo cáo trong 90 ngày!");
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
                        if (toDate.Year - fromDate.Year > 1)
                        {
                            Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chỉ xem báo cáo trong 1 năm!");
                            dteFromDate.Focus();
                            return false;
                        }
                        break;
                }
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
            int intType = 0;
            if (rdoVoucherType.SelectedIndex == 1)
                intType = 1;
            else if (rdoVoucherType.SelectedIndex == 2)
                intType = -1;

            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@GroupBy", comboTimes.SelectedIndex,
                "@Mode", rdoMode.SelectedIndex,
                "@Type", intType,
                "@StoreID", ucStore.StoreID,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "INV_SUMMARYVOUCHER_REPORT", objKeyword);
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

            if (rdoMode.SelectedIndex==0) // Tong hop
                CreatedSummaryChart(dtbData, format);
            else
                CreatedDetailChart(dtbData);
        }

        private void CreatedSummaryChart(DataTable data, string format)
        {
            chartControl1.Series.Clear();
            
            // REVENUE
            Series series = new Series("Doanh Thu", ViewType.Bar);
            chartControl1.Series.Add(series);
            
            series.DataSource = data;
            if (format == "yyyy")
                series.ArgumentScaleType = ScaleType.Numerical;
            else
                series.ArgumentScaleType = ScaleType.DateTime;
            series.ArgumentDataMember = "VOUCHERDATE";
            series.ValueScaleType = ScaleType.Numerical;
            series.ValueDataMembers.AddRange(new string[] { "REVENUE" });
            BarSeriesLabel label = (BarSeriesLabel)series.Label;
            label.TextPattern = "{V:N0}";
            label.ResolveOverlappingMode = ResolveOverlappingMode.Default;
            SideBySideBarSeriesView view = series.View as SideBySideBarSeriesView;
            view.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            if (comboTimes.SelectedIndex ==1)
                view.BarWidth = 5;
            
            // COST
            Series series1 = new Series("Chi phí", ViewType.Bar);
            chartControl1.Series.Add(series1);
            series1.DataSource = data;
            if (format == "yyyy")
                series1.ArgumentScaleType = ScaleType.Numerical;
            else
                series1.ArgumentScaleType = ScaleType.DateTime;
            series1.ArgumentDataMember = "VOUCHERDATE";
            series1.ValueScaleType = ScaleType.Numerical;
            series1.ValueDataMembers.AddRange(new string[] { "COST" });
            BarSeriesLabel label1 = (BarSeriesLabel)series1.Label;
            label1.TextPattern = "{V:N0}";
            label1.ResolveOverlappingMode = ResolveOverlappingMode.Default;
            SideBySideBarSeriesView view1 = series1.View as SideBySideBarSeriesView;
            view1.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            if (comboTimes.SelectedIndex == 1)
                view1.BarWidth = 5;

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
        }

        
        private void CreatedDetailChart(DataTable data)
        {
            
            chartControl1.Series.Clear();
            // Create a pie series.
            Series series1 = new Series("DOANH THU", ViewType.Pie);

            // Bind the series to data.
            series1.DataSource = DataPoint.GetDataPoints(data, 1);
            series1.ArgumentDataMember = "Argument";
            series1.ValueDataMembers.AddRange(new string[] { "Value" });
            chartControl1.Series.Add(series1);
            series1.Label.TextPattern = "{VP:p0} ({V:N0})";
            series1.LegendTextPattern = "{A}";
            ((PieSeriesLabel)series1.Label).Position = PieSeriesLabelPosition.TwoColumns;
            ((PieSeriesLabel)series1.Label).ResolveOverlappingMode = ResolveOverlappingMode.Default;
            
            PieSeriesView myView = (PieSeriesView)series1.View;
            myView.ExplodedPointsFilters.Add(new SeriesPointFilter(SeriesPointKey.Value_1, DataFilterCondition.GreaterThanOrEqual, 9));
            myView.ExplodedPointsFilters.Add(new SeriesPointFilter(SeriesPointKey.Argument, DataFilterCondition.NotEqual, "Others"));
            myView.ExplodeMode = PieExplodeMode.UseFilters;
            myView.ExplodedDistancePercentage = 30;
            myView.RuntimeExploding = true;
            SeriesTitle title = new SeriesTitle();
            title.Text = "{S}";
            title.Alignment = StringAlignment.Center;
            title.Dock = ChartTitleDockStyle.Bottom;
            myView.Titles.Clear();
            myView.Titles.Add(title);


            // Create a pie series.
            Series series2 = new Series("CHI PHÍ", ViewType.Pie);
            // Bind the series to data.
            series2.DataSource = DataPoint.GetDataPoints(data, -1);
            series2.ArgumentDataMember = "Argument";
            series2.ValueDataMembers.AddRange(new string[] { "Value" });
            chartControl1.Series.Add(series2);
            series2.Label.TextPattern = "{VP:p0} ({V:N0})";
            series2.LegendTextPattern = "{A}";
            ((PieSeriesLabel)series2.Label).Position = PieSeriesLabelPosition.TwoColumns;
            ((PieSeriesLabel)series2.Label).ResolveOverlappingMode = ResolveOverlappingMode.Default;
            PieSeriesView myView2 = (PieSeriesView)series2.View;
            myView2.ExplodedPointsFilters.Add(new SeriesPointFilter(SeriesPointKey.Value_1, DataFilterCondition.GreaterThanOrEqual, 9));
            myView2.ExplodedPointsFilters.Add(new SeriesPointFilter(SeriesPointKey.Argument, DataFilterCondition.NotEqual, "Others"));
            myView2.ExplodeMode = PieExplodeMode.UseFilters;
            myView2.ExplodedDistancePercentage = 30;
            myView2.RuntimeExploding = true;

            SeriesTitle title1 = new SeriesTitle();
            title1.Text = "{S}";
            title1.Alignment = StringAlignment.Center;
            title1.Dock = ChartTitleDockStyle.Bottom;

            myView2.Titles.Clear();
            myView2.Titles.Add(title1);


            // Customize the legend.
            chartControl1.Legend.Title.Text = "Chú thích";
            chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartControl1.Legend.Title.Visible = true;
        }
        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "Report_SummaryVoucher_" + string.Format("{0:yyMMdd}", DateTime.Now));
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

        private void frmSummaryVoucherReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
        }

        private void rdoMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            colPayer.Visible = rdoMode.SelectedIndex == 1;
            colPayFor.Visible = rdoMode.SelectedIndex == 1;
            colVoucherType.Visible = rdoMode.SelectedIndex == 1;

            colNo.VisibleIndex = 0;
            if (rdoMode.SelectedIndex == 0) // tong hop
            {
                colVoucherType.GroupIndex = -1;
                colVoucherDate.VisibleIndex = 1;
                colRevenue.VisibleIndex = 2;
                colCost.VisibleIndex = 3;
                splitContainerControl1.SplitterPosition = 590;
            }
            else
            {
                colVoucherType.GroupIndex = 0;
                colVoucherType.VisibleIndex = 1;
                colVoucherDate.VisibleIndex = 2;
                colPayer.VisibleIndex = 3;
                colPayFor.VisibleIndex = 4;
                colRevenue.VisibleIndex = 5;
                colCost.VisibleIndex = 5;
                splitContainerControl1.SplitterPosition = 980;
                colVoucherDate.Width = 140;
            }

            grdControlMain.DataSource = null;
            grdControlMain.RefreshDataSource();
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

            if (rdoMode.SelectedIndex == 0)// Tong Hop
            {
                if (format == "yyyy")
                {
                    colVoucherDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    colVoucherDate.DisplayFormat.FormatString = "";
                }
                else
                    colVoucherDate.DisplayFormat.FormatString = format;
            }
            grdControlMain.DataSource = null;
            grdControlMain.RefreshDataSource();
        }


    }

    public class DataPoint
    {
        public string Argument { get; set; }
        public double Value { get; set; }

        public static List<DataPoint> GetDataPoints(DataTable data, int vouchertype)
        {
            string epx_sum = "SUM(REVENUE)";
            if (vouchertype == -1)
                epx_sum = "SUM(COST)";
            DataRow[] dataRows = data.Select("ISSPEND = " + vouchertype.ToString());
            List<DataPoint> listData = new List<DataPoint>();
            foreach (DataRow row in Globals.VoucherTypeCache.Select("ISSPEND = " + vouchertype.ToString())) 
            {
                object sumObject;
                sumObject = data.Compute(epx_sum, string.Format("ISSPEND = {0} AND VOUCHERTYPEID = {1}", vouchertype, row["VOUCHERTYPEID"].ToString()));
                listData.Add(new DataPoint { Argument = row["VOUCHERTYPENAME"].ToString(), Value = sumObject.ToString() == "" ? 0.0 : Convert.ToDouble(sumObject.ToString()) });
            }
            return listData;
        }
    }
}
