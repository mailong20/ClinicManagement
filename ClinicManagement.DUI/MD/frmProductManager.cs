using System.Data;
using System.Linq;
using System.Windows.Forms;
using Library.AppCore.LoadControls;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;

namespace ClinicManagement.DUI.MD
{
    public partial class frmProductManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbSubGroup = null;
        private DataTable dtbCategory = null;
        private bool bolIsLoadForm = false;
        private bool bolIsAllowEdit = false;
        private bool bolIsAllowDeleted = false;

        private enum ImportType
        {
            AddProduct,
            UpdatePrice
        }

        public frmProductManager()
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
                            case "btnAdd":
                                btnAdd.Enabled = row.Active;
                                break;
                            case "btnEdit":
                                btnEdit.Enabled = bolIsAllowEdit = row.Active;
                                break;
                            case "btnDeleted":
                                btnDeleted.Enabled = bolIsAllowDeleted = row.Active;
                                buttonRemove.Enabled = bolIsAllowDeleted = row.Active;
                                break;
                            case "btnExportExcel":
                                btnExportExcel.Enabled = row.Active;
                                break;
                            case "btnImportExcel":
                                buttonImportAddProduct.Enabled = row.Active;
                                buttonImportUpdatePrice.Enabled = row.Active;
                                break;
                            case "btnExportTemplate":
                                btnExportTemplate.Enabled = row.Active;
                                break;
                            case "mnuAddSubGroup":
                                mnuAddSubGroup.Enabled = row.Active;
                                break;
                            case "mnuEditSubGroup":
                                mnuEditSubGroup.Enabled = row.Active;
                                break;
                            case "mnuDeleteSubGroup":
                                mnuDeleteSubGroup.Enabled = row.Active;
                                break;
                            case "mnuItemExportExcel":
                                mnuItemExportExcel.Enabled = row.Active;
                                break;
                            case "mnuAddCategory":
                                mnuAddCategory.Enabled = row.Active;
                                break;
                            case "mnuEditCategory":
                                mnuEditCategory.Enabled = row.Active;
                                break;
                            case "mnuDeleteCategory":
                                mnuDeleteCategory.Enabled = row.Active;
                                break;
                        }
                    }
                }
            }
        }

        private void frmProductManager_Load(object sender, EventArgs e)
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(gridViewSubGroup);
            InitControl();
            LoadDataCategory();
            textKeyword.Focus();
            bolIsLoadForm = true;

            gridViewCategory_FocusedRowChanged(null, null);
        }

        private void InitControl()
        {
            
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

            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@IsDeleted", chkIsDeleted.Checked,
                "@IsActive", -1,
                "@SubGroupID", intSubGroupID,
                "@SubGroupIDList", string.Empty,
                "@KeyWord", Globals.BoDauTiengViet(textKeyword.Text.Trim()),
                "@TakeNumber", spinEditTop.EditValue
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_Product().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin sản phẩm!");
                return;
            }
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
            btnEdit.Enabled = !chkIsDeleted.Checked & bolIsAllowEdit;
            btnDeleted.Enabled = !chkIsDeleted.Checked & bolIsAllowDeleted;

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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!btnAdd.Enabled)
                return;

            int intSubGroupID = 0;
            if (gridViewSubGroup.FocusedRowHandle >= 0)
            {
                DataRow row = (DataRow)gridViewSubGroup.GetDataRow(gridViewSubGroup.FocusedRowHandle);
                if (row == null)
                    return;

                intSubGroupID = Convert.ToInt32(row["SUBGROUPID"]);
            }

            FORMDIALOG.frmProduct frm = new FORMDIALOG.frmProduct();
            frm.intSubGroupID = intSubGroupID;
            frm.ShowDialog();
            if (frm.bolIsReloadPage)
                LoadData(true);
            textKeyword.Focus();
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
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (intProductID > 0)
            {
                FORMDIALOG.frmProduct frm = new FORMDIALOG.frmProduct();
                frm.intProductID = intProductID;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    //LoadData(true);
                }
                textKeyword.Focus();
            }
        }

        private void btnDeleted_Click(object sender, EventArgs e)
        {
            if (!btnDeleted.Enabled)
                return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn sản phẩm để hủy!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;
            string strUserName = row["PRODUCTCODE"].ToString();
            if (MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy sản phẩm [" + strUserName + "]?", 2) == DialogResult.Yes)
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
                MessageBoxObject.MessagesInfo(this, "Hủy sản phẩm thành công!");
                grdViewData.DeleteRow(grdViewData.FocusedRowHandle);
                textKeyword.Focus();
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_Product_" + string.Format("{0:yyMMdd}",DateTime.Now));
        }

        private void grdControlMain_DoubleClick(object sender, EventArgs e)
        {
            btnEdit_Click(null, null);
        }

        private void frmProductManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
                btnAdd_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.E)
                btnEdit_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.D)
                btnDeleted_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.S)
                btnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                Globals.PrintGrid(grdControlMain);
            else if (e.Control && e.KeyCode == Keys.F)
            {
                textKeyword.Focus();
                textKeyword.SelectAll();
            }
        }


        private void frmProductManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer2.Stop();
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            LoadData(true);
        }

        #region NHÓM HÀNG

        private void gridViewSubGroup_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (bolIsLoadForm)
                timer1.Start();
        }

        private void mnuAddSubGroup_Click(object sender, EventArgs e)
        {
            if (!mnuAddSubGroup.Enabled)
                return;
            FORMDIALOG.frmSubGroup frm = new FORMDIALOG.frmSubGroup();
            frm.ShowDialog();
            if (frm.bolIsReloadPage)
                LoadDataSubGroup();
            textKeyword.Focus();
        }

        private void mnuEditSubGroup_Click(object sender, EventArgs e)
        {
            if (!mnuEditSubGroup.Enabled)
                return;
            if (gridViewSubGroup.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn nhóm hàng để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)gridViewSubGroup.GetDataRow(gridViewSubGroup.FocusedRowHandle);
            if (row == null)
                return;

            ClinicManagement.BO.MD.SubGroup objSubGroup = null;
            objResultMessage = new ClinicManagement.DA.MD.DA_SubGroup().LoadInfo(ref objSubGroup, Convert.ToInt32(row["SubGroupID"]));
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (objSubGroup != null)
            {
                FORMDIALOG.frmSubGroup frm = new FORMDIALOG.frmSubGroup();
                frm.objSubGroup = objSubGroup;
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadDataSubGroup();
                textKeyword.Focus();
            }
        }

        private void mnuDeleteSubGroup_Click(object sender, EventArgs e)
        {
            if (!mnuDeleteSubGroup.Enabled)
                return;
            if (gridViewSubGroup.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn nhóm hàng để hủy!");
                return;
            }
            DataRow row = (DataRow)gridViewSubGroup.GetDataRow(gridViewSubGroup.FocusedRowHandle);
            if (row == null)
                return;
            string strSubGroupCode = row["SUBGROUPCODE"].ToString();
            if (DevExpress.XtraEditors.XtraMessageBox.Show(this, "Bạn muốn hủy nhóm hàng [" + strSubGroupCode.Trim() + "]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                ClinicManagement.BO.MD.SubGroup objSubGroup = new BO.MD.SubGroup();
                objSubGroup.SubGroupID = Convert.ToInt32(row["SUBGROUPID"]);
                objSubGroup.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_SubGroup().Delete(objSubGroup);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                MessageBoxObject.MessagesInfo(this, "Hủy nhóm hàng thành công!");
                LoadDataSubGroup();
                textKeyword.Focus();
            }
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

        #endregion


        #region IMPORT EXCEL
        private Dictionary<string, string> dictColumn = new Dictionary<string, string>()
        {
            { "SUBGROUPCODE", "Mã Nhóm hàng"},
            { "PRODUCTCODE", "Mã hàng"},
            { "BARCODE", "Barcode"},
            { "PRODUCTNAME", "Tên sản phẩm"},
            { "DESCRIPTION", "Mô tả"},
            { "QUANTITYUNITNAME1", "Đơn vị 1"},
            { "SALEPRICE", "Giá bán 1"},
            { "SALEPRICE2", "Giá bán 2"},
            { "SALEPRICE3", "Giá bán 3"},
            { "SALEPRICE4", "Giá bán 4"},
            { "SALEPRICE5", "Giá bán 5"},
            { "INPUTPRICE", "Giá nhập"}
        };
        private string[] arrColumnName = {
            "SUBGROUPCODE", 
            "PRODUCTCODE",
            "BARCODE",
            "PRODUCTNAME",
            "DESCRIPTION", 
            "QUANTITYUNITNAME1",
            "SALEPRICE", 
            "SALEPRICE2", 
            "SALEPRICE3", 
            "SALEPRICE4", 
            "SALEPRICE5", 
            "INPUTPRICE"
        };

        private Dictionary<string, string> dictColPrice = new Dictionary<string, string>()
        {
            { "PRODUCTCODE", "Mã hàng"},
            { "BARCODE", "Barcode"},
            { "PRODUCTNAME", "Tên sản phẩm"},
            { "QUANTITYUNITNAME1", "Đơn vị 1"},
            { "SALEPRICE", "Giá bán 1"},
            { "SALEPRICE2", "Giá bán 2"},
            { "SALEPRICE3", "Giá bán 3"},
            { "SALEPRICE4", "Giá bán 4"},
            { "SALEPRICE5", "Giá bán 5"},
            { "INPUTPRICE", "Giá nhập"}
        };
        private string[] arrColPrice = {
            "PRODUCTCODE",
            "BARCODE",
            "PRODUCTNAME",
            "QUANTITYUNITNAME1",
            "SALEPRICE",
            "SALEPRICE2",
            "SALEPRICE3",
            "SALEPRICE4",
            "SALEPRICE5",
            "INPUTPRICE"
        };

        private DataTable CreatedProductTable()
        {
            DataTable dtProduct = new DataTable();
            dtProduct.Columns.Add("SUBGROUPCODE", typeof(String));
            dtProduct.Columns.Add("PRODUCTCODE", typeof(String));
            dtProduct.Columns.Add("BARCODE", typeof(String));
            dtProduct.Columns.Add("PRODUCTNAME", typeof(String));
            dtProduct.Columns.Add("DESCRIPTION", typeof(String));
            dtProduct.Columns.Add("QUANTITYUNITNAME1", typeof(String));
            dtProduct.Columns.Add("SALEPRICE", typeof(String));
            dtProduct.Columns.Add("SALEPRICE2", typeof(String));
            dtProduct.Columns.Add("SALEPRICE3", typeof(String));
            dtProduct.Columns.Add("SALEPRICE4", typeof(String));
            dtProduct.Columns.Add("SALEPRICE5", typeof(String));
            dtProduct.Columns.Add("INPUTPRICE", typeof(String));
            dtProduct.Columns.Add("MESSAGE", typeof(String));
            dtProduct.Columns.Add("STATUS", typeof(int));
            return dtProduct;
        }

        private DataTable CreatedPriceTable()
        {
            DataTable dtProduct = new DataTable();
            dtProduct.Columns.Add("PRODUCTCODE", typeof(String));
            dtProduct.Columns.Add("BARCODE", typeof(String));
            dtProduct.Columns.Add("PRODUCTNAME", typeof(String));
            dtProduct.Columns.Add("QUANTITYUNITNAME1", typeof(String));
            dtProduct.Columns.Add("SALEPRICE", typeof(String));
            dtProduct.Columns.Add("SALEPRICE2", typeof(String));
            dtProduct.Columns.Add("SALEPRICE3", typeof(String));
            dtProduct.Columns.Add("SALEPRICE4", typeof(String));
            dtProduct.Columns.Add("SALEPRICE5", typeof(String));
            dtProduct.Columns.Add("INPUTPRICE", typeof(String));
            dtProduct.Columns.Add("MESSAGE", typeof(String));
            dtProduct.Columns.Add("STATUS", typeof(int));
            return dtProduct;
        }

        private void ImportExcel(ImportType importType)
        {
            OpenFileDialog fdlg = new OpenFileDialog
            {
                Title = "Select Excel file",
                Filter = "Excel Files|*.xls;*.xlsx;*.xlsm"
            };

            if (fdlg.ShowDialog() != DialogResult.OK)
                return;

            splashScreenManager1.ShowWaitForm();
            DataTable dtbData = Import(importType, fdlg.FileName);
            splashScreenManager1.CloseWaitForm();

            if (dtbData == null || dtbData.Rows.Count == 0)
                return;

            SYSFORM.frmValidateImportExcel frm = new SYSFORM.frmValidateImportExcel();

            switch (importType)
            {
                case ImportType.AddProduct:
                    frm.ColumnName = dictColumn;
                    frm.ApplyImportData += Frm_ApplyImportAddProduct;
                    break;

                case ImportType.UpdatePrice:
                    frm.ColumnName = dictColPrice;
                    frm.ApplyImportData += Frm_ApplyImportUpdatePrice;
                    break;
            }

            frm.dtbDataImport = dtbData;
            frm.Show();
        }

        private void buttonImportAddProduct_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!buttonImportAddProduct.Enabled)
                return;

            buttonImportAddProduct.Enabled = false;
            ImportExcel(ImportType.AddProduct);
            buttonImportAddProduct.Enabled = true;
        }

        private void buttonImportUpdatePrice_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!buttonImportUpdatePrice.Enabled)
                return;

            buttonImportUpdatePrice.Enabled = false;
            ImportExcel(ImportType.UpdatePrice);
            buttonImportUpdatePrice.Enabled = true;
        }

  
        private bool Frm_ApplyImportAddProduct(DataTable dtbDataImport)
        {
            string jsonData = ConvertDataTabletoString(dtbDataImport);

            objResultMessage = new ClinicManagement.DA.MD.DA_Product()
                .ImportProduct(Globals.Default.objLoginUser.UserID, jsonData);

            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage
                    .Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }

            MessageBoxObject.MessagesInfo(this, "Import sản phẩm thành công!");
            LoadData(true);
            return true;
        }

        private bool Frm_ApplyImportUpdatePrice(DataTable dtbDataImport)
        {
            string jsonData = ConvertDataTabletoString(dtbDataImport);

            objResultMessage = new ClinicManagement.DA.MD.DA_Product()
                .UpdatePriceList(Globals.Default.objLoginUser.UserID, jsonData);

            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage
                    .Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }

            MessageBoxObject.MessagesInfo(this, "Cập nhật giá sản phẩm thành công!");
            LoadData(true);
            return true;
        }

        public string ConvertDataTabletoString(DataTable dt)
        {
            var jsonSerializer = Newtonsoft.Json.JsonSerializer.Create();

            using (var sw = new StringWriter(new System.Text.StringBuilder(),
                                             System.Globalization.CultureInfo.InvariantCulture))
            {
                using (var writer = new Newtonsoft.Json.JsonTextWriter(sw)
                {
                    Formatting = Newtonsoft.Json.Formatting.None
                })
                {
                    jsonSerializer.Serialize(writer, dt);
                }

                return sw.ToString();
            }
        }

        public bool IsNumber(string pText)
        {
            if (string.IsNullOrWhiteSpace(pText) || pText.Trim() == "")
                return true;
            Regex regex = new Regex(@"^[-+]?[0-9]*.?[0-9]+$");
            return regex.IsMatch(pText);
        }

        private string[] GetColumnMapping(ImportType importType)
        {
            return importType == ImportType.AddProduct
                ? arrColumnName
                : arrColPrice;
        }

        private DataTable Import(ImportType importType, string strFileName)
        {
            Excel.Application xlApp = null;
            Excel.Workbook xlWorkbook = null;
            Excel._Worksheet xlWorksheet = null;
            Excel.Range xlRange = null;

            try
            {
                xlApp = new Excel.Application();
                xlWorkbook = xlApp.Workbooks.Open(strFileName);
                xlWorksheet = xlWorkbook.Sheets[1];
                xlRange = xlWorksheet.UsedRange;

                object[,] data = xlRange.Value2;
                if (data == null)
                    throw new Exception("File không đúng định dạng");

                int rowCount = data.GetLength(0);
                int colCount = data.GetLength(1);

                string[] arrColumns = GetColumnMapping(importType);

                // ❌ Sai số cột
                if (colCount < arrColumns.Length)
                    throw new Exception("File không đúng định dạng");

                DataTable dt =
                    importType == ImportType.AddProduct
                        ? CreatedProductTable()
                        : CreatedPriceTable();

                for (int i = 2; i <= rowCount; i++)
                {
                    DataRow row = dt.NewRow();
                    row["STATUS"] = 1;

                    for (int j = 0; j < arrColumns.Length; j++)
                    {
                        var cell = data[i, j + 1];
                        if (cell != null)
                            row[arrColumns[j]] = cell.ToString();
                    }

                    dt.Rows.Add(row);
                }

                return dt;
            }
            catch
            {
                // ❗ BẮT BUỘC raise lỗi rõ ràng
                throw new Exception("File không đúng định dạng");
            }
            finally
            {
                if (xlWorkbook != null) xlWorkbook.Close(false);
                if (xlApp != null) xlApp.Quit();

                if (xlRange != null) Marshal.ReleaseComObject(xlRange);
                if (xlWorksheet != null) Marshal.ReleaseComObject(xlWorksheet);
                if (xlWorkbook != null) Marshal.ReleaseComObject(xlWorkbook);
                if (xlApp != null) Marshal.ReleaseComObject(xlApp);
            }
        }


        #endregion

        private void btnExportTemplate_Click(object sender, EventArgs e)
        {
            if (!btnExportTemplate.Enabled)
                return;
            btnExportTemplate.Enabled = false;
            string[] arrFieldName = { "PRODUCTCODE", "PRODUCTNAME", "QUANTITYUNITNAME", "BARCODE", "SALEPRICE", "INPUTPRICE", "RATIO", "COLORNAME", "COLORNAME" };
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
                "Template_ImportProduct_" + string.Format("{0:yyMMddHHmm}", DateTime.Now)
                );

            for (int i = 0; i < grdViewData.Columns.Count; i++)
            {
                grdViewData.Columns[i].OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.Default;
            }
            btnExportTemplate.Enabled = true;
        }

        #region NGÀNH HÀNG
        private void mnuAddCategory_Click(object sender, EventArgs e)
        {
            if (!mnuAddCategory.Enabled)
                return;
            FORMDIALOG.frmCategory frm = new FORMDIALOG.frmCategory();
            frm.ShowDialog();
            if (frm.bolIsReloadPage)
                LoadDataCategory();
            textKeyword.Focus();
        }

        private void mnuEditCategory_Click(object sender, EventArgs e)
        {
            if (!mnuEditCategory.Enabled)
                return;
            if (gridViewCategory.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn ngành hàng để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)gridViewCategory.GetDataRow(gridViewCategory.FocusedRowHandle);
            if (row == null)
                return;

            ClinicManagement.BO.MD.Category objCategory = null;
            objResultMessage = new ClinicManagement.DA.MD.DA_Category().LoadInfo(ref objCategory, Convert.ToInt32(row["CATEGORYID"]));
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (objCategory != null)
            {
                FORMDIALOG.frmCategory frm = new FORMDIALOG.frmCategory();
                frm.objCategory = objCategory;
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadDataCategory();
                textKeyword.Focus();
            }
        }

        private void mnuDeleteCategory_Click(object sender, EventArgs e)
        {
            if (!mnuDeleteCategory.Enabled)
                return;
            if (gridViewCategory.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn ngành hàng để hủy!");
                return;
            }
            DataRow row = (DataRow)gridViewCategory.GetDataRow(gridViewCategory.FocusedRowHandle);
            if (row == null)
                return;
            string strCategoryCode = row["CATEGORYCODE"].ToString();
            if (DevExpress.XtraEditors.XtraMessageBox.Show(this, "Bạn muốn hủy ngành hàng [" + strCategoryCode.Trim() + "]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                ClinicManagement.BO.MD.Category objCategory = new BO.MD.Category();
                objCategory.CategoryID = Convert.ToInt32(row["CATEGORYID"]);
                objCategory.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Category().Delete(objCategory);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                MessageBoxObject.MessagesInfo(this, "Hủy ngành hàng thành công!");
                LoadDataCategory();
                textKeyword.Focus();
            }
        }

        private void mnuReloadDataCate_Click(object sender, EventArgs e)
        {
            if (!mnuReloadDataCate.Enabled)
                return;
            LoadDataCategory();
        }

        private void mnuExportCategory_Click(object sender, EventArgs e)
        {
            if (!mnuExportCategory.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdCategory, "List_Category_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }
        
        private void gridViewCategory_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (bolIsLoadForm)
                timer2.Start();
        }
        #endregion

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();
            LoadDataSubGroup();
        }

        private void mnuSave_Click(object sender, EventArgs e)
        {
            //if (!mnuSave.Enabled)
            //    return;

            //if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn lưu thay đổi tên sản phẩm?", 1) == DialogResult.No)
            //    return;
            //mnuSave.Enabled = false;
            //try
            //{
            //    splashScreenManager1.ShowWaitForm();
            //    DataTable dtbData = (DataTable)grdControlMain.DataSource;
            //    if (dtbData != null)
            //    {
            //        foreach (DataRow row in dtbData.Rows)
            //        {
            //            if (row["PRODUCTNAME"].ToString().Trim() != row["PRODUCTNAME_OLD"].ToString().Trim()
            //                )
            //            {
            //                objResultMessage = new DA.MD.DA_Product().Update(
            //                    Convert.ToInt32(row["PRODUCTID"]),
            //                    row["PRODUCTNAME"].ToString().Trim(),
            //                    Globals.Default.objLoginUser.UserID
            //                    );
            //            }
            //        }
            //        Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu thay đổi thành công!");
            //    }
            //}
            //catch (Exception exc)
            //{
            //    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, "Lỗi cập nhật sản phẩm!", exc.Message);
            //}
            //finally
            //{
            //    splashScreenManager1.CloseWaitForm();
            //}
            //mnuSave.Enabled = true;
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (!btnDeleted.Enabled)
                return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn sản phẩm để xóa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;
            string strProductCode = row["PRODUCTCODE"].ToString();
            if (MessageBoxObject.MessagesQuestion(this, "Bạn muốn xóa sản phẩm [" + strProductCode + "]?", 2) == DialogResult.Yes)
            {
                ClinicManagement.BO.MD.Product objProduct = new BO.MD.Product();
                objProduct.ProductID = Convert.ToInt32(row["PRODUCTID"]);
                objProduct.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Product().Remove(objProduct);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                MessageBoxObject.MessagesInfo(this, "Xóa sản phẩm thành công!");
                grdViewData.DeleteRow(grdViewData.FocusedRowHandle);
                textKeyword.Focus();
            }
        }
    }
}
