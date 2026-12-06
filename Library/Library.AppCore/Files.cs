using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Library.AppCore
{
    public class Files
    {
        //private String strFileName = "";
        public Files()
        {
        }

        public static bool SaveFile(String strFileName, String strContent)
        {
            try
            {
                FileStream f = new FileStream(strFileName, FileMode.Create, FileAccess.Write);
                StreamWriter sw = new StreamWriter(f);
                sw.Write(strContent);
                sw.Close();
                f.Close();
            }
            catch (FileNotFoundException)
            {
                return false;
            }
            return true;
        }

        public static String LoadFile(String strFileName)
        {
            if (!File.Exists(strFileName))
                return "";
            String strResult = "";

            try
            {
                FileStream f = new FileStream(strFileName, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(f);
                strResult = sr.ReadToEnd();
                sr.Close();
                f.Close();
            }
            catch (FileNotFoundException)
            {
                strResult = "";
            }

            return strResult;
        }

        public static string CreateTempFile(byte[] objFileContent)
        {
            string strPath = "";
            FileStream fs;
            BinaryWriter bw;

            if (objFileContent != null && objFileContent.Length > 0)
            {
                strPath = Path.GetTempFileName();
                fs = new FileStream(strPath, FileMode.OpenOrCreate, FileAccess.Write);
                bw = new BinaryWriter(fs);
                bw.Write(objFileContent, 0, objFileContent.Length);
                bw.Flush();

                bw.Close();
                fs.Close();
            }

            return strPath;
        }

        public static byte[] GetBinaryData(System.Drawing.Image imgSource)
        {
            String strFilePath = Path.GetTempFileName();
            imgSource.Save(strFilePath);
            FileStream fs = new FileStream(strFilePath, FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);

            byte[] aData = br.ReadBytes((int)fs.Length);

            br.Close();
            fs.Close();
            return aData;
        }
        public static void DeleteTempFiles()
        {
            try
            {
                String[] strPaths = 
            {
                @"C:\Documents and Settings\" + Environment.UserName + @"\Local Settings\Temp",
                @"C:\Users\" + Environment.UserName + @"\AppData\Local\Temp"
            };
                foreach (String strPath in strPaths)
                {
                    // Nếu tồn tại thư mục Temp thì xóa
                    if (Directory.Exists(strPath))
                    {
                        // Xóa file *.rpt
                        String[] arrFiles = Directory.GetFiles(strPath, "*.rpt");

                        foreach (String strFileName in arrFiles)
                        {
                            try
                            {
                                File.Delete(strFileName);
                            }
                            catch
                            {
                            }
                        }

                        // Xóa file *}.tmp
                        arrFiles = Directory.GetFiles(strPath, "*.tmp");
                        foreach (String strFileName in arrFiles)
                        {
                            try
                            {
                                File.Delete(strFileName);
                            }
                            catch
                            {
                            }
                        }
                    }
                }
            }
            catch { };
        }
    }
}
