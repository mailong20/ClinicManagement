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
    public partial class VoucherTypeControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbVoucherType = null;
        GridCheckMarksSelection gridCheckMarksSA;


        private int _VoucherTypeID = -1;
        public int VoucherTypeID
        {
            get { return _VoucherTypeID; }
            set
            {
                _VoucherTypeID = value;
                if (_VoucherTypeID > 0)
                    gridLookUpEdit1.EditValue = _VoucherTypeID;
            }
        }

        private int _OldVoucherTypeID = -1;
        public int OldVoucherTypeID
        {
            get { return _OldVoucherTypeID; }
            set
            {
                _OldVoucherTypeID = value;
            }
        }

        
        private string strVoucherTypeIDList = string.Empty;
        public string VoucherTypeIDList
        {
            get { return strVoucherTypeIDList; }
            set
            {
                strVoucherTypeIDList = value;
            }
        }

        private string strVoucherTypeName = string.Empty;
        public string VoucherTypeName
        {
            get { return strVoucherTypeName; }
            set { strVoucherTypeName = value; }
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }

        public VoucherTypeControl()
        {
            InitializeComponent();
        }

        public void InitControl(int IsSpend, bool bolIsMultiSelect)
        {
            if (Globals.VoucherTypeCache != null)
            {
                if (IsSpend == 0)
                    dtbVoucherType = Globals.VoucherTypeCache.Copy();
                else
                {
                    dtbVoucherType = Globals.VoucherTypeCache.Select("ISSPEND = " + IsSpend.ToString()).CopyToDataTable();
                }
            }
            else
            {
                object[] objKeyword1 = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty,
                "@IsSpend", IsSpend
            };
                new DA.MD.DA_VoucherType().SearchData(ref dtbVoucherType, objKeyword1);
            }
            gridLookUpEdit1.Properties.DataSource = dtbVoucherType;
            gridLookUpEdit1.Properties.ValueMember = "VOUCHERTYPEID";
            gridLookUpEdit1.Properties.DisplayMember = "VOUCHERTYPENAME";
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
            else
            {
                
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
            this.VoucherTypeIDList = sb2.ToString();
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
                this.VoucherTypeIDList = sb2.ToString();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldVoucherTypeID = gridLookUpEdit1.OldEditValue == null ? -1 : (int)gridLookUpEdit1.OldEditValue;

            VoucherTypeID = (int)gridLookUpEdit1.EditValue;
            if (dtbVoucherType != null)
            {
                DataRow[] row = dtbVoucherType.Select("VOUCHERTYPEID = " + _VoucherTypeID + "");
                if (row.Length > 0)
                {
                    VoucherTypeName = Convert.ToString(row[0]["VOUCHERTYPENAME"]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}