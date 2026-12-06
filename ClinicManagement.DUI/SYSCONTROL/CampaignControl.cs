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
    public partial class CampaignControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        private DataTable dtbCampaign = null;

        private bool bolIsLoad = false;
        public bool IsLoad
        {
            get { return bolIsLoad; }
            set {
                bolIsLoad = value;
                if (bolIsLoad)
                {
                    LoadCampaign();
                }
            }
        }

        private int strCampaignID = -1;
        public int CampaignID
        {
            get
            {
                return strCampaignID;
            }
            set
            {
                strCampaignID = value;
                lookCampaign.EditValue = strCampaignID;
            }
        }


        private string strCampaignName = string.Empty;
        public string CampaignName
        {
            get { return strCampaignName; }
            set { strCampaignName = value; }
        }

        public CampaignControl()
        {
            InitializeComponent();
        }

        private void CampaignControl_Load(object sender, EventArgs e)
        {
            if (bolIsLoad)
            {
                LoadCampaign();
            }
        }

        private void LoadCampaign()
        {
            if (dtbCampaign == null)
            {
                dtbCampaign = new DataTable();
                dtbCampaign.Columns.Add(new DataColumn("CAMPAIGNID", typeof(Int32)));
                dtbCampaign.Columns.Add(new DataColumn("CAMPAIGNNAME", typeof(String)));
            }
            else
                dtbCampaign.Clear();

            object[] objKeyword1 = new object[] {
                "@IsDeleted", 0,
                "@IsActive", -1,
                "@KeyWord", string.Empty
            };

            new DA.MD.DA_Campaign().SearchData(ref dtbCampaign, objKeyword1);
            lookCampaign.Properties.DataSource = dtbCampaign;
            lookCampaign.Properties.ValueMember = "CAMPAIGNID";
            lookCampaign.Properties.DisplayMember = "CAMPAIGNNAME";
            //lookCampaign.EditValue = -1;
        }

        private void lookCampaign_EditValueChanged(object sender, EventArgs e)
        {
            CampaignID = (int)lookCampaign.EditValue;
            if (dtbCampaign != null)
            {
                DataRow[] row = dtbCampaign.Select("CAMPAIGNID = " + strCampaignID + "");
                if (row.Length > 0)
                {
                    CampaignName = Convert.ToString(row[0]["CAMPAIGNNAME"]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}

