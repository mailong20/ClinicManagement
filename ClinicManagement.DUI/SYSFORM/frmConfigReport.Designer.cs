namespace ClinicManagement.DUI.SYSFORM
{
    partial class frmConfigReport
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
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.comboZoomReport = new DevExpress.XtraEditors.ComboBoxEdit();
            this.ucReportPurchaseOrder = new ClinicManagement.DUI.SYSCONTROL.ReportControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.ucQuote = new ClinicManagement.DUI.SYSCONTROL.ReportControl();
            this.ucOutputVoucher = new ClinicManagement.DUI.SYSCONTROL.ReportControl();
            this.ucInvoice = new ClinicManagement.DUI.SYSCONTROL.ReportControl();
            this.ucInputVoucher = new ClinicManagement.DUI.SYSCONTROL.ReportControl();
            this.ucVoucher = new ClinicManagement.DUI.SYSCONTROL.ReportControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl19 = new DevExpress.XtraEditors.LabelControl();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comboZoomReport.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // groupControl2
            // 
            this.groupControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupControl2.Appearance.Options.UseFont = true;
            this.groupControl2.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupControl2.AppearanceCaption.Options.UseFont = true;
            this.groupControl2.Controls.Add(this.labelControl4);
            this.groupControl2.Controls.Add(this.comboZoomReport);
            this.groupControl2.Controls.Add(this.ucReportPurchaseOrder);
            this.groupControl2.Controls.Add(this.labelControl3);
            this.groupControl2.Controls.Add(this.ucQuote);
            this.groupControl2.Controls.Add(this.ucOutputVoucher);
            this.groupControl2.Controls.Add(this.ucInvoice);
            this.groupControl2.Controls.Add(this.ucInputVoucher);
            this.groupControl2.Controls.Add(this.ucVoucher);
            this.groupControl2.Controls.Add(this.labelControl1);
            this.groupControl2.Controls.Add(this.labelControl2);
            this.groupControl2.Controls.Add(this.labelControl9);
            this.groupControl2.Controls.Add(this.labelControl10);
            this.groupControl2.Controls.Add(this.labelControl19);
            this.groupControl2.Location = new System.Drawing.Point(12, 12);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(549, 270);
            this.groupControl2.TabIndex = 0;
            this.groupControl2.Text = "Biểu mẫu, in ấn";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(17, 229);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(86, 18);
            this.labelControl4.TabIndex = 12;
            this.labelControl4.Text = "Zoom report:";
            // 
            // comboZoomReport
            // 
            this.comboZoomReport.Location = new System.Drawing.Point(161, 226);
            this.comboZoomReport.Name = "comboZoomReport";
            this.comboZoomReport.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboZoomReport.Properties.Appearance.Options.UseFont = true;
            this.comboZoomReport.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboZoomReport.Properties.Items.AddRange(new object[] {
            "25%",
            "50%",
            "100%",
            "125%",
            "150%",
            "200%",
            "500%"});
            this.comboZoomReport.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.comboZoomReport.Size = new System.Drawing.Size(163, 24);
            this.comboZoomReport.TabIndex = 11;
            // 
            // ucReportPurchaseOrder
            // 
            this.ucReportPurchaseOrder.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucReportPurchaseOrder.Appearance.Options.UseFont = true;
            this.ucReportPurchaseOrder.IsBarcode = false;
            this.ucReportPurchaseOrder.IsMultiSelect = false;
            this.ucReportPurchaseOrder.Location = new System.Drawing.Point(161, 194);
            this.ucReportPurchaseOrder.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucReportPurchaseOrder.Name = "ucReportPurchaseOrder";
            this.ucReportPurchaseOrder.objReport = null;
            this.ucReportPurchaseOrder.OldReportID = -1;
            this.ucReportPurchaseOrder.ReportID = -1;
            this.ucReportPurchaseOrder.ReportIDList = null;
            this.ucReportPurchaseOrder.ReportName = null;
            this.ucReportPurchaseOrder.Size = new System.Drawing.Size(377, 25);
            this.ucReportPurchaseOrder.TabIndex = 11;
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(17, 197);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(130, 18);
            this.labelControl3.TabIndex = 10;
            this.labelControl3.Text = "Mẫu đặt hàng NCC:";
            // 
            // ucQuote
            // 
            this.ucQuote.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucQuote.Appearance.Options.UseFont = true;
            this.ucQuote.IsBarcode = false;
            this.ucQuote.IsMultiSelect = false;
            this.ucQuote.Location = new System.Drawing.Point(161, 128);
            this.ucQuote.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucQuote.Name = "ucQuote";
            this.ucQuote.objReport = null;
            this.ucQuote.OldReportID = -1;
            this.ucQuote.ReportID = -1;
            this.ucQuote.ReportIDList = null;
            this.ucQuote.ReportName = null;
            this.ucQuote.Size = new System.Drawing.Size(377, 25);
            this.ucQuote.TabIndex = 9;
            // 
            // ucOutputVoucher
            // 
            this.ucOutputVoucher.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucOutputVoucher.Appearance.Options.UseFont = true;
            this.ucOutputVoucher.IsBarcode = false;
            this.ucOutputVoucher.IsMultiSelect = false;
            this.ucOutputVoucher.Location = new System.Drawing.Point(161, 98);
            this.ucOutputVoucher.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucOutputVoucher.Name = "ucOutputVoucher";
            this.ucOutputVoucher.objReport = null;
            this.ucOutputVoucher.OldReportID = -1;
            this.ucOutputVoucher.ReportID = -1;
            this.ucOutputVoucher.ReportIDList = null;
            this.ucOutputVoucher.ReportName = null;
            this.ucOutputVoucher.Size = new System.Drawing.Size(377, 25);
            this.ucOutputVoucher.TabIndex = 7;
            // 
            // ucInvoice
            // 
            this.ucInvoice.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucInvoice.Appearance.Options.UseFont = true;
            this.ucInvoice.IsBarcode = false;
            this.ucInvoice.IsMultiSelect = false;
            this.ucInvoice.Location = new System.Drawing.Point(161, 65);
            this.ucInvoice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucInvoice.Name = "ucInvoice";
            this.ucInvoice.objReport = null;
            this.ucInvoice.OldReportID = -1;
            this.ucInvoice.ReportID = -1;
            this.ucInvoice.ReportIDList = null;
            this.ucInvoice.ReportName = null;
            this.ucInvoice.Size = new System.Drawing.Size(377, 25);
            this.ucInvoice.TabIndex = 3;
            // 
            // ucInputVoucher
            // 
            this.ucInputVoucher.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucInputVoucher.Appearance.Options.UseFont = true;
            this.ucInputVoucher.IsBarcode = false;
            this.ucInputVoucher.IsMultiSelect = false;
            this.ucInputVoucher.Location = new System.Drawing.Point(161, 161);
            this.ucInputVoucher.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucInputVoucher.Name = "ucInputVoucher";
            this.ucInputVoucher.objReport = null;
            this.ucInputVoucher.OldReportID = -1;
            this.ucInputVoucher.ReportID = -1;
            this.ucInputVoucher.ReportIDList = null;
            this.ucInputVoucher.ReportName = null;
            this.ucInputVoucher.Size = new System.Drawing.Size(377, 25);
            this.ucInputVoucher.TabIndex = 5;
            // 
            // ucVoucher
            // 
            this.ucVoucher.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucVoucher.Appearance.Options.UseFont = true;
            this.ucVoucher.IsBarcode = false;
            this.ucVoucher.IsMultiSelect = false;
            this.ucVoucher.Location = new System.Drawing.Point(161, 32);
            this.ucVoucher.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucVoucher.Name = "ucVoucher";
            this.ucVoucher.objReport = null;
            this.ucVoucher.OldReportID = -1;
            this.ucVoucher.ReportID = -1;
            this.ucVoucher.ReportIDList = null;
            this.ucVoucher.ReportName = null;
            this.ucVoucher.Size = new System.Drawing.Size(377, 25);
            this.ucVoucher.TabIndex = 1;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(17, 101);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(106, 18);
            this.labelControl1.TabIndex = 6;
            this.labelControl1.Text = "Mẫu phiếu xuất:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(17, 131);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(136, 18);
            this.labelControl2.TabIndex = 8;
            this.labelControl2.Text = "Mẫu phiếu đặt hàng:";
            // 
            // labelControl9
            // 
            this.labelControl9.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Appearance.Options.UseFont = true;
            this.labelControl9.Location = new System.Drawing.Point(17, 68);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(116, 18);
            this.labelControl9.TabIndex = 2;
            this.labelControl9.Text = "Mẫu phiếu bán lẻ:";
            // 
            // labelControl10
            // 
            this.labelControl10.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl10.Appearance.Options.UseFont = true;
            this.labelControl10.Location = new System.Drawing.Point(17, 38);
            this.labelControl10.Name = "labelControl10";
            this.labelControl10.Size = new System.Drawing.Size(120, 18);
            this.labelControl10.TabIndex = 0;
            this.labelControl10.Text = "Mẫu phiếu thu chi:";
            // 
            // labelControl19
            // 
            this.labelControl19.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl19.Appearance.Options.UseFont = true;
            this.labelControl19.Location = new System.Drawing.Point(17, 164);
            this.labelControl19.Name = "labelControl19";
            this.labelControl19.Size = new System.Drawing.Size(109, 18);
            this.labelControl19.TabIndex = 4;
            this.labelControl19.Text = "Mẫu phiếu nhập:";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(433, 289);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // frmConfigReport
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1128, 513);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.groupControl2);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmConfigReport";
            this.Load += new System.EventHandler(this.frmConfigReport_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmConfigReport_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.groupControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comboZoomReport.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupControl2;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.LabelControl labelControl10;
        private DevExpress.XtraEditors.LabelControl labelControl19;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private SYSCONTROL.ReportControl ucQuote;
        private SYSCONTROL.ReportControl ucOutputVoucher;
        private SYSCONTROL.ReportControl ucInvoice;
        private SYSCONTROL.ReportControl ucInputVoucher;
        private SYSCONTROL.ReportControl ucVoucher;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private SYSCONTROL.ReportControl ucReportPurchaseOrder;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.ComboBoxEdit comboZoomReport;
        private DevExpress.XtraEditors.LabelControl labelControl4;
    }
}
