using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

namespace ClinicManagement.DUI.SYSCONTROL
{
    public partial class SubGroupControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbSubGroup = null;
        GridCheckMarksSelection gridCheckMarksSA;


        private int _SubGroupID = -1;
        public int SubGroupID
        {
            get { return _SubGroupID; }
            set
            {
                _SubGroupID = value;
                if (_SubGroupID > 0)
                    gridLookUpEdit1.EditValue = _SubGroupID;
            }
        }

        private int _OldSubGroupID = -1;
        public int OldSubGroupID
        {
            get { return _OldSubGroupID; }
            set
            {
                _OldSubGroupID = value;
            }
        }

        
        private string strSubGroupIDList = string.Empty;
        public string SubGroupIDList
        {
            get { return strSubGroupIDList; }
            set
            {
                strSubGroupIDList = value;
            }
        }

        private string strSubGroupName = string.Empty;
        public string SubGroupName
        {
            get { return strSubGroupName; }
            set { strSubGroupName = value; }
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }

        public SubGroupControl()
        {
            InitializeComponent();
        }

        public void InitControl(bool bolIsMultiSelect, bool bolIsReturnAllID = false)
        {
            
            object[] objKeyword1 = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty
            };
            new DA.MD.DA_SubGroup().SearchData(ref dtbSubGroup, objKeyword1);
            gridLookUpEdit1.Properties.DataSource = dtbSubGroup;
            gridLookUpEdit1.Properties.ValueMember = "SUBGROUPID";
            gridLookUpEdit1.Properties.DisplayMember = "SUBGROUPNAME";
            gridLookUpEdit1.CustomDisplayText += new CustomDisplayTextEventHandler(gridLookUpEdit1_CustomDisplayText);
            gridLookUpEdit1.Properties.PopulateViewColumns();
            gridLookUpEdit1View.OptionsSelection.MultiSelect = bolIsMultiSelect;
            this.IsMultiSelect = bolIsMultiSelect;
            if (bolIsMultiSelect)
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
                    //sb2.Append("|");
                }
                DataRow row = ((DataRowView)f).Row;

                sb.Append(row[gridLookUpEdit1.Properties.DisplayMember]);
                sb2.Append("<" + row[gridLookUpEdit1.Properties.ValueMember] + ">");
            }
            e.DisplayText = sb.ToString();
            this.SubGroupIDList = sb2.ToString();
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
                        //sb2.Append("|");
                    }
                    DataRow row = ((DataRowView)f).Row;
                    sb.Append(row[gridLookUpEdit1.Properties.DisplayMember]);
                    sb2.Append("<" + row[gridLookUpEdit1.Properties.ValueMember] + ">");
                }
                (ActiveControl as GridLookUpEdit).Text = sb.ToString();
                this.SubGroupIDList = sb2.ToString();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldSubGroupID = gridLookUpEdit1.OldEditValue == null ? -1 : (int)gridLookUpEdit1.OldEditValue;

            SubGroupID = (int)gridLookUpEdit1.EditValue;
            if (dtbSubGroup != null)
            {
                DataRow[] row = dtbSubGroup.Select("SUBGROUPID = " + _SubGroupID + "");
                if (row.Length > 0)
                {
                    SubGroupName = Convert.ToString(row[0]["SUBGROUPNAME"]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}