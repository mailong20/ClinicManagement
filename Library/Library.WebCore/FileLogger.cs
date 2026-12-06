using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace Library.WebCore
{
    /// <summary>
    /// Summary description for FileLogger.
    /// </summary>
    [Serializable]
    public class FileLogger
    {

        #region Variables

        private static string strLogPath = string.Empty;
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

        public static void LogAction(string description)
        {
            string logMessage = "[" + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "] " + description;
            try
            {
                if (string.IsNullOrEmpty(strLogPath))
                    strLogPath = "C:";
                if (!strLogPath.Contains(".txt") && !strLogPath.Contains(".log"))
                    strLogPath += "\\ERP_Error.log";
                FileStream f = new FileStream(strLogPath, objFileMode, FileAccess.Write);
                StreamWriter file = new StreamWriter(f);

                file.WriteLine(logMessage);
                file.Close();
            }
            catch
            {
            }

        }


        public static void LogAction(String strFileName, String description)
        {
            string logMessage = "[" + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "] " + description;
            //Trace.WriteLine(logMessage);

            try
            {
                if (string.IsNullOrEmpty(strLogPath))
                {
                    //strLogPath = System.Windows.Forms.Application.StartupPath;
                }
                if (!strLogPath.Contains(".txt") && !strLogPath.Contains(".log"))
                    strLogPath += "\\" + strFileName;

                FileStream f = new FileStream(strLogPath, objFileMode, FileAccess.Write);
                StreamWriter file = new StreamWriter(f);

                file.WriteLine(logMessage);
                file.Close();
            }
            catch
            {
            }

        }

        #endregion

    }
}
