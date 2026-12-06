using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
namespace ClinicManagement.DUI.CL.Appointments
{
 partial class frmAppointmentEdit
 {
  private void InitializeComponent()
  {
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDateSummary = new System.Windows.Forms.Label();
            this.cboStatus = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnClose = new ClinicManagement.DUI.CL.Appointments.RoundedButton();
            this.lbldtDate = new System.Windows.Forms.Label();
            this.dtDate = new DevExpress.XtraEditors.DateEdit();
            this.lbltmStart = new System.Windows.Forms.Label();
            this.tmStart = new DevExpress.XtraEditors.TimeEdit();
            this.lbltmEnd = new System.Windows.Forms.Label();
            this.tmEnd = new DevExpress.XtraEditors.TimeEdit();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.bodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lueCustomer = new DevExpress.XtraEditors.LookUpEdit();
            this.lblPatients = new System.Windows.Forms.Label();
            this.flpPatients = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPatient = new ClinicManagement.DUI.CL.Appointments.RoundedButton();
            this.lblServices = new System.Windows.Forms.Label();
            this.flpServices = new System.Windows.Forms.FlowLayoutPanel();
            this.btnService = new ClinicManagement.DUI.CL.Appointments.RoundedButton();
            this.pnlNote = new System.Windows.Forms.Panel();
            this.memoNote = new DevExpress.XtraEditors.MemoEdit();
            this.lblNote = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.btnStart = new ClinicManagement.DUI.CL.Appointments.RoundedButton();
            this.btnSave = new ClinicManagement.DUI.CL.Appointments.RoundedButton();
            this.root.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboStatus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tmStart.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tmEnd.Properties)).BeginInit();
            this.pnlBody.SuspendLayout();
            this.bodyLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lueCustomer.Properties)).BeginInit();
            this.pnlNote.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoNote.Properties)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // root
            // 
            this.root.BackColor = System.Drawing.Color.White;
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Controls.Add(this.pnlHeader, 0, 0);
            this.root.Controls.Add(this.pnlBody, 0, 1);
            this.root.Controls.Add(this.pnlNote, 0, 2);
            this.root.Controls.Add(this.pnlFooter, 0, 3);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(0, 0);
            this.root.Name = "root";
            this.root.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.root.RowCount = 4;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.root.Size = new System.Drawing.Size(650, 800);
            this.root.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblDateSummary);
            this.pnlHeader.Controls.Add(this.cboStatus);
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lbldtDate);
            this.pnlHeader.Controls.Add(this.dtDate);
            this.pnlHeader.Controls.Add(this.lbltmStart);
            this.pnlHeader.Controls.Add(this.tmStart);
            this.pnlHeader.Controls.Add(this.lbltmEnd);
            this.pnlHeader.Controls.Add(this.tmEnd);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(24, 16);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(602, 116);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(71, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Lịch khám";
            // 
            // lblDateSummary
            // 
            this.lblDateSummary.AutoSize = true;
            this.lblDateSummary.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDateSummary.Location = new System.Drawing.Point(0, 23);
            this.lblDateSummary.Name = "lblDateSummary";
            this.lblDateSummary.Size = new System.Drawing.Size(147, 25);
            this.lblDateSummary.TabIndex = 1;
            this.lblDateSummary.Text = "Thêm lịch khám";
            // 
            // cboStatus
            // 
            this.cboStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboStatus.Location = new System.Drawing.Point(410, 12);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Properties.AutoHeight = false;
            this.cboStatus.Properties.Items.AddRange(new object[] {
            "Chờ xác nhận",
            "Chưa tới",
            "Đang chờ",
            "Đang khám",
            "Đã xong"});
            this.cboStatus.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboStatus.Size = new System.Drawing.Size(140, 34);
            this.cboStatus.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FillColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btnClose.Location = new System.Drawing.Point(562, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Radius = 17;
            this.btnClose.Size = new System.Drawing.Size(34, 34);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "×";
            this.btnClose.UseVisualStyleBackColor = false;
            // this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // 
            // lbldtDate
            // 
            this.lbldtDate.AutoSize = true;
            this.lbldtDate.Location = new System.Drawing.Point(0, 55);
            this.lbldtDate.Name = "lbldtDate";
            this.lbldtDate.Size = new System.Drawing.Size(79, 19);
            this.lbldtDate.TabIndex = 4;
            this.lbldtDate.Text = "Ngày khám";
            // 
            // dtDate
            // 
            this.dtDate.EditValue = new System.DateTime(2026, 12, 6, 0, 0, 0, 0);
            this.dtDate.Location = new System.Drawing.Point(0, 76);
            this.dtDate.Name = "dtDate";
            this.dtDate.Properties.AutoHeight = false;
            this.dtDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dtDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtDate.Size = new System.Drawing.Size(190, 32);
            this.dtDate.TabIndex = 5;
            // 
            // lbltmStart
            // 
            this.lbltmStart.AutoSize = true;
            this.lbltmStart.Location = new System.Drawing.Point(204, 55);
            this.lbltmStart.Name = "lbltmStart";
            this.lbltmStart.Size = new System.Drawing.Size(56, 19);
            this.lbltmStart.TabIndex = 6;
            this.lbltmStart.Text = "Bắt đầu";
            // 
            // tmStart
            // 
            this.tmStart.EditValue = new System.DateTime(2026, 12, 6, 0, 0, 0, 0);
            this.tmStart.Location = new System.Drawing.Point(204, 76);
            this.tmStart.Name = "tmStart";
            this.tmStart.Properties.AutoHeight = false;
            this.tmStart.Properties.Mask.EditMask = "HH:mm";
            this.tmStart.Size = new System.Drawing.Size(120, 32);
            this.tmStart.TabIndex = 7;
            // 
            // lbltmEnd
            // 
            this.lbltmEnd.AutoSize = true;
            this.lbltmEnd.Location = new System.Drawing.Point(338, 55);
            this.lbltmEnd.Name = "lbltmEnd";
            this.lbltmEnd.Size = new System.Drawing.Size(60, 19);
            this.lbltmEnd.TabIndex = 8;
            this.lbltmEnd.Text = "Kết thúc";
            // 
            // tmEnd
            // 
            this.tmEnd.EditValue = new System.DateTime(2026, 12, 6, 0, 0, 0, 0);
            this.tmEnd.Location = new System.Drawing.Point(338, 76);
            this.tmEnd.Name = "tmEnd";
            this.tmEnd.Properties.AutoHeight = false;
            this.tmEnd.Properties.Mask.EditMask = "HH:mm";
            this.tmEnd.Size = new System.Drawing.Size(120, 32);
            this.tmEnd.TabIndex = 9;
            // 
            // pnlBody
            // 
            this.pnlBody.AutoScroll = true;
            this.pnlBody.Controls.Add(this.bodyLayout);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(24, 132);
            this.pnlBody.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(602, 504);
            this.pnlBody.TabIndex = 1;
            // 
            // bodyLayout
            // 
            this.bodyLayout.AutoSize = true;
            this.bodyLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.bodyLayout.ColumnCount = 1;
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bodyLayout.Controls.Add(this.lueCustomer, 0, 0);
            this.bodyLayout.Controls.Add(this.lblPatients, 0, 1);
            this.bodyLayout.Controls.Add(this.flpPatients, 0, 2);
            this.bodyLayout.Controls.Add(this.btnPatient, 0, 3);
            this.bodyLayout.Controls.Add(this.lblServices, 0, 4);
            this.bodyLayout.Controls.Add(this.flpServices, 0, 5);
            this.bodyLayout.Controls.Add(this.btnService, 0, 6);
            this.bodyLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.bodyLayout.Location = new System.Drawing.Point(0, 0);
            this.bodyLayout.Margin = new System.Windows.Forms.Padding(0);
            this.bodyLayout.Name = "bodyLayout";
            this.bodyLayout.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.bodyLayout.RowCount = 7;
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.Size = new System.Drawing.Size(602, 222);
            this.bodyLayout.TabIndex = 0;
            // 
            // lueCustomer
            // 
            this.lueCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lueCustomer.Location = new System.Drawing.Point(0, 8);
            this.lueCustomer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lueCustomer.Name = "lueCustomer";
            this.lueCustomer.Properties.AutoHeight = false;
            this.lueCustomer.Properties.NullText = "Chọn khách hàng";
            this.lueCustomer.Size = new System.Drawing.Size(602, 40);
            this.lueCustomer.TabIndex = 0;
            // 
            // lblPatients
            // 
            this.lblPatients.AutoSize = true;
            this.lblPatients.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPatients.Location = new System.Drawing.Point(0, 64);
            this.lblPatients.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.lblPatients.Name = "lblPatients";
            this.lblPatients.Size = new System.Drawing.Size(149, 19);
            this.lblPatients.TabIndex = 1;
            this.lblPatients.Text = "Danh sách bệnh nhân";
            // 
            // flpPatients
            // 
            this.flpPatients.AutoSize = true;
            this.flpPatients.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpPatients.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpPatients.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpPatients.Location = new System.Drawing.Point(0, 89);
            this.flpPatients.Margin = new System.Windows.Forms.Padding(0);
            this.flpPatients.Name = "flpPatients";
            this.flpPatients.Size = new System.Drawing.Size(602, 0);
            this.flpPatients.TabIndex = 2;
            this.flpPatients.WrapContents = false;
            // 
            // btnPatient
            // 
            this.btnPatient.BackColor = System.Drawing.Color.White;
            this.btnPatient.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btnPatient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPatient.FillColor = System.Drawing.Color.White;
            this.btnPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btnPatient.Location = new System.Drawing.Point(0, 93);
            this.btnPatient.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.btnPatient.Name = "btnPatient";
            this.btnPatient.Radius = 12;
            this.btnPatient.Size = new System.Drawing.Size(170, 36);
            this.btnPatient.TabIndex = 3;
            this.btnPatient.Text = "+ Thêm bệnh nhân";
            this.btnPatient.UseVisualStyleBackColor = false;
            // 
            // lblServices
            // 
            this.lblServices.AutoSize = true;
            this.lblServices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblServices.Location = new System.Drawing.Point(0, 141);
            this.lblServices.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.lblServices.Name = "lblServices";
            this.lblServices.Size = new System.Drawing.Size(99, 19);
            this.lblServices.TabIndex = 4;
            this.lblServices.Text = "Dịch vụ khám";
            // 
            // flpServices
            // 
            this.flpServices.AutoSize = true;
            this.flpServices.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpServices.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpServices.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpServices.Location = new System.Drawing.Point(0, 166);
            this.flpServices.Margin = new System.Windows.Forms.Padding(0);
            this.flpServices.Name = "flpServices";
            this.flpServices.Size = new System.Drawing.Size(602, 0);
            this.flpServices.TabIndex = 5;
            this.flpServices.WrapContents = false;
            // 
            // btnService
            // 
            this.btnService.BackColor = System.Drawing.Color.White;
            this.btnService.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btnService.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnService.FillColor = System.Drawing.Color.White;
            this.btnService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnService.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btnService.Location = new System.Drawing.Point(0, 170);
            this.btnService.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.btnService.Name = "btnService";
            this.btnService.Radius = 12;
            this.btnService.Size = new System.Drawing.Size(225, 36);
            this.btnService.TabIndex = 6;
            this.btnService.Text = "+ Thêm dịch vụ, sản phẩm";
            this.btnService.UseVisualStyleBackColor = false;
            // 
            // pnlNote
            // 
            this.pnlNote.Controls.Add(this.memoNote);
            this.pnlNote.Controls.Add(this.lblNote);
            this.pnlNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNote.Location = new System.Drawing.Point(24, 636);
            this.pnlNote.Margin = new System.Windows.Forms.Padding(0);
            this.pnlNote.Name = "pnlNote";
            this.pnlNote.Size = new System.Drawing.Size(602, 92);
            this.pnlNote.TabIndex = 2;
            // 
            // memoNote
            // 
            this.memoNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoNote.Location = new System.Drawing.Point(0, 26);
            this.memoNote.Name = "memoNote";
            this.memoNote.Properties.NullValuePrompt = "Nhập ghi chú...";
            this.memoNote.Size = new System.Drawing.Size(602, 66);
            this.memoNote.TabIndex = 0;
            // 
            // lblNote
            // 
            this.lblNote.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblNote.Location = new System.Drawing.Point(0, 0);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(602, 26);
            this.lblNote.TabIndex = 1;
            this.lblNote.Text = "Ghi chú lịch khám";
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.footerLayout);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(24, 728);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnlFooter.Size = new System.Drawing.Size(602, 56);
            this.pnlFooter.TabIndex = 3;
            // 
            // footerLayout
            // 
            this.footerLayout.ColumnCount = 2;
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.footerLayout.Controls.Add(this.btnStart, 0, 0);
            this.footerLayout.Controls.Add(this.btnSave, 1, 0);
            this.footerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerLayout.Location = new System.Drawing.Point(0, 10);
            this.footerLayout.Name = "footerLayout";
            this.footerLayout.RowCount = 1;
            this.footerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.footerLayout.Size = new System.Drawing.Size(602, 46);
            this.footerLayout.TabIndex = 0;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.White;
            this.btnStart.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStart.FillColor = System.Drawing.Color.White;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btnStart.Location = new System.Drawing.Point(0, 0);
            this.btnStart.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnStart.Name = "btnStart";
            this.btnStart.Radius = 12;
            this.btnStart.Size = new System.Drawing.Size(295, 46);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Bắt đầu khám";
            this.btnStart.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(307, 0);
            this.btnSave.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Radius = 12;
            this.btnSave.Size = new System.Drawing.Size(295, 46);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Lưu lịch khám";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // frmAppointmentEdit
            // 
            this.Appearance.Options.UseFont = true;
            this.ClientSize = new System.Drawing.Size(650, 800);
            this.Controls.Add(this.root);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(580, 650);
            this.Name = "frmAppointmentEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lịch khám";
            this.root.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboStatus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tmStart.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tmEnd.Properties)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.bodyLayout.ResumeLayout(false);
            this.bodyLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lueCustomer.Properties)).EndInit();
            this.pnlNote.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoNote.Properties)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.footerLayout.ResumeLayout(false);
            this.ResumeLayout(false);

  }
  private TableLayoutPanel root;
  private Panel pnlHeader;
  private Label lblTitle;
  private Label lblDateSummary;
  private ComboBoxEdit cboStatus;
  private RoundedButton btnClose;
  private Label lbldtDate;
  private DateEdit dtDate;
  private Label lbltmStart;
  private TimeEdit tmStart;
  private Label lbltmEnd;
  private TimeEdit tmEnd;
  private Panel pnlBody;
  private TableLayoutPanel bodyLayout;
  private LookUpEdit lueCustomer;
  private Label lblPatients;
  private FlowLayoutPanel flpPatients;
  private RoundedButton btnPatient;
  private Label lblServices;
  private FlowLayoutPanel flpServices;
  private RoundedButton btnService;
  private Panel pnlNote;
  private MemoEdit memoNote;
  private Label lblNote;
  private Panel pnlFooter;
  private TableLayoutPanel footerLayout;
  private RoundedButton btnStart;
  private RoundedButton btnSave;

 }

}
