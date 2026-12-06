namespace ClinicManagement.DUI.SYSCONTROL
{
    partial class CustomerControl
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
            this.textCustomerName = new DevExpress.XtraEditors.TextEdit();
            this.btnAddCustomer = new DevExpress.XtraEditors.SimpleButton();
            this.btnSearchCustomer = new DevExpress.XtraEditors.SimpleButton();
            this.textCustomerCode = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.textCustomerName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCustomerCode.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // textCustomerName
            // 
            this.textCustomerName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textCustomerName.Location = new System.Drawing.Point(108, 0);
            this.textCustomerName.Margin = new System.Windows.Forms.Padding(4);
            this.textCustomerName.Name = "textCustomerName";
            this.textCustomerName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCustomerName.Properties.Appearance.Options.UseFont = true;
            this.textCustomerName.Properties.MaxLength = 500;
            this.textCustomerName.Size = new System.Drawing.Size(560, 24);
            this.textCustomerName.TabIndex = 2;
            this.textCustomerName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textCustomerName_KeyDown);
            // 
            // btnAddCustomer
            // 
            this.btnAddCustomer.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCustomer.Appearance.Options.UseFont = true;
            this.btnAddCustomer.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.add_16x16;
            this.btnAddCustomer.Location = new System.Drawing.Point(82, 0);
            this.btnAddCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.Size = new System.Drawing.Size(24, 24);
            this.btnAddCustomer.TabIndex = 1;
            this.btnAddCustomer.ToolTip = "Tạo khách hàng mới";
            this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomer_Click);
            // 
            // btnSearchCustomer
            // 
            this.btnSearchCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchCustomer.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchCustomer.Appearance.Options.UseFont = true;
            this.btnSearchCustomer.Location = new System.Drawing.Point(672, 0);
            this.btnSearchCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearchCustomer.Name = "btnSearchCustomer";
            this.btnSearchCustomer.Size = new System.Drawing.Size(24, 24);
            this.btnSearchCustomer.TabIndex = 3;
            this.btnSearchCustomer.Text = "...";
            this.btnSearchCustomer.ToolTip = "Tìm kiếm khách hàng";
            this.btnSearchCustomer.Click += new System.EventHandler(this.btnSearchCustomer_Click);
            // 
            // textCustomerCode
            // 
            this.textCustomerCode.EditValue = "";
            this.textCustomerCode.Location = new System.Drawing.Point(0, 0);
            this.textCustomerCode.Margin = new System.Windows.Forms.Padding(4);
            this.textCustomerCode.Name = "textCustomerCode";
            this.textCustomerCode.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textCustomerCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCustomerCode.Properties.Appearance.Options.UseBackColor = true;
            this.textCustomerCode.Properties.Appearance.Options.UseFont = true;
            this.textCustomerCode.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textCustomerCode.Properties.MaxLength = 50;
            this.textCustomerCode.Size = new System.Drawing.Size(80, 24);
            this.textCustomerCode.TabIndex = 0;
            this.textCustomerCode.ToolTip = "Hotkeys: F4";
            this.textCustomerCode.TextChanged += new System.EventHandler(this.textCustomerCode_TextChanged);
            this.textCustomerCode.GotFocus += new System.EventHandler(this.textCustomerCode_GotFocus);
            this.textCustomerCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textCustomerCode_KeyDown);
            // 
            // CustomerControl
            // 
            this.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textCustomerCode);
            this.Controls.Add(this.btnSearchCustomer);
            this.Controls.Add(this.btnAddCustomer);
            this.Controls.Add(this.textCustomerName);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CustomerControl";
            this.Size = new System.Drawing.Size(700, 25);
            ((System.ComponentModel.ISupportInitialize)(this.textCustomerName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCustomerCode.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton btnAddCustomer;
        private DevExpress.XtraEditors.SimpleButton btnSearchCustomer;
        private DevExpress.XtraEditors.TextEdit textCustomerCode;
        public DevExpress.XtraEditors.TextEdit textCustomerName;
    }
}
