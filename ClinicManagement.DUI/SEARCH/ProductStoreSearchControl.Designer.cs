namespace ClinicManagement.DUI.SEARCH
{
    partial class ProductStoreSearchControl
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
            this.textKeyword = new DevExpress.XtraEditors.TextEdit();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            this.grdMain = new DevExpress.XtraGrid.GridControl();
            this.mnuAction = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuItemSelectNotSum = new System.Windows.Forms.ToolStripMenuItem();
            this.grvMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn25 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn16 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalePrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colInputPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRatio = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.searchQuantityUnit = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.repositoryItemSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repTextNumber = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.repRadioButton = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.repSpinRatio = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.repSpinAmount = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lkuSearchBy = new DevExpress.XtraEditors.ComboBoxEdit();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.vndQuantity = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.textKeyword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).BeginInit();
            this.mnuAction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchQuantityUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repTextNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repRadioButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinRatio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkuSearchBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.vndQuantity.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // textKeyword
            // 
            this.textKeyword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textKeyword.Location = new System.Drawing.Point(115, 7);
            this.textKeyword.Margin = new System.Windows.Forms.Padding(4);
            this.textKeyword.Name = "textKeyword";
            this.textKeyword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textKeyword.Properties.Appearance.Options.UseFont = true;
            this.textKeyword.Properties.MaxLength = 500;
            this.textKeyword.Size = new System.Drawing.Size(670, 36);
            this.textKeyword.TabIndex = 0;
            this.textKeyword.ToolTip = "Hotkeys: F2";
            this.textKeyword.TextChanged += new System.EventHandler(this.textKeyword_TextChanged);
            this.textKeyword.GotFocus += new System.EventHandler(this.vndQuantity_GotFocus);
            this.textKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textKeyword_KeyDown);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.Location = new System.Drawing.Point(896, 4);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 39);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "CHỌN";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // grdMain
            // 
            this.grdMain.ContextMenuStrip = this.mnuAction;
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
            this.grdMain.Size = new System.Drawing.Size(1000, 450);
            this.grdMain.TabIndex = 1;
            this.grdMain.TabStop = false;
            this.grdMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grvMain});
            // 
            // mnuAction
            // 
            this.mnuAction.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuAction.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuItemSelectNotSum});
            this.mnuAction.Name = "mnuAction";
            this.mnuAction.Size = new System.Drawing.Size(226, 28);
            // 
            // mnuItemSelectNotSum
            // 
            this.mnuItemSelectNotSum.Image = global::ClinicManagement.DUI.Properties.Resources.apply_16x16;
            this.mnuItemSelectNotSum.Name = "mnuItemSelectNotSum";
            this.mnuItemSelectNotSum.Size = new System.Drawing.Size(225, 24);
            this.mnuItemSelectNotSum.Text = "Chọn không cộng gộp";
            this.mnuItemSelectNotSum.Click += new System.EventHandler(this.mnuItemSelectNotSum_Click);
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
            this.grvMain.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grvMain.Appearance.Row.Options.UseFont = true;
            this.grvMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn25,
            this.gridColumn16,
            this.gridColumn8,
            this.colSalePrice,
            this.colInputPrice,
            this.colRatio});
            this.grvMain.DetailHeight = 597;
            this.grvMain.FixedLineWidth = 3;
            gridFormatRule1.ApplyToRow = true;
            gridFormatRule1.Name = "Format_MinQty";
            formatConditionRuleValue1.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            formatConditionRuleValue1.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            formatConditionRuleValue1.Appearance.Options.UseBackColor = true;
            formatConditionRuleValue1.Condition = DevExpress.XtraEditors.FormatCondition.Expression;
            formatConditionRuleValue1.Expression = "[QUANTITY]<=[MINQUANTITYINSTOCK]";
            gridFormatRule1.Rule = formatConditionRuleValue1;
            gridFormatRule2.ApplyToRow = true;
            gridFormatRule2.Name = "Format_Stock";
            formatConditionRuleValue2.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            formatConditionRuleValue2.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            formatConditionRuleValue2.Appearance.Options.UseBackColor = true;
            formatConditionRuleValue2.Condition = DevExpress.XtraEditors.FormatCondition.Expression;
            formatConditionRuleValue2.Expression = "[QUANTITY]<0";
            gridFormatRule2.Rule = formatConditionRuleValue2;
            this.grvMain.FormatRules.Add(gridFormatRule1);
            this.grvMain.FormatRules.Add(gridFormatRule2);
            this.grvMain.GridControl = this.grdMain;
            this.grvMain.Name = "grvMain";
            this.grvMain.OptionsBehavior.Editable = false;
            this.grvMain.OptionsCustomization.AllowQuickHideColumns = false;
            this.grvMain.OptionsView.ColumnAutoWidth = false;
            this.grvMain.OptionsView.ShowGroupPanel = false;
            this.grvMain.RowHeight = 30;
            this.grvMain.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.grvMain_RowClick);
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Mã hàng";
            this.gridColumn1.FieldName = "PRODUCTCODE";
            this.gridColumn1.MinWidth = 30;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "PRODUCTCODE", "{0:N0}")});
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 100;
            // 
            // gridColumn25
            // 
            this.gridColumn25.Caption = "Tên hàng hóa, dịch vụ";
            this.gridColumn25.FieldName = "PRODUCTNAME";
            this.gridColumn25.MinWidth = 30;
            this.gridColumn25.Name = "gridColumn25";
            this.gridColumn25.OptionsColumn.AllowEdit = false;
            this.gridColumn25.Visible = true;
            this.gridColumn25.VisibleIndex = 1;
            this.gridColumn25.Width = 350;
            // 
            // gridColumn16
            // 
            this.gridColumn16.Caption = "ĐVT";
            this.gridColumn16.FieldName = "QUANTITYUNITNAME";
            this.gridColumn16.MinWidth = 30;
            this.gridColumn16.Name = "gridColumn16";
            this.gridColumn16.Visible = true;
            this.gridColumn16.VisibleIndex = 2;
            this.gridColumn16.Width = 50;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "Tồn";
            this.gridColumn8.DisplayFormat.FormatString = "#,##0.####";
            this.gridColumn8.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn8.FieldName = "QUANTITY";
            this.gridColumn8.MinWidth = 30;
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 3;
            this.gridColumn8.Width = 60;
            // 
            // colSalePrice
            // 
            this.colSalePrice.Caption = "Giá bán";
            this.colSalePrice.DisplayFormat.FormatString = "N0";
            this.colSalePrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSalePrice.FieldName = "SALEPRICE";
            this.colSalePrice.MinWidth = 30;
            this.colSalePrice.Name = "colSalePrice";
            this.colSalePrice.OptionsColumn.ShowInCustomizationForm = false;
            this.colSalePrice.Visible = true;
            this.colSalePrice.VisibleIndex = 4;
            this.colSalePrice.Width = 100;
            // 
            // colInputPrice
            // 
            this.colInputPrice.Caption = "Giá nhập";
            this.colInputPrice.DisplayFormat.FormatString = "N0";
            this.colInputPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colInputPrice.FieldName = "INPUTPRICE";
            this.colInputPrice.MinWidth = 30;
            this.colInputPrice.Name = "colInputPrice";
            this.colInputPrice.OptionsColumn.ShowInCustomizationForm = false;
            this.colInputPrice.Visible = true;
            this.colInputPrice.VisibleIndex = 5;
            this.colInputPrice.Width = 100;
            // 
            // colRatio
            // 
            this.colRatio.Caption = "Quy cách";
            this.colRatio.DisplayFormat.FormatString = "#,##0.##";
            this.colRatio.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colRatio.FieldName = "RATIO";
            this.colRatio.MinWidth = 30;
            this.colRatio.Name = "colRatio";
            this.colRatio.ToolTip = "= ? đơn vị tính chuẩn";
            this.colRatio.Width = 100;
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
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lkuSearchBy
            // 
            this.lkuSearchBy.EditValue = "";
            this.lkuSearchBy.Location = new System.Drawing.Point(4, 7);
            this.lkuSearchBy.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.lkuSearchBy.Name = "lkuSearchBy";
            this.lkuSearchBy.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lkuSearchBy.Properties.Appearance.Options.UseFont = true;
            this.lkuSearchBy.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lkuSearchBy.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lkuSearchBy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkuSearchBy.Properties.Items.AddRange(new object[] {
            "MÃ",
            "TÊN",
            "BARCODE"});
            this.lkuSearchBy.Properties.NullText = "-- CHỌN --";
            this.lkuSearchBy.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.lkuSearchBy.Size = new System.Drawing.Size(110, 36);
            this.lkuSearchBy.TabIndex = 3;
            this.lkuSearchBy.TabStop = false;
            this.lkuSearchBy.ToolTip = "Hotkeys: F3";
            this.lkuSearchBy.SelectedIndexChanged += new System.EventHandler(this.lkuSearchBy_SelectedIndexChanged);
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.vndQuantity);
            this.panelControl1.Controls.Add(this.lkuSearchBy);
            this.panelControl1.Controls.Add(this.btnUpdate);
            this.panelControl1.Controls.Add(this.textKeyword);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1000, 50);
            this.panelControl1.TabIndex = 0;
            // 
            // vndQuantity
            // 
            this.vndQuantity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.vndQuantity.EditValue = "1.0";
            this.vndQuantity.Location = new System.Drawing.Point(788, 7);
            this.vndQuantity.Margin = new System.Windows.Forms.Padding(4);
            this.vndQuantity.Name = "vndQuantity";
            this.vndQuantity.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndQuantity.Properties.Appearance.Options.UseFont = true;
            this.vndQuantity.Properties.Appearance.Options.UseTextOptions = true;
            this.vndQuantity.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndQuantity.Properties.DisplayFormat.FormatString = "###,###.####";
            this.vndQuantity.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndQuantity.Properties.EditFormat.FormatString = "###,###.####";
            this.vndQuantity.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndQuantity.Properties.Mask.EditMask = "###,###.####";
            this.vndQuantity.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndQuantity.Properties.MaxLength = 9;
            this.vndQuantity.Size = new System.Drawing.Size(100, 36);
            this.vndQuantity.TabIndex = 1;
            this.vndQuantity.EditValueChanged += new System.EventHandler(this.vndQuantity_EditValueChanged);
            this.vndQuantity.GotFocus += new System.EventHandler(this.vndQuantity_GotFocus);
            this.vndQuantity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.vndQuantity_KeyDown);
            // 
            // ProductStoreSearchControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grdMain);
            this.Controls.Add(this.panelControl1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ProductStoreSearchControl";
            this.Size = new System.Drawing.Size(1000, 500);
            this.Load += new System.EventHandler(this.ProductStoreSearchControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.textKeyword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).EndInit();
            this.mnuAction.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchQuantityUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repTextNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repRadioButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinRatio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkuSearchBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.vndQuantity.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit textKeyword;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraGrid.GridControl grdMain;
        private DevExpress.XtraGrid.Views.Grid.GridView grvMain;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repRadioButton;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn16;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit searchQuantityUnit;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn colRatio;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repSpinRatio;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn colSalePrice;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repSpinAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colInputPrice;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn25;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repTextNumber;
        private System.Windows.Forms.Timer timer1;
        private DevExpress.XtraEditors.ComboBoxEdit lkuSearchBy;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.TextEdit vndQuantity;
        private System.Windows.Forms.ContextMenuStrip mnuAction;
        private System.Windows.Forms.ToolStripMenuItem mnuItemSelectNotSum;
    }
}
