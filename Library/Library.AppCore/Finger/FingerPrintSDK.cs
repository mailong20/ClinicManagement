using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Neurotec.Licensing;
namespace Library.AppCore.Finger
{
    public class FingerPrintSDK
    {
        //const string Address = "192.168.1.59";
        const string Address = "/local";
        const string Port = "5000";
        const string Components = "Biometrics.FingerExtraction,Biometrics.FingerMatching,Devices.FingerScanners,Images.WSQ,Biometrics.FingerSegmentation";
        public static void ActiveLicense()
        {
            try
            {
                foreach (string component in Components.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    bool bolIsActived = NLicense.IsComponentActivated(component);
                    if (!bolIsActived)
                    {
                        NLicense.ObtainComponents(Address, Port, component);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                //NLicense.ReleaseComponents(Components);
            }
        }

        public static void ActiveLicense(string components)
        {


            try
            {

                foreach (string component in components.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    bool bolIsActived = NLicense.IsComponentActivated(component);
                    if (!bolIsActived)
                    {
                        NLicense.ObtainComponents(Address, Port, component);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                //NLicense.ReleaseComponents(Components);
            }
        }

        public static String  GetLicenseStatus()
        {
            String strLicenseStatus = "";
            foreach (string component in Components.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                bool bolIsActived = NLicense.IsComponentActivated(component);
                String strIsActive = bolIsActived ? "Actived" : "InActived";
                strLicenseStatus += component + ": " + strIsActive + ",";
            }
            return strLicenseStatus;

        }
        public static void ReleaseLicense()
        {
            try
            {
                NLicense.ReleaseComponents(Components);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                //
            }
        }
    }

   

}
