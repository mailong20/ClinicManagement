using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Library.AppCore.LoadControls;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraReports.UI;

namespace ClinicManagement.DUI.MD
{
    public partial class frmCostPriceListManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbSubGroup = null;
        private DataTable dtbCategory = null;
        private bool bolIsLoadForm = false;
        private bool bolIsAllowEdit = true;
        private Dictionary<string, string> dictColumn = new Dictionary<string, string>()
        {
            { "PRODUCTCODE", "Mã"},
            { "PRODUCTNAME", "Tên sản phẩm"},
            { "QUANTITYUNITNAME", "Đơn vị"},
            { "SALEPRICE", "Giá bán 1"},
            { "SALEPRICE2", "Giá bán 2"},
            { "SALEPRICE3", "Giá bán 3"},
            { "SALEPRICE4", "Giá bán 4"},
            { "SALEPRICE5", "Giá bán 5"},
            { "INPUTPRICE", "Giá nhập"},
            { "BARCODE", "Barcode"}
        };
        private string[] arrColumnName = { "PRODUCTCODE", "QUANTITYUNITNAME", "SALEPRICE", "SALEPRICE2", "SALEPRICE3", "SALEPRICE4", "SALEPRICE5", "INPUTPRICE", "BARCODE" };

        public frmCostPriceListManager()
        {
            InitializeComponent();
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
                            case "btnImportExcel":
                                btnImportExcel.Enabled = row.Active;
                                break;
                            case "btnEdit":
                                btnEdit.Enabled = bolIsAllowEdit = row.Active;
                                break;
                            case "btnExportExcel":
                                btnExportExcel.Enabled = row.Active;
                                break;
                            case "btnExportTemplate":
                                btnExportTemplate.Enabled = row.Active;
                                break;
                            case "mnuItemExportExcel":
                                mnuItemExportExcel.Enabled = row.Active;
                                break;
                            case "btnSavePrice":
                                btnSavePrice.Enabled = row.Active;
                                break;
                        }
                    }
                }
            }
        }

        private void frmPriceListManager_Load(object sender, EventArgs e)
        {
            InitControl();
        }

        private void InitControl()
        {
            colInputPrice.Visible = Globals.bolViewInputPrice;
            colInputPrice.OptionsColumn.ShowInCustomizationForm = Globals.bolViewInputPrice;
            colSalePrice.Visible = colSalePrice2.Visible = colSalePrice3.Visible = colSalePrice4.Visible = colSalePrice5.Visible = Globals.bolViewSalePrice;
            colSalePrice.OptionsColumn.ShowInCustomizationForm
                = colSalePrice2.OptionsColumn.ShowInCustomizationForm 
                = colSalePrice3.OptionsColumn.ShowInCustomizationForm 
                = colSalePrice4.OptionsColumn.ShowInCustomizationForm 
                = colSalePrice5.OptionsColumn.ShowInCustomizationForm
                = Globals.bolViewSalePrice;

            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(gridViewSubGroup);
            LoadDataCategory();
            ucStore.InitControl(false, true);
            ucStore.ValueChanged += UcStore_ValueChanged;
            textKeyword.Focus();
            bolIsLoadForm = true;
            grdViewData.OptionsBehavior.Editable = true;
            foreach (GridColumn col in grdViewData.Columns)
            {
                if (col.FieldName == "SALEPRICE"
                    | col.FieldName == "SALEPRICE2"
                    | col.FieldName == "SALEPRICE3"
                    | col.FieldName == "SALEPRICE4"
                    | col.FieldName == "SALEPRICE5"
                    | col.FieldName == "INPUTPRICE" 
                    | col.FieldName == "PRODUCTNAME")
                    col.OptionsColumn.AllowEdit = true;
                else
                    col.OptionsColumn.AllowEdit = false;
            }
            gridViewCategory_FocusedRowChanged(null, null);
        }

        private void UcStore_ValueChanged(object sender, EventArgs e)
        {
            LoadData(true);
        }

        private void LoadDataCategory()
        {
            dtbSubGroup = null;
            object[] objKeyword = new object[] {
                "@IsDeleted", chkIsDeleted.Checked,
                "@IsActive", -1,
                "@KeyWord", string.Empty
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_Category().SearchData(ref dtbCategory, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            grdCategory.DataSource = dtbCategory;
            grdCategory.Refresh();
            
        }

        private void LoadDataSubGroup()
        {
            DataRow row = (DataRow)gridViewCategory.GetDataRow(gridViewCategory.FocusedRowHandle);
            int intCateId = -1;
            if (row != null)
                intCateId = Convert.ToInt32(row["CATEGORYID"]);
            dtbSubGroup = null;
            object[] objKeyword = new object[] {
                "@IsDeleted", chkIsDeleted.Checked,
                "@IsActive", -1,
                "@CategoryId", intCateId,
                "@KeyWord", string.Empty
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_SubGroup().SearchData(ref dtbSubGroup, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            grdSubGroup.DataSource = dtbSubGroup;
            grdSubGroup.Refresh();
            gridViewSubGroup_FocusedRowChanged(null, null);
        }

        private void LoadData(bool bolIsSearchBySubGroup)
        {
            int intSubGroupID = -1;
            if (bolIsSearchBySubGroup && gridViewSubGroup.FocusedRowHandle >= 0)
            {
                DataRow row = (DataRow)gridViewSubGroup.GetDataRow(gridViewSubGroup.FocusedRowHandle);
                if (row != null)
                    intSubGroupID = Convert.ToInt32(row["SUBGROUPID"]);
            }

            string strSubGroupID = string.Empty;
            Int32[] selectedRowHandles = gridViewSubGroup.GetSelectedRows();
            for (int i = 0; i < selectedRowHandles.Length; i++)
            {
                strSubGroupID += "<" + ((DataRowView)gridViewSubGroup.GetRow(selectedRowHandles[i])).Row["SUBGROUPID"].ToString() + ">";
            }

            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@STOREID", ucStore.StoreID,
                "@IsDeleted", chkIsDeleted.Checked,
                "@IsActive", 1,
                "@SubGroupID", intSubGroupID,
                "@SubGroupIDList", strSubGroupID,
                "@Filter", radioFilter.SelectedIndex,
                "@Stock", spinStock.EditValue,
                "@KeyWord", Globals.BoDauTiengViet(textKeyword.Text.Trim()),
                "@TakeNumber", spinEditTop.EditValue
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_ProductStore().SearchDataPriceList(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin sản phẩm!");
                return;
            }
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
            btnEdit.Enabled = !chkIsDeleted.Checked & bolIsAllowEdit;

            colDeletedUser.Visible = chkIsDeleted.Checked;
            colDeletedDate.Visible = chkIsDeleted.Checked;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!btnSearch.Enabled)
                return;
            btnSearch.Enabled = false;
            LoadData(false);
            btnSearch.Enabled = true;
        }

        private void textKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSearch_Click(null, null);
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!btnEdit.Enabled)
                return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn sản phẩm để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            int intProductID = Convert.ToInt32(row["PRODUCTID"]);
            string strProductCode = row["PRODUCTCODE"].ToString();
            string strProductName = row["PRODUCTNAME"].ToString();
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (intProductID > 0)
            {
                FORMDIALOG.frmCostPriceList frm = new FORMDIALOG.frmCostPriceList();
                frm.intProductID = intProductID;
                frm.strProductName = strProductName;
                frm.strProductCode = strProductCode;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    //LoadData(true);
                    row["PRODUCTNAME"] = frm.objProduct.ProductName;
                    if(frm._lstProductUnit != null)
                    {
                        int unitId = Int32.Parse(row["PRODUCTUNITID"].ToString());
                        var unit = frm._lstProductUnit.Where(x => x.ProductUnitID == unitId).FirstOrDefault();
                        if (unit != null)
                        {
                            row["SALEPRICE"] = unit.SalePrice;
                            row["SALEPRICE2"] = unit.SalePrice2;
                            row["SALEPRICE3"] = unit.SalePrice3;
                            row["SALEPRICE4"] = unit.SalePrice4;
                            row["SALEPRICE5"] = unit.SalePrice5;
                            row["INPUTPRICE"] = unit.InputPrice;
                            row["QUANTITYUNITNAME"] = unit.QuantityUnitName;
                            row["QUANTITYUNITID"] = unit.QuantityUnitID;
                        }
                    }
                    
                }
                textKeyword.Focus();
            }
        }


        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_ProductList_" + string.Format("{0:yyMMdd}",DateTime.Now));
        }

        private void grdControlMain_DoubleClick(object sender, EventArgs e)
        {
            btnEdit_Click(null, null);
        }

        private void frmPriceListManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
                btnImportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.E)
                btnEdit_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.D)
                return;
            else if (e.Control && e.KeyCode == Keys.S)
                btnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
            {
                //Globals.PrintGrid(grdControlMain);
                var report = new reportCostProduct();
                report.DataSource = grdControlMain.DataSource;
                ReportPrintTool printTool = new ReportPrintTool(report);
                printTool.ShowPreviewDialog();
            }
            else if (e.Control && e.KeyCode == Keys.F)
            {
                textKeyword.Focus();
                textKeyword.SelectAll();
            }
        }


        private void frmPriceListManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer2.Stop();
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            LoadData(true);
        }

        private void gridViewSubGroup_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (bolIsLoadForm)
                timer1.Start();
        }


        private void mnuReloadDataSubGroup_Click(object sender, EventArgs e)
        {
            LoadDataSubGroup();
        }

        private void mnuItemExportExcel_Click(object sender, EventArgs e)
        {
            if (!mnuItemExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdSubGroup, "List_SubGroup_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            if (!btnImportExcel.Enabled)
                return;
            btnImportExcel.Enabled = false;

            OpenFileDialog fdlg = new OpenFileDialog();
            fdlg.Title = "Select Excel file";
            fdlg.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm";
            if (fdlg.ShowDialog() == DialogResult.OK)
            {
                string strfilename = fdlg.FileName;
                splashScreen.ShowWaitForm();
                DataTable dtbData = Import(strfilename);
                splashScreen.CloseWaitForm();
                if (dtbData != null)
                {
                    SYSFORM.frmValidateImportExcel frm = new SYSFORM.frmValidateImportExcel();
                    frm.ColumnName = dictColumn;
                    frm.dtbDataImport = dtbData;
                    frm.ApplyImportData += Frm_ApplyImportData; ;
                    frm.Show();
                }
                Application.DoEvents();
            }

            btnImportExcel.Enabled = true;
        }

        private bool Frm_ApplyImportData(DataTable dtbDataImport)
        {
            string json_data = ConvertDataTabletoString(dtbDataImport);
            objResultMessage = new ClinicManagement.DA.MD.DA_Product().UpdatePriceList(Globals.Default.objLoginUser.UserID, json_data);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Cập nhật bảng giá thành công!");
            LoadData(true);
            return true;
        }

        public string ConvertDataTabletoString(DataTable dt)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    if (arrColumnName.Contains(col.ColumnName))
                        row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return serializer.Serialize(rows);
        }

        public bool IsNumber(string pText)
        {
            Regex regex = new Regex(@"^[-+]?[0-9]*.?[0-9]+$");
            return regex.IsMatch(pText);
        }

        private DataTable Import(string strFileName)
        {
            //Create COM Objects. Create a COM object for everything that is referenced
            Excel.Application xlApp = new Excel.Application();
            Excel.Workbook xlWorkbook = xlApp.Workbooks.Open(strFileName);
            Excel._Worksheet xlWorksheet = xlWorkbook.Sheets[1];
            Excel.Range xlRange = xlWorksheet.UsedRange;

            int rowCount = xlRange.Rows.Count;
            int colCount = xlRange.Columns.Count;

            bool bolIsError = false;
            for (int j = 1; j <= colCount; j++)
            {
                if (xlRange.Cells[1, j] != null && xlRange.Cells[1, j].Value2 != null)
                {
                    string colvalue = xlRange.Cells[1, j].Value2.ToString();
                    if (j == 1 && colvalue.ToLower() != "mã")
                        bolIsError = true;
                    else if (j == 2 && colvalue.ToLower() != "tên sản phẩm")
                        bolIsError = true;
                    else if (j == 3 && colvalue.ToLower() != "đơn vị")
                        bolIsError = true;
                    else if (j == 4 && colvalue.ToLower() != "giá bán 1")
                        bolIsError = true;
                    else if (j == 5 && colvalue.ToLower() != "giá bán 2")
                        bolIsError = true;
                    else if (j == 6 && colvalue.ToLower() != "giá bán 3")
                        bolIsError = true;
                    else if (j == 7 && colvalue.ToLower() != "giá bán 4")
                        bolIsError = true;
                    else if (j == 8 && colvalue.ToLower() != "giá bán 5")
                        bolIsError = true;
                    else if (j == 9 && colvalue.ToLower() != "giá nhập")
                        bolIsError = true;
                    else if (j == 10 && colvalue.ToLower() != "barcode")
                        bolIsError = true;
                }
                else
                    bolIsError = true;
            }

            DataTable dt = null;
            if (!bolIsError)
            {
                dt = new DataTable();
                dt.Columns.Add("PRODUCTCODE", typeof(string));
                dt.Columns.Add("PRODUCTNAME", typeof(string));
                dt.Columns.Add("QUANTITYUNITNAME", typeof(string));
                dt.Columns.Add("BARCODE", typeof(string));
                dt.Columns.Add("SALEPRICE", typeof(string));
                dt.Columns.Add("SALEPRICE2", typeof(string));
                dt.Columns.Add("SALEPRICE3", typeof(string));
                dt.Columns.Add("SALEPRICE4", typeof(string));
                dt.Columns.Add("SALEPRICE5", typeof(string));
                dt.Columns.Add("INPUTPRICE", typeof(string));
                dt.Columns.Add("MESSAGE", typeof(string));
                dt.Columns.Add("STATUS", typeof(int));
                DataRow row;
                //iterate over the rows and columns and print to the console as it appears in the file
                //excel is not zero based!!
                for (int i = 2; i <= rowCount; i++)
                {
                    row = dt.NewRow();
                    row["STATUS"] = 1;
                    for (int j = 1; j <= colCount; j++)
                    {
                        if (xlRange.Cells[i, j] != null && xlRange.Cells[i, j].Value2 != null)
                        {
                            switch (j)
                            {
                                case 1:
                                    row["PRODUCTCODE"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 2:
                                    row["PRODUCTNAME"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 3:
                                    row["QUANTITYUNITNAME"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 4:
                                    row["SALEPRICE"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 5:
                                    row["SALEPRICE2"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 6:
                                    row["SALEPRICE3"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 7:
                                    row["SALEPRICE4"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 8:
                                    row["SALEPRICE5"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 9:
                                    row["INPUTPRICE"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 10:
                                    row["BARCODE"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                            }
                        }
                    }

                    // Validate row
                    List<string> message = new List<string>();
                    if (row["PRODUCTCODE"].ToString().Trim() == "")
                        message.Add("Mã sản phẩm trống");
                    if (row["QUANTITYUNITNAME"].ToString().Trim() == "")
                        message.Add("Đơn vị trống");
                    if (!string.IsNullOrEmpty(row["BARCODE"].ToString()) && row["BARCODE"].ToString().Trim().Length > 20)
                        message.Add("Mã vạch quá dài (20 ký tự)"); 
                    if (!IsNumber(row["SALEPRICE"].ToString()))
                        message.Add("Giá 1 không hợp lệ");
                    if (!IsNumber(row["SALEPRICE2"].ToString()))
                        message.Add("Giá 2 không hợp lệ");
                    if (!IsNumber(row["SALEPRICE3"].ToString()))
                        message.Add("Giá 3 không hợp lệ");
                    if (!IsNumber(row["SALEPRICE4"].ToString()))
                        message.Add("Giá 4 không hợp lệ");
                    if (!IsNumber(row["SALEPRICE5"].ToString()))
                        message.Add("Giá 5 không hợp lệ");
                    if (!IsNumber(row["INPUTPRICE"].ToString()))
                        message.Add("Giá nhập không hợp lệ");
                    string strMessage = String.Join(";", message);
                    if (!string.IsNullOrWhiteSpace(strMessage))
                    {
                        row["MESSAGE"] = strMessage;
                        row["STATUS"] = 0;
                    }
                    dt.Rows.InsertAt(row, i - 1);
                }
            }
            else { 
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "File excel không đúng định dạng!");
            }
            //cleanup
            GC.Collect();
            GC.WaitForPendingFinalizers();

            //rule of thumb for releasing com objects:
            //  never use two dots, all COM objects must be referenced and released individually
            //  ex: [somthing].[something].[something] is bad

            //release com objects to fully kill excel process from running in the background
            Marshal.ReleaseComObject(xlRange);
            Marshal.ReleaseComObject(xlWorksheet);

            //close and release
            xlWorkbook.Close();
            Marshal.ReleaseComObject(xlWorkbook);

            //quit and release
            xlApp.Quit();
            Marshal.ReleaseComObject(xlApp);

            return dt;
        }


        private void btnExportTemplate_Click(object sender, EventArgs e)
        {
            if (!btnExportTemplate.Enabled)
                return;
            btnExportTemplate.Enabled = false;
            string[] arrFieldName = { "PRODUCTCODE", "PRODUCTNAME", "QUANTITYUNITNAME", "BARCODE", "SALEPRICE", "SALEPRICE2", "SALEPRICE3", "SALEPRICE4", "SALEPRICE5", "INPUTPRICE", "RATIO" };
            // Hide column
            if (arrFieldName != null && arrFieldName.Length > 0)
            {
                for (int i = 0; i < grdViewData.Columns.Count; i++)
                {
                    if (!string.IsNullOrEmpty(grdViewData.Columns[i].FieldName) && !arrFieldName.Contains(grdViewData.Columns[i].FieldName))
                    {
                        grdViewData.Columns[i].OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.False;
                    }
                }
            }

            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain,
                "PriceList_" + string.Format("{0:yyMMddHHmm}", DateTime.Now)
                );

            for (int i = 0; i < grdViewData.Columns.Count; i++)
            {
                grdViewData.Columns[i].OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.Default;
            }
            btnExportTemplate.Enabled = true;
        }

        private void btnSavePrice_Click(object sender, EventArgs e)
        {
            if (!btnSavePrice.Enabled)
                return;

            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn cập nhật giá sản phẩm?", 1) == DialogResult.No)
                return;
            btnSavePrice.Enabled = false;
            try
            {
                splashScreen.ShowWaitForm();
                DataTable dtbData = (DataTable)grdControlMain.DataSource;
                if (dtbData != null)
                {
                    foreach (DataRow row in dtbData.Rows)
                    {
                        if (Convert.ToDecimal(row["SALEPRICE"]) != Convert.ToDecimal(row["SALEPRICE_OLD"])
                            || Convert.ToDecimal(row["INPUTPRICE"]) != Convert.ToDecimal(row["INPUTPRICE_OLD"])
                            || Convert.ToDecimal(row["SALEPRICE2"]) != Convert.ToDecimal(row["SALEPRICE2_OLD"])
                            || Convert.ToDecimal(row["SALEPRICE3"]) != Convert.ToDecimal(row["SALEPRICE3_OLD"])
                            || Convert.ToDecimal(row["SALEPRICE4"]) != Convert.ToDecimal(row["SALEPRICE4_OLD"])
                            || Convert.ToDecimal(row["SALEPRICE5"]) != Convert.ToDecimal(row["SALEPRICE5_OLD"])
                            || row["PRODUCTNAME"].ToString().Trim() != row["PRODUCTNAME_OLD"].ToString().Trim()
                            )
                        {
                            objResultMessage = new DA.MD.DA_ProductUnit().Update(
                                Convert.ToInt32(row["PRODUCTUNITID"]),
                                Convert.ToInt32(row["PRODUCTID"]),
                                row["PRODUCTNAME"].ToString().Trim(),
                                Convert.ToDecimal(row["SALEPRICE"]),
                                Convert.ToDecimal(row["SALEPRICE2"]),
                                Convert.ToDecimal(row["SALEPRICE3"]),
                                Convert.ToDecimal(row["SALEPRICE4"]),
                                Convert.ToDecimal(row["SALEPRICE5"]),
                                Convert.ToDecimal(row["INPUTPRICE"]),
                                Globals.Default.objLoginUser.UserID
                                );
                        }
                    }
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu thành công!");
                }
            }
            catch (Exception exc)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, "Lỗi cập nhật giá sản phẩm!", exc.Message);
            }
            finally
            {
                splashScreen.CloseWaitForm();
            }
            btnSavePrice.Enabled = true;
        }

        private void mnuDeletedProduct_Click(object sender, EventArgs e)
        {
            if (!mnuDeletedProduct.Enabled)
                return;
            if (gridViewSubGroup.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn sản phẩm để hủy!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;
            string strProductCode = row["PRODUCTCODE"].ToString();
            string strProductName = row["PRODUCTNAME"].ToString();
            if (DevExpress.XtraEditors.XtraMessageBox.Show(this, "Bạn muốn hủy sản phẩm [" + strProductCode.Trim() + "-" + strProductName + "]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                ClinicManagement.BO.MD.Product objProduct = new BO.MD.Product();
                objProduct.ProductID = Convert.ToInt32(row["PRODUCTID"]);
                objProduct.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Product().Delete(objProduct);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                grdViewData.DeleteRow(grdViewData.FocusedRowHandle);
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy sản phẩm thành công!");
                textKeyword.Focus();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();
            LoadDataSubGroup();
        }

        private void gridViewCategory_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (bolIsLoadForm)
                timer2.Start();
        }

        private void radioFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            spinStock.Enabled = radioFilter.SelectedIndex > 1;
        }

        private void gridViewSubGroup_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            if (bolIsLoadForm)
                timer1.Start();
        }
    }
}
