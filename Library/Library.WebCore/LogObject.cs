using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Library.WebCore
{
    public class LogObject
    {
        private string strUserHostAddress = string.Empty;
        private string strCertificateString = string.Empty;
        private string strLoginLogID = string.Empty;        
        public string UserHostAddress
        {
            get { return strUserHostAddress; }
            set { strUserHostAddress = value; }
        }        
        public string CertificateString
        {
            get { return strCertificateString; }
            set { strCertificateString = value; }
        }
        public string LoginLogID
        {
            get { return strLoginLogID; }
            set { strLoginLogID = value; }
        }
    }
}
