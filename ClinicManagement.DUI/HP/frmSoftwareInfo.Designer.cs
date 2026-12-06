namespace ClinicManagement.DUI.HP
{
    partial class frmSoftwareInfo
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
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            this.labelVersion = new DevExpress.XtraEditors.LabelControl();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl15
            // 
            this.labelControl15.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl15.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.labelControl15.Appearance.ForeColor = System.Drawing.SystemColors.Highlight;
            this.labelControl15.Appearance.Options.UseFont = true;
            this.labelControl15.Appearance.Options.UseForeColor = true;
            this.labelControl15.Location = new System.Drawing.Point(159, 23);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(359, 25);
            this.labelControl15.TabIndex = 3;
            this.labelControl15.Text = "CLINIC MANAGEMENT SOFTWARE";
            this.labelControl15.Click += new System.EventHandler(this.LabelControl15_Click);
            // 
            // labelVersion
            // 
            this.labelVersion.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVersion.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.labelVersion.Appearance.Options.UseFont = true;
            this.labelVersion.Location = new System.Drawing.Point(159, 54);
            this.labelVersion.Name = "labelVersion";
            this.labelVersion.Size = new System.Drawing.Size(66, 18);
            this.labelVersion.TabIndex = 5;
            this.labelVersion.Text = "Version: ";
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.Image = global::ClinicManagement.DUI.Properties.Resources.hospital;
            this.panelControl1.Appearance.Options.UseImage = true;
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Location = new System.Drawing.Point(8, 8);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(128, 128);
            this.panelControl1.TabIndex = 6;
            this.panelControl1.Click += new System.EventHandler(this.PanelControl1_Click);
            // 
            // frmSoftwareInfo
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(525, 153);
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.labelVersion);
            this.Controls.Add(this.labelControl15);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmSoftwareInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmSoftwareInfo_Load);
            this.Click += new System.EventHandler(this.FrmSoftwareInfo_Click);
            this.DoubleClick += new System.EventHandler(this.FrmSoftwareInfo_DoubleClick);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSoftwareInfo_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl15;
        private DevExpress.XtraEditors.LabelControl labelVersion;
        private DevExpress.XtraEditors.PanelControl panelControl1;
    }
}
