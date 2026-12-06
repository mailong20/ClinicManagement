namespace ClinicManagement.DUI.SYSCONTROL
{
    partial class CampaignControl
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
            this.lookCampaign = new DevExpress.XtraEditors.LookUpEdit();
            ((System.ComponentModel.ISupportInitialize)(this.lookCampaign.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lookCampaign
            // 
            this.lookCampaign.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lookCampaign.Location = new System.Drawing.Point(0, 0);
            this.lookCampaign.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lookCampaign.Name = "lookCampaign";
            this.lookCampaign.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookCampaign.Properties.Appearance.Options.UseFont = true;
            this.lookCampaign.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookCampaign.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookCampaign.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookCampaign.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CAMPAIGNNAME", "Chiến dịch")});
            this.lookCampaign.Properties.NullText = "-- Chọn chiến dịch --";
            this.lookCampaign.Size = new System.Drawing.Size(406, 24);
            this.lookCampaign.TabIndex = 0;
            this.lookCampaign.EditValueChanged += new System.EventHandler(this.lookCampaign_EditValueChanged);
            // 
            // CampaignControl
            // 
            this.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lookCampaign);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "CampaignControl";
            this.Size = new System.Drawing.Size(406, 25);
            this.Load += new System.EventHandler(this.CampaignControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lookCampaign.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.LookUpEdit lookCampaign;
    }
}
