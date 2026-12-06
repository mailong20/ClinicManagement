namespace ClinicManagement.DUI.REPORTS.STOCK
{
    partial class frmSummaryStockReport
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
            DevExpress.XtraGrid.GridFormatRule gridFormatRule1 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleValue formatConditionRuleValue1 = new DevExpress.XtraEditors.FormatConditionRuleValue();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule2 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleValue formatConditionRuleValue2 = new DevExpress.XtraEditors.FormatConditionRuleValue();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSummaryStockReport));
            this.btnExportExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.buttonPrint = new DevExpress.XtraEditors.SimpleButton();
            this.productSearchControl1 = new ClinicManagement.DUI.SEARCH.ProductSearchControl();
            this.ucStore = new ClinicManagement.DUI.SYSCONTROL.StoreControl();
            this.dteToDate = new DevExpress.XtraEditors.DateEdit();
            this.dteFromDate = new DevExpress.XtraEditors.DateEdit();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colEndQty = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdViewData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBeginQty = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBeginAmt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colInputQty = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colInputAmt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colOutputQty = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colOutputAmt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEndAmt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdControlMain = new DevExpress.XtraGrid.GridControl();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.grdSubGroup = new DevExpress.XtraGrid.GridControl();
            this.gridViewSubGroup = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.splitContainerControl2 = new DevExpress.XtraEditors.SplitContainerControl();
            this.grdCategory = new DevExpress.XtraGrid.GridControl();
            this.gridViewCategory = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn17 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn18 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn19 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.gridColumn20 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn21 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn22 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn23 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn24 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn31 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn34 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSubGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSubGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).BeginInit();
            this.splitContainerControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdCategory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewCategory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit2)).BeginInit();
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
            this.btnExportExcel.TabIndex = 5;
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
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "TÌM KIẾM";
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.buttonPrint);
            this.panelControl1.Controls.Add(this.productSearchControl1);
            this.panelControl1.Controls.Add(this.ucStore);
            this.panelControl1.Controls.Add(this.dteToDate);
            this.panelControl1.Controls.Add(this.dteFromDate);
            this.panelControl1.Controls.Add(this.btnExportExcel);
            this.panelControl1.Controls.Add(this.btnSearch);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1067, 70);
            this.panelControl1.TabIndex = 0;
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
            this.buttonPrint.TabIndex = 10;
            this.buttonPrint.Text = "IN BÁO CÁO";
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // productSearchControl1
            // 
            this.productSearchControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productSearchControl1.Appearance.Options.UseFont = true;
            this.productSearchControl1.Location = new System.Drawing.Point(19, 39);
            this.productSearchControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.productSearchControl1.Name = "productSearchControl1";
            this.productSearchControl1.objProduct = null;
            this.productSearchControl1.ProductID = -1;
            this.productSearchControl1.Size = new System.Drawing.Size(574, 25);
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
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
            // 
            // colEndQty
            // 
            this.colEndQty.Caption = "Tồn cuối kỳ";
            this.colEndQty.DisplayFormat.FormatString = "#,###,##0.##";
            this.colEndQty.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colEndQty.FieldName = "END_QUANTITY";
            this.colEndQty.Name = "colEndQty";
            this.colEndQty.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "END_QUANTITY", "{0:#,###,##0.##}")});
            this.colEndQty.Visible = true;
            this.colEndQty.VisibleIndex = 10;
            this.colEndQty.Width = 100;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "ĐVT";
            this.gridColumn2.FieldName = "QUANTITYUNITNAME";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 3;
            this.gridColumn2.Width = 60;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Tên hàng hóa, dịch vụ";
            this.gridColumn1.FieldName = "PRODUCTNAME";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 2;
            this.gridColumn1.Width = 250;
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
            this.colProductCode,
            this.gridColumn1,
            this.gridColumn2,
            this.colBeginQty,
            this.colBeginAmt,
            this.colInputQty,
            this.colInputAmt,
            this.colOutputQty,
            this.colOutputAmt,
            this.colEndQty,
            this.colEndAmt,
            this.gridColumn10,
            this.gridColumn3});
            this.grdViewData.DetailHeight = 431;
            gridFormatRule1.ApplyToRow = true;
            gridFormatRule1.Name = "Format_MinQty";
            formatConditionRuleValue1.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            formatConditionRuleValue1.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            formatConditionRuleValue1.Appearance.Options.UseBackColor = true;
            formatConditionRuleValue1.Condition = DevExpress.XtraEditors.FormatCondition.Expression;
            formatConditionRuleValue1.Expression = "[END_QUANTITY]<=[MINQUANTITYINSTOCK]";
            gridFormatRule1.Rule = formatConditionRuleValue1;
            gridFormatRule2.ApplyToRow = true;
            gridFormatRule2.Name = "Format_OutStock";
            formatConditionRuleValue2.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            formatConditionRuleValue2.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            formatConditionRuleValue2.Appearance.Options.UseBackColor = true;
            formatConditionRuleValue2.Condition = DevExpress.XtraEditors.FormatCondition.Expression;
            formatConditionRuleValue2.Expression = "[END_QUANTITY] < 0";
            gridFormatRule2.Rule = formatConditionRuleValue2;
            this.grdViewData.FormatRules.Add(gridFormatRule1);
            this.grdViewData.FormatRules.Add(gridFormatRule2);
            this.grdViewData.GridControl = this.grdControlMain;
            this.grdViewData.GroupRowHeight = 30;
            this.grdViewData.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BEGIN_QUANTITY", this.colBeginQty, "{0:#,##0.####}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BEGIN_AMOUNT", this.colBeginAmt, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "INPUT_QUANTITY", this.colInputQty, "{0:#,##0.####}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "INPUT_AMOUNT", this.colInputAmt, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "OUTPUT_QUANTITY", this.colOutputQty, "{0:#,##0.####}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "OUTPUT_AMOUNT", this.colOutputAmt, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "END_QUANTITY", this.colEndQty, "{0:#,###,##0.##}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "END_AMOUNT", this.colEndAmt, "{0:N0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "PRODUCTCODE", this.colProductCode, "{0}")});
            this.grdViewData.Name = "grdViewData";
            this.grdViewData.OptionsBehavior.AutoExpandAllGroups = true;
            this.grdViewData.OptionsBehavior.Editable = false;
            this.grdViewData.OptionsNavigation.UseTabKey = false;
            this.grdViewData.OptionsPrint.RtfReportHeader = resources.GetString("grdViewData.OptionsPrint.RtfReportHeader");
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
            // colProductCode
            // 
            this.colProductCode.Caption = "Mã hàng hóa";
            this.colProductCode.FieldName = "PRODUCTCODE";
            this.colProductCode.Name = "colProductCode";
            this.colProductCode.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "PRODUCTCODE", "{0}")});
            this.colProductCode.Visible = true;
            this.colProductCode.VisibleIndex = 1;
            this.colProductCode.Width = 130;
            // 
            // colBeginQty
            // 
            this.colBeginQty.Caption = "Tồn đầu kỳ";
            this.colBeginQty.DisplayFormat.FormatString = "#,##0.####;-#,##0.####;\'\'";
            this.colBeginQty.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBeginQty.FieldName = "BEGIN_QUANTITY";
            this.colBeginQty.Name = "colBeginQty";
            this.colBeginQty.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BEGIN_QUANTITY", "{0:#,###,##0.##}")});
            this.colBeginQty.Visible = true;
            this.colBeginQty.VisibleIndex = 4;
            this.colBeginQty.Width = 80;
            // 
            // colBeginAmt
            // 
            this.colBeginAmt.Caption = "Giá trị";
            this.colBeginAmt.DisplayFormat.FormatString = "N0";
            this.colBeginAmt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBeginAmt.FieldName = "BEGIN_AMOUNT";
            this.colBeginAmt.Name = "colBeginAmt";
            this.colBeginAmt.OptionsColumn.ShowInCustomizationForm = false;
            this.colBeginAmt.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BEGIN_AMOUNT", "{0:N0}")});
            this.colBeginAmt.Visible = true;
            this.colBeginAmt.VisibleIndex = 5;
            this.colBeginAmt.Width = 120;
            // 
            // colInputQty
            // 
            this.colInputQty.Caption = "Số lượng nhập";
            this.colInputQty.DisplayFormat.FormatString = "#,##0.####;-#,##0.####;\'\'";
            this.colInputQty.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colInputQty.FieldName = "INPUT_QUANTITY";
            this.colInputQty.Name = "colInputQty";
            this.colInputQty.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "INPUT_QUANTITY", "{0:#,##0.####}")});
            this.colInputQty.Visible = true;
            this.colInputQty.VisibleIndex = 6;
            this.colInputQty.Width = 80;
            // 
            // colInputAmt
            // 
            this.colInputAmt.Caption = "Giá trị";
            this.colInputAmt.DisplayFormat.FormatString = "N0";
            this.colInputAmt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colInputAmt.FieldName = "INPUT_AMOUNT";
            this.colInputAmt.Name = "colInputAmt";
            this.colInputAmt.OptionsColumn.ShowInCustomizationForm = false;
            this.colInputAmt.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "INPUT_AMOUNT", "{0:N0}")});
            this.colInputAmt.Visible = true;
            this.colInputAmt.VisibleIndex = 7;
            this.colInputAmt.Width = 120;
            // 
            // colOutputQty
            // 
            this.colOutputQty.Caption = "Số lượng xuất";
            this.colOutputQty.DisplayFormat.FormatString = "#,##0.####;-#,##0.####;\'\'";
            this.colOutputQty.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colOutputQty.FieldName = "OUTPUT_QUANTITY";
            this.colOutputQty.Name = "colOutputQty";
            this.colOutputQty.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "OUTPUT_QUANTITY", "{0:#,##0.####}")});
            this.colOutputQty.Visible = true;
            this.colOutputQty.VisibleIndex = 8;
            this.colOutputQty.Width = 100;
            // 
            // colOutputAmt
            // 
            this.colOutputAmt.Caption = "Giá trị";
            this.colOutputAmt.DisplayFormat.FormatString = "N0";
            this.colOutputAmt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colOutputAmt.FieldName = "OUTPUT_AMOUNT";
            this.colOutputAmt.Name = "colOutputAmt";
            this.colOutputAmt.OptionsColumn.ShowInCustomizationForm = false;
            this.colOutputAmt.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "OUTPUT_AMOUNT", "{0:N0}")});
            this.colOutputAmt.Visible = true;
            this.colOutputAmt.VisibleIndex = 9;
            this.colOutputAmt.Width = 120;
            // 
            // colEndAmt
            // 
            this.colEndAmt.Caption = "Giá trị";
            this.colEndAmt.DisplayFormat.FormatString = "N0";
            this.colEndAmt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colEndAmt.FieldName = "END_AMOUNT";
            this.colEndAmt.Name = "colEndAmt";
            this.colEndAmt.OptionsColumn.ShowInCustomizationForm = false;
            this.colEndAmt.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "END_AMOUNT", "{0:N0}")});
            this.colEndAmt.Visible = true;
            this.colEndAmt.VisibleIndex = 11;
            this.colEndAmt.Width = 120;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "Nhóm hàng hóa";
            this.gridColumn10.FieldName = "SUBGROUPNAME";
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.Width = 120;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Tồn tối thiểu";
            this.gridColumn3.DisplayFormat.FormatString = "#,##0.##";
            this.gridColumn3.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn3.FieldName = "MINQUANTITYINSTOCK";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Width = 90;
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
            this.grdControlMain.Size = new System.Drawing.Size(509, 577);
            this.grdControlMain.TabIndex = 1;
            this.grdControlMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdViewData});
            this.grdControlMain.DoubleClick += new System.EventHandler(this.GrdControlMain_DoubleClick);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.grdSubGroup);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.grdControlMain);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(812, 577);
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
            this.grdSubGroup.Size = new System.Drawing.Size(298, 577);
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
            this.gridColumn8.Caption = "Nhóm hàng";
            this.gridColumn8.FieldName = "SUBGROUPNAME";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "SUBGROUPID", "{0:N0}")});
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 1;
            this.gridColumn8.Width = 200;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // splitContainerControl2
            // 
            this.splitContainerControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl2.Location = new System.Drawing.Point(0, 70);
            this.splitContainerControl2.Name = "splitContainerControl2";
            this.splitContainerControl2.Panel1.Controls.Add(this.grdCategory);
            this.splitContainerControl2.Panel1.Text = "Panel1";
            this.splitContainerControl2.Panel2.Controls.Add(this.splitContainerControl1);
            this.splitContainerControl2.Panel2.Text = "Panel2";
            this.splitContainerControl2.Size = new System.Drawing.Size(1067, 577);
            this.splitContainerControl2.SplitterPosition = 250;
            this.splitContainerControl2.TabIndex = 4;
            this.splitContainerControl2.Text = "splitContainerControl2";
            // 
            // grdCategory
            // 
            this.grdCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdCategory.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grdCategory.Location = new System.Drawing.Point(0, 0);
            this.grdCategory.MainView = this.gridViewCategory;
            this.grdCategory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grdCategory.Name = "grdCategory";
            this.grdCategory.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCheckEdit2});
            this.grdCategory.Size = new System.Drawing.Size(250, 577);
            this.grdCategory.TabIndex = 4;
            this.grdCategory.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewCategory});
            // 
            // gridViewCategory
            // 
            this.gridViewCategory.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewCategory.Appearance.FooterPanel.Options.UseFont = true;
            this.gridViewCategory.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewCategory.Appearance.GroupFooter.Options.UseFont = true;
            this.gridViewCategory.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewCategory.Appearance.GroupRow.Options.UseFont = true;
            this.gridViewCategory.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewCategory.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridViewCategory.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.gridViewCategory.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.gridViewCategory.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewCategory.Appearance.Row.Options.UseFont = true;
            this.gridViewCategory.ColumnPanelRowHeight = 50;
            this.gridViewCategory.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn17,
            this.gridColumn18,
            this.gridColumn19,
            this.gridColumn20,
            this.gridColumn21,
            this.gridColumn22,
            this.gridColumn23,
            this.gridColumn24,
            this.gridColumn31,
            this.gridColumn34});
            this.gridViewCategory.DetailHeight = 431;
            this.gridViewCategory.GridControl = this.grdCategory;
            this.gridViewCategory.Name = "gridViewCategory";
            this.gridViewCategory.OptionsBehavior.Editable = false;
            this.gridViewCategory.OptionsNavigation.UseTabKey = false;
            this.gridViewCategory.OptionsView.ColumnAutoWidth = false;
            this.gridViewCategory.OptionsView.ShowAutoFilterRow = true;
            this.gridViewCategory.OptionsView.ShowFooter = true;
            this.gridViewCategory.RowHeight = 30;
            this.gridViewCategory.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridViewCategory_FocusedRowChanged);
            // 
            // gridColumn17
            // 
            this.gridColumn17.Caption = "Mã";
            this.gridColumn17.FieldName = "CATEGORYCODE";
            this.gridColumn17.Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left;
            this.gridColumn17.Name = "gridColumn17";
            this.gridColumn17.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "CATEGORYID", "{0:N0}")});
            this.gridColumn17.Width = 80;
            // 
            // gridColumn18
            // 
            this.gridColumn18.Caption = "Ngành hàng";
            this.gridColumn18.FieldName = "CATEGORYNAME";
            this.gridColumn18.Name = "gridColumn18";
            this.gridColumn18.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "CATEGORYID", "{0:N0}")});
            this.gridColumn18.Visible = true;
            this.gridColumn18.VisibleIndex = 0;
            this.gridColumn18.Width = 270;
            // 
            // gridColumn19
            // 
            this.gridColumn19.Caption = "Kích hoạt";
            this.gridColumn19.ColumnEdit = this.repositoryItemCheckEdit2;
            this.gridColumn19.FieldName = "ISACTIVE";
            this.gridColumn19.Name = "gridColumn19";
            this.gridColumn19.Visible = true;
            this.gridColumn19.VisibleIndex = 1;
            this.gridColumn19.Width = 80;
            // 
            // repositoryItemCheckEdit2
            // 
            this.repositoryItemCheckEdit2.AutoHeight = false;
            this.repositoryItemCheckEdit2.Name = "repositoryItemCheckEdit2";
            // 
            // gridColumn20
            // 
            this.gridColumn20.Caption = "Mô tả";
            this.gridColumn20.FieldName = "DESCRIPTION";
            this.gridColumn20.Name = "gridColumn20";
            this.gridColumn20.Visible = true;
            this.gridColumn20.VisibleIndex = 2;
            this.gridColumn20.Width = 200;
            // 
            // gridColumn21
            // 
            this.gridColumn21.Caption = "Người tạo";
            this.gridColumn21.FieldName = "CREATEDUSERNAME";
            this.gridColumn21.Name = "gridColumn21";
            this.gridColumn21.Visible = true;
            this.gridColumn21.VisibleIndex = 3;
            this.gridColumn21.Width = 180;
            // 
            // gridColumn22
            // 
            this.gridColumn22.Caption = "Ngày tạo";
            this.gridColumn22.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn22.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn22.FieldName = "CREATEDDATE";
            this.gridColumn22.Name = "gridColumn22";
            this.gridColumn22.Visible = true;
            this.gridColumn22.VisibleIndex = 4;
            this.gridColumn22.Width = 140;
            // 
            // gridColumn23
            // 
            this.gridColumn23.Caption = "Người cập nhật";
            this.gridColumn23.FieldName = "UPDATEDUSERNAME";
            this.gridColumn23.Name = "gridColumn23";
            this.gridColumn23.Visible = true;
            this.gridColumn23.VisibleIndex = 5;
            this.gridColumn23.Width = 180;
            // 
            // gridColumn24
            // 
            this.gridColumn24.Caption = "Ngày cập nhật";
            this.gridColumn24.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn24.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn24.FieldName = "UPDATEDDATE";
            this.gridColumn24.Name = "gridColumn24";
            this.gridColumn24.Visible = true;
            this.gridColumn24.VisibleIndex = 6;
            this.gridColumn24.Width = 140;
            // 
            // gridColumn31
            // 
            this.gridColumn31.Caption = "Người hủy";
            this.gridColumn31.FieldName = "DELETEDUSERNAME";
            this.gridColumn31.Name = "gridColumn31";
            this.gridColumn31.Width = 180;
            // 
            // gridColumn34
            // 
            this.gridColumn34.Caption = "Ngày hủy";
            this.gridColumn34.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn34.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn34.FieldName = "DELETEDDATE";
            this.gridColumn34.Name = "gridColumn34";
            this.gridColumn34.Width = 140;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // frmSummaryStockReport
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 647);
            this.Controls.Add(this.splitContainerControl2);
            this.Controls.Add(this.panelControl1);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmSummaryStockReport";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmSummaryStockReport_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSummaryStockReport_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSubGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSubGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).EndInit();
            this.splitContainerControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdCategory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewCategory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnExportExcel;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Columns.GridColumn colEndQty;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Views.Grid.GridView grdViewData;
        private DevExpress.XtraGrid.GridControl grdControlMain;
        private DevExpress.XtraEditors.DateEdit dteToDate;
        private DevExpress.XtraEditors.DateEdit dteFromDate;
        private DevExpress.XtraGrid.Columns.GridColumn colBeginQty;
        private DevExpress.XtraGrid.Columns.GridColumn colInputQty;
        private DevExpress.XtraGrid.Columns.GridColumn colInputAmt;
        private DevExpress.XtraGrid.Columns.GridColumn colOutputQty;
        private DevExpress.XtraGrid.Columns.GridColumn colProductCode;
        private DevExpress.XtraGrid.Columns.GridColumn colNo;
        private SYSCONTROL.StoreControl ucStore;
        private DevExpress.XtraGrid.Columns.GridColumn colEndAmt;
        private SEARCH.ProductSearchControl productSearchControl1;
        private DevExpress.XtraGrid.Columns.GridColumn colOutputAmt;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraGrid.GridControl grdSubGroup;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSubGroup;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colBeginAmt;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraEditors.SimpleButton buttonPrint;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl2;
        private DevExpress.XtraGrid.GridControl grdCategory;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewCategory;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn17;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn18;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn19;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn20;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn21;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn22;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn23;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn24;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn31;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn34;
        private System.Windows.Forms.Timer timer1;
    }
}
