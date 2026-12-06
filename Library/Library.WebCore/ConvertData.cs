using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;

namespace Library.WebCore
{
    public class ConvertData
    {
        public static String ConvertIntListToString(List<int> lstInt)
        {
            String strResult = "";
            foreach (int intItem in lstInt)
            {
                strResult += intItem.ToString() + ",";
            }
            if (strResult.Length > 0)
                strResult = strResult.Substring(0, strResult.Length - 1);
            return strResult;
        }

        public static String ConvertStringListToString(List<String> lstString)
        {
            String strResult = "";
            foreach (String strItem in lstString)
            {
                strResult += strItem.Trim() + ",";
            }
            if (strResult.Length > 0)
                strResult = strResult.Substring(0, strResult.Length - 1);
            return strResult;
        }

        public static DateTime ConvertStrToDateTime(String strDateTimeStr)
        {
            return ConvertStrToDateTime(strDateTimeStr, "vi-VN");
        }

        public static DateTime ConvertStrToDateTime(String strDateTimeStr, String strCultureName)
        {
            CultureInfo objCultureInfo = new CultureInfo(strCultureName);
            return ConvertStrToDateTime(strDateTimeStr, objCultureInfo);
        }

        public static DateTime ConvertStrToDateTime(String strDateTimeStr, CultureInfo objCultureInfo)
        {
            return Convert.ToDateTime(strDateTimeStr, objCultureInfo.DateTimeFormat);
        }

    }
}
