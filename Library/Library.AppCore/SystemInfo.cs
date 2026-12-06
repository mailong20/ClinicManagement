using System;
using System.Collections.Generic;
using System.Text;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Collections;
using IOEx;
using System.Windows.Forms;

namespace Library.AppCore
{
    public class SystemInfo
    {
        private const String BASE_ENCRYPTKEY = "378888wsh%desvbyhgb12345#";
        private const String DISK_INFO_FILE = "diskse.ini";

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

        public static String GetDiskVolumeSerial(string strDriveName)
        {
            ManagementObject objDisk = new ManagementObject(@"win32_logicaldisk.deviceid=""" + strDriveName + @":""");
            objDisk.Get();

            String strVolumeSerial = objDisk["VolumeSerialNumber"].ToString();
            objDisk.Dispose();

            return strVolumeSerial;
        }



        public static String GetCPUID()
        {
            String strCpuInfo = "";          

            try
            {
               // ManagementClass managClass = new ManagementClass("win32_processor");
                //ManagementObjectCollection managCollec = managClass.GetInstances();
                ManagementObjectSearcher objSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_Processor");
                ManagementObjectCollection managCollec = objSearcher.Get();
                
                foreach (ManagementObject managObj in managCollec)
                {
                    if (strCpuInfo == "")
                    {
                        //Get only the first CPU's ID
                        //strCpuInfo = managObj.Properties["processorID"].Value.ToString();
                        strCpuInfo =  Convert.ToString(managObj["processorID"]).Trim();
                        break;
                    }
                }
            }
            catch (Exception objEx)
            {
                strCpuInfo = "";
                FileLogger.LogAction(objEx);
            }
            
            
            return strCpuInfo;
        }

        public static String[] GetAllDiskSerial()
        {

            ManagementObjectSearcher objSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_PhysicalMedia");
            ManagementObjectCollection objQueryCollection = objSearcher.Get();
            String [] arrResult = new String[objQueryCollection.Count];
            int i = 0;
            foreach (ManagementObject objMO in objQueryCollection)
            {
                arrResult[i] = Convert.ToString(objMO["SerialNumber"]).Trim(); 
                ++i;
            }
            return arrResult;
        }

        public static String GetDiskSerial()
        {
            String[] arrDiskSerial = GetAllDiskSerial();
            foreach (String strDiskSerial in arrDiskSerial)
            {
                if (strDiskSerial.Length > 0)
                    return strDiskSerial;
            }
            return "";            
        }

        public static String[] GetAllDiskSerialExt()
        {


            try
            {
                DriveListEx m_list = new DriveListEx();
                m_list.Load();
                String[] arrResult = new String[m_list.Count];
                for (int i = 0; i < m_list.Count; i++)
                {
                    arrResult[i] = m_list[i].SerialNumber;
                }
                return arrResult;
                
            }
            catch 
            {
                return null;
            }
            
            
        }

        public static String GetDiskSerialExt()
        {
            String strDiskFileSerial = LoadDiskSerialFile();
            if (strDiskFileSerial.Length > 0)
                return strDiskFileSerial;
            String[] arrDiskSerial = null;
            if (IsWin64Bit())
                arrDiskSerial = GetAllDiskSerial();
            else arrDiskSerial = GetAllDiskSerialExt();
            if (arrDiskSerial == null) return "";
            foreach (String strDiskSerial in arrDiskSerial)
            {
                if (strDiskSerial.Length > 0)
                    return Globals.CutControlChars(strDiskSerial);
                    //return strDiskSerial.Replace("\0", "");
            }
            return "";
        }

        public static DiskInfo[] GetAllDiskInfo()
        {

            ManagementObjectSearcher objSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_PhysicalMedia");
            ManagementObjectCollection objQueryCollection = objSearcher.Get();
            DiskInfo[] arrResult = new DiskInfo[objQueryCollection.Count];
            int i = 0;
            foreach (ManagementObject objMO in objQueryCollection)
            {
               

                DiskInfo objDiskInfo = new DiskInfo();
                
                objDiskInfo.Caption = Convert.ToString(objMO["Caption"]).Trim();
                objDiskInfo.Description = Convert.ToString(objMO["Description"]).Trim();
                objDiskInfo.InstallDate = Convert.ToDateTime(objMO["InstallDate"]);
                objDiskInfo.Name = Convert.ToString(objMO["Name"]).Trim();
                objDiskInfo.Status = Convert.ToString(objMO["Status"]).Trim();
                objDiskInfo.CreationClassName = Convert.ToString(objMO["CreationClassName"]).Trim();
                objDiskInfo.Manufacturer = Convert.ToString(objMO["Manufacturer"]).Trim();
                objDiskInfo.Model = Convert.ToString(objMO["Model"]).Trim();
                objDiskInfo.SKU = Convert.ToString(objMO["SKU"]).Trim();
                objDiskInfo.SerialNumber = Convert.ToString(objMO["SerialNumber"]).Trim();
                objDiskInfo.Tag = Convert.ToString(objMO["Tag"]).Trim();
                objDiskInfo.Version = Convert.ToString(objMO["Version"]).Trim();
                objDiskInfo.PartNumber = Convert.ToString(objMO["PartNumber"]).Trim();
                objDiskInfo.OtherIdentifyingInfo = Convert.ToString(objMO["OtherIdentifyingInfo"]).Trim();
                objDiskInfo.PoweredOn = Convert.ToBoolean(objMO["PoweredOn"]);
                objDiskInfo.Removable = Convert.ToBoolean(objMO["Removable"]);
                objDiskInfo.Replaceable = Convert.ToBoolean(objMO["Replaceable"]);
                objDiskInfo.HotSwappable = Convert.ToBoolean(objMO["HotSwappable"]);
                objDiskInfo.Capacity = Convert.ToUInt64(objMO["Capacity"]);
                objDiskInfo.MediaType = Convert.ToUInt16(objMO["MediaType"]);
                objDiskInfo.MediaDescription = Convert.ToString(objMO["MediaDescription"]).Trim();
                objDiskInfo.WriteProtectOn = Convert.ToBoolean(objMO["WriteProtectOn"]);
                objDiskInfo.CleanerMedia = Convert.ToBoolean(objMO["CleanerMedia"]);

                arrResult[i] = objDiskInfo;
                ++i;
            }
            return arrResult;
        }




        public static String[] GetAllPhysicalAddress()
        {
            NetworkInterface[] arrNetworkInterface = NetworkInterface.GetAllNetworkInterfaces();
            String[] arrResult = new String[arrNetworkInterface.Length];

            for (int i = 0; i < arrNetworkInterface.Length; i++ )
            {
                arrResult[i] = String.Format("{0:X2}", arrNetworkInterface[i].GetPhysicalAddress().ToString());                
            }
            return arrResult;
        }

        public static String GetPhysicalAddress()
        {
            String[] arrPhysicalAddress = GetAllPhysicalAddress();
            return arrPhysicalAddress[0];
        }

        public static NetworkInterface GetRealNetworkInterface()
        {
            NetworkInterface[] arrNetworkInterface = NetworkInterface.GetAllNetworkInterfaces();
            for (int i = 0; i < arrNetworkInterface.Length; i++)
            {
                IPInterfaceProperties objIP = arrNetworkInterface[i].GetIPProperties();
                if (objIP.GatewayAddresses.Count > 0 && objIP.UnicastAddresses.Count > 0)
                    return arrNetworkInterface[i];
            }
            return null;
        }

        public static String GetRealPhysicalAddress()
        {
            NetworkInterface objNetworkInterface = GetRealNetworkInterface();
            if (objNetworkInterface != null)
            {
                if(!objNetworkInterface.Description.Contains("HUAWEI Mobile Connect - 3G Network Card"))
                    return String.Format("{0:X2}", Convert.ToString(objNetworkInterface.GetPhysicalAddress()).Trim());
            }
            return "";
        }

        public static String GetRealIPAddress()
        {
            NetworkInterface objNetworkInterface = GetRealNetworkInterface();
            if (objNetworkInterface != null)
                return objNetworkInterface.GetIPProperties().UnicastAddresses[0].Address.ToString();
            return "";
        }


        public static bool IsWin64Bit()
        {
            if (Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE").Trim() == "x86")
                return false;
            else return true;
        }


        public static String LoadDiskSerialFile()
        {
            String strFileEncryptKey = SystemConfig.strEncryptKey + BASE_ENCRYPTKEY;
            String strDiskSerial = "";
            String strFilePath = Application.StartupPath + "\\" + DISK_INFO_FILE;
            try
            {
                String strContent = Files.LoadFile(strFilePath);
                if (strContent.Length > 0)
                {
                    strDiskSerial = EncryptDecrypt.Decrypt(strContent, strFileEncryptKey);                    
                }
            }
            catch (Exception objEx)
            {
                FileLogger.LogAction(objEx);
                strDiskSerial = "";
            }

            return strDiskSerial;
        }

        public static void SaveDiskSerialFile(String strDiskSerial)
        {
            String strFileEncryptKey = SystemConfig.strEncryptKey + BASE_ENCRYPTKEY;
            String strFilePath = Application.StartupPath + "\\" + DISK_INFO_FILE;
            try
            {
                String strContent = EncryptDecrypt.Encrypt(strDiskSerial, strFileEncryptKey);

                Files.SaveFile(strFilePath, strContent);
                
            }
            catch (Exception objEx)
            {
                FileLogger.LogAction(objEx);
            }

        }

    }
}
