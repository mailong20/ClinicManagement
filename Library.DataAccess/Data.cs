using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
namespace Library.DataAccess
{
    [Serializable]
    public class Data
    {
        #region Constants
        // Tên tham số Out mặc định trả về trong StoredProcedure (Oracle)
        protected const String DEFAULT_OUT_PARAMETER = "v_Out";
        // Kích thước vùng nhớ mặc định cho tham số Out trong StoredProcedure (Oracle)
        protected const int DEFAULT_OUT_PARAMETER_LENGTH = 4000;
        protected const string strPasswordConnect = "271118@dl#";
        public enum DATABASETYPE
        {
            NONE = 0,
            SQLSERVER = 1,
            ORACLE = 2,
            MySQL = 3,
            MsAccess = 4
        }

        #endregion
        #region Variable
        protected String strConnect = string.Empty;
        #endregion
        #region Init Connection
        public static IData CreateData()
        {
            if (String.IsNullOrEmpty(SystemConfig.ConnectionString))
                SystemConfig.LoadConfig();
            return Data.CreateData(SystemConfig.ConnectionString);
        }
        public static IData CreateData(String strConnect)
        {
            if (string.IsNullOrEmpty(strConnect))
            {
                return CreateData();
            }
            else
                return CreateData(strConnect, true);
        }
        public static IData CreateData(String strConnect, bool bolIsCrypt)
        {
            DATABASETYPE enumDBType = RegconizeStringConnect(bolIsCrypt ? Decrypt(strConnect) : strConnect);

            switch (enumDBType)
            {
                case DATABASETYPE.SQLSERVER:
                    return new SQLData(bolIsCrypt ? strConnect : Encrypt(strConnect));
                //case DATABASETYPE.ORACLE:
                //    return new OracleData(bolIsCrypt ? strConnect : Encrypt(strConnect));
                //case DATABASETYPE.MySQL:
                //    return new MySQLData(bolIsCrypt ? strConnect : Encrypt(strConnect));
                case DATABASETYPE.MsAccess:
                    return new AccessData(bolIsCrypt ? strConnect : Encrypt(strConnect));
                default:
                    return null;
            }
        }

        #endregion
        /// <summary>
        /// Nhận dạng loại CSDL từ chuỗi kết nối
        /// </summary>
        /// <param name="strConnect"></param>
        /// <returns></returns>
        protected static DATABASETYPE RegconizeStringConnect(String strConnect)
        {
            String[] strOracle = { "Data Source", "User ID", "Password", "Unicode" };
            String[] strSQLSvr = { "Server", "DataBase", "UID", "Pwd", "Data Source", "User ID", "Password", "Initial Catalog" };
            String[] strMySQL = { "Server", "User ID", "Password", "DataBase" };
            String[] strMsAccess = { "Provider", "Microsoft", "Jet", "OLEDB", "Data Source" };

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

            //---------------------------------------------------------
            // Đếm sự có mặt của các từ khóa MsAccess trong chuỗi kết nối
            int intMsAccessCount = 0;

            // Đếm tần suất xuất hiện của từ khóa Ora
            //intMySqlCount += strConnect.ToUpper().Split(new String[] { "ORA" }, StringSplitOptions.None).Length;

            for (int i = 0; i < strMsAccess.Length; i++)
                if (strConnect.ToUpper().Contains(strMsAccess[i].ToUpper()))
                    intMsAccessCount++;

            if (intMySqlCount >= 4)
                return DATABASETYPE.MySQL;

            if (intMsAccessCount >= 5)
                return DATABASETYPE.MsAccess;

            // Trả về loại CSDL có nhiều từ khóa hơn
            return intOraCount >= intSqlCount ? DATABASETYPE.ORACLE : DATABASETYPE.SQLSERVER;
        }
        /// <summary>
        /// Giải mã chuỗi kết nối
        /// </summary>
        /// <param name="strText"></param>
        /// <param name="strPassword"></param>
        /// <returns></returns>
        public static String Decrypt(String strText)
        {
            if (strText.Trim().Length == 0)
                return string.Empty;

            byte[] cipherData = Convert.FromBase64String(strText);
            byte[] bSalt = new byte[] { 0x50, 0x76, 0x61, 0x6e, 0x21, 0x4d, 0x65, 0x64, 0x76, 0x15, 0x64, 0x65, 0x76 };

            System.Security.Cryptography.PasswordDeriveBytes pdb = new System.Security.Cryptography.PasswordDeriveBytes(strPasswordConnect, bSalt);

            MemoryStream ms = new MemoryStream();
            System.Security.Cryptography.Rijndael alg = System.Security.Cryptography.Rijndael.Create();

            alg.Key = pdb.GetBytes(32);
            alg.IV = pdb.GetBytes(16);

            System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, alg.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write);
            cs.Write(cipherData, 0, cipherData.Length);
            cs.Close();

            return System.Text.Encoding.Unicode.GetString(ms.ToArray());
        }
        /// <summary>
        /// Mã hóa chuỗi kết nối
        /// </summary>
        /// <param name="strText"></param>
        /// <param name="strPassword"></param>
        /// <returns></returns>
        public static String Encrypt(String strText)
        {
            String strPassword = strPasswordConnect;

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
