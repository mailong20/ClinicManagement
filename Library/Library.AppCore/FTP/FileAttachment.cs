using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Collections;

namespace Library.AppCore.FTP
{
    public class FileAttachment
    {
        #region Variables

        private static int intFTPID = 0;
        private static String strFTPServer = "";
        private static int intFTPPort = 21;
        private static String strFTPUserName = "";
        private static String strFTPPassword = "";
        private static String strFTPSaveFolder = "";

        private String strLocalFilePath = "";
        private String strFilePath= "";
        private String strFileName = string.Empty;

        #endregion

        #region Properties
        public String FileName
        {
            get { return strFileName; }
            set { strFileName= value; }
        }
        public String FilePath
        {
            get { return strFilePath; }
            set { strFilePath= value; }
        }

        public static int FTPID
        {
            get { return intFTPID; }
            set { intFTPID = value; }
        }

        public static String FTPServer
        {
            get { return strFTPServer; }
            set { strFTPServer = value; }
        }

        public static int FTPPort
        {
            get { return intFTPPort; }
            set { intFTPPort = value; }
        }

        public static String FTPUserName
        {
            get { return strFTPUserName; }
            set { strFTPUserName = value; }
        }

        public static String FTPPassword
        {
            get { return strFTPPassword; }
            set { strFTPPassword = value; }
        }

        public static String FTPSaveFolder
        {
            get { return FileAttachment.strFTPSaveFolder; }
            set { FileAttachment.strFTPSaveFolder = value; }
        }


        public String LocalFilePath
        {
            get { return strLocalFilePath; }
            set { strLocalFilePath = value; }
        }

        #endregion

        public FileAttachment()
        {

        }
        public FileAttachment(string strFilePath_,string strLocalFilePath_,string strFileName_)
        {
            strFilePath = strFilePath_;
            strLocalFilePath = strLocalFilePath_;
            strFileName = strFileName_;
        }

        /// <summary>
        /// Thêm tập tin đính kèm
        /// 
        /// </summary>
        public bool AddAttachment()
        {
            String strUniqueID = Guid.NewGuid().ToString();
            if (strFTPSaveFolder.Length > 0)
            {
                strFilePath = strFTPSaveFolder + "/" + strUniqueID + "_" + strFileName;
            }
            else strFilePath = strUniqueID + "_" + strFileName;
            if (!Upload())
                return false;
            return true;
        }

        public bool AddAttachment(string strFilePath_)
        {
            strFilePath = strFilePath_;
            if(!Upload())
                return false;
            return true;
        }

        public bool Upload()
        {
            return Upload(this.strFilePath, this.strLocalFilePath);
        }

        public bool Upload(String strFilePath, String strLocalFilePath)
        {
            FTP ftplib = new FTP();

            try
            {
                ftplib.Connect(strFTPServer, intFTPPort, strFTPUserName, strFTPPassword);
            }
            catch(Exception objExc)
            {
                FileLogger.LogAction(objExc);
                return false;
            }

            try
            {
                int perc = 0;

                if (!ftplib.IsConnected)
                {
                    ftplib.Disconnect();
                    return false;
                }

                String strServerLink = strFilePath.Replace("//", "/").Replace("\\", "/");
                strLocalFilePath = strLocalFilePath.Replace("\\\\", "\\");

                try
                {
                    ftplib.OpenUpload(strLocalFilePath, "/" + strServerLink);
                }
                catch
                {
                    ftplib.OpenUpload(strLocalFilePath, strServerLink);
                }

                while (ftplib.DoUpload() > 0)
                    perc = (int)(((ftplib.BytesTotal) * 100) / ftplib.FileSize);
            }
            catch (Exception objExec)
            {
                FileLogger.LogAction(objExec);
                return false;
            }
            finally
            {
                ftplib.Disconnect();
            }
            return true;
        }

        /// <summary>
        /// Tạo 1 thư mục trên FTP
        /// </summary>
        /// <param name="strPath"></param>
        /// <returns></returns>
        private void CreateFTPFolder(string strPath)
        {
            FTP objFTP = new FTP();

            objFTP.Connect(strFTPServer, intFTPPort, strFTPUserName, strFTPPassword);

            strPath = strPath.Replace("//", "/");

            if (strPath.Substring(0, 1) != "/")
                strPath = "/" + strPath;

            if (strPath.Substring(strPath.Length - 1, 1) == "/")
                strPath = strPath.Substring(0, strPath.Length - 1);

            try
            {
                objFTP.MakeDir(strPath);
            }
            catch (Exception objExc)
            {
                FileLogger.LogAction(objExc);
            }
            finally
            {
                objFTP.Disconnect();
            }
        }

        /// <summary>
        /// Tạo 1 thư mục trên FTP (Tạo thư mục cha nếu thư mục cha không tồn tại)
        /// </summary>
        /// <param name="strPath"></param>
        /// <returns></returns>
        public void CreateFTPFolders(string strPath)
        {
            strPath = strPath.Replace("//", "/");

            if (strPath.Substring(0, 1) == "/")
                strPath = strPath.Substring(1, strPath.Length - 1);

            if (strPath.Substring(strPath.Length - 1, 1) == "/")
                strPath = strPath.Substring(0, strPath.Length - 1);

            string[] strPaths = strPath.Split('/');

            string strPathTmp = "/";

            for (int i = 0; i < strPaths.Length; ++i)
            {
                strPathTmp += "/" + strPaths[i];
                CreateFTPFolder(strPathTmp);
            }
        }

        public bool Download()
        {
            return Download(this.strFilePath, this.strLocalFilePath);
        }

        public bool Download(String strFilePath, String strLocalFilePath)
        {
            FTP ftplib = new FTP();

            try
            {
                //strFTPServer = "127.0.0.1"; strFTPUserName = "test"; strFTPPassword = "123456";
                ftplib.Connect(strFTPServer, intFTPPort, strFTPUserName, strFTPPassword);
            }
            catch(Exception objExc)
            {
                FileLogger.LogAction(objExc);
                return false;
            }

            String strServerLink = strFilePath.Replace("//", "/").Replace("\\", "/");
            strLocalFilePath = strLocalFilePath.Replace("\\\\", "\\");

            try
            {
                if (!ftplib.IsConnected)
                {
                    ftplib.Disconnect();
                    return false;
                }

                try
                {
                    ftplib.OpenDownload("/" + strServerLink, strLocalFilePath, false);
                }
                catch
                {
                    ftplib.OpenDownload(strServerLink, strLocalFilePath, false);
                }

                while (ftplib.DoDownload() > 0)
                {
                }
            }
            catch (Exception objExec)
            {
                FileLogger.LogAction(objExec);
                return false;
            }
            finally
            {
                ftplib.Disconnect();
            }

            return true;
        }

        public String GetWorkingDirectory()
        {
            FTP ftplib = new FTP();

            try
            {
                //strFTPServer = "127.0.0.1"; strFTPUserName = "test"; strFTPPassword = "123456";
                ftplib.Connect(strFTPServer, intFTPPort, strFTPUserName, strFTPPassword);
            }
            catch(Exception objExc)
            {
                FileLogger.LogAction(objExc);
                return string.Empty;
            }

            String WorkingDirectory = string.Empty;
            try
            {
                if (!ftplib.IsConnected)
                {
                    ftplib.Disconnect();
                    return string.Empty;
                }

                WorkingDirectory = ftplib.GetWorkingDirectory();
            }
            catch (Exception objExec)
            {
                FileLogger.LogAction(objExec);
                return string.Empty;
            }
            finally
            {
                ftplib.Disconnect();
            }

            return WorkingDirectory;
        }

        public string[] GetFilesInFolder(string strFolderName)
        {
            string[] Files;
            FTP ftplib = new FTP();

            try
            {
                //strFTPServer = "127.0.0.1"; strFTPUserName = "test"; strFTPPassword = "123456";
                ftplib.Connect(strFTPServer, intFTPPort, strFTPUserName, strFTPPassword);
            }
            catch(Exception objExc)
            {
                FileLogger.LogAction(objExc);
                return new string[] { string.Empty };
            }

            String strReturn = string.Empty;
            try
            {
                if (!ftplib.IsConnected)
                {
                    ftplib.Disconnect();
                    return new string[] { string.Empty };
                }

                Files = ftplib.GetFilesInFolder(strFolderName);
            }
            catch (Exception objExec)
            {
                FileLogger.LogAction(objExec);
                return new string[] { string.Empty };
            }
            finally
            {
                ftplib.Disconnect();
            }

            return Files;
        }

        private bool IsDBNull(object objObject)
        {
            return Convert.IsDBNull(objObject);
        }
    }
}
