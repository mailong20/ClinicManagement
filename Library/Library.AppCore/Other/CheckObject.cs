using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;
namespace Library.AppCore.Other
{
    public class CheckObject
    {
        public static bool CheckProductID(String strProductID)
        {
            string strExp = @"[a-zA-Z0-9]{" + strProductID.Length.ToString() + "}";
            return Regex.IsMatch(strProductID, strExp, RegexOptions.IgnoreCase);
        }
        /// <summary>
        /// Kiểm tra chuỗi IMEI có đúng định dạng hay không
        /// </summary>
        /// <param name="strIMEI"></param>
        /// <returns></returns>
        public static bool CheckIMEI(String strIMEI)
        {
            string strExp = @"[a-zA-Z0-9=\.\-\/\$\+\*\#\&\%]{" + strIMEI.Length.ToString() + "}";
            return Regex.IsMatch(strIMEI, strExp, RegexOptions.IgnoreCase);
        }
        /// <summary>
        /// Kiểm tra chuỗi IMEI có đúng định dạng hay không
        /// </summary>
        /// <param name="strIMEI"></param>
        /// <param name="strPattern"></param>
        /// <returns></returns>
        public static bool CheckIMEI(String strIMEI, String strPattern)
        {
            return Regex.IsMatch(strIMEI, strPattern, RegexOptions.IgnoreCase);
        }
        /// <summary>
        /// Kiểm tra mã số thuế có hợp lệ không
        /// </summary>
        /// <param name="strTax"></param>
        /// <returns></returns>
        public static bool CheckTaxCode(String strTax)
        {
            int ktr = 0;

            try
            {
                ktr += Convert.ToInt32(strTax.Substring(0, 1)) * 31 + Convert.ToInt32(strTax.Substring(1, 1)) * 29 + Convert.ToInt32(strTax.Substring(2, 1)) * 23;
                ktr += Convert.ToInt32(strTax.Substring(3, 1)) * 19 + Convert.ToInt32(strTax.Substring(4, 1)) * 17 + Convert.ToInt32(strTax.Substring(5, 1)) * 13;
                ktr += Convert.ToInt32(strTax.Substring(6, 1)) * 7 + Convert.ToInt32(strTax.Substring(7, 1)) * 5 + Convert.ToInt32(strTax.Substring(8, 1)) * 3;
                ktr = 10 - Convert.ToInt32(ktr) % 11;
                return (ktr - Convert.ToInt32(strTax.Substring(9, 1))) == 0;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// Kiểm tra có phải là số
        /// </summary>
        /// <param name="strNumber">chuỗi được kiểm tra</param>
        /// <returns></returns>
        public static bool CheckIsNumber(String strNumber)
        {
            string strExp = "[0-9]{" + strNumber.Length.ToString() + "}";
            return Regex.IsMatch(strNumber, strExp);
        }


        /// <summary>
        /// Kiểm tra số điện thoại
        /// </summary>
        /// <param name="strPhoneNumber">Số điện thoại</param>
        /// <returns></returns>
        public static string CheckPhoneNumber(string strPhoneNumber)
        {
            return CheckPhoneNumber(strPhoneNumber, true);
        }
        /// <summary>
        /// Kiểm tra số điện thoại
        /// </summary>
        /// <param name="strPhoneNumber">Số điện thoại</param>
        /// <param name="bolIsAllowNull">Cho phép null hay không?</param>
        /// <returns></returns>
        public static string CheckPhoneNumber(string strPhoneNumber, bool bolIsAllowNull)
        {
            string strPhoneNumberCorrect = string.Empty;
            return CheckPhoneNumber(strPhoneNumber, bolIsAllowNull, ref strPhoneNumberCorrect);
        }
        /// <summary>
        /// Kiểm tra số điện thoại
        /// </summary>
        /// <param name="strPhoneNumber">Số điện thoại</param>
        /// <param name="bolIsAllowNull">Cho phép null hay không?</param>
        /// <param name="strPhoneNumberCorrect">Số điện thoại đúng (trả về)</param>
        /// <returns></returns>
        public static string CheckPhoneNumber(string strPhoneNumber, bool bolIsAllowNull, ref string strPhoneNumberCorrect)
        {
            return CheckPhoneNumber(strPhoneNumber, bolIsAllowNull, ref strPhoneNumberCorrect, false);
        }

        /// <summary>
        /// Định dạng số điện thoại theo dạng chuẩn 0901234567
        /// </summary>
        /// <param name="strPhoneNumber">0901-234-567</param>
        /// <returns></returns>
        public static string ConvertPhoneNumber(string strPhoneNumber)
        {
            return strPhoneNumber.Replace("-", string.Empty).Trim();
        }
        /// <summary>
        /// Kiểm tra số điện thoại
        /// </summary>
        /// <param name="strPhoneNumber">Số điện thoại</param>
        /// <param name="bolIsAllowNull">Cho phép null hay không?</param>
        /// <param name="strPhoneNumberCorrect">Số điện thoại đúng (trả về)</param>
        /// <param name="bolIsAllowLandLine">Là số điện thoại cố định hay không</param>
        /// <returns></returns>
        public static string CheckPhoneNumber(string strPhoneNumber, bool bolIsAllowNull, ref string strPhoneNumberCorrect, bool bolIsAllowLandLine)
        {
            string strMessageNotExist = "Đầu số điện thoại di động không thuộc khai báo của nhà mạng";
            string strPhoneCorrect = ConvertPhoneNumber(strPhoneNumber);
            try
            {
                if (string.IsNullOrEmpty(strPhoneCorrect))
                {
                    if (bolIsAllowNull)
                    {
                        return string.Empty;
                    }
                    else
                    {
                        return "Vui lòng nhập số điện thoại";
                    }
                }
                if (!CheckIsNumber(strPhoneCorrect))
                {
                    return "Số điện thoại phải là chữ số";
                }
                if (strPhoneCorrect.Length < 10 || strPhoneCorrect.Length > 11)
                {
                    return "Số điện thoại phải chứa 10 hoặc 11 số";
                }
                if (!bolIsAllowLandLine)
                {
                    string strPrefix = string.Empty;
                    string strMessageExistButError11 = "Đầu số điện thoại di động này phải nhập đủ 11 số";
                    string strMessageExistButError10 = "Đầu số điện thoại di động này phải nhập đủ 10 số";
                    strPrefix = strPhoneCorrect.Substring(0, 3);
                    if (Globals.PhoneNumberPrefixList.Contains(strPrefix) && strPhoneCorrect.Length == 10)
                    {
                        return string.Empty;
                    }
                    strPrefix = strPhoneCorrect.Substring(0, 4);
                    if (Globals.PhoneNumberPrefixList.Contains(strPrefix) && strPhoneCorrect.Length == 11)
                    {
                        return string.Empty;
                    }
                    //if (strPhoneCorrect.Length == 10)
                    //{
                    //    strPrefix = strPhoneCorrect.Substring(0, 4);
                    //    if (Globals.PhoneNumberPrefixList.Contains(strPrefix))
                    //    {
                    //        return strMessageExistButError11;
                    //    }
                    //    return strMessageNotExist;
                    //}
                    //if (strPhoneCorrect.Length == 11)
                    //{
                    //    strPrefix = strPhoneCorrect.Substring(0, 3);
                    //    if (Globals.PhoneNumberPrefixList.Contains(strPrefix))
                    //    {
                    //        return strMessageExistButError10;
                    //    }
                    //    return strMessageNotExist;
                    //}
                }
            }
            catch
            {
                return strMessageNotExist;
            }
            finally
            {
                strPhoneNumberCorrect = strPhoneCorrect;
            }
            return string.Empty;
        }
        /// <summary>
        /// Kiểm tra số CMND
        /// </summary>
        /// <param name="strPersonalID"></param>
        /// <returns></returns>
        public static string CheckPersonalID(string strPersonalID)
        {
            return CheckPersonalID(strPersonalID, true);
        }
        /// <summary>
        /// Kiểm tra số CMND
        /// </summary>
        /// <param name="strPersonalID"></param>
        /// <param name="bolIsAllowNull">Cho phép null hay không?</param>
        /// <returns></returns>
        public static string CheckPersonalID(string strPersonalID, bool bolIsAllowNull)
        {
            string strString = strPersonalID.Trim();
            if (string.IsNullOrEmpty(strString))
            {
                if (bolIsAllowNull)
                {
                    return string.Empty;
                }
                else
                {
                    return "Vui lòng nhập số CMND";
                }
            }
            if (strString.Length < 6 || strString.Length > 12)
            {
                return "Số CMND phải từ 6 đến 12 ký tự";
            }
            if (!Regex.IsMatch(strString, @"^[a-zA-Z0-9]+$"))
            {
                return "Số CMND chỉ được nhập số hoặc chữ";
            }

            return string.Empty;
        }
        /// <summary>
        /// Kiểm tra tồn tại ký tự đặc biệt hay không?
        /// </summary>
        /// <param name="strString"></param>
        /// <returns>true: Có; false: Không</returns>
        public static bool CheckSpecialCharacter(String strString)
        {
            Char[] arrChar = "~!@#$%^&*()'".ToCharArray();
            int indexOf = strString.IndexOfAny(arrChar);
            if (indexOf < 0)
                return false;
            return true;
        }
        /// <summary>
        /// Kiểm tra IMEI đúng định dạng chuẩn (15 ký tự số, đúng check sum)
        /// </summary>
        /// <param name="strIMEI"></param>
        /// <returns></returns>
        public static string CheckIMEIStandard(string strIMEI)
        {
            string strString = strIMEI.Trim();
            if (strString.Length != 15)
            {
                return "Số IMEI không đúng 15 ký tự";
            }
            string strExp = "[0-9]{" + strString.Length.ToString() + "}";
            if (!System.Text.RegularExpressions.Regex.IsMatch(strString, strExp))
            {
                return "Số IMEI chỉ được chứa ký tự số";
            }
            int intTotal = 0;
            for (int i = 0; i < strString.Length; i++)
            {
                if (i % 2 != 0)
                {
                    string strValue = (Convert.ToInt32(strString[i].ToString()) * 2).ToString();
                    for (int j = 0; j < strValue.Length; j++)
                    {
                        intTotal += Convert.ToInt32(strValue[j].ToString());
                    }
                }
                else
                    intTotal += Convert.ToInt32(strString[i].ToString());
            }
            if (intTotal % 10 == 0)
            {
                return string.Empty;
            }
            return "Số IMEI không đúng chuẩn";
        }
    }
}
