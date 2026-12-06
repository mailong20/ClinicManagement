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
    public partial class InputTypeControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbInputType = null;
        GridCheckMarksSelection gridCheckMarksSA;
        

        private int _InputTypeID = -1;
        public int InputTypeID
        {
            get { return _InputTypeID; }
            set
            {
                _InputTypeID = value;
                if (_InputTypeID > 0)
                    gridLookUpEdit1.EditValue = _InputTypeID;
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

        private int _OldInputTypeID = -1;
        public int OldInputTypeID
        {
            get { return _OldInputTypeID; }
            set
            {
                _OldInputTypeID = value;
            }
        }

        private string strInputTypeIDList = string.Empty;
        public string InputTypeIDList
        {
            get { return strInputTypeIDList;}
            set
            {
                strInputTypeIDList = value;
                //if (string.IsNullOrWhiteSpace(strInputTypeIDList))
                //    GetAllIDList();
            }
        }

        private string strInputTypeName = string.Empty;
        public string InputTypeName
        {
            get { return strInputTypeName; }
            set { strInputTypeName = value; }
        }

        private int _InputType = -1;
        public int InputType
        {
            get { return _InputType; }
            set { _InputType = value;}
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }

        public InputTypeControl()
        {
            InitializeComponent();
        }

        public void InitControl(bool bolIsMultiSelect)
        {
            if (Globals.InputTypeCache != null)
            {
                dtbInputType = Globals.InputTypeCache.Copy();
            }
            else
            {
                object[] objKeyword1 = new object[] {
                    "@IsDeleted", 0,
                    "@IsActive", 1,
                    "@KeyWord", string.Empty
                };
                new DA.MD.DA_InputType().SearchData(ref dtbInputType, objKeyword1);
            }
            gridLookUpEdit1.Properties.DataSource = dtbInputType;
            gridLookUpEdit1.Properties.ValueMember = "INPUTTYPEID";
            gridLookUpEdit1.Properties.DisplayMember = "INPUTTYPENAME";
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

            GetAllIDList();
        }

        private void GetAllIDList()
        {
            if (dtbInputType == null)
                return;
            foreach (DataRow row in dtbInputType.Rows)
            {
                InputTypeIDList += "<" + row["INPUTTYPEID"].ToString() + ">";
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
            this.InputTypeIDList = sb2.ToString();
            if (string.IsNullOrWhiteSpace(this.InputTypeIDList))
                GetAllIDList();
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
                this.InputTypeIDList = sb2.ToString();
                if (string.IsNullOrWhiteSpace(this.InputTypeIDList))
                    GetAllIDList();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldInputTypeID = gridLookUpEdit1.OldEditValue == null ? -1 : (int)gridLookUpEdit1.OldEditValue;
            InputTypeID = (int)gridLookUpEdit1.EditValue;
            if (dtbInputType != null)
            {
                DataRow[] row = dtbInputType.Select("INPUTTYPEID = " + _InputTypeID + "");
                if (row.Length > 0)
                {
                    InputTypeName = Convert.ToString(row[0]["INPUTTYPENAME"]);
                    VoucherTypeID = Convert.ToInt32(row[0]["VOUCHERTYPEID"]);
                    if (Convert.ToBoolean(row[0]["ISINPUTNEW"])) // phieu nhập kho tu nha cung cap
                        InputType = 1;
                    else if(Convert.ToBoolean(row[0]["ISRETURN"])) // nhập trả 
                        InputType = 2;
                    else if (Convert.ToBoolean(row[0]["ISSTORECHANGE"])) // nhập chuyển kho
                        InputType = 3;
                    else if (Convert.ToBoolean(row[0]["ISPROMOTION"])) // nhập hàng khuyến mãi
                        InputType = 4;
                    else if (Convert.ToBoolean(row[0]["ISADJUSTED"])) // nhập dieu chỉnh
                        InputType = 5;
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}

