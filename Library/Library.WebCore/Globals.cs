using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Collections;
using System.Management;
using System.Text.RegularExpressions;
using System.IO;
using System.Configuration;
using System.Web;
using System.Web.UI.WebControls;
using Library.DataAccess;
 
namespace Library.WebCore
{
    [Serializable]
    public class Globals
    {

        public static string ERROR_LOG_FILE = "ErrorLog.txt";
        private static String strStartUpPath = "";

        public static String StartUpPath
        {
            get { return Globals.strStartUpPath; }
            set { Globals.strStartUpPath = value; }
        }

        /// <summary>
        /// Convert IDataReader to HashTable
        /// </summary>
        /// <param name="drReader"></param>
        /// <returns></returns>
        public static Hashtable ConvertHashTable(IDataReader drReader)
        {
            Hashtable hstbItem = new Hashtable(); //Biến lưu giá trị trả về

            if (drReader.Read())
                for (int i = 0; i < drReader.FieldCount; i++)
                    if (!hstbItem.Contains(drReader.GetName(i)))
                        if (drReader[i] == null || drReader.IsDBNull(i))
                            hstbItem.Add(drReader.GetName(i).ToUpper(), "");
                        else
                            hstbItem.Add(drReader.GetName(i), drReader[i]);

            return hstbItem;
        }

        /// <summary>
        /// Convert IDataReader to ArrayList
        /// </summary>
        /// <param name="drReader"></param>
        /// <returns></returns>
        public static ArrayList ConvertArrayList(IDataReader drReader)
        {
            ArrayList arrLstResult = new ArrayList(); //Biến lưu giá trị trả về			

            while (drReader != null && drReader.Read())
            {
                Hashtable hstbItem = new Hashtable();

                for (int i = 0; i < drReader.FieldCount; i++)
                    if (!hstbItem.Contains(drReader.GetName(i)))
                        if (drReader.IsDBNull(i) || drReader[i] == null || drReader[i].ToString() == "")
                            hstbItem.Add(drReader.GetName(i).ToUpper(), "");
                        else
                            hstbItem.Add(drReader.GetName(i), drReader[i]);

                arrLstResult.Add(hstbItem);
            }

            return arrLstResult;
        }

        public enum DATATYPE
        {
            NUMBER,
            CHAR,
            VARCHAR,
            NVARCHAR,
            NTEXT,
            BINARY,
            BLOB,
            CLOB,
            NCLOB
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

        /// <summary>
        /// Hàm lấy về thư mục gốc của solution
        /// </summary>
        /// <returns></returns>
        public static String ApplicationVRoot()
        {
            if (System.Web.HttpContext.Current.Request.ApplicationPath == "/")
                return "";
            else
                return System.Web.HttpContext.Current.Request.ApplicationPath;
        }

        /// <summary>
        /// Hàm thực hiện lọc các đoạn mã HTML
        /// </summary>
        /// <param name="strParam">Chuỗi cần lọc</param>
        /// <returns>Chuỗi sau khi lọc</returns>
        public static String FilterHtmlTab(String strParam)
        {
            if (strParam == null || strParam.Trim() == "")
                return "";

            String strResult = strParam.Trim();
            String[] strTab = { "<a ", "<img ", "onclick", "<script ", "</script>", "<form ", "</form>", "<form", "<scrip" };

            /*
            for(int i = 0; i < strTab.Length; i++)
                strResult = strResult.Replace(strTab[i], "");
            */
            for (int i = 0; i < strTab.Length; i++)
            {
                while (strResult.IndexOf(strTab[i], StringComparison.CurrentCultureIgnoreCase) >= 0)
                    strResult = strResult.Remove(strResult.IndexOf(strTab[i], StringComparison.CurrentCultureIgnoreCase), strTab[i].Length);
            }

            return strResult;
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
        /// Hàm thực hiện lọc đuôi file liên quan hệ thống có đính kèm 
        /// </summary>
        /// <param name="strFileName">Tên file</param>
        /// <returns></returns>
        public static String FilterFile(String strFileName)
        {
            String strFileNameResult = strFileName.Replace("/", "").Replace("\\", "").Replace("..", "").Replace("*", "");
            strFileNameResult = strFileNameResult.Replace("\r", "").Replace("\n", "").Replace("\t", "").Replace(" ", "").Replace("/", "").Replace("?", "").Replace("\\", "").Replace("*", "").Replace(":", "").Replace("\"", "").Replace("<", "").Replace(">", "").Replace("|", "").Replace("(", "").Replace(")", "");

            String strFilterFile = "";
            String[] strArrExteFile = null;

            strFilterFile = System.Configuration.ConfigurationManager.AppSettings["FilterFile"];

            try
            {
                strArrExteFile = strFilterFile.Split(",".ToCharArray());
            }
            catch
            {
                strArrExteFile = new String[] { "aspx", "ascx", "exe", "dll", "cs", "js", "config", "asax" };
            }

            //Cắt lay phan mo rong
            try
            {
                int intDotIndex = strFileNameResult.LastIndexOf(".");
                String strExteFile = strFileNameResult.Substring(intDotIndex + 1, strFileNameResult.Length - intDotIndex - 1);
                strExteFile = strExteFile.ToLower();
                for (int i = 0; i < strArrExteFile.Length; i++)
                    if (strExteFile.Equals(strArrExteFile[i]))
                        throw new Exception();
            }
            catch (Exception)
            {
                strFileNameResult = "";
            }
            return strFileNameResult;
        }

        /// <summary>
        /// Hàm thực hiện định dạng đối tượng số thành chuẩn có thêm '.' hoặc ','
        /// </summary>
        /// <param name="ob">Đối tượng định dạng</param>
        /// <param name="decimals">Kiểu định dạng</param>
        /// <returns></returns>
        public static String FormatN(object ob, int decimals)
        {
            float tmpnumber;
            Int64 tmp2;
            string de, de2 = "";
            switch (decimals)
            {
                case 1: de = "0.0";
                    break;
                case 2: de = "0.00";
                    break;
                case 3: de = "0.000";
                    break;
                default: de = "0.";
                    break;
            }
            try
            {
                tmpnumber = float.Parse(ob.ToString());
            }
            catch
            {
                tmpnumber = 0;
            }
            try
            {
                tmp2 = (Int64)tmpnumber;
            }
            catch
            {
                tmp2 = 0;
            }

            if (tmp2.ToString().Length <= 3)
                de2 = "";
            else if (tmp2.ToString().Length <= 6)
                de2 = "0,00";
            else if (tmp2.ToString().Length <= 9)
                de2 = "0,000,00";
            else if (tmp2.ToString().Length <= 12)
                de2 = "0,000,000,00";
            return tmpnumber.ToString(de2 + de);
        }

        /// <summary>
        /// Hàm thực hiện lọc nội dung bất thường phải có Database
        /// </summary>
        /// <param name="strText">Chuỗi cần lọc</param>
        /// <returns></returns>
        static public int FilterText(String strText)
        {
            try
            {
                String[] strArr = strText.Split(" ".ToCharArray());
                for (int i = 0; i < strArr.Length; i++)
                    if (strArr[i].Trim().Length > 15)
                        return 0;
            }
            catch
            {
            }

            int intIDAction = -1;	// gia tri tra ve
            if (strText == "")
                return intIDAction;

            try
            {
                if (strText == null)
                    throw new Exception();
            }
            catch (Exception)
            {
                return -1;
            }

            //IData objData = Data.CreateData();

            //try
            //{
            //    objData.Connect();

            //    String strFilter = "Select max(IDAction) as IDAction From FilterText Where N' " + strText.Trim() + " ' Like N'% '+FilterText+' %'";
            //    String strTemp = objData.ExecQueryToString(strFilter).Trim();

            //    if (strTemp.Length == 0)
            //        throw new Exception();

            //    intIDAction = Convert.ToInt32(strTemp);
            //}
            //catch
            //{
            //    intIDAction = -1;
            //}
            //finally
            //{
            //    objData.Disconnect();
            //}

            return intIDAction;
        }

        /// <summary>
        /// Hàm thực hiện hiển thị giá nếu giá < 0 default là "Liên hệ"
        /// </summary>
        /// <param name="intPrice">Giá</param>
        /// <returns></returns>
        public static String ConvertPrice(Int64 intPrice)
        {
            if (intPrice <= 0)
                return "Liên hệ";
            else return FormatN(intPrice, 6);
        }

        /// <summary>
        /// Hàm lấy loại tiền nến < 0 thì trả về là ""
        /// </summary>
        /// <param name="intPrice"></param>
        /// <param name="strCurrencyStyle"></param>
        /// <returns></returns>
        public static String ConvertCurrency(Int64 intPrice, String strCurrencyStyle)
        {
            if (intPrice <= 0)
                return "";
            else return "(" + strCurrencyStyle + ")";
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
            strSource = ConvertISOToUnicode(strSource);
            if (strSource.Trim().Length == 0)
                return "";

            String strUni = "á à ả ã ạ Á À Ả Ã Ạ ă ắ ằ ẳ ẵ ặ Ă Ắ Ằ Ẳ Ẵ Ặ â ấ ầ ẩ ẫ ậ Â Ấ Ầ Ẩ Ẫ Ậ đ Đ é è ẻ ẽ ẹ É È Ẻ Ẽ Ẹ ê ế ề ể ễ ệ Ê Ế Ề Ể Ễ Ệ í ì ỉ ĩ ị Í Ì Ỉ Ĩ Ị ó ò ỏ õ ọ Ó Ò Ỏ Õ Ọ ô ố ồ ổ ỗ ộ Ô Ố Ồ Ổ Ỗ Ộ ơ ớ ờ ở ỡ ợ Ơ Ớ Ờ Ở Ỡ Ợ ú ù ủ ũ ụ Ú Ù Ủ Ũ Ụ ư ứ ừ ử ữ ự Ư Ứ Ừ Ử Ữ Ự ý ỳ ỷ ỹ ỵ Ý Ỳ Ỷ Ỹ Ỵ";
            String strASCI = "a a a a a A A A A A a a a a a a A A A A A A a a a a a a A A A A A A d d e e e e e E E E E E e e e e e e E E E E E E i i i i i I I I I I o o o o o O O O O O o o o o o o O O O O O O o o o o o o O O O O O O u u u u u U U U U U u u u u u u U U U U U U y y y y y Y Y Y Y Y";

            String[] arrCharUni = strUni.Split(" ".ToCharArray());
            String[] arrCharASCI = strASCI.Split(" ".ToCharArray());

            String strResult = strSource;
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

        /// <summary>
        /// Kiểm tra ngày hợp lệ, lấy chuỗi định dạng "DateFormat" trong Web.config
        /// </summary>
        /// <param name="strDate">Chuỗi ngày</param>
        /// <returns></returns>
        public static bool IsValidDate(string strDate)
        {
            return IsValidDate(strDate, "DateFormat", true);
        }

        /// <summary>
        /// Kiểm tra ngày hợp lệ theo chuỗi định dạng
        /// </summary>
        /// <param name="strDate">Chuỗi ngày</param>
        /// <param name="strFormat">Chuỗi định dạng</param>
        /// <param name="bolConfig">Chuỗi định dạng là tên của web.config không?</param>
        /// <returns></returns>
        public static bool IsValidDate(string strDate, string strFormat, bool bolConfig)
        {
            try
            {
                string strDateFormat = "";
                if (bolConfig)
                    strDateFormat = System.Configuration.ConfigurationManager.AppSettings[strFormat];
                else
                    strDateFormat = strFormat;
                DateTime dtm = DateTime.ParseExact(strDate, strDateFormat, new System.Globalization.DateTimeFormatInfo());
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Chuyển chuỗi thành ngày tháng dùng định dạng "DateFormat" trong web.config
        /// </summary>
        /// <param name="strDate">Chuỗi ngày</param>
        /// <returns></returns>
        public static DateTime ParseDate(string strDate)
        {
            try
            {
                return ParseDate(strDate, "DateFormat", true);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        /// <summary>
        /// Chuyển chuỗi sang kiểu ngày tháng
        /// </summary>
        /// <param name="strDate">Chuỗi ngày</param>
        /// <param name="strFormat">Chuỗi định dạng</param>
        /// <param name="bolConfig">Chuỗi định dạng là tên config hay không?</param>
        /// <returns></returns>
        public static DateTime ParseDate(string strDate, string strFormat, bool bolConfig)
        {
            if (IsValidDate(strDate, strFormat, bolConfig))
            {
                String strDateFormat = "";
                if (bolConfig)
                    strDateFormat = System.Configuration.ConfigurationManager.AppSettings[strFormat];
                else
                    strDateFormat = strFormat;
                return DateTime.ParseExact(strDate, strDateFormat, new System.Globalization.DateTimeFormatInfo());
            }
            else
                throw new Exception("Chuỗi không đúng định dạng " + (bolConfig ? System.Configuration.ConfigurationManager.AppSettings[strFormat] : strFormat));
        }

        /// <summary>
        /// Chuyển chuỗi thành ngày tháng dùng định dạng "DatetimeFormat" trong web.config
        /// </summary>
        /// <param name="strDate">Chuỗi ngày giờ</param>
        /// <returns></returns>
        public static DateTime ParseDatetime(string strDatetime)
        {
            try
            {
                return ParseDate(strDatetime, "DatetimeFormat", true);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        /// <summary>
        /// Chuyển chuỗi sang kiểu ngày giờ
        /// </summary>
        /// <param name="strDate">Chuỗi ngày giờ</param>
        /// <param name="strFormat">Chuỗi định dạng</param>
        /// <param name="bolConfig">Chuỗi định dạng là tên config hay không?</param>
        /// <returns></returns>
        public static DateTime ParseDatetime(string strDatetime, string strFormat, bool bolConfig)
        {
            if (IsValidDate(strDatetime, strFormat, bolConfig))
            {
                String strDateFormat = "";
                if (bolConfig)
                    strDateFormat = ConfigurationManager.AppSettings[strFormat];
                else
                    strDateFormat = strFormat;
                return DateTime.ParseExact(strDatetime, strDateFormat, new System.Globalization.DateTimeFormatInfo());
            }
            else
                throw new Exception("Chuỗi không đúng định dạng " + (bolConfig ? ConfigurationManager.AppSettings[strFormat] : strFormat));
        }

        /// <summary>
        /// Hàm lấy số nguyên request của một key, nếu lỗi trả về giá trị defult
        /// </summary>
        /// <param name="RequestKey">Key chứa giá trị trong request</param>
        /// <param name="intDefaultValue">Giá trị mặc định nếu lỗi</param>
        /// <returns></returns>
        static public int GetIntRequest(String RequestKey, int intDefaultValue)
        {
            try
            {
                if (HttpContext.Current.Request[RequestKey] == null)
                    throw new Exception();

                return Convert.ToInt32(HttpContext.Current.Request[RequestKey].ToString());
            }
            catch
            {
                return intDefaultValue;
            }
        }

        /// <summary>
        /// Hàm lấy chuỗi request của một key, nếu lỗi trả về giá trị defult
        /// </summary>
        /// <param name="RequestKey">Key chứa giá trị trong request</param>
        /// <param name="strDefaultValue">Giá trị mặc định nếu lỗi</param>
        /// <returns></returns>
        static public String GetStrRequest(String RequestKey, String strDefaultValue)
        {
            try
            {
                return HttpContext.Current.Request[RequestKey].ToString();
            }
            catch
            {
                return strDefaultValue;
            }
        }

        /// <summary>
        /// Xuất 1 Datatable ra excel
        /// </summary>
        /// <param name="dtInput"></param>
        /// <param name="strFileName"></param>
        public static void ExportToExcel(DataTable dtInput, string strFileName)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=" + strFileName + ".xls");
            HttpContext.Current.Response.Charset = "utf-8";
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.Unicode;
            HttpContext.Current.Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());

            System.IO.StringWriter stringWrite = new System.IO.StringWriter();
            //System.Web.UI.Html32TextWriter htmlWrite = new System.Web.UI.Html32TextWriter(stringWrite);
            System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);

            DataGrid grvTemp = new DataGrid();
            grvTemp.Width = Unit.Percentage(100);
            grvTemp.HeaderStyle.Font.Bold = true;
            grvTemp.DataSource = dtInput;
            grvTemp.DataBind();
            grvTemp.RenderControl(htmlWrite);

            HttpContext.Current.Response.Write(stringWrite.ToString());
            HttpContext.Current.Response.End();
        }

        /// <summary>
        /// Xuất file Excel có 1 hoặc nhiều sheet
        /// dsInput: DataSet
        /// strSheetname: mãng chuỗi tên sheet (tên theo thứ tự của các sheet)
        /// strFileName: Tên file xuất ra(bao gồm cả đuôi mỡ rộng)
        /// 
        /// Created by  : Nguyễn Hoài Hiện
        /// Created date: 2008.12.06
        /// </summary>
        /// <param name="dsInput">DataSet đưa vào</param>
        /// <param name="strSheetName">Mãng chuỗi tên các sheet</param>
        /// <param name="strFileName">Tên file cần ghi(bao gồm cả đường dẫn vật lý)</param>
        public static void ExportToExcel(DataSet dsInput, string[] strSheetName, string strFileName)
        {
            int intDataTableCount = dsInput.Tables.Count;
            if (intDataTableCount <= 0)
                return;
            StringBuilder strExcelXml = new StringBuilder();
            strExcelXml.Append(ExcelHeader());
            strExcelXml.Append(ExcelWorkSheetOptions());
            for (int i = 0; i < intDataTableCount; i++)
            {
                DataTable dtIndex = dsInput.Tables[i];
                int intdtIndexRowsCount = dtIndex.Rows.Count;
                int intdtIndexColumnCount = dtIndex.Columns.Count;

                strExcelXml.Append("<Worksheet ss:Name=\"" + strSheetName[i] + "\">");

                strExcelXml.Append("<Table>");
                strExcelXml.Append("<tr>");
                for (int j = 0; j < intdtIndexColumnCount; j++)
                    strExcelXml.Append("<td>" + dtIndex.Columns[j].ColumnName + "</td>");
                strExcelXml.Append("</tr>");
                for (int j = 0; j < intdtIndexRowsCount; j++)
                {
                    strExcelXml.Append("<tr>");
                    for (int k = 0; k < intdtIndexColumnCount; k++)
                        strExcelXml.Append("<td>" + dtIndex.Rows[j][k].ToString().Replace("<", " ").Replace(">", " ") + "</td>");
                    strExcelXml.Append("</tr>");
                }
                strExcelXml.Append("</Table>");
                strExcelXml.Append("</Worksheet>\n");
            }
            strExcelXml.Append("</Workbook>\n");
            #region "Write Into File"
            try
            {
                System.IO.File.Delete(strFileName);
                System.IO.StreamWriter sw = new System.IO.StreamWriter(strFileName, true, System.Text.Encoding.Unicode);
                sw.Write(ConvertHTMLToExcelXML(strExcelXml.ToString()));
                sw.Close();
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
            #endregion
        }

        /// <summary>
        /// Xuất ra Header XML để xuất file Excel
        /// </summary>
        /// <returns></returns>
        public static string ExcelHeader()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("<?xml version=\"1.0\"?>\n");
            builder.Append("<?mso-application progid=\"Excel.Sheet\"?>\n");
            builder.Append("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" ");
            builder.Append("xmlns:o=\"urn:schemas-microsoft-com:office:office\" ");
            builder.Append("xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");
            builder.Append("xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\" ");
            builder.Append("xmlns:html=\"http://www.w3.org/TR/REC-html40\">\n");
            builder.Append("<DocumentProperties xmlns=\"urn:schemas-microsoft-com:office:office\">");
            builder.Append("<Author>ducson@gmail.com</Author>");
            builder.Append("</DocumentProperties>");
            builder.Append("<ExcelWorkbook xmlns=\"urn:schemas-microsoft-com:office:excel\">\n");
            builder.Append("<ProtectStructure>False</ProtectStructure>\n");
            builder.Append("<ProtectWindows>False</ProtectWindows>\n");
            builder.Append("</ExcelWorkbook>\n");
            return builder.ToString();
        }

        /// <summary>
        ///Tạo ra WorksheetOptions để xuất file Excel
        /// </summary>
        /// <returns></returns>
        public static string ExcelWorkSheetOptions()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("\n<WorksheetOptions xmlns=\"urn:schemas-microsoft-com:office:excel\">\n<Selected/>\n </WorksheetOptions>\n");
            return builder.ToString();
        }

        /// <summary>
        /// Chuyển code HTML -> XML
        /// </summary>
        /// <param name="strHtml"></param>
        /// <returns></returns>
        public static string ConvertHTMLToExcelXML(string strHtml)
        {
            strHtml = strHtml.Replace("<tr>", "<Row>").Replace("</tr>", "</Row>").Replace("<td>", "<Cell><Data ss:Type=\"String\">").Replace("</td>", "</Data></Cell>");
            return strHtml;
        }


        public static void ModifyWebConfig(string key, string value)
        {
            Configuration config = System.Web.Configuration.WebConfigurationManager.OpenWebConfiguration("~");
            AppSettingsSection appSetting = (AppSettingsSection)config.GetSection("appSettings");
            if (appSetting != null)
            {
                appSetting.Settings[key].Value = value;
                config.Save();
            }
        }

        /// <summary>
        /// Author  : Phan Ngọc Minh Trọng
        /// Date    : 09/08/08
        /// Desc    : kiểm tra control nào đã gây ra sự kiện PostPack
        /// </summary>
        /// <param name="page"></param>
        /// <returns>Control gây ra sự kiện PostPack</returns>
        public static System.Web.UI.Control GetPostBackControl(System.Web.UI.Page page)
        {
            System.Web.UI.Control postbackControlInstance = null;
            string postbackControlName = page.Request.Params.Get("__EVENTTARGET");
            if (postbackControlName != null && postbackControlName != string.Empty)
            {
                postbackControlInstance = page.FindControl(postbackControlName);
            }
            else
            {
                // handle the Button control postbacks
                for (int i = 0; i < page.Request.Form.Keys.Count; i++)
                {
                    postbackControlInstance = page.FindControl(page.Request.Form.Keys[i]);

                    if (postbackControlInstance is System.Web.UI.WebControls.Button)
                    {
                        return postbackControlInstance;
                    }
                }
            }
            return postbackControlInstance;
        }

        public static string FormatURLText(string source)
        {
            if (source.Trim().Length < 1)
                return "";
            source = FilterVietkey(source.Trim()).Trim().Replace(" ", "-").Replace("&", "-").Replace("\"", "")
            .Replace("'", "").Replace(":", "").Replace("“", "").Replace("”", "").Replace("/", "-").Replace("%", "").
            Replace(".", "").Replace("?", "");
            if (source.Length > 50)
                return source.Substring(0, 50);
            return source.ToLower();
        }

        public static bool IsIE6
        {
            get
            {
                if (HttpContext.Current.Request.Browser.Browser == "IE" && HttpContext.Current.Request.Browser.Version == "6.0")
                    return true;
                return false;
            }
        }

        public static string GetConfig(string configKey)
        {
            IData objData = Data.CreateData();
            try
            {
                objData.Connect();

                objData.CreateNewStoredProcedure("System_Config_Get");
                objData.AddParameter("@ConfigID", configKey);
                return objData.ExecStoreToString();
            }
            catch
            {
                return null;
            }
            finally
            {
                objData.Disconnect();
            }
        }

        public static bool IsUseCustomLogo
        {
            get
            {
                if (HttpContext.Current.Application["MD_System_UseCustomLogo"] == null)
                    HttpContext.Current.Application["MD_System_UseCustomLogo"] = GetConfig("MD_System_UseCustomLogo");
                return HttpContext.Current.Application["MD_System_UseCustomLogo"].ToString() == "1";
            }
        }

        public static string SetConfig(string configKey, string value)
        {
            IData objData = Data.CreateData();
            try
            {
                objData.Connect();
                objData.CreateNewStoredProcedure("System_Config_Set");
                objData.AddParameter("@ConfigID", configKey);
                objData.AddParameter("@ConfigValue", value);
                return objData.ExecStoreToString();
            }
            catch
            {
                return null;
            }
            finally
            {
                objData.Disconnect();
            }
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

        private static bool ColumnEqual(object objA, object objB)
        {

            if (objA == DBNull.Value && objB == DBNull.Value) //  both are DBNull.Value
                return true;
            if (objA == DBNull.Value || objB == DBNull.Value) //  only one is DBNull.Value
                return false;
            return (objA.Equals(objB));  // value type standard comparison
        }

        public static String GetObjectXML(Object obj)
        {
            System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(obj.GetType());
            StringBuilder str = new StringBuilder();
            System.Xml.XmlWriter objXML = System.Xml.XmlWriter.Create(str);
            x.Serialize(objXML, obj);
            return str.ToString();
        }
    }
}
