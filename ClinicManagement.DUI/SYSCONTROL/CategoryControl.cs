using System;
using System.Data;
using System.Text;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

namespace ClinicManagement.DUI.SYSCONTROL
{
    public partial class CategoryControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbCategory = null;
        GridCheckMarksSelection gridCheckMarksSA;


        private int _CategoryID = -1;
        public int CategoryID
        {
            get { return _CategoryID; }
            set
            {
                _CategoryID = value;
                if (_CategoryID > 0)
                    gridLookUpEdit1.EditValue = _CategoryID;
            }
        }

        private int _OldCategoryID = -1;
        public int OldCategoryID
        {
            get { return _OldCategoryID; }
            set
            {
                _OldCategoryID = value;
            }
        }

        
        private string strCategoryIDList = string.Empty;
        public string CategoryIDList
        {
            get { return strCategoryIDList; }
            set
            {
                strCategoryIDList = value;
            }
        }

        private string strCategoryName = string.Empty;
        public string CategoryName
        {
            get { return strCategoryName; }
            set { strCategoryName = value; }
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }

        public CategoryControl()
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
            new DA.MD.DA_Category().SearchData(ref dtbCategory, objKeyword1);
            gridLookUpEdit1.Properties.DataSource = dtbCategory;
            gridLookUpEdit1.Properties.ValueMember = "CATEGORYID";
            gridLookUpEdit1.Properties.DisplayMember = "CATEGORYNAME";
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
            this.CategoryIDList = sb2.ToString();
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
                this.CategoryIDList = sb2.ToString();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldCategoryID = gridLookUpEdit1.OldEditValue == null ? -1 : (int)gridLookUpEdit1.OldEditValue;

            CategoryID = (int)gridLookUpEdit1.EditValue;
            if (dtbCategory != null)
            {
                DataRow[] row = dtbCategory.Select("CATEGORYID = " + _CategoryID + "");
                if (row.Length > 0)
                {
                    CategoryName = Convert.ToString(row[0]["CATEGORYNAME"]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}