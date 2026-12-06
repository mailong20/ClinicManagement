using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
namespace Library.DataAccess
{
    class SystemConfig
    {
        private static String strConnect = string.Empty;
        protected const string strPasswordConnect = "271118@dl#"; //Dùng để mã hóa chuỗi kết nối
        public static String ConnectionString
        {
            get { return SystemConfig.strConnect; }
            set { SystemConfig.strConnect = value; }
        }
        public static bool LoadConfig()
        {
            // Get ConnectionString from WebConfig first
            String strConn = string.Empty;
            if (System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionString"] != null)
                strConn = System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            bool bolIsConnectionStringEncrypted = true;
            if (System.Configuration.ConfigurationManager.AppSettings["IsConnectionStringEncrypted"] != null)
                bolIsConnectionStringEncrypted = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsConnectionStringEncrypted"]);
            if(!bolIsConnectionStringEncrypted)
               strConn = Encrypt(strConn, strPasswordConnect);
            SystemConfig.ConnectionString = strConn;
            Properties.Settings.Default.Save();
            return true;
        }
        protected static String Encrypt(String strText, String strPassword)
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
    }
}
