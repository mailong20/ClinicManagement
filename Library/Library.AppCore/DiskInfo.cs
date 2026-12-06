using System;
using System.Collections.Generic;
using System.Text;

namespace Library.AppCore
{
    public class DiskInfo
    {
        String strCaption;
        String strDescription;
        DateTime dtmInstallDate;
        String strName;
        String strStatus;
        String strCreationClassName;
        String strManufacturer;
        String strModel;
        String strSKU;
        String strSerialNumber = String.Empty;
        String strTag = String.Empty;
        String strVersion;
        String strPartNumber;
        String strOtherIdentifyingInfo;
        bool bolPoweredOn;
        bool bolRemovable;
        bool bolReplaceable;
        bool bolHotSwappable;
        UInt64 intCapacity;
        UInt16 intMediaType;
        String strMediaDescription;
        bool bolWriteProtectOn;
        bool bolCleanerMedia;

        public String Caption
        {
            get { return strCaption; }
            set { strCaption = value; }
        }
        

        public String Description
        {
            get { return strDescription; }
            set { strDescription = value; }
        }
        

        public DateTime InstallDate
        {
            get { return dtmInstallDate; }
            set { dtmInstallDate = value; }
        }
        

        public String Name
        {
            get { return strName; }
            set { strName = value; }
        }
        
        public String Status
        {
            get { return strStatus; }
            set { strStatus = value; }
        }
        
        public String CreationClassName
        {
            get { return strCreationClassName; }
            set { strCreationClassName = value; }
        }
       

        public String Manufacturer
        {
            get { return strManufacturer; }
            set { strManufacturer = value; }
        }
       

        public String Model
        {
            get { return strModel; }
            set { strModel = value; }
        }
        
        public String SKU
        {
            get { return strSKU; }
            set { strSKU = value; }
        }
        
        public String SerialNumber
        {
            get { return strSerialNumber; }
            set { strSerialNumber = value; }
        }
        

        public String Tag
        {
            get { return strTag; }
            set { strTag = value; }
        }
        
        public String Version
        {
            get { return strVersion; }
            set { strVersion = value; }
        }
        
        public String PartNumber
        {
            get { return strPartNumber; }
            set { strPartNumber = value; }
        }
        
        public String OtherIdentifyingInfo
        {
            get { return strOtherIdentifyingInfo; }
            set { strOtherIdentifyingInfo = value; }
        }
        
        public bool PoweredOn
        {
            get { return bolPoweredOn; }
            set { bolPoweredOn = value; }
        }
        
        public bool Removable
        {
            get { return bolRemovable; }
            set { bolRemovable = value; }
        }
        

        public bool Replaceable
        {
            get { return bolReplaceable; }
            set { bolReplaceable = value; }
        }
        
        public bool HotSwappable
        {
            get { return bolHotSwappable; }
            set { bolHotSwappable = value; }
        }
        

        public UInt64 Capacity
        {
            get { return intCapacity; }
            set { intCapacity = value; }
        }
       
        public UInt16 MediaType
        {
            get { return intMediaType; }
            set { intMediaType = value; }
        }
        
        public String MediaDescription
        {
            get { return strMediaDescription; }
            set { strMediaDescription = value; }
        }
       
        public bool WriteProtectOn
        {
            get { return bolWriteProtectOn; }
            set { bolWriteProtectOn = value; }
        }
        

        public bool CleanerMedia
        {
            get { return bolCleanerMedia; }
            set { bolCleanerMedia = value; }
        }

    }
}
