namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmOutputType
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
            this.textOutputTypeID = new DevExpress.XtraEditors.TextEdit();
            this.textOutputTypeName = new DevExpress.XtraEditors.TextEdit();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.rdoOutputType = new DevExpress.XtraEditors.RadioGroup();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.voucherTypeControl1 = new ClinicManagement.DUI.SYSCONTROL.VoucherTypeControl();
            this.checkIsRevenue = new DevExpress.XtraEditors.CheckEdit();
            ((System.ComponentModel.ISupportInitialize)(this.textOutputTypeID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textOutputTypeName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoOutputType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkIsRevenue.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(405, 256);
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
            this.labelControl1.Location = new System.Drawing.Point(12, 12);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(90, 18);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Mã hình thức:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 42);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(96, 18);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "Tên hình thức:";
            // 
            // textOutputTypeID
            // 
            this.textOutputTypeID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textOutputTypeID.Location = new System.Drawing.Point(115, 9);
            this.textOutputTypeID.Name = "textOutputTypeID";
            this.textOutputTypeID.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textOutputTypeID.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textOutputTypeID.Properties.Appearance.Options.UseBackColor = true;
            this.textOutputTypeID.Properties.Appearance.Options.UseFont = true;
            this.textOutputTypeID.Properties.MaxLength = 50;
            this.textOutputTypeID.Properties.ReadOnly = true;
            this.textOutputTypeID.Size = new System.Drawing.Size(407, 24);
            this.textOutputTypeID.TabIndex = 1;
            this.textOutputTypeID.TabStop = false;
            // 
            // textOutputTypeName
            // 
            this.textOutputTypeName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textOutputTypeName.Location = new System.Drawing.Point(115, 39);
            this.textOutputTypeName.Name = "textOutputTypeName";
            this.textOutputTypeName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textOutputTypeName.Properties.Appearance.Options.UseFont = true;
            this.textOutputTypeName.Properties.MaxLength = 150;
            this.textOutputTypeName.Size = new System.Drawing.Size(407, 24);
            this.textOutputTypeName.TabIndex = 3;
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(115, 221);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.Properties.Appearance.Options.UseFont = true;
            this.chkIsActive.Properties.Caption = "Kích hoạt";
            this.chkIsActive.Size = new System.Drawing.Size(118, 22);
            this.chkIsActive.TabIndex = 8;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(254, 261);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 9;
            // 
            // rdoOutputType
            // 
            this.rdoOutputType.Location = new System.Drawing.Point(115, 99);
            this.rdoOutputType.Name = "rdoOutputType";
            this.rdoOutputType.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.rdoOutputType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoOutputType.Properties.Appearance.Options.UseBackColor = true;
            this.rdoOutputType.Properties.Appearance.Options.UseFont = true;
            this.rdoOutputType.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.rdoOutputType.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Xuất bán hàng"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Xuất hàng khuyến mãi"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Xuất trả hàng"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Xuất chuyển kho nội bộ"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Xuất điều chỉnh kho")});
            this.rdoOutputType.Size = new System.Drawing.Size(404, 85);
            this.rdoOutputType.TabIndex = 6;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(12, 73);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(79, 18);
            this.labelControl2.TabIndex = 4;
            this.labelControl2.Text = "Loại thu/chi:";
            // 
            // voucherTypeControl1
            // 
            this.voucherTypeControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.voucherTypeControl1.Appearance.Options.UseFont = true;
            this.voucherTypeControl1.IsMultiSelect = false;
            this.voucherTypeControl1.Location = new System.Drawing.Point(115, 70);
            this.voucherTypeControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.voucherTypeControl1.Name = "voucherTypeControl1";
            this.voucherTypeControl1.OldVoucherTypeID = -1;
            this.voucherTypeControl1.Size = new System.Drawing.Size(404, 25);
            this.voucherTypeControl1.TabIndex = 5;
            this.voucherTypeControl1.VoucherTypeID = -1;
            this.voucherTypeControl1.VoucherTypeIDList = "";
            this.voucherTypeControl1.VoucherTypeName = "";
            // 
            // checkIsRevenue
            // 
            this.checkIsRevenue.Location = new System.Drawing.Point(115, 190);
            this.checkIsRevenue.Name = "checkIsRevenue";
            this.checkIsRevenue.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkIsRevenue.Properties.Appearance.Options.UseFont = true;
            this.checkIsRevenue.Properties.Caption = "Lên báo cáo doanh thu";
            this.checkIsRevenue.Size = new System.Drawing.Size(353, 22);
            this.checkIsRevenue.TabIndex = 7;
            // 
            // frmOutputType
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 300);
            this.Controls.Add(this.checkIsRevenue);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.voucherTypeControl1);
            this.Controls.Add(this.rdoOutputType);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.textOutputTypeName);
            this.Controls.Add(this.textOutputTypeID);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmOutputType";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hình thức xuất";
            this.Load += new System.EventHandler(this.frmOutputType_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmOutputType_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textOutputTypeID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textOutputTypeName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoOutputType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkIsRevenue.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textOutputTypeID;
        private DevExpress.XtraEditors.TextEdit textOutputTypeName;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.RadioGroup rdoOutputType;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private SYSCONTROL.VoucherTypeControl voucherTypeControl1;
        private DevExpress.XtraEditors.CheckEdit checkIsRevenue;
    }
}