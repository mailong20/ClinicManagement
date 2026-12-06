namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmInputType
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
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.textInputTypeID = new DevExpress.XtraEditors.TextEdit();
            this.textInputTypeName = new DevExpress.XtraEditors.TextEdit();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            this.radioGroup1 = new DevExpress.XtraEditors.RadioGroup();
            this.voucherTypeControl1 = new ClinicManagement.DUI.SYSCONTROL.VoucherTypeControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.checkIsCostPrice = new DevExpress.XtraEditors.CheckEdit();
            ((System.ComponentModel.ISupportInitialize)(this.textInputTypeID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textInputTypeName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroup1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkIsCostPrice.Properties)).BeginInit();
            this.SuspendLayout();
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
            // textInputTypeID
            // 
            this.textInputTypeID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textInputTypeID.Location = new System.Drawing.Point(118, 9);
            this.textInputTypeID.Name = "textInputTypeID";
            this.textInputTypeID.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textInputTypeID.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textInputTypeID.Properties.Appearance.Options.UseBackColor = true;
            this.textInputTypeID.Properties.Appearance.Options.UseFont = true;
            this.textInputTypeID.Properties.MaxLength = 50;
            this.textInputTypeID.Properties.ReadOnly = true;
            this.textInputTypeID.Size = new System.Drawing.Size(404, 24);
            this.textInputTypeID.TabIndex = 1;
            this.textInputTypeID.TabStop = false;
            // 
            // textInputTypeName
            // 
            this.textInputTypeName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textInputTypeName.Location = new System.Drawing.Point(118, 39);
            this.textInputTypeName.Name = "textInputTypeName";
            this.textInputTypeName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textInputTypeName.Properties.Appearance.Options.UseFont = true;
            this.textInputTypeName.Properties.MaxLength = 150;
            this.textInputTypeName.Size = new System.Drawing.Size(404, 24);
            this.textInputTypeName.TabIndex = 3;
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(118, 218);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.Properties.Appearance.Options.UseFont = true;
            this.chkIsActive.Properties.Caption = "Kích hoạt";
            this.chkIsActive.Size = new System.Drawing.Size(115, 22);
            this.chkIsActive.TabIndex = 7;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(254, 242);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 8;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(405, 237);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 9;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // radioGroup1
            // 
            this.radioGroup1.Location = new System.Drawing.Point(118, 99);
            this.radioGroup1.Name = "radioGroup1";
            this.radioGroup1.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.radioGroup1.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroup1.Properties.Appearance.Options.UseBackColor = true;
            this.radioGroup1.Properties.Appearance.Options.UseFont = true;
            this.radioGroup1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.radioGroup1.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Nhập hàng mới"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Nhập trả hàng"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Nhập chuyển kho nội bộ"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Nhập hàng khuyến mãi"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Nhập điều chỉnh kho")});
            this.radioGroup1.Size = new System.Drawing.Size(404, 80);
            this.radioGroup1.TabIndex = 6;
            // 
            // voucherTypeControl1
            // 
            this.voucherTypeControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.voucherTypeControl1.Appearance.Options.UseFont = true;
            this.voucherTypeControl1.IsMultiSelect = false;
            this.voucherTypeControl1.Location = new System.Drawing.Point(118, 70);
            this.voucherTypeControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.voucherTypeControl1.Name = "voucherTypeControl1";
            this.voucherTypeControl1.OldVoucherTypeID = -1;
            this.voucherTypeControl1.Size = new System.Drawing.Size(404, 25);
            this.voucherTypeControl1.TabIndex = 5;
            this.voucherTypeControl1.VoucherTypeID = -1;
            this.voucherTypeControl1.VoucherTypeIDList = "";
            this.voucherTypeControl1.VoucherTypeName = "";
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
            // checkIsCostPrice
            // 
            this.checkIsCostPrice.Location = new System.Drawing.Point(118, 185);
            this.checkIsCostPrice.Name = "checkIsCostPrice";
            this.checkIsCostPrice.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkIsCostPrice.Properties.Appearance.Options.UseFont = true;
            this.checkIsCostPrice.Properties.Caption = "Tham gia tính giá vốn";
            this.checkIsCostPrice.Size = new System.Drawing.Size(353, 22);
            this.checkIsCostPrice.TabIndex = 10;
            // 
            // frmInputType
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 281);
            this.Controls.Add(this.checkIsCostPrice);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.voucherTypeControl1);
            this.Controls.Add(this.radioGroup1);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.textInputTypeName);
            this.Controls.Add(this.textInputTypeID);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmInputType";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hình thức nhập";
            this.Load += new System.EventHandler(this.frmInputType_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmInputType_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textInputTypeID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textInputTypeName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroup1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkIsCostPrice.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textInputTypeID;
        private DevExpress.XtraEditors.TextEdit textInputTypeName;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.RadioGroup radioGroup1;
        private SYSCONTROL.VoucherTypeControl voucherTypeControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.CheckEdit checkIsCostPrice;
    }
}