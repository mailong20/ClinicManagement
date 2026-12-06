namespace ClinicManagement.DUI.PAGE
{
    partial class ctrlProductQuantityUnit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlProductQuantityUnit));
            this.grdMain = new DevExpress.XtraGrid.GridControl();
            this.grvMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repRadioButton = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colQuantityUnitID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.searchQuantityUnit = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.repositoryItemSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRatio = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repSpinRatio = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colInputPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repSpinAmount = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colSalePrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalePrice2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalePrice3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalePrice4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalePrice5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBarCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colWeight = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.gridColumn25 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn26 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn27 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn28 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn29 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn30 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repTextNumber = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.btnDeleted = new DevExpress.XtraEditors.SimpleButton();
            this.btnAdd = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repRadioButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchQuantityUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinRatio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repTextNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grdMain
            // 
            this.grdMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.grdMain.Location = new System.Drawing.Point(0, 45);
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
            this.grdMain.Size = new System.Drawing.Size(1188, 489);
            this.grdMain.TabIndex = 10;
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
            this.grvMain.ColumnPanelRowHeight = 50;
            this.grvMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn7,
            this.colQuantityUnitID,
            this.colRatio,
            this.colInputPrice,
            this.colSalePrice,
            this.colSalePrice2,
            this.colSalePrice3,
            this.colSalePrice4,
            this.colSalePrice5,
            this.colBarCode,
            this.colWeight,
            this.colIsActive,
            this.gridColumn25,
            this.gridColumn26,
            this.gridColumn27,
            this.gridColumn28,
            this.gridColumn29,
            this.gridColumn30});
            this.grvMain.DetailHeight = 597;
            this.grvMain.FixedLineWidth = 3;
            this.grvMain.GridControl = this.grdMain;
            this.grvMain.Name = "grvMain";
            this.grvMain.OptionsView.ColumnAutoWidth = false;
            this.grvMain.OptionsView.ShowGroupPanel = false;
            this.grvMain.RowHeight = 42;
            this.grvMain.ShowingEditor += new System.ComponentModel.CancelEventHandler(this.grvMain_ShowingEditor);
            this.grvMain.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.grvMain_CellValueChanged);
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "ĐVT chuẩn";
            this.gridColumn7.ColumnEdit = this.repRadioButton;
            this.gridColumn7.FieldName = "IsDefault";
            this.gridColumn7.MinWidth = 27;
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.OptionsColumn.AllowEdit = false;
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 0;
            this.gridColumn7.Width = 60;
            // 
            // repRadioButton
            // 
            this.repRadioButton.AutoHeight = false;
            this.repRadioButton.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.Radio;
            this.repRadioButton.Name = "repRadioButton";
            // 
            // colQuantityUnitID
            // 
            this.colQuantityUnitID.Caption = "Đơn vị tính";
            this.colQuantityUnitID.ColumnEdit = this.searchQuantityUnit;
            this.colQuantityUnitID.FieldName = "QuantityUnitID";
            this.colQuantityUnitID.MinWidth = 27;
            this.colQuantityUnitID.Name = "colQuantityUnitID";
            this.colQuantityUnitID.Visible = true;
            this.colQuantityUnitID.VisibleIndex = 1;
            this.colQuantityUnitID.Width = 80;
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
            // colRatio
            // 
            this.colRatio.Caption = "Quy đổi";
            this.colRatio.ColumnEdit = this.repSpinRatio;
            this.colRatio.FieldName = "Ratio";
            this.colRatio.MinWidth = 27;
            this.colRatio.Name = "colRatio";
            this.colRatio.ToolTip = "= ? đơn vị tính chuẩn";
            this.colRatio.Visible = true;
            this.colRatio.VisibleIndex = 2;
            this.colRatio.Width = 50;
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
            // colInputPrice
            // 
            this.colInputPrice.Caption = "Giá nhập";
            this.colInputPrice.ColumnEdit = this.repSpinAmount;
            this.colInputPrice.FieldName = "InputPrice";
            this.colInputPrice.MinWidth = 27;
            this.colInputPrice.Name = "colInputPrice";
            this.colInputPrice.OptionsColumn.ShowInCustomizationForm = false;
            this.colInputPrice.Visible = true;
            this.colInputPrice.VisibleIndex = 3;
            this.colInputPrice.Width = 100;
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
            // colSalePrice
            // 
            this.colSalePrice.Caption = "Giá bán 1";
            this.colSalePrice.ColumnEdit = this.repSpinAmount;
            this.colSalePrice.FieldName = "SalePrice";
            this.colSalePrice.MinWidth = 27;
            this.colSalePrice.Name = "colSalePrice";
            this.colSalePrice.Visible = true;
            this.colSalePrice.VisibleIndex = 4;
            this.colSalePrice.Width = 100;
            // 
            // colSalePrice2
            // 
            this.colSalePrice2.Caption = "Giá bán 2";
            this.colSalePrice2.ColumnEdit = this.repSpinAmount;
            this.colSalePrice2.FieldName = "SalePrice2";
            this.colSalePrice2.Name = "colSalePrice2";
            this.colSalePrice2.Visible = true;
            this.colSalePrice2.VisibleIndex = 5;
            this.colSalePrice2.Width = 100;
            // 
            // colSalePrice3
            // 
            this.colSalePrice3.Caption = "Giá bán 3";
            this.colSalePrice3.ColumnEdit = this.repSpinAmount;
            this.colSalePrice3.FieldName = "SalePrice3";
            this.colSalePrice3.Name = "colSalePrice3";
            this.colSalePrice3.Visible = true;
            this.colSalePrice3.VisibleIndex = 6;
            this.colSalePrice3.Width = 100;
            // 
            // colSalePrice4
            // 
            this.colSalePrice4.Caption = "Giá bán 4";
            this.colSalePrice4.ColumnEdit = this.repSpinAmount;
            this.colSalePrice4.FieldName = "SalePrice4";
            this.colSalePrice4.Name = "colSalePrice4";
            this.colSalePrice4.Visible = true;
            this.colSalePrice4.VisibleIndex = 7;
            this.colSalePrice4.Width = 100;
            // 
            // colSalePrice5
            // 
            this.colSalePrice5.Caption = "Giá bán 5";
            this.colSalePrice5.ColumnEdit = this.repSpinAmount;
            this.colSalePrice5.FieldName = "SalePrice5";
            this.colSalePrice5.Name = "colSalePrice5";
            this.colSalePrice5.Visible = true;
            this.colSalePrice5.VisibleIndex = 8;
            this.colSalePrice5.Width = 100;
            // 
            // colBarCode
            // 
            this.colBarCode.Caption = "BarCode";
            this.colBarCode.FieldName = "BarCode";
            this.colBarCode.MinWidth = 27;
            this.colBarCode.Name = "colBarCode";
            this.colBarCode.Visible = true;
            this.colBarCode.VisibleIndex = 9;
            this.colBarCode.Width = 150;
            // 
            // colWeight
            // 
            this.colWeight.Caption = "Trọng lượng";
            this.colWeight.ColumnEdit = this.repSpinRatio;
            this.colWeight.FieldName = "Weight";
            this.colWeight.MinWidth = 27;
            this.colWeight.Name = "colWeight";
            this.colWeight.ToolTip = "Kg/1 đvt";
            this.colWeight.Visible = true;
            this.colWeight.VisibleIndex = 10;
            this.colWeight.Width = 110;
            // 
            // colIsActive
            // 
            this.colIsActive.Caption = "Kích hoạt";
            this.colIsActive.ColumnEdit = this.repCheckbox;
            this.colIsActive.FieldName = "IsActive";
            this.colIsActive.MinWidth = 27;
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.Visible = true;
            this.colIsActive.VisibleIndex = 11;
            this.colIsActive.Width = 80;
            // 
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
            // 
            // gridColumn25
            // 
            this.gridColumn25.Caption = "Người tạo";
            this.gridColumn25.FieldName = "CreatedUserName";
            this.gridColumn25.MinWidth = 27;
            this.gridColumn25.Name = "gridColumn25";
            this.gridColumn25.OptionsColumn.AllowEdit = false;
            this.gridColumn25.OptionsColumn.TabStop = false;
            this.gridColumn25.Visible = true;
            this.gridColumn25.VisibleIndex = 12;
            this.gridColumn25.Width = 240;
            // 
            // gridColumn26
            // 
            this.gridColumn26.Caption = "Ngày tạo";
            this.gridColumn26.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn26.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn26.FieldName = "CreatedDate";
            this.gridColumn26.MinWidth = 27;
            this.gridColumn26.Name = "gridColumn26";
            this.gridColumn26.OptionsColumn.AllowEdit = false;
            this.gridColumn26.OptionsColumn.TabStop = false;
            this.gridColumn26.Visible = true;
            this.gridColumn26.VisibleIndex = 13;
            this.gridColumn26.Width = 187;
            // 
            // gridColumn27
            // 
            this.gridColumn27.Caption = "Người cập nhật";
            this.gridColumn27.FieldName = "UpdatedUserName";
            this.gridColumn27.MinWidth = 27;
            this.gridColumn27.Name = "gridColumn27";
            this.gridColumn27.OptionsColumn.AllowEdit = false;
            this.gridColumn27.OptionsColumn.TabStop = false;
            this.gridColumn27.Visible = true;
            this.gridColumn27.VisibleIndex = 14;
            this.gridColumn27.Width = 240;
            // 
            // gridColumn28
            // 
            this.gridColumn28.Caption = "Ngày cập nhật";
            this.gridColumn28.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn28.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn28.FieldName = "UpdatedDate";
            this.gridColumn28.MinWidth = 27;
            this.gridColumn28.Name = "gridColumn28";
            this.gridColumn28.OptionsColumn.AllowEdit = false;
            this.gridColumn28.OptionsColumn.TabStop = false;
            this.gridColumn28.Visible = true;
            this.gridColumn28.VisibleIndex = 15;
            this.gridColumn28.Width = 187;
            // 
            // gridColumn29
            // 
            this.gridColumn29.Caption = "Người hủy";
            this.gridColumn29.FieldName = "DeletedUserName";
            this.gridColumn29.MinWidth = 27;
            this.gridColumn29.Name = "gridColumn29";
            this.gridColumn29.OptionsColumn.AllowEdit = false;
            this.gridColumn29.OptionsColumn.TabStop = false;
            this.gridColumn29.Width = 240;
            // 
            // gridColumn30
            // 
            this.gridColumn30.Caption = "Ngày hủy";
            this.gridColumn30.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn30.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn30.FieldName = "DeletedDate";
            this.gridColumn30.MinWidth = 27;
            this.gridColumn30.Name = "gridColumn30";
            this.gridColumn30.OptionsColumn.AllowEdit = false;
            this.gridColumn30.OptionsColumn.TabStop = false;
            this.gridColumn30.Width = 187;
            // 
            // repTextNumber
            // 
            this.repTextNumber.AutoHeight = false;
            this.repTextNumber.MaxLength = 13;
            this.repTextNumber.Name = "repTextNumber";
            // 
            // panelControl2
            // 
            this.panelControl2.Controls.Add(this.btnDeleted);
            this.panelControl2.Controls.Add(this.btnAdd);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl2.Location = new System.Drawing.Point(0, 0);
            this.panelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1188, 45);
            this.panelControl2.TabIndex = 9;
            // 
            // btnDeleted
            // 
            this.btnDeleted.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleted.Appearance.Options.UseFont = true;
            this.btnDeleted.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleted.ImageOptions.Image")));
            this.btnDeleted.Location = new System.Drawing.Point(147, 7);
            this.btnDeleted.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleted.Name = "btnDeleted";
            this.btnDeleted.Size = new System.Drawing.Size(117, 32);
            this.btnDeleted.TabIndex = 2;
            this.btnDeleted.Text = "HỦY";
            this.btnDeleted.Click += new System.EventHandler(this.btnDeleted_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Appearance.Options.UseFont = true;
            this.btnAdd.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.ImageOptions.Image")));
            this.btnAdd.Location = new System.Drawing.Point(22, 7);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(117, 32);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "THÊM MỚI";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // ctrlProductQuantityUnit
            // 
            this.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grdMain);
            this.Controls.Add(this.panelControl2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ctrlProductQuantityUnit";
            this.Size = new System.Drawing.Size(1188, 534);
            this.Load += new System.EventHandler(this.ctrlProductQuantityUnit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repRadioButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchQuantityUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinRatio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repTextNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl grdMain;
        private DevExpress.XtraGrid.Views.Grid.GridView grvMain;
        private DevExpress.XtraGrid.Columns.GridColumn colIsActive;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantityUnitID;
        private DevExpress.XtraGrid.Columns.GridColumn colRatio;
        private DevExpress.XtraGrid.Columns.GridColumn colBarCode;
        private DevExpress.XtraGrid.Columns.GridColumn colSalePrice;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn25;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn26;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn27;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn28;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn29;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn30;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.SimpleButton btnDeleted;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit searchQuantityUnit;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repTextNumber;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repRadioButton;
        private DevExpress.XtraGrid.Columns.GridColumn colInputPrice;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repSpinRatio;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repSpinAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colWeight;
        private DevExpress.XtraGrid.Columns.GridColumn colSalePrice2;
        private DevExpress.XtraGrid.Columns.GridColumn colSalePrice3;
        private DevExpress.XtraGrid.Columns.GridColumn colSalePrice4;
        private DevExpress.XtraGrid.Columns.GridColumn colSalePrice5;
    }
}
