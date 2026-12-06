using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows.Forms;

namespace Library.AppCore.Other
{
    public class GridDevExportToExcel
    {
        public static int iColumnPanelRowHeight = 50;
        public static bool ExportToExcelReturnBool(DevExpress.XtraGrid.GridControl grdControl)
        {
            SaveFileDialog objSaveFileDialog = new SaveFileDialog();
            objSaveFileDialog.Filter = "Excel 2007 Excel|*.xlsx|Excel 2003 Excel|*.xls";
            if (objSaveFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!string.IsNullOrEmpty(objSaveFileDialog.FileName.Trim()))
                {
                    string[] strList = objSaveFileDialog.FileName.Split('.');
                    if (strList.Length > 0)
                    {
                        try
                        {
                            switch (strList[strList.Length - 1].ToString().Trim())
                            {
                                case "xls":
                                    grdControl.ExportToXls(objSaveFileDialog.FileName);
                                    break;
                                case "xlsx":
                                    grdControl.ExportToXlsx(objSaveFileDialog.FileName);
                                    break;
                            }
                        }
                        catch
                        {
                            return false;
                        }
                    }
                    return true;
                }
            }
            return false;
        }

        public static void ExportToExcel(DevExpress.XtraGrid.GridControl grdControl, string strFileName = "")
        {
            ExportToExcel(grdControl, DevExpress.XtraPrinting.TextExportMode.Value, strFileName);
        }

        public static void ExportToExcel(DevExpress.XtraGrid.GridControl grdControl, string[] arrFieldName, string strFileName = "")
        {
            ExportToExcel(grdControl, DevExpress.XtraPrinting.TextExportMode.Value, true, strFileName, true, arrFieldName);
        }

        public static void ExportToExcel(DevExpress.XtraGrid.GridControl grdControl, DevExpress.XtraPrinting.TextExportMode textExportMode, string strFileName = "")
        {
            ExportToExcel(grdControl, textExportMode, false, strFileName);
        }
        
        public static void ExportToExcel(DevExpress.XtraGrid.GridControl grdControl, DevExpress.XtraPrinting.TextExportMode textExportMode, bool bolAutoWidth)
        {
            ExportToExcel(grdControl, textExportMode, bolAutoWidth, string.Empty, true);
        }

        public static void ExportToExcel(DevExpress.XtraGrid.GridControl grdControl, DevExpress.XtraPrinting.TextExportMode textExportMode, bool bolAutoWidth,string strFileName)
        {
            ExportToExcel(grdControl, textExportMode, bolAutoWidth, strFileName, true);
        }

        public static void ExportToExcel(DevExpress.XtraGrid.GridControl grdControl, DevExpress.XtraPrinting.TextExportMode textExportMode, bool bolAutoWidth,
          bool bolNotAllowMerge = true)
        {
            ExportToExcel(grdControl, textExportMode, bolAutoWidth,
            string.Empty, bolNotAllowMerge);
        }
        public static void ExportToExcel(DevExpress.XtraGrid.GridControl grdControl, DevExpress.XtraPrinting.TextExportMode textExportMode, bool bolAutoWidth,
            string strFileName, bool bolNotAllowMerge = true, string[] arrFieldName = null)
        {
            SaveFileDialog objSaveFileDialog = new SaveFileDialog();
            if (strFileName.Trim() != string.Empty)
                objSaveFileDialog.FileName = strFileName;
            objSaveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx|Excel 97-2003 Workbook (*.xls)|*.xls";
            if (objSaveFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!string.IsNullOrEmpty(objSaveFileDialog.FileName.Trim()))
                {
                    string[] strList = objSaveFileDialog.FileName.Split('.');
                    if (strList.Length > 0)
                    {
                        // Hide column
                        if (arrFieldName != null && arrFieldName.Length > 0)
                        {
                            DevExpress.XtraGrid.Views.Grid.GridView gridView = grdControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
                            for (int i = 0; i < gridView.Columns.Count; i++)
                            {
                                if (!string.IsNullOrEmpty(gridView.Columns[i].FieldName) && !arrFieldName.Contains(gridView.Columns[i].FieldName))
                                {
                                    gridView.Columns[i].Visible = false;
                                }
                            }
                        }
                        string strIndexMergeCols = string.Empty;
                        try
                        {
                            if (bolNotAllowMerge)
                            {
                                if (grdControl.MainView.GetType() == typeof(DevExpress.XtraGrid.Views.Grid.GridView))
                                {
                                    DevExpress.XtraGrid.Views.Grid.GridView gridView = grdControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
                                    for (int i = 0; i < gridView.Columns.Count; i++)
                                    {
                                        if (!string.IsNullOrEmpty(gridView.Columns[i].FieldName) && gridView.Columns[i].OptionsColumn.AllowMerge == DevExpress.Utils.DefaultBoolean.True)
                                        {
                                            gridView.Columns[i].OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
                                            strIndexMergeCols += i.ToString() + ",";
                                        }
                                    }
                                }
                            }
                        }
                        catch
                        {
                        }
                        try
                        {
                            bool bolWidth = false;
                            if (bolAutoWidth)
                            {
                                if (grdControl.MainView.GetType() == typeof(DevExpress.XtraGrid.Views.Grid.GridView))
                                {
                                    DevExpress.XtraGrid.Views.Grid.GridView gridView = grdControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
                                    bolWidth = gridView.OptionsPrint.AutoWidth;
                                    gridView.OptionsPrint.AutoWidth = false;
                                    gridView.BestFitColumns();
                                }
                                if (grdControl.MainView.GetType() == typeof(DevExpress.XtraGrid.Views.BandedGrid.BandedGridView))
                                {
                                    DevExpress.XtraGrid.Views.BandedGrid.BandedGridView gridView = grdControl.MainView as DevExpress.XtraGrid.Views.BandedGrid.BandedGridView;
                                    bolWidth = gridView.OptionsPrint.AutoWidth;
                                    gridView.OptionsPrint.AutoWidth = false;
                                    gridView.BestFitColumns();
                                }
                            }
                            switch (strList[strList.Length - 1].ToString().Trim())
                            {
                                case "xls":
                                    grdControl.ExportToXls(objSaveFileDialog.FileName, new DevExpress.XtraPrinting.XlsExportOptions(textExportMode));
                                    break;
                                case "xlsx":
                                    grdControl.ExportToXlsx(objSaveFileDialog.FileName, new DevExpress.XtraPrinting.XlsxExportOptions(textExportMode));
                                    break;
                            }
                            if (bolAutoWidth)
                            {
                                if (grdControl.MainView.GetType() == typeof(DevExpress.XtraGrid.Views.Grid.GridView))
                                {
                                    DevExpress.XtraGrid.Views.Grid.GridView gridView = grdControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
                                    gridView.OptionsPrint.AutoWidth = bolWidth;
                                }
                                if (grdControl.MainView.GetType() == typeof(DevExpress.XtraGrid.Views.BandedGrid.BandedGridView))
                                {
                                    DevExpress.XtraGrid.Views.BandedGrid.BandedGridView gridView = grdControl.MainView as DevExpress.XtraGrid.Views.BandedGrid.BandedGridView;
                                    gridView.OptionsPrint.AutoWidth = bolWidth;
                                }
                            }
                        }
                        catch
                        {
                        }
                        try
                        {
                            if (bolNotAllowMerge)
                            {
                                if (grdControl.MainView.GetType() == typeof(DevExpress.XtraGrid.Views.Grid.GridView))
                                {
                                    DevExpress.XtraGrid.Views.Grid.GridView gridView = grdControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
                                    if (!string.IsNullOrEmpty(strIndexMergeCols))
                                    {
                                        strIndexMergeCols = strIndexMergeCols.Trim(',');
                                        string[] splIndexMergeCols = strIndexMergeCols.Split(',');
                                        for (int i = 0; i < splIndexMergeCols.Length; i++)
                                        {
                                            gridView.Columns[Convert.ToInt32(splIndexMergeCols[i])].OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
                                        }
                                    }
                                }
                            }
                        }
                        catch
                        {
                        }
                        if (DevExpress.XtraEditors.XtraMessageBox.Show("Xuất excel thành công. Bạn có muốn mở file?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(objSaveFileDialog.FileName);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Xuất dữ liệu vào tập tin excel
        /// </summary>
        /// <param name="owner">Form</param>
        /// <param name="dtbData">Dữ liệu cần xuất</param>
        public static void ExportToExcel(Form owner, DataTable dtbData)
        {
            DevExpress.XtraGrid.GridControl _grid = new DevExpress.XtraGrid.GridControl();
            DevExpress.XtraGrid.Views.Grid.GridView _gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            _grid.MainView = _gridView;
            _grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { _gridView });
            _gridView.GridControl = _grid;
            owner.Controls.Add(_grid);
            _grid.DataSource = dtbData;
            _gridView.OptionsView.ColumnAutoWidth = true;
            _gridView.Columns.Clear();
            for (int i = 0; i < dtbData.Columns.Count; i++)
            {
                string fieldName = dtbData.Columns[i].ColumnName;
                string strCaption = dtbData.Columns[i].Caption;
                DevExpress.XtraGrid.Columns.GridColumn column = _gridView.Columns.AddField(fieldName);
                column.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                column.OptionsColumn.AllowEdit = false;
                column.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.True;
                column.OptionsColumn.AllowSize = true;
                _gridView.Columns[i].Visible = true;
                _gridView.Columns[i].VisibleIndex = i;
                _gridView.Columns[i].AppearanceHeader.Options.UseTextOptions = true;
                _gridView.Columns[i].AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                _gridView.Columns[i].OptionsColumn.AllowMove = false;
                _gridView.Columns[i].OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
                _gridView.Columns[i].Caption = strCaption;
            }
            _gridView.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            _gridView.ColumnPanelRowHeight = iColumnPanelRowHeight;
            _gridView.OptionsFilter.FilterEditorUseMenuForOperandsAndOperators = false;
            _gridView.OptionsFilter.ShowAllTableValuesInCheckedFilterPopup = false;
            _gridView.OptionsFilter.Reset();
            _gridView.OptionsView.ShowAutoFilterRow = true;
            _gridView.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            _gridView.OptionsView.ShowFooter = false;
            _gridView.OptionsView.ShowGroupPanel = false;
            _gridView.OptionsNavigation.UseTabKey = false;
            _gridView.Appearance.HeaderPanel.Font = new System.Drawing.Font(_gridView.Appearance.HeaderPanel.Font, System.Drawing.FontStyle.Bold);

            ExportToExcel(_grid);

            owner.Controls.Remove(_grid);
        }
    }
}
