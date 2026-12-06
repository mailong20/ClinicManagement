namespace ClinicManagement.DUI.SYSCONTROL
{
    partial class SalesOrderStatusControl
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
            this.lookStatus = new DevExpress.XtraEditors.LookUpEdit();
            ((System.ComponentModel.ISupportInitialize)(this.lookStatus.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lookStatus
            // 
            this.lookStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lookStatus.Location = new System.Drawing.Point(0, 0);
            this.lookStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lookStatus.Name = "lookStatus";
            this.lookStatus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookStatus.Properties.Appearance.Options.UseFont = true;
            this.lookStatus.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookStatus.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookStatus.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookStatus.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("STATUSNAME", "Trạng thái")});
            this.lookStatus.Properties.NullText = "-- Chọn trạng thái --";
            this.lookStatus.Size = new System.Drawing.Size(406, 24);
            this.lookStatus.TabIndex = 0;
            this.lookStatus.EditValueChanged += new System.EventHandler(this.lookStatus_EditValueChanged);
            // 
            // SalesOrderStatusControl
            // 
            this.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lookStatus);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "SalesOrderStatusControl";
            this.Size = new System.Drawing.Size(406, 25);
            this.Load += new System.EventHandler(this.SalesOrderStatusControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lookStatus.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.LookUpEdit lookStatus;
    }
}
