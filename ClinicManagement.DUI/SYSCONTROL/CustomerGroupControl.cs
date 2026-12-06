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
    public partial class CustomerGroupControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbCustomerGroup = null;
        GridCheckMarksSelection gridCheckMarksSA;
        
        
        private int _CustomerGroupID = -1;
        public int CustomerGroupID
        {
            get { return _CustomerGroupID; }
            set
            {
                _CustomerGroupID = value;
                if (_CustomerGroupID > 0)
                    gridLookUpEdit1.EditValue = _CustomerGroupID;
            }
        }


        private int _OldCustomerGroupID = -1;
        public int OldCustomerGroupID
        {
            get { return _OldCustomerGroupID; }
            set
            {
                _OldCustomerGroupID = value;
            }
        }

        private string strCustomerGroupIDList = string.Empty;
        public string CustomerGroupIDList
        {
            get { return strCustomerGroupIDList;}
            set
            {
                strCustomerGroupIDList = value;
                SetGirdCheckMarkSelection();
            }
        }

        private string strCustomerGroupName = string.Empty;
        public string CustomerGroupName
        {
            get { return strCustomerGroupName; }
            set { strCustomerGroupName = value; }
        }

        private int _CustomerGroup = -1;
        public int CustomerGroup
        {
            get { return _CustomerGroup; }
            set { _CustomerGroup = value;}
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }

        private bool _IsReturnAllID = false;
        public bool IsReturnAllID
        {
            get { return _IsReturnAllID; }
            set { _IsReturnAllID = value; }
        }

        public CustomerGroupControl()
        {
            InitializeComponent();
        }

        public void InitControl(bool bolIsMultiSelect, bool bolIsReturnAllID=false)
        {
            if (Globals.CustomerGroupCache != null)
            {
                dtbCustomerGroup = Globals.CustomerGroupCache.Copy();
            }
            else
            {
                object[] objKeyword1 = new object[] {
                    "@IsDeleted", 0,
                    "@IsActive", 1,
                    "@KeyWord", string.Empty
                };
                new DA.MD.DA_CustomerGroup().SearchData(ref dtbCustomerGroup, objKeyword1);
            }
            gridLookUpEdit1.Properties.DataSource = dtbCustomerGroup;
            gridLookUpEdit1.Properties.ValueMember = "CUSTOMERGROUPID";
            gridLookUpEdit1.Properties.DisplayMember = "CUSTOMERGROUPNAME";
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
            this.IsReturnAllID = bolIsReturnAllID;
            if (this.IsReturnAllID)
                GetAllIDList();
        }

        private void GetAllIDList()
        {
            if (dtbCustomerGroup == null)
                return;
            foreach (DataRow row in dtbCustomerGroup.Rows)
            {
                this.strCustomerGroupIDList += "<" + row["CUSTOMERGROUPID"].ToString() + ">";
            }
        }

        private void gridLookUpEdit1_CustomDisplayText(object sender, CustomDisplayTextEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sb2 = new StringBuilder();
            GridCheckMarksSelection gridCheckMark = sender is GridLookUpEdit ? (sender as GridLookUpEdit).Properties.Tag as GridCheckMarksSelection :
                                                                                    (sender as RepositoryItemGridLookUpEdit).Tag as GridCheckMarksSelection;

            if (gridCheckMark == null) 
                return;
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
            this.strCustomerGroupIDList = sb2.ToString();
            if (this.IsReturnAllID && string.IsNullOrWhiteSpace(this.strCustomerGroupIDList))
                GetAllIDList();
        }

        private void gridCheckMarks_SelectionChanged(object sender, EventArgs e)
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
                this.strCustomerGroupIDList = sb2.ToString();
                if (this.IsReturnAllID && string.IsNullOrWhiteSpace(this.strCustomerGroupIDList))
                    GetAllIDList();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldCustomerGroupID = gridLookUpEdit1.OldEditValue == null ? -1 : (int)gridLookUpEdit1.OldEditValue;
            CustomerGroupID = (int)gridLookUpEdit1.EditValue;
            if (dtbCustomerGroup != null)
            {
                DataRow[] row = dtbCustomerGroup.Select("CUSTOMERGROUPID = " + _CustomerGroupID + "");
                if (row.Length > 0)
                {
                    CustomerGroupName = Convert.ToString(row[0]["CUSTOMERGROUPNAME"]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }

       
        private void SetGirdCheckMarkSelection()
        {
            if (!string.IsNullOrEmpty(CustomerGroupIDList))
            {
                // 1>2>3>4>
                gridCheckMarksSA.Selection.Clear();
                string[] arr_id = this.CustomerGroupIDList.Replace("<", "").Split('>');
                DataTable dataTable = (DataTable)gridLookUpEdit1.Properties.DataSource;
                foreach (string _id in arr_id)
                {
                    if (!string.IsNullOrEmpty(_id))
                    {
                        DataRow[] rows = dataTable.Select("CUSTOMERGROUPID = " + _id);
                        if (rows.Length > 0)
                        {
                            DataRowView drv = dataTable.DefaultView[dataTable.Rows.IndexOf(rows[0])];
                            gridCheckMarksSA.Selection.Add(drv);
                        }
                    }
                }
                GridCheckMarksSelection gridCheckMark = gridLookUpEdit1.Properties.Tag as GridCheckMarksSelection;

                if (gridCheckMark == null)
                    return;
                StringBuilder sb = new StringBuilder();
                foreach (DataRowView f in gridCheckMark.Selection)
                {
                    if (sb.ToString().Length > 0)
                    {
                        sb.Append(", ");
                    }
                    DataRow row = ((DataRowView)f).Row;

                    sb.Append(row[gridLookUpEdit1.Properties.DisplayMember]);
                }
                gridLookUpEdit1.Text = sb.ToString();
            }
        }
    }
}

