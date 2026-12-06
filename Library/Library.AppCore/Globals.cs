using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows.Forms;
using System.Management;
using System.Text.RegularExpressions;

//using Library.DataAccess;

namespace Library.AppCore
{
    /// <summary>
    /// Summary description for Globals.
    /// </summary>

    public class Globals
    {
        private const string HTML_TAG_PATTERN = "<.*?>";
        public static String ModuleName = "Library.AppCore";
       
        public enum DateDiffType
        {
            YEAR = 1,
            MONTH = 2,
            DATE = 3,
            HOUR = 4,
            MINUTE = 5,
            SECOND = 6
        }
        public Globals()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        // kiểm tra chuỗi nhập vào chỉ bao gồm ký tự chữ cái tiếng anh hoặc là số
        /// <summary>
        /// kiểm tra chuỗi nhập vào chỉ bao gồm ký tự chữ cái tiếng anh hoặc là số
        /// </summary>
        /// <param name="strCheck">chuỗi dữ liệu cần kiểm tra</param>
        /// <returns></returns>
        public static bool CheckString(String strCheck)
        {
            string strExp = "[a-zA-Z0-9]{" + strCheck.Length.ToString() + "}";
            return CheckString(strCheck, strExp);
        }
        /// <summary>
        /// kiểm tra chuỗi nhập vào chỉ bao gồm ký tự chữ cái tiếng anh hoặc là số
        /// </summary>
        /// <param name="strCheck">chuỗi dữ liệu cần kiểm tra</param>
        /// <param name="strRegex">chuỗi regex để so sánh</param>
        /// <returns></returns>
        public static bool CheckString(String strCheck,String strRegex)
        {
            return Regex.IsMatch(strCheck, strRegex);
        }
        /// <summary>
        /// lấy thông số của main hệ thống. Dùng cho việc mã hóa và giải mã
        /// </summary>
        /// <returns></returns>
        public static string GetBoardSerial()
        {
            try
            {
                ManagementObjectSearcher objQuery;
                ManagementObjectCollection objQueryCollection;
                System.Management.ObjectQuery objObjectQuery;

                string stringMachineName = "localhost";

                //Connect to the remote computer
                ConnectionOptions objConnectOption = new ConnectionOptions();
                objConnectOption.Authentication = AuthenticationLevel.PacketPrivacy;


                //Point to machine
                System.Management.ManagementScope objMS = new System.Management.ManagementScope("\\\\" + stringMachineName + "\\root\\cimv2", objConnectOption);

                objObjectQuery = new System.Management.ObjectQuery("SELECT * FROM Win32_BaseBoard");
                objQuery = new ManagementObjectSearcher(objMS, objObjectQuery);
                objQueryCollection = objQuery.Get();

                //create parent


                foreach (ManagementObject objMO in objQueryCollection)
                {

                    return Convert.ToString(objMO["SerialNumber"]);

                }
            }
            catch (Exception objEx)
            {
                FileLogger.LogAction(objEx);
            }

            return "";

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
        /// Kiểm tra số điện thoại đúng định dạng không?
        /// </summary>
        /// <param name="strNumber"></param>
        /// <returns></returns>
        public static bool CheckIsPhoneNumber(String strNumber)
        {
            string strExp = "[0-9+-.]{" + strNumber.Length.ToString() + "}";
            return Regex.IsMatch(strNumber, strExp);
        }

        /// <summary>
        /// Kiểm tra chuỗi có phải là email
        /// </summary>
        /// <param name="strNumber">chuỗi được kiểm tra</param>
        /// <returns></returns>
        public static bool CheckIsEmail(String strEmail)
        {
            string strExp = @"^((([\w]+\.[\w]+)+)|([\w]+))@(([\w]+\.)+)([A-Za-z]{1,3})$";//@"^[a-z][a-z|0-9|]*([_][a-z|0-9]+)*([.][a-z|" + @"0-9]+([_][a-z|0-9]+)*)?@[a-z][a-z|0-9|]*\.([a-z]" + @"[a-z|0-9]*(\.[a-z][a-z|0-9]*)?)$";
            return Regex.IsMatch(strEmail, strExp);
        }

        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <returns></returns>
        public static DataTable DataTableSelect(DataTable dtbSource, String filterExpression)
        {
            return DataTableSelect(dtbSource, filterExpression, "");
        }

        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        public static DataTable DataTableSelect(DataTable dtbSource, String filterExpression, String strSort)
        {
            try
            {
                DataRow[] objRows = dtbSource.Select(filterExpression, strSort);
                DataTable dtbTmp = dtbSource.Clone();

                foreach (DataRow row in objRows)
                    dtbTmp.ImportRow(row);

                return dtbTmp;
            }
            catch (Exception objExce)
            {
                throw objExce;
            }
        }

        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <param name="strSort"></param>
        /// <param name="intTopNumRow">Số dòng lấy Top</param>
        /// <returns></returns>
        public static DataTable DataTableSelect(DataTable dtbSource, String filterExpression, String strSort, int intTopNumRow)
        {
            try
            {
                DataRow[] objRows = dtbSource.Select(filterExpression, strSort);
                DataTable dtbTmp = dtbSource.Clone();

                int i = 0;
                foreach (DataRow row in objRows)
                {
                    if (i > intTopNumRow)
                        break;

                    dtbTmp.ImportRow(row);
                    i++;
                }

                return dtbTmp;
            }
            catch (Exception objExce)
            {
                throw objExce;
            }
        }

        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <param name="strSort"></param>
        /// <param name="strColumnUnique"></param>
        /// <returns></returns>
        public static DataTable DataTableSelect(DataTable dtbSource, String filterExpression, String strSort, String strColumnUnique)
        {
            try
            {
                DataRow[] objRows = dtbSource.Select(filterExpression, strSort);
                DataTable dtbTmp = dtbSource.Clone();
                dtbTmp.Columns[strColumnUnique].Unique = true;

                foreach (DataRow row in objRows)
                    try
                    {
                        dtbTmp.ImportRow(row);
                    }
                    catch
                    {
                    }

                return dtbTmp;
            }
            catch (Exception objExce)
            {
                throw objExce;
            }
        }

        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <param name="intTopRowNum">Số dòng lấy Top</param>
        /// <returns></returns>
        public static DataTable DataTableSelect(DataTable dtbSource, String filterExpression, int intTopRowNum)
        {
            return DataTableSelect(dtbSource, filterExpression, "", intTopRowNum);
        }


        /// <summary>
        /// Hàm thực hiện lọc mã độc trong tham số SQL
        /// </summary>
        /// <param name="strParam">Chuỗi cần lọc</param>
        /// <returns>Chuỗi sau khi lọc</returns>
        public static String FilterSQLParamater(String strParam)
        {
            if (strParam == null)
                return "";

            String strTemp = strParam.Trim();

            try
            {
                strTemp = strTemp.Replace("'", "''");
                strTemp = strTemp.Replace(";", "");
                strTemp = strTemp.Replace("--", "");
                strTemp = strTemp.Replace("delete ", "");
                strTemp = strTemp.Replace("del ", "");
                strTemp = strTemp.Replace("set ", "");
                strTemp = strTemp.Replace("drop ", "");
                strTemp = strTemp.Replace("update ", "");
                strTemp = strTemp.Replace("select ", "");
                strTemp = strTemp.Replace("exec ", "");
                strTemp = strTemp.Replace("execute ", "");
                strTemp = strTemp.Replace("delete%", "");
                strTemp = strTemp.Replace("del%", "");
                strTemp = strTemp.Replace("set%", "");
                strTemp = strTemp.Replace("drop%", "");
                strTemp = strTemp.Replace("update%", "");
                strTemp = strTemp.Replace("select%", "");
                strTemp = strTemp.Replace("exec%", "");
                strTemp = strTemp.Replace("execute%", "");
            }
            catch (Exception) { }

            return strTemp;
        }

        /// <summary>
        /// Hàm chuyển chuỗi định dạng ISO (&#7843;, ã &#7841;, ...) thành chuỗi Unicode
        /// </summary>
        /// <param name="strSource">Chuỗi cần lọc</param>
        /// <returns>Chuỗi mới đã lọc</returns>
        public static String ConvertISOToUnicode(String strSource)
        {
            String strUni = "á à ả ã ạ Á À Ả Ã Ạ ă ắ ằ ẳ ẵ ặ Ă Ắ Ằ Ẳ Ẵ Ặ â ấ ầ ẩ ẫ ậ Â Ấ Ầ Ẩ Ẫ Ậ đ Đ é è ẻ ẽ ẹ É È Ẻ Ẽ Ẹ ê ế ề ể ễ ệ Ê Ế Ề Ể Ễ Ệ í ì ỉ ĩ ị Í Ì Ỉ Ĩ Ị ó ò ỏ õ ọ Ó Ò Ỏ Õ Ọ ô ố ồ ổ ỗ ộ Ô Ố Ồ Ổ Ỗ Ộ ơ ớ ờ ở ỡ ợ Ơ Ớ Ờ Ở Ỡ Ợ ú ù ủ ũ ụ Ú Ù Ủ Ũ Ụ ư ứ ừ ử ữ ự Ư Ứ Ừ Ử Ữ Ự ý ỳ ỷ ỹ ỵ Ý Ỳ Ỷ Ỹ Ỵ";
            String strISO = "á à &#7843; ã &#7841; Á À &#7842; Ã &#7840; &#259; &#7855; &#7857; &#7859; &#7861; &#7863; &#258; &#7854; &#7856; &#7858; &#7860; &#7862; â &#7845; &#7847; &#7849; &#7851; &#7853; Â &#7844; &#7846; &#7848; &#7850; &#7852; &#273; &#272; é è &#7867; "
                            + "&#7869; &#7865; É È &#7866; &#7868; &#7864; ê &#7871; &#7873; &#7875; &#7877; &#7879; Ê &#7870; &#7872; &#7874; &#7876; &#7878; í ì &#7881; &#297; &#7883; Í Ì &#7880; &#296; &#7882; ó ò &#7887; õ &#7885; Ó Ò &#7886; Õ &#7884; ô "
                            + "&#7889; &#7891; &#7893; &#7895; &#7897; Ô &#7888; &#7890; &#7892; &#7894; &#7896; &#417; &#7899; &#7901; &#7903; &#7905; &#7907; &#416; &#7898; &#7900; &#7902; &#7904; &#7906; ú ù &#7911; &#361; &#7909; Ú Ù &#7910; &#360; &#7908; &#432; &#7913; &#7915; &#7917; &#7919; &#7921; &#431; "
                            + "&#7912; &#7914; &#7916; &#7918; &#7920; ý &#7923; &#7927; &#7929; &#7925; Ý &#7922; &#7926; &#7928; &#7924;";

            String[] arrCharUni = strUni.Split(" ".ToCharArray());
            String[] arrCharISO = strISO.Split(" ".ToCharArray());

            String strResult = strSource;
            for (int i = 0; i < arrCharUni.Length; i++)
                strResult = strResult.Replace(arrCharISO[i], arrCharUni[i]);

            strUni = "À Á Â Ã Ä Å Æ Ç È É Ê Ë Ì Í Î Ï Ð Ñ Ò Ó Ô Õ Ö Ø Ù Ú Û Ü Ý Þ ß à á â ã ä å æ ç è é ê ë ì í î ï ð ñ ò ó ô õ ö ø ù ú û ü ý þ ÿ";
            strISO = "&#192; &#193; &#194; &#195; &#196; &#197; &#198; &#199; &#200; &#201; &#202; &#203; &#204; &#205; &#206; "
                + "&#207; &#208; &#209; &#210; &#211; &#212; &#213; &#214; &#216; &#217; &#218; &#219; &#220; &#221; &#222; "
                + "&#223; &#224; &#225; &#226; &#227; &#228; &#229; &#230; &#231; &#232; &#233; &#234; &#235; &#236; &#237; &#238; &#239; "
                + "&#240; &#241; &#242; &#243; &#244; &#245; &#246; &#248; &#249; &#250; &#251; &#252; &#253; &#254; &#255;";

            String[] arrCharUni1 = strUni.Split(" ".ToCharArray());
            String[] arrCharISO1 = strISO.Split(" ".ToCharArray());

            for (int i = 0; i < arrCharUni1.Length; i++)
                strResult = strResult.Replace(arrCharISO1[i], arrCharUni1[i]);

            strResult = strResult.Replace("\0", "");
            return strResult;
        }

        /// <summary>
        /// Hàm bỏ dấu tiếng việt của chuỗi định dạng Unicode 
        /// </summary>
        /// <param name="strSource">Chuỗi cần lọc</param>
        /// <returns>Chuỗi mới đã lọc</returns>
        public static String FilterVietkey(String strSource)
        {
            if (strSource.Trim().Length == 0)
                return "";

            String strUni = "á à ả ã ạ Á À Ả Ã Ạ ă ắ ằ ẳ ẵ ặ Ă Ắ Ằ Ẳ Ẵ Ặ â ấ ầ ẩ ẫ ậ Â Ấ Ầ Ẩ Ẫ Ậ đ Đ é è ẻ ẽ ẹ É È Ẻ Ẽ Ẹ ê ế ề ể ễ ệ Ê Ế Ề Ể Ễ Ệ í ì ỉ ĩ ị Í Ì Ỉ Ĩ Ị ó ò ỏ õ ọ Ó Ò Ỏ Õ Ọ ô ố ồ ổ ỗ ộ Ô Ố Ồ Ổ Ỗ Ộ ơ ớ ờ ở ỡ ợ Ơ Ớ Ờ Ở Ỡ Ợ ú ù ủ ũ ụ Ú Ù Ủ Ũ Ụ ư ứ ừ ử ữ ự Ư Ứ Ừ Ử Ữ Ự ý ỳ ỷ ỹ ỵ Ý Ỳ Ỷ Ỹ Ỵ";
            String strASCI = "a a a a a A A A A A a a a a a a A A A A A A a a a a a a A A A A A A d d e e e e e E E E E E e e e e e e E E E E E E i i i i i I I I I I o o o o o O O O O O o o o o o o O O O O O O o o o o o o O O O O O O u u u u u U U U U U u u u u u u U U U U U U y y y y y Y Y Y Y Y";

            String[] arrCharUni = strUni.Split(" ".ToCharArray());
            String[] arrCharASCI = strASCI.Split(" ".ToCharArray());

            String strResult = Globals.ConvertISOToUnicode(strSource);
            for (int i = 0; i < arrCharUni.Length; i++)
                strResult = strResult.Replace(arrCharUni[i], arrCharASCI[i]);

            strUni = "À Á Â Ã Ä Å Æ Ç È É Ê Ë Ì Í Î Ï Ð Ñ Ò Ó Ô Õ Ö Ø Ù Ú Û Ü Ý Þ ß à á â ã ä å æ ç è é ê ë ì í î ï ð ñ ò ó ô õ ö ø ù ú û ü ý þ ÿ";
            strASCI = "A A A A A A Æ Ç E E E E I I I I D N O O O O O Ø U U U U Y Þ ß a a a a a a æ ç e e e e i i i i ð n o o o o o ø u u u u y þ y";

            String[] arrCharUni1 = strUni.Split(" ".ToCharArray());
            String[] arrCharASCI1 = strASCI.Split(" ".ToCharArray());

            for (int i = 0; i < arrCharUni1.Length; i++)
                strResult = strResult.Replace(arrCharUni1[i], arrCharASCI1[i]);

            strResult = strResult.Replace("\0", "");
            return strResult;
        }

        [Obsolete("Sử dụng phương thức cùng tên trong namespace Library.AppCore.EncryptDecrypt.ChangeMD5", true)]
        public static String ChangeMD5(String strSource)
        {
            return "123456";
        }



        public static DataTable SelectDistinct(DataTable dtSourceTable, string strFieldName)
        {
            return SelectDistinct(dtSourceTable, strFieldName, "");
        }

        public static DataTable SelectDistinct(DataTable dtSourceTable, string strFieldName, String strFilterExp)
        {
            DataTable dtResult = new DataTable();
            dtResult = dtSourceTable.Clone();

            object objLastValue = null;
            foreach (DataRow dr in dtSourceTable.Select(strFilterExp, strFieldName))
            {
                if (objLastValue == null || !(ColumnEqual(objLastValue, dr[strFieldName])))
                {
                    objLastValue = dr[strFieldName];
                    dtResult.ImportRow(dr);
                }
            }
            return dtResult;
        }

        private static bool ColumnEqual(object objA, object objB)
        {

            if (objA == DBNull.Value && objB == DBNull.Value) //  both are DBNull.Value
                return true;
            if (objA == DBNull.Value || objB == DBNull.Value) //  only one is DBNull.Value
                return false;
            return (objA.Equals(objB));  // value type standard comparison
        }


        /// <summary>
        /// So sánh thời gian
        /// Trả về: -1: Ngày 1 nhỏ hơn ngày 2; 0: Ngày 1 bằng ngày 2; 1: Ngày 1 lớn hơn ngày 2
        /// </summary>
        /// <param name="dtDate1">Ngày 1</param>
        /// <param name="dtDate2">Ngày 2</param>
        /// <returns>-1: Ngày 1 nhỏ hơn ngày 2; 0: Ngày 1 bằng ngày 2; 1: Ngày 1 lớn hơn ngày 2</returns>
        public static int CompareDate(DateTime dtDate1, DateTime dtDate2)
        {
            dtDate1 = new DateTime(dtDate1.Year, dtDate1.Month, dtDate1.Day, 0, 0, 0);
            dtDate2 = new DateTime(dtDate2.Year, dtDate2.Month, dtDate2.Day, 0, 0, 0);
            TimeSpan objTimeSpan = dtDate1 - dtDate2;
            if (objTimeSpan.Days > 0)
                return 1;
            else if (objTimeSpan.Days < 0)
                return -1;
            else return 0;
        }


        /// <summary>
        /// Lấy ngày ngày 1 trừ ngày 2
        /// </summary>
        /// <param name="dtDate1">Ngày 1</param>
        /// <param name="dtDate2">Ngày 2</param>
        /// <param name="enType">Loại </param>
        /// <returns></returns>
        public static int DateDiff(DateTime dtDate1, DateTime dtDate2, DateDiffType enType)
        {
            TimeSpan objTimeSpan = new TimeSpan();

            switch (enType)
            {
                case DateDiffType.YEAR:
                    return dtDate1.Year - dtDate2.Year;

                case DateDiffType.MONTH:
                    return (dtDate1.Year - dtDate2.Year) * 12 + (dtDate1.Month - dtDate2.Month);

                case DateDiffType.DATE:
                    dtDate1 = new DateTime(dtDate1.Year, dtDate1.Month, dtDate1.Day, 0, 0, 0);
                    dtDate2 = new DateTime(dtDate2.Year, dtDate2.Month, dtDate2.Day, 0, 0, 0);
                    objTimeSpan = dtDate1 - dtDate2;
                    return objTimeSpan.Days;

                case DateDiffType.HOUR:
                    dtDate1 = new DateTime(dtDate1.Year, dtDate1.Month, dtDate1.Day, dtDate1.Hour, 0, 0);
                    dtDate2 = new DateTime(dtDate2.Year, dtDate2.Month, dtDate2.Day, dtDate2.Hour, 0, 0);
                    objTimeSpan = dtDate1 - dtDate2;
                    return objTimeSpan.Hours;


                case DateDiffType.MINUTE:
                    dtDate1 = new DateTime(dtDate1.Year, dtDate1.Month, dtDate1.Day, dtDate1.Hour, dtDate1.Minute, 0);
                    dtDate2 = new DateTime(dtDate2.Year, dtDate2.Month, dtDate2.Day, dtDate2.Hour, dtDate2.Minute, 0);
                    objTimeSpan = dtDate1 - dtDate2;
                    return objTimeSpan.Minutes;

                case DateDiffType.SECOND:
                    dtDate1 = new DateTime(dtDate1.Year, dtDate1.Month, dtDate1.Day, dtDate1.Hour, dtDate1.Minute, dtDate1.Second);
                    dtDate2 = new DateTime(dtDate2.Year, dtDate2.Month, dtDate2.Day, dtDate2.Hour, dtDate2.Minute, dtDate1.Second);
                    objTimeSpan = dtDate1 - dtDate2;
                    return objTimeSpan.Seconds;


            }
            return 0;

        }


        /// <summary>
        /// Tạo số ngẫu nhiên từ 0 đến intMax
        /// </summary>        
        /// <param name="intMax">Số lớn nhất</param>
        /// <returns>Giá trị ngẫu nhiên</returns>
        public static int RandomNumber(int intMax)
        {
            Random objRandom = new Random();
            return objRandom.Next(0, intMax);
        }

        /// <summary>
        /// Tạo số ngẫu nhiên từ intMin đến intMax
        /// </summary>
        /// <param name="intMin">Số nhỏ nhất</param>
        /// <param name="intMax">Số lớn nhất</param>
        /// <returns>Giá trị ngẫu nhiên</returns>
        public static int RandomNumber(int intMin, int intMax)
        {
            Random objRandom = new Random();
            return objRandom.Next(intMin, intMax);
        }
        /// <summary>
        /// Hàm trả về giá trị objValue nếu objValue khác null nghược lại trả về giá trị objOtherValue
        /// </summary>
        /// <param name="objValue"></param>
        /// <param name="objOtherValue"></param>
        /// <returns></returns>
        public static object IsNull(object objValue, object objOtherValue)
        {
            if (objValue == null || Convert.IsDBNull(objValue))
                return objOtherValue;
            else return objValue;
        }

        public static String CutSpecialChars(String strInput)
        {
            string strExp = "[^a-zA-Z0-9]{1}";
            return CutSpecialChars(strInput, strExp, "");
        }

        public static String CutSpecialChars(String strInput, String strReplace)
        {
            string strExp = "[^a-zA-Z0-9]{1}";
            return CutSpecialChars(strInput, strExp, strReplace);
        }


        public static String CutSpecialChars(String strInput, String strExp, String strReplace)
        {
            return Regex.Replace(strInput, strExp, strReplace);
        }

        public static String CutControlChars(String strInput)
        {
            for (byte b = 0; b < 32; b++)
            {
                String strReplace = Convert.ToString((char)b);
                strInput = strInput.Replace(strReplace, "");
            }
            return strInput;
        }

        //Set textbox ko chứa ký tự đặc biệt(chi cho nhập số và chữ)
        public static void SetNotExistSpecialChar(ContainerControl frm, object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (!Char.IsControl(e.KeyChar) && !Char.IsLetterOrDigit(e.KeyChar) && (e.KeyChar != 8 || e.KeyChar != 13))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
        }

        //Set textbox ko chứa ký tự đặc biệt(chi cho nhập số và chữ) 
        public static void SetNotExistSpecialCharForString(ContainerControl frm, object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (!Char.IsControl(e.KeyChar) && !Char.IsLetterOrDigit(e.KeyChar) && (e.KeyChar != 8 || e.KeyChar != 13 || e.KeyChar != 32 || e.KeyChar != 39))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8||e.KeyChar==32)
            {
                e.Handled = false;
            }
        }

        //Không cho nhập ký tự unicode
        #region Không cho nhập ký tự unicode
        //Sự kiên textchange
        public static void DisableInputUnicodeChar(ContainerControl frm, object sender, System.EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            txt.Text = RemoveSign4VietnameseString(txt.Text);
            txt.SelectionStart = txt.Text.Length;
        }

        public static void DisableInputUnicodeChar(object sender, System.EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            txt.Text = RemoveSign4VietnameseString(txt.Text);
            txt.SelectionStart = txt.Text.Length;
        }

        private static readonly string[] VietnameseSigns = new string[]
        {
            "aAeEoOuUiIdDyY",
            "áàạảãâấầậẩẫăắằặẳẵ",
            "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
            "éèẹẻẽêếềệểễ",
            "ÉÈẸẺẼÊẾỀỆỂỄ",
            "óòọỏõôốồộổỗơớờợởỡ",
            "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
            "úùụủũưứừựửữ",
            "ÚÙỤỦŨƯỨỪỰỬỮ",
            "íìịỉĩ",
            "ÍÌỊỈĨ",
            "đ",
            "Đ",
            "ýỳỵỷỹ",
            "ÝỲỴỶỸ"
        };

        //Tiến hành thay thế , lọc bỏ dấu cho chuỗi
        public static string RemoveSign4VietnameseString(string str)
        {        
            for (int i = 1; i < VietnameseSigns.Length; i++)
            {

                for (int j = 0; j < VietnameseSigns[i].Length; j++)

                    str = str.Replace(VietnameseSigns[i][j], VietnameseSigns[0][i - 1]);
            }
            return str;
        }

        #endregion


        public static String StripHTML(String strInputString)
        {
            return Regex.Replace(strInputString, HTML_TAG_PATTERN, String.Empty);
        } 


        /// <summary>
        /// Nhận dạng loại CSDL từ chuỗi kết nối
        /// </summary>
        /// <param name="strConnect"></param>
        /// <returns></returns>
        /*public static Data.DATABASETYPE RegconizeStringConnect(String strConnect)
        {
            String[] strOracle = { "Data Source", "User ID", "Password", "Unicode" };
            String[] strSQLSvr = { "Server", "DataBase", "UID", "Pwd", "Data Source", "User ID", "Password", "Initial Catalog" };
            String[] strMySQL = { "Server", "User ID", "Password", "DataBase" };

            //---------------------------------------------------------
            // Đếm sự có mặt của các từ khóa Oracle trong chuỗi kết nối
            int intOraCount = 0;

            // Đếm tần suất xuất hiện của từ khóa Ora
            intOraCount += strConnect.ToUpper().Split(new String[] { "ORA" }, StringSplitOptions.None).Length;

            for (int i = 0; i < strOracle.Length; i++)
                if (strConnect.ToUpper().Contains(strOracle[i].ToUpper()))
                    intOraCount++;

            //---------------------------------------------------------
            // Đếm sự có mặt của các từ khóa Sql Server trong chuỗi kết nối
            int intSqlCount = 0;

            // Đếm tần suất xuất hiện của từ khóa Sql
            intSqlCount += strConnect.ToUpper().Split(new String[] { "SQL" }, StringSplitOptions.None).Length;

            for (int i = 0; i < strSQLSvr.Length; i++)
                if (strConnect.ToUpper().Contains(strSQLSvr[i].ToUpper()))
                    intSqlCount++;

            //---------------------------------------------------------
            // Đếm sự có mặt của các từ khóa MySql trong chuỗi kết nối
            int intMySqlCount = 0;

            // Đếm tần suất xuất hiện của từ khóa Ora
            //intMySqlCount += strConnect.ToUpper().Split(new String[] { "ORA" }, StringSplitOptions.None).Length;

            for (int i = 0; i < strMySQL.Length; i++)
                if (strConnect.ToUpper().Contains(strMySQL[i].ToUpper()))
                    intMySqlCount++;

            if (intMySqlCount >= 4)
                return Data.DATABASETYPE.MySQL;
            else
                // Trả về loại CSDL có nhiều từ khóa hơn
                return intOraCount >= intSqlCount ? Data.DATABASETYPE.ORACLE : Data.DATABASETYPE.SQLSERVER;
        }*/

        public static string ConvertVN(string chucodau)
        {
            const string FindText = "áàảãạâấầẩẫậăắằẳẵặđéèẻẽẹêếềểễệíìỉĩịóòỏõọôốồổỗộơớờởỡợúùủũụưứừửữựýỳỷỹỵÁÀẢÃẠÂẤẦẨẪẬĂẮẰẲẴẶĐÉÈẺẼẸÊẾỀỂỄỆÍÌỈĨỊÓÒỎÕỌÔỐỒỔỖỘƠỚỜỞỠỢÚÙỦŨỤƯỨỪỬỮỰÝỲỶỸỴ";
            const string ReplText = "aaaaaaaaaaaaaaaaadeeeeeeeeeeeiiiiiooooooooooooooooouuuuuuuuuuuyyyyyAAAAAAAAAAAAAAAAADEEEEEEEEEEEIIIIIOOOOOOOOOOOOOOOOOUUUUUUUUUUUYYYYY";
            int index = -1;
            char[] arrChar = FindText.ToCharArray();
            while ((index = chucodau.IndexOfAny(arrChar)) != -1)
            {
                int index2 = FindText.IndexOf(chucodau[index]);
                chucodau = chucodau.Replace(chucodau[index], ReplText[index2]);
            }
            chucodau = chucodau.Replace(" ","_");
            return chucodau;
        } 

        private static List<string> lstPhoneNumberPrefixList = new List<string>();
        /// <summary>
        /// Danh sách tiền tố số điện thoại di động
        /// </summary>
        public static List<string> PhoneNumberPrefixList
        {
            get
            {
                if (lstPhoneNumberPrefixList.Count < 1)
                {
                    string strPhoneNumberPrefix = string.Empty;
                    try
                    {
                        strPhoneNumberPrefix = ""; // AppConfig.GetStringConfigValue("PHONENUMBERPREFIX");
                    }
                    catch { }
                    string[] arr = strPhoneNumberPrefix.Split(',');
                    lstPhoneNumberPrefixList = new List<string>();
                    if (arr.Length > 0)
                    {
                        lstPhoneNumberPrefixList = new List<string>();
                        foreach (string s in arr)
                        {
                            lstPhoneNumberPrefixList.Add(s);
                        }
                    }
                }
                return Globals.lstPhoneNumberPrefixList;
            }
        }        
    }
}
