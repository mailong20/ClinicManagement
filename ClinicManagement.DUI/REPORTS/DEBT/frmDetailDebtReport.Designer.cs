namespace ClinicManagement.DUI.REPORTS.DEBT
{
    partial class frmDetailDebtReport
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDetailDebtReport));
            this.mnuAction = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuItemExportExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuItemPrint = new System.Windows.Forms.ToolStripMenuItem();
            this.grdControlMain = new DevExpress.XtraGrid.GridControl();
            this.grdViewData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIsType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colVoucherID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn15 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQuantity = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn17 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotalAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSubGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.mnuAction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            this.SuspendLayout();
            // 
            // mnuAction
            // 
            this.mnuAction.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuAction.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuItemExportExcel,
            this.mnuItemPrint});
            this.mnuAction.Name = "mnuAction";
            this.mnuAction.Size = new System.Drawing.Size(149, 52);
            // 
            // mnuItemExportExcel
            // 
            this.mnuItemExportExcel.Image = global::ClinicManagement.DUI.Properties.Resources.Excel_16;
            this.mnuItemExportExcel.Name = "mnuItemExportExcel";
            this.mnuItemExportExcel.Size = new System.Drawing.Size(148, 24);
            this.mnuItemExportExcel.Text = "Xuất Excel";
            this.mnuItemExportExcel.Click += new System.EventHandler(this.mnuItemExportExcel_Click);
            // 
            // mnuItemPrint
            // 
            this.mnuItemPrint.Image = global::ClinicManagement.DUI.Properties.Resources.print_16x16;
            this.mnuItemPrint.Name = "mnuItemPrint";
            this.mnuItemPrint.Size = new System.Drawing.Size(148, 24);
            this.mnuItemPrint.Text = "In báo cáo";
            this.mnuItemPrint.Click += new System.EventHandler(this.mnuItemPrint_Click);
            // 
            // grdControlMain
            // 
            this.grdControlMain.ContextMenuStrip = this.mnuAction;
            this.grdControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdControlMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.grdControlMain.Location = new System.Drawing.Point(0, 0);
            this.grdControlMain.MainView = this.grdViewData;
            this.grdControlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grdControlMain.Name = "grdControlMain";
            this.grdControlMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repCheckbox});
            this.grdControlMain.Size = new System.Drawing.Size(1228, 647);
            this.grdControlMain.TabIndex = 2;
            this.grdControlMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdViewData});
            // 
            // grdViewData
            // 
            this.grdViewData.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.FooterPanel.Options.UseFont = true;
            this.grdViewData.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.GroupFooter.Options.UseFont = true;
            this.grdViewData.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.GroupRow.Options.UseFont = true;
            this.grdViewData.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.HeaderPanel.Options.UseFont = true;
            this.grdViewData.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.grdViewData.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.grdViewData.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.Row.Options.UseFont = true;
            this.grdViewData.ColumnPanelRowHeight = 50;
            this.grdViewData.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIsType,
            this.colNo,
            this.colVoucherID,
            this.gridColumn1,
            this.gridColumn13,
            this.gridColumn14,
            this.gridColumn15,
            this.colQuantity,
            this.gridColumn17,
            this.gridColumn11,
            this.gridColumn12,
            this.colTotalAmount,
            this.gridColumn3,
            this.colSubGroupName});
            this.grdViewData.DetailHeight = 431;
            this.grdViewData.GridControl = this.grdControlMain;
            this.grdViewData.GroupCount = 1;
            this.grdViewData.GroupFormat = "[#image]{1} {2}";
            this.grdViewData.GroupRowHeight = 30;
            this.grdViewData.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "OUTPUTVOUCHERID", this.colVoucherID, "{0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "QUANTITY", this.colQuantity, "{0:#,###,##0.##}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALAMOUNT", this.colTotalAmount, "{0:#,###,###,##0.##}")});
            this.grdViewData.Name = "grdViewData";
            this.grdViewData.OptionsBehavior.AutoExpandAllGroups = true;
            this.grdViewData.OptionsBehavior.Editable = false;
            this.grdViewData.OptionsNavigation.UseTabKey = false;
            this.grdViewData.OptionsSelection.MultiSelect = true;
            this.grdViewData.OptionsView.ColumnAutoWidth = false;
            this.grdViewData.OptionsView.ShowAutoFilterRow = true;
            this.grdViewData.OptionsView.ShowFooter = true;
            this.grdViewData.RowHeight = 30;
            this.grdViewData.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colIsType, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.grdViewData.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.GrdViewData_CustomDrawCell);
            // 
            // colIsType
            // 
            this.colIsType.Caption = "Hình thức";
            this.colIsType.FieldName = "ISTYPE";
            this.colIsType.Name = "colIsType";
            this.colIsType.Visible = true;
            this.colIsType.VisibleIndex = 13;
            this.colIsType.Width = 100;
            // 
            // colNo
            // 
            this.colNo.Caption = "STT";
            this.colNo.Name = "colNo";
            this.colNo.Visible = true;
            this.colNo.VisibleIndex = 0;
            this.colNo.Width = 50;
            // 
            // colVoucherID
            // 
            this.colVoucherID.Caption = "Mã phiếu";
            this.colVoucherID.FieldName = "VOUCHERID";
            this.colVoucherID.Name = "colVoucherID";
            this.colVoucherID.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "VOUCHERID", "{0}")});
            this.colVoucherID.Visible = true;
            this.colVoucherID.VisibleIndex = 1;
            this.colVoucherID.Width = 130;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Ngày lập";
            this.gridColumn1.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn1.FieldName = "VOUCHERDATE";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 2;
            this.gridColumn1.Width = 140;
            // 
            // gridColumn13
            // 
            this.gridColumn13.Caption = "Mã";
            this.gridColumn13.FieldName = "PRODUCTCODE";
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.Visible = true;
            this.gridColumn13.VisibleIndex = 3;
            this.gridColumn13.Width = 100;
            // 
            // gridColumn14
            // 
            this.gridColumn14.Caption = "Tên sản phẩm";
            this.gridColumn14.FieldName = "PRODUCTNAME";
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.Visible = true;
            this.gridColumn14.VisibleIndex = 4;
            this.gridColumn14.Width = 300;
            // 
            // gridColumn15
            // 
            this.gridColumn15.Caption = "ĐVT";
            this.gridColumn15.FieldName = "QUANTITYUNITNAME";
            this.gridColumn15.Name = "gridColumn15";
            this.gridColumn15.Visible = true;
            this.gridColumn15.VisibleIndex = 5;
            // 
            // colQuantity
            // 
            this.colQuantity.Caption = "Số lượng";
            this.colQuantity.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colQuantity.FieldName = "QUANTITY";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "QUANTITY", "{0:#,###,##0.##}")});
            this.colQuantity.Visible = true;
            this.colQuantity.VisibleIndex = 6;
            // 
            // gridColumn17
            // 
            this.gridColumn17.Caption = "Đơn giá";
            this.gridColumn17.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.gridColumn17.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn17.FieldName = "PRICE";
            this.gridColumn17.Name = "gridColumn17";
            this.gridColumn17.Visible = true;
            this.gridColumn17.VisibleIndex = 8;
            this.gridColumn17.Width = 100;
            // 
            // gridColumn11
            // 
            this.gridColumn11.Caption = "CK (%)";
            this.gridColumn11.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.gridColumn11.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn11.FieldName = "DISCOUNTPERCENT";
            this.gridColumn11.Name = "gridColumn11";
            this.gridColumn11.Visible = true;
            this.gridColumn11.VisibleIndex = 7;
            this.gridColumn11.Width = 60;
            // 
            // gridColumn12
            // 
            this.gridColumn12.Caption = "Tiền thuế";
            this.gridColumn12.DisplayFormat.FormatString = "#,##0;(#,##0);\'\'";
            this.gridColumn12.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn12.FieldName = "VATAMOUNT";
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "VATAMOUNT", "{0:N0}")});
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 9;
            this.gridColumn12.Width = 100;
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.Caption = "Thành tiền";
            this.colTotalAmount.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colTotalAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTotalAmount.FieldName = "TOTALAMOUNT";
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALAMOUNT", "{0:N0}")});
            this.colTotalAmount.Visible = true;
            this.colTotalAmount.VisibleIndex = 10;
            this.colTotalAmount.Width = 100;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Mô tả";
            this.gridColumn3.FieldName = "DESCRIPTION";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 11;
            this.gridColumn3.Width = 150;
            // 
            // colSubGroupName
            // 
            this.colSubGroupName.Caption = "Nhóm hàng hóa";
            this.colSubGroupName.FieldName = "SUBGROUPNAME";
            this.colSubGroupName.Name = "colSubGroupName";
            this.colSubGroupName.Visible = true;
            this.colSubGroupName.VisibleIndex = 12;
            this.colSubGroupName.Width = 150;
            // 
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
            // 
            // frmDetailDebtReport
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 647);
            this.Controls.Add(this.grdControlMain);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmDetailDebtReport";
            this.ShowIcon = false;
            this.Text = "Chi tiết mua hàng";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmDetailDebtReport_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmDetailDebtReport_KeyDown);
            this.mnuAction.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip mnuAction;
        private System.Windows.Forms.ToolStripMenuItem mnuItemExportExcel;
        private DevExpress.XtraGrid.GridControl grdControlMain;
        private DevExpress.XtraGrid.Views.Grid.GridView grdViewData;
        private DevExpress.XtraGrid.Columns.GridColumn colNo;
        private DevExpress.XtraGrid.Columns.GridColumn colVoucherID;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn15;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantity;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn17;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn11;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalAmount;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Columns.GridColumn colSubGroupName;
        private System.Windows.Forms.ToolStripMenuItem mnuItemPrint;
        private DevExpress.XtraGrid.Columns.GridColumn colIsType;
    }
}
