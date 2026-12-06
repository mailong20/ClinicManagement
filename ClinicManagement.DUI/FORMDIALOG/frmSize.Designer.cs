namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmSize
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
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.textSizeName = new DevExpress.XtraEditors.TextEdit();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.textDescription = new DevExpress.XtraEditors.MemoEdit();
            this.textSizeID = new DevExpress.XtraEditors.TextEdit();
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.textSizeName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSizeID.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(405, 225);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 45);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(60, 18);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Tên size:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 72);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(43, 18);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "Mô tả:";
            // 
            // textSizeName
            // 
            this.textSizeName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textSizeName.Location = new System.Drawing.Point(109, 42);
            this.textSizeName.Name = "textSizeName";
            this.textSizeName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textSizeName.Properties.Appearance.Options.UseFont = true;
            this.textSizeName.Properties.MaxLength = 100;
            this.textSizeName.Size = new System.Drawing.Size(413, 24);
            this.textSizeName.TabIndex = 1;
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(109, 207);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.Properties.Appearance.Options.UseFont = true;
            this.chkIsActive.Properties.Caption = "Kích hoạt";
            this.chkIsActive.Size = new System.Drawing.Size(124, 22);
            this.chkIsActive.TabIndex = 4;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(254, 230);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 5;
            // 
            // textDescription
            // 
            this.textDescription.Location = new System.Drawing.Point(109, 72);
            this.textDescription.Name = "textDescription";
            this.textDescription.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textDescription.Properties.Appearance.Options.UseFont = true;
            this.textDescription.Properties.MaxLength = 250;
            this.textDescription.Size = new System.Drawing.Size(413, 129);
            this.textDescription.TabIndex = 3;
            // 
            // textSizeID
            // 
            this.textSizeID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textSizeID.Location = new System.Drawing.Point(109, 12);
            this.textSizeID.Name = "textSizeID";
            this.textSizeID.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textSizeID.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textSizeID.Properties.Appearance.Options.UseBackColor = true;
            this.textSizeID.Properties.Appearance.Options.UseFont = true;
            this.textSizeID.Properties.MaxLength = 150;
            this.textSizeID.Properties.ReadOnly = true;
            this.textSizeID.Size = new System.Drawing.Size(413, 24);
            this.textSizeID.TabIndex = 10;
            this.textSizeID.TabStop = false;
            // 
            // labelControl15
            // 
            this.labelControl15.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl15.Appearance.Options.UseFont = true;
            this.labelControl15.Location = new System.Drawing.Point(12, 15);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(54, 18);
            this.labelControl15.TabIndex = 9;
            this.labelControl15.Text = "Mã size:";
            // 
            // frmSize
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 269);
            this.Controls.Add(this.textSizeID);
            this.Controls.Add(this.labelControl15);
            this.Controls.Add(this.textDescription);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.textSizeName);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSize";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Size/kích thước";
            this.Load += new System.EventHandler(this.frmSize_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSize_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textSizeName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSizeID.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textSizeName;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.MemoEdit textDescription;
        private DevExpress.XtraEditors.TextEdit textSizeID;
        private DevExpress.XtraEditors.LabelControl labelControl15;
    }
}