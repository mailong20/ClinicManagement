namespace ClinicManagement.DUI.REPORTS.STOCK
{
    partial class frmOutStockReport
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
            this.btnExportExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.buttonPrint = new DevExpress.XtraEditors.SimpleButton();
            this.ucOutputType = new ClinicManagement.DUI.SYSCONTROL.OutputTypeControl();
            this.customerControl1 = new ClinicManagement.DUI.SYSCONTROL.CustomerControl();
            this.productSearchControl1 = new ClinicManagement.DUI.SEARCH.ProductSearchControl();
            this.ucStore = new ClinicManagement.DUI.SYSCONTROL.StoreControl();
            this.dteToDate = new DevExpress.XtraEditors.DateEdit();
            this.dteFromDate = new DevExpress.XtraEditors.DateEdit();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.grdSubGroup = new DevExpress.XtraGrid.GridControl();
            this.gridViewSubGroup = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.grdControlMain = new DevExpress.XtraGrid.GridControl();
            this.grdViewData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStoreName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSubGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn15 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQuantity = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotalAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSubGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSubGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            this.SuspendLayout();
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportExcel.Appearance.Options.UseFont = true;
            this.btnExportExcel.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.Excel_16;
            this.btnExportExcel.Location = new System.Drawing.Point(1204, 8);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(117, 32);
            this.btnExportExcel.TabIndex = 5;
            this.btnExportExcel.Text = "XUẤT EXCEL";
            this.btnExportExcel.Click += new System.EventHandler(this.BtnExportExcel_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Appearance.Options.UseFont = true;
            this.btnSearch.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.zoom_16x16;
            this.btnSearch.Location = new System.Drawing.Point(1081, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(117, 32);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "TÌM KIẾM";
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.buttonPrint);
            this.panelControl1.Controls.Add(this.ucOutputType);
            this.panelControl1.Controls.Add(this.customerControl1);
            this.panelControl1.Controls.Add(this.productSearchControl1);
            this.panelControl1.Controls.Add(this.ucStore);
            this.panelControl1.Controls.Add(this.dteToDate);
            this.panelControl1.Controls.Add(this.dteFromDate);
            this.panelControl1.Controls.Add(this.btnExportExcel);
            this.panelControl1.Controls.Add(this.btnSearch);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1362, 96);
            this.panelControl1.TabIndex = 0;
            // 
            // buttonPrint
            // 
            this.buttonPrint.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPrint.Appearance.Options.UseFont = true;
            this.buttonPrint.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.print_16x16;
            this.buttonPrint.Location = new System.Drawing.Point(1204, 47);
            this.buttonPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(117, 32);
            this.buttonPrint.TabIndex = 9;
            this.buttonPrint.Text = "IN BÁO CÁO";
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // ucOutputType
            // 
            this.ucOutputType.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucOutputType.Appearance.Options.UseFont = true;
            this.ucOutputType.IsMultiSelect = false;
            this.ucOutputType.Location = new System.Drawing.Point(19, 39);
            this.ucOutputType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucOutputType.Name = "ucOutputType";
            this.ucOutputType.OldOutputTypeID = -1;
            this.ucOutputType.OutputType = -1;
            this.ucOutputType.OutputTypeID = -1;
            this.ucOutputType.OutputTypeIDList = "";
            this.ucOutputType.OutputTypeName = "";
            this.ucOutputType.Size = new System.Drawing.Size(306, 25);
            this.ucOutputType.TabIndex = 8;
            this.ucOutputType.VoucherTypeID = -1;
            // 
            // customerControl1
            // 
            this.customerControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerControl1.Appearance.Options.UseFont = true;
            this.customerControl1.CustomerID = -1;
            this.customerControl1.CustomerName = null;
            this.customerControl1.IsCustomer = false;
            this.customerControl1.IsSupplier = false;
            this.customerControl1.Location = new System.Drawing.Point(599, 8);
            this.customerControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.customerControl1.Name = "customerControl1";
            this.customerControl1.objCustomer = null;
            this.customerControl1.Size = new System.Drawing.Size(464, 25);
            this.customerControl1.TabIndex = 7;
            // 
            // productSearchControl1
            // 
            this.productSearchControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productSearchControl1.Appearance.Options.UseFont = true;
            this.productSearchControl1.Location = new System.Drawing.Point(599, 39);
            this.productSearchControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.productSearchControl1.Name = "productSearchControl1";
            this.productSearchControl1.objProduct = null;
            this.productSearchControl1.ProductID = -1;
            this.productSearchControl1.Size = new System.Drawing.Size(464, 25);
            this.productSearchControl1.TabIndex = 3;
            // 
            // ucStore
            // 
            this.ucStore.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucStore.Appearance.Options.UseFont = true;
            this.ucStore.IsMultiSelect = false;
            this.ucStore.Location = new System.Drawing.Point(331, 8);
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
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 96);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.grdSubGroup);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.grdControlMain);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1362, 551);
            this.splitContainerControl1.SplitterPosition = 298;
            this.splitContainerControl1.TabIndex = 2;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // grdSubGroup
            // 
            this.grdSubGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSubGroup.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grdSubGroup.Location = new System.Drawing.Point(0, 0);
            this.grdSubGroup.MainView = this.gridViewSubGroup;
            this.grdSubGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grdSubGroup.Name = "grdSubGroup";
            this.grdSubGroup.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCheckEdit1});
            this.grdSubGroup.Size = new System.Drawing.Size(298, 551);
            this.grdSubGroup.TabIndex = 3;
            this.grdSubGroup.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewSubGroup});
            // 
            // gridViewSubGroup
            // 
            this.gridViewSubGroup.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewSubGroup.Appearance.FooterPanel.Options.UseFont = true;
            this.gridViewSubGroup.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewSubGroup.Appearance.GroupFooter.Options.UseFont = true;
            this.gridViewSubGroup.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewSubGroup.Appearance.GroupRow.Options.UseFont = true;
            this.gridViewSubGroup.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewSubGroup.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridViewSubGroup.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.gridViewSubGroup.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.gridViewSubGroup.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewSubGroup.Appearance.Row.Options.UseFont = true;
            this.gridViewSubGroup.ColumnPanelRowHeight = 50;
            this.gridViewSubGroup.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn7,
            this.gridColumn8});
            this.gridViewSubGroup.DetailHeight = 431;
            this.gridViewSubGroup.GridControl = this.grdSubGroup;
            this.gridViewSubGroup.Name = "gridViewSubGroup";
            this.gridViewSubGroup.OptionsBehavior.Editable = false;
            this.gridViewSubGroup.OptionsNavigation.UseTabKey = false;
            this.gridViewSubGroup.OptionsSelection.CheckBoxSelectorColumnWidth = 40;
            this.gridViewSubGroup.OptionsSelection.MultiSelect = true;
            this.gridViewSubGroup.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.gridViewSubGroup.OptionsView.ColumnAutoWidth = false;
            this.gridViewSubGroup.OptionsView.ShowAutoFilterRow = true;
            this.gridViewSubGroup.OptionsView.ShowFooter = true;
            this.gridViewSubGroup.RowHeight = 30;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "Mã";
            this.gridColumn7.FieldName = "SUBGROUPCODE";
            this.gridColumn7.Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left;
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "SubGroupID", "{0:N0}")});
            this.gridColumn7.Width = 80;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "Tên nhóm";
            this.gridColumn8.FieldName = "SUBGROUPNAME";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 1;
            this.gridColumn8.Width = 200;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // grdControlMain
            // 
            this.grdControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdControlMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grdControlMain.Location = new System.Drawing.Point(0, 0);
            this.grdControlMain.MainView = this.grdViewData;
            this.grdControlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grdControlMain.Name = "grdControlMain";
            this.grdControlMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repCheckbox});
            this.grdControlMain.Size = new System.Drawing.Size(1059, 551);
            this.grdControlMain.TabIndex = 2;
            this.grdControlMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdViewData});
            this.grdControlMain.DoubleClick += new System.EventHandler(this.GrdControlMain_DoubleClick);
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
            this.colStoreName,
            this.colSubGroupName,
            this.gridColumn1,
            this.gridColumn4,
            this.gridColumn9,
            this.gridColumn13,
            this.gridColumn14,
            this.gridColumn15,
            this.colQuantity,
            this.colPrice,
            this.colTotalAmount});
            this.grdViewData.DetailHeight = 431;
            this.grdViewData.GridControl = this.grdControlMain;
            this.grdViewData.GroupRowHeight = 30;
            this.grdViewData.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "QUANTITY", this.colQuantity, "{0:#,###,##0.##}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALAMOUNT", this.colTotalAmount, "{0:#,###,###,##0.##}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "PRODUCTID", this.colStoreName, "{0}")});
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
            // colStoreName
            // 
            this.colStoreName.Caption = "Kho/Chi nhánh";
            this.colStoreName.FieldName = "STORENAME";
            this.colStoreName.Name = "colStoreName";
            this.colStoreName.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "PRODUCTID", "{0}")});
            this.colStoreName.Width = 200;
            // 
            // colSubGroupName
            // 
            this.colSubGroupName.Caption = "Nhóm hàng";
            this.colSubGroupName.FieldName = "SUBGROUPNAME";
            this.colSubGroupName.Name = "colSubGroupName";
            this.colSubGroupName.Visible = true;
            this.colSubGroupName.VisibleIndex = 1;
            this.colSubGroupName.Width = 180;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Ngày lập";
            this.gridColumn1.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn1.FieldName = "INPUTDATE";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Width = 140;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Tên khách hàng";
            this.gridColumn4.FieldName = "CUSTOMERNAME";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Width = 250;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "Số điện thoại";
            this.gridColumn9.FieldName = "CUSTOMERPHONE";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Width = 120;
            // 
            // gridColumn13
            // 
            this.gridColumn13.Caption = "Mã sản phẩm";
            this.gridColumn13.FieldName = "PRODUCTCODE";
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.Visible = true;
            this.gridColumn13.VisibleIndex = 2;
            this.gridColumn13.Width = 120;
            // 
            // gridColumn14
            // 
            this.gridColumn14.Caption = "Tên sản phẩm";
            this.gridColumn14.FieldName = "PRODUCTNAME";
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.Visible = true;
            this.gridColumn14.VisibleIndex = 3;
            this.gridColumn14.Width = 250;
            // 
            // gridColumn15
            // 
            this.gridColumn15.Caption = "ĐVT";
            this.gridColumn15.FieldName = "QUANTITYUNITNAME";
            this.gridColumn15.Name = "gridColumn15";
            this.gridColumn15.Visible = true;
            this.gridColumn15.VisibleIndex = 4;
            // 
            // colQuantity
            // 
            this.colQuantity.Caption = "Số lượng";
            this.colQuantity.DisplayFormat.FormatString = "#,##0.####";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colQuantity.FieldName = "QUANTITY";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "QUANTITY", "{0:#,##0.####}")});
            this.colQuantity.Visible = true;
            this.colQuantity.VisibleIndex = 5;
            this.colQuantity.Width = 80;
            // 
            // colPrice
            // 
            this.colPrice.Caption = "Đơn giá";
            this.colPrice.DisplayFormat.FormatString = "#,###,###,##0.##";
            this.colPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrice.FieldName = "PRICE";
            this.colPrice.Name = "colPrice";
            this.colPrice.Visible = true;
            this.colPrice.VisibleIndex = 6;
            this.colPrice.Width = 120;
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.Caption = "Thành tiền";
            this.colTotalAmount.DisplayFormat.FormatString = "#,###,###,##0.##";
            this.colTotalAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTotalAmount.FieldName = "TOTALAMOUNT";
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALAMOUNT", "{0:N0}")});
            this.colTotalAmount.Visible = true;
            this.colTotalAmount.VisibleIndex = 7;
            this.colTotalAmount.Width = 150;
            // 
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
            // 
            // frmOutStockReport
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 647);
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.panelControl1);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmOutStockReport";
            this.ShowIcon = false;
            this.Text = "Báo cáo xuất hàng";
            this.Load += new System.EventHandler(this.frmOutStockReport_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmOutStockReport_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSubGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSubGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnExportExcel;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.DateEdit dteToDate;
        private DevExpress.XtraEditors.DateEdit dteFromDate;
        private SYSCONTROL.StoreControl ucStore;
        private SEARCH.ProductSearchControl productSearchControl1;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraGrid.GridControl grdSubGroup;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSubGroup;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private SYSCONTROL.CustomerControl customerControl1;
        private DevExpress.XtraGrid.GridControl grdControlMain;
        private DevExpress.XtraGrid.Views.Grid.GridView grdViewData;
        private DevExpress.XtraGrid.Columns.GridColumn colNo;
        private DevExpress.XtraGrid.Columns.GridColumn colSubGroupName;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn15;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantity;
        private DevExpress.XtraGrid.Columns.GridColumn colPrice;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colStoreName;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private SYSCONTROL.OutputTypeControl ucOutputType;
        private DevExpress.XtraEditors.SimpleButton buttonPrint;
    }
}
