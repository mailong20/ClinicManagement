using System;
using System.Data;
using System.Text;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

namespace ClinicManagement.DUI.SYSCONTROL
{
    public partial class OutputTypeControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbOutputType = null;
        GridCheckMarksSelection gridCheckMarksSA;
        

        private int _OutputTypeID = -1;
        public int OutputTypeID
        {
            get { return _OutputTypeID; }
            set
            {
                _OutputTypeID = value;
                if (_OutputTypeID > 0)
                    gridLookUpEdit1.EditValue = _OutputTypeID;
            }
        }

        private int _VoucherTypeID = -1;
        public int VoucherTypeID
        {
            get { return _VoucherTypeID; }
            set
            {
                _VoucherTypeID = value;
            }
        }

        private int _OldOutputTypeID = -1;
        public int OldOutputTypeID
        {
            get { return _OldOutputTypeID; }
            set
            {
                _OldOutputTypeID = value;
            }
        }

        private string strOutputTypeIDList = string.Empty;
        public string OutputTypeIDList
        {
            get { return strOutputTypeIDList;}
            set
            {
                strOutputTypeIDList = value;
                //if (string.IsNullOrWhiteSpace(strOutputTypeIDList))
                //    GetAllIDList();
            }
        }

        private string strOutputTypeName = string.Empty;
        public string OutputTypeName
        {
            get { return strOutputTypeName; }
            set { strOutputTypeName = value; }
        }

        private int _OutputType = -1;
        public int OutputType
        {
            get { return _OutputType; }
            set { _OutputType = value;}
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }

        public OutputTypeControl()
        {
            InitializeComponent();
        }

        public void InitControl(bool bolIsMultiSelect, bool isSale = false)
        {
            if (Globals.OutputTypeCache != null)
            {
                if (isSale)
                {
                    DataView dv = new DataView(Globals.OutputTypeCache);
                    dv.RowFilter = "ISSALE = 1";   // hoặc = TRUE
                    dtbOutputType = dv.ToTable();
                }
                else
                {
                    dtbOutputType = Globals.OutputTypeCache.Copy();
                }
            }
            else
            {
                object[] objKeyword1 = new object[] {
                    "@IsDeleted", 0,
                    "@IsActive", 1,
                    "@KeyWord", string.Empty,
                    "@IsSale", isSale
                };
                new DA.MD.DA_OutputType().SearchData(ref dtbOutputType, objKeyword1);
            }
            gridLookUpEdit1.Properties.DataSource = dtbOutputType;
            gridLookUpEdit1.Properties.ValueMember = "OUTPUTTYPEID";
            gridLookUpEdit1.Properties.DisplayMember = "OUTPUTTYPENAME";
            gridLookUpEdit1.CustomDisplayText += new CustomDisplayTextEventHandler(gridLookUpEdit1_CustomDisplayText);
            gridLookUpEdit1.Properties.PopulateViewColumns();
            gridLookUpEdit1View.OptionsSelection.MultiSelect = bolIsMultiSelect;
            this.IsMultiSelect = bolIsMultiSelect;
            if (IsMultiSelect)
            {
                gridCheckMarksSA = new GridCheckMarksSelection(gridLookUpEdit1.Properties);
                gridCheckMarksSA.SelectionChanged += new GridCheckMarksSelection.SelectionChangedEventHandler(gridCheckMarks_SelectionChanged);
                gridLookUpEdit1.Properties.Tag = gridCheckMarksSA;
            }
            GetAllIDList();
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
                }
                DataRow row = ((DataRowView)f).Row;

                sb.Append(row[gridLookUpEdit1.Properties.DisplayMember]);
                sb2.Append("<" + row[gridLookUpEdit1.Properties.ValueMember] + ">");
            }
            e.DisplayText = sb.ToString();
            this.OutputTypeIDList = sb2.ToString();
            if (string.IsNullOrWhiteSpace(this.OutputTypeIDList))
                GetAllIDList();
        }

        private void GetAllIDList()
        {
            if (dtbOutputType == null)
                return;
            foreach (DataRow row in dtbOutputType.Rows)
            {
                OutputTypeIDList += "<" + row["OUTPUTTYPEID"].ToString() + ">";
            }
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
                this.OutputTypeIDList = sb2.ToString();
                if (string.IsNullOrWhiteSpace(this.OutputTypeIDList))
                    GetAllIDList();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldOutputTypeID = gridLookUpEdit1.OldEditValue == null ? -1 : (int)gridLookUpEdit1.OldEditValue;
            OutputTypeID = (int)gridLookUpEdit1.EditValue;
            if (dtbOutputType != null)
            {
                DataRow[] row = dtbOutputType.Select("OUTPUTTYPEID = " + _OutputTypeID + "");
                if (row.Length > 0)
                {
                    OutputTypeName = Convert.ToString(row[0]["OUTPUTTYPENAME"]);
                    VoucherTypeID = Convert.ToInt32(row[0]["VOUCHERTYPEID"]);
                    if (Convert.ToBoolean(row[0]["ISSALE"])) // XUẤT BÁN
                        OutputType = 1;
                    else if(Convert.ToBoolean(row[0]["ISPROMOTION"])) // Xxuất khuyến mãi
                        OutputType = 2;
                    else if (Convert.ToBoolean(row[0]["ISRETURN"])) // xuất trả
                        OutputType = 3;
                    else if (Convert.ToBoolean(row[0]["ISSTORECHANGE"])) // xuất chuyển
                        OutputType = 4;
                    else if (Convert.ToBoolean(row[0]["ISADJUSTED"])) //xuất dieu chỉnh
                        OutputType = 5;
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}

