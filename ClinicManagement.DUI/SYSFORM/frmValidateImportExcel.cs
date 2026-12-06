using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmValidateImportExcel : DevExpress.XtraEditors.XtraForm
    {
        #region Variable
        private Dictionary<string, string> strColumnName = null;
        private bool bolIsAccept = false;
        public delegate bool ApplyImportDataFromExcel(DataTable dtbDataImport);
        public event ApplyImportDataFromExcel ApplyImportData;

        #endregion

        #region Property
        public DataTable dtbDataImport = null;
        public Dictionary<string, string> ColumnName
        {
            get { return strColumnName; }
            set {
                strColumnName = value; 
                
            }
        }
        public bool IsAccept
        {
            get { return bolIsAccept; }
        }
  
        #endregion
        public frmValidateImportExcel()
        {
            InitializeComponent();
        }

        private void frmValidateImportExcel_Load(object sender, EventArgs e)
        {
            int idx = 0;
            foreach (KeyValuePair<string, string> entry in ColumnName)
            {
                DevExpress.XtraGrid.Columns.GridColumn col = new DevExpress.XtraGrid.Columns.GridColumn();
                col.Caption = entry.Value;
                col.FieldName = entry.Key;

                if (entry.Key.Contains("PRICE") || entry.Key.Contains("QUANTITY"))
                {
                    col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    col.DisplayFormat.FormatString = "#,###,##0.##";
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                }
                if (idx == 0)
                {
                    col.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
                        new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, entry.Key, "{0:N0}")});
                }
                grdViewData.Columns.Add(col);
                col.VisibleIndex = idx;
                idx += 1;
            }
            colMessage.VisibleIndex = ColumnName.Count;
            grdViewData.OptionsView.ColumnAutoWidth = true;
            grdViewData.RefreshData();
            grdControlMain.DataSource = dtbDataImport;
            grdControlMain.RefreshDataSource();

            DataRow[] rows = dtbDataImport.Select("STATUS=0");
            labelError.Text = rows.Length.ToString() + " row";
            labelSuccess.Text = (dtbDataImport.Rows.Count - rows.Length).ToString() + " row";
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
        }

        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;
            btnUpdate.Enabled = false;
            DataRow[] rows = dtbDataImport.Select("STATUS=0");
            if (rows.Length > 0)
            {
                if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Tồn tại dòng dữ liệu không hợp lệ. Bạn có muốn bỏ qua dữ liệu sai và tiếp tục?", 2) == DialogResult.No)
                {
                    btnUpdate.Enabled = true;
                    return;
                }

                List<DataRow> rowsToDelete = new List<DataRow>();
                foreach (DataRow row in dtbDataImport.Rows)
                {
                    if (Convert.ToInt32(row["STATUS"]) == 0)
                    {
                        rowsToDelete.Add(row);
                    }
                }

                foreach (DataRow row in rowsToDelete)
                {
                    dtbDataImport.Rows.Remove(row);
                }
            }
            else if(Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn import dữ liệu vào hệ thống?", 2) == DialogResult.No)
            {
                btnUpdate.Enabled = true;
                return;
            }

            this.bolIsAccept = true;
            btnUpdate.Enabled = true;

            if (dtbDataImport.Rows.Count > 0)
            {
                if (this.ApplyImportData != null)
                    this.ApplyImportData(dtbDataImport);
                this.Close();
            }
            else
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không có dữ liệu import");
        }

        private void frmValidateImportExcel_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            this.bolIsAccept = false;
            this.Close();
        }
    }
}
