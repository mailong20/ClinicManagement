namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmUser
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
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.textUserName = new DevExpress.XtraEditors.TextEdit();
            this.textPassword = new DevExpress.XtraEditors.TextEdit();
            this.textFullName = new DevExpress.XtraEditors.TextEdit();
            this.textPhoneNumber = new DevExpress.XtraEditors.TextEdit();
            this.textAddress = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.textCMND = new DevExpress.XtraEditors.TextEdit();
            this.textEmail = new DevExpress.XtraEditors.TextEdit();
            this.chkIsAdmin = new DevExpress.XtraEditors.CheckEdit();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.lkuOffice = new DevExpress.XtraEditors.LookUpEdit();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.groupStore = new DevExpress.XtraEditors.GroupControl();
            this.checkListStore = new DevExpress.XtraEditors.CheckedListBoxControl();
            this.departmentControl1 = new ClinicManagement.DUI.SYSCONTROL.DepartmentControl();
            this.ucStoreDefault = new ClinicManagement.DUI.SYSCONTROL.StoreControl();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.textUserName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textFullName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textPhoneNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAddress.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCMND.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEmail.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsAdmin.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkuOffice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupStore)).BeginInit();
            this.groupStore.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkListStore)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(739, 322);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 24;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 12);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(69, 18);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Tài khoản:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(12, 40);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(66, 18);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Mật khẩu:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 68);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(49, 18);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Họ tên:";
            // 
            // textUserName
            // 
            this.textUserName.Location = new System.Drawing.Point(109, 9);
            this.textUserName.Name = "textUserName";
            this.textUserName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textUserName.Properties.Appearance.Options.UseFont = true;
            this.textUserName.Properties.MaxLength = 50;
            this.textUserName.Size = new System.Drawing.Size(363, 24);
            this.textUserName.TabIndex = 1;
            this.textUserName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textUserName_KeyPress);
            // 
            // textPassword
            // 
            this.textPassword.Location = new System.Drawing.Point(109, 37);
            this.textPassword.Name = "textPassword";
            this.textPassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textPassword.Properties.Appearance.Options.UseFont = true;
            this.textPassword.Properties.MaxLength = 20;
            this.textPassword.Properties.UseSystemPasswordChar = true;
            this.textPassword.Size = new System.Drawing.Size(363, 24);
            this.textPassword.TabIndex = 3;
            this.textPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textPassword_KeyPress);
            // 
            // textFullName
            // 
            this.textFullName.Location = new System.Drawing.Point(109, 65);
            this.textFullName.Name = "textFullName";
            this.textFullName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textFullName.Properties.Appearance.Options.UseFont = true;
            this.textFullName.Properties.MaxLength = 150;
            this.textFullName.Size = new System.Drawing.Size(363, 24);
            this.textFullName.TabIndex = 5;
            // 
            // textPhoneNumber
            // 
            this.textPhoneNumber.Location = new System.Drawing.Point(109, 93);
            this.textPhoneNumber.Name = "textPhoneNumber";
            this.textPhoneNumber.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textPhoneNumber.Properties.Appearance.Options.UseFont = true;
            this.textPhoneNumber.Properties.MaxLength = 50;
            this.textPhoneNumber.Size = new System.Drawing.Size(363, 24);
            this.textPhoneNumber.TabIndex = 7;
            this.textPhoneNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textPhoneNumber_KeyPress);
            // 
            // textAddress
            // 
            this.textAddress.Location = new System.Drawing.Point(109, 121);
            this.textAddress.Name = "textAddress";
            this.textAddress.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textAddress.Properties.Appearance.Options.UseFont = true;
            this.textAddress.Properties.MaxLength = 500;
            this.textAddress.Size = new System.Drawing.Size(363, 24);
            this.textAddress.TabIndex = 9;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(12, 96);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(89, 18);
            this.labelControl4.TabIndex = 6;
            this.labelControl4.Text = "Số điện thoại:";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(12, 124);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(47, 18);
            this.labelControl5.TabIndex = 8;
            this.labelControl5.Text = "Địa chỉ:";
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(12, 152);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(46, 18);
            this.labelControl6.TabIndex = 10;
            this.labelControl6.Text = "CMND:";
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(12, 180);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(38, 18);
            this.labelControl7.TabIndex = 12;
            this.labelControl7.Text = "Email:";
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl8.Appearance.Options.UseFont = true;
            this.labelControl8.Location = new System.Drawing.Point(12, 209);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(59, 18);
            this.labelControl8.TabIndex = 14;
            this.labelControl8.Text = "Bộ phận:";
            // 
            // textCMND
            // 
            this.textCMND.Location = new System.Drawing.Point(109, 149);
            this.textCMND.Name = "textCMND";
            this.textCMND.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCMND.Properties.Appearance.Options.UseFont = true;
            this.textCMND.Properties.MaxLength = 20;
            this.textCMND.Size = new System.Drawing.Size(363, 24);
            this.textCMND.TabIndex = 11;
            this.textCMND.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textCMND_KeyPress);
            // 
            // textEmail
            // 
            this.textEmail.Location = new System.Drawing.Point(109, 177);
            this.textEmail.Name = "textEmail";
            this.textEmail.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEmail.Properties.Appearance.Options.UseFont = true;
            this.textEmail.Properties.MaxLength = 150;
            this.textEmail.Size = new System.Drawing.Size(363, 24);
            this.textEmail.TabIndex = 13;
            this.textEmail.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textEmail_KeyPress);
            // 
            // chkIsAdmin
            // 
            this.chkIsAdmin.Location = new System.Drawing.Point(109, 290);
            this.chkIsAdmin.Name = "chkIsAdmin";
            this.chkIsAdmin.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsAdmin.Properties.Appearance.Options.UseFont = true;
            this.chkIsAdmin.Properties.Caption = "Administrator";
            this.chkIsAdmin.Size = new System.Drawing.Size(124, 22);
            this.chkIsAdmin.TabIndex = 20;
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(109, 316);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.Properties.Appearance.Options.UseFont = true;
            this.chkIsActive.Properties.Caption = "Kích hoạt";
            this.chkIsActive.Size = new System.Drawing.Size(124, 22);
            this.chkIsActive.TabIndex = 21;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(588, 327);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 23;
            // 
            // lkuOffice
            // 
            this.lkuOffice.Location = new System.Drawing.Point(109, 206);
            this.lkuOffice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lkuOffice.Name = "lkuOffice";
            this.lkuOffice.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lkuOffice.Properties.Appearance.Options.UseFont = true;
            this.lkuOffice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkuOffice.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("OFFICENAME", "Tên bộ phận", 360, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lkuOffice.Properties.NullText = "-- Chọn bộ phận --";
            this.lkuOffice.Size = new System.Drawing.Size(362, 24);
            this.lkuOffice.TabIndex = 15;
            // 
            // labelControl9
            // 
            this.labelControl9.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Appearance.Options.UseFont = true;
            this.labelControl9.Location = new System.Drawing.Point(12, 236);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(74, 18);
            this.labelControl9.TabIndex = 16;
            this.labelControl9.Text = "Phòng ban:";
            // 
            // groupStore
            // 
            this.groupStore.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupStore.Appearance.Options.UseFont = true;
            this.groupStore.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupStore.AppearanceCaption.Options.UseFont = true;
            this.groupStore.Controls.Add(this.checkListStore);
            this.groupStore.Location = new System.Drawing.Point(490, 9);
            this.groupStore.Name = "groupStore";
            this.groupStore.Size = new System.Drawing.Size(363, 299);
            this.groupStore.TabIndex = 22;
            this.groupStore.Text = "Phân quyền trên chi nhánh";
            // 
            // checkListStore
            // 
            this.checkListStore.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkListStore.Appearance.Options.UseFont = true;
            this.checkListStore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkListStore.ItemHeight = 28;
            this.checkListStore.Location = new System.Drawing.Point(2, 25);
            this.checkListStore.Name = "checkListStore";
            this.checkListStore.Size = new System.Drawing.Size(359, 272);
            this.checkListStore.TabIndex = 0;
            // 
            // departmentControl1
            // 
            this.departmentControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.departmentControl1.Appearance.Options.UseFont = true;
            this.departmentControl1.DepartmentID = -1;
            this.departmentControl1.DepartmentName = "";
            this.departmentControl1.IsLoad = false;
            this.departmentControl1.Location = new System.Drawing.Point(109, 233);
            this.departmentControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.departmentControl1.Name = "departmentControl1";
            this.departmentControl1.Size = new System.Drawing.Size(362, 25);
            this.departmentControl1.TabIndex = 17;
            // 
            // ucStoreDefault
            // 
            this.ucStoreDefault.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucStoreDefault.Appearance.Options.UseFont = true;
            this.ucStoreDefault.IsMultiSelect = false;
            this.ucStoreDefault.Location = new System.Drawing.Point(109, 262);
            this.ucStoreDefault.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucStoreDefault.Name = "ucStoreDefault";
            this.ucStoreDefault.objStore = null;
            this.ucStoreDefault.OldStoreID = -1;
            this.ucStoreDefault.Size = new System.Drawing.Size(363, 25);
            this.ucStoreDefault.StoreID = -1;
            this.ucStoreDefault.StoreIDList = null;
            this.ucStoreDefault.StoreName = null;
            this.ucStoreDefault.TabIndex = 19;
            // 
            // labelControl10
            // 
            this.labelControl10.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl10.Appearance.Options.UseFont = true;
            this.labelControl10.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.labelControl10.Location = new System.Drawing.Point(12, 262);
            this.labelControl10.Name = "labelControl10";
            this.labelControl10.Size = new System.Drawing.Size(91, 36);
            this.labelControl10.TabIndex = 18;
            this.labelControl10.Text = "Chi nhánh\r\nmặc định";
            // 
            // frmUser
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(868, 366);
            this.Controls.Add(this.labelControl10);
            this.Controls.Add(this.ucStoreDefault);
            this.Controls.Add(this.groupStore);
            this.Controls.Add(this.labelControl9);
            this.Controls.Add(this.departmentControl1);
            this.Controls.Add(this.lkuOffice);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.chkIsAdmin);
            this.Controls.Add(this.textAddress);
            this.Controls.Add(this.textEmail);
            this.Controls.Add(this.textPhoneNumber);
            this.Controls.Add(this.textCMND);
            this.Controls.Add(this.textFullName);
            this.Controls.Add(this.textPassword);
            this.Controls.Add(this.labelControl8);
            this.Controls.Add(this.textUserName);
            this.Controls.Add(this.labelControl7);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nhân viên";
            this.Load += new System.EventHandler(this.frmUser_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmUser_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textUserName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textFullName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textPhoneNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAddress.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCMND.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEmail.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsAdmin.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkuOffice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupStore)).EndInit();
            this.groupStore.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.checkListStore)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textUserName;
        private DevExpress.XtraEditors.TextEdit textPassword;
        private DevExpress.XtraEditors.TextEdit textFullName;
        private DevExpress.XtraEditors.TextEdit textPhoneNumber;
        private DevExpress.XtraEditors.TextEdit textAddress;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.TextEdit textCMND;
        private DevExpress.XtraEditors.TextEdit textEmail;
        private DevExpress.XtraEditors.CheckEdit chkIsAdmin;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.LookUpEdit lkuOffice;
        private SYSCONTROL.DepartmentControl departmentControl1;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.GroupControl groupStore;
        private DevExpress.XtraEditors.CheckedListBoxControl checkListStore;
        private SYSCONTROL.StoreControl ucStoreDefault;
        private DevExpress.XtraEditors.LabelControl labelControl10;
    }
}