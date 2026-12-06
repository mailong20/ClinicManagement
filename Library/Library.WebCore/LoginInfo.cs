using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Library.WebCore
{
    public class LoginInfo
    {
        private String strLoginLogID = "";
        private String strUserName = "";
        private String strFullName = "";
        private String strStoreName = "";
        private String strUserHostAddress = "";
        private String strComputerName = "";
        private bool bolIsExist = false;

       

        public String LoginLogID
        {
            get { return strLoginLogID; }
            set { strLoginLogID = value; }
        }
        
        public String UserName
        {
            get { return strUserName; }
            set { strUserName = value; }
        }
        
        public String FullName
        {
            get { return strFullName; }
            set { strFullName = value; }
        }
       
        public String StoreName
        {
            get { return strStoreName; }
            set { strStoreName = value; }
        }
        
        public String UserHostAddress
        {
            get { return strUserHostAddress; }
            set { strUserHostAddress = value; }
        }
        

        public String ComputerName
        {
            get { return strComputerName; }
            set { strComputerName = value; }
        }

        public bool IsExist
        {
            get { return bolIsExist; }
            set { bolIsExist = value; }
        }
    }
}
