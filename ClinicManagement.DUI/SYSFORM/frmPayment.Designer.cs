
namespace ClinicManagement.DUI.SYSFORM
{
    partial class frmPayment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPayment));
            this.labelRemainingDebt = new DevExpress.XtraEditors.LabelControl();
            this.vndRemainingDebt = new DevExpress.XtraEditors.TextEdit();
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            this.vndPaid = new DevExpress.XtraEditors.TextEdit();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.vndTotalAmount = new DevExpress.XtraEditors.TextEdit();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.vndRemainingDebt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndPaid.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndTotalAmount.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelRemainingDebt
            // 
            this.labelRemainingDebt.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRemainingDebt.Appearance.Options.UseFont = true;
            this.labelRemainingDebt.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.labelRemainingDebt.Location = new System.Drawing.Point(16, 138);
            this.labelRemainingDebt.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelRemainingDebt.Name = "labelRemainingDebt";
            this.labelRemainingDebt.Size = new System.Drawing.Size(198, 25);
            this.labelRemainingDebt.TabIndex = 22;
            this.labelRemainingDebt.Text = "Thối lại:";
            // 
            // vndRemainingDebt
            // 
            this.vndRemainingDebt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vndRemainingDebt.EditValue = "0";
            this.vndRemainingDebt.Location = new System.Drawing.Point(227, 136);
            this.vndRemainingDebt.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.vndRemainingDebt.Name = "vndRemainingDebt";
            this.vndRemainingDebt.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndRemainingDebt.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.vndRemainingDebt.Properties.Appearance.Options.UseFont = true;
            this.vndRemainingDebt.Properties.Appearance.Options.UseForeColor = true;
            this.vndRemainingDebt.Properties.Appearance.Options.UseTextOptions = true;
            this.vndRemainingDebt.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndRemainingDebt.Properties.DisplayFormat.FormatString = "N0";
            this.vndRemainingDebt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndRemainingDebt.Properties.EditFormat.FormatString = "N0";
            this.vndRemainingDebt.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndRemainingDebt.Properties.Mask.EditMask = "N0";
            this.vndRemainingDebt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndRemainingDebt.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndRemainingDebt.Properties.MaxLength = 23;
            this.vndRemainingDebt.Properties.ReadOnly = true;
            this.vndRemainingDebt.Size = new System.Drawing.Size(267, 32);
            this.vndRemainingDebt.TabIndex = 23;
            this.vndRemainingDebt.TabStop = false;
            // 
            // labelControl15
            // 
            this.labelControl15.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl15.Appearance.Options.UseFont = true;
            this.labelControl15.Location = new System.Drawing.Point(16, 104);
            this.labelControl15.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(196, 25);
            this.labelControl15.TabIndex = 20;
            this.labelControl15.Text = "Số tiền khách đưa:";
            // 
            // vndPaid
            // 
            this.vndPaid.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vndPaid.EditValue = "0";
            this.vndPaid.Location = new System.Drawing.Point(227, 99);
            this.vndPaid.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.vndPaid.Name = "vndPaid";
            this.vndPaid.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndPaid.Properties.Appearance.ForeColor = System.Drawing.Color.Green;
            this.vndPaid.Properties.Appearance.Options.UseFont = true;
            this.vndPaid.Properties.Appearance.Options.UseForeColor = true;
            this.vndPaid.Properties.Appearance.Options.UseTextOptions = true;
            this.vndPaid.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndPaid.Properties.DisplayFormat.FormatString = "N0";
            this.vndPaid.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndPaid.Properties.EditFormat.FormatString = "N0";
            this.vndPaid.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndPaid.Properties.Mask.EditMask = "N0";
            this.vndPaid.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndPaid.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndPaid.Properties.MaxLength = 12;
            this.vndPaid.Size = new System.Drawing.Size(267, 32);
            this.vndPaid.TabIndex = 21;
            this.vndPaid.EditValueChanged += new System.EventHandler(this.vndPaid_EditValueChanged);
            // 
            // labelControl9
            // 
            this.labelControl9.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Appearance.Options.UseFont = true;
            this.labelControl9.Location = new System.Drawing.Point(16, 68);
            this.labelControl9.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(162, 25);
            this.labelControl9.TabIndex = 18;
            this.labelControl9.Text = "Tổng cộng tiền:";
            // 
            // vndTotalAmount
            // 
            this.vndTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vndTotalAmount.EditValue = "0";
            this.vndTotalAmount.Location = new System.Drawing.Point(227, 62);
            this.vndTotalAmount.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.vndTotalAmount.Name = "vndTotalAmount";
            this.vndTotalAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndTotalAmount.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.vndTotalAmount.Properties.Appearance.Options.UseFont = true;
            this.vndTotalAmount.Properties.Appearance.Options.UseForeColor = true;
            this.vndTotalAmount.Properties.Appearance.Options.UseTextOptions = true;
            this.vndTotalAmount.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndTotalAmount.Properties.DisplayFormat.FormatString = "N0";
            this.vndTotalAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndTotalAmount.Properties.EditFormat.FormatString = "N0";
            this.vndTotalAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndTotalAmount.Properties.Mask.EditMask = "N0";
            this.vndTotalAmount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndTotalAmount.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndTotalAmount.Properties.MaxLength = 23;
            this.vndTotalAmount.Properties.ReadOnly = true;
            this.vndTotalAmount.Size = new System.Drawing.Size(267, 32);
            this.vndTotalAmount.TabIndex = 19;
            this.vndTotalAmount.TabStop = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(377, 254);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 24;
            this.btnUpdate.Text = "LƯU - F5";
            // 
            // frmPayment
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(507, 299);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.labelRemainingDebt);
            this.Controls.Add(this.vndRemainingDebt);
            this.Controls.Add(this.labelControl15);
            this.Controls.Add(this.vndPaid);
            this.Controls.Add(this.labelControl9);
            this.Controls.Add(this.vndTotalAmount);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thanh toán";
            this.Load += new System.EventHandler(this.frmPayment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vndRemainingDebt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndPaid.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndTotalAmount.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelRemainingDebt;
        private DevExpress.XtraEditors.TextEdit vndRemainingDebt;
        private DevExpress.XtraEditors.LabelControl labelControl15;
        private DevExpress.XtraEditors.TextEdit vndPaid;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.TextEdit vndTotalAmount;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
    }
}