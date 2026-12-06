using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Library.WebCore
{
    public class AuthenticateResult
    {
        private bool bolIsError = false;
        private String strErrorMessage = "";
        private String strTokenString = "";

        private String strUserName = "";		// Tên đăng nhập
        private String strFullName = "";		// Họ tên
        private int intFunctionID = 0;		// Chức vụ
        private String strFunction = "";		// Chức vụ
        private int intDepartmentID = 0;		// Mã phòng ban
        private String strDepartment = "";		// Tên phòng ban
        private string strAddress = "";		// Địa chỉ
        private string strPhoneNumber = "";		// Số điện thoại
        private int intReviewLevelID = 0;		// Mã mức độ duyệt
        private String strLoginLogID = "";       //Mã ghi nhận thông tin login tương ứng
        private int intSecurityLevelID = 0;
        private int intPositionID = 0;
        private String strPositionName = "";
        private String strDefaultPictureURL = "";
        private bool bolIsUseETokenDevice = false;
        private String strETokenDeviceEmail = "";
        private bool bolIsCheckVersion = true;
        private bool bolIsUpdateVersionByFTP = false;

        public bool IsError
        {
            get { return bolIsError; }
            set { bolIsError = value; }
        }

        public String ErrorMessage
        {
            get { return strErrorMessage; }
            set { strErrorMessage = value; }
        }

        public String TokenString
        {
            get { return strTokenString; }
            set { strTokenString = value; }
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

        public String Function
        {
            get { return strFunction; }
            set { strFunction = value; }
        }



        public String Department
        {
            get { return strDepartment; }
            set { strDepartment = value; }
        }

        public int DepartmentID
        {
            get { return intDepartmentID; }
            set { intDepartmentID = value; }
        }

        public string Address
        {
            get { return strAddress; }
            set { strAddress = value; }
        }

        public int FunctionID
        {
            get { return intFunctionID; }
            set { intFunctionID = value; }
        }

        public string PhoneNumber
        {
            get { return strPhoneNumber; }
            set { strPhoneNumber = value; }
        }

        public int ReviewLevelID
        {
            get { return intReviewLevelID; }
            set { intReviewLevelID = value; }
        }

        public String LoginLogID
        {
            get { return strLoginLogID; }
            set { strLoginLogID = value; }
        }

        public int SecurityLevelID
        {
            get { return intSecurityLevelID; }
            set { intSecurityLevelID = value; }
        }

        public int PositionID
        {
            get { return intPositionID; }
            set { intPositionID = value; }
        }


        public String PositionName
        {
            get { return strPositionName; }
            set { strPositionName = value; }
        }

        public String DefaultPictureURL
        {
            get { return strDefaultPictureURL; }
            set { strDefaultPictureURL = value; }
        }

        public bool IsUseETokenDevice
        {
            get { return bolIsUseETokenDevice; }
            set { bolIsUseETokenDevice = value; }
        }


        public String ETokenDeviceEmail
        {
            get { return strETokenDeviceEmail; }
            set { strETokenDeviceEmail = value; }
        }

        public bool IsCheckVersion
        {
            get { return bolIsCheckVersion; }
            set { bolIsCheckVersion = value; }
        }

        public bool IsUpdateVersionByFTP
        {
            get { return bolIsUpdateVersionByFTP; }
            set { bolIsUpdateVersionByFTP = value; }
        }
    }
}
