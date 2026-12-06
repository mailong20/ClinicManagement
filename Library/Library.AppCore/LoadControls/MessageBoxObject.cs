using System;
using System.Collections.Generic;
using System.Text;
using MessageBox = System.Windows.Forms.MessageBox;
using DialogResult = System.Windows.Forms.DialogResult;
using MessageBoxButtons = System.Windows.Forms.MessageBoxButtons;
using MessageBoxIcon = System.Windows.Forms.MessageBoxIcon;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Library.AppCore.LoadControls
{
    public class MessageBoxObject
    {
        /// <summary>
        /// Hiển thị cảnh báo
        /// </summary>
        /// <param name="owner">Form chủ</param>
        /// <param name="strMessage">Thông báo</param>
        /// <param name="strMessageDetail">Chi tiết lỗi</param>
        public static void ShowWarningMessage(System.Windows.Forms.IWin32Window owner, String strMessage, string strMessageDetail)
        {
            CustomControls.Message.frmWarningMessage.Show(owner, strMessage, strMessageDetail);
        }
        public static void ShowWarningMessage(System.Windows.Forms.IWin32Window owner, ResultMessageApp objResultMessageApp)
        {
            CustomControls.Message.frmWarningMessage.Show(owner, objResultMessageApp.Message, objResultMessageApp.MessageDetail);
        }
        public static void MessagesError(System.Windows.Forms.IWin32Window owner, String strMessage)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show(owner, strMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        
        public static void MessagesInfo(IWin32Window objThis, string strMessage)
        {
            XtraMessageBoxArgs args = new XtraMessageBoxArgs();
            args.AutoCloseOptions.Delay = 5000;
            args.AutoCloseOptions.ShowTimerOnDefaultButton = true;
            args.Caption = "Thông báo";
            args.Text = strMessage;
            args.Buttons = new DialogResult[] { DialogResult.OK };
            args.DefaultButtonIndex = 1;
            args.AutoCloseOptions.ShowTimerOnDefaultButton = false;
            args.Icon = System.Drawing.SystemIcons.Information;
            XtraMessageBox.Show(args).ToString();
            
            //DevExpress.XtraEditors.XtraMessageBox.Show(objThis, strMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void MessagesWarning(IWin32Window objThis, string strMessage)
        {
            XtraMessageBoxArgs args = new XtraMessageBoxArgs();
            args.AutoCloseOptions.Delay = 5000;
            args.AutoCloseOptions.ShowTimerOnDefaultButton = true;
            args.Caption = "Thông báo";
            args.Text = strMessage;
            args.Buttons = new DialogResult[] { DialogResult.OK };
            args.DefaultButtonIndex = 1;
            args.AutoCloseOptions.ShowTimerOnDefaultButton = false;
            args.Icon = System.Drawing.SystemIcons.Warning;
            XtraMessageBox.Show(args).ToString();

            // DevExpress.XtraEditors.XtraMessageBox.Show(objThis, strMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static DialogResult MessagesQuestion(IWin32Window objThis, string strMessage, int intButton)
        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(objThis, strMessage, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, intButton == 1? MessageBoxDefaultButton.Button1 : MessageBoxDefaultButton.Button2);
        }
    }
}
