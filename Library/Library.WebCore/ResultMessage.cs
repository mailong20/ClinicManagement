using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Library.WebCore
{
    [Serializable]
    public class ResultMessage
    {
        public ResultMessage()
        {

        }

        /// <summary>
        /// Thông tin lỗi trả về, không tách lỗi từ lỗi Database
        /// </summary>
        /// <param name="bolIsError"></param>
        /// <param name="enErrorType"></param>
        /// <param name="strMessage"></param>
        /// <param name="strMessageDetail"></param>
        public ResultMessage(bool bolIsError, SystemError.ErrorTypes enErrorType, String strMessage, String strMessageDetail)
        {
            int i = strMessageDetail.IndexOf("[+") + 2;
            int j = strMessageDetail.IndexOf("+]");
            if (i < j)
            {
                strMessage = strMessageDetail.Substring(i, j - i);
                enErrorType = SystemError.ErrorTypes.UserDefine;
                strMessageDetail = string.Empty;
            }
            this.bolIsError = bolIsError;
            this.enErrorType = enErrorType;
            this.strMessage = strMessage;
            this.strMessageDetail = strMessageDetail;
        }

        /// <summary>
        /// Thông tin lỗi trả về, tách lỗi từ lỗi Database
        /// </summary>
        /// <param name="bolIsError"></param>
        /// <param name="enErrorType"></param>
        /// <param name="strMessage"></param>
        /// <param name="objEx">Lỗi trả về từ Database sẽ được tách ra và trả về</param>
        public ResultMessage(bool bolIsError, SystemError.ErrorTypes enErrorType, String strMessage, Exception objEx)
        {
            int i = objEx.Message.IndexOf("[+") + 2;
            int j = objEx.Message.IndexOf("+]");
            if (i < j)
            {
                strMessage = objEx.Message.Substring(i, j - i);
                enErrorType = SystemError.ErrorTypes.UserDefine;
                strMessageDetail = string.Empty;
            }
            this.bolIsError = bolIsError;
            this.enErrorType = enErrorType;
            this.strMessage = strMessage;
            this.strMessageDetail = objEx.ToString();
        }

        private bool bolIsError = false;
        private SystemError.ErrorTypes enErrorType;
        private String strMessage = string.Empty;
        private String strMessageDetail = string.Empty;

        public bool IsError
        {
            get { return bolIsError; }
            set { bolIsError = value; }
        }

        public SystemError.ErrorTypes ErrorType
        {
            get { return enErrorType; }
            set { enErrorType = value; }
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
    }
}
