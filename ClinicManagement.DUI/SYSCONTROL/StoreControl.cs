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
    public partial class StoreControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbStore;
        
        GridCheckMarksSelection gridCheckMarksSA;

        private int _StoreID = -1;
        public int StoreID
        {
            get { return _StoreID; }
            set { 
                _StoreID = value;
                if (_StoreID > 0)
                    gridLookUpEdit1.EditValue = _StoreID;
            }
        }

        private string _StoreName;
        public string StoreName
        {
            get { return _StoreName; }
            set { _StoreName = value; }
        }

        private BO.MD.Store _objStore = null;
        public BO.MD.Store objStore
        {
            get { return _objStore; }
            set { _objStore = value; }
        }


        private string _StoreIDList;
        public string StoreIDList
        {
            get { return _StoreIDList; }
            set { _StoreIDList = value; }
        }

        private int _OldStoreID = -1;
        public int OldStoreID
        {
            get { return _OldStoreID; }
            set { _OldStoreID = value; }
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }
        public StoreControl()
        {
            InitializeComponent();
        }

        
        public void InitControl(bool bolIsMultiSelect, bool bolCheckPermission)
        {
            if (Globals.StoreCache != null)
            {
                if (bolCheckPermission)
                {
                    DataRow[] rows = Globals.StoreCache.Select("ISPERMISSION = 1");
                    dtbStore = rows.CopyToDataTable();
                }
                else
                {
                    dtbStore = Globals.StoreCache.Copy();
                }
            }
            else
            {
                object[] objKey = new object[]
                    {
                    "@ISPERMISSION", bolCheckPermission,
                    "@USERID", Globals.Default.objLoginUser.UserID
                    };

                objResultMessage = new ClinicManagement.DA.DA_SystemCore().Store_Cache(ref dtbStore, objKey);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            gridLookUpEdit1.Properties.DataSource = dtbStore;
            gridLookUpEdit1.Properties.ValueMember = "STOREID";
            gridLookUpEdit1.Properties.DisplayMember = "STORENAME";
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
            else if (Globals.Default.objLoginUser != null)
            {
                this.StoreID = Globals.Default.objLoginUser.DefaultStoreID;
            }
            GetAllIDList();
        }

        private void InitStore(DataRow row)
        {
            if (this.objStore == null)
                this.objStore = new BO.MD.Store();
            objStore.StoreID = this.StoreID = Convert.ToInt32(row["STOREID"]);
            objStore.StoreName = this.StoreName = Convert.ToString(row["STORENAME"]);
            objStore.StoreCode = Convert.ToString(row["STORECODE"]);
            objStore.StoreInfo = Convert.ToString(row["STOREINFO"]);
            objStore.StorePhone = Convert.ToString(row["STOREPHONE"]);
            objStore.StoreAddress = Convert.ToString(row["STOREADDRESS"]);
            objStore.ManagerName = Convert.ToString(row["MANAGERNAME"]);
            objStore.ChiefAccountantName = Convert.ToString(row["CHIEFACCOUNTANTNAME"]);
            objStore.CompanyName = Convert.ToString(row["COMPANYNAME"]);
            objStore.TaxID = Convert.ToString(row["TAXID"]);
        }

        private void GetAllIDList()
        {
            if (dtbStore == null)
                return;
            foreach (DataRow row in dtbStore.Rows)
            {
                StoreIDList += "<" + row["STOREID"].ToString() + ">";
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
            this.StoreIDList = sb2.ToString();
            if (string.IsNullOrWhiteSpace(this.StoreIDList))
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
                this.StoreIDList = sb2.ToString();
                if (string.IsNullOrWhiteSpace(this.StoreIDList))
                    GetAllIDList();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldStoreID = gridLookUpEdit1.OldEditValue == null ? -1 : (int)gridLookUpEdit1.OldEditValue;
            if (gridLookUpEdit1.EditValue == null)
            {
                this.StoreID = -1;
                return;
            }

            this.StoreID = (int)gridLookUpEdit1.EditValue;
            if (dtbStore != null)
            {
                DataRow[] row = dtbStore.Select("STOREID = " + _StoreID + "");
                if (row.Length > 0)
                {
                    this.StoreName = Convert.ToString(row[0]["STORENAME"]);
                    this.InitStore(row[0]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}
