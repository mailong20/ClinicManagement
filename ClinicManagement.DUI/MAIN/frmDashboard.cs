using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Library.AppCore.LoadControls;
using Microsoft.Reporting.WinForms;
using DevExpress.XtraCharts;
using System.Threading;
using System.Diagnostics;

namespace ClinicManagement.DUI.MAIN
{
    public partial class frmDashboard : DevExpress.XtraEditors.XtraForm
    {
        private DataSet dsData = null;
        private Thread thread;
        private Library.WebCore.ResultMessage objResultMessage = null;
        private bool bolgroupDailyReport = false;
        private bool bolgroupRevenue = false;
        private bool bolgroupOutputVoucher = false;
        private bool bolgroupActivity = false;

        private enum EPrintType
        {
            Bill_80,
            A5,
            A4,
            BienBanGiaoHang,
            BienBanGiaoHang_KhongGia
        }

        public frmDashboard()
        {
            InitializeComponent();
            InitDashboard();
        }

        public void InitDashboard()
        {
            pictureLogo.Image = Image.FromFile(@"./img/logo-phong-kham.png");
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            repOutputStatus.DataSource = Globals.OutputStatusCache.Copy();
            grdControlMain.BackColor = this.BackColor;
            comboTimes.SelectedIndex = 0;
            //listActivity.BackColor = groupDailyReport.BackColor;
            timer1.Start();
            timer1_Tick(null, null);
        }


        public void Permission(List<BO.SYS.PermissionUser> permissionUsers, string control_name)
        {
            var permision = permissionUsers.Where(r => r.PermissionType == 0 & r.ControlName == control_name).FirstOrDefault();
            if (permision != null)
            {
                var permissions = permissionUsers.Where(r => r.PermissionType == 1 & r.ParentID == permision.PermissionCode);
                if (permissions != null)
                {
                    foreach (var row in permissions)
                    {
                        switch (row.ControlName)
                        {
                            case "groupDailyReport":
                                bolgroupDailyReport = row.Active;
                                break;
                            case "groupRevenue":
                                bolgroupRevenue = row.Active;
                                break;
                            case "groupOutputVoucher":
                                bolgroupOutputVoucher = row.Active;
                                break;
                            case "groupActivity":
                                bolgroupActivity = row.Active;
                                break;
                        }
                    }
                }
            }
            groupDailyReport.Visible = bolgroupDailyReport;
            groupRevenue.Visible = bolgroupRevenue;
            if (!bolgroupRevenue && !bolgroupDailyReport) // ẩn cả 2
            {
                groupOutputVoucher.Top = 12;
                groupOutputVoucher.Height = 623;
            }
            else if (!bolgroupDailyReport) // Chỉ ẩn daily report
            {
                groupRevenue.Top = 12;
                groupOutputVoucher.Top = 323;
                groupOutputVoucher.Height = 312;
            }
            else if (!bolgroupRevenue) // chỉ ẩn biểu đồ
            {
                groupOutputVoucher.Top = 148;
                groupOutputVoucher.Height = 487;
            }

            colTotalAmount.Visible = colPaid.Visible = colRemain.Visible =
                Globals.bolViewSalePrice;

            colTotalAmount.OptionsColumn.ShowInCustomizationForm =
                colPaid.OptionsColumn.ShowInCustomizationForm =
                colRemain.OptionsColumn.ShowInCustomizationForm =
                Globals.bolViewSalePrice;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (thread == null || !thread.IsAlive)
            {
                thread = new Thread(new ThreadStart(() => { LoadData(); Completed(); }));
                thread.IsBackground = true;
                thread.Start();
            }
        }

        private delegate void dlgCompleted();
        private void Completed()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new dlgCompleted(Completed));
            }
            else { 
                try
                {
                    if (dsData == null)
                        return;
                    if (bolgroupDailyReport && dsData.Tables.Count > 0 && dsData.Tables[0].Rows.Count > 0)
                    {
                        DataRow row = dsData.Tables[0].Rows[0];
                        labelSalesDaily.Text = Convert.ToDecimal(row["SALESDAILY"]).ToString("N0");
                        labelDailyCount.Text = Convert.ToDecimal(row["SALESCOUNT"]).ToString("N0") + " Hóa đơn";
                        labelRevenue.Text = Convert.ToDecimal(row["REVENUEDAILY"]).ToString("N0");
                        labelCost.Text = Convert.ToDecimal(row["COSTDAILY"]).ToString("N0");
                        decimal decYesterday = Convert.ToDecimal(row["YESTERDAY"]);
                        decimal decLastMonth = Convert.ToDecimal(row["LASTMONTH"]);
                        labelSalesYesterday.Text = decYesterday.ToString("##0.##") + "%";
                        labelSalesMonth.Text = decLastMonth.ToString("##0.##") + "%";
                        labelNewCustomerC.Text = row["NEWCUSTOMER"].ToString().PadLeft(2, '0') + " Khách";

                        if (decYesterday < 0)
                        {
                            labelSalesYesterday.ForeColor = Color.Red;
                            picYesterday.EditValue = global::ClinicManagement.DUI.Properties.Resources.down_48;
                        }
                        else
                        {
                            labelSalesYesterday.ForeColor = Color.ForestGreen;
                            picYesterday.EditValue = global::ClinicManagement.DUI.Properties.Resources.up_48;
                        }
                        if (decLastMonth < 0)
                        {
                            labelSalesMonth.ForeColor = Color.Red;
                            picMonth.EditValue = global::ClinicManagement.DUI.Properties.Resources.down_48;
                        }
                        else
                        {
                            labelSalesMonth.ForeColor = Color.ForestGreen;
                            picMonth.EditValue = global::ClinicManagement.DUI.Properties.Resources.up_48;
                        }
                    }
                    if (bolgroupRevenue && dsData.Tables.Count > 1)
                    {
                        CreatedSummaryChart(dsData.Tables[1]);
                    }

                    if (bolgroupOutputVoucher && dsData.Tables.Count > 2)
                    {
                        grdControlMain.DataSource = dsData.Tables[2];
                        grdControlMain.RefreshDataSource();
                    }
                    if (bolgroupActivity && dsData.Tables.Count > 3)
                    {
                        listActivity.DataSource = dsData.Tables[3];
                    }
                }
                catch (Exception ex)
                {
                    var st = new StackTrace(ex, true);
                    // Get the top stack frame
                    var frame = st.GetFrame(0);
                    // Get the line number from the stack frame
                    var line = frame.GetFileLineNumber();
                    MessageBox.Show(ex.Message + " - Line: " + line.ToString());
                }
            }
        }

        private void LoadData()
        {
            try
            {
                dsData = null;
                object[] objKeyword = new object[] {
                    "@MODEDAY", comboTimes.SelectedIndex
                };

                string[] para_out = { "v_out1", "v_out2", "v_out3" };

                objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataSet(ref dsData, "SYS_INIT_DASHBOARD", para_out, objKeyword);
            }
            catch (Exception ex)
            {
            }
        }

        #region DOANH SỐ THÁNG NÀY
        private void CreatedSummaryChart(DataTable data)
        {
            try
            {
                chartControl1.Series.Clear();

                // REVENUE
                Series series = new Series("Doanh số", ViewType.Bar);
                chartControl1.Series.Add(series);
                series.DataSource = data;
                series.ArgumentScaleType = ScaleType.DateTime;
                series.ArgumentDataMember = "VOUCHERDATE";
                series.ValueScaleType = ScaleType.Numerical;
                series.ValueDataMembers.AddRange(new string[] { "REVENUE" });
                // Disable a crosshair cursor.
                chartControl1.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.False;
                // Enable chart tooltips. 
                chartControl1.ToolTipEnabled = DevExpress.Utils.DefaultBoolean.True;
                series.ToolTipPointPattern = "{A:dddd dd/MM}: {V:N0}";

                series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                SideBySideBarSeriesLabel label = (series.Label as SideBySideBarSeriesLabel);
                label.Position = BarSeriesLabelPosition.Center;
                label.TextPattern = "{V:N0}";

                SideBySideBarSeriesView view = series.View as SideBySideBarSeriesView;
                view.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                view.BarDistance = 0.1;
                view.BarDistanceFixed = 2;
                view.BarWidth = 0.7;
                view.EqualBarWidth = false;

                XYDiagram diagram = chartControl1.Diagram as XYDiagram;
                if (diagram == null)
                    return;
                NumericScaleOptions scaleOptions = diagram.AxisX.NumericScaleOptions;
                diagram.AxisX.QualitativeScaleOptions.AutoGrid = false;

                AxisLabel axisLabel = diagram.AxisX.Label;
                axisLabel.ResolveOverlappingOptions.AllowHide = true;
                axisLabel.ResolveOverlappingOptions.AllowRotate = true;
                axisLabel.ResolveOverlappingOptions.AllowStagger = true;
                axisLabel.ResolveOverlappingOptions.MinIndent = 5;
                scaleOptions.ScaleMode = ScaleMode.Automatic;

                diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Day;
                diagram.AxisX.Label.TextPattern = "{A:ddd dd/MM}";
                //diagram.AxisX.GridLines.Visible = false;

                diagram.AxisY.Label.TextPattern = "{A:N0}";

                chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
                chartControl1.Legend.Title.Visible = false;
            }
            catch { }
        }

        private void comboTimes_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboTimes.SelectedIndex)
            {
                case 0:
                    groupRevenue.Text = "DOANH SỐ 7 NGÀY QUA (nghìn đồng)";
                    break;
                case 1:
                    groupRevenue.Text = "DOANH SỐ 30 NGÀY QUA (nghìn đồng)";
                    break;
                case 2:
                    groupRevenue.Text = "DOANH SỐ TUẦN NÀY (nghìn đồng)";
                    break;
                case 3:
                    groupRevenue.Text = "DOANH SỐ THÁNG NÀY (nghìn đồng)";
                    break;
            }
            LoadData();
            Completed();
        }

        private void grdViewData_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "colNo" && e.RowHandle > -1)
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }
        #endregion

        #region ĐƠN HÀNG TRONG NGÀY

        private void grdControlMain_DoubleClick(object sender, EventArgs e)
        {
            //if (!btnEdit.Enabled)
            //    return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu xuất để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            if (Convert.ToBoolean(row["ISSALE"]))
            {
                PM.frmQuickSalesOrder frm = new PM.frmQuickSalesOrder(true);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.IsShowProductSearchControl = true;
                frm.VoucherID = row["OUTPUTVOUCHERID"].ToString();
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
            else
            {
                PM.frmOutputVoucher frm = new PM.frmOutputVoucher(true);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.IsShowProductSearchControl = false;
                frm.VoucherID = row["OUTPUTVOUCHERID"].ToString();
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();

            }
        }

        private void mnuItemPayment_Click(object sender, EventArgs e)
        {
            if (!mnuItemPayment.Enabled)
                return;

            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu xuất để thanh toán!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            BO.PM.OutputVoucher objOutputVoucher = null;
            objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().LoadInfo(ref objOutputVoucher, row["OUTPUTVOUCHERID"].ToString());
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (objOutputVoucher.PaidOff >= objOutputVoucher.TotalAmount)
            {
                MessageBoxObject.MessagesWarning(this, "Phiếu đã được thanh toán đủ!");
                return;
            }

            ACC.frmVoucher frm = new ACC.frmVoucher();
            frm.bolIsSpend = 1;
            frm.outputVoucher = objOutputVoucher;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void mnuItemPrintInvoice_Click(object sender, EventArgs e)
        {
            if (!mnuItemPrintInvoice.Enabled)
                return;

            PrintOutputVoucher(EPrintType.Bill_80);
        }

        private void mnuItemPrintOutputVoucherA5Doc_Click(object sender, EventArgs e)
        {
            if (!mnuItemPrintOutputVoucherA5Doc.Enabled)
                return;

            PrintOutputVoucher(EPrintType.A5);
        }

        private void mnuItemPrintOutputVoucherA4_Click(object sender, EventArgs e)
        {
            if (!mnuItemPrintOutputVoucherA4.Enabled)
                return;

            PrintOutputVoucher(EPrintType.A4);
        }

        //private void mnuItemBBGH_Click(object sender, EventArgs e)
        //{
        //    if (!mnuItemBBGH.Enabled)
        //        return;

        //    PrintOutputVoucher(EPrintType.BienBanGiaoHang);
        //}

        //private void mnuItemBBGH_KhongGia_Click(object sender, EventArgs e)
        //{
        //    if (!mnuItemBBGH_KhongGia.Enabled)
        //        return;

        //    PrintOutputVoucher(EPrintType.BienBanGiaoHang_KhongGia);
        //}

        private void PrintOutputVoucher(EPrintType PrintType)
        {
            try
            {
                if (grdViewData.FocusedRowHandle < 0)
                {
                    MessageBoxObject.MessagesWarning(this, "Vui lòng chọn phiếu xuất để in!");
                    return;
                }
                DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
                if (row == null)
                    return;

                BO.PM.OutputVoucher objOutputVoucher = null;
                objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().LoadInfo(ref objOutputVoucher, row["OUTPUTVOUCHERID"].ToString());
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }

                if (objOutputVoucher != null)
                {
                    //Globals.PrintVoucher(objOutputVoucher, "ReportIDInvoice");
                    string reportPath = string.Empty;

                    //ClinicManagement.BO.MD.Report objReport = null;
                    //if (PrintType == EPrintType.Bill_80) // Invoice
                    //    objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDInvoice"]));
                    //else if (PrintType == EPrintType.A4) // OutputVoucher
                    //    objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDOutputVoucher"]));
                    //if (objReport != null)
                    //{
                    //    reportPath = objReport.FileRDLC;
                    //}
                    switch (PrintType)
                    {
                        case EPrintType.Bill_80:
                            reportPath = "\\PRINTS\\rptOutputVoucher_80.rdlc";
                            break;
                        case EPrintType.A5:
                            reportPath = "\\PRINTS\\rptOutputVoucher_A5_F.rdlc";
                            break;
                        case EPrintType.A4:
                            reportPath = "\\PRINTS\\rptOutputVoucher_A4.rdlc";
                            break;
                        case EPrintType.BienBanGiaoHang:
                            reportPath = "\\PRINTS\\rptOutputVoucher_BB_A4.rdlc";
                            break;
                        case EPrintType.BienBanGiaoHang_KhongGia:
                            reportPath = "\\PRINTS\\rptOutputVoucher_BBKG_A4.rdlc";
                            break;
                    }


                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";

                    var list = objOutputVoucher.OutputVoucherDetailList.ToList();
                    if (!Globals.bolViewSalePrice)
                        list.ForEach(item => { item.SalePrice = 0; item.DiscountPercent = 0; item.VAT = 0; item.Discount = 0; });
                    dsData.Value = list;

                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "GH_" + objOutputVoucher.OutputVoucherID + "_" + objOutputVoucher.OutputDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objOutputVoucher);
                    frm.reportDataSource = dsData;
                    frm.strFileRdlc = reportPath;
                    frm.Show();

                }
            }
            catch (Exception ex)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, ex.Message);
            }
            finally
            {
            }
        }


        #endregion

        private void listActivity_DoubleClick(object sender, EventArgs e)
        {
            //DataRowView rowView = (DataRowView)listActivity.SelectedItem;
        }
    }
}
