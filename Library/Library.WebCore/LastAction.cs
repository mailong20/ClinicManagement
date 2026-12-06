using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Library.WebCore
{
    [Serializable]
    public class LastAction
    {
        private String strActionName = "";
        private DateTime dtmActionTime = DateTime.Now;
        private String strLoginLogID = "";
        private String strUserHostAddress = "";

        public String ActionName
        {
            get { return strActionName; }
            set { strActionName = value; }
        }
      
        public DateTime ActionTime
        {
            get { return dtmActionTime; }
            set { dtmActionTime = value; }
        }

        public String LoginLogID
        {
            get { return strLoginLogID; }
            set { strLoginLogID = value; }
        }

        public String UserHostAddress
        {
            get { return strUserHostAddress; }
            set { strUserHostAddress = value; }
        }

        public LastAction()
        {

        }

        public LastAction(String strActionName, DateTime dtmActionTime, String strLoginLogID, String strUserHostAddress)
        {
            this.strActionName = strActionName;
            this.dtmActionTime = dtmActionTime;
            this.strLoginLogID = strLoginLogID;
            this.strUserHostAddress = strUserHostAddress;
        }
        
    }
}
