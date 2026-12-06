namespace ClinicManagement.DUI.PM
{
    partial class frmClosingInventory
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
            DevExpress.XtraGrid.GridGroupSummaryItem gridGroupSummaryItem1 = new DevExpress.XtraGrid.GridGroupSummaryItem();
            DevExpress.XtraGrid.GridGroupSummaryItem gridGroupSummaryItem2 = new DevExpress.XtraGrid.GridGroupSummaryItem();
            DevExpress.XtraGrid.GridGroupSummaryItem gridGroupSummaryItem3 = new DevExpress.XtraGrid.GridGroupSummaryItem();
            this.btnExportExcel = new DevExpress.XtraEditors.SimpleButton();
            this.chkIsDeleted = new DevExpress.XtraEditors.CheckEdit();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.textKeyword = new DevExpress.XtraEditors.TextEdit();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.dteToDate = new DevExpress.XtraEditors.DateEdit();
            this.dteFromDate = new DevExpress.XtraEditors.DateEdit();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colProductName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdViewData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSubGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStock = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotalAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCostPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCostAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdControlMain = new DevExpress.XtraGrid.GridControl();
            this.mnuAction = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuItemDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.grdControlMaster = new DevExpress.XtraGrid.GridControl();
            this.grdViewMaster = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn31 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn32 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colReasonDeleted = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDeletedUser = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDeletedDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn38 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsDeleted.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textKeyword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).BeginInit();
            this.mnuAction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMaster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewMaster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportExcel.Appearance.Options.UseFont = true;
            this.btnExportExcel.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.Excel_16;
            this.btnExportExcel.Location = new System.Drawing.Point(536, 29);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(117, 32);
            this.btnExportExcel.TabIndex = 6;
            this.btnExportExcel.Text = "XUẤT EXCEL";
            this.btnExportExcel.Click += new System.EventHandler(this.BtnExportExcel_Click);
            // 
            // chkIsDeleted
            // 
            this.chkIsDeleted.Location = new System.Drawing.Point(332, 39);
            this.chkIsDeleted.Name = "chkIsDeleted";
            // 
            // 
            // 
            this.chkIsDeleted.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsDeleted.Properties.Appearance.Options.UseFont = true;
            this.chkIsDeleted.Properties.Caption = "Đã hủy";
            this.chkIsDeleted.Size = new System.Drawing.Size(75, 22);
            this.chkIsDeleted.TabIndex = 4;
            // 
            // btnSearch
            // 
            this.btnSearch.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Appearance.Options.UseFont = true;
            this.btnSearch.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.zoom_16x16;
            this.btnSearch.Location = new System.Drawing.Point(413, 29);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(117, 32);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "TÌM KIẾM";
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // textKeyword
            // 
            this.textKeyword.Location = new System.Drawing.Point(19, 38);
            this.textKeyword.Name = "textKeyword";
            // 
            // 
            // 
            this.textKeyword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textKeyword.Properties.Appearance.Options.UseFont = true;
            this.textKeyword.Properties.MaxLength = 500;
            this.textKeyword.Size = new System.Drawing.Size(306, 24);
            this.textKeyword.TabIndex = 3;
            this.textKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TextKeyword_KeyDown);
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.dteToDate);
            this.panelControl1.Controls.Add(this.dteFromDate);
            this.panelControl1.Controls.Add(this.btnExportExcel);
            this.panelControl1.Controls.Add(this.chkIsDeleted);
            this.panelControl1.Controls.Add(this.btnSearch);
            this.panelControl1.Controls.Add(this.textKeyword);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1272, 70);
            this.panelControl1.TabIndex = 0;
            // 
            // dteToDate
            // 
            this.dteToDate.Location = new System.Drawing.Point(175, 8);
            this.dteToDate.Name = "dteToDate";
            // 
            // 
            // 
            this.dteToDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteToDate.Properties.Appearance.Options.UseFont = true;
            this.dteToDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            // 
            // 
            // 
            this.dteToDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteToDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dteToDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteToDate.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dteToDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteToDate.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dteToDate.Size = new System.Drawing.Size(150, 24);
            this.dteToDate.TabIndex = 1;
            // 
            // dteFromDate
            // 
            this.dteFromDate.Location = new System.Drawing.Point(19, 8);
            this.dteFromDate.Name = "dteFromDate";
            // 
            // 
            // 
            this.dteFromDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteFromDate.Properties.Appearance.Options.UseFont = true;
            this.dteFromDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            // 
            // 
            // 
            this.dteFromDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteFromDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dteFromDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteFromDate.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dteFromDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteFromDate.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dteFromDate.Size = new System.Drawing.Size(150, 24);
            this.dteFromDate.TabIndex = 0;
            // 
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
            // 
            // colProductName
            // 
            this.colProductName.Caption = "Tên hàng hóa";
            this.colProductName.FieldName = "PRODUCTNAME";
            this.colProductName.Name = "colProductName";
            this.colProductName.Visible = true;
            this.colProductName.VisibleIndex = 2;
            this.colProductName.Width = 350;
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
            this.colProductCode.Width = 140;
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
            this.colNo,
            this.colSubGroupName,
            this.colProductCode,
            this.colProductName,
            this.gridColumn4,
            this.colStock,
            this.colPrice,
            this.colTotalAmount,
            this.colCostPrice,
            this.colCostAmount});
            this.grdViewData.DetailHeight = 431;
            gridFormatRule1.ApplyToRow = true;
            gridFormatRule1.Name = "Format_Stock";
            formatConditionRuleValue1.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            formatConditionRuleValue1.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            formatConditionRuleValue1.Appearance.Options.UseBackColor = true;
            formatConditionRuleValue1.Condition = DevExpress.XtraEditors.FormatCondition.Expression;
            formatConditionRuleValue1.Expression = "[STOCK]<0";
            gridFormatRule1.Rule = formatConditionRuleValue1;
            this.grdViewData.FormatRules.Add(gridFormatRule1);
            this.grdViewData.GridControl = this.grdControlMain;
            this.grdViewData.GroupCount = 1;
            this.grdViewData.GroupFormat = "[#image]{1} {2}";
            gridGroupSummaryItem1.DisplayFormat = "{0}";
            gridGroupSummaryItem1.FieldName = "PRODUCTCODE";
            gridGroupSummaryItem1.ShowInGroupColumnFooter = this.colProductCode;
            gridGroupSummaryItem1.SummaryType = DevExpress.Data.SummaryItemType.Count;
            gridGroupSummaryItem2.DisplayFormat = "{0:N0}";
            gridGroupSummaryItem2.FieldName = "AMOUNT";
            gridGroupSummaryItem2.ShowInGroupColumnFooter = this.colTotalAmount;
            gridGroupSummaryItem2.SummaryType = DevExpress.Data.SummaryItemType.Sum;
            gridGroupSummaryItem3.DisplayFormat = "{0:N0}";
            gridGroupSummaryItem3.FieldName = "COSTAMOUNT";
            gridGroupSummaryItem3.ShowInGroupColumnFooter = this.colCostAmount;
            gridGroupSummaryItem3.SummaryType = DevExpress.Data.SummaryItemType.Sum;
            this.grdViewData.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            gridGroupSummaryItem1,
            gridGroupSummaryItem2,
            gridGroupSummaryItem3});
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
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colSubGroupName, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.grdViewData.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.GrdViewData_CustomDrawCell);
            // 
            // colNo
            // 
            this.colNo.Caption = "STT";
            this.colNo.Name = "colNo";
            this.colNo.Visible = true;
            this.colNo.VisibleIndex = 0;
            this.colNo.Width = 80;
            // 
            // colSubGroupName
            // 
            this.colSubGroupName.Caption = "Nhóm hàng hóa";
            this.colSubGroupName.FieldName = "SUBGROUPNAME";
            this.colSubGroupName.Name = "colSubGroupName";
            this.colSubGroupName.Visible = true;
            this.colSubGroupName.VisibleIndex = 1;
            this.colSubGroupName.Width = 130;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "ĐVT";
            this.gridColumn4.FieldName = "QUANTITYUNITNAME";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 3;
            this.gridColumn4.Width = 80;
            // 
            // colStock
            // 
            this.colStock.Caption = "Tồn kho";
            this.colStock.DisplayFormat.FormatString = "#,##0.####";
            this.colStock.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colStock.FieldName = "STOCK";
            this.colStock.Name = "colStock";
            this.colStock.Visible = true;
            this.colStock.VisibleIndex = 4;
            this.colStock.Width = 120;
            // 
            // colPrice
            // 
            this.colPrice.Caption = "Đơn giá";
            this.colPrice.DisplayFormat.FormatString = "#,##0.##";
            this.colPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrice.FieldName = "PRICE";
            this.colPrice.Name = "colPrice";
            this.colPrice.Visible = true;
            this.colPrice.VisibleIndex = 5;
            this.colPrice.Width = 120;
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.Caption = "Thành tiền";
            this.colTotalAmount.DisplayFormat.FormatString = "N0";
            this.colTotalAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTotalAmount.FieldName = "AMOUNT";
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "AMOUNT", "{0:N0}")});
            this.colTotalAmount.Visible = true;
            this.colTotalAmount.VisibleIndex = 6;
            this.colTotalAmount.Width = 150;
            // 
            // colCostPrice
            // 
            this.colCostPrice.Caption = "Cost Price";
            this.colCostPrice.DisplayFormat.FormatString = "#,##0.##";
            this.colCostPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCostPrice.FieldName = "COSTPRICE";
            this.colCostPrice.Name = "colCostPrice";
            this.colCostPrice.Width = 120;
            // 
            // colCostAmount
            // 
            this.colCostAmount.Caption = "Cost Amount";
            this.colCostAmount.DisplayFormat.FormatString = "#,##0.##";
            this.colCostAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCostAmount.FieldName = "COSTAMOUNT";
            this.colCostAmount.Name = "colCostAmount";
            this.colCostAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "COSTAMOUNT", "{0:N0}")});
            this.colCostAmount.Width = 150;
            // 
            // grdControlMain
            // 
            this.grdControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // 
            // 
            this.grdControlMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.grdControlMain.Location = new System.Drawing.Point(0, 0);
            this.grdControlMain.MainView = this.grdViewData;
            this.grdControlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grdControlMain.Name = "grdControlMain";
            this.grdControlMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repCheckbox});
            this.grdControlMain.Size = new System.Drawing.Size(1027, 577);
            this.grdControlMain.TabIndex = 0;
            this.grdControlMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdViewData});
            // 
            // mnuAction
            // 
            this.mnuAction.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuAction.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuItemDelete});
            this.mnuAction.Name = "contextMenuStrip1";
            this.mnuAction.Size = new System.Drawing.Size(164, 28);
            // 
            // mnuItemDelete
            // 
            this.mnuItemDelete.Image = global::ClinicManagement.DUI.Properties.Resources.cancel_16x16;
            this.mnuItemDelete.Name = "mnuItemDelete";
            this.mnuItemDelete.Size = new System.Drawing.Size(163, 24);
            this.mnuItemDelete.Text = "Hủy chốt tồn";
            this.mnuItemDelete.Click += new System.EventHandler(this.mnuItemDelete_Click);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 70);
            this.splitContainerControl1.Name = "splitContainerControl1";
            // 
            // 
            // 
            this.splitContainerControl1.Panel1.Controls.Add(this.grdControlMaster);
            this.splitContainerControl1.Panel1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Panel1.Name = "";
            this.splitContainerControl1.Panel1.Size = new System.Drawing.Size(240, 577);
            this.splitContainerControl1.Panel1.TabIndex = 0;
            this.splitContainerControl1.Panel1.Text = "Panel1";
            // 
            // 
            // 
            this.splitContainerControl1.Panel2.Controls.Add(this.grdControlMain);
            this.splitContainerControl1.Panel2.Location = new System.Drawing.Point(245, 0);
            this.splitContainerControl1.Panel2.Name = "";
            this.splitContainerControl1.Panel2.Size = new System.Drawing.Size(1027, 577);
            this.splitContainerControl1.Panel2.TabIndex = 1;
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1272, 577);
            this.splitContainerControl1.SplitterPosition = 240;
            this.splitContainerControl1.TabIndex = 2;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // grdControlMaster
            // 
            this.grdControlMaster.ContextMenuStrip = this.mnuAction;
            this.grdControlMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // 
            // 
            this.grdControlMaster.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.grdControlMaster.Location = new System.Drawing.Point(0, 0);
            this.grdControlMaster.MainView = this.grdViewMaster;
            this.grdControlMaster.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grdControlMaster.Name = "grdControlMaster";
            this.grdControlMaster.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCheckEdit1});
            this.grdControlMaster.Size = new System.Drawing.Size(240, 577);
            this.grdControlMaster.TabIndex = 0;
            this.grdControlMaster.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdViewMaster});
            this.grdControlMaster.DoubleClick += new System.EventHandler(this.grdControlMaster_DoubleClick);
            // 
            // grdViewMaster
            // 
            this.grdViewMaster.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewMaster.Appearance.FooterPanel.Options.UseFont = true;
            this.grdViewMaster.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewMaster.Appearance.GroupFooter.Options.UseFont = true;
            this.grdViewMaster.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewMaster.Appearance.GroupRow.Options.UseFont = true;
            this.grdViewMaster.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewMaster.Appearance.HeaderPanel.Options.UseFont = true;
            this.grdViewMaster.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.grdViewMaster.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.grdViewMaster.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdViewMaster.Appearance.Row.Options.UseFont = true;
            this.grdViewMaster.ColumnPanelRowHeight = 50;
            this.grdViewMaster.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn13,
            this.gridColumn14,
            this.gridColumn31,
            this.gridColumn32,
            this.colReasonDeleted,
            this.colDeletedUser,
            this.colDeletedDate,
            this.gridColumn38});
            this.grdViewMaster.DetailHeight = 431;
            this.grdViewMaster.GridControl = this.grdControlMaster;
            this.grdViewMaster.Name = "grdViewMaster";
            this.grdViewMaster.OptionsBehavior.Editable = false;
            this.grdViewMaster.OptionsNavigation.UseTabKey = false;
            this.grdViewMaster.OptionsSelection.MultiSelect = true;
            this.grdViewMaster.OptionsView.ColumnAutoWidth = false;
            this.grdViewMaster.OptionsView.ShowAutoFilterRow = true;
            this.grdViewMaster.OptionsView.ShowFooter = true;
            this.grdViewMaster.RowHeight = 30;
            // 
            // gridColumn13
            // 
            this.gridColumn13.Caption = "Từ ngày";
            this.gridColumn13.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.gridColumn13.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn13.FieldName = "FROMDATE";
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "VOUCHERID", "{0}")});
            this.gridColumn13.Visible = true;
            this.gridColumn13.VisibleIndex = 0;
            this.gridColumn13.Width = 110;
            // 
            // gridColumn14
            // 
            this.gridColumn14.Caption = "Đến ngày";
            this.gridColumn14.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.gridColumn14.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn14.FieldName = "TODATE";
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.Visible = true;
            this.gridColumn14.VisibleIndex = 1;
            this.gridColumn14.Width = 110;
            // 
            // gridColumn31
            // 
            this.gridColumn31.Caption = "Người tạo";
            this.gridColumn31.FieldName = "CREATEDUSERNAME";
            this.gridColumn31.Name = "gridColumn31";
            this.gridColumn31.Visible = true;
            this.gridColumn31.VisibleIndex = 2;
            this.gridColumn31.Width = 180;
            // 
            // gridColumn32
            // 
            this.gridColumn32.Caption = "Ngày tạo";
            this.gridColumn32.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn32.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn32.FieldName = "CREATEDDATE";
            this.gridColumn32.Name = "gridColumn32";
            this.gridColumn32.Visible = true;
            this.gridColumn32.VisibleIndex = 3;
            this.gridColumn32.Width = 140;
            // 
            // colReasonDeleted
            // 
            this.colReasonDeleted.Caption = "Lý do hủy";
            this.colReasonDeleted.FieldName = "REASONDELETED";
            this.colReasonDeleted.Name = "colReasonDeleted";
            this.colReasonDeleted.Width = 150;
            // 
            // colDeletedUser
            // 
            this.colDeletedUser.Caption = "Người hủy";
            this.colDeletedUser.FieldName = "DELETEDUSERNAME";
            this.colDeletedUser.Name = "colDeletedUser";
            this.colDeletedUser.Width = 180;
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
            // gridColumn38
            // 
            this.gridColumn38.Caption = "Kho/Chi nhánh";
            this.gridColumn38.FieldName = "STORENAME";
            this.gridColumn38.Name = "gridColumn38";
            this.gridColumn38.Width = 200;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // frmClosingInventory
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1272, 647);
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.panelControl1);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmClosingInventory";
            this.ShowIcon = false;
            this.Text = "Chốt tồn kho";
            this.Load += new System.EventHandler(this.frmClosingInventory_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmClosingInventory_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.chkIsDeleted.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textKeyword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteToDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFromDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMain)).EndInit();
            this.mnuAction.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdControlMaster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewMaster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnExportExcel;
        private DevExpress.XtraEditors.CheckEdit chkIsDeleted;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.TextEdit textKeyword;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Columns.GridColumn colProductName;
        private DevExpress.XtraGrid.Columns.GridColumn colProductCode;
        private DevExpress.XtraGrid.Views.Grid.GridView grdViewData;
        private DevExpress.XtraGrid.GridControl grdControlMain;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn colStock;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colSubGroupName;
        private System.Windows.Forms.ContextMenuStrip mnuAction;
        private DevExpress.XtraGrid.Columns.GridColumn colNo;
        private DevExpress.XtraGrid.Columns.GridColumn colPrice;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraGrid.GridControl grdControlMaster;
        private DevExpress.XtraGrid.Views.Grid.GridView grdViewMaster;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn31;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn32;
        private DevExpress.XtraGrid.Columns.GridColumn colReasonDeleted;
        private DevExpress.XtraGrid.Columns.GridColumn colDeletedUser;
        private DevExpress.XtraGrid.Columns.GridColumn colDeletedDate;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn38;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.XtraEditors.DateEdit dteToDate;
        private DevExpress.XtraEditors.DateEdit dteFromDate;
        private System.Windows.Forms.ToolStripMenuItem mnuItemDelete;
        private DevExpress.XtraGrid.Columns.GridColumn colCostPrice;
        private DevExpress.XtraGrid.Columns.GridColumn colCostAmount;
    }
}
