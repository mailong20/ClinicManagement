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
    public partial class frmLoading : DevExpress.Utils.WaitDialogForm
    {
        private static frmLoading form;
        private static Thread _thread;
        private static string _caption;

        private static string _title;
        private frmLoading(string caption, string title)
            : base(caption, title)
        {
        }

        private static void CreateInstance()
        {
            try
            {
                form = new frmLoading(_caption, _title);
                Application.Run(form);
            }
            catch
            {
            }
        }

        public static void Show(string caption, string title)
        {
            try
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
            catch
            {
            }
        }

        public static void SetCaption(string caption)
        {
            try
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
            catch
            { }
        }

        public static void Close()
        {
            try
            {
                if (form != null)
                {
                    form.CloseForm();
                    form = null;
                }
            }
            catch
            {
            }
        }

        private void CloseForm()
        {
            try
            {
                if (this.InvokeRequired)
                {
                    Invoke(new MethodInvoker(CloseForm));
                    return;
                }
                Application.ExitThread();
            }
            catch
            {
            }
        }

        private void SetFormCaption()
        {
            try
            {
                if (this.InvokeRequired)
                {
                    Invoke(new MethodInvoker(SetFormCaption));
                    return;
                }

                base.SetCaption(_caption);
            }
            catch
            {
            }
        }

        private void frmLoading_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                    Close();
            }
            catch
            {
            }
        }
    }
}