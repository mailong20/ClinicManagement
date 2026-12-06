namespace ClinicManagement.DUI.SYSCONTROL
{
    partial class VatTypeControl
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
            this.lookVatType = new DevExpress.XtraEditors.LookUpEdit();
            ((System.ComponentModel.ISupportInitialize)(this.lookVatType.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lookVatType
            // 
            this.lookVatType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lookVatType.Location = new System.Drawing.Point(0, 0);
            this.lookVatType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lookVatType.Name = "lookVatType";
            this.lookVatType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookVatType.Properties.Appearance.Options.UseFont = true;
            this.lookVatType.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookVatType.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookVatType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookVatType.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("VATTYPENAME", "Thuế suất")});
            this.lookVatType.Properties.NullText = "-- Chọn thuế suất --";
            this.lookVatType.Size = new System.Drawing.Size(406, 24);
            this.lookVatType.TabIndex = 0;
            this.lookVatType.EditValueChanged += new System.EventHandler(this.lookVatType_EditValueChanged);
            // 
            // VatTypeControl
            // 
            this.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lookVatType);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "VatTypeControl";
            this.Size = new System.Drawing.Size(406, 25);
            this.Load += new System.EventHandler(this.VatTypeControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lookVatType.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.LookUpEdit lookVatType;
    }
}
