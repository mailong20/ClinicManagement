using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;
using Library.AppCore.LoadControls;
using System.IO;

namespace ClinicManagement.DUI.MD
{
    public partial class frmCustomerManager : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbCustomerGroup = null;
        private bool bolIsLoadForm = false;
        private bool bolIsAllowEdit = false;
        private bool bolIsAllowDeleted = false;

        public frmCustomerManager()
        {
            InitializeComponent();
        }

        
        private void frmCustomerManager_Load(object sender, EventArgs e)
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            LoadDataCustomerGroup();
            textKeyword.Focus();
            bolIsLoadForm = true;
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
                                break;
                            case "btnExportExcel":
                                btnExportExcel.Enabled = row.Active;
                                break;
                            case "btnImportExcel":
                                btnImportExcel.Enabled = row.Active;
                                break;
                            case "mnuAddCustomerGroup":
                                mnuAddCustomerGroup.Enabled = row.Active;
                                break;
                            case "mnuEditCustomerGroup":
                                mnuEditCustomerGroup.Enabled = row.Active;
                                break;
                            case "mnuDeleteCustomerGroup":
                                mnuDeleteCustomerGroup.Enabled = row.Active;
                                break;
                            case "mnuItemExportExcel":
                                mnuItemExportExcel.Enabled = row.Active;
                                break;
                            case "mnuItemSetupPriceLevel":
                                mnuItemSetupPriceLevel.Enabled = row.Active;
                                break;
                        }
                    }
                }
            }
        }

        private void LoadDataCustomerGroup()
        {
            dtbCustomerGroup = null;
            object[] objKeyword = new object[] {
                "@IsDeleted", chkIsDeleted.Checked,
                "@IsActive", -1,
                "@KeyWord", string.Empty
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_CustomerGroup().SearchData(ref dtbCustomerGroup, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            grdCustomerGroup.DataSource = dtbCustomerGroup;
            grdCustomerGroup.Refresh();
        }

        private void LoadData(bool bolIsSearchByGroup)
        {
            int intCustomerGroupID = -1;
            if (bolIsSearchByGroup && gridViewCustomerGroup.FocusedRowHandle >= 0)
            {
                DataRow row = (DataRow)gridViewCustomerGroup.GetDataRow(gridViewCustomerGroup.FocusedRowHandle);
                if (row != null)
                    intCustomerGroupID = Convert.ToInt32(row["CUSTOMERGROUPID"]);
            }

            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@IsDeleted", chkIsDeleted.Checked,
                "@IsActive", -1,
                "@CustomerGroupID", intCustomerGroupID,
                "@CustomerGroupIDList", string.Empty,
                "@KeyWord", Globals.BoDauTiengViet(textKeyword.Text.Trim()),
                "@TakeNumber", spinEditTop.EditValue
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_Customer().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin khách hàng!");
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
            int intCustomerGroupID = 0;
            if (gridViewCustomerGroup.FocusedRowHandle >= 0)
            {
                DataRow row = (DataRow)gridViewCustomerGroup.GetDataRow(gridViewCustomerGroup.FocusedRowHandle);
                if (row == null)
                    return;

                intCustomerGroupID = Convert.ToInt32(row["CUSTOMERGROUPID"]);
            }
            

            FORMDIALOG.frmCustomer frm = new FORMDIALOG.frmCustomer();
            frm.intCustomerGroupID = intCustomerGroupID;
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
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn khách hàng để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            ClinicManagement.BO.MD.Customer objCustomer = null;
            objResultMessage = new ClinicManagement.DA.MD.DA_Customer().LoadInfo(ref objCustomer, Convert.ToInt32(row["CUSTOMERID"]));
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (objCustomer != null)
            {
                FORMDIALOG.frmCustomer frm = new FORMDIALOG.frmCustomer();
                frm.objCustomer = objCustomer;
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData(true);
                textKeyword.Focus();
            }
        }

        private void btnDeleted_Click(object sender, EventArgs e)
        {
            if (!btnDeleted.Enabled)
                return;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn khách hàng để hủy!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;
            string strUserName = row["CUSTOMERCODE"].ToString();
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy khách hàng [" + strUserName + "]?", 2) == DialogResult.Yes)
            {
                ClinicManagement.BO.MD.Customer objCustomer = new BO.MD.Customer();
                objCustomer.CustomerID = Convert.ToInt32(row["CUSTOMERID"]);
                objCustomer.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Customer().Delete(objCustomer);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy khách hàng thành công!");
                LoadData(true);
                textKeyword.Focus();
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "List_Customer_" + string.Format("{0:yyMMdd}",DateTime.Now));
        }

        private void grdControlMain_DoubleClick(object sender, EventArgs e)
        {
            btnEdit_Click(null, null);
        }

        private void frmCustomerManager_KeyDown(object sender, KeyEventArgs e)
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


        private void frmCustomerManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            LoadData(true);
        }

        private void gridViewCustomerGroup_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (bolIsLoadForm)
                timer1.Start();
        }

        private void mnuAddCustomerGroup_Click(object sender, EventArgs e)
        {
            if (!mnuAddCustomerGroup.Enabled)
                return;
            FORMDIALOG.frmCustomerGroup frm = new FORMDIALOG.frmCustomerGroup();
            frm.ShowDialog();
            if (frm.bolIsReloadPage)
                LoadDataCustomerGroup();
            textKeyword.Focus();
        }

        private void mnuEditCustomerGroup_Click(object sender, EventArgs e)
        {
            if (!mnuEditCustomerGroup.Enabled)
                return;
            if (gridViewCustomerGroup.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn nhóm khách hàng để chỉnh sửa!");
                return;
            }
            DataRow row = (DataRow)gridViewCustomerGroup.GetDataRow(gridViewCustomerGroup.FocusedRowHandle);
            if (row == null)
                return;

            ClinicManagement.BO.MD.CustomerGroup objCustomerGroup = null;
            objResultMessage = new ClinicManagement.DA.MD.DA_CustomerGroup().LoadInfo(ref objCustomerGroup, Convert.ToInt32(row["CUSTOMERGROUPID"]));
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (objCustomerGroup != null)
            {
                FORMDIALOG.frmCustomerGroup frm = new FORMDIALOG.frmCustomerGroup();
                frm.objCustomerGroup = objCustomerGroup;
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadDataCustomerGroup();
                textKeyword.Focus();
            }
        }

        private void mnuDeleteCustomerGroup_Click(object sender, EventArgs e)
        {
            if (!btnDeleted.Enabled)
                return;
            if (gridViewCustomerGroup.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn nhóm khách hàng để hủy!");
                return;
            }
            DataRow row = (DataRow)gridViewCustomerGroup.GetDataRow(gridViewCustomerGroup.FocusedRowHandle);
            if (row == null)
                return;
            string strCustomerGroupCode = row["CUSTOMERGROUPCODE"].ToString();
            if (DevExpress.XtraEditors.XtraMessageBox.Show(this, "Bạn muốn hủy nhóm khách hàng [" + strCustomerGroupCode.Trim() + "]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                ClinicManagement.BO.MD.CustomerGroup objCustomerGroup = new BO.MD.CustomerGroup();
                objCustomerGroup.CustomerGroupID = Convert.ToInt32(row["CUSTOMERGROUPID"]);
                objCustomerGroup.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_CustomerGroup().Delete(objCustomerGroup);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy nhóm khách hàng thành công!");
                LoadDataCustomerGroup();
                textKeyword.Focus();
            }
        }

        private void mnuReloadDataCustomerGroup_Click(object sender, EventArgs e)
        {
            LoadDataCustomerGroup();
        }

        private void mnuItemExportExcel_Click(object sender, EventArgs e)
        {
            if (!mnuItemExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdCustomerGroup, "List_CustomerGroup_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }

        private void mnuItemSetupPriceLevel_Click(object sender, EventArgs e)
        {
            FORMDIALOG.frmPriceLevel frm = new FORMDIALOG.frmPriceLevel();
            frm.Show();
        }


        private Dictionary<string, string> dictColumn = new Dictionary<string, string>()
        {
            { "CUSTOMERGROUPCODE", "Mã Nhóm"},
            { "CUSTOMERCODE", "Mã"},
            { "CUSTOMERNAME", "Tên"},
            { "PHONENUMBER", "Số điện thoại"},
            { "ADDRESS", "Địa chỉ"},
            { "EMAIL", "Email"},
            { "BEGINDEBT", "Công nợ"},
            { "ISCUS", "Là khách hàng"}
        };

        private string[] arrColumnName = {
            "CUSTOMERGROUPCODE",
            "CUSTOMERCODE",
            "CUSTOMERNAME",
            "PHONENUMBER",
            "ADDRESS",
            "EMAIL",
            "BEGINDEBT",
            "ISCUS"
        };

        private DataTable CreatedTable()
        {
            DataTable dtProduct = new DataTable();
            dtProduct.Columns.Add("CUSTOMERGROUPCODE", typeof(String));
            dtProduct.Columns.Add("CUSTOMERCODE", typeof(String));
            dtProduct.Columns.Add("CUSTOMERNAME", typeof(String));
            dtProduct.Columns.Add("PHONENUMBER", typeof(String));
            dtProduct.Columns.Add("ADDRESS", typeof(String));
            dtProduct.Columns.Add("EMAIL", typeof(String));
            dtProduct.Columns.Add("BEGINDEBT", typeof(String));
            dtProduct.Columns.Add("ISCUS", typeof(Int32));
            dtProduct.Columns.Add("MESSAGE", typeof(String));
            dtProduct.Columns.Add("STATUS", typeof(int));
            return dtProduct;
        }

        private void ImportExcel()
        {
            OpenFileDialog fdlg = new OpenFileDialog
            {
                Title = "Select Excel file",
                Filter = "Excel Files|*.xls;*.xlsx;*.xlsm"
            };

            if (fdlg.ShowDialog() != DialogResult.OK)
                return;

            splashScreenManager1.ShowWaitForm();
            DataTable dtbData = Import(fdlg.FileName);
            splashScreenManager1.CloseWaitForm();

            if (dtbData == null || dtbData.Rows.Count == 0)
                return;

            SYSFORM.frmValidateImportExcel frm = new SYSFORM.frmValidateImportExcel();

            frm.ColumnName = dictColumn;
            frm.ApplyImportData += Frm_ApplyImport;

            frm.dtbDataImport = dtbData;
            frm.Show();
        }

        private bool Frm_ApplyImport(DataTable dtbDataImport)
        {
            string jsonData = ConvertDataTabletoString(dtbDataImport);

            objResultMessage = new ClinicManagement.DA.MD.DA_Customer()
                .ImportExcel(Globals.Default.objLoginUser.UserID, jsonData);

            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage
                    .Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }

            MessageBoxObject.MessagesInfo(this, "Import thành công!");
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

        private DataTable Import(string strFileName)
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

                // ❌ Sai số cột
                if (colCount < arrColumnName.Length)
                    throw new Exception("File không đúng định dạng");

                DataTable dt = CreatedTable();

                for (int i = 2; i <= rowCount; i++)
                {
                    DataRow row = dt.NewRow();
                    row["STATUS"] = 1;

                    for (int j = 0; j < arrColumnName.Length; j++)
                    {
                        var cell = data[i, j + 1];
                        if (cell != null)
                            row[arrColumnName[j]] = cell.ToString();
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

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            if (!btnImportExcel.Enabled)
                return;

            btnImportExcel.Enabled = false;
            ImportExcel();
            btnImportExcel.Enabled = true;
        }
    }
}
