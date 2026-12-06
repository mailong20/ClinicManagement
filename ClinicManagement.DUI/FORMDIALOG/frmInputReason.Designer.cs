namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmInputReason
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
            this.buttonAccept = new DevExpress.XtraEditors.SimpleButton();
            this.textReason = new DevExpress.XtraEditors.MemoEdit();
            this.buttonClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.textReason.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonAccept
            // 
            this.buttonAccept.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAccept.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAccept.Appearance.Options.UseFont = true;
            this.buttonAccept.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.apply_16x16;
            this.buttonAccept.Location = new System.Drawing.Point(127, 159);
            this.buttonAccept.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonAccept.Name = "buttonAccept";
            this.buttonAccept.Size = new System.Drawing.Size(117, 32);
            this.buttonAccept.TabIndex = 7;
            this.buttonAccept.Text = "ĐỒNG Ý";
            this.buttonAccept.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // textReason
            // 
            this.textReason.EditValue = "";
            this.textReason.Location = new System.Drawing.Point(12, 12);
            this.textReason.Name = "textReason";
            this.textReason.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textReason.Properties.Appearance.Options.UseFont = true;
            this.textReason.Properties.MaxLength = 350;
            this.textReason.Size = new System.Drawing.Size(460, 140);
            this.textReason.TabIndex = 12;
            // 
            // buttonClose
            // 
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonClose.Appearance.Options.UseFont = true;
            this.buttonClose.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.cancel_16x16;
            this.buttonClose.Location = new System.Drawing.Point(250, 158);
            this.buttonClose.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(117, 32);
            this.buttonClose.TabIndex = 13;
            this.buttonClose.Text = "BỎ QUA";
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // frmInputReason
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 203);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.textReason);
            this.Controls.Add(this.buttonAccept);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmInputReason";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nhập lý do";
            this.Load += new System.EventHandler(this.frmInputReason_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmInputReason_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textReason.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton buttonAccept;
        private DevExpress.XtraEditors.MemoEdit textReason;
        private DevExpress.XtraEditors.SimpleButton buttonClose;
    }
}