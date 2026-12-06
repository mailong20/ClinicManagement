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
    public partial class OutputStatusControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbOutputStatus = null;
        GridCheckMarksSelection gridCheckMarksSA;


        private int _OutputStatusID = 0;
        public int OutputStatusID
        {
            get { return _OutputStatusID; }
            set
            {
                _OutputStatusID = value;
                if (_OutputStatusID > -1)
                    gridLookUpEdit1.EditValue = _OutputStatusID;
            }
        }

        private int _OldOutputStatusID = 0;
        public int OldOutputStatusID
        {
            get { return _OldOutputStatusID; }
            set
            {
                _OldOutputStatusID = value;
            }
        }

        
        private string strOutputStatusIDList = string.Empty;
        public string OutputStatusIDList
        {
            get { return strOutputStatusIDList; }
            set
            {
                strOutputStatusIDList = value;
            }
        }

        private string strOutputStatusName = string.Empty;
        public string OutputStatusName
        {
            get { return strOutputStatusName; }
            set { strOutputStatusName = value; }
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }

        public OutputStatusControl()
        {
            InitializeComponent();
        }

        public void InitControl(bool bolIsMultiSelect)
        {
            if (Globals.OutputStatusCache != null)
            {
                dtbOutputStatus = Globals.OutputStatusCache.Copy();
            }
            else
            {
                new DA.DA_SystemCore().ViewOutputStatus_Cache(ref dtbOutputStatus);
            }
            gridLookUpEdit1.Properties.DataSource = dtbOutputStatus;
            gridLookUpEdit1.Properties.ValueMember = "STATUSID";
            gridLookUpEdit1.Properties.DisplayMember = "STATUSNAME";
            gridLookUpEdit1.CustomDisplayText += new CustomDisplayTextEventHandler(gridLookUpEdit1_CustomDisplayText);
            gridLookUpEdit1.Properties.PopulateViewColumns();
            gridLookUpEdit1View.OptionsSelection.MultiSelect = bolIsMultiSelect;
            this.IsMultiSelect = bolIsMultiSelect;
            this.OutputStatusID = 0;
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
                }
                DataRow row = ((DataRowView)f).Row;

                sb.Append(row[gridLookUpEdit1.Properties.DisplayMember]);
                sb2.Append("<" + row[gridLookUpEdit1.Properties.ValueMember] + ">");
            }
            e.DisplayText = sb.ToString();
            this.OutputStatusIDList = sb2.ToString();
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
                    }
                    DataRow row = ((DataRowView)f).Row;
                    sb.Append(row[gridLookUpEdit1.Properties.DisplayMember]);
                    sb2.Append("<" + row[gridLookUpEdit1.Properties.ValueMember] + ">");
                }
                (ActiveControl as GridLookUpEdit).Text = sb.ToString();
                this.OutputStatusIDList = sb2.ToString();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldOutputStatusID = gridLookUpEdit1.OldEditValue == null ? -1 : (int)gridLookUpEdit1.OldEditValue;

            OutputStatusID = (int)gridLookUpEdit1.EditValue;
            if (dtbOutputStatus != null)
            {
                DataRow[] row = dtbOutputStatus.Select("STATUSID = " + _OutputStatusID + "");
                if (row.Length > 0)
                {
                    OutputStatusName = Convert.ToString(row[0]["STATUSNAME"]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}