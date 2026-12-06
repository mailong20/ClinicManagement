namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmVoucherType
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
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.textVoucherTypeName = new DevExpress.XtraEditors.TextEdit();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.textDescription = new DevExpress.XtraEditors.MemoEdit();
            this.textVoucherTypeID = new DevExpress.XtraEditors.TextEdit();
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            this.radioIsSpend = new DevExpress.XtraEditors.RadioGroup();
            this.checkIsRevenue = new DevExpress.XtraEditors.CheckEdit();
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherTypeName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherTypeID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioIsSpend.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkIsRevenue.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(405, 287);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 45);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(95, 18);
            this.labelControl1.TabIndex = 2;
            this.labelControl1.Text = "Tên loại phiếu:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 127);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(43, 18);
            this.labelControl3.TabIndex = 6;
            this.labelControl3.Text = "Mô tả:";
            // 
            // textVoucherTypeName
            // 
            this.textVoucherTypeName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textVoucherTypeName.Location = new System.Drawing.Point(119, 42);
            this.textVoucherTypeName.Name = "textVoucherTypeName";
            this.textVoucherTypeName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textVoucherTypeName.Properties.Appearance.Options.UseFont = true;
            this.textVoucherTypeName.Properties.MaxLength = 100;
            this.textVoucherTypeName.Size = new System.Drawing.Size(403, 24);
            this.textVoucherTypeName.TabIndex = 3;
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(119, 265);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.Properties.Appearance.Options.UseFont = true;
            this.chkIsActive.Properties.Caption = "Kích hoạt";
            this.chkIsActive.Size = new System.Drawing.Size(114, 22);
            this.chkIsActive.TabIndex = 8;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(254, 292);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 9;
            // 
            // textDescription
            // 
            this.textDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textDescription.Location = new System.Drawing.Point(119, 130);
            this.textDescription.Name = "textDescription";
            this.textDescription.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textDescription.Properties.Appearance.Options.UseFont = true;
            this.textDescription.Properties.MaxLength = 250;
            this.textDescription.Size = new System.Drawing.Size(403, 129);
            this.textDescription.TabIndex = 7;
            // 
            // textVoucherTypeID
            // 
            this.textVoucherTypeID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textVoucherTypeID.Location = new System.Drawing.Point(119, 12);
            this.textVoucherTypeID.Name = "textVoucherTypeID";
            this.textVoucherTypeID.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textVoucherTypeID.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textVoucherTypeID.Properties.Appearance.Options.UseBackColor = true;
            this.textVoucherTypeID.Properties.Appearance.Options.UseFont = true;
            this.textVoucherTypeID.Properties.MaxLength = 150;
            this.textVoucherTypeID.Properties.ReadOnly = true;
            this.textVoucherTypeID.Size = new System.Drawing.Size(403, 24);
            this.textVoucherTypeID.TabIndex = 1;
            this.textVoucherTypeID.TabStop = false;
            // 
            // labelControl15
            // 
            this.labelControl15.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl15.Appearance.Options.UseFont = true;
            this.labelControl15.Location = new System.Drawing.Point(12, 15);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(89, 18);
            this.labelControl15.TabIndex = 0;
            this.labelControl15.Text = "Mã loại phiếu:";
            // 
            // radioIsSpend
            // 
            this.radioIsSpend.Location = new System.Drawing.Point(119, 72);
            this.radioIsSpend.Name = "radioIsSpend";
            this.radioIsSpend.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.radioIsSpend.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioIsSpend.Properties.Appearance.Options.UseBackColor = true;
            this.radioIsSpend.Properties.Appearance.Options.UseFont = true;
            this.radioIsSpend.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.radioIsSpend.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Loại phiếu thu"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(-1, "Loại phiếu chi")});
            this.radioIsSpend.Size = new System.Drawing.Size(353, 24);
            this.radioIsSpend.TabIndex = 4;
            // 
            // checkIsRevenue
            // 
            this.checkIsRevenue.Location = new System.Drawing.Point(119, 102);
            this.checkIsRevenue.Name = "checkIsRevenue";
            this.checkIsRevenue.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkIsRevenue.Properties.Appearance.Options.UseFont = true;
            this.checkIsRevenue.Properties.Caption = "Lên báo cáo doanh thu";
            this.checkIsRevenue.Size = new System.Drawing.Size(353, 22);
            this.checkIsRevenue.TabIndex = 5;
            // 
            // frmVoucherType
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 331);
            this.Controls.Add(this.checkIsRevenue);
            this.Controls.Add(this.radioIsSpend);
            this.Controls.Add(this.textVoucherTypeID);
            this.Controls.Add(this.labelControl15);
            this.Controls.Add(this.textDescription);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.textVoucherTypeName);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmVoucherType";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loại phiếu";
            this.Load += new System.EventHandler(this.frmVoucherType_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmVoucherType_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherTypeName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherTypeID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioIsSpend.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkIsRevenue.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textVoucherTypeName;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.MemoEdit textDescription;
        private DevExpress.XtraEditors.TextEdit textVoucherTypeID;
        private DevExpress.XtraEditors.LabelControl labelControl15;
        private DevExpress.XtraEditors.RadioGroup radioIsSpend;
        private DevExpress.XtraEditors.CheckEdit checkIsRevenue;
    }
}