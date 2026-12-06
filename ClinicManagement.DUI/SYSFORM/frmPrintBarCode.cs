using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using GenCode128;
using ClinicManagement.DUI.SEARCH;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmPrintBarCode : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbProductUnit = null;
        Library.AppCore.CustomControls.GridControl.GridCheckMarksSelection gridCheckMarksSelection = null;
        DataTable dt = new DataTable();
        

        public frmPrintBarCode()
        {
            InitializeComponent();
        }


        private void frmPrintBarCode_Load(object sender, EventArgs e)
        {
            InitControl();
            this.reportViewer1.RefreshReport();
        }

        public void Permission(List<BO.SYS.PermissionUser> permissionUsers, string control_name)
        {
            var permision = permissionUsers.Where(r => r.PermissionType == 2 & r.ControlName == control_name).FirstOrDefault();
            if (permision != null)
            {
                var permissions = permissionUsers.Where(r => r.PermissionType == 3 & r.ParentID == permision.PermissionCode);
                if (permissions != null)
                {
                    foreach (var row in permissions)
                    {
                        switch (row.ControlName)
                        {
                            case "buttonSavePrice":
                                colSalePrice.OptionsColumn.AllowEdit = row.Active;
                                break;
                            case "btnPrint":
                                btnPrint.Enabled = row.Active;
                                break;

                        }
                    }
                }
            }
        }


        private void InitControl()
        {
            grvMain.OptionsBehavior.AutoSelectAllInEditor = true;
            grvMain.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseUp;
            gridCheckMarksSelection = new Library.AppCore.CustomControls.GridControl.GridCheckMarksSelection(grvMain);
            colProductCode.VisibleIndex = 1;
            ucReport.IsBarcode = true;
            ucReport.InitControl(false);
            ucSubGroup.InitControl(true);

            dt.Columns.Add("STORENAME", typeof(String));
            dt.Columns.Add("BARCODE", typeof(String));
            dt.Columns.Add("PRODUCTUNITID", typeof(Int32));
            dt.Columns.Add("PRODUCTCODE", typeof(String));
            dt.Columns.Add("PRODUCTNAME", typeof(String));
            dt.Columns.Add("QUANTITYUNITNAME", typeof(String));
            dt.Columns.Add("SALEPRICE", typeof(Decimal));
            dt.Columns.Add("QUANTITY", typeof(Decimal));
            dt.Columns.Add("AMOUNT", typeof(Decimal));
            dt.Columns.Add("IMGBARCODE", typeof(byte[]));

            ucReport.ReportID = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDBarCode"]);
            textStoreName.Text = Convert.ToString(ClinicManagement.DUI.Properties.Settings.Default["StoreNameBarCode"]);
        }

        private bool ValidData()
        {
            
            return true;
        }


        public bool SearchProduct(string subgroupIdlist)
        {
            object[] objKeyword = new object[] {
                "@SUBGROUPIDLIST", subgroupIdlist
            };

            objResultMessage = new ClinicManagement.DA.MD.DA_ProductStore().SearchDataPrintBarCode(ref dtbProductUnit, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }
            if (dtbProductUnit != null)
            {
                grdMain.DataSource = dtbProductUnit;
                grdMain.RefreshDataSource();

                return true;
            }
            return false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!btnSearch.Enabled)
                return;
            btnSearch.Enabled = false;
            gridCheckMarksSelection.ClearSelection();
            if (string.IsNullOrEmpty(textVoucherID.Text))
                SearchProduct(ucSubGroup.SubGroupIDList);
            else
                LoadVoucehrInfo(textVoucherID.Text);
            btnSearch.Enabled = true;
        }

        private void btnViewPrint_Click(object sender, EventArgs e)
        {
            if (!btnViewPrint.Enabled)
                return;
            
            if (gridCheckMarksSelection.SelectedCount == 0)
                return;

            if (ucReport.ReportID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chưa chọn mẫu giấy in!");
                return;
            }
            btnViewPrint.Enabled = false;
            InitDataReport();
            ViewReport(ucReport.objReport);
            btnViewPrint.Enabled = true;
        }

        private void InitDataReport(int intNum = 0)
        {
            dt.Rows.Clear();
            DataRow new_row = null;
            int idx = 0;
            for (int i = 1; i <= intNum; i++)
            {
                new_row = dt.NewRow();
                new_row["STORENAME"] = "";
                new_row["PRODUCTCODE"] = "";
                new_row["PRODUCTNAME"] = "";
                new_row["QUANTITYUNITNAME"] = "";
                new_row["SALEPRICE"] = 0;
                new_row["BARCODE"] = "";
                new_row["QUANTITY"] = 0;
                new_row["AMOUNT"] = 0;
                new_row["IMGBARCODE"] = null;

                dt.Rows.InsertAt(new_row, idx);
                idx += 1;
            }

            foreach (DataRowView f in gridCheckMarksSelection.selection)
            {
                DataRow row = ((DataRowView)f).Row;
                string strBarCode = row["BARCODE"].ToString();
                if (string.IsNullOrWhiteSpace(strBarCode))
                    continue;
                MemoryStream MS = new MemoryStream();
                Code128Rendering.MakeBarcodeImage(strBarCode, 2, true).Save(MS, System.Drawing.Imaging.ImageFormat.Png);
                for (int i = 1; i <= Convert.ToInt32(row["QUANTITY"]); i++)
                {
                    new_row = dt.NewRow();
                    new_row["STORENAME"] = textStoreName.Text.Trim();
                    new_row["PRODUCTCODE"] = row["PRODUCTCODE"];
                    new_row["PRODUCTNAME"] = row["PRODUCTNAME"];
                    new_row["QUANTITYUNITNAME"] = row["QUANTITYUNITNAME"];
                    new_row["SALEPRICE"] = row["SALEPRICE"];
                    new_row["BARCODE"] = row["BARCODE"];
                    new_row["QUANTITY"] = 0;
                    new_row["AMOUNT"] = 0;
                    new_row["IMGBARCODE"] = MS.ToArray();

                    dt.Rows.InsertAt(new_row, idx);
                    idx += 1;
                }
            }
        }

        private void ViewReport(BO.MD.Report report)
        {
            try
            {
                this.reportViewer1.Reset();
                ReportDataSource dsData = new ReportDataSource();
                dsData.Name = "dsDetail";
                dsData.Value = dt;
                this.reportViewer1.LocalReport.DisplayName = report.ReportName;
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + report.FileRDLC;
                this.reportViewer1.LocalReport.EnableExternalImages = true;

                if (dsData != null)
                {
                    this.reportViewer1.LocalReport.DataSources.Clear();
                    this.reportViewer1.LocalReport.DataSources.Add(dsData);
                }
                //this.reportViewer1.LocalReport.SetParameters(reportParameters);
                this.reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
                this.reportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
                this.reportViewer1.ZoomPercent = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ZoomReport"]);
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, "Lỗi in phiếu", ex.Message);
            }
        }

        private void ucReport_ValueChanged(object sender, EventArgs e)
        {
            btnViewPrint_Click(null, null);
        }

        private void btnSelectedCell_Click(object sender, EventArgs e)
        {
            if (ucReport.ReportID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chưa chọn mẫu giấy in!");
                return;
            }
            int intType = 0;
            int max_row = 0;

            if (ucReport.objReport.FileRDLC.ToLower().Contains("2tem"))
            {
                intType = 0;
                max_row = 1;
            }
            else if (ucReport.objReport.FileRDLC.ToLower().Contains("3tem"))
            {
                intType = 1;
                max_row = 1;
            }
            else if (ucReport.objReport.FileRDLC.ToLower().Contains("a5"))
            {
                intType = 2;
                max_row = 10;
            }
            else if (ucReport.objReport.FileRDLC.ToLower().Contains("a4"))
            {
                intType = 3;
                max_row = 13;
            }

            frmSelectedCell frm = new frmSelectedCell();
            frm.ReportType = intType;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.SelectedCell != "")
                {
                    string[] arr = frm.SelectedCell.Split('x');
                    int row = Convert.ToInt32(arr[0]);
                    int col = Convert.ToInt32(arr[1]);
                    int num_code = (col - 1) * max_row + row - 1;
                    InitDataReport(num_code);
                    ViewReport(ucReport.objReport);
                }
                
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ucReport.ReportID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chưa chọn mẫu giấy in!");
                return;
            }
            try
            {
                if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn in mã vạch sản phẩm?", 1) == DialogResult.Yes)
                {
                    Globals.PrintBarCode(reportViewer1.LocalReport, ucReport.ReportID);
                }
            }
            catch (Exception exc)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, "Lỗi in mã vạch!", exc.Message);
            }
        }

        private void textVoucherID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textVoucherID.Text))
                LoadVoucehrInfo(textVoucherID.Text.ToUpper());
        }

        private bool LoadVoucehrInfo(string strVoucherID)
        {
            DataTable dtbDataInput = null;
            object[] objKeyword = new object[]
            {
                "@InputVoucherID", strVoucherID
            };
            objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucherDetail().SearchDataToTable(ref dtbDataInput, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }

            if (dtbDataInput != null)
            {
                //lstInputVoucherDetail = objInputVoucher.InputVoucherDetailList;
                DataTable table = (DataTable)grdMain.DataSource;
                if (table != null)
                {
                    foreach (DataRow row in dtbDataInput.Rows)
                    {
                        DataRow new_row = table.NewRow();
                        new_row["BARCODE"] = row["BARCODE"];
                        new_row["PRODUCTUNITID"] = row["PRODUCTUNITID"];
                        new_row["PRODUCTCODE"] = row["PRODUCTCODE"];
                        new_row["PRODUCTNAME"] = row["PRODUCTNAME"];
                        new_row["QUANTITYUNITNAME"] = row["QUANTITYUNITNAME"];
                        new_row["QUANTITY"] = row["QUANTITY"];
                        new_row["SALEPRICE"] = row["SALEPRICE"];
                        table.Rows.InsertAt(new_row, table.Rows.Count);
                    }
                    grdMain.DataSource = table;
                }
                else
                    grdMain.DataSource = dtbDataInput;
                grdMain.RefreshDataSource();
                gridCheckMarksSelection.SelectAll();
            }
            textVoucherID.Focus();

            return true;
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn làm mới dữ liệu trên lưới?", 1) == DialogResult.Yes)
            {
                gridCheckMarksSelection.ClearSelection();
                grdMain.DataSource = null;
                grdMain.RefreshDataSource();
            }
        }

        private void frmPrintBarCode_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ucReport.ReportID > 0)
                ClinicManagement.DUI.Properties.Settings.Default["ReportIDBarCode"] = ucReport.ReportID;
            if (!string.IsNullOrEmpty(textStoreName.Text.Trim()))
                ClinicManagement.DUI.Properties.Settings.Default["StoreNameBarCode"] = textStoreName.Text.Trim();
            ClinicManagement.DUI.Properties.Settings.Default.Save();
        }

        private void buttonSearchProduct_Click(object sender, EventArgs e)
        {
            var frm = new frmProductUnitSearch(false);
            frm.StoreID = Globals.Default.objLoginUser.DefaultStoreID;
            frm.OnProductUnitSelected += Frm_OnProductUnitSelected;
            frm.Show(this);
        }

        private void Frm_OnProductUnitSelected(
            BO.MD.ProductUnit productUnit,
            string productStoreId)
        {
            if (grdMain.DataSource == null)
            {
                SearchProduct("<-1>");
            }
            DataTable table = (DataTable)grdMain.DataSource;

            // 🔍 Kiểm tra PRODUCTUNITID đã tồn tại chưa
            DataRow[] existedRows = table.Select(
                $"PRODUCTUNITID = {productUnit.ProductUnitID}"
            );

            if (existedRows.Length > 0)
            {
                return;
            }

            DataRow new_row = table.NewRow();
            new_row["BARCODE"] = productUnit.BarCode;
            new_row["PRODUCTUNITID"] = productUnit.ProductUnitID;
            new_row["PRODUCTCODE"] = productUnit.ProductCode;
            new_row["PRODUCTNAME"] = productUnit.ProductName;
            new_row["QUANTITYUNITNAME"] = productUnit.QuantityUnitName;
            new_row["QUANTITY"] = 1;
            new_row["SALEPRICE"] = productUnit.SalePrice;
            table.Rows.InsertAt(new_row, table.Rows.Count);

            //gridCheckMarksSelection.selection.Add(new_row);
        }

        //private void buttonSavePrice_Click(object sender, EventArgs e)
        //{
        //    if (!buttonSavePrice.Enabled)
        //        return;

        //    if (gridCheckMarksSelection.SelectedCount == 0)
        //        return;
        //    if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn cập nhật giá bán sản phẩm?", 1) == DialogResult.No)
        //        return;
        //    buttonSavePrice.Enabled = false;
        //    try
        //    {
        //        splashScreen.ShowWaitForm();
        //        foreach (DataRowView f in gridCheckMarksSelection.selection)
        //        {
        //            DataRow row = ((DataRowView)f).Row;
        //            objResultMessage = new DA.MD.DA_ProductUnit().Update(
        //                Convert.ToInt32(row["PRODUCTUNITID"]), 
        //                -1,
        //                null,
        //                Convert.ToDecimal(row["SALEPRICE"]),
        //                -1,
        //                Globals.Default.objLoginUser.UserID);
        //        }
        //    }
        //    catch (Exception exc)
        //    {
        //        Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, "Lỗi cập nhật giá bán!", exc.Message);
        //    }
        //    finally
        //    { 
        //        splashScreen.CloseWaitForm();
        //    }
        //    buttonSavePrice.Enabled = true;
        //}
    }
}

