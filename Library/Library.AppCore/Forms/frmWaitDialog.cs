using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace Library.AppCore.Forms
{
    /// <summary>
    /// Nguyễn Linh Tuấn
    /// </summary>
    public partial class frmWaitDialog : System.Windows.Forms.Form
    {
        private static frmWaitDialog form;
        private static Thread _thread;
        private static string _caption;
        private static Image _icon;

        private static string _title;
        private frmWaitDialog(string caption, string title)
        {
            InitializeComponent();
            lblCaption.Text = caption;
            lblTitle.Text = title;
        }

        private frmWaitDialog(string caption, string title, Image imgIcon)
        {
            InitializeComponent();
            lblCaption.Text = caption;
            lblTitle.Text = title;
            if(imgIcon != null)
                picIcon.Image = imgIcon;
        }



        protected override void OnClosing(CancelEventArgs e)
        {
            this.picProcess.Image = null;
            base.OnClosing(e);
        }
        private static void CreateInstance()
        {
            form = new frmWaitDialog(_caption, _title, _icon);
            Application.Run(form);
        }

        public static void SetIcon(Image imgIcon)
        {
           
            if (form != null)
            {
                _icon = imgIcon;
                form.SetFormIcon();
            }
        }

        public static void Show(string caption, string title)
        {
            _caption = caption;
            _title = title;
            
            if (form == null)
            {
                _thread = new Thread(CreateInstance);
                _thread.IsBackground = true;
                _thread.Start();
            }
        }

        public static void Show(string caption, string title, Image imgIcon)
        {
            _caption = caption;
            _title = title;
            _icon = imgIcon;

            if (form == null)
            {
                _thread = new Thread(CreateInstance);
                _thread.IsBackground = true;
                _thread.Start();
            }
        }
 
        public static void SetCaption(string caption)
        {
            if (form != null)
            {
                _caption = caption;
                form.SetFormCaption();
            }
            else
            {
                Show(caption, "");
            }
        }

        public static void Close()
        {
            if (form != null)
            {
                form.CloseForm();
                form = null;
            }
        }

        private void CloseForm()
        {
            if (this.InvokeRequired)
            {
                Invoke(new MethodInvoker(CloseForm));
                return;
            }
            Application.ExitThread();
        }

        private void SetFormCaption()
        {
            if (this.InvokeRequired)
            {
                Invoke(new MethodInvoker(SetFormCaption));
                return;
            }
            lblCaption.Text = _caption;
        }


        private void SetFormIcon()
        {
            if (this.InvokeRequired)
            {
                Invoke(new MethodInvoker(SetFormIcon));
                return;
            }
            picIcon.Image = _icon;
        }

        private void frmWaitDialog_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Escape)
            //    Close();
        }

    }
}