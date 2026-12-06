namespace ClinicManagement.DUI.PM
{
    partial class frmOutputVoucherManager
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
            this.btnExportExcel = new DevExpress.XtraEditors.SimpleButton();
            this.chkIsDeleted = new DevExpress.XtraEditors.CheckEdit();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.textKeyword = new DevExpress.XtraEditors.TextEdit();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.customerGroupControl1 = new ClinicManagement.DUI.SYSCONTROL.CustomerGroupControl();
            this.ucStore = new ClinicManagement.DUI.SYSCONTROL.StoreControl();
            this.outputTypeControl1 = new ClinicManagement.DUI.SYSCONTROL.OutputTypeControl();
            this.dteToDate = new DevExpress.XtraEditors.DateEdit();
            this.dteFromDate = new DevExpress.XtraEditors.DateEdit();
            this.colDeletedDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDeletedUser = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdViewData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colVoucherID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colOutputStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repOutputStatus = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDiscountPercent = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDiscountAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colVAT = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colVATAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCostTransfer = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPaymentFee = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDiscount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSurcharge = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotalAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPaid = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRemain = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn20 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn16 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn15 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn18 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colReasonDeleted = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdControlMain = new DevExpress.XtraGrid.GridControl();
            this.mnuAction = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuItemPayment = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuItemPrintOutputVoucherA5Doc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuItemPrintOutputVoucherA4 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuItemPrintInvoice = new System.Windows.Forms.ToolStripMenuItem();
            this.splashScreenManager1 = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::ClinicManagement.DUI.SYSFORM.frmWaitingForm), true, true);
            this.reportGenerator1 = new DevExpress.XtraReports.ReportGeneration.ReportGenerator(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.chkIsDeleted.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textKeyword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repOutputStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).BeginInit();
            this.mnuAction.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportExcel.Appearance.Options.UseFont = true;
            this.btnExportExcel.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.Excel_16;
            this.btnExportExcel.Location = new System.Drawing.Point(803, 31);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(117, 32);
            this.btnExportExcel.TabIndex = 8;
            this.btnExportExcel.Text = "XUẤT EXCEL";
            this.btnExportExcel.Click += new System.EventHandler(this.BtnExportExcel_Click);
            // 
            // chkIsDeleted
            // 
            this.chkIsDeleted.Location = new System.Drawing.Point(599, 40);
            this.chkIsDeleted.Name = "chkIsDeleted";
            this.chkIsDeleted.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsDeleted.Properties.Appearance.Options.UseFont = true;
            this.chkIsDeleted.Properties.Caption = "Đã hủy";
            this.chkIsDeleted.Size = new System.Drawing.Size(75, 22);
            this.chkIsDeleted.TabIndex = 6;
            // 
            // btnSearch
            // 
            this.btnSearch.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Appearance.Options.UseFont = true;
            this.btnSearch.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.zoom_16x16;
            this.btnSearch.Location = new System.Drawing.Point(680, 31);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(117, 32);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "TÌM KIẾM";
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // textKeyword
            // 
            this.textKeyword.Location = new System.Drawing.Point(331, 39);
            this.textKeyword.Name = "textKeyword";
            this.textKeyword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textKeyword.Properties.Appearance.Options.UseFont = true;
            this.textKeyword.Properties.MaxLength = 500;
            this.textKeyword.Size = new System.Drawing.Size(262, 24);
            this.textKeyword.TabIndex = 5;
            this.textKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TextKeyword_KeyDown);
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.customerGroupControl1);
            this.panelControl1.Controls.Add(this.ucStore);
            this.panelControl1.Controls.Add(this.outputTypeControl1);
            this.panelControl1.Controls.Add(this.dteToDate);
            this.panelControl1.Controls.Add(this.dteFromDate);
            this.panelControl1.Controls.Add(this.btnExportExcel);
            this.panelControl1.Controls.Add(this.chkIsDeleted);
            this.panelControl1.Controls.Add(this.btnSearch);
            this.panelControl1.Controls.Add(this.textKeyword);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1067, 70);
            this.panelControl1.TabIndex = 0;
            // 
            // customerGroupControl1
            // 
            this.customerGroupControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerGroupControl1.Appearance.Options.UseFont = true;
            this.customerGroupControl1.CustomerGroup = -1;
            this.customerGroupControl1.CustomerGroupID = -1;
            this.customerGroupControl1.CustomerGroupIDList = "";
            this.customerGroupControl1.CustomerGroupName = "";
            this.customerGroupControl1.IsMultiSelect = false;
            this.customerGroupControl1.IsReturnAllID = false;
            this.customerGroupControl1.Location = new System.Drawing.Point(175, 40);
            this.customerGroupControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.customerGroupControl1.Name = "customerGroupControl1";
            this.customerGroupControl1.OldCustomerGroupID = -1;
            this.customerGroupControl1.Size = new System.Drawing.Size(150, 25);
            this.customerGroupControl1.TabIndex = 4;
            // 
            // ucStore
            // 
            this.ucStore.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucStore.Appearance.Options.UseFont = true;
            this.ucStore.IsMultiSelect = false;
            this.ucStore.Location = new System.Drawing.Point(331, 9);
            this.ucStore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucStore.Name = "ucStore";
            this.ucStore.objStore = null;
            this.ucStore.OldStoreID = -1;
            this.ucStore.Size = new System.Drawing.Size(262, 25);
            this.ucStore.StoreID = -1;
            this.ucStore.StoreIDList = null;
            this.ucStore.StoreName = null;
            this.ucStore.TabIndex = 2;
            // 
            // outputTypeControl1
            // 
            this.outputTypeControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.outputTypeControl1.Appearance.Options.UseFont = true;
            this.outputTypeControl1.IsMultiSelect = false;
            this.outputTypeControl1.Location = new System.Drawing.Point(19, 40);
            this.outputTypeControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.outputTypeControl1.Name = "outputTypeControl1";
            this.outputTypeControl1.OldOutputTypeID = -1;
            this.outputTypeControl1.OutputType = -1;
            this.outputTypeControl1.OutputTypeID = -1;
            this.outputTypeControl1.OutputTypeIDList = "";
            this.outputTypeControl1.OutputTypeName = "";
            this.outputTypeControl1.Size = new System.Drawing.Size(150, 25);
            this.outputTypeControl1.TabIndex = 3;
            this.outputTypeControl1.VoucherTypeID = -1;
            // 
            // dteToDate
            // 
            this.dteToDate.EditValue = null;
            this.dteToDate.Location = new System.Drawing.Point(175, 8);
            this.dteToDate.Name = "dteToDate";
            this.dteToDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteToDate.Properties.Appearance.Options.UseFont = true;
            this.dteToDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteToDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteToDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dteToDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteToDate.Properties.EditFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dteToDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteToDate.Properties.Mask.EditMask = "dd/MM/yyyy HH:mm";
            this.dteToDate.Size = new System.Drawing.Size(150, 24);
            this.dteToDate.TabIndex = 1;
            // 
            // dteFromDate
            // 
            this.dteFromDate.EditValue = null;
            this.dteFromDate.Location = new System.Drawing.Point(19, 8);
            this.dteFromDate.Name = "dteFromDate";
            this.dteFromDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteFromDate.Properties.Appearance.Options.UseFont = true;
            this.dteFromDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteFromDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteFromDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dteFromDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteFromDate.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dteFromDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteFromDate.Properties.Mask.EditMask = "dd/MM/yyyy HH:mm";
            this.dteFromDate.Size = new System.Drawing.Size(150, 24);
            this.dteFromDate.TabIndex = 0;
            // 
            // colDeletedDate
            // 
            this.colDeletedDate.Caption = "Ngày hủy";
            this.colDeletedDate.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.colDeletedDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colDeletedDate.FieldName = "DELETEDDATE";
            this.colDeletedDate.Name = "colDeletedDate";
            this.colDeletedDate.Width = 140;
            // 
            // colDeletedUser
            // 
            this.colDeletedUser.Caption = "Người hủy";
            this.colDeletedUser.FieldName = "DELETEDUSERNAME";
            this.colDeletedUser.Name = "colDeletedUser";
            this.colDeletedUser.Width = 180;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "Ngày cập nhật";
            this.gridColumn8.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn8.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn8.FieldName = "UPDATEDDATE";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 22;
            this.gridColumn8.Width = 140;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Ngày tạo";
            this.gridColumn6.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn6.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn6.FieldName = "CREATEDDATE";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 20;
            this.gridColumn6.Width = 140;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Người tạo";
            this.gridColumn5.FieldName = "CREATEDUSERNAME";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 19;
            this.gridColumn5.Width = 180;
            // 
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Mô tả";
            this.gridColumn3.FieldName = "DESCRIPTION";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 16;
            this.gridColumn3.Width = 150;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Hình thức xuất";
            this.gridColumn2.FieldName = "OUTPUTTYPENAME";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 18;
            this.gridColumn2.Width = 150;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Ngày lập";
            this.gridColumn1.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn1.FieldName = "OUTPUTDATE";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 2;
            this.gridColumn1.Width = 140;
            // 
            // grdViewData
            // 
            this.grdViewData.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.FooterPanel.Options.UseFont = true;
            this.grdViewData.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.GroupFooter.Options.UseFont = true;
            this.grdViewData.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.GroupRow.Options.UseFont = true;
            this.grdViewData.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.HeaderPanel.Options.UseFont = true;
            this.grdViewData.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.grdViewData.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.grdViewData.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.Row.Options.UseFont = true;
            this.grdViewData.ColumnPanelRowHeight = 50;
            this.grdViewData.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNo,
            this.colVoucherID,
            this.gridColumn1,
            this.colOutputStatus,
            this.gridColumn14,
            this.gridColumn11,
            this.gridColumn13,
            this.gridColumn4,
            this.gridColumn9,
            this.gridColumn10,
            this.colAmount,
            this.colDiscountPercent,
            this.colDiscountAmount,
            this.colVAT,
            this.colVATAmount,
            this.colCostTransfer,
            this.colPaymentFee,
            this.colDiscount,
            this.colSurcharge,
            this.colTotalAmount,
            this.colPaid,
            this.colRemain,
            this.gridColumn20,
            this.gridColumn3,
            this.gridColumn16,
            this.gridColumn15,
            this.gridColumn18,
            this.gridColumn2,
            this.gridColumn5,
            this.gridColumn6,
            this.gridColumn7,
            this.gridColumn8,
            this.colReasonDeleted,
            this.colDeletedUser,
            this.colDeletedDate});
            this.grdViewData.DetailHeight = 431;
            this.grdViewData.GridControl = this.grdControlMain;
            this.grdViewData.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "OUTPUTVOUCHERID", this.colVoucherID, "{0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "AMOUNT", this.colAmount, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DISCOUNTAMOUNT", this.colDiscountAmount, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "VATAMOUNT", this.colVATAmount, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DISCOUNT", this.colDiscount, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SURCHARGE", this.colSurcharge, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALAMOUNT", this.colTotalAmount, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PAID", this.colPaid, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "COSTTRANSFER", this.colCostTransfer, "{0:#,###,###,##0.##}")});
            this.grdViewData.Name = "grdViewData";
            this.grdViewData.OptionsBehavior.AutoExpandAllGroups = true;
            this.grdViewData.OptionsFind.AllowFindPanel = false;
            this.grdViewData.OptionsNavigation.UseTabKey = false;
            this.grdViewData.OptionsSelection.MultiSelect = true;
            this.grdViewData.OptionsView.ColumnAutoWidth = false;
            this.grdViewData.OptionsView.ShowAutoFilterRow = true;
            this.grdViewData.OptionsView.ShowFooter = true;
            this.grdViewData.RowHeight = 30;
            this.grdViewData.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.GrdViewData_CustomDrawCell);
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
            this.colVoucherID.FieldName = "OUTPUTVOUCHERID";
            this.colVoucherID.Name = "colVoucherID";
            this.colVoucherID.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "OUTPUTVOUCHERID", "{0}")});
            this.colVoucherID.Visible = true;
            this.colVoucherID.VisibleIndex = 1;
            this.colVoucherID.Width = 110;
            // 
            // colOutputStatus
            // 
            this.colOutputStatus.Caption = "Trạng thái";
            this.colOutputStatus.ColumnEdit = this.repOutputStatus;
            this.colOutputStatus.FieldName = "OUTPUTSTATUSID";
            this.colOutputStatus.Name = "colOutputStatus";
            this.colOutputStatus.Width = 120;
            // 
            // repOutputStatus
            // 
            this.repOutputStatus.AutoHeight = false;
            this.repOutputStatus.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repOutputStatus.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("STATUSNAME", "NAME", 150, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("STATUSID", "STATUSID", 20, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repOutputStatus.DisplayMember = "STATUSNAME";
            this.repOutputStatus.Name = "repOutputStatus";
            this.repOutputStatus.NullText = "";
            this.repOutputStatus.ValueMember = "STATUSID";
            this.repOutputStatus.EditValueChanged += new System.EventHandler(this.repOutputStatus_EditValueChanged);
            // 
            // gridColumn14
            // 
            this.gridColumn14.Caption = "Chừng từ";
            this.gridColumn14.FieldName = "VOUCHERNO";
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.Width = 100;
            // 
            // gridColumn11
            // 
            this.gridColumn11.Caption = "Mã KH";
            this.gridColumn11.FieldName = "CUSTOMERCODE";
            this.gridColumn11.Name = "gridColumn11";
            this.gridColumn11.Visible = true;
            this.gridColumn11.VisibleIndex = 3;
            this.gridColumn11.Width = 80;
            // 
            // gridColumn13
            // 
            this.gridColumn13.Caption = "Nhóm khách hàng";
            this.gridColumn13.FieldName = "CUSTOMERGROUPNAME";
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.Width = 130;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Tên khách hàng";
            this.gridColumn4.FieldName = "CUSTOMERNAME";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 4;
            this.gridColumn4.Width = 200;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "Điện thoại";
            this.gridColumn9.FieldName = "CUSTOMERPHONE";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Width = 120;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "Địa chỉ";
            this.gridColumn10.FieldName = "CUSTOMERADDRESS";
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.Width = 200;
            // 
            // colAmount
            // 
            this.colAmount.Caption = "Cộng tiền";
            this.colAmount.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colAmount.FieldName = "AMOUNT";
            this.colAmount.Name = "colAmount";
            this.colAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "AMOUNT", "{0:N0}")});
            this.colAmount.Visible = true;
            this.colAmount.VisibleIndex = 5;
            this.colAmount.Width = 120;
            // 
            // colDiscountPercent
            // 
            this.colDiscountPercent.Caption = "CK (%)";
            this.colDiscountPercent.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colDiscountPercent.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colDiscountPercent.FieldName = "DISCOUNTPERCENT";
            this.colDiscountPercent.Name = "colDiscountPercent";
            this.colDiscountPercent.Visible = true;
            this.colDiscountPercent.VisibleIndex = 6;
            this.colDiscountPercent.Width = 60;
            // 
            // colDiscountAmount
            // 
            this.colDiscountAmount.Caption = "Tiền chiết khấu";
            this.colDiscountAmount.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colDiscountAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colDiscountAmount.FieldName = "DISCOUNTAMOUNT";
            this.colDiscountAmount.Name = "colDiscountAmount";
            this.colDiscountAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DISCOUNTAMOUNT", "{0:N0}")});
            this.colDiscountAmount.Visible = true;
            this.colDiscountAmount.VisibleIndex = 7;
            this.colDiscountAmount.Width = 90;
            // 
            // colVAT
            // 
            this.colVAT.Caption = "VAT";
            this.colVAT.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colVAT.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colVAT.FieldName = "VAT";
            this.colVAT.Name = "colVAT";
            this.colVAT.Visible = true;
            this.colVAT.VisibleIndex = 8;
            this.colVAT.Width = 60;
            // 
            // colVATAmount
            // 
            this.colVATAmount.Caption = "Tiền thuế";
            this.colVATAmount.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colVATAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colVATAmount.FieldName = "VATAMOUNT";
            this.colVATAmount.Name = "colVATAmount";
            this.colVATAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "VATAMOUNT", "{0:N0}")});
            this.colVATAmount.Visible = true;
            this.colVATAmount.VisibleIndex = 9;
            this.colVATAmount.Width = 100;
            // 
            // colCostTransfer
            // 
            this.colCostTransfer.Caption = "Phí cố định";
            this.colCostTransfer.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colCostTransfer.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCostTransfer.FieldName = "COSTTRANSFER";
            this.colCostTransfer.Name = "colCostTransfer";
            this.colCostTransfer.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "COSTTRANSFER", "{0:N0}")});
            this.colCostTransfer.Width = 90;
            // 
            // colPaymentFee
            // 
            this.colPaymentFee.Caption = "Phí thanh toán";
            this.colPaymentFee.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colPaymentFee.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPaymentFee.FieldName = "PAYMENTFEE";
            this.colPaymentFee.Name = "colPaymentFee";
            this.colPaymentFee.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PAYMENTFEE", "{0:N0}")});
            this.colPaymentFee.Width = 90;
            // 
            // colDiscount
            // 
            this.colDiscount.Caption = "Giảm tiền";
            this.colDiscount.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colDiscount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colDiscount.FieldName = "DISCOUNT";
            this.colDiscount.Name = "colDiscount";
            this.colDiscount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DISCOUNT", "{0:N0}")});
            this.colDiscount.Visible = true;
            this.colDiscount.VisibleIndex = 10;
            this.colDiscount.Width = 90;
            // 
            // colSurcharge
            // 
            this.colSurcharge.Caption = "Phụ thu";
            this.colSurcharge.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colSurcharge.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSurcharge.FieldName = "SURCHARGE";
            this.colSurcharge.Name = "colSurcharge";
            this.colSurcharge.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SURCHARGE", "{0:N0}")});
            this.colSurcharge.Visible = true;
            this.colSurcharge.VisibleIndex = 11;
            this.colSurcharge.Width = 90;
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.AppearanceCell.ForeColor = System.Drawing.Color.Red;
            this.colTotalAmount.AppearanceCell.Options.UseForeColor = true;
            this.colTotalAmount.Caption = "Tổng tiền";
            this.colTotalAmount.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colTotalAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTotalAmount.FieldName = "TOTALAMOUNT";
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALAMOUNT", "{0:N0}")});
            this.colTotalAmount.Visible = true;
            this.colTotalAmount.VisibleIndex = 12;
            this.colTotalAmount.Width = 130;
            // 
            // colPaid
            // 
            this.colPaid.AppearanceCell.ForeColor = System.Drawing.Color.Green;
            this.colPaid.AppearanceCell.Options.UseForeColor = true;
            this.colPaid.Caption = "Thanh toán";
            this.colPaid.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colPaid.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPaid.FieldName = "PAID";
            this.colPaid.Name = "colPaid";
            this.colPaid.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PAID", "{0:N0}")});
            this.colPaid.Visible = true;
            this.colPaid.VisibleIndex = 13;
            this.colPaid.Width = 120;
            // 
            // colRemain
            // 
            this.colRemain.AppearanceCell.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.colRemain.AppearanceCell.Options.UseForeColor = true;
            this.colRemain.Caption = "Còn lại";
            this.colRemain.DisplayFormat.FormatString = "N0";
            this.colRemain.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colRemain.FieldName = "REMAIN";
            this.colRemain.Name = "colRemain";
            this.colRemain.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "REMAIN", "{0:N0}")});
            this.colRemain.Visible = true;
            this.colRemain.VisibleIndex = 14;
            this.colRemain.Width = 120;
            // 
            // gridColumn20
            // 
            this.gridColumn20.Caption = "Chi nhánh";
            this.gridColumn20.FieldName = "STORENAME";
            this.gridColumn20.Name = "gridColumn20";
            this.gridColumn20.Visible = true;
            this.gridColumn20.VisibleIndex = 15;
            this.gridColumn20.Width = 150;
            // 
            // gridColumn16
            // 
            this.gridColumn16.Caption = "Bốc xếp";
            this.gridColumn16.FieldName = "LOADINGTEAM";
            this.gridColumn16.Name = "gridColumn16";
            this.gridColumn16.Width = 100;
            // 
            // gridColumn15
            // 
            this.gridColumn15.Caption = "Biển số xe";
            this.gridColumn15.FieldName = "LICENSEPLATE";
            this.gridColumn15.Name = "gridColumn15";
            this.gridColumn15.Width = 100;
            // 
            // gridColumn18
            // 
            this.gridColumn18.Caption = "NVBH";
            this.gridColumn18.FieldName = "SALESUSERNAME";
            this.gridColumn18.Name = "gridColumn18";
            this.gridColumn18.Visible = true;
            this.gridColumn18.VisibleIndex = 17;
            this.gridColumn18.Width = 150;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "Người cập nhật";
            this.gridColumn7.FieldName = "UPDATEDUSERNAME";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 21;
            this.gridColumn7.Width = 180;
            // 
            // colReasonDeleted
            // 
            this.colReasonDeleted.Caption = "Lý do hủy";
            this.colReasonDeleted.FieldName = "REASONDELETED";
            this.colReasonDeleted.Name = "colReasonDeleted";
            this.colReasonDeleted.Width = 150;
            // 
            // grdControlMain
            // 
            this.grdControlMain.ContextMenuStrip = this.mnuAction;
            this.grdControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdControlMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.grdControlMain.Location = new System.Drawing.Point(0, 70);
            this.grdControlMain.MainView = this.grdViewData;
            this.grdControlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grdControlMain.Name = "grdControlMain";
            this.grdControlMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repCheckbox,
            this.repOutputStatus});
            this.grdControlMain.Size = new System.Drawing.Size(1067, 577);
            this.grdControlMain.TabIndex = 1;
            this.grdControlMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdViewData});
            this.grdControlMain.DoubleClick += new System.EventHandler(this.GrdControlMain_DoubleClick);
            // 
            // mnuAction
            // 
            this.mnuAction.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuAction.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuItemPayment,
            this.toolStripSeparator1,
            this.mnuItemPrintOutputVoucherA5Doc,
            this.mnuItemPrintOutputVoucherA4,
            this.mnuItemPrintInvoice});
            this.mnuAction.Name = "contextMenuStrip1";
            this.mnuAction.Size = new System.Drawing.Size(220, 106);
            // 
            // mnuItemPayment
            // 
            this.mnuItemPayment.Image = global::ClinicManagement.DUI.Properties.Resources.apply_16x16;
            this.mnuItemPayment.Name = "mnuItemPayment";
            this.mnuItemPayment.Size = new System.Drawing.Size(219, 24);
            this.mnuItemPayment.Text = "Thanh toán đơn hàng";
            this.mnuItemPayment.Click += new System.EventHandler(this.mnuItemPayment_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(216, 6);
            // 
            // mnuItemPrintOutputVoucherA5Doc
            // 
            this.mnuItemPrintOutputVoucherA5Doc.Name = "mnuItemPrintOutputVoucherA5Doc";
            this.mnuItemPrintOutputVoucherA5Doc.Size = new System.Drawing.Size(219, 24);
            this.mnuItemPrintOutputVoucherA5Doc.Text = "In phiếu xuất - A5";
            this.mnuItemPrintOutputVoucherA5Doc.Click += new System.EventHandler(this.mnuItemPrintOutputVoucherA5Doc_Click);
            // 
            // mnuItemPrintOutputVoucherA4
            // 
            this.mnuItemPrintOutputVoucherA4.Name = "mnuItemPrintOutputVoucherA4";
            this.mnuItemPrintOutputVoucherA4.Size = new System.Drawing.Size(219, 24);
            this.mnuItemPrintOutputVoucherA4.Text = "In phiếu xuất - A4";
            this.mnuItemPrintOutputVoucherA4.Click += new System.EventHandler(this.mnuItemPrintOutputVoucherA4_Click);
            // 
            // mnuItemPrintInvoice
            // 
            this.mnuItemPrintInvoice.Name = "mnuItemPrintInvoice";
            this.mnuItemPrintInvoice.Size = new System.Drawing.Size(219, 24);
            this.mnuItemPrintInvoice.Text = "In phiếu xuất - 80mm";
            this.mnuItemPrintInvoice.Click += new System.EventHandler(this.mnuItemPrintInvoice_Click);
            // 
            // splashScreenManager1
            // 
            this.splashScreenManager1.ClosingDelay = 500;
            // 
            // frmOutputVoucherManager
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 647);
            this.Controls.Add(this.grdControlMain);
            this.Controls.Add(this.panelControl1);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmOutputVoucherManager";
            this.ShowIcon = false;
            this.Text = "Quản lý đơn hàng";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmOutputVoucherManager_FormClosing);
            this.Load += new System.EventHandler(this.frmOutputVoucherManager_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmOutputVoucherManager_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.chkIsDeleted.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textKeyword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repOutputStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).EndInit();
            this.mnuAction.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnExportExcel;
        private DevExpress.XtraEditors.CheckEdit chkIsDeleted;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.TextEdit textKeyword;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraGrid.Columns.GridColumn colDeletedDate;
        private DevExpress.XtraGrid.Columns.GridColumn colDeletedUser;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Views.Grid.GridView grdViewData;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.GridControl grdControlMain;
        private DevExpress.XtraEditors.DateEdit dteToDate;
        private DevExpress.XtraEditors.DateEdit dteFromDate;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraGrid.Columns.GridColumn colAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colDiscountPercent;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colVoucherID;
        private System.Windows.Forms.ContextMenuStrip mnuAction;
        private DevExpress.XtraGrid.Columns.GridColumn colNo;
        private DevExpress.XtraGrid.Columns.GridColumn colReasonDeleted;
        private DevExpress.XtraGrid.Columns.GridColumn colDiscountAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colVAT;
        private DevExpress.XtraGrid.Columns.GridColumn colVATAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colDiscount;
        private DevExpress.XtraGrid.Columns.GridColumn colSurcharge;
        private DevExpress.XtraGrid.Columns.GridColumn colPaid;
        private SYSCONTROL.OutputTypeControl outputTypeControl1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn20;
        private SYSCONTROL.StoreControl ucStore;
        private System.Windows.Forms.ToolStripMenuItem mnuItemPayment;
        private DevExpress.XtraGrid.Columns.GridColumn colRemain;
        private DevExpress.XtraSplashScreen.SplashScreenManager splashScreenManager1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn11;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
        private DevExpress.XtraGrid.Columns.GridColumn colCostTransfer;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private SYSCONTROL.CustomerGroupControl customerGroupControl1;
        private DevExpress.XtraGrid.Columns.GridColumn colOutputStatus;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repOutputStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colPaymentFee;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn16;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn15;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn18;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuItemPrintOutputVoucherA5Doc;
        private System.Windows.Forms.ToolStripMenuItem mnuItemPrintOutputVoucherA4;
        private System.Windows.Forms.ToolStripMenuItem mnuItemPrintInvoice;
        private DevExpress.XtraReports.ReportGeneration.ReportGenerator reportGenerator1;
    }
}
