using DevExpress.XtraEditors;
using ClinicManagement.DUI.MAIN;
using ClinicManagement.DUI.CL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using ClinicManagement.DUI.CL.Appointments;

namespace ClinicManagement.DUI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                if (IsApplicationAlreadyRunning() == true)
                {
                    return;
                }
                else
                {
                    WindowsFormsSettings.DefaultFont = new System.Drawing.Font("Tahoma", 11.25F);
                    //switch (Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["DisplayPercent"]))
                    //{
                    //    case 1:
                    //        // WindowsFormsSettings.DefaultFont = new System.Drawing.Font("Tahoma", 11.25F);
                    //        break;
                    //    case 2:
                    //        DevExpress.Utils.AppearanceObject.DefaultFont = WindowsFormsSettings.DefaultFont = new System.Drawing.Font("Tahoma", 11.25F);
                    //        break;
                    //    case 3:
                    //        DevExpress.Utils.AppearanceObject.DefaultFont = WindowsFormsSettings.DefaultFont = new System.Drawing.Font("Tahoma", 12F);
                    //        break;
                    //}
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                   /* Application.Run(new frmMain());*/

                    Application.Run(new frmAppointmentManager());
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
            
        }

        static bool IsApplicationAlreadyRunning()
        {
            string proc = Process.GetCurrentProcess().ProcessName;
            Process[] processes = Process.GetProcessesByName(proc);
            if (processes.Length > 1)
            {
                return false;
            }
            else
            {
                return false;
            }
        }

    }
}
