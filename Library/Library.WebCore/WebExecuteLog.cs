using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.IO;

namespace Library.WebCore
{
    public class WebExecuteLog
    {
        public static void LogStartExecuteTime(String strGUID, String strLogID, String strTaskName, String strParams)
        {
            try
            {
                bool bolIsSaveExecuteLog = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsSaveExecuteLog"]);
                if (!bolIsSaveExecuteLog)
                    return;
                String strExecuteLogPath = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["ExecuteLogPath"]).Trim();
                String strStartExecuteLogFilePrefix = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["StartExecuteLogFilePrefix"]).Trim();
                strExecuteLogPath = strExecuteLogPath + "\\" + DateTime.Now.ToString("yyyy") + "\\" + DateTime.Now.ToString("MM") + "\\" + DateTime.Now.ToString("dd") + "\\";
                if (!Directory.Exists(strExecuteLogPath))
                    Directory.CreateDirectory(strExecuteLogPath);

                String strFilePath = strExecuteLogPath + strStartExecuteLogFilePrefix + DateTime.Now.ToString("yyyy_MM_dd") + ".log";

                String strClientIP = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; //HttpContext.Current.Request.Headers["X-Forwarded-For"];
                if (String.IsNullOrEmpty(strClientIP))
                    strClientIP = HttpContext.Current.Request.UserHostAddress;
                String strContent = HttpContext.Current.Request.Url + "|" + strLogID + "|" + strGUID + "|" + strClientIP + "|" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "|" + strTaskName + "|" + strParams + Environment.NewLine;
                System.IO.File.AppendAllText(strFilePath, strContent);
            }
            catch (Exception objEx)
            {
                LogError(objEx);
            }
        }

        public static void LogExecuteTime(String strGUID, String strLogID, String strTaskName, String strParams, String strLoginUser, DateTime dtStartTime)
        {
            LogExecuteTime(strGUID, strLogID, strTaskName, strParams, strLoginUser, dtStartTime, false);
        }


        public static void LogExecuteTime(String strGUID, String strLogID, String strTaskName, String strParams, String strLoginUser, DateTime dtStartTime, bool bolIsCheckHandShakeFalse)
        {
            LogExecuteTime(strGUID, strLogID, strTaskName, strParams, strLoginUser, dtStartTime, bolIsCheckHandShakeFalse, "", "", 0, false);
            
            /*try
            {
                bool bolIsSaveExecuteLog = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsSaveExecuteLog"]);
                if (!bolIsSaveExecuteLog)
                    return;
                String strExecuteLogPath = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["ExecuteLogPath"]).Trim();
                String strExecuteLogFilePrefix = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["ExecuteLogFilePrefix"]).Trim();
                strExecuteLogPath = strExecuteLogPath + "\\" + DateTime.Now.ToString("yyyy") + "\\" + DateTime.Now.ToString("MM") + "\\" + DateTime.Now.ToString("dd") + "\\";
                if (!Directory.Exists(strExecuteLogPath))
                    Directory.CreateDirectory(strExecuteLogPath);


                String strFilePath = strExecuteLogPath + strExecuteLogFilePrefix + DateTime.Now.ToString("yyyy_MM_dd") + ".log";
                TimeSpan objInterval = DateTime.Now - dtStartTime;
                String strClientIP = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; //HttpContext.Current.Request.Headers["X-Forwarded-For"];

                if (String.IsNullOrEmpty(strClientIP))
                    strClientIP = HttpContext.Current.Request.UserHostAddress;
                String strContent = HttpContext.Current.Request.Url + "|" + strLogID + "|" + strGUID + "|" + strClientIP + "|" + strLoginUser + "|" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "|" + strTaskName + "|" + strParams + "|" + objInterval.TotalMilliseconds.ToString() + "|" + bolIsCheckHandShakeFalse.ToString() + Environment.NewLine;
                System.IO.File.AppendAllText(strFilePath, strContent);
            
            }
            catch (Exception objEx)
            {
                LogError(objEx);
            }*/

        }

        public static void LogExecuteTime(String strGUID, String strLogID, String strTaskName, String strParams, String strLoginUser, DateTime dtStartTime,  String strCertificateString, String strLoginLogID, int intLoginStoreID)
        {
            LogExecuteTime(strGUID, strLogID, strTaskName, strParams, strLoginUser, dtStartTime, false, strCertificateString, strLoginLogID, intLoginStoreID, false);
        }


        public static void LogExecuteTime(String strGUID, String strLogID, String strTaskName, String strParams, String strLoginUser, DateTime dtStartTime, bool bolIsCheckHandShakeFalse, String strCertificateString, String strLoginLogID, int intLoginStoreID, bool bolIsLoadFromCache)
        {
            try
            {
                bool bolIsSaveExecuteLog = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsSaveExecuteLog"]);
                if (!bolIsSaveExecuteLog)
                    return;
                String strExecuteLogPath = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["ExecuteLogPath"]).Trim();
                String strExecuteLogFilePrefix = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["ExecuteLogFilePrefix"]).Trim();
                strExecuteLogPath = strExecuteLogPath + "\\" + DateTime.Now.ToString("yyyy") + "\\" + DateTime.Now.ToString("MM") + "\\" + DateTime.Now.ToString("dd") + "\\";
                if (!Directory.Exists(strExecuteLogPath))
                    Directory.CreateDirectory(strExecuteLogPath);


                String strFilePath = strExecuteLogPath + strExecuteLogFilePrefix + DateTime.Now.ToString("yyyy_MM_dd") + ".log";
                TimeSpan objInterval = DateTime.Now - dtStartTime;
                String strClientIP = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; //HttpContext.Current.Request.Headers["X-Forwarded-For"];

                if (String.IsNullOrEmpty(strClientIP))
                    strClientIP = HttpContext.Current.Request.UserHostAddress;
                String strContent = HttpContext.Current.Request.Url + "|" + strLogID + "|" + strGUID + "|" + strClientIP + "|" + strLoginUser + "|" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "|" + strTaskName + "|" + strParams + "|" + objInterval.TotalMilliseconds.ToString() + "|" + bolIsCheckHandShakeFalse.ToString() + "|" + strCertificateString + "|" + strLoginLogID + "|" + intLoginStoreID.ToString() + "|" + bolIsLoadFromCache.ToString() + Environment.NewLine;
                System.IO.File.AppendAllText(strFilePath, strContent);

            }
            catch (Exception objEx)
            {
                LogError(objEx);
            }
        }


        public static void LogAction(String strActionContent)
        {
            try
            {
                String strExecuteLogPath = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["ExecuteLogPath"]).Trim();

                strExecuteLogPath = strExecuteLogPath + "\\" + DateTime.Now.ToString("yyyy") + "\\" + DateTime.Now.ToString("MM") + "\\" + DateTime.Now.ToString("dd") + "\\";
                if (!Directory.Exists(strExecuteLogPath))
                    Directory.CreateDirectory(strExecuteLogPath);

                String strFilePath = strExecuteLogPath + "Action.log";

                String strClientIP = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; //HttpContext.Current.Request.Headers["X-Forwarded-For"];

                if (String.IsNullOrEmpty(strClientIP))
                    strClientIP = HttpContext.Current.Request.UserHostAddress;
                String strContent = DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "[" + strClientIP + "]" + strActionContent + Environment.NewLine;
                System.IO.File.AppendAllText(strFilePath, strContent);
            }
            catch (Exception objEx)
            {
                LogError(objEx);
            }
        }

        public static void LogError(Exception objEx)
        {
            LogError(objEx.ToString());
        }


        public static void LogError(String strActionContent)
        {
            try
            {
                String strExecuteLogPath = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["ExecuteLogPath"]).Trim();

                String strExecuteLogPath2 = strExecuteLogPath + "\\ErrorLog\\" + DateTime.Now.ToString("yyyy") + "\\" + DateTime.Now.ToString("MM") + "\\" + DateTime.Now.ToString("dd") + "\\";
                if (!Directory.Exists(strExecuteLogPath))
                    Directory.CreateDirectory(strExecuteLogPath);
                
                if (!Directory.Exists(strExecuteLogPath2))
                    Directory.CreateDirectory(strExecuteLogPath2);


                String strFilePath = strExecuteLogPath + "\\ErrorLog.log";
                String strFilePath2 = strExecuteLogPath2 + "\\ErrorLog.log";

                String strClientIP = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; //HttpContext.Current.Request.Headers["X-Forwarded-For"];

                if (String.IsNullOrEmpty(strClientIP))
                    strClientIP = HttpContext.Current.Request.UserHostAddress;
                String strContent = DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "[" + strClientIP + "]" + strActionContent + Environment.NewLine;
                System.IO.File.AppendAllText(strFilePath, strContent);
                System.IO.File.AppendAllText(strFilePath2, strContent);
            }
            catch (Exception objEx)
            {

            }
        }


    }
}
