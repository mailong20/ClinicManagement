namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmCustomerGroup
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
            this.textGroupCode = new DevExpress.XtraEditors.TextEdit();
            this.textGroupName = new DevExpress.XtraEditors.TextEdit();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            this.radioCustomerType = new DevExpress.XtraEditors.RadioGroup();
            this.radioPriceLevel = new DevExpress.XtraEditors.RadioGroup();
            this.labelType = new DevExpress.XtraEditors.LabelControl();
            this.labelLevel = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.textGroupCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textGroupName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioCustomerType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioPriceLevel.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 12);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(67, 18);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Mã nhóm:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 42);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(73, 18);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "Tên nhóm:";
            // 
            // textGroupCode
            // 
            this.textGroupCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textGroupCode.EditValue = "";
            this.textGroupCode.Location = new System.Drawing.Point(109, 9);
            this.textGroupCode.Name = "textGroupCode";
            this.textGroupCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textGroupCode.Properties.Appearance.Options.UseFont = true;
            this.textGroupCode.Properties.MaxLength = 4;
            this.textGroupCode.Size = new System.Drawing.Size(413, 24);
            this.textGroupCode.TabIndex = 1;
            this.textGroupCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textGroupCode_KeyPress);
            // 
            // textGroupName
            // 
            this.textGroupName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textGroupName.Location = new System.Drawing.Point(109, 39);
            this.textGroupName.Name = "textGroupName";
            this.textGroupName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textGroupName.Properties.Appearance.Options.UseFont = true;
            this.textGroupName.Properties.MaxLength = 150;
            this.textGroupName.Size = new System.Drawing.Size(413, 24);
            this.textGroupName.TabIndex = 3;
            // 
            // chkIsActive
            // 
            this.chkIsActive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkIsActive.Location = new System.Drawing.Point(109, 154);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.Properties.Appearance.Options.UseFont = true;
            this.chkIsActive.Properties.Caption = "Kích hoạt";
            this.chkIsActive.Size = new System.Drawing.Size(124, 22);
            this.chkIsActive.TabIndex = 4;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(254, 184);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 5;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(405, 179);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // radioCustomerType
            // 
            this.radioCustomerType.Location = new System.Drawing.Point(109, 73);
            this.radioCustomerType.Name = "radioCustomerType";
            this.radioCustomerType.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.radioCustomerType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioCustomerType.Properties.Appearance.Options.UseBackColor = true;
            this.radioCustomerType.Properties.Appearance.Options.UseFont = true;
            this.radioCustomerType.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.radioCustomerType.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "KHÁCH LẺ      "),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "KHÁCH SỈ")});
            this.radioCustomerType.Properties.ItemsLayout = DevExpress.XtraEditors.RadioGroupItemsLayout.Flow;
            this.radioCustomerType.Size = new System.Drawing.Size(413, 32);
            this.radioCustomerType.TabIndex = 7;
            this.radioCustomerType.SelectedIndexChanged += new System.EventHandler(this.radioCustomerType_SelectedIndexChanged);
            // 
            // radioPriceLevel
            // 
            this.radioPriceLevel.Location = new System.Drawing.Point(109, 107);
            this.radioPriceLevel.Name = "radioPriceLevel";
            this.radioPriceLevel.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.radioPriceLevel.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioPriceLevel.Properties.Appearance.Options.UseBackColor = true;
            this.radioPriceLevel.Properties.Appearance.Options.UseFont = true;
            this.radioPriceLevel.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.radioPriceLevel.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Mức 1"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Mức 2"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Mức 3"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Mức 4"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Mức 5")});
            this.radioPriceLevel.Size = new System.Drawing.Size(404, 32);
            this.radioPriceLevel.TabIndex = 8;
            this.radioPriceLevel.Visible = false;
            // 
            // labelType
            // 
            this.labelType.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelType.Appearance.Options.UseFont = true;
            this.labelType.Location = new System.Drawing.Point(12, 73);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(30, 18);
            this.labelType.TabIndex = 9;
            this.labelType.Text = "Loại:";
            // 
            // labelLevel
            // 
            this.labelLevel.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLevel.Appearance.Options.UseFont = true;
            this.labelLevel.Location = new System.Drawing.Point(12, 114);
            this.labelLevel.Name = "labelLevel";
            this.labelLevel.Size = new System.Drawing.Size(56, 18);
            this.labelLevel.TabIndex = 10;
            this.labelLevel.Text = "Mức giá:";
            this.labelLevel.Visible = false;
            // 
            // frmCustomerGroup
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 223);
            this.Controls.Add(this.labelLevel);
            this.Controls.Add(this.labelType);
            this.Controls.Add(this.radioPriceLevel);
            this.Controls.Add(this.radioCustomerType);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.textGroupName);
            this.Controls.Add(this.textGroupCode);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCustomerGroup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nhóm khách hàng";
            this.Load += new System.EventHandler(this.frmCustomerGroup_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCustomerGroup_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textGroupCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textGroupName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioCustomerType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioPriceLevel.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textGroupCode;
        private DevExpress.XtraEditors.TextEdit textGroupName;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.RadioGroup radioCustomerType;
        private DevExpress.XtraEditors.RadioGroup radioPriceLevel;
        private DevExpress.XtraEditors.LabelControl labelType;
        private DevExpress.XtraEditors.LabelControl labelLevel;
    }
}