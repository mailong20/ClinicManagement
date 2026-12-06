namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmRequests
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
            this.textRequestID = new DevExpress.XtraEditors.TextEdit();
            this.textBankAccount = new DevExpress.XtraEditors.TextEdit();
            this.textAmount = new DevExpress.XtraEditors.TextEdit();
            this.textBankName = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.textReAmount = new DevExpress.XtraEditors.TextEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.labelControl11 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl12 = new DevExpress.XtraEditors.LabelControl();
            this.grpRequestReviewed = new DevExpress.XtraEditors.GroupControl();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            this.dateReviewedDate = new DevExpress.XtraEditors.DateEdit();
            this.dateTransfDate = new DevExpress.XtraEditors.DateEdit();
            this.lkuTransfUser = new DevExpress.XtraEditors.LookUpEdit();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.textReviewedUser = new DevExpress.XtraEditors.TextEdit();
            this.textReviewedNote = new DevExpress.XtraEditors.TextEdit();
            this.labelControl14 = new DevExpress.XtraEditors.LabelControl();
            this.dateRequestDate = new DevExpress.XtraEditors.DateEdit();
            this.labelControl17 = new DevExpress.XtraEditors.LabelControl();
            this.lkuBankID = new DevExpress.XtraEditors.LookUpEdit();
            this.grpRequestInfo = new DevExpress.XtraEditors.GroupControl();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.textRequestUser = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.cboRequestStatus = new ClinicManagement.DUI.SYSCONTROL.RequestStatusControl();
            ((System.ComponentModel.ISupportInitialize)(this.textRequestID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBankAccount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBankName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textReAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpRequestReviewed)).BeginInit();
            this.grpRequestReviewed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateReviewedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateReviewedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTransfDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTransfDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkuTransfUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textReviewedUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textReviewedNote.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateRequestDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateRequestDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkuBankID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpRequestInfo)).BeginInit();
            this.grpRequestInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textRequestUser.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(350, 513);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(5, 26);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(70, 16);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Mã yêu cầu:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(5, 138);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(83, 16);
            this.labelControl3.TabIndex = 6;
            this.labelControl3.Text = "Chủ tài khoản:";
            // 
            // textRequestID
            // 
            this.textRequestID.Location = new System.Drawing.Point(102, 23);
            this.textRequestID.Name = "textRequestID";
            this.textRequestID.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textRequestID.Properties.Appearance.Options.UseFont = true;
            this.textRequestID.Properties.MaxLength = 50;
            this.textRequestID.Properties.ReadOnly = true;
            this.textRequestID.Size = new System.Drawing.Size(350, 22);
            this.textRequestID.TabIndex = 1;
            // 
            // textBankAccount
            // 
            this.textBankAccount.Location = new System.Drawing.Point(102, 135);
            this.textBankAccount.Name = "textBankAccount";
            this.textBankAccount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBankAccount.Properties.Appearance.Options.UseFont = true;
            this.textBankAccount.Properties.MaxLength = 500;
            this.textBankAccount.Size = new System.Drawing.Size(350, 22);
            this.textBankAccount.TabIndex = 7;
            // 
            // textAmount
            // 
            this.textAmount.EditValue = "0";
            this.textAmount.Location = new System.Drawing.Point(102, 191);
            this.textAmount.Name = "textAmount";
            this.textAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textAmount.Properties.Appearance.Options.UseFont = true;
            this.textAmount.Properties.DisplayFormat.FormatString = "N0";
            this.textAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.textAmount.Properties.EditFormat.FormatString = "N0";
            this.textAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.textAmount.Properties.Mask.EditMask = "N0";
            this.textAmount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.textAmount.Properties.MaxLength = 50;
            this.textAmount.Size = new System.Drawing.Size(350, 22);
            this.textAmount.TabIndex = 11;
            // 
            // textBankName
            // 
            this.textBankName.Location = new System.Drawing.Point(102, 163);
            this.textBankName.Name = "textBankName";
            this.textBankName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBankName.Properties.Appearance.Options.UseFont = true;
            this.textBankName.Properties.MaxLength = 500;
            this.textBankName.Size = new System.Drawing.Size(350, 22);
            this.textBankName.TabIndex = 9;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(5, 194);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(45, 16);
            this.labelControl4.TabIndex = 10;
            this.labelControl4.Text = "Số tiền:";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(5, 166);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(66, 16);
            this.labelControl5.TabIndex = 8;
            this.labelControl5.Text = "Ngân hàng:";
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(5, 113);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(45, 16);
            this.labelControl6.TabIndex = 4;
            this.labelControl6.Text = "Số tiền:";
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl8.Appearance.Options.UseFont = true;
            this.labelControl8.Location = new System.Drawing.Point(5, 111);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(76, 16);
            this.labelControl8.TabIndex = 4;
            this.labelControl8.Text = "Số tài khoản:";
            // 
            // textReAmount
            // 
            this.textReAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textReAmount.EditValue = "0";
            this.textReAmount.Location = new System.Drawing.Point(102, 110);
            this.textReAmount.Name = "textReAmount";
            this.textReAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textReAmount.Properties.Appearance.Options.UseFont = true;
            this.textReAmount.Properties.DisplayFormat.FormatString = "N0";
            this.textReAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.textReAmount.Properties.EditFormat.FormatString = "N0";
            this.textReAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.textReAmount.Properties.Mask.EditMask = "N0";
            this.textReAmount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.textReAmount.Properties.MaxLength = 15;
            this.textReAmount.Size = new System.Drawing.Size(350, 22);
            this.textReAmount.TabIndex = 5;
            // 
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(206, 519);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(124, 20);
            this.chkIsCloseForm.TabIndex = 4;
            // 
            // labelControl11
            // 
            this.labelControl11.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl11.Appearance.Options.UseFont = true;
            this.labelControl11.Location = new System.Drawing.Point(4, 171);
            this.labelControl11.Name = "labelControl11";
            this.labelControl11.Size = new System.Drawing.Size(77, 16);
            this.labelControl11.TabIndex = 8;
            this.labelControl11.Text = "Ngày chuyển:";
            // 
            // labelControl12
            // 
            this.labelControl12.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl12.Appearance.Options.UseFont = true;
            this.labelControl12.Location = new System.Drawing.Point(5, 141);
            this.labelControl12.Name = "labelControl12";
            this.labelControl12.Size = new System.Drawing.Size(82, 16);
            this.labelControl12.TabIndex = 6;
            this.labelControl12.Text = "Người chuyển:";
            // 
            // grpRequestReviewed
            // 
            this.grpRequestReviewed.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRequestReviewed.Appearance.Options.UseFont = true;
            this.grpRequestReviewed.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRequestReviewed.AppearanceCaption.Options.UseFont = true;
            this.grpRequestReviewed.Controls.Add(this.labelControl10);
            this.grpRequestReviewed.Controls.Add(this.dateReviewedDate);
            this.grpRequestReviewed.Controls.Add(this.dateTransfDate);
            this.grpRequestReviewed.Controls.Add(this.lkuTransfUser);
            this.grpRequestReviewed.Controls.Add(this.labelControl7);
            this.grpRequestReviewed.Controls.Add(this.textReviewedUser);
            this.grpRequestReviewed.Controls.Add(this.textReviewedNote);
            this.grpRequestReviewed.Controls.Add(this.labelControl14);
            this.grpRequestReviewed.Controls.Add(this.labelControl12);
            this.grpRequestReviewed.Controls.Add(this.labelControl6);
            this.grpRequestReviewed.Controls.Add(this.labelControl11);
            this.grpRequestReviewed.Controls.Add(this.textReAmount);
            this.grpRequestReviewed.Location = new System.Drawing.Point(7, 269);
            this.grpRequestReviewed.Name = "grpRequestReviewed";
            this.grpRequestReviewed.Size = new System.Drawing.Size(462, 202);
            this.grpRequestReviewed.TabIndex = 3;
            this.grpRequestReviewed.Text = "Thông tin duyệt phiếu";
            // 
            // labelControl10
            // 
            this.labelControl10.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl10.Appearance.Options.UseFont = true;
            this.labelControl10.Location = new System.Drawing.Point(5, 57);
            this.labelControl10.Name = "labelControl10";
            this.labelControl10.Size = new System.Drawing.Size(68, 16);
            this.labelControl10.TabIndex = 10;
            this.labelControl10.Text = "Ngày duyệt:";
            // 
            // dateReviewedDate
            // 
            this.dateReviewedDate.EditValue = null;
            this.dateReviewedDate.Location = new System.Drawing.Point(102, 54);
            this.dateReviewedDate.Name = "dateReviewedDate";
            this.dateReviewedDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateReviewedDate.Properties.Appearance.Options.UseFont = true;
            this.dateReviewedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateReviewedDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dateReviewedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateReviewedDate.Properties.EditFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dateReviewedDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateReviewedDate.Properties.ReadOnly = true;
            this.dateReviewedDate.Size = new System.Drawing.Size(350, 22);
            this.dateReviewedDate.TabIndex = 11;
            // 
            // dateTransfDate
            // 
            this.dateTransfDate.EditValue = null;
            this.dateTransfDate.Location = new System.Drawing.Point(102, 168);
            this.dateTransfDate.Name = "dateTransfDate";
            this.dateTransfDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTransfDate.Properties.Appearance.Options.UseFont = true;
            this.dateTransfDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateTransfDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateTransfDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dateTransfDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateTransfDate.Properties.EditFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dateTransfDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateTransfDate.Properties.Mask.EditMask = "dd/MM/yyyy HH:mm";
            this.dateTransfDate.Size = new System.Drawing.Size(350, 22);
            this.dateTransfDate.TabIndex = 9;
            // 
            // lkuTransfUser
            // 
            this.lkuTransfUser.Location = new System.Drawing.Point(102, 139);
            this.lkuTransfUser.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lkuTransfUser.Name = "lkuTransfUser";
            this.lkuTransfUser.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lkuTransfUser.Properties.Appearance.Options.UseFont = true;
            this.lkuTransfUser.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lkuTransfUser.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lkuTransfUser.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkuTransfUser.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("USERID", "User ID", 100, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("USERNAME", "User Name", 100, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("FULLNAME", "Full Name", 200, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lkuTransfUser.Properties.NullText = "-- Chọn nhân viên --";
            this.lkuTransfUser.Size = new System.Drawing.Size(350, 22);
            this.lkuTransfUser.TabIndex = 7;
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(5, 29);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(73, 16);
            this.labelControl7.TabIndex = 0;
            this.labelControl7.Text = "Người duyệt:";
            // 
            // textReviewedUser
            // 
            this.textReviewedUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textReviewedUser.Location = new System.Drawing.Point(102, 26);
            this.textReviewedUser.Name = "textReviewedUser";
            this.textReviewedUser.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textReviewedUser.Properties.Appearance.Options.UseFont = true;
            this.textReviewedUser.Properties.MaxLength = 500;
            this.textReviewedUser.Properties.ReadOnly = true;
            this.textReviewedUser.Size = new System.Drawing.Size(350, 22);
            this.textReviewedUser.TabIndex = 1;
            // 
            // textReviewedNote
            // 
            this.textReviewedNote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textReviewedNote.Location = new System.Drawing.Point(102, 82);
            this.textReviewedNote.Name = "textReviewedNote";
            this.textReviewedNote.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textReviewedNote.Properties.Appearance.Options.UseFont = true;
            this.textReviewedNote.Properties.MaxLength = 500;
            this.textReviewedNote.Size = new System.Drawing.Size(350, 22);
            this.textReviewedNote.TabIndex = 3;
            // 
            // labelControl14
            // 
            this.labelControl14.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl14.Appearance.Options.UseFont = true;
            this.labelControl14.Location = new System.Drawing.Point(5, 85);
            this.labelControl14.Name = "labelControl14";
            this.labelControl14.Size = new System.Drawing.Size(82, 16);
            this.labelControl14.TabIndex = 2;
            this.labelControl14.Text = "Ghi chú duyệt:";
            // 
            // dateRequestDate
            // 
            this.dateRequestDate.EditValue = null;
            this.dateRequestDate.Location = new System.Drawing.Point(102, 79);
            this.dateRequestDate.Name = "dateRequestDate";
            this.dateRequestDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateRequestDate.Properties.Appearance.Options.UseFont = true;
            this.dateRequestDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateRequestDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dateRequestDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateRequestDate.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dateRequestDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateRequestDate.Properties.ReadOnly = true;
            this.dateRequestDate.Size = new System.Drawing.Size(350, 22);
            this.dateRequestDate.TabIndex = 3;
            // 
            // labelControl17
            // 
            this.labelControl17.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl17.Appearance.Options.UseFont = true;
            this.labelControl17.Location = new System.Drawing.Point(5, 82);
            this.labelControl17.Name = "labelControl17";
            this.labelControl17.Size = new System.Drawing.Size(81, 16);
            this.labelControl17.TabIndex = 2;
            this.labelControl17.Text = "Ngày yêu cầu:";
            // 
            // lkuBankID
            // 
            this.lkuBankID.Location = new System.Drawing.Point(102, 107);
            this.lkuBankID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lkuBankID.Name = "lkuBankID";
            this.lkuBankID.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lkuBankID.Properties.Appearance.Options.UseFont = true;
            this.lkuBankID.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lkuBankID.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lkuBankID.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkuBankID.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BANKACCOUNT", "Số tài khoản", 140, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BANKNAME", "Ngân hàng", 200, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BANKACCOUNTNAME", "Tên chủ tài khoản", 150, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BANKID", "Bank ID", 20, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lkuBankID.Properties.NullText = "-- Chọn số tài khoản --";
            this.lkuBankID.Size = new System.Drawing.Size(350, 22);
            this.lkuBankID.TabIndex = 5;
            this.lkuBankID.EditValueChanged += new System.EventHandler(this.LkuBankID_EditValueChanged);
            // 
            // grpRequestInfo
            // 
            this.grpRequestInfo.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRequestInfo.Appearance.Options.UseFont = true;
            this.grpRequestInfo.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRequestInfo.AppearanceCaption.Options.UseFont = true;
            this.grpRequestInfo.Controls.Add(this.labelControl9);
            this.grpRequestInfo.Controls.Add(this.textRequestUser);
            this.grpRequestInfo.Controls.Add(this.labelControl1);
            this.grpRequestInfo.Controls.Add(this.lkuBankID);
            this.grpRequestInfo.Controls.Add(this.labelControl3);
            this.grpRequestInfo.Controls.Add(this.labelControl17);
            this.grpRequestInfo.Controls.Add(this.labelControl4);
            this.grpRequestInfo.Controls.Add(this.dateRequestDate);
            this.grpRequestInfo.Controls.Add(this.labelControl5);
            this.grpRequestInfo.Controls.Add(this.textRequestID);
            this.grpRequestInfo.Controls.Add(this.labelControl8);
            this.grpRequestInfo.Controls.Add(this.textBankName);
            this.grpRequestInfo.Controls.Add(this.textBankAccount);
            this.grpRequestInfo.Controls.Add(this.textAmount);
            this.grpRequestInfo.Location = new System.Drawing.Point(7, 7);
            this.grpRequestInfo.Name = "grpRequestInfo";
            this.grpRequestInfo.Size = new System.Drawing.Size(462, 226);
            this.grpRequestInfo.TabIndex = 0;
            this.grpRequestInfo.Text = "Thông tin yêu cầu";
            // 
            // labelControl9
            // 
            this.labelControl9.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Appearance.Options.UseFont = true;
            this.labelControl9.Location = new System.Drawing.Point(5, 54);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(86, 16);
            this.labelControl9.TabIndex = 11;
            this.labelControl9.Text = "Người yêu cầu:";
            // 
            // textRequestUser
            // 
            this.textRequestUser.Location = new System.Drawing.Point(102, 51);
            this.textRequestUser.Name = "textRequestUser";
            this.textRequestUser.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textRequestUser.Properties.Appearance.Options.UseFont = true;
            this.textRequestUser.Properties.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.textRequestUser.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.textRequestUser.Properties.MaxLength = 50;
            this.textRequestUser.Properties.ReadOnly = true;
            this.textRequestUser.Size = new System.Drawing.Size(350, 22);
            this.textRequestUser.TabIndex = 12;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(12, 243);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(64, 16);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "Trạng thái:";
            // 
            // cboRequestStatus
            // 
            this.cboRequestStatus.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRequestStatus.Appearance.Options.UseFont = true;
            this.cboRequestStatus.IsLoad = false;
            this.cboRequestStatus.Location = new System.Drawing.Point(109, 240);
            this.cboRequestStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboRequestStatus.Name = "cboRequestStatus";
            this.cboRequestStatus.Size = new System.Drawing.Size(350, 22);
            this.cboRequestStatus.StatusID = "";
            this.cboRequestStatus.StatusName = "";
            this.cboRequestStatus.TabIndex = 2;
            // 
            // frmRequests
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(479, 557);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.cboRequestStatus);
            this.Controls.Add(this.grpRequestInfo);
            this.Controls.Add(this.grpRequestReviewed);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRequests";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Xin chi phí";
            this.Load += new System.EventHandler(this.frmRequests_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmRequests_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.textRequestID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBankAccount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBankName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textReAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpRequestReviewed)).EndInit();
            this.grpRequestReviewed.ResumeLayout(false);
            this.grpRequestReviewed.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateReviewedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateReviewedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTransfDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTransfDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkuTransfUser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textReviewedUser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textReviewedNote.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateRequestDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateRequestDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkuBankID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpRequestInfo)).EndInit();
            this.grpRequestInfo.ResumeLayout(false);
            this.grpRequestInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textRequestUser.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textRequestID;
        private DevExpress.XtraEditors.TextEdit textBankAccount;
        private DevExpress.XtraEditors.TextEdit textAmount;
        private DevExpress.XtraEditors.TextEdit textBankName;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.TextEdit textReAmount;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.LabelControl labelControl11;
        private DevExpress.XtraEditors.LabelControl labelControl12;
        private DevExpress.XtraEditors.GroupControl grpRequestReviewed;
        private DevExpress.XtraEditors.TextEdit textReviewedNote;
        private DevExpress.XtraEditors.LabelControl labelControl14;
        private DevExpress.XtraEditors.DateEdit dateRequestDate;
        private DevExpress.XtraEditors.LabelControl labelControl17;
        private DevExpress.XtraEditors.LookUpEdit lkuBankID;
        private DevExpress.XtraEditors.GroupControl grpRequestInfo;
        private SYSCONTROL.RequestStatusControl cboRequestStatus;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.TextEdit textReviewedUser;
        private DevExpress.XtraEditors.LookUpEdit lkuTransfUser;
        private DevExpress.XtraEditors.DateEdit dateTransfDate;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.TextEdit textRequestUser;
        private DevExpress.XtraEditors.LabelControl labelControl10;
        private DevExpress.XtraEditors.DateEdit dateReviewedDate;
    }
}