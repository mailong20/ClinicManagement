using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace Library.AppCore
{
    public class CheckError
    {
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
            UserDefine = 12,
            UserMustReLogin = 13
            // Loại lỗi thông báo đến người dùng
        }
        private static bool bolWarning = false;
   
        public static string GetErrorTypeString(int intErrorType)
        {
            if (intErrorType == (int)ErrorTypes.InvalidIV)
                return "InvalidIV";
            else if (intErrorType == (int)ErrorTypes.TokenInvalid)
                return "TokenInvalid";
            else if (intErrorType == (int)ErrorTypes.TokenNotExist)
                return "TokenNotExist";
            return string.Empty;
        }
    }
}
