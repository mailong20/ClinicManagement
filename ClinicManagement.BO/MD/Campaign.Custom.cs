using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClinicManagement.BO.MD
{
    public partial class Campaign
    {
        #region Member Variables
        private List<CampaignDetail> _lstCampaignDetail = null;

        #endregion

        #region Properties
        public List<CampaignDetail> CampaignDetailList
        {
            get { return _lstCampaignDetail; }
            set { _lstCampaignDetail = value; }
        }

        
        #endregion

        #region Column Names


        #endregion


    }
}
