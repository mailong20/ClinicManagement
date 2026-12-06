using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;
using DevExpress.XtraBars;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmPriceList : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.PriceList objPriceList = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        //private DataTable dtbData = null;
        private DataTable dtbProductUnit = null;
        private string[] arrColumnName_DB = { "PRODUCTUNITID", "SALEPRICE"};
        private string[] arrColumnName_Import = { "PRODUCTUNITID", "SALEPRICE" };

        private Dictionary<string, string> dictColumn = new Dictionary<string, string>()
        {
            { "PRODUCTCODE", "Mã"},
            { "PRODUCTNAME", "Tên sản phẩm"},
            { "QUANTITYUNITNAME", "Đơn vị"},
            { "OLDPRICE", "Giá gốc"},
            { "SALEPRICE", "Giá bán"},
            { "BARCODE", "Barcode"}
        };

        public frmPriceList()
        {
            InitializeComponent();
        }

        private void frmPriceList_Load(object sender, EventArgs e)
        {
            InitControl();
            if (objPriceList != null)
            {
                bolIsUpdated = true;
                textPriceListID.Text = objPriceList.PriceListID.ToString();
                textPriceListName.Text = objPriceList.PriceListName;
                chkIsActive.Checked = objPriceList.IsActive;
                dateFromDate.EditValue = objPriceList.FromDate;
                dateToDate.EditValue = objPriceList.ToDate;
                customerGroupControl1.CustomerGroupIDList = objPriceList.CustomerGroupIDList;
                radioUpDown.SelectedIndex = objPriceList.IsDecreased ? 1 : 0;
                radioType.SelectedIndex = objPriceList.IsDiscountPercent ? 0 : 1;
                if (objPriceList.IsDiscountPercent)
                    vndDiscountPercent.EditValue = objPriceList.Discount;
                else
                    vndDiscountAmount.EditValue = objPriceList.Discount;
                linkLoadAllProduct_Click(null, null);
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private void InitControl()
        {
            this.Top = 0;
            this.Height = Screen.PrimaryScreen.WorkingArea.Height;
            dateFromDate.EditValue = DateTime.Now.Date;
            dateToDate.EditValue = DateTime.Now.AddMonths(3).Date.AddDays(1).AddSeconds(-1);
            customerGroupControl1.InitControl(true);
            comboRound.SelectedIndex = 0;
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);

            object[] objKeyword = new object[] {
                "@ISDELETED", false,
                "@ISACTIVE", true,
                "@PRODUCTID", -1,
                "@QUANTITYUNITID", -1,
                "@KEYWORD", ""
            };

            objResultMessage = new ClinicManagement.DA.MD.DA_ProductUnit().SearchData(ref dtbProductUnit, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbProductUnit == null)
                btnUpdate.Enabled = false;
        }

        private bool ValidData()
        {

            if (string.IsNullOrWhiteSpace(textPriceListName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên bảng giá!");
                textPriceListName.Focus();
                return false;
            }

            if (dateFromDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn ngày bắt đầu!");
                dateFromDate.Focus();
                return false;
            }

            if (dateToDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn ngày kết thúc!");
                dateToDate.Focus();
                return false;
            }
            if (Convert.ToDateTime(dateToDate.EditValue).Date < Convert.ToDateTime(dateFromDate.EditValue).Date)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Ngày kết thúc không được nhỏ hơn ngày bắt đầu!");
                dateToDate.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(customerGroupControl1.CustomerGroupIDList))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn nhóm khách hàng!");
                customerGroupControl1.Focus();
                return false;
            }

            return true;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;
            if (!ValidData())
                return;
            if (!bolIsUpdated)
                objPriceList = new BO.MD.PriceList();
            else
                objPriceList.PriceListID = Convert.ToInt32(textPriceListID.Text);
            objPriceList.PriceListName = textPriceListName.Text.Trim();
            objPriceList.IsActive = chkIsActive.Checked;
            objPriceList.CustomerGroupIDList = customerGroupControl1.CustomerGroupIDList;
            objPriceList.FromDate = Convert.ToDateTime(dateFromDate.EditValue);
            objPriceList.ToDate = Convert.ToDateTime(dateToDate.EditValue);
            objPriceList.IsDecreased = radioUpDown.SelectedIndex == 1;
            objPriceList.IsDiscountPercent = radioType.SelectedIndex == 0;
            if (radioType.SelectedIndex == 0)
                objPriceList.Discount = Convert.ToDecimal(vndDiscountPercent.EditValue);
            else
                objPriceList.Discount = Convert.ToDecimal(vndDiscountAmount.EditValue);

            DataTable dtbData = grdControlMain.DataSource as DataTable;
            if (dtbData != null && dtbData.Rows.Count > 0)
            {
                string jsonData = ConvertDataTabletoString(dtbData, arrColumnName_DB);
                objPriceList.JsonData = jsonData;
            }
            else
                objPriceList.JsonData = string.Empty;
            if (bolIsUpdated)
            {
                objPriceList.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_PriceList().Update(objPriceList);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objPriceList.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_PriceList().Insert(objPriceList);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu bảng giá thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textPriceListName.Focus();
                textPriceListName.SelectAll();
            }
        }

        private void frmPriceList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.D)
                mnuItemDeleteDetail_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.N)
                mnuItemInsertDetail_Click(null, null);
        }

        private void radioType_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelDiscountUnit.Text = radioType.SelectedIndex == 0 ? "%" : "vnđ";
            vndDiscountPercent.Visible = radioType.SelectedIndex == 0;
            vndDiscountAmount.Visible = radioType.SelectedIndex == 1;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            btnApply.Enabled = false;

            try
            {
                DataTable dtbData = grdControlMain.DataSource as DataTable;
                if (dtbData != null)
                {
                    int intRound = comboRound.SelectedIndex;

                    switch (comboRound.SelectedIndex)
                    {
                        case 0:
                            intRound = 1;
                            break;
                        case 1:
                            intRound = 10;
                            break;
                        case 2:
                            intRound = 100;
                            break;
                        case 3:
                            intRound = 1000;
                            break;
                    }

                    if (radioType.SelectedIndex == 0) // percent
                    {
                        decimal decDiscount = Convert.ToDecimal(vndDiscountPercent.EditValue) * (radioUpDown.SelectedIndex == 0 ? 1 : -1);
                        foreach (DataRow row in dtbData.Rows)
                        {
                            decimal decOldPrice = Convert.ToDecimal(row["OLDPRICE"]);
                            decimal decNewprice = decOldPrice * (100 + decDiscount) / 100;
                            row["SALEPRICE"] = Math.Ceiling(decNewprice / intRound) * intRound;
                        }
                    }
                    else {
                        decimal decDiscount = Convert.ToDecimal(vndDiscountAmount.EditValue) * (radioUpDown.SelectedIndex == 0 ? 1 : -1);
                        foreach (DataRow row in dtbData.Rows)
                        {
                            decimal decOldPrice = Convert.ToDecimal(row["OLDPRICE"]);
                            int intRatio = Convert.ToInt32(row["RATIO"]);
                            row["SALEPRICE"] = Math.Ceiling((decOldPrice + (decDiscount * intRatio)) / intRound) * intRound;
                            if (Convert.ToDecimal(row["SALEPRICE"]) < 0)
                                row["SALEPRICE"] = 0;
                        }
                    }
                }
            }
            finally {
                btnApply.Enabled = true;
            }
        }

        private void linkLoadAllProduct_Click(object sender, EventArgs e)
        {
            object[] objKeyword = new object[] {
                "@PriceListID", bolIsUpdated ? objPriceList.PriceListID : -1
            };
            DataTable dtbData = null;
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "MD_PRODUCT_UNIT_SRH_PRICE", objKeyword);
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
        }

        private void vndQuantity_GotFocus(object sender, System.EventArgs e)
        {
            this.BeginInvoke(new Action(() => ((TextEdit)sender).SelectAll()));
        }

        private void barManager1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BarSubItem subMenu = e.Item as BarSubItem;
            if (subMenu != null) 
                return;
            switch (e.Item.Caption)
            {
                case "Import excel":
                    ImportExcel();
                    break;
                case "Làm mới":
                    if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn xóa dữ liệu trên lưới?", 2) == DialogResult.Yes)
                    {
                        grdControlMain.DataSource = null;
                        grdControlMain.RefreshDataSource();
                    }
                    break;
            }
            
        }

        #region IMPORT EXCEL
        private void ImportExcel()
        {
            OpenFileDialog fdlg = new OpenFileDialog();
            fdlg.Title = "Select Excel file";
            fdlg.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm";
            if (fdlg.ShowDialog() == DialogResult.OK)
            {
                string strfilename = fdlg.FileName;
                splashWaiting.ShowWaitForm();
                DataTable dtbData = Import(strfilename);
                splashWaiting.CloseWaitForm();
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

            //btnImportExcel.Enabled = true;
        }
        private bool Frm_ApplyImportData(DataTable dtbDataImport)
        {
            DataTable dtCloned = dtbDataImport.Clone();
            dtCloned.Columns["OLDPRICE"].DataType = typeof(Decimal);
            dtCloned.Columns["SALEPRICE"].DataType = typeof(Decimal);
            foreach (DataRow row in dtbDataImport.Rows)
            {
                dtCloned.ImportRow(row);
            }

            grdControlMain.DataSource = dtCloned;
            grdControlMain.RefreshDataSource();
            return true;
        }

        public string ConvertDataTabletoString(DataTable dt, string[] arrColumnName)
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
                    else if (j == 4 && colvalue.ToLower() != "giá gốc")
                        bolIsError = true;
                    else if (j == 5 && colvalue.ToLower() != "giá bán")
                        bolIsError = true;
                    else if (j == 6 && colvalue.ToLower() != "barcode")
                        bolIsError = true;
                }
                else
                    bolIsError = true;
            }

            DataTable dt = null;
            if (!bolIsError)
            {
                dt = new DataTable();
                dt.Columns.Add("PRODUCTID", typeof(Int32));
                dt.Columns.Add("PRODUCTUNITID", typeof(Int32));
                dt.Columns.Add("PRODUCTCODE", typeof(string));
                dt.Columns.Add("PRODUCTNAME", typeof(string));
                dt.Columns.Add("QUANTITYUNITNAME", typeof(string));
                dt.Columns.Add("OLDPRICE", typeof(string));
                dt.Columns.Add("SALEPRICE", typeof(string));
                dt.Columns.Add("BARCODE", typeof(string));
                dt.Columns.Add("RATIO", typeof(Int32));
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
                                    row["OLDPRICE"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 5:
                                    row["SALEPRICE"] = xlRange.Cells[i, j].Value2.ToString();
                                    break;
                                case 6:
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
                    if (!IsNumber(row["OLDPRICE"].ToString()))
                        message.Add("Giá gốc không hợp lệ");
                    if (!IsNumber(row["SALEPRICE"].ToString()))
                        message.Add("Giá bán không hợp lệ");
                    if (!string.IsNullOrEmpty(row["PRODUCTCODE"].ToString()) && !string.IsNullOrEmpty(row["QUANTITYUNITNAME"].ToString()))
                    {
                        DataRow[] find_row = dtbProductUnit.Select(
                          string.Format("PRODUCTCODE = '{0}' AND QUANTITYUNITNAME = '{1}'",
                          row["PRODUCTCODE"].ToString().Trim(), row["QUANTITYUNITNAME"].ToString().Trim()));
                        if (find_row.Length == 0)
                            message.Add("Sản phẩm không tồn tại");
                        else
                        {
                            row["PRODUCTID"] = find_row[0]["PRODUCTID"];
                            row["PRODUCTUNITID"] = find_row[0]["PRODUCTUNITID"];
                            row["RATIO"] = find_row[0]["RATIO"];
                        }
                    }
                    string strMessage = String.Join(";", message);
                    if (!string.IsNullOrWhiteSpace(strMessage))
                    {
                        row["MESSAGE"] = strMessage;
                        row["STATUS"] = 0;
                    }
                    dt.Rows.InsertAt(row, i - 1);
                }
            }
            else
            {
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
        #endregion

        private void mnuItemDeleteDetail_Click(object sender, EventArgs e)
        {
            if (!mnuItemDeleteDetail.Enabled)
                return;

            if (grdViewData.SelectedRowsCount <= 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn sản phẩm để xóa!");
                return;
            }
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn xóa sản phẩm đang chọn?", 2) == DialogResult.Yes)
            {
                DataTable dtbData = grdControlMain.DataSource as DataTable;
                foreach (int idx_row in grdViewData.GetSelectedRows())
                {
                    DataRow row = grdViewData.GetDataRow(idx_row);
                    if (row == null)
                        continue;
                    dtbData.Rows.Remove(row);
                }
                grdControlMain.RefreshDataSource();
            }
            
        }

        private void mnuItemInsertDetail_Click(object sender, EventArgs e)
        {
            ClinicManagement.DUI.SEARCH.frmProductUnitSearch frm = new SEARCH.frmProductUnitSearch();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.ProductUnit != null)
                {
                    DataTable dtbData = grdControlMain.DataSource as DataTable;
                    if (dtbData != null)
                    {
                        DataRow[] rows = dtbData.Select("PRODUCTUNITID = " + frm.ProductUnit.ProductUnitID);
                        if (rows.Length == 0)
                        {
                            DataRow row = dtbData.NewRow();
                            row["PRODUCTUNITID"] = frm.ProductUnit.ProductUnitID;
                            row["PRODUCTID"] = frm.ProductUnit.ProductID;
                            row["QUANTITYUNITNAME"] = frm.ProductUnit.QuantityUnitName;
                            row["OLDPRICE"] = frm.ProductUnit.SalePrice;
                            row["SALEPRICE"] = 0;
                            row["BARCODE"] = frm.ProductUnit.BarCode;
                            row["PRODUCTCODE"] = frm.ProductUnit.ProductCode;
                            row["PRODUCTNAME"] = frm.ProductUnit.ProductName;
                            row["SUBGROUPNAME"] = frm.ProductUnit.SubGroupName;

                            int intRound = comboRound.SelectedIndex;

                            switch (comboRound.SelectedIndex)
                            {
                                case 0:
                                    intRound = 1;
                                    break;
                                case 1:
                                    intRound = 10;
                                    break;
                                case 2:
                                    intRound = 100;
                                    break;
                                case 3:
                                    intRound = 1000;
                                    break;
                            }

                            decimal decOldPrice = frm.ProductUnit.SalePrice;
                            if (radioType.SelectedIndex == 0) // percent
                            {
                                decimal decDiscount = Convert.ToDecimal(vndDiscountPercent.EditValue) * (radioUpDown.SelectedIndex == 0 ? 1 : -1);
                                decimal decNewprice = decOldPrice * (100 + decDiscount) / 100;
                                row["SALEPRICE"] = Math.Ceiling(decNewprice / intRound) * intRound;
                            }
                            else
                            {
                                decimal decDiscount = Convert.ToDecimal(vndDiscountAmount.EditValue) * (radioUpDown.SelectedIndex == 0 ? 1 : -1);
                                row["SALEPRICE"] = Math.Ceiling((decOldPrice + (decDiscount * frm.ProductUnit.Ratio)) / intRound) * intRound;
                                if (Convert.ToDecimal(row["SALEPRICE"]) < 0)
                                    row["SALEPRICE"] = 0;
                            }
                            dtbData.Rows.InsertAt(row, dtbData.Rows.Count);
                            grdControlMain.RefreshDataSource();
                        }
                    }
                }
            }
        }
    }
}



