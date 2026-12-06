using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Data;
namespace Library.WebCore
{
    [Serializable]
    public class SystemError
    {

        #region Contansts

        private const string UNKNOWN_MODULE = "unknown";

        #endregion

        #region Variables

        private String strTitle = "";
        private String strLink = "";

        public enum ErrorTypes
        {
            No_Error = 0,
            LoadInfo = 1,
            Insert = 2,
            Update = 3,
            Delete = 4,
            SearchData = 5,
            GetData = 6,
            InvalidIV = 7,
            TokenNotExist = 8,
            TokenInvalid = 9,
            CheckData = 10,
            Others = 11,
            UserDefine = 12 ,
            UserMustReLogin  = 13
            // Loại lỗi thông báo đến người dùng
        }

        #endregion

        #region Properties

        public String Title
        {
            get { return strTitle; }
            set { strTitle = value; }
        }

        public String Link
        {
            get { return strLink; }
            set { strLink = value; }
        }

        #endregion

     }
}
