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
    public partial class DepartmentControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbDepartment = null;

        private bool bolIsLoad = false;
        public bool IsLoad
        {
            get { return bolIsLoad; }
            set {
                bolIsLoad = value;
                if (bolIsLoad)
                {
                    LoadDepartment();
                }
            }
        }

        private int strDepartmentID = -1;
        public int DepartmentID
        {
            get
            {
                return strDepartmentID;
            }
            set
            {
                strDepartmentID = value;
                lookDepartment.EditValue = strDepartmentID;
            }
        }


        private string strDepartmentName = string.Empty;
        public string DepartmentName
        {
            get { return strDepartmentName; }
            set { strDepartmentName = value; }
        }

        public DepartmentControl()
        {
            InitializeComponent();
        }

        private void DepartmentControl_Load(object sender, EventArgs e)
        {
            if (bolIsLoad)
            {
                LoadDepartment();
            }
        }

        private void LoadDepartment()
        {
            if (dtbDepartment == null)
            {
                dtbDepartment = new DataTable();
                dtbDepartment.Columns.Add(new DataColumn("DEPARTMENTID", typeof(Int32)));
                dtbDepartment.Columns.Add(new DataColumn("DEPARTMENTNAME", typeof(String)));
            }
            else
                dtbDepartment.Clear();


            new DA.DA_SystemCore().ViewDepartment_Cache(ref dtbDepartment);
            lookDepartment.Properties.DataSource = dtbDepartment;
            lookDepartment.Properties.ValueMember = "DEPARTMENTID";
            lookDepartment.Properties.DisplayMember = "DEPARTMENTNAME";
            lookDepartment.EditValue = -1;
        }

        private void lookDepartment_EditValueChanged(object sender, EventArgs e)
        {
            DepartmentID = (int)lookDepartment.EditValue;
            if (dtbDepartment != null)
            {
                DataRow[] row = dtbDepartment.Select("DEPARTMENTID = " + strDepartmentID + "");
                if (row.Length > 0)
                {
                    DepartmentName = Convert.ToString(row[0]["DEPARTMENTNAME"]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}

