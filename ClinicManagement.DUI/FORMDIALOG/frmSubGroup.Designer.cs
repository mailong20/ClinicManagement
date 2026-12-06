namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmSubGroup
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
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.textSubGroupCode = new DevExpress.XtraEditors.TextEdit();
            this.textSubGroupName = new DevExpress.XtraEditors.TextEdit();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            this.textDescription = new DevExpress.XtraEditors.MemoEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.ucCategory = new ClinicManagement.DUI.SYSCONTROL.CategoryControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.textSubGroupCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSubGroupName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 41);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(104, 18);
            this.labelControl1.TabIndex = 2;
            this.labelControl1.Text = "Mã nhóm hàng:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 71);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(110, 18);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Tên nhóm hàng:";
            // 
            // textSubGroupCode
            // 
            this.textSubGroupCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textSubGroupCode.Location = new System.Drawing.Point(135, 38);
            this.textSubGroupCode.Name = "textSubGroupCode";
            this.textSubGroupCode.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.textSubGroupCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textSubGroupCode.Properties.Appearance.Options.UseBackColor = true;
            this.textSubGroupCode.Properties.Appearance.Options.UseFont = true;
            this.textSubGroupCode.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textSubGroupCode.Properties.MaxLength = 20;
            this.textSubGroupCode.Size = new System.Drawing.Size(387, 24);
            this.textSubGroupCode.TabIndex = 3;
            this.textSubGroupCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textSubGroupID_KeyPress);
            // 
            // textSubGroupName
            // 
            this.textSubGroupName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textSubGroupName.Location = new System.Drawing.Point(135, 68);
            this.textSubGroupName.Name = "textSubGroupName";
            this.textSubGroupName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textSubGroupName.Properties.Appearance.Options.UseFont = true;
            this.textSubGroupName.Properties.MaxLength = 150;
            this.textSubGroupName.Size = new System.Drawing.Size(387, 24);
            this.textSubGroupName.TabIndex = 5;
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(135, 208);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.Properties.Appearance.Options.UseFont = true;
            this.chkIsActive.Properties.Caption = "Kích hoạt";
            this.chkIsActive.Size = new System.Drawing.Size(98, 22);
            this.chkIsActive.TabIndex = 8;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(254, 260);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 9;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(405, 255);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // textDescription
            // 
            this.textDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textDescription.Location = new System.Drawing.Point(135, 98);
            this.textDescription.Name = "textDescription";
            this.textDescription.Properties.MaxLength = 350;
            this.textDescription.Size = new System.Drawing.Size(387, 104);
            this.textDescription.TabIndex = 7;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(12, 99);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(43, 18);
            this.labelControl2.TabIndex = 6;
            this.labelControl2.Text = "Mô tả:";
            // 
            // ucCategory
            // 
            this.ucCategory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ucCategory.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucCategory.Appearance.Options.UseFont = true;
            this.ucCategory.CategoryID = -1;
            this.ucCategory.CategoryIDList = "";
            this.ucCategory.CategoryName = "";
            this.ucCategory.IsMultiSelect = false;
            this.ucCategory.Location = new System.Drawing.Point(135, 6);
            this.ucCategory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucCategory.Name = "ucCategory";
            this.ucCategory.OldCategoryID = -1;
            this.ucCategory.Size = new System.Drawing.Size(387, 25);
            this.ucCategory.TabIndex = 1;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(12, 9);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(84, 18);
            this.labelControl4.TabIndex = 0;
            this.labelControl4.Text = "Ngành hàng:";
            // 
            // frmSubGroup
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 299);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.ucCategory);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.textDescription);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.textSubGroupName);
            this.Controls.Add(this.textSubGroupCode);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSubGroup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nhóm hàng";
            this.Load += new System.EventHandler(this.frmSubGroup_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSubGroup_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textSubGroupCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSubGroupName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textSubGroupCode;
        private DevExpress.XtraEditors.TextEdit textSubGroupName;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.MemoEdit textDescription;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private SYSCONTROL.CategoryControl ucCategory;
        private DevExpress.XtraEditors.LabelControl labelControl4;
    }
}