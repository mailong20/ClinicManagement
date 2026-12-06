using System;
using System.Xml;
using System.Collections;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Data;
//using Library.DataAccess;

namespace Library.AppCore
{
    public class SystemConfig
    {
        #region Khai báo biến
        private const String WEBSERVICEHOST_LIST_FILE = "WShost.ini";
        private const String BASE_ENCRYPTKEY = "358wsh%desvbyhgb12345#";
        private static Hashtable hstbParameter = null;
        private static String strConn = "";
        private static String strPasswordStatic3 = "25251325@gmail.com"; //Dùng để mã hóa chuỗi kết nối dùng cho phương thức tĩnh
        private String strConfigFile = "config.ini";
        public static String strEncryptKey = "qwertyuiopas"; //Dùng để mã hóa giá trị các keyvalue
        private String strEncryptKey2 = "qwertyuiopas"; //Dùng để mã hóa nội dung file
        private String strPassword3 = "25251325@gmail.com"; //Dùng để mã hóa chuỗi kết nối
        private static Company objDefaultCompany = null;
        private static Hashtable hstbWebServiceHostList = new Hashtable();
        private static String strCertificateString = "";
        private static String strCertificateString2 = "";
        private static String strSSOServiceHostURL = "";
        private static DataTable tblWebServiceHostListCache = null;
        protected static int intConfigStoreID = 0;
        private static string strSalePoint = string.Empty;
        #endregion

        #region Properties

        public static string strConnect
        {
            get
            {
                if (hstbParameter == null)
                    return string.Empty;
                return strConn;
            }
        }

        public static int intDefaultStoreID
        {
            get
            {
                return SystemConfig.intConfigStoreID;
            }
        }

        public static int ConfigStoreID
        {
            get { return SystemConfig.intConfigStoreID; }
        }

        public static int CashNumber
        {
            get
            {
                try
                {
                    if (hstbParameter["CashNumber"] == null)
                        return 1;
                    return Convert.ToInt32(hstbParameter["CashNumber"]);
                }
                catch
                {
                    return 1;
                }
            }
        }

        public static string strVersion
        {
            get
            {
                return Convert.ToString(hstbParameter["Version"]).Trim();
            }
        }

        public static string strLastUpdate
        {
            get
            {
                return Convert.ToString(hstbParameter["LastUpdate"]).Trim();
            }
        }

        public Hashtable ListParameter
        {
            get
            {
                return hstbParameter;
            }
        }

        public static Company DefaultCompany
        {
            get { return SystemConfig.objDefaultCompany; }
            set { SystemConfig.objDefaultCompany = value; }
        }


        public static Hashtable WebServiceHostList
        {
            get { return SystemConfig.hstbWebServiceHostList; }
            set { SystemConfig.hstbWebServiceHostList = value; }
        }

        public static String CertificateString
        {
            get { return SystemConfig.strCertificateString; }
            set { SystemConfig.strCertificateString = value; }
        }

        public static String CertificateString2
        {
            get { return SystemConfig.strCertificateString2; }
            set { SystemConfig.strCertificateString2 = value; }
        }


        public static String SSOServiceHostURL
        {
            get { return SystemConfig.strSSOServiceHostURL; }
            set { SystemConfig.strSSOServiceHostURL = value; }
        }

        public static DataTable WebServiceHostListCache
        {
            get { return SystemConfig.tblWebServiceHostListCache; }
            set { SystemConfig.tblWebServiceHostListCache = value; }
        }
        /// <summary>
        /// Điểm bán hàng (Quầy)
        /// </summary>
        public static string SalePoint
        {
            get { return strSalePoint; }
        }

        #endregion

        #region Phương thức khởi tạo

        public SystemConfig(String strEncryptKey)
        {
            SystemConfig.strEncryptKey = strEncryptKey;
            hstbParameter = new Hashtable();
        }

        public SystemConfig()
        {
            SystemConfig.strEncryptKey = Globals.GetBoardSerial();
            hstbParameter = new Hashtable();
        }

        #endregion

        #region Các phương thức public quản lý tham số cấu hình : lấy, thêm, sửa, xóa

        public static bool IsParameterExist(String strKey)
        {
            return hstbParameter.ContainsKey(strKey.Trim());
        }

        public static String GetParameter(String strKey)
        {
            if (!hstbParameter.ContainsKey(strKey.Trim()))
                return "";

            if (strKey.Contains("ConnectStr"))
                return EncryptStatic(Convert.ToString(hstbParameter[strKey.Trim()]), strPasswordStatic3);
            else
                return Convert.ToString(hstbParameter[strKey.Trim()]);
        }

        public void ClearAllParameter()
        {
            hstbParameter.Clear();
        }

        public void AddParameter(String strKey, String strValue)
        {
            hstbParameter.Add(strKey, strValue);
        }

        public void EditParameter(String strKey, String strValue)
        {
            hstbParameter.Remove(strKey);
            hstbParameter.Add(strKey, strValue);
        }

        public void RemoveParameter(String strKey)
        {
            hstbParameter.Remove(strKey);
        }


        #endregion

        #region Phương thức public đọc và ghi cấu hình

        private String Encrypt(String strText, String strPassword)
        {
            byte[] clearData = System.Text.Encoding.Unicode.GetBytes(strText);
            byte[] bSalt = new byte[] { 0x50, 0x76, 0x61, 0x6e, 0x21, 0x4d, 0x65, 0x64, 0x76, 0x15, 0x64, 0x65, 0x76 };

            System.Security.Cryptography.PasswordDeriveBytes pdb = new System.Security.Cryptography.PasswordDeriveBytes(strPassword, bSalt);

            MemoryStream ms = new MemoryStream();
            System.Security.Cryptography.Rijndael alg = System.Security.Cryptography.Rijndael.Create();

            alg.Key = pdb.GetBytes(32);
            alg.IV = pdb.GetBytes(16);

            System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, alg.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write);
            cs.Write(clearData, 0, clearData.Length);
            cs.Close();

            return Convert.ToBase64String(ms.ToArray());
        }

        private static String EncryptStatic(String strText, String strPassword)
        {
            byte[] clearData = System.Text.Encoding.Unicode.GetBytes(strText);
            byte[] bSalt = new byte[] { 0x50, 0x76, 0x61, 0x6e, 0x21, 0x4d, 0x65, 0x64, 0x76, 0x15, 0x64, 0x65, 0x76 };

            System.Security.Cryptography.PasswordDeriveBytes pdb = new System.Security.Cryptography.PasswordDeriveBytes(strPassword, bSalt);

            MemoryStream ms = new MemoryStream();
            System.Security.Cryptography.Rijndael alg = System.Security.Cryptography.Rijndael.Create();

            alg.Key = pdb.GetBytes(32);
            alg.IV = pdb.GetBytes(16);

            System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, alg.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write);
            cs.Write(clearData, 0, clearData.Length);
            cs.Close();

            return Convert.ToBase64String(ms.ToArray());
        }

        
        protected Hashtable NewLoadConfig(String strFileName, String strPassword, String strPassValue)
        {
            Hashtable hstbParameter = new Hashtable();

            try
            {
                DataTable tblConfig = DataTableClass.ReadEncryptFileToDataTable(strFileName, strPassword);
                foreach (DataRow objRow in tblConfig.Rows)
                {
                    String strKey = Convert.ToString(objRow["ConfigKey"]).Trim();
                    String strValue = EncryptDecrypt.Decrypt(Convert.ToString(objRow["ConfigValue"]).Trim(), strPassValue);
                    hstbParameter.Add(strKey, strValue);
                }
            }
            catch (Exception objEx)
            {
                FileLogger.LogAction(objEx);
                return new Hashtable();
            }

            return hstbParameter;
        }
 
        public void NewWriteConfig()
        {
            NewWriteConfig(strConfigFile, strEncryptKey2, strEncryptKey);
        }

        public void NewWriteConfig(String strFileName, String strPassword, String strPassValue)
        {
            DataTable tblConfig = CreateConfigTable();
            foreach (Object objKey in hstbParameter.Keys)
            {
                DataRow objRow = tblConfig.NewRow();
                objRow["ConfigKey"] = Convert.ToString(objKey).Trim();
                objRow["ConfigValue"] = EncryptDecrypt.Encrypt(Convert.ToString(hstbParameter[objKey]).Trim(), strPassValue);
                tblConfig.Rows.Add(objRow);
            }
            DataTableClass.WriteDataTableToEncryptFile(tblConfig, strFileName, strPassword);
        }

        private DataTable CreateConfigTable()
        {
            DataTable tblResult = new DataTable("Config");
            tblResult.Columns.Add("ConfigKey", typeof(String));
            tblResult.Columns.Add("ConfigValue", typeof(String));
            return tblResult;
        }



        #endregion

        #region Phương thức private đọc và ghi file cấu hình

        private static String ReadFile(String strFileName)
        {
            //FileLogger.LogAction("FileName: " + strFileName);
            //FileLogger.LogAction("FullPath: " + Path.GetFullPath(strFileName));
            //FileLogger.LogAction("FullPath2: " + Application.StartupPath + "\\" + strFileName);
            strFileName = Application.StartupPath + "\\" + strFileName;
            if (!File.Exists(strFileName))
                return "";
            //File objFile = File.
            //MessageBox.Show(Path.GetFullPath(strFileName));
            //strFileName = Path.GetFullPath(strFileName);

            String strReturn = "";
            FileStream f = new FileStream(strFileName, FileMode.Open, FileAccess.Read);

            StreamReader sr = new StreamReader(f);
            strReturn = sr.ReadToEnd();
            sr.Close();
            f.Close();
            return strReturn;
        }

        private static void WriteFile(String strFileName, String strContent)
        {
            FileStream f = new FileStream(strFileName, FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(f);
            sw.Write(strContent);
            sw.Close();
            f.Close();
        }

        #endregion

        #region Obsolete Methods
        // phương thức này dùng để dùng trong việc test các module
        // không nên dùng vào việc khác
        // Lưu Thăng Phát

  
        public static DataTable CreateWebServiceHostListCache()
        {
            DataTable tblWebServiceHostList = new DataTable("WebServiceHostListCache");
            tblWebServiceHostList.Columns.Add("HostName", typeof(String));
            tblWebServiceHostList.Columns.Add("HostURL", typeof(String));
            tblWebServiceHostList.Columns.Add("IsPreHandShake", typeof(bool));
            tblWebServiceHostList.Columns.Add("IsHandShake", typeof(bool));
            tblWebServiceHostList.Columns.Add("GUID", typeof(String));
            tblWebServiceHostList.Columns.Add("EncryptKey", typeof(String));
            tblWebServiceHostList.Columns.Add("UnEventTime", typeof(double));
            return tblWebServiceHostList;

        }

        private static DataTable LoadWebServiceHostListCache()
        {
            String strFileEncryptKey = strEncryptKey + BASE_ENCRYPTKEY;
            DataTable tblWebServiceHostList = null;
            try
            {
                DataSet dsTemp = new DataSet();
                String strContent = ReadFile(WEBSERVICEHOST_LIST_FILE);
                if (strContent.Length > 0)
                {
                    strContent = EncryptDecrypt.Decrypt(strContent, strFileEncryptKey);
                    StringReader objStringReader = new StringReader(strContent);
                    dsTemp.ReadXml(objStringReader);
                    //dsTemp.ReadXml(WEBSERVICEHOST_LIST_FILE);
                    if (dsTemp.Tables.Count > 0)
                        tblWebServiceHostList = dsTemp.Tables[0].Copy();
                }
            }
            catch (Exception objEx)
            {
                FileLogger.LogAction(objEx);
            }
            if (tblWebServiceHostList == null)
                tblWebServiceHostList = CreateWebServiceHostListCache();

            return tblWebServiceHostList;
        }



        #endregion

    }
}
