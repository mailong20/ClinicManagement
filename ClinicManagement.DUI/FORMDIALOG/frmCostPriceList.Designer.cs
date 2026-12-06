namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmCostPriceList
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
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.textProductCode = new DevExpress.XtraEditors.TextEdit();
            this.textBarcode = new DevExpress.XtraEditors.TextEdit();
            this.textProductName = new DevExpress.XtraEditors.TextEdit();
            this.chkApplyAllBranch = new DevExpress.XtraEditors.CheckEdit();
            this.groupStore = new DevExpress.XtraEditors.GroupControl();
            this.checkListStore = new DevExpress.XtraEditors.CheckedListBoxControl();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.ctrlProductQuantityUnit1 = new ClinicManagement.DUI.PAGE.ctrlProductQuantityUnit();
            ((System.ComponentModel.ISupportInitialize)(this.textProductCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBarcode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textProductName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkApplyAllBranch.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupStore)).BeginInit();
            this.groupStore.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkListStore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(805, 376);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 12);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(95, 18);
            this.labelControl1.TabIndex = 3;
            this.labelControl1.Text = "Mã sản phẩm:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(487, 12);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(58, 18);
            this.labelControl2.TabIndex = 5;
            this.labelControl2.Text = "Barcode:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 42);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(101, 18);
            this.labelControl3.TabIndex = 7;
            this.labelControl3.Text = "Tên sản phẩm:";
            // 
            // textProductCode
            // 
            this.textProductCode.Location = new System.Drawing.Point(123, 9);
            this.textProductCode.Name = "textProductCode";
            this.textProductCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textProductCode.Properties.Appearance.Options.UseFont = true;
            this.textProductCode.Properties.MaxLength = 500;
            this.textProductCode.Properties.ReadOnly = true;
            this.textProductCode.Size = new System.Drawing.Size(349, 24);
            this.textProductCode.TabIndex = 4;
            this.textProductCode.TabStop = false;
            // 
            // textBarcode
            // 
            this.textBarcode.Location = new System.Drawing.Point(573, 9);
            this.textBarcode.Name = "textBarcode";
            this.textBarcode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBarcode.Properties.Appearance.Options.UseFont = true;
            this.textBarcode.Properties.MaxLength = 500;
            this.textBarcode.Properties.ReadOnly = true;
            this.textBarcode.Size = new System.Drawing.Size(349, 24);
            this.textBarcode.TabIndex = 6;
            this.textBarcode.TabStop = false;
            // 
            // textProductName
            // 
            this.textProductName.Location = new System.Drawing.Point(123, 39);
            this.textProductName.Name = "textProductName";
            this.textProductName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textProductName.Properties.Appearance.Options.UseFont = true;
            this.textProductName.Properties.MaxLength = 500;
            this.textProductName.Size = new System.Drawing.Size(799, 24);
            this.textProductName.TabIndex = 8;
            this.textProductName.TabStop = false;
            // 
            // chkApplyAllBranch
            // 
            this.chkApplyAllBranch.Enabled = false;
            this.chkApplyAllBranch.Location = new System.Drawing.Point(573, 67);
            this.chkApplyAllBranch.Name = "chkApplyAllBranch";
            this.chkApplyAllBranch.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkApplyAllBranch.Properties.Appearance.Options.UseFont = true;
            this.chkApplyAllBranch.Properties.Caption = "Áp dụng giá cho tất cả chi nhánh";
            this.chkApplyAllBranch.Size = new System.Drawing.Size(273, 22);
            this.chkApplyAllBranch.TabIndex = 20;
            this.chkApplyAllBranch.Visible = false;
            // 
            // groupStore
            // 
            this.groupStore.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupStore.Appearance.Options.UseFont = true;
            this.groupStore.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupStore.AppearanceCaption.Options.UseFont = true;
            this.groupStore.Controls.Add(this.checkListStore);
            this.groupStore.Enabled = false;
            this.groupStore.Location = new System.Drawing.Point(12, 366);
            this.groupStore.Name = "groupStore";
            this.groupStore.Size = new System.Drawing.Size(910, 178);
            this.groupStore.TabIndex = 22;
            this.groupStore.Text = "Áp dụng giá trên chi nhánh";
            this.groupStore.Visible = false;
            // 
            // checkListStore
            // 
            this.checkListStore.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkListStore.Appearance.Options.UseFont = true;
            this.checkListStore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkListStore.ItemHeight = 28;
            this.checkListStore.Location = new System.Drawing.Point(2, 25);
            this.checkListStore.Name = "checkListStore";
            this.checkListStore.Size = new System.Drawing.Size(906, 151);
            this.checkListStore.TabIndex = 0;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(654, 381);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 2;
            // 
            // ctrlProductQuantityUnit1
            // 
            this.ctrlProductQuantityUnit1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlProductQuantityUnit1.Appearance.Options.UseFont = true;
            this.ctrlProductQuantityUnit1.IsLoad = false;
            this.ctrlProductQuantityUnit1.Location = new System.Drawing.Point(12, 70);
            this.ctrlProductQuantityUnit1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ctrlProductQuantityUnit1.Name = "ctrlProductQuantityUnit1";
            this.ctrlProductQuantityUnit1.Size = new System.Drawing.Size(910, 289);
            this.ctrlProductQuantityUnit1.TabIndex = 0;
            // 
            // frmCostPriceList
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(934, 420);
            this.Controls.Add(this.ctrlProductQuantityUnit1);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.chkApplyAllBranch);
            this.Controls.Add(this.textProductName);
            this.Controls.Add(this.textBarcode);
            this.Controls.Add(this.textProductCode);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.groupStore);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCostPriceList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bảng giá sản phẩm";
            this.Load += new System.EventHandler(this.frmPriceList_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPriceList_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textProductCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBarcode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textProductName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkApplyAllBranch.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupStore)).EndInit();
            this.groupStore.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.checkListStore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textProductCode;
        private DevExpress.XtraEditors.TextEdit textBarcode;
        private DevExpress.XtraEditors.TextEdit textProductName;
        private DevExpress.XtraEditors.CheckEdit chkApplyAllBranch;
        private DevExpress.XtraEditors.GroupControl groupStore;
        private DevExpress.XtraEditors.CheckedListBoxControl checkListStore;
        private PAGE.ctrlProductQuantityUnit ctrlProductQuantityUnit1;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
    }
}