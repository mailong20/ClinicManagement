using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.XtraGrid.Views.Base;

namespace Library.AppCore.CustomControls.GridControl
{
    public class FormatGridcontrol
    {
        protected static FormatGridcontrol currentInstance;
        public static FormatGridcontrol CurrentInstance
        {
			get {
				if(currentInstance==null)
                    currentInstance = new FormatGridcontrol();
				return currentInstance;
			}
		}
        
        public FormatGridcontrol()
        {
        }

        public void SetClipboard(DevExpress.XtraGrid.Views.Grid.GridView grdView)
        {
            //grdView.OptionsSelection.MultiSelect = false;
            grdView.OptionsPrint.AutoWidth = false;
            grdView.KeyDown += new System.Windows.Forms.KeyEventHandler(grdView_KeyDown);
        }

        void grdView_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            DevExpress.XtraGrid.Views.Grid.GridView view = sender as DevExpress.XtraGrid.Views.Grid.GridView;
            if (e.Control && (e.KeyCode == System.Windows.Forms.Keys.C || e.KeyCode == System.Windows.Forms.Keys.Insert) && !view.IsEditing)
            {
                string selectedCellsText = GetSelectedValues(view);
                System.Windows.Forms.Clipboard.SetDataObject(selectedCellsText);
                e.Handled = true;
            }
        }

        public void CreateColumns(DevExpress.XtraGrid.Views.Grid.GridView grdData, params string[] lstFieldName)
        {
            if (lstFieldName.Length <= 0)
                return;
            ColumnView View = grdData;
            DevExpress.XtraGrid.Columns.GridColumn column;
            View.Columns.Clear();
            for (int i = 0; i < lstFieldName.Length; i++)
            {
                column = View.Columns.AddField(lstFieldName[i]);
                column.VisibleIndex = i;
            }
        }

        public void CreateColumns(DevExpress.XtraGrid.GridControl grdData,params string[] lstFieldName)
        {
            if (lstFieldName.Length <= 0) 
                return;
            ColumnView View = grdData.MainView as ColumnView;
            DevExpress.XtraGrid.Columns.GridColumn column;
            View.Columns.Clear();
            for (int i = 0; i < lstFieldName.Length; i++)
            {
                column = View.Columns.AddField(lstFieldName[i]);
                column.VisibleIndex = i;
            }
        }

        public void CreateColumns(DevExpress.XtraGrid.GridControl grdData,bool bolWrap, params string[] lstFieldName)
        {
            if (lstFieldName.Length <= 0)
                return;
            ColumnView View = grdData.MainView as ColumnView;
            DevExpress.XtraGrid.Columns.GridColumn column;
            View.Columns.Clear();
            for (int i = 0; i < lstFieldName.Length; i++)
            {
                column = View.Columns.AddField(lstFieldName[i]);
                if (bolWrap)
                    column.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                column.VisibleIndex = i;
                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                column.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            }
        }

        public void CreateColumns(DevExpress.XtraGrid.GridControl grdData, bool bolWrap, bool bolAlowEdit, bool bolAllowSort, bool bolAllowSize, params string[] lstFieldName)
        {
            if (lstFieldName.Length <= 0)
                return;
            ColumnView View = grdData.MainView as ColumnView;
            DevExpress.XtraGrid.Columns.GridColumn column;
            View.Columns.Clear();
            for (int i = 0; i < lstFieldName.Length; i++)
            {
                column = View.Columns.AddField(lstFieldName[i]);
                column.OptionsColumn.AllowEdit = bolAlowEdit;
                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                column.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
                if(bolAllowSort)
                   column.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.True;
                else
                    column.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
                column.OptionsColumn.AllowSize = bolAllowSize;
                if (bolWrap)
                    column.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                column.VisibleIndex = i;

            }
        }

        public void CreateColumns(DevExpress.XtraGrid.GridControl grdData, bool bolWrap, bool bolAlowEdit, bool bolAllowSort, bool bolAllowSize, DevExpress.Utils.HorzAlignment enumHorzAlignment, DevExpress.XtraGrid.Columns.AutoFilterCondition enumAutoFilterCondition, params string[] lstFieldName)
        {
            if (lstFieldName.Length <= 0)
                return;
            ColumnView View = grdData.MainView as ColumnView;
            DevExpress.XtraGrid.Columns.GridColumn column;
            View.Columns.Clear();
            for (int i = 0; i < lstFieldName.Length; i++)
            {
                column = View.Columns.AddField(lstFieldName[i]);
                column.OptionsColumn.AllowEdit = bolAlowEdit;
                column.AppearanceHeader.TextOptions.HAlignment = enumHorzAlignment;
                column.OptionsFilter.AutoFilterCondition = enumAutoFilterCondition;
                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                if (bolAllowSort)
                    column.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.True;
                else
                    column.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
                column.OptionsColumn.AllowSize = bolAllowSize;
                if (bolWrap)
                    column.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                column.VisibleIndex = i;

            }
        }

        public void SetColumnVisible(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, bool bolIsVisible, String strColumnNameList)
        {
            String[] arrColumnNameList = strColumnNameList.Split(',');
            for (int i = 0; i < arrColumnNameList.Length; i++)
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i]).Trim().ToUpper()].Visible = bolIsVisible;
        }

        public void SetColumnVisible(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, bool bolIsVisible, params String[] arrColumnNameList)
        {
            for (int i = 0; i < arrColumnNameList.Length; i++)
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i]).Trim().ToUpper()].Visible = bolIsVisible;
        }

        public void SetColumnAllowEdit(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, bool bolIsAllowEdit,  String strColumnNameList)
        {
            String[] arrColumnNameList = strColumnNameList.Split(',');
            for (int i = 0; i < arrColumnNameList.Length; i++)
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i]).Trim().ToUpper()].OptionsColumn.AllowEdit = bolIsAllowEdit;
        }

        public void SetColumnAllowEdit(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, bool bolIsAllowEdit, params String[] arrColumnNameList)
        {            
            for (int i = 0; i < arrColumnNameList.Length; i++)
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i]).Trim().ToUpper()].OptionsColumn.AllowEdit = bolIsAllowEdit;
        }

        public void SetColumnAllowMove(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, bool bolIsAllowMove, String strColumnNameList)
        {
            String[] arrColumnNameList = strColumnNameList.Split(',');
            for (int i = 0; i < arrColumnNameList.Length; i++)
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i]).Trim().ToUpper()].OptionsColumn.AllowEdit = bolIsAllowMove;
        }

        public void SetColumnAllowMove(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, bool bolIsAllowMove, params String[] arrColumnNameList)
        {
            for (int i = 0; i < arrColumnNameList.Length; i++)
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i]).Trim().ToUpper()].OptionsColumn.AllowMove = bolIsAllowMove;
        }


        public void SetColumnCaption(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, String strColumnNameList)
        {
            String[] arrColumnNameList = strColumnNameList.Split(',');
            for (int i = 0; i < arrColumnNameList.Length / 2; i++)
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i * 2]).Trim().ToUpper()].Caption = Convert.ToString(arrColumnNameList[i * 2 + 1]).Trim();
        }

        public void SetColumnCaption(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, params String[] arrColumnNameList)
        {
            for (int i = 0; i < arrColumnNameList.Length / 2; i++)
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i * 2]).Trim().ToUpper()].Caption = Convert.ToString(arrColumnNameList[i * 2 + 1]).Trim(); 
        }

        public void SetColumnIsCheckBox(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, String strColumnNameList)
        {
            String[] arrColumnNameList = strColumnNameList.Split(',');
            for (int i = 0; i < arrColumnNameList.Length; i++)
            {
                DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit chkCheckBox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
                chkCheckBox.ValueChecked = ((decimal)(1));
                chkCheckBox.ValueUnchecked = ((decimal)(0));                
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i]).Trim().ToUpper()].ColumnEdit = chkCheckBox;
            }
        }

        public void SetColumnIsCheckBox(DevExpress.XtraGrid.Views.Grid.GridView grdViewData, params String[] arrColumnNameList)
        {
            for (int i = 0; i < arrColumnNameList.Length; i++)
            {
                DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit chkCheckBox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
                chkCheckBox.ValueChecked = ((decimal)(1));
                chkCheckBox.ValueUnchecked = ((decimal)(0));
                grdViewData.Columns[Convert.ToString(arrColumnNameList[i]).Trim().ToUpper()].ColumnEdit = chkCheckBox;
            }
        }

        private string GetSelectedValues(DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            if (view.SelectedRowsCount == 0) return "";

            const string CellDelimiter = "\t";
            const string LineDelimiter = "\r\n";
            string result = view.GetRowCellDisplayText(view.FocusedRowHandle,view.FocusedColumn); ;

            DevExpress.XtraGrid.Views.Grid.ViewInfo.GridHitInfo hit = view.CalcHitInfo(view.GridControl.PointToClient(System.Windows.Forms.Control.MousePosition));
            if (hit != null && object.Equals(Convert.ToString(hit.HitTest), "Footer"))
                result = hit.Column.SummaryText;
            
            // iterate cells and compose a tab delimited string of cell values
            //for (int i = view.SelectedRowsCount - 1; i >= 0; i--)
            //{
            //    int row = view.GetSelectedRows()[i];
            //    for (int j = 0; j < view.VisibleColumns.Count; j++)
            //    {
            //        result += view.GetRowCellDisplayText(row, view.VisibleColumns[j]);
            //        if (j != view.VisibleColumns.Count - 1)
            //            result += CellDelimiter;
            //    }
            //    if (i != 0)
            //        result += LineDelimiter;
            //}
            result = result.Trim();
            return result;
        }

        /// <summary>
        /// Tìm kiếm nhanh
        /// </summary>
        /// <param name="view">GridView</param>
        public static void AddFormSearch(DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            frmQuickSearch frm = new frmQuickSearch();
            frm.ShowDialog();
            if (frm.ShowDialog() != System.Windows.Forms.DialogResult.OK)
            {
                return;
            }
            string strValue = frm.Keyword.Trim();
            for (int i = 0; i >= view.FocusedRowHandle && i < view.RowCount; i++)
            {
                if (view.GetRowCellValue(i, view.FocusedColumn.FieldName) == strValue)
                {
                    view.FocusedRowHandle = i;
                    return;
                }
            }
        }

    }
}
