namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmQuantityUnit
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
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.textQuantityUnitName = new DevExpress.XtraEditors.TextEdit();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.textQuantityUnitID = new DevExpress.XtraEditors.TextEdit();
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.textQuantityUnitName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textQuantityUnitID.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(405, 119);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 45);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(76, 18);
            this.labelControl3.TabIndex = 0;
            this.labelControl3.Text = "Tên đơn vị:";
            // 
            // textQuantityUnitName
            // 
            this.textQuantityUnitName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textQuantityUnitName.Location = new System.Drawing.Point(109, 42);
            this.textQuantityUnitName.Name = "textQuantityUnitName";
            this.textQuantityUnitName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textQuantityUnitName.Properties.Appearance.Options.UseFont = true;
            this.textQuantityUnitName.Properties.MaxLength = 150;
            this.textQuantityUnitName.Size = new System.Drawing.Size(413, 24);
            this.textQuantityUnitName.TabIndex = 1;
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(109, 72);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.Properties.Appearance.Options.UseFont = true;
            this.chkIsActive.Properties.Caption = "Kích hoạt";
            this.chkIsActive.Size = new System.Drawing.Size(124, 22);
            this.chkIsActive.TabIndex = 2;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(254, 124);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 3;
            // 
            // textQuantityUnitID
            // 
            this.textQuantityUnitID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textQuantityUnitID.Location = new System.Drawing.Point(109, 12);
            this.textQuantityUnitID.Name = "textQuantityUnitID";
            this.textQuantityUnitID.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textQuantityUnitID.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textQuantityUnitID.Properties.Appearance.Options.UseBackColor = true;
            this.textQuantityUnitID.Properties.Appearance.Options.UseFont = true;
            this.textQuantityUnitID.Properties.MaxLength = 150;
            this.textQuantityUnitID.Properties.ReadOnly = true;
            this.textQuantityUnitID.Size = new System.Drawing.Size(413, 24);
            this.textQuantityUnitID.TabIndex = 6;
            this.textQuantityUnitID.TabStop = false;
            // 
            // labelControl15
            // 
            this.labelControl15.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl15.Appearance.Options.UseFont = true;
            this.labelControl15.Location = new System.Drawing.Point(12, 15);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(70, 18);
            this.labelControl15.TabIndex = 5;
            this.labelControl15.Text = "Mã đơn vị:";
            // 
            // frmQuantityUnit
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 163);
            this.Controls.Add(this.textQuantityUnitID);
            this.Controls.Add(this.labelControl15);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.textQuantityUnitName);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmQuantityUnit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đơn vị tính";
            this.Load += new System.EventHandler(this.frmQuantityUnit_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmQuantityUnit_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textQuantityUnitName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textQuantityUnitID.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textQuantityUnitName;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.TextEdit textQuantityUnitID;
        private DevExpress.XtraEditors.LabelControl labelControl15;
    }
}