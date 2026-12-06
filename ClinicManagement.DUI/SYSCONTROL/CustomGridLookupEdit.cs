using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

namespace ClinicManagement.DUI.SYSCONTROL
{
    public partial class CustomGridLookupEdit : UserControl
    {
        GridCheckMarksSelection gridCheckMarksSA;
        public DataTable dtbData = null;
        public CustomGridLookupEdit()
        {
            InitializeComponent();
        }

        public void InitControl(bool IsMultiSelect)
        {
            object[] objKeyword1 = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty
            };
            new DA.MD.DA_InputType().SearchData(ref dtbData, objKeyword1);
            
            gridLookUpEdit1.Properties.DataSource = dtbData;
            gridLookUpEdit1.Properties.ValueMember = "INPUTTYPEID";
            gridLookUpEdit1.Properties.DisplayMember = "INPUTTYPENAME";
            gridLookUpEdit1.CustomDisplayText += new CustomDisplayTextEventHandler(gridLookUpEdit1_CustomDisplayText);
            gridLookUpEdit1.Properties.PopulateViewColumns();

            if (IsMultiSelect)
            {
                gridCheckMarksSA = new GridCheckMarksSelection(gridLookUpEdit1.Properties);
                gridCheckMarksSA.SelectionChanged += new GridCheckMarksSelection.SelectionChangedEventHandler(gridCheckMarks_SelectionChanged);
                gridLookUpEdit1.Properties.Tag = gridCheckMarksSA;
            }
        }

        private void gridLookUpEdit1_CustomDisplayText(object sender, CustomDisplayTextEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sb2 = new StringBuilder();
            GridCheckMarksSelection gridCheckMark = sender is GridLookUpEdit ? (sender as GridLookUpEdit).Properties.Tag as GridCheckMarksSelection :
                                                                                    (sender as RepositoryItemGridLookUpEdit).Tag as GridCheckMarksSelection;

            if (gridCheckMark == null) return;
            foreach (DataRowView f in gridCheckMark.Selection)
            {
                if (sb.ToString().Length > 0) 
                { 
                    sb.Append(", "); 
                    sb2.Append("|"); 
                }

                DataRow row = ((DataRowView)f).Row;
                sb.Append(row[2]);
                sb2.Append(row[1]);
            }
            e.DisplayText = sb.ToString();
            //lbl_link_select.Text = sb2.ToString();
        }

        void gridCheckMarks_SelectionChanged(object sender, EventArgs e)
        {
            if (ActiveControl is GridLookUpEdit)
            {
                StringBuilder sb = new StringBuilder();
                StringBuilder sb2 = new StringBuilder();
                foreach (DataRowView f in (sender as GridCheckMarksSelection).Selection)
                {
                    if (sb.ToString().Length > 0) 
                    { 
                        sb.Append(", "); 
                        sb2.Append("|"); 
                    }

                    DataRow row = ((DataRowView)f).Row;
                    sb.Append(row[2]);
                    sb2.Append(row[1]);
                }
                (ActiveControl as GridLookUpEdit).Text = sb.ToString();
                //lbl_link_select.Text = sb2.ToString();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}
