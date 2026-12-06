using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ClinicManagement.DUI.SYSCONTROL
{
    public partial class VatTypeControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;

        private DataTable dtbVatType = null;

        private bool bolIsLoad = false;
        public bool IsLoad
        {
            get { return bolIsLoad; }
            set {
                bolIsLoad = value;
                if (bolIsLoad)
                {
                    LoadVatType();
                }
            }
        }

        private int intVatTypeID = -1;
        public int VatTypeID
        {
            get
            {
                return intVatTypeID;
            }
            set
            {
                intVatTypeID = value;
                lookVatType.EditValue = intVatTypeID;
            }
        }

        private int intVAT = 0;
        public int VAT
        {
            get { return intVAT; }
            set { intVAT = value; }
        }


        private string strVatTypeName = string.Empty;
        public string VatTypeName
        {
            get { return strVatTypeName; }
            set { strVatTypeName = value; }
        }

        public VatTypeControl()
        {
            InitializeComponent();
        }

        private void VatTypeControl_Load(object sender, EventArgs e)
        {
            if (bolIsLoad)
            {
                LoadVatType();
            }
        }

        private void LoadVatType()
        {
            if (Globals.VATTypeCache != null)
                dtbVatType = Globals.VATTypeCache.Copy();
            else
            {
                if (dtbVatType == null)
                {
                    dtbVatType = new DataTable();
                    dtbVatType.Columns.Add(new DataColumn("VATTYPEID", typeof(Int32)));
                    dtbVatType.Columns.Add(new DataColumn("VATTYPENAME", typeof(String)));
                    dtbVatType.Columns.Add(new DataColumn("VAT", typeof(Int32)));
                }
                else
                    dtbVatType.Clear();

                new DA.DA_SystemCore().ViewVatType_Cache(ref dtbVatType);
            }

            lookVatType.Properties.DataSource = dtbVatType;
            lookVatType.Properties.ValueMember = "VATTYPEID";
            lookVatType.Properties.DisplayMember = "VATTYPENAME";
            lookVatType.EditValue = -1;
        }

        private void lookVatType_EditValueChanged(object sender, EventArgs e)
        {
            VatTypeID = (int)lookVatType.EditValue;
            if (dtbVatType != null)
            {
                DataRow[] row = dtbVatType.Select("VATTYPEID = " + intVatTypeID);
                if (row.Length > 0)
                {
                    VAT = Convert.ToInt32(row[0]["VAT"]);
                    VatTypeName = Convert.ToString(row[0]["VATTYPENAME"]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}

