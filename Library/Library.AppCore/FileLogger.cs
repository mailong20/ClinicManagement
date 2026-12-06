using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Windows.Forms;

namespace Library.AppCore
{
    public class FileLogger
    {

        #region Variables

        public static string strLogPath = "";
        private static FileMode objFileMode = FileMode.Append;

        #endregion

        #region Properties

        public static FileMode FileMode
        {
            get { return FileLogger.objFileMode; }
            set { FileLogger.objFileMode = value; }
        }

        public static string LogPath
        {
            get { return FileLogger.strLogPath; }
            set { FileLogger.strLogPath = value; }
        }

        #endregion

        #region Contructors

        public FileLogger()
        {
        }

        #endregion

        #region Functions

        public static void LogAction(Exception exceptionToLog)
        {
            StringBuilder sb = new StringBuilder(Environment.NewLine);
            sb.Append("----------------------------------");
            sb.Append(Environment.NewLine);
            sb.Append("             ERROR");
            sb.Append(Environment.NewLine);
            sb.Append("---------------------------------");
            sb.Append(Environment.NewLine);
            sb.Append(exceptionToLog.Message);
            sb.Append(Environment.NewLine);
            sb.Append("---------------------------------");
            sb.Append(Environment.NewLine);
            sb.Append(exceptionToLog.Message);
            sb.Append(Environment.NewLine);
            sb.Append(exceptionToLog.StackTrace);
            sb.Append(Environment.NewLine);
            if (exceptionToLog.InnerException != null)
            {
                sb.Append("-------- Inner Exception --------");
                sb.Append(Environment.NewLine);
                sb.Append(exceptionToLog.InnerException.Message);
                sb.Append(Environment.NewLine);
                sb.Append(exceptionToLog.InnerException.StackTrace);
                sb.Append(Environment.NewLine);
            }
            sb.Append("---------------------------------");
            LogAction(sb.ToString());
        }

        public static void LogAction(string strTitle, string strContent, string strEvent, string strUserName, int intLocation)
        {
            StringBuilder sb = new StringBuilder(Environment.NewLine);
            sb.Append("-----------------------------------------------------------------------------------------");
            sb.Append(Environment.NewLine);
            sb.Append("CHI TIẾT LỖI");
            sb.Append(Environment.NewLine);
            sb.Append("-----------------------------------------------------------------------------------------");
            sb.Append(Environment.NewLine);
            sb.Append("Tiêu đề: " + strTitle);
            sb.Append(Environment.NewLine);
            sb.Append("Sự kiện: " + strEvent);
            sb.Append(Environment.NewLine);
            sb.Append("Người dùng: " + strUserName);
            sb.Append(Environment.NewLine);
            sb.Append("Mã kho: " + intLocation.ToString());
            sb.Append(Environment.NewLine);
            sb.Append("Nội dung:");
            sb.Append(Environment.NewLine);
            sb.Append(strContent);
            sb.Append(Environment.NewLine);
            sb.Append("---------------------------------------------------------------------------------------");
            sb.Append(Environment.NewLine);
            sb.Append(Environment.NewLine);
            LogAction(sb.ToString());
        }

        public static void LogAction(String strFileName, String description)
        {
            string logMessage = "[" + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "] " + description;
            string strFilePath = string.Empty;
            if (strLogPath.Length > 0)
                strFilePath = strLogPath + "\\" + strFileName;
            else strFilePath = Application.StartupPath + "\\" + strFileName;

            String strFilePath1 = String.Empty;
            try
            {
                for (int i = 0; i < 100; i++)
                {
                    strFilePath1 = strFilePath.Replace(".txt", "_" + i + ".txt").Replace(".log", "_" + i + ".log");
                    FileInfo objFile = new FileInfo(strFilePath1);
                    if (objFile.Length < 5000000)
                    {
                        break;
                    }
                }
            }
            catch
            {
            }
            using (StreamWriter sw = new StreamWriter(strFilePath1, true))
            {
                sw.WriteLine(logMessage);
            }
        }

        public static void LogAction(string description)
        {
            LogAction("ERP_Error.log", description);
        }

        #endregion

    }
}
