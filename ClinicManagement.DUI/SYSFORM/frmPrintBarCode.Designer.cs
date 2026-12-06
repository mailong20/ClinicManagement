namespace ClinicManagement.DUI.SYSFORM
{
    partial class frmPrintBarCode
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrintBarCode));
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.grdMain = new DevExpress.XtraGrid.GridControl();
            this.grvMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colProductCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBarCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn25 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn16 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQuantity = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalePrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colInputPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn33 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.searchQuantityUnit = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.repositoryItemSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repTextNumber = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.repRadioButton = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.repSpinRatio = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.repSpinAmount = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.ucReport = new ClinicManagement.DUI.SYSCONTROL.ReportControl();
            this.btnSelectedCell = new DevExpress.XtraEditors.SimpleButton();
            this.btnViewPrint = new DevExpress.XtraEditors.SimpleButton();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.textStoreName = new DevExpress.XtraEditors.TextEdit();
            this.ucSubGroup = new ClinicManagement.DUI.SYSCONTROL.SubGroupControl();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.dockManager1 = new DevExpress.XtraBars.Docking.DockManager(this.components);
            this.dockPanel1 = new DevExpress.XtraBars.Docking.DockPanel();
            this.dockPanel1_Container = new DevExpress.XtraBars.Docking.ControlContainer();
            this.buttonSearchProduct = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.btnClearAll = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.textVoucherID = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.splashScreen = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::ClinicManagement.DUI.SYSFORM.frmWaitingForm), true, true);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchQuantityUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repTextNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repRadioButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinRatio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textStoreName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dockManager1)).BeginInit();
            this.dockPanel1.SuspendLayout();
            this.dockPanel1_Container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherID.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(300, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.grdMain);
            this.splitContainerControl1.Panel1.Controls.Add(this.panelControl1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.reportViewer1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1170, 500);
            this.splitContainerControl1.SplitterPosition = 750;
            this.splitContainerControl1.TabIndex = 0;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // grdMain
            // 
            this.grdMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.grdMain.Location = new System.Drawing.Point(0, 50);
            this.grdMain.MainView = this.grvMain;
            this.grdMain.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.grdMain.Name = "grdMain";
            this.grdMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repCheckbox,
            this.searchQuantityUnit,
            this.repTextNumber,
            this.repRadioButton,
            this.repSpinRatio,
            this.repSpinAmount});
            this.grdMain.Size = new System.Drawing.Size(750, 450);
            this.grdMain.TabIndex = 2;
            this.grdMain.TabStop = false;
            this.grdMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grvMain});
            // 
            // grvMain
            // 
            this.grvMain.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.grvMain.Appearance.FooterPanel.Options.UseFont = true;
            this.grvMain.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.grvMain.Appearance.GroupFooter.Options.UseFont = true;
            this.grvMain.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.grvMain.Appearance.GroupRow.Options.UseFont = true;
            this.grvMain.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold);
            this.grvMain.Appearance.HeaderPanel.Options.UseFont = true;
            this.grvMain.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.grvMain.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.grvMain.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.grvMain.Appearance.Row.Options.UseFont = true;
            this.grvMain.ColumnPanelRowHeight = 56;
            this.grvMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colProductCode,
            this.colBarCode,
            this.gridColumn25,
            this.gridColumn16,
            this.colQuantity,
            this.colSalePrice,
            this.colInputPrice,
            this.gridColumn33,
            this.gridColumn1});
            this.grvMain.DetailHeight = 597;
            this.grvMain.GridControl = this.grdMain;
            this.grvMain.Name = "grvMain";
            this.grvMain.OptionsSelection.CheckBoxSelectorColumnWidth = 15;
            this.grvMain.OptionsSelection.MultiSelect = true;
            this.grvMain.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;
            this.grvMain.OptionsView.ColumnAutoWidth = false;
            this.grvMain.OptionsView.ShowAutoFilterRow = true;
            this.grvMain.OptionsView.ShowFooter = true;
            this.grvMain.OptionsView.ShowGroupPanel = false;
            this.grvMain.RowHeight = 30;
            // 
            // colProductCode
            // 
            this.colProductCode.Caption = "Mã hàng";
            this.colProductCode.FieldName = "PRODUCTCODE";
            this.colProductCode.MinWidth = 30;
            this.colProductCode.Name = "colProductCode";
            this.colProductCode.OptionsColumn.AllowEdit = false;
            this.colProductCode.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "PRODUCTCODE", "{0:N0}")});
            this.colProductCode.Visible = true;
            this.colProductCode.VisibleIndex = 0;
            this.colProductCode.Width = 80;
            // 
            // colBarCode
            // 
            this.colBarCode.Caption = "BarCode";
            this.colBarCode.FieldName = "BARCODE";
            this.colBarCode.Name = "colBarCode";
            this.colBarCode.OptionsColumn.AllowEdit = false;
            this.colBarCode.Visible = true;
            this.colBarCode.VisibleIndex = 1;
            this.colBarCode.Width = 120;
            // 
            // gridColumn25
            // 
            this.gridColumn25.Caption = "Tên hàng hóa, dịch vụ";
            this.gridColumn25.FieldName = "PRODUCTNAME";
            this.gridColumn25.MinWidth = 30;
            this.gridColumn25.Name = "gridColumn25";
            this.gridColumn25.OptionsColumn.AllowEdit = false;
            this.gridColumn25.Visible = true;
            this.gridColumn25.VisibleIndex = 2;
            this.gridColumn25.Width = 250;
            // 
            // gridColumn16
            // 
            this.gridColumn16.Caption = "ĐVT";
            this.gridColumn16.FieldName = "QUANTITYUNITNAME";
            this.gridColumn16.MinWidth = 30;
            this.gridColumn16.Name = "gridColumn16";
            this.gridColumn16.OptionsColumn.AllowEdit = false;
            this.gridColumn16.Visible = true;
            this.gridColumn16.VisibleIndex = 3;
            this.gridColumn16.Width = 60;
            // 
            // colQuantity
            // 
            this.colQuantity.AppearanceHeader.Options.UseTextOptions = true;
            this.colQuantity.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colQuantity.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colQuantity.Caption = "Số lượng in";
            this.colQuantity.DisplayFormat.FormatString = "###,###,###,##0";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colQuantity.FieldName = "QUANTITY";
            this.colQuantity.MinWidth = 30;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "QUANTITY", "{0:###,###,###,##0}")});
            this.colQuantity.Visible = true;
            this.colQuantity.VisibleIndex = 4;
            this.colQuantity.Width = 80;
            // 
            // colSalePrice
            // 
            this.colSalePrice.Caption = "Giá bán";
            this.colSalePrice.DisplayFormat.FormatString = "###,###,###,##0";
            this.colSalePrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSalePrice.FieldName = "SALEPRICE";
            this.colSalePrice.MinWidth = 30;
            this.colSalePrice.Name = "colSalePrice";
            this.colSalePrice.OptionsColumn.AllowEdit = false;
            this.colSalePrice.Visible = true;
            this.colSalePrice.VisibleIndex = 5;
            this.colSalePrice.Width = 80;
            // 
            // colInputPrice
            // 
            this.colInputPrice.Caption = "Giá nhập";
            this.colInputPrice.DisplayFormat.FormatString = "N0";
            this.colInputPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colInputPrice.FieldName = "INPUTPRICE";
            this.colInputPrice.MinWidth = 30;
            this.colInputPrice.Name = "colInputPrice";
            this.colInputPrice.Width = 80;
            // 
            // gridColumn33
            // 
            this.gridColumn33.Caption = "Quy cách";
            this.gridColumn33.DisplayFormat.FormatString = "#,##0.##";
            this.gridColumn33.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn33.FieldName = "RATIO";
            this.gridColumn33.MinWidth = 30;
            this.gridColumn33.Name = "gridColumn33";
            this.gridColumn33.ToolTip = "= ? đơn vị tính chuẩn";
            this.gridColumn33.Width = 150;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "ProductUnitID";
            this.gridColumn1.FieldName = "PRODUCTUNITID";
            this.gridColumn1.Name = "gridColumn1";
            // 
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
            // 
            // searchQuantityUnit
            // 
            this.searchQuantityUnit.AutoHeight = false;
            this.searchQuantityUnit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.searchQuantityUnit.DisplayMember = "QUANTITYUNITNAME";
            this.searchQuantityUnit.Name = "searchQuantityUnit";
            this.searchQuantityUnit.NullText = "-- Chọn đơn vị --";
            this.searchQuantityUnit.PopupView = this.repositoryItemSearchLookUpEdit1View;
            this.searchQuantityUnit.ValueMember = "QUANTITYUNITID";
            // 
            // repositoryItemSearchLookUpEdit1View
            // 
            this.repositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemSearchLookUpEdit1View.Appearance.Row.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4,
            this.gridColumn5});
            this.repositoryItemSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemSearchLookUpEdit1View.Name = "repositoryItemSearchLookUpEdit1View";
            this.repositoryItemSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsView.ColumnAutoWidth = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Mã";
            this.gridColumn4.FieldName = "QUANTITYUNITID";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 0;
            this.gridColumn4.Width = 80;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Tên đơn vị tính";
            this.gridColumn5.FieldName = "QUANTITYUNITNAME";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 1;
            this.gridColumn5.Width = 280;
            // 
            // repTextNumber
            // 
            this.repTextNumber.AutoHeight = false;
            this.repTextNumber.MaxLength = 13;
            this.repTextNumber.Name = "repTextNumber";
            // 
            // repRadioButton
            // 
            this.repRadioButton.AutoHeight = false;
            this.repRadioButton.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.Radio;
            this.repRadioButton.Name = "repRadioButton";
            // 
            // repSpinRatio
            // 
            this.repSpinRatio.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.repSpinRatio.AutoHeight = false;
            this.repSpinRatio.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repSpinRatio.DisplayFormat.FormatString = "#,##0.##";
            this.repSpinRatio.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repSpinRatio.MaxLength = 13;
            this.repSpinRatio.MaxValue = new decimal(new int[] {
            1316134911,
            2328,
            0,
            0});
            this.repSpinRatio.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.repSpinRatio.Name = "repSpinRatio";
            this.repSpinRatio.NullText = "1";
            // 
            // repSpinAmount
            // 
            this.repSpinAmount.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.repSpinAmount.AutoHeight = false;
            this.repSpinAmount.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repSpinAmount.DisplayFormat.FormatString = "#,##0.##";
            this.repSpinAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repSpinAmount.MaxLength = 13;
            this.repSpinAmount.MaxValue = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.repSpinAmount.Name = "repSpinAmount";
            this.repSpinAmount.NullText = "0";
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.btnPrint);
            this.panelControl1.Controls.Add(this.ucReport);
            this.panelControl1.Controls.Add(this.btnSelectedCell);
            this.panelControl1.Controls.Add(this.btnViewPrint);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(750, 50);
            this.panelControl1.TabIndex = 1;
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Appearance.Options.UseFont = true;
            this.btnPrint.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.print_16x16;
            this.btnPrint.Location = new System.Drawing.Point(668, 9);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(70, 32);
            this.btnPrint.TabIndex = 5;
            this.btnPrint.Text = "IN";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // ucReport
            // 
            this.ucReport.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucReport.Appearance.Options.UseFont = true;
            this.ucReport.IsBarcode = false;
            this.ucReport.IsMultiSelect = false;
            this.ucReport.Location = new System.Drawing.Point(17, 13);
            this.ucReport.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucReport.Name = "ucReport";
            this.ucReport.objReport = null;
            this.ucReport.OldReportID = -1;
            this.ucReport.ReportID = -1;
            this.ucReport.ReportIDList = null;
            this.ucReport.ReportName = null;
            this.ucReport.Size = new System.Drawing.Size(269, 25);
            this.ucReport.TabIndex = 4;
            this.ucReport.ValueChanged += new System.EventHandler(this.ucReport_ValueChanged);
            // 
            // btnSelectedCell
            // 
            this.btnSelectedCell.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSelectedCell.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectedCell.Appearance.Options.UseFont = true;
            this.btnSelectedCell.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnSelectedCell.ImageOptions.Image")));
            this.btnSelectedCell.Location = new System.Drawing.Point(622, 9);
            this.btnSelectedCell.Name = "btnSelectedCell";
            this.btnSelectedCell.Size = new System.Drawing.Size(40, 32);
            this.btnSelectedCell.TabIndex = 3;
            this.btnSelectedCell.ToolTip = "Chọn ô bắt đầu in";
            this.btnSelectedCell.Click += new System.EventHandler(this.btnSelectedCell_Click);
            // 
            // btnViewPrint
            // 
            this.btnViewPrint.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewPrint.Appearance.Options.UseFont = true;
            this.btnViewPrint.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.edit_16x16;
            this.btnViewPrint.Location = new System.Drawing.Point(292, 9);
            this.btnViewPrint.Name = "btnViewPrint";
            this.btnViewPrint.Size = new System.Drawing.Size(128, 32);
            this.btnViewPrint.TabIndex = 1;
            this.btnViewPrint.Text = "XEM MẪU IN";
            this.btnViewPrint.Click += new System.EventHandler(this.btnViewPrint_Click);
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(415, 500);
            this.reportViewer1.TabIndex = 3;
            // 
            // textStoreName
            // 
            this.textStoreName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textStoreName.Location = new System.Drawing.Point(9, 39);
            this.textStoreName.Name = "textStoreName";
            this.textStoreName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textStoreName.Properties.Appearance.Options.UseFont = true;
            this.textStoreName.Properties.MaxLength = 100;
            this.textStoreName.Size = new System.Drawing.Size(279, 24);
            this.textStoreName.TabIndex = 3;
            // 
            // ucSubGroup
            // 
            this.ucSubGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ucSubGroup.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucSubGroup.Appearance.Options.UseFont = true;
            this.ucSubGroup.IsMultiSelect = false;
            this.ucSubGroup.Location = new System.Drawing.Point(9, 175);
            this.ucSubGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucSubGroup.Name = "ucSubGroup";
            this.ucSubGroup.OldSubGroupID = -1;
            this.ucSubGroup.Size = new System.Drawing.Size(279, 25);
            this.ucSubGroup.SubGroupID = -1;
            this.ucSubGroup.SubGroupIDList = "";
            this.ucSubGroup.SubGroupName = "";
            this.ucSubGroup.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Appearance.Options.UseFont = true;
            this.btnSearch.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnSearch.ImageOptions.Image")));
            this.btnSearch.Location = new System.Drawing.Point(9, 219);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(117, 32);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Text = "TẢI DỮ LIỆU";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dockManager1
            // 
            this.dockManager1.Form = this;
            this.dockManager1.RootPanels.AddRange(new DevExpress.XtraBars.Docking.DockPanel[] {
            this.dockPanel1});
            this.dockManager1.TopZIndexControls.AddRange(new string[] {
            "DevExpress.XtraBars.BarDockControl",
            "DevExpress.XtraBars.StandaloneBarDockControl",
            "System.Windows.Forms.StatusBar",
            "System.Windows.Forms.MenuStrip",
            "System.Windows.Forms.StatusStrip",
            "DevExpress.XtraBars.Ribbon.RibbonStatusBar",
            "DevExpress.XtraBars.Ribbon.RibbonControl",
            "DevExpress.XtraBars.Navigation.OfficeNavigationBar",
            "DevExpress.XtraBars.Navigation.TileNavPane",
            "DevExpress.XtraBars.TabFormControl"});
            // 
            // dockPanel1
            // 
            this.dockPanel1.Controls.Add(this.dockPanel1_Container);
            this.dockPanel1.Dock = DevExpress.XtraBars.Docking.DockingStyle.Left;
            this.dockPanel1.ID = new System.Guid("b8436d95-626c-4942-928f-7825df739804");
            this.dockPanel1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("dockPanel1.ImageOptions.Image")));
            this.dockPanel1.Location = new System.Drawing.Point(0, 0);
            this.dockPanel1.Name = "dockPanel1";
            this.dockPanel1.OriginalSize = new System.Drawing.Size(300, 200);
            this.dockPanel1.SavedSizeFactor = 0D;
            this.dockPanel1.Size = new System.Drawing.Size(300, 500);
            this.dockPanel1.Text = "Filter";
            // 
            // dockPanel1_Container
            // 
            this.dockPanel1_Container.Controls.Add(this.buttonSearchProduct);
            this.dockPanel1_Container.Controls.Add(this.labelControl3);
            this.dockPanel1_Container.Controls.Add(this.btnClearAll);
            this.dockPanel1_Container.Controls.Add(this.labelControl2);
            this.dockPanel1_Container.Controls.Add(this.textVoucherID);
            this.dockPanel1_Container.Controls.Add(this.textStoreName);
            this.dockPanel1_Container.Controls.Add(this.labelControl1);
            this.dockPanel1_Container.Controls.Add(this.ucSubGroup);
            this.dockPanel1_Container.Controls.Add(this.btnSearch);
            this.dockPanel1_Container.Location = new System.Drawing.Point(4, 23);
            this.dockPanel1_Container.Name = "dockPanel1_Container";
            this.dockPanel1_Container.Size = new System.Drawing.Size(291, 473);
            this.dockPanel1_Container.TabIndex = 0;
            // 
            // buttonSearchProduct
            // 
            this.buttonSearchProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSearchProduct.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSearchProduct.Appearance.Options.UseFont = true;
            this.buttonSearchProduct.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.TimKiem16;
            this.buttonSearchProduct.Location = new System.Drawing.Point(171, 219);
            this.buttonSearchProduct.Name = "buttonSearchProduct";
            this.buttonSearchProduct.Size = new System.Drawing.Size(117, 32);
            this.buttonSearchProduct.TabIndex = 4;
            this.buttonSearchProduct.Text = "TÌM KIẾM";
            this.buttonSearchProduct.Click += new System.EventHandler(this.buttonSearchProduct_Click);
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(8, 150);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(110, 18);
            this.labelControl3.TabIndex = 3;
            this.labelControl3.Text = "Nhóm hàng hóa:";
            // 
            // btnClearAll
            // 
            this.btnClearAll.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAll.Appearance.Options.UseFont = true;
            this.btnClearAll.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.Doi_16;
            this.btnClearAll.Location = new System.Drawing.Point(9, 269);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(117, 32);
            this.btnClearAll.TabIndex = 2;
            this.btnClearAll.Text = "LÀM MỚI";
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(8, 15);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(81, 18);
            this.labelControl2.TabIndex = 3;
            this.labelControl2.Text = "Store name:";
            // 
            // textVoucherID
            // 
            this.textVoucherID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textVoucherID.EditValue = "";
            this.textVoucherID.Location = new System.Drawing.Point(9, 103);
            this.textVoucherID.Name = "textVoucherID";
            this.textVoucherID.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textVoucherID.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textVoucherID.Properties.Appearance.Options.UseBackColor = true;
            this.textVoucherID.Properties.Appearance.Options.UseFont = true;
            this.textVoucherID.Properties.MaxLength = 20;
            this.textVoucherID.Size = new System.Drawing.Size(279, 26);
            this.textVoucherID.TabIndex = 3;
            this.textVoucherID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textVoucherID_KeyDown);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(8, 79);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(97, 18);
            this.labelControl1.TabIndex = 2;
            this.labelControl1.Text = "Số phiếu nhập:";
            // 
            // splashScreen
            // 
            this.splashScreen.ClosingDelay = 500;
            // 
            // frmPrintBarCode
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1470, 500);
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.dockPanel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.None;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmPrintBarCode";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPrintBarCode_FormClosing);
            this.Load += new System.EventHandler(this.frmPrintBarCode_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchQuantityUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repTextNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repRadioButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinRatio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textStoreName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dockManager1)).EndInit();
            this.dockPanel1.ResumeLayout(false);
            this.dockPanel1_Container.ResumeLayout(false);
            this.dockPanel1_Container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherID.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SimpleButton btnViewPrint;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.TextEdit textStoreName;
        private DevExpress.XtraGrid.GridControl grdMain;
        private DevExpress.XtraGrid.Views.Grid.GridView grvMain;
        private DevExpress.XtraGrid.Columns.GridColumn colProductCode;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn25;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn16;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantity;
        private DevExpress.XtraGrid.Columns.GridColumn colSalePrice;
        private DevExpress.XtraGrid.Columns.GridColumn colInputPrice;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn33;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit searchQuantityUnit;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repTextNumber;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repRadioButton;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repSpinRatio;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repSpinAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colBarCode;
        private SYSCONTROL.SubGroupControl ucSubGroup;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private SYSCONTROL.ReportControl ucReport;
        private DevExpress.XtraEditors.SimpleButton btnSelectedCell;
        private DevExpress.XtraBars.Docking.DockManager dockManager1;
        private DevExpress.XtraBars.Docking.DockPanel dockPanel1;
        private DevExpress.XtraBars.Docking.ControlContainer dockPanel1_Container;
        private DevExpress.XtraEditors.TextEdit textVoucherID;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraEditors.SimpleButton btnClearAll;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraSplashScreen.SplashScreenManager splashScreen;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.SimpleButton buttonSearchProduct;
    }
}

