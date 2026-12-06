using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraSplashScreen;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmSplashScreen : SplashScreen
    {
        public frmSplashScreen()
        {
            InitializeComponent();
        }

        #region Overrides

        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        #endregion

        public enum SplashScreenCommand
        {
        }

        private void frmSplashScreen_Shown(object sender, EventArgs e)
        {
            UserLookAndFeel.Default.SetSkinStyle(ClinicManagement.DUI.Properties.Settings.Default["skinRibbonGalleryBarItemIndex"].ToString());
            pictureLogo.Image = Image.FromFile(@"./img/logo-phong-kham.png");
        }
    }
}