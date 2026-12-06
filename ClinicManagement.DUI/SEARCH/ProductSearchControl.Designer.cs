namespace ClinicManagement.DUI.SEARCH
{
    partial class ProductSearchControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textProductCode = new DevExpress.XtraEditors.TextEdit();
            this.btnSearchProduct = new DevExpress.XtraEditors.SimpleButton();
            this.textProductName = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.textProductCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textProductName.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // textProductCode
            // 
            this.textProductCode.EditValue = "";
            this.textProductCode.Location = new System.Drawing.Point(0, 0);
            this.textProductCode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textProductCode.Name = "textProductCode";
            this.textProductCode.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textProductCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textProductCode.Properties.Appearance.Options.UseBackColor = true;
            this.textProductCode.Properties.Appearance.Options.UseFont = true;
            this.textProductCode.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textProductCode.Properties.MaxLength = 50;
            this.textProductCode.Size = new System.Drawing.Size(169, 24);
            this.textProductCode.TabIndex = 4;
            this.textProductCode.ToolTip = "Hotkeys: F4";
            this.textProductCode.TextChanged += new System.EventHandler(this.textProductCode_TextChanged);
            this.textProductCode.GotFocus += new System.EventHandler(this.textProductCode_GotFocus);
            this.textProductCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textProductCode_KeyDown);
            // 
            // btnSearchProduct
            // 
            this.btnSearchProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchProduct.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchProduct.Appearance.Options.UseFont = true;
            this.btnSearchProduct.Location = new System.Drawing.Point(757, 0);
            this.btnSearchProduct.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearchProduct.Name = "btnSearchProduct";
            this.btnSearchProduct.Size = new System.Drawing.Size(24, 24);
            this.btnSearchProduct.TabIndex = 7;
            this.btnSearchProduct.Text = "...";
            this.btnSearchProduct.ToolTip = "Tìm kiếm hàng hóa";
            this.btnSearchProduct.Click += new System.EventHandler(this.btnSearchProduct_Click);
            // 
            // textProductName
            // 
            this.textProductName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textProductName.Location = new System.Drawing.Point(171, 0);
            this.textProductName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textProductName.Name = "textProductName";
            this.textProductName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textProductName.Properties.Appearance.Options.UseFont = true;
            this.textProductName.Properties.MaxLength = 500;
            this.textProductName.Size = new System.Drawing.Size(582, 24);
            this.textProductName.TabIndex = 6;
            this.textProductName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textProductName_KeyDown);
            // 
            // ProductSearchControl
            // 
            this.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textProductCode);
            this.Controls.Add(this.btnSearchProduct);
            this.Controls.Add(this.textProductName);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ProductSearchControl";
            this.Size = new System.Drawing.Size(784, 25);
            ((System.ComponentModel.ISupportInitialize)(this.textProductCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textProductName.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit textProductCode;
        private DevExpress.XtraEditors.SimpleButton btnSearchProduct;
        private DevExpress.XtraEditors.TextEdit textProductName;
    }
}
