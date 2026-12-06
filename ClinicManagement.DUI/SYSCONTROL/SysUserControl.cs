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
    public partial class SysUserControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbUser;

        GridCheckMarksSelection gridCheckMarksSA;

        private int _UserID = -1;
        public int UserID
        {
            get { return _UserID; }
            set
            {
                _UserID = value;
                if (_UserID > 0)
                    gridLookUpEdit1.EditValue = _UserID;
            }
        }

        private string _UserName;
        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }

        private string _FullName;
        public string FullName
        {
            get { return _FullName; }
            set { _FullName = value; }
        }

        private BO.SYS.User _objUser = null;
        public BO.SYS.User objUser
        {
            get { return _objUser; }
            set { _objUser = value; }
        }


        private string _UserIDList;
        public string UserIDList
        {
            get { return _UserIDList; }
            set { _UserIDList = value; }
        }

        private int _OldUserID = -1;
        public int OldUserID
        {
            get { return _OldUserID; }
            set { _OldUserID = value; }
        }

        private int _intStoreID = -1;
        public int StoreID
        {
            get { return _intStoreID; }
            set { 
                _intStoreID = value; 
            }
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }
        public SysUserControl()
        {
            InitializeComponent();
        }


        public void InitControl(bool bolIsMultiSelect, bool bolCheckPermission, bool bolDefaultSelected = true)
        {

            if (Globals.UserStoreCache != null && StoreID > 0)
                dtbUser = Globals.UserStoreCache.Select("STOREID = " + StoreID.ToString()).CopyToDataTable();
            else if (Globals.UserCache != null)
                dtbUser = Globals.UserCache.Copy();
            else
            {
                objResultMessage = new ClinicManagement.DA.DA_SystemCore().SysUser_Cache(ref dtbUser, StoreID > 0 ? StoreID :-1);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }

            gridLookUpEdit1.Properties.DataSource = dtbUser;
            gridLookUpEdit1.Properties.ValueMember = "USERID";
            gridLookUpEdit1.Properties.DisplayMember = "FULLNAME";
            gridLookUpEdit1.CustomDisplayText += new CustomDisplayTextEventHandler(gridLookUpEdit1_CustomDisplayText);
            gridLookUpEdit1.Properties.PopulateViewColumns();
            this.IsMultiSelect = bolIsMultiSelect;
            gridLookUpEdit1View.OptionsSelection.MultiSelect = bolIsMultiSelect;
            if (bolIsMultiSelect)
            {
                gridCheckMarksSA = new GridCheckMarksSelection(gridLookUpEdit1.Properties);
                gridCheckMarksSA.SelectionChanged += new GridCheckMarksSelection.SelectionChangedEventHandler(gridCheckMarks_SelectionChanged);
                gridLookUpEdit1.Properties.Tag = gridCheckMarksSA;
            }
            else if (Globals.Default.objLoginUser != null && bolDefaultSelected)
            {
                this.UserID = Globals.Default.objLoginUser.UserID;
            }
            GetAllIDList();
        }

        private void InitUser(DataRow row)
        {
            if (this.objUser == null)
                this.objUser = new BO.SYS.User();
            objUser.UserID = this.UserID = Convert.ToInt32(row["USERID"]);
            objUser.UserName = this.UserName = Convert.ToString(row["USERNAME"]);
            objUser.FullName = Convert.ToString(row["FULLNAME"]);
            objUser.PhoneNumber = Convert.ToString(row["PHONENUMBER"]);
        }

        private void GetAllIDList()
        {
            if (dtbUser == null)
                return;
            foreach (DataRow row in dtbUser.Rows)
            {
                UserIDList += "<" + row["USERID"].ToString() + ">";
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
            this.UserIDList = sb2.ToString();
            if (string.IsNullOrWhiteSpace(this.UserIDList))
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
                    }
                    DataRow row = ((DataRowView)f).Row;
                    sb.Append(row[gridLookUpEdit1.Properties.DisplayMember]);
                    sb2.Append("<" + row[gridLookUpEdit1.Properties.ValueMember] + ">");
                }
                (ActiveControl as GridLookUpEdit).Text = sb.ToString();
                this.UserIDList = sb2.ToString();
                if (string.IsNullOrWhiteSpace(this.UserIDList))
                    GetAllIDList();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldUserID = gridLookUpEdit1.OldEditValue == null || gridLookUpEdit1.OldEditValue.ToString() == "" ? -1 : (int)gridLookUpEdit1.OldEditValue;
            if (gridLookUpEdit1.EditValue == null)
            {
                this.UserID = -1;
                return;
            }

            this.UserID = (int)gridLookUpEdit1.EditValue;
            if (dtbUser != null)
            {
                DataRow[] row = dtbUser.Select("USERID = " + _UserID + "");
                if (row.Length > 0)
                {
                    this.UserName = Convert.ToString(row[0]["USERNAME"]);
                    this.FullName = Convert.ToString(row[0]["FULLNAME"]);
                    this.InitUser(row[0]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}
