namespace ClinicManagement.DUI.REPORTS.DEBT
{
    partial class frmSummaryDebtReport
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
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.rdoIsCustomer = new DevExpress.XtraEditors.RadioGroup();
            this.labelControl17 = new DevExpress.XtraEditors.LabelControl();
            this.customerControl1 = new ClinicManagement.DUI.SYSCONTROL.CustomerControl();
            this.buttonPrint = new DevExpress.XtraEditors.SimpleButton();
            this.dteToDate = new DevExpress.XtraEditors.DateEdit();
            this.dteFromDate = new DevExpress.XtraEditors.DateEdit();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colEndDebt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCustomerName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdViewData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCustomerCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBeginQty = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalesAmt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalesPaid = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalesReturn = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCusGroupCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCusGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdControlMain = new DevExpress.XtraGrid.GridControl();
            this.mnuAction = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuItemDebtValidationReport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuItemDetail = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuItemPaymentHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.splashScreenManager1 = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::ClinicManagement.DUI.SYSFORM.frmWaitingForm), true, true);
            this.mnuItemDebtReport = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoIsCustomer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).BeginInit();
            this.mnuAction.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportExcel.Appearance.Options.UseFont = true;
            this.btnExportExcel.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.Excel_16;
            this.btnExportExcel.Location = new System.Drawing.Point(722, 32);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(117, 32);
            this.btnExportExcel.TabIndex = 6;
            this.btnExportExcel.Text = "XUẤT EXCEL";
            this.btnExportExcel.Click += new System.EventHandler(this.BtnExportExcel_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Appearance.Options.UseFont = true;
            this.btnSearch.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.zoom_16x16;
            this.btnSearch.Location = new System.Drawing.Point(599, 32);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(117, 32);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "TÌM KIẾM";
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.rdoIsCustomer);
            this.panelControl1.Controls.Add(this.labelControl17);
            this.panelControl1.Controls.Add(this.customerControl1);
            this.panelControl1.Controls.Add(this.buttonPrint);
            this.panelControl1.Controls.Add(this.dteToDate);
            this.panelControl1.Controls.Add(this.dteFromDate);
            this.panelControl1.Controls.Add(this.btnExportExcel);
            this.panelControl1.Controls.Add(this.btnSearch);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1228, 70);
            this.panelControl1.TabIndex = 0;
            // 
            // rdoIsCustomer
            // 
            this.rdoIsCustomer.Location = new System.Drawing.Point(331, 7);
            this.rdoIsCustomer.Name = "rdoIsCustomer";
            this.rdoIsCustomer.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.rdoIsCustomer.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoIsCustomer.Properties.Appearance.Options.UseBackColor = true;
            this.rdoIsCustomer.Properties.Appearance.Options.UseFont = true;
            this.rdoIsCustomer.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.rdoIsCustomer.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "KHÁCH HÀNG    "),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "NHÀ CUNG CẤP")});
            this.rdoIsCustomer.Properties.ItemsLayout = DevExpress.XtraEditors.RadioGroupItemsLayout.Flow;
            this.rdoIsCustomer.Size = new System.Drawing.Size(317, 25);
            this.rdoIsCustomer.TabIndex = 3;
            this.rdoIsCustomer.SelectedIndexChanged += new System.EventHandler(this.rdoObjectView_SelectedIndexChanged);
            // 
            // labelControl17
            // 
            this.labelControl17.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelControl17.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl17.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl17.Appearance.Options.UseFont = true;
            this.labelControl17.Appearance.Options.UseForeColor = true;
            this.labelControl17.Location = new System.Drawing.Point(1094, 8);
            this.labelControl17.Name = "labelControl17";
            this.labelControl17.Size = new System.Drawing.Size(124, 54);
            this.labelControl17.TabIndex = 8;
            this.labelControl17.Text = "Chú thích:\r\n  > 0: Khách nợ\r\n  < 0: Nợ lại khách";
            this.labelControl17.Visible = false;
            // 
            // customerControl1
            // 
            this.customerControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerControl1.Appearance.Options.UseFont = true;
            this.customerControl1.CustomerID = -1;
            this.customerControl1.CustomerName = null;
            this.customerControl1.IsCustomer = false;
            this.customerControl1.IsSupplier = false;
            this.customerControl1.Location = new System.Drawing.Point(19, 38);
            this.customerControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.customerControl1.Name = "customerControl1";
            this.customerControl1.objCustomer = null;
            this.customerControl1.Size = new System.Drawing.Size(574, 25);
            this.customerControl1.TabIndex = 4;
            // 
            // buttonPrint
            // 
            this.buttonPrint.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPrint.Appearance.Options.UseFont = true;
            this.buttonPrint.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.print_16x16;
            this.buttonPrint.Location = new System.Drawing.Point(845, 32);
            this.buttonPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(117, 32);
            this.buttonPrint.TabIndex = 7;
            this.buttonPrint.Text = "IN BÁO CÁO";
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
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
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
            // 
            // colEndDebt
            // 
            this.colEndDebt.Caption = "Cuối kỳ";
            this.colEndDebt.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colEndDebt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colEndDebt.FieldName = "END_DEBT";
            this.colEndDebt.Name = "colEndDebt";
            this.colEndDebt.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "END_DEBT", "{0:#,###,##0.##}")});
            this.colEndDebt.Visible = true;
            this.colEndDebt.VisibleIndex = 7;
            this.colEndDebt.Width = 140;
            // 
            // colCustomerName
            // 
            this.colCustomerName.Caption = "Tên khách hàng";
            this.colCustomerName.FieldName = "CUSTOMERNAME";
            this.colCustomerName.Name = "colCustomerName";
            this.colCustomerName.Visible = true;
            this.colCustomerName.VisibleIndex = 2;
            this.colCustomerName.Width = 350;
            // 
            // grdViewData
            // 
            this.grdViewData.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewData.Appearance.FooterPanel.Options.UseFont = true;
            this.grdViewData.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.colNo,
            this.colCustomerCode,
            this.colCustomerName,
            this.colBeginQty,
            this.colSalesAmt,
            this.colSalesPaid,
            this.colSalesReturn,
            this.colEndDebt,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.colCusGroupCode,
            this.colCusGroupName});
            this.grdViewData.DetailHeight = 431;
            this.grdViewData.GridControl = this.grdControlMain;
            this.grdViewData.GroupRowHeight = 30;
            this.grdViewData.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BEGIN_DEBT", this.colBeginQty, "{0:#,###,###,##0.##}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "AMOUNT", this.colSalesAmt, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PAID", this.colSalesPaid, "{0:#,###,###,##0.##}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "END_DEBT", this.colEndDebt, "{0:#,###,##0.##}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "PRODUCTCODE", this.colCustomerCode, "{0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "RETURN_AMOUNT", this.colSalesReturn, "{0:N0}")});
            this.grdViewData.Name = "grdViewData";
            this.grdViewData.OptionsBehavior.AutoExpandAllGroups = true;
            this.grdViewData.OptionsBehavior.Editable = false;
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
            // colCustomerCode
            // 
            this.colCustomerCode.Caption = "Mã";
            this.colCustomerCode.FieldName = "CUSTOMERCODE";
            this.colCustomerCode.Name = "colCustomerCode";
            this.colCustomerCode.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "CUSTOMERCODE", "{0}")});
            this.colCustomerCode.Visible = true;
            this.colCustomerCode.VisibleIndex = 1;
            this.colCustomerCode.Width = 80;
            // 
            // colBeginQty
            // 
            this.colBeginQty.Caption = "Đầu kỳ";
            this.colBeginQty.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colBeginQty.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBeginQty.FieldName = "BEGIN_DEBT";
            this.colBeginQty.Name = "colBeginQty";
            this.colBeginQty.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BEGIN_DEBT", "{0:#,###,##0.##}")});
            this.colBeginQty.Visible = true;
            this.colBeginQty.VisibleIndex = 3;
            this.colBeginQty.Width = 140;
            // 
            // colSalesAmt
            // 
            this.colSalesAmt.Caption = "Phát sinh";
            this.colSalesAmt.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colSalesAmt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSalesAmt.FieldName = "AMOUNT";
            this.colSalesAmt.Name = "colSalesAmt";
            this.colSalesAmt.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "AMOUNT", "{0:N0}")});
            this.colSalesAmt.Visible = true;
            this.colSalesAmt.VisibleIndex = 4;
            this.colSalesAmt.Width = 140;
            // 
            // colSalesPaid
            // 
            this.colSalesPaid.Caption = "Thanh toán";
            this.colSalesPaid.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colSalesPaid.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSalesPaid.FieldName = "PAID";
            this.colSalesPaid.Name = "colSalesPaid";
            this.colSalesPaid.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PAID", "{0:#,###,##0.##}")});
            this.colSalesPaid.Visible = true;
            this.colSalesPaid.VisibleIndex = 5;
            this.colSalesPaid.Width = 140;
            // 
            // colSalesReturn
            // 
            this.colSalesReturn.Caption = "Trả hàng";
            this.colSalesReturn.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colSalesReturn.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSalesReturn.FieldName = "RETURN_AMOUNT";
            this.colSalesReturn.Name = "colSalesReturn";
            this.colSalesReturn.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "RETURN_AMOUNT", "{0:N0}")});
            this.colSalesReturn.Visible = true;
            this.colSalesReturn.VisibleIndex = 6;
            this.colSalesReturn.Width = 140;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Số điện thoại";
            this.gridColumn3.FieldName = "CUSTOMERPHONE";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 8;
            this.gridColumn3.Width = 130;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Địa chỉ";
            this.gridColumn4.FieldName = "CUSTOMERADDRESS";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 9;
            this.gridColumn4.Width = 250;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Mã số thuế";
            this.gridColumn5.FieldName = "CUSTOMERTAXID";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Width = 130;
            // 
            // colCusGroupCode
            // 
            this.colCusGroupCode.Caption = "Mã nhóm";
            this.colCusGroupCode.FieldName = "CUSTOMERGROUPCODE";
            this.colCusGroupCode.Name = "colCusGroupCode";
            this.colCusGroupCode.Width = 80;
            // 
            // colCusGroupName
            // 
            this.colCusGroupName.Caption = "Nhóm khách hàng";
            this.colCusGroupName.FieldName = "CUSTOMERGROUPNAME";
            this.colCusGroupName.Name = "colCusGroupName";
            this.colCusGroupName.Width = 120;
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
            this.repCheckbox});
            this.grdControlMain.Size = new System.Drawing.Size(1228, 577);
            this.grdControlMain.TabIndex = 1;
            this.grdControlMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdViewData});
            this.grdControlMain.DoubleClick += new System.EventHandler(this.GrdControlMain_DoubleClick);
            // 
            // mnuAction
            // 
            this.mnuAction.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuAction.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuItemDebtReport,
            this.mnuItemDebtValidationReport,
            this.toolStripSeparator1,
            this.mnuItemPaymentHistory,
            this.mnuItemDetail});
            this.mnuAction.Name = "mnuAction";
            this.mnuAction.Size = new System.Drawing.Size(261, 106);
            // 
            // mnuItemDebtValidationReport
            // 
            this.mnuItemDebtValidationReport.Image = global::ClinicManagement.DUI.Properties.Resources.CongNo16;
            this.mnuItemDebtValidationReport.Name = "mnuItemDebtValidationReport";
            this.mnuItemDebtValidationReport.Size = new System.Drawing.Size(260, 24);
            this.mnuItemDebtValidationReport.Text = "Sổ chi tiết công nợ";
            this.mnuItemDebtValidationReport.Click += new System.EventHandler(this.mnuItemDebtValidationReport_Click);
            // 
            // mnuItemDetail
            // 
            this.mnuItemDetail.Image = global::ClinicManagement.DUI.Properties.Resources.List_16;
            this.mnuItemDetail.Name = "mnuItemDetail";
            this.mnuItemDetail.Size = new System.Drawing.Size(260, 24);
            this.mnuItemDetail.Text = "Chi tiết mua hàng";
            this.mnuItemDetail.Click += new System.EventHandler(this.mnuItemDetail_Click);
            // 
            // mnuItemPaymentHistory
            // 
            this.mnuItemPaymentHistory.Image = global::ClinicManagement.DUI.Properties.Resources.report2_16x16;
            this.mnuItemPaymentHistory.Name = "mnuItemPaymentHistory";
            this.mnuItemPaymentHistory.Size = new System.Drawing.Size(260, 24);
            this.mnuItemPaymentHistory.Text = "Lịch sử thanh toán";
            this.mnuItemPaymentHistory.Click += new System.EventHandler(this.mnuItemPaymentHistory_Click);
            // 
            // splashScreenManager1
            // 
            this.splashScreenManager1.ClosingDelay = 500;
            // 
            // mnuItemDebtReport
            // 
            this.mnuItemDebtReport.Image = global::ClinicManagement.DUI.Properties.Resources.printernetwork_16x16;
            this.mnuItemDebtReport.Name = "mnuItemDebtReport";
            this.mnuItemDebtReport.Size = new System.Drawing.Size(260, 24);
            this.mnuItemDebtReport.Text = "Sổ chi tiết công nợ phải thu";
            this.mnuItemDebtReport.Click += new System.EventHandler(this.mnuItemDebtReport_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(257, 6);
            // 
            // frmSummaryDebtReport
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 647);
            this.Controls.Add(this.grdControlMain);
            this.Controls.Add(this.panelControl1);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmSummaryDebtReport";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmSummaryDebtReport_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSummaryDebtReport_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoIsCustomer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).EndInit();
            this.mnuAction.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnExportExcel;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Columns.GridColumn colEndDebt;
        private DevExpress.XtraGrid.Columns.GridColumn colCustomerName;
        private DevExpress.XtraGrid.Views.Grid.GridView grdViewData;
        private DevExpress.XtraGrid.GridControl grdControlMain;
        private DevExpress.XtraEditors.DateEdit dteToDate;
        private DevExpress.XtraEditors.DateEdit dteFromDate;
        private DevExpress.XtraGrid.Columns.GridColumn colBeginQty;
        private DevExpress.XtraGrid.Columns.GridColumn colSalesPaid;
        private DevExpress.XtraGrid.Columns.GridColumn colCustomerCode;
        private DevExpress.XtraGrid.Columns.GridColumn colNo;
        private DevExpress.XtraGrid.Columns.GridColumn colSalesAmt;
        private DevExpress.XtraGrid.Columns.GridColumn colCusGroupName;
        private DevExpress.XtraEditors.SimpleButton buttonPrint;
        private SYSCONTROL.CustomerControl customerControl1;
        private DevExpress.XtraEditors.LabelControl labelControl17;
        private System.Windows.Forms.ContextMenuStrip mnuAction;
        private System.Windows.Forms.ToolStripMenuItem mnuItemDebtValidationReport;
        private DevExpress.XtraGrid.Columns.GridColumn colSalesReturn;
        private System.Windows.Forms.ToolStripMenuItem mnuItemDetail;
        private DevExpress.XtraSplashScreen.SplashScreenManager splashScreenManager1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private System.Windows.Forms.ToolStripMenuItem mnuItemPaymentHistory;
        private DevExpress.XtraGrid.Columns.GridColumn colCusGroupCode;
        private DevExpress.XtraEditors.RadioGroup rdoIsCustomer;
        private System.Windows.Forms.ToolStripMenuItem mnuItemDebtReport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}
