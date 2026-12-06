using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Library.AppCore
{
    /// <summary>
    /// Created by  :   Trương Trung Lợi
    /// Date        :   07/08/2012
    /// Desc        :   Lớp đối tượng kết quả trả về khi thực hiện một hành động gì đó
    /// </summary>
    public class ResultMessageApp
    {
        #region Variable
        private bool bolIsError = false;
        private int intErrorType = 0;
        private String strMessage = string.Empty;
        private String strMessageDetail = string.Empty;
        #endregion
        #region Property
        public bool IsError
        {
            get { return bolIsError; }
            set { bolIsError = value; }
        }

        public int ErrorType
        {
            get { return intErrorType; }
            set { intErrorType = value; }
        }

        public String Message
        {
            get { return strMessage; }
            set { strMessage = value; }
        }

        public String MessageDetail
        {
            get { return strMessageDetail; }
            set { strMessageDetail = value; }
        }
        #endregion
        #region Constructor
        public ResultMessageApp() :
            this(false, 0, string.Empty, string.Empty)
        {

        }
        public ResultMessageApp(bool bolIsError, int intErrorType, String strMessage, String strMessageDetail)
        {
            this.bolIsError = bolIsError;
            this.intErrorType = intErrorType;
            this.strMessage = strMessage;
            this.strMessageDetail = strMessageDetail;
        }
        #endregion
    }
}
