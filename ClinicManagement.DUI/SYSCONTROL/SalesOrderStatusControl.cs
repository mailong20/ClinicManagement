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
    public partial class SalesOrderStatusControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbStatus = null;

        private bool bolIsLoad = false;
        public bool IsLoad
        {
            get { return bolIsLoad; }
            set {
                bolIsLoad = value;
                if (bolIsLoad)
                {
                    LoadStatus();
                }
            }
        }

        private int strStatusID = -1;
        public int StatusID
        {
            get
            {
                return strStatusID;
            }
            set
            {
                strStatusID = value;
                lookStatus.EditValue = strStatusID;
            }
        }


        private string strStatusName = string.Empty;
        public string StatusName
        {
            get { return strStatusName; }
            set { strStatusName = value; }
        }

        public SalesOrderStatusControl()
        {
            InitializeComponent();
        }

        private void SalesOrderStatusControl_Load(object sender, EventArgs e)
        {
            if (bolIsLoad)
            {
                LoadStatus();
            }
        }

        private void LoadStatus()
        {
            if (dtbStatus == null)
            {
                dtbStatus = new DataTable();
                dtbStatus.Columns.Add(new DataColumn("STATUSID", typeof(Int32)));
                dtbStatus.Columns.Add(new DataColumn("STATUSNAME", typeof(String)));
            }
            else
                dtbStatus.Clear();


            new DA.DA_SystemCore().ViewSalesOrderStatus_Cache(ref dtbStatus);
            lookStatus.Properties.DataSource = dtbStatus;
            lookStatus.Properties.ValueMember = "STATUSID";
            lookStatus.Properties.DisplayMember = "STATUSNAME";
            lookStatus.EditValue = -1;
        }

        private void lookStatus_EditValueChanged(object sender, EventArgs e)
        {
            StatusID = (int)lookStatus.EditValue;
            if (dtbStatus != null)
            {
                DataRow[] row = dtbStatus.Select("STATUSID = " + strStatusID + "");
                if (row.Length > 0)
                {
                    StatusName = Convert.ToString(row[0]["STATUSNAME"]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}

