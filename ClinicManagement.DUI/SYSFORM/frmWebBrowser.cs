using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmWebBrowser : DevExpress.XtraEditors.XtraForm
    {
        //Library.WebCore.ResultMessage objResultMessage = null;
        public frmWebBrowser()
        {
            InitializeComponent();
        }

        private void frmWebBrowser_Load(object sender, EventArgs e)
        {
            Navigate("https://www.google.com/");
        }

        
        private void ctrlUserManager_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.Control && e.KeyCode == Keys.N)
            //    btnAdd_Click(null, null);
            //else if (e.Control && e.KeyCode == Keys.E)
            //    btnEdit_Click(null, null);
            //if (e.Control && e.KeyCode == Keys.D)
            //    btnDeleted_Click(null, null);
            //if (e.Control && e.KeyCode == Keys.F)
            //{
            //    textKeyword.Focus();
            //    textKeyword.SelectAll();
            //}
        }

        private void WebBrowser1_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            textUrl.Text = webBrowser1.Url.ToString();
        }

        private void TextDeleviryAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Navigate(textUrl.Text);
            }
        }

        // Navigates to the given URL if it is valid.
        private void Navigate(String address)
        {
            if (String.IsNullOrEmpty(address)) return;
            if (address.Equals("about:blank")) return;
            if (!address.StartsWith("http://") &&
                !address.StartsWith("https://"))
            {
                address = "http://" + address;
            }
            try
            {
                webBrowser1.Navigate(new Uri(address));
            }
            catch (System.UriFormatException)
            {
                return;
            }
        }
    }
}
