using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Xml;
namespace Library.WebCore
{
    [Serializable]
    public class Token
    {
        private String strUserName = "";
        private int intLoginStoreID = 0;
        private String strCertificateString = "";
        private String strSign = "";
        private String strSignKey = "";
        private String strVeriSignKey = "";
        private String strLoginLogID = "";        
        private bool bolIsExist = false;
        private bool bolIsMobile = false;
        private bool bolIsUseETokenDevice = false;
        private String strETokenDeviceEmail = "";
        

        public bool IsMobile
        {
            get { return bolIsMobile; }
            set { bolIsMobile = value; }
        }

        public String UserName
        {
            get { return strUserName; }
            set { strUserName = value; }
        }

        public int LoginStoreID
        {
            get { return intLoginStoreID; }
            set { intLoginStoreID = value; }
        }

        public String CertificateString
        {
            get { return strCertificateString; }
            set { strCertificateString = value; }
        }

        public String LoginLogID
        {
            get { return strLoginLogID; }
            set { strLoginLogID = value; }
        }

        public bool IsUseETokenDevice
        {
            get { return bolIsUseETokenDevice; }
            set { bolIsUseETokenDevice = value; }
        }


        public String ETokenDeviceEmail
        {
            get { return strETokenDeviceEmail; }
            set { strETokenDeviceEmail = value; }
        }

        public String Sign
        {
            get
            {
                return strSign;
            }
            set
            {
                strSign = value;
            }
        }

        public bool IsExist
        {
            get { return bolIsExist; }
            set { bolIsExist = value; }
        }



        /// <summary>
        /// Ký
        /// </summary>
        /// <param name="strDataToSign">Dữ liệu cần để tạo chữ ký</param>
        /// <param name="strXMLKey">chuỗi xml chứa khóa Private</param>
        /// <returns>Chữ ký</returns>
        private string SignString(string strDataToSign)
        {
            CspParameters objCspParameters = new CspParameters();
            objCspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
            RSACryptoServiceProvider RSAalg = new RSACryptoServiceProvider(1024, objCspParameters);
            SHA1CryptoServiceProvider objSHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
            try
            {

                RSAalg.FromXmlString(this.strSignKey);

                ASCIIEncoding ByteConverter = new ASCIIEncoding();

                byte[] DataToSign = ByteConverter.GetBytes(strDataToSign);

                // Hash and sign the data
                byte[] bytData = RSAalg.SignData(DataToSign, objSHA1CryptoServiceProvider);
                

                return Convert.ToBase64String(bytData);
            }
            catch
            {
                return string.Empty;
            }
            finally
            {
                RSAalg.Dispose();
                objSHA1CryptoServiceProvider.Dispose();
            }
        }

        /// <summary>
        /// Xác thực chữ ký
        /// </summary>
        /// <param name="strDataToVerify">Dữ liệu cần để tạo chữ ký</param>
        /// <param name="strSignedData">Chữ ký</param>
        /// <param name="strXMLKey">chuỗi xml chứa khóa Public</param>
        /// <returns></returns>
        public bool VerifySign()
        {
            RSACryptoServiceProvider RSAalg = new RSACryptoServiceProvider();
            SHA1CryptoServiceProvider objSHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
            try
            {

                RSAalg.FromXmlString(this.strVeriSignKey);
                ASCIIEncoding ByteConverter = new ASCIIEncoding();

                byte[] DataToVerify = ByteConverter.GetBytes(String.Concat(this.strUserName, "|", this.strCertificateString));
                byte[] SignedData = Convert.FromBase64String(this.strSign);

                // Verify the data using the sign
                return RSAalg.VerifyData(DataToVerify, objSHA1CryptoServiceProvider, SignedData);
                
            }
            catch
            {
                return false;
            }
            finally
            {
                RSAalg.Dispose();
                objSHA1CryptoServiceProvider.Dispose();
            }
        }

        public Token(String strUserName, int intLoginStoreID, String strCertificateString, String strLoginLogID,  String strSignKey)
        {
            this.strUserName = strUserName;
            this.intLoginStoreID = intLoginStoreID;
            this.strCertificateString = strCertificateString;
            this.strLoginLogID = strLoginLogID;
            this.strSignKey = strSignKey;
            this.strSign = SignString(String.Concat(UserName, "|", CertificateString));
        }

        public Token(String strUserName, int intLoginStoreID, String strCertificateString, String strLoginLogID, String strSignKey, bool bolIsUseETokenDevice, String strETokenDeviceEmail )
        {
            this.strUserName = strUserName;
            this.intLoginStoreID = intLoginStoreID;
            this.strCertificateString = strCertificateString;
            this.strLoginLogID = strLoginLogID;
            this.strSignKey = strSignKey;
            this.bolIsUseETokenDevice = bolIsUseETokenDevice;
            this.strETokenDeviceEmail = strETokenDeviceEmail;
            this.strSign = SignString(String.Concat(UserName, "|", CertificateString));
            
        }

        public Token(String strUserName, int intLoginStoreID, String strCertificateString, String strLoginLogID, String strSignKey, bool bolIsMobile)
        {
            this.strUserName = strUserName;
            this.intLoginStoreID = intLoginStoreID;
            this.strCertificateString = strCertificateString;
            this.strLoginLogID = strLoginLogID;
            this.strSignKey = strSignKey;
            this.bolIsMobile = bolIsMobile;
            this.strSign = SignString(String.Concat(UserName, "|", CertificateString));
        }

        public Token(String strTokenString, String strVeriSignKey)
        {
            try
            {
                bolIsExist = false;
                DataTable tblToken = DataTableClass.ReadXMLToDataTable(strTokenString);
                if (tblToken == null)
                    return;

                if (tblToken.Rows.Count == 0)
                    return;
                this.strUserName = Convert.ToString(tblToken.Rows[0]["UserName"]).Trim();
                this.intLoginStoreID = Convert.ToInt32(tblToken.Rows[0]["LoginStoreID"]);
                this.strCertificateString = Convert.ToString(tblToken.Rows[0]["CertificateString"]).Trim();
                this.strLoginLogID = Convert.ToString(tblToken.Rows[0]["LoginLogID"]).Trim();
                this.strSign = Convert.ToString(tblToken.Rows[0]["Sign"]).Trim();
                this.bolIsUseETokenDevice = (Convert.ToInt32(tblToken.Rows[0]["IsUseETokenDevice"]) > 0);
                this.strETokenDeviceEmail = Convert.ToString(tblToken.Rows[0]["ETokenDeviceEmail"]).Trim();


                /*XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(strTokenString);
                XmlNodeList xmlNodeList = xmlDoc.SelectNodes("Token")[0].ChildNodes;

                foreach (XmlNode xmlNode in xmlNodeList)
                    switch (xmlNode.Name)
                    {
                        case "UserName":
                            this.strUserName = xmlNode.InnerText;
                            break;
                        case "LoginStoreID":
                            this.intLoginStoreID = Convert.ToInt32(xmlNode.InnerText);
                            break;
                        case "CertificateString":
                            this.strCertificateString = xmlNode.InnerText;
                            break;
                        case "Sign":
                            this.strSign = xmlNode.InnerText;
                            break;
                    }*/

                this.strVeriSignKey = strVeriSignKey;
                bolIsExist = !String.IsNullOrEmpty(strUserName) && intLoginStoreID != 0 && !String.IsNullOrEmpty(strSign);

            }
            catch(Exception objEx)
            {
                //FileLogger.LogAction(objEx);
                bolIsExist = false;
            }
        }

        public override string ToString()
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlNode xmlNode = xmlDoc.CreateNode(XmlNodeType.XmlDeclaration, "", "");
            XmlText xmlText;
            xmlDoc.AppendChild(xmlNode);

            XmlElement xmlElem = xmlDoc.CreateElement("", "Token", "");
            xmlDoc.AppendChild(xmlElem);

            xmlElem = xmlDoc.CreateElement("", "UserName", "");
            xmlText = xmlDoc.CreateTextNode(strUserName);
            xmlElem.AppendChild(xmlText);
            xmlDoc.ChildNodes.Item(1).AppendChild(xmlElem);

            xmlElem = xmlDoc.CreateElement("", "LoginStoreID", "");
            xmlText = xmlDoc.CreateTextNode(intLoginStoreID.ToString());
            xmlElem.AppendChild(xmlText);
            xmlDoc.ChildNodes.Item(1).AppendChild(xmlElem);

            xmlElem = xmlDoc.CreateElement("", "CertificateString", "");
            xmlText = xmlDoc.CreateTextNode(strCertificateString);
            xmlElem.AppendChild(xmlText);
            xmlDoc.ChildNodes.Item(1).AppendChild(xmlElem);

            xmlElem = xmlDoc.CreateElement("", "LoginLogID", "");
            xmlText = xmlDoc.CreateTextNode(strLoginLogID);
            xmlElem.AppendChild(xmlText);
            xmlDoc.ChildNodes.Item(1).AppendChild(xmlElem);

            xmlElem = xmlDoc.CreateElement("", "Sign", "");
            xmlText = xmlDoc.CreateTextNode(this.Sign);
            xmlElem.AppendChild(xmlText);
            xmlDoc.ChildNodes.Item(1).AppendChild(xmlElem);

            xmlElem = xmlDoc.CreateElement("", "IsMobile", "");
            xmlText = xmlDoc.CreateTextNode(bolIsMobile ? "1" : "0");
            xmlElem.AppendChild(xmlText);
            xmlDoc.ChildNodes.Item(1).AppendChild(xmlElem);

            xmlElem = xmlDoc.CreateElement("", "IsUseETokenDevice", "");
            xmlText = xmlDoc.CreateTextNode(bolIsUseETokenDevice ? "1" : "0");
            xmlElem.AppendChild(xmlText);
            xmlDoc.ChildNodes.Item(1).AppendChild(xmlElem);

            xmlElem = xmlDoc.CreateElement("", "ETokenDeviceEmail", "");
            xmlText = xmlDoc.CreateTextNode(this.strETokenDeviceEmail);
            xmlElem.AppendChild(xmlText);
            xmlDoc.ChildNodes.Item(1).AppendChild(xmlElem);


            System.IO.StringWriter strWriter = new System.IO.StringWriter();
            XmlTextWriter xmlTextWriter = new XmlTextWriter(strWriter);
            xmlDoc.WriteTo(xmlTextWriter);

            return strWriter.ToString();
        }
    }
}
