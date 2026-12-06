namespace ClinicManagement.DUI.REPORTS.SALES
{
    partial class frmSalesOfCustomerReport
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
            DevExpress.XtraCharts.ChartTitle chartTitle1 = new DevExpress.XtraCharts.ChartTitle();
            this.btnExportExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.customerGroupControl1 = new ClinicManagement.DUI.SYSCONTROL.CustomerGroupControl();
            this.comboTimes = new DevExpress.XtraEditors.ComboBoxEdit();
            this.buttonPrint = new DevExpress.XtraEditors.SimpleButton();
            this.ucStore = new ClinicManagement.DUI.SYSCONTROL.StoreControl();
            this.dteToDate = new DevExpress.XtraEditors.DateEdit();
            this.dteFromDate = new DevExpress.XtraEditors.DateEdit();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.grdViewData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCustomerGroupCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCustomerGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUserName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFullName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colVoucherDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colOrderCount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRevenue = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdControlMain = new DevExpress.XtraGrid.GridControl();
            this.mnuAction = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.chartControl1 = new DevExpress.XtraCharts.ChartControl();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.rdoObjectView = new DevExpress.XtraEditors.RadioGroup();
            this.rdoViewObject = new DevExpress.XtraEditors.RadioGroup();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comboTimes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoObjectView.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoViewObject.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportExcel.Appearance.Options.UseFont = true;
            this.btnExportExcel.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.Excel_16;
            this.btnExportExcel.Location = new System.Drawing.Point(808, 36);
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
            this.btnSearch.Location = new System.Drawing.Point(685, 36);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(117, 32);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "TÌM KIẾM";
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.rdoViewObject);
            this.panelControl1.Controls.Add(this.customerGroupControl1);
            this.panelControl1.Controls.Add(this.comboTimes);
            this.panelControl1.Controls.Add(this.buttonPrint);
            this.panelControl1.Controls.Add(this.ucStore);
            this.panelControl1.Controls.Add(this.dteToDate);
            this.panelControl1.Controls.Add(this.dteFromDate);
            this.panelControl1.Controls.Add(this.btnExportExcel);
            this.panelControl1.Controls.Add(this.btnSearch);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1228, 80);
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
            this.customerGroupControl1.Location = new System.Drawing.Point(334, 43);
            this.customerGroupControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.customerGroupControl1.Name = "customerGroupControl1";
            this.customerGroupControl1.OldCustomerGroupID = -1;
            this.customerGroupControl1.Size = new System.Drawing.Size(345, 25);
            this.customerGroupControl1.TabIndex = 4;
            // 
            // comboTimes
            // 
            this.comboTimes.Location = new System.Drawing.Point(19, 12);
            this.comboTimes.Name = "comboTimes";
            this.comboTimes.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboTimes.Properties.Appearance.Options.UseFont = true;
            this.comboTimes.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboTimes.Properties.Items.AddRange(new object[] {
            "Ngày",
            "Tháng",
            "Năm"});
            this.comboTimes.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.comboTimes.Size = new System.Drawing.Size(80, 24);
            this.comboTimes.TabIndex = 0;
            this.comboTimes.SelectedIndexChanged += new System.EventHandler(this.comboTimes_SelectedIndexChanged);
            // 
            // buttonPrint
            // 
            this.buttonPrint.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPrint.Appearance.Options.UseFont = true;
            this.buttonPrint.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.print_16x16;
            this.buttonPrint.Location = new System.Drawing.Point(931, 36);
            this.buttonPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(117, 32);
            this.buttonPrint.TabIndex = 7;
            this.buttonPrint.Text = "IN BÁO CÁO";
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // ucStore
            // 
            this.ucStore.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucStore.Appearance.Options.UseFont = true;
            this.ucStore.IsMultiSelect = false;
            this.ucStore.Location = new System.Drawing.Point(19, 43);
            this.ucStore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucStore.Name = "ucStore";
            this.ucStore.objStore = null;
            this.ucStore.OldStoreID = -1;
            this.ucStore.Size = new System.Drawing.Size(308, 25);
            this.ucStore.StoreID = -1;
            this.ucStore.StoreIDList = null;
            this.ucStore.StoreName = null;
            this.ucStore.TabIndex = 3;
            // 
            // dteToDate
            // 
            this.dteToDate.EditValue = null;
            this.dteToDate.Location = new System.Drawing.Point(217, 12);
            this.dteToDate.Name = "dteToDate";
            this.dteToDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteToDate.Properties.Appearance.Options.UseFont = true;
            this.dteToDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteToDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteToDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dteToDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteToDate.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dteToDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteToDate.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dteToDate.Size = new System.Drawing.Size(110, 24);
            this.dteToDate.TabIndex = 2;
            // 
            // dteFromDate
            // 
            this.dteFromDate.EditValue = null;
            this.dteFromDate.Location = new System.Drawing.Point(105, 12);
            this.dteFromDate.Name = "dteFromDate";
            this.dteFromDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteFromDate.Properties.Appearance.Options.UseFont = true;
            this.dteFromDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteFromDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteFromDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dteFromDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteFromDate.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dteFromDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteFromDate.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dteFromDate.Size = new System.Drawing.Size(110, 24);
            this.dteFromDate.TabIndex = 1;
            // 
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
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
            this.colCustomerGroupCode,
            this.colCustomerGroupName,
            this.colUserName,
            this.colFullName,
            this.colVoucherDate,
            this.colOrderCount,
            this.colRevenue});
            this.grdViewData.DetailHeight = 431;
            this.grdViewData.GridControl = this.grdControlMain;
            this.grdViewData.GroupFormat = "{1}";
            this.grdViewData.GroupRowHeight = 30;
            this.grdViewData.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALAMOUNT", this.colRevenue, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "VOUCHERDATE", this.colVoucherDate, "{0}")});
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
            // colCustomerGroupCode
            // 
            this.colCustomerGroupCode.Caption = "Mã nhóm";
            this.colCustomerGroupCode.FieldName = "CUSTOMERGROUPCODE";
            this.colCustomerGroupCode.Name = "colCustomerGroupCode";
            // 
            // colCustomerGroupName
            // 
            this.colCustomerGroupName.Caption = "Nhóm";
            this.colCustomerGroupName.FieldName = "CUSTOMERGROUPNAME";
            this.colCustomerGroupName.Name = "colCustomerGroupName";
            this.colCustomerGroupName.Visible = true;
            this.colCustomerGroupName.VisibleIndex = 1;
            this.colCustomerGroupName.Width = 100;
            // 
            // colUserName
            // 
            this.colUserName.Caption = "Mã KH";
            this.colUserName.FieldName = "CUSTOMERCODE";
            this.colUserName.Name = "colUserName";
            this.colUserName.Visible = true;
            this.colUserName.VisibleIndex = 2;
            this.colUserName.Width = 80;
            // 
            // colFullName
            // 
            this.colFullName.Caption = "Tên khách hàng";
            this.colFullName.FieldName = "CUSTOMERNAME";
            this.colFullName.Name = "colFullName";
            this.colFullName.Visible = true;
            this.colFullName.VisibleIndex = 3;
            this.colFullName.Width = 250;
            // 
            // colVoucherDate
            // 
            this.colVoucherDate.Caption = "Thời Gian";
            this.colVoucherDate.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.colVoucherDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colVoucherDate.FieldName = "VOUCHERDATE";
            this.colVoucherDate.Name = "colVoucherDate";
            this.colVoucherDate.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "CUSTOMERCODE", "{0}")});
            this.colVoucherDate.Width = 200;
            // 
            // colOrderCount
            // 
            this.colOrderCount.Caption = "Số Đơn";
            this.colOrderCount.DisplayFormat.FormatString = "N0";
            this.colOrderCount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colOrderCount.FieldName = "ORDERCOUNT";
            this.colOrderCount.Name = "colOrderCount";
            this.colOrderCount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ORDERCOUNT", "{0:N0}")});
            this.colOrderCount.Visible = true;
            this.colOrderCount.VisibleIndex = 4;
            this.colOrderCount.Width = 70;
            // 
            // colRevenue
            // 
            this.colRevenue.Caption = "Doanh Số";
            this.colRevenue.DisplayFormat.FormatString = "#,##0.##;(#,##0.##);\'\'";
            this.colRevenue.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colRevenue.FieldName = "TOTALAMOUNT";
            this.colRevenue.Name = "colRevenue";
            this.colRevenue.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALAMOUNT", "{0:#,###,##0.##}")});
            this.colRevenue.Visible = true;
            this.colRevenue.VisibleIndex = 5;
            this.colRevenue.Width = 150;
            // 
            // grdControlMain
            // 
            this.grdControlMain.ContextMenuStrip = this.mnuAction;
            this.grdControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdControlMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grdControlMain.Location = new System.Drawing.Point(0, 0);
            this.grdControlMain.MainView = this.grdViewData;
            this.grdControlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grdControlMain.Name = "grdControlMain";
            this.grdControlMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repCheckbox});
            this.grdControlMain.Size = new System.Drawing.Size(680, 567);
            this.grdControlMain.TabIndex = 0;
            this.grdControlMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdViewData});
            this.grdControlMain.DoubleClick += new System.EventHandler(this.GrdControlMain_DoubleClick);
            // 
            // mnuAction
            // 
            this.mnuAction.Name = "mnuAction";
            this.mnuAction.Size = new System.Drawing.Size(61, 4);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 80);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.grdControlMain);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.chartControl1);
            this.splitContainerControl1.Panel2.Controls.Add(this.panelControl2);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1228, 567);
            this.splitContainerControl1.SplitterPosition = 680;
            this.splitContainerControl1.TabIndex = 1;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // chartControl1
            // 
            this.chartControl1.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.True;
            this.chartControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartControl1.Legend.Name = "Default Legend";
            this.chartControl1.Location = new System.Drawing.Point(0, 38);
            this.chartControl1.Name = "chartControl1";
            this.chartControl1.SeriesSerializable = new DevExpress.XtraCharts.Series[0];
            this.chartControl1.Size = new System.Drawing.Size(543, 529);
            this.chartControl1.TabIndex = 0;
            chartTitle1.Text = "DOANH SỐ KHÁCH HÀNG";
            this.chartControl1.Titles.AddRange(new DevExpress.XtraCharts.ChartTitle[] {
            chartTitle1});
            // 
            // panelControl2
            // 
            this.panelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl2.Controls.Add(this.rdoObjectView);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl2.Location = new System.Drawing.Point(0, 0);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(543, 38);
            this.panelControl2.TabIndex = 0;
            // 
            // rdoObjectView
            // 
            this.rdoObjectView.Dock = System.Windows.Forms.DockStyle.Left;
            this.rdoObjectView.Location = new System.Drawing.Point(0, 0);
            this.rdoObjectView.Name = "rdoObjectView";
            this.rdoObjectView.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.rdoObjectView.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoObjectView.Properties.Appearance.Options.UseBackColor = true;
            this.rdoObjectView.Properties.Appearance.Options.UseFont = true;
            this.rdoObjectView.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Tổng hợp     "),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Nhóm sản phẩm     "),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Thời gian     ")});
            this.rdoObjectView.Properties.ItemsLayout = DevExpress.XtraEditors.RadioGroupItemsLayout.Flow;
            this.rdoObjectView.Size = new System.Drawing.Size(409, 38);
            this.rdoObjectView.TabIndex = 1;
            this.rdoObjectView.SelectedIndexChanged += new System.EventHandler(this.rdoObjectView_SelectedIndexChanged);
            // 
            // rdoViewObject
            // 
            this.rdoViewObject.Location = new System.Drawing.Point(333, 11);
            this.rdoViewObject.Name = "rdoViewObject";
            this.rdoViewObject.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.rdoViewObject.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoViewObject.Properties.Appearance.Options.UseBackColor = true;
            this.rdoViewObject.Properties.Appearance.Options.UseFont = true;
            this.rdoViewObject.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.rdoViewObject.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Từng khách hàng     "),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Nhóm khách hàng")});
            this.rdoViewObject.Properties.ItemsLayout = DevExpress.XtraEditors.RadioGroupItemsLayout.Flow;
            this.rdoViewObject.Size = new System.Drawing.Size(346, 25);
            this.rdoViewObject.TabIndex = 8;
            // 
            // frmSalesOfCustomerReport
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 647);
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.panelControl1);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmSalesOfCustomerReport";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmSalesOfCustomerReport_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSalesOfCustomerReport_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.comboTimes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.rdoObjectView.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoViewObject.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnExportExcel;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Views.Grid.GridView grdViewData;
        private DevExpress.XtraGrid.GridControl grdControlMain;
        private DevExpress.XtraEditors.DateEdit dteToDate;
        private DevExpress.XtraEditors.DateEdit dteFromDate;
        private DevExpress.XtraGrid.Columns.GridColumn colRevenue;
        private DevExpress.XtraGrid.Columns.GridColumn colVoucherDate;
        private DevExpress.XtraGrid.Columns.GridColumn colNo;
        private SYSCONTROL.StoreControl ucStore;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraEditors.SimpleButton buttonPrint;
        private System.Windows.Forms.ContextMenuStrip mnuAction;
        private DevExpress.XtraEditors.ComboBoxEdit comboTimes;
        private DevExpress.XtraCharts.ChartControl chartControl1;
        private DevExpress.XtraGrid.Columns.GridColumn colCustomerGroupName;
        private DevExpress.XtraGrid.Columns.GridColumn colUserName;
        private DevExpress.XtraGrid.Columns.GridColumn colFullName;
        private DevExpress.XtraGrid.Columns.GridColumn colCustomerGroupCode;
        private DevExpress.XtraGrid.Columns.GridColumn colOrderCount;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.RadioGroup rdoObjectView;
        private SYSCONTROL.CustomerGroupControl customerGroupControl1;
        private DevExpress.XtraEditors.RadioGroup rdoViewObject;
    }
}
