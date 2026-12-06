using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Library.AppCore.CustomControls.TreeList
{
    public class FormatTreeList
    {
        protected static FormatTreeList currentInstance;
        public static FormatTreeList CurrentInstance
        {
            get
            {
                if (currentInstance == null)
                    currentInstance = new FormatTreeList();
                return currentInstance;
            }
        }

        public void SetClipboard(DevExpress.XtraTreeList.TreeList treeList)
        {
            try
            {
                treeList.OptionsSelection.MultiSelect = false;
                treeList.OptionsPrint.AutoWidth = false;
                treeList.KeyDown += new System.Windows.Forms.KeyEventHandler(treeList_KeyDown);
            }
            catch
            {
            }
          
        }

        private void treeList_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                DevExpress.XtraTreeList.TreeList treeList = (DevExpress.XtraTreeList.TreeList)sender;
                string strGetFromCell = treeList.FocusedNode.GetDisplayText(treeList.FocusedColumn);
                if (strGetFromCell.Length == 0)
                    strGetFromCell = " ";
                Clipboard.SetText(strGetFromCell);
                e.Handled = true;
            }
        }

        public void ExcelExport(DevExpress.XtraTreeList.TreeList trList)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Excel Export";
                dialog.Filter = "Excel2003 Excel|*.xls|Excel2007 Excel|*.xlsx";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    trList.OptionsPrint.AutoWidth = false;
                    trList.ExportToXlsx(dialog.FileName);
                }
            }
        }
    }
}
