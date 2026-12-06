using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data;
namespace Library.AppCore.Other
{
    public class ConvertObject
    {

        /// <summary>
        /// Định dạng text
        /// </summary>
        /// <param name="strText">nguyễn văn a</param>
        /// <returns>Nguyễn Văn A</returns>
        public static String UpperCaseWord(String strText)
        {
            String strTemp = string.Empty;
            StringBuilder arrResult = new StringBuilder();
            String[] arrTemp = new String[] { };
            arrTemp = strText.Split(' ');
            for (int i = 0; i < arrTemp.Length; i++)
            {
                strTemp = arrTemp[i].Trim();
                if (strTemp.Length > 0)
                {
                    arrResult.Append(strTemp.Substring(0, 1).ToUpper());
                    if (strTemp.Length > 1)
                        arrResult.Append(strTemp.Substring(1, strTemp.Length - 1));
                    arrResult.Append(" ");
                }
            }
            return arrResult.ToString().Trim();
        }
        /// <summary>
        /// Đọc chuỗi tham số truyền vào form
        /// </summary>
        /// <param name="strParam">Chuỗi tham số dạng "Key1=Value1&Key2=Value2"</param>
        /// <returns>Hastable = {Key1-Value1;Key2-Value2}</returns>
        public static Hashtable ConvertTagFormToHashtable(String strTagForm)
        {
            Hashtable hst = new Hashtable();
            String[] strArr = strTagForm.Split('&');

            foreach (String str in strArr)
            {
                String[] strVar = str.Split('=');

                try
                {
                    hst.Add(strVar[0].Trim(), strVar[1].Trim());
                }
                catch
                {
                }
            }
            return hst;
        }
        /// <summary>
        /// Chuyển chuỗi ID dạng '<><>' thành dạng '(,)'
        /// </summary>
        /// <param name="strList"></param>
        /// <returns></returns>
        public static String ConvertIDListBracesToParentheses(String strList)
        {
            if (!strList.Contains(">"))
                return strList;
            string strResult = strList.Replace(">", ",").Replace("<", string.Empty);
            return "(" + strResult.Remove(strResult.Length - 1, 1) + ")";
        }
        /// <summary>
        /// Chuyển đổi ID của Table về dạng (,)
        /// </summary>
        /// <param name="dtbSource">Dữ liệu</param>
        /// <param name="strColumnName">Tên cột</param>
        /// <returns></returns>
        public static string ConvertTableToIDListParentheses(DataTable dtbSource, string strColumnName)
        {
            if (dtbSource == null || dtbSource.Rows.Count < 1)
                return string.Empty;
            StringBuilder arrResult = new StringBuilder();
            foreach (DataRow objRow in dtbSource.Rows)
            {
                if (arrResult.Length > 0)
                    arrResult.Append(",");
                arrResult.Append(objRow[strColumnName].ToString());
            }
            return "(" + arrResult.ToString() + ")";
        }
        /// <summary>
        /// Chuyển đổi ID của Table về dạng <><>
        /// </summary>
        /// <param name="dtbSource">Dữ liệu</param>
        /// <param name="strColumnName">Tên cột</param>
        /// <returns></returns>
        public static string ConvertTableToIDListBraces(DataTable dtbSource, string strColumnName)
        {
            if (dtbSource == null || dtbSource.Rows.Count < 1)
                return string.Empty;
            StringBuilder arrResult = new StringBuilder();
            foreach (DataRow objRow in dtbSource.Rows)
            {
                arrResult.Append("<" + objRow[strColumnName].ToString() + ">");
            }
            return arrResult.ToString();
        }
        /// <summary>
        /// Chuyển text sang định dạng barcode (Lấy chuỗi text đầu tiên tìm thấy, được nhận biết bởi khoảng trắng)
        /// </summary>
        /// <param name="strText">Chuỗi cần chuyển</param>
        /// <returns></returns>
        public static string ConvertTextToBarcode(string strText)
        {
            if (string.IsNullOrEmpty(strText))
                return string.Empty;
            string[] split = strText.Trim().Replace("'", string.Empty).Split(' ');
            if (split.Length < 1)
                return string.Empty;
            return split[0].Trim();
        }
    }
}
