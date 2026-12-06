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

namespace ClinicManagement.DUI.REPORTS.SALES
{
    public partial class frmSalesOfStaffReport : DevExpress.XtraEditors.XtraForm
    {
        private Library.WebCore.ResultMessage objResultMessage = null;
        private DateTime dtFromDate = DateTime.Now;
        private DateTime dtToDate = DateTime.Now;
        private string format = "dd/MM/yyyy";
        public frmSalesOfStaffReport()
        {
            InitializeComponent();
        }

        private void frmSalesOfStaffReport_Load(object sender, EventArgs e)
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
                "@StoreID", ucStore.StoreID,
                "@UserID", -1,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "INV_SALESOFSTAFF_REPORT", objKeyword);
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

            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();

            if (rdoObjectView.SelectedIndex != 0)
                rdoObjectView.SelectedIndex = 0;
            else
                CreatedSummaryChart(dtbData, format);
        }

        private void CreatedSummaryChart(DataTable data, string format)
        {
            chartControl1.Series.Clear();
            
            // REVENUE
            Series series = new Series("Doanh số", ViewType.Bar);
            chartControl1.Series.Add(series);
            
            series.DataSource = data;
            //if (format == "yyyy")
            //    series.ArgumentScaleType = ScaleType.Numerical;
            //else
            //    series.ArgumentScaleType = ScaleType.;
            series.ArgumentDataMember = "FULLNAME";
            series.ValueScaleType = ScaleType.Numerical;
            series.ValueDataMembers.AddRange(new string[] { "TOTALAMOUNT" });
            // Disable a crosshair cursor.
            chartControl1.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.False;
            // Enable chart tooltips. 
            chartControl1.ToolTipEnabled = DevExpress.Utils.DefaultBoolean.True;
            series.ToolTipPointPattern = "{A}: {V:N0}";
            series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            SideBySideBarSeriesLabel label = (series.Label as SideBySideBarSeriesLabel);
            label.Position = BarSeriesLabelPosition.Center;
            label.TextPattern = "{V:N0}";
            SideBySideBarSeriesView view = series.View as SideBySideBarSeriesView;
            view.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
            //view.BarWidth = 1;
            

            XYDiagram diagram = chartControl1.Diagram as XYDiagram;
            NumericScaleOptions scaleOptions = diagram.AxisX.NumericScaleOptions;
            diagram.AxisX.QualitativeScaleOptions.AutoGrid = false;

            AxisLabel axisLabel = diagram.AxisX.Label;
            axisLabel.ResolveOverlappingOptions.AllowHide = true;
            axisLabel.ResolveOverlappingOptions.AllowRotate = true;
            axisLabel.ResolveOverlappingOptions.AllowStagger = true;
            axisLabel.ResolveOverlappingOptions.MinIndent = 5;
            scaleOptions.ScaleMode = ScaleMode.Automatic;
            //if (format == "dd/MM/yyyy")
            //{
            //    diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Day;
            //    diagram.AxisX.Label.TextPattern = "{A:" + format + "}";
            //}
            //if (format == "MM/yyyy")
            //{
            //    diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Month;
            //    diagram.AxisX.Label.TextPattern = "{A:" + format + "}";
            //}
            //else
            //    diagram.AxisX.Label.TextPattern = "{A}";

            diagram.AxisY.Label.TextPattern = "{A:N0}";
            diagram.AxisX.GridLines.Visible = true;
            chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chartControl1.Legend.Title.Visible = false;
        }

        private void CreateChartTitle(string strFullName)
        {
            // Create chart titles.
            ChartTitle chartTitle1 = new ChartTitle();

            // Define the text for the titles.
            chartTitle1.Text = string.Format("DOANH SỐ NHÂN VIÊN BÁN HÀNG</br>{0}", strFullName);

            chartTitle1.WordWrap = true;
            chartTitle1.MaxLineCount = 2;

            // Define the alignment of the titles.
            chartTitle1.Alignment = StringAlignment.Center;

            // Place the titles where it's required.
            chartTitle1.Dock = ChartTitleDockStyle.Top;

            // Customize a title's appearance.
            chartTitle1.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            chartTitle1.Font = new Font("Tahoma", 16, FontStyle.Regular);
            //chartTitle1.TextColor = Color.Red;
            chartTitle1.Indent = 10;

            // Add the titles to the chart.
            chartControl1.Titles.Clear();
            chartControl1.Titles.AddRange(new ChartTitle[] {
                chartTitle1
                });
        }

        private void LoadDataDetail(int intUserID, string strFullName, int intStoreID)
        {
            int ReportType = rdoObjectView.SelectedIndex - 1;
            if (rdoObjectView.SelectedIndex == 0)
                ReportType = 0;
            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@StoreID", ucStore.StoreID,
                "@UserID", intUserID,
                "@ReportType", ReportType,
                "@GroupBy", comboTimes.SelectedIndex,
                "@FromDate", dtFromDate,
                "@ToDate", dtToDate
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "INV_SALESOFSTAFF_DETAIL_REPORT", objKeyword);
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

            CreateChartTitle(strFullName);
            CreatedDetailChart(dtbData);
        }
        private void CreatedDetailChart(DataTable data)
        {
            chartControl1.Series.Clear();
            if (rdoObjectView.SelectedIndex == 0 | rdoObjectView.SelectedIndex == 1)
            {
                Series series1 = new Series("DOANH SỐ", ViewType.Bar);
                series1.ArgumentDataMember = "SUBGROUPNAME";

                series1.ValueDataMembers.AddRange(new string[] { "TOTALAMOUNT" });
                chartControl1.Series.Add(series1);
                // Bind the series to data.
                series1.DataSource = data;

                series1.Label.TextPattern = "{VP:p0} ({V:N0})";
                series1.LegendTextPattern = "{A}";
                BarSeriesLabel label = (BarSeriesLabel)series1.Label;
                label.TextPattern = "{V:N0}";
                label.ResolveOverlappingMode = ResolveOverlappingMode.Default;
                SideBySideBarSeriesView view = series1.View as SideBySideBarSeriesView;
                view.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
                //view.BarWidth = 1;


                XYDiagram diagram = chartControl1.Diagram as XYDiagram;
                NumericScaleOptions scaleOptions = diagram.AxisX.NumericScaleOptions;
                diagram.AxisX.QualitativeScaleOptions.AutoGrid = false;

                AxisLabel axisLabel = diagram.AxisX.Label;
                axisLabel.ResolveOverlappingOptions.AllowHide = true;
                axisLabel.ResolveOverlappingOptions.AllowRotate = true;
                axisLabel.ResolveOverlappingOptions.AllowStagger = true;
                axisLabel.ResolveOverlappingOptions.MinIndent = 5;
                scaleOptions.ScaleMode = ScaleMode.Automatic;

                if (comboTimes.SelectedIndex == 0)
                {
                    diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Day;
                    diagram.AxisX.Label.TextPattern = "{A:" + format + "}";
                }
                else if (comboTimes.SelectedIndex == 1)
                {
                    diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Month;
                    diagram.AxisX.Label.TextPattern = "{A:" + format + "}";
                }
                else
                    diagram.AxisX.Label.TextPattern = "{A}";
            }
            else if (rdoObjectView.SelectedIndex == 2)
            {
                Series series1 = new Series("DOANH SỐ", ViewType.Line);
                if (format == "yyyy")
                    series1.ArgumentScaleType = ScaleType.Numerical;
                else
                    series1.ArgumentScaleType = ScaleType.DateTime;
                series1.ArgumentDataMember = "VOUCHERDATE";

                series1.ValueDataMembers.AddRange(new string[] { "TOTALAMOUNT" });
                chartControl1.Series.Add(series1);
                // Bind the series to data.
                series1.DataSource = data;

                series1.Label.TextPattern = "{VP:p0} ({V:N0})";
                series1.LegendTextPattern = "{A}";
                //StackedLineSeriesLabel label = (BarSeriesLabel)series1.Label;
                //label.TextPattern = "{V:N0}";
                //label.ResolveOverlappingMode = ResolveOverlappingMode.Default;
                //SideBySideBarSeriesView view = series1.View as SideBySideBarSeriesView;
                //view.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
                //view.BarWidth = 1;
                // Access the view-type-specific options of the series.
                ((LineSeriesView)series1.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
                ((LineSeriesView)series1.View).LineMarkerOptions.Kind = MarkerKind.Circle;
                ((LineSeriesView)series1.View).LineStyle.DashStyle = DashStyle.Solid;

                // Access the type-specific options of the diagram.
                ((XYDiagram)chartControl1.Diagram).EnableAxisXZooming = true;



                XYDiagram diagram = chartControl1.Diagram as XYDiagram;
                NumericScaleOptions scaleOptions = diagram.AxisX.NumericScaleOptions;
                diagram.AxisX.QualitativeScaleOptions.AutoGrid = false;

                AxisLabel axisLabel = diagram.AxisX.Label;
                axisLabel.ResolveOverlappingOptions.AllowHide = true;
                axisLabel.ResolveOverlappingOptions.AllowRotate = true;
                axisLabel.ResolveOverlappingOptions.AllowStagger = true;
                axisLabel.ResolveOverlappingOptions.MinIndent = 5;
                scaleOptions.ScaleMode = ScaleMode.Automatic;

                if (comboTimes.SelectedIndex == 0)
                {
                    diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Day;
                    diagram.AxisX.Label.TextPattern = "{A:" + format + "}";
                }
                else if (comboTimes.SelectedIndex == 1)
                {
                    diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Month;
                    diagram.AxisX.Label.TextPattern = "{A:" + format + "}";
                }
                else
                    diagram.AxisX.Label.TextPattern = "{A}";
            }

            


            // Customize the legend.
            //chartControl1.Legend.Title.Text = "Chú thích";
            chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chartControl1.Legend.Title.Visible = false;
        }
        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "Report_SalesOfStaff_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn nhân viên!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            LoadDataDetail(Convert.ToInt32(row["USERID"]), Convert.ToString(row["FULLNAME"]), ucStore.StoreID);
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

        private void frmSalesOfStaffReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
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
            //grdControlMain.DataSource = null;
            //grdControlMain.RefreshDataSource();
        }

        private void rdoObjectView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdViewData.FocusedRowHandle < 0)
                return;
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;
            if (rdoObjectView.SelectedIndex == 0)
                CreatedSummaryChart((DataTable)grdControlMain.DataSource, format);
            else
                LoadDataDetail(Convert.ToInt32(row["USERID"]), Convert.ToString(row["FULLNAME"]), ucStore.StoreID);
        }
    }

}
