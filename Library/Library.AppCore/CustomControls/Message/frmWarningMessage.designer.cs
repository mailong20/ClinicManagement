namespace Library.AppCore.CustomControls.Message
{
    partial class frmWarningMessage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtMessageDetail = new System.Windows.Forms.TextBox();
            this.lblSecond = new System.Windows.Forms.Label();
            this.picWarning = new System.Windows.Forms.PictureBox();
            this.lblMessage = new DevExpress.XtraEditors.LabelControl();
            this.lnkShowMessage = new DevExpress.XtraEditors.HyperlinkLabelControl();
            this.btnOK = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.picWarning)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMessageDetail
            // 
            this.txtMessageDetail.Location = new System.Drawing.Point(5, 72);
            this.txtMessageDetail.Margin = new System.Windows.Forms.Padding(4);
            this.txtMessageDetail.Multiline = true;
            this.txtMessageDetail.Name = "txtMessageDetail";
            this.txtMessageDetail.ReadOnly = true;
            this.txtMessageDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMessageDetail.Size = new System.Drawing.Size(348, 266);
            this.txtMessageDetail.TabIndex = 2;
            // 
            // lblSecond
            // 
            this.lblSecond.AutoSize = true;
            this.lblSecond.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSecond.ForeColor = System.Drawing.Color.Red;
            this.lblSecond.Location = new System.Drawing.Point(270, 47);
            this.lblSecond.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSecond.Name = "lblSecond";
            this.lblSecond.Size = new System.Drawing.Size(16, 17);
            this.lblSecond.TabIndex = 5;
            this.lblSecond.Text = "s";
            this.lblSecond.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // picWarning
            // 
            this.picWarning.BackgroundImage = global::Library.AppCore.Properties.Resources.warning;
            this.picWarning.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picWarning.Location = new System.Drawing.Point(8, 11);
            this.picWarning.Margin = new System.Windows.Forms.Padding(4);
            this.picWarning.Name = "picWarning";
            this.picWarning.Size = new System.Drawing.Size(24, 24);
            this.picWarning.TabIndex = 4;
            this.picWarning.TabStop = false;
            // 
            // lblMessage
            // 
            this.lblMessage.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.Appearance.Options.UseFont = true;
            this.lblMessage.Location = new System.Drawing.Point(39, 12);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(75, 16);
            this.lblMessage.TabIndex = 6;
            this.lblMessage.Text = "labelControl1";
            // 
            // lnkShowMessage
            // 
            this.lnkShowMessage.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkShowMessage.Appearance.Options.UseFont = true;
            this.lnkShowMessage.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lnkShowMessage.Location = new System.Drawing.Point(14, 52);
            this.lnkShowMessage.Name = "lnkShowMessage";
            this.lnkShowMessage.Size = new System.Drawing.Size(90, 16);
            this.lnkShowMessage.TabIndex = 7;
            this.lnkShowMessage.Text = "Xem chi tiết >>";
            this.lnkShowMessage.HyperlinkClick += new DevExpress.Utils.HyperlinkClickEventHandler(this.lnkShowMessage_HyperlinkClick);
            // 
            // btnOK
            // 
            this.btnOK.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.Appearance.Options.UseFont = true;
            this.btnOK.Location = new System.Drawing.Point(293, 45);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(60, 23);
            this.btnOK.TabIndex = 9;
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // frmWarningMessage
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 342);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lnkShowMessage);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.lblSecond);
            this.Controls.Add(this.picWarning);
            this.Controls.Add(this.txtMessageDetail);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(257, 70);
            this.Name = "frmWarningMessage";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông báo";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmWarningMessage_FormClosed);
            this.Load += new System.EventHandler(this.frmWarningMessage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picWarning)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtMessageDetail;
        private System.Windows.Forms.PictureBox picWarning;
        private System.Windows.Forms.Label lblSecond;
        private DevExpress.XtraEditors.LabelControl lblMessage;
        private DevExpress.XtraEditors.HyperlinkLabelControl lnkShowMessage;
        private DevExpress.XtraEditors.SimpleButton btnOK;
    }
}

