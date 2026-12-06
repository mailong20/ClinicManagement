namespace ClinicManagement.DUI.SYSCONTROL
{
    partial class DepartmentControl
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
            this.lookDepartment = new DevExpress.XtraEditors.LookUpEdit();
            ((System.ComponentModel.ISupportInitialize)(this.lookDepartment.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lookDepartment
            // 
            this.lookDepartment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lookDepartment.Location = new System.Drawing.Point(0, 0);
            this.lookDepartment.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lookDepartment.Name = "lookDepartment";
            this.lookDepartment.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookDepartment.Properties.Appearance.Options.UseFont = true;
            this.lookDepartment.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookDepartment.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookDepartment.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookDepartment.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DEPARTMENTNAME", "Phòng ban")});
            this.lookDepartment.Properties.NullText = "-- Chọn phòng ban --";
            this.lookDepartment.Size = new System.Drawing.Size(406, 24);
            this.lookDepartment.TabIndex = 0;
            this.lookDepartment.EditValueChanged += new System.EventHandler(this.lookDepartment_EditValueChanged);
            // 
            // DepartmentControl
            // 
            this.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lookDepartment);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "DepartmentControl";
            this.Size = new System.Drawing.Size(406, 25);
            this.Load += new System.EventHandler(this.DepartmentControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lookDepartment.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.LookUpEdit lookDepartment;
    }
}
