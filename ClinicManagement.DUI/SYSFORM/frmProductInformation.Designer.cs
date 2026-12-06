namespace ClinicManagement.DUI.SYSFORM
{
    partial class frmProductInformation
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
            this.mySlider = new DevExpress.XtraEditors.Controls.ImageSlider();
            this.labelDescription = new DevExpress.XtraEditors.LabelControl();
            this.pictureLogo = new DevExpress.XtraEditors.PictureEdit();
            this.repVND = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.repLookVATTYpeID = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.repComboVATTypeID = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.searchProductUnit = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.colBarCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colInputPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalePrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQuantity = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQuantityUnit = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grvMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.grdMain = new DevExpress.XtraGrid.GridControl();
            this.ucStore = new ClinicManagement.DUI.SYSCONTROL.StoreControl();
            this.textBarcode = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelProductName = new DevExpress.XtraEditors.LabelControl();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.mySlider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repVND)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repLookVATTYpeID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repComboVATTypeID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchProductUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBarcode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            this.SuspendLayout();
            // 
            // mySlider
            // 
            this.mySlider.Appearance.BackColor = System.Drawing.Color.White;
            this.mySlider.Appearance.Options.UseBackColor = true;
            this.mySlider.Location = new System.Drawing.Point(14, 46);
            this.mySlider.Name = "mySlider";
            this.mySlider.Size = new System.Drawing.Size(360, 360);
            this.mySlider.TabIndex = 4;
            this.mySlider.Text = "imageSlider1";
            this.mySlider.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Exclamation;
            this.mySlider.Visible = false;
            // 
            // labelDescription
            // 
            this.labelDescription.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDescription.Appearance.Options.UseFont = true;
            this.labelDescription.Appearance.Options.UseTextOptions = true;
            this.labelDescription.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.labelDescription.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.labelDescription.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.labelDescription.Location = new System.Drawing.Point(394, 53);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(611, 70);
            this.labelDescription.TabIndex = 1;
            this.labelDescription.Text = "_";
            // 
            // pictureLogo
            // 
            this.pictureLogo.EditValue = global::ClinicManagement.DUI.Properties.Resources.Logo_NgocNga;
            this.pictureLogo.Location = new System.Drawing.Point(14, 46);
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pictureLogo.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.pictureLogo.Size = new System.Drawing.Size(360, 360);
            this.pictureLogo.TabIndex = 2;
            // 
            // repVND
            // 
            this.repVND.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repVND.Appearance.Options.UseFont = true;
            this.repVND.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repVND.AppearanceFocused.Options.UseFont = true;
            this.repVND.AppearanceReadOnly.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repVND.AppearanceReadOnly.Options.UseFont = true;
            this.repVND.AutoHeight = false;
            this.repVND.DisplayFormat.FormatString = "N0";
            this.repVND.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repVND.EditFormat.FormatString = "N0";
            this.repVND.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repVND.Mask.EditMask = "N0";
            this.repVND.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.repVND.MaxLength = 12;
            this.repVND.Name = "repVND";
            this.repVND.NullText = "0";
            // 
            // repLookVATTYpeID
            // 
            this.repLookVATTYpeID.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repLookVATTYpeID.Appearance.Options.UseFont = true;
            this.repLookVATTYpeID.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repLookVATTYpeID.AppearanceDropDown.Options.UseFont = true;
            this.repLookVATTYpeID.AutoHeight = false;
            this.repLookVATTYpeID.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repLookVATTYpeID.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("VATTYPENAME", "Thuế suất", 60, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("VAT", "VAT", 30, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repLookVATTYpeID.DisplayMember = "VATTYPENAME";
            this.repLookVATTYpeID.Name = "repLookVATTYpeID";
            this.repLookVATTYpeID.ValueMember = "VATTYPEID";
            // 
            // repComboVATTypeID
            // 
            this.repComboVATTypeID.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repComboVATTypeID.Appearance.Options.UseFont = true;
            this.repComboVATTypeID.AutoHeight = false;
            this.repComboVATTypeID.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repComboVATTypeID.Name = "repComboVATTypeID";
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "PRODUCT UNIT ID";
            this.gridColumn9.FieldName = "PRODUCTUNITID";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Width = 20;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "PRODUCT STORE ID";
            this.gridColumn8.FieldName = "PRODUCTSTOREID";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Width = 20;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "Giá xuất";
            this.gridColumn10.DisplayFormat.FormatString = "N0";
            this.gridColumn10.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn10.FieldName = "SALEPRICE";
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.Visible = true;
            this.gridColumn10.VisibleIndex = 3;
            this.gridColumn10.Width = 80;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "ĐVT";
            this.gridColumn7.FieldName = "QUANTITYUNITNAME";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 2;
            this.gridColumn7.Width = 66;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Tên hàng hóa";
            this.gridColumn5.FieldName = "PRODUCTNAME";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 1;
            this.gridColumn5.Width = 125;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Mã hàng";
            this.gridColumn4.FieldName = "PRODUCTCODE";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 0;
            // 
            // gridView1
            // 
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn7,
            this.gridColumn10,
            this.gridColumn8,
            this.gridColumn9});
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // searchProductUnit
            // 
            this.searchProductUnit.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchProductUnit.Appearance.Options.UseFont = true;
            this.searchProductUnit.AutoHeight = false;
            this.searchProductUnit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.searchProductUnit.DisplayMember = "PRODUCTCODE";
            this.searchProductUnit.Name = "searchProductUnit";
            this.searchProductUnit.NullText = "-- Chọn sản phẩm --";
            this.searchProductUnit.PopupView = this.gridView1;
            this.searchProductUnit.ValueMember = "PRODUCTSTOREID";
            // 
            // colBarCode
            // 
            this.colBarCode.Caption = "Mã vạch";
            this.colBarCode.FieldName = "BARCODE";
            this.colBarCode.Name = "colBarCode";
            this.colBarCode.Visible = true;
            this.colBarCode.VisibleIndex = 4;
            this.colBarCode.Width = 150;
            // 
            // colInputPrice
            // 
            this.colInputPrice.AppearanceCell.ForeColor = System.Drawing.Color.Navy;
            this.colInputPrice.AppearanceCell.Options.UseForeColor = true;
            this.colInputPrice.Caption = "Giá Nhập";
            this.colInputPrice.DisplayFormat.FormatString = "N0";
            this.colInputPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colInputPrice.FieldName = "INPUTPRICE";
            this.colInputPrice.Name = "colInputPrice";
            this.colInputPrice.Visible = true;
            this.colInputPrice.VisibleIndex = 3;
            this.colInputPrice.Width = 120;
            // 
            // colSalePrice
            // 
            this.colSalePrice.AppearanceCell.ForeColor = System.Drawing.Color.Red;
            this.colSalePrice.AppearanceCell.Options.UseForeColor = true;
            this.colSalePrice.Caption = "Giá Bán";
            this.colSalePrice.DisplayFormat.FormatString = "N0";
            this.colSalePrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSalePrice.FieldName = "SALEPRICE";
            this.colSalePrice.Name = "colSalePrice";
            this.colSalePrice.Visible = true;
            this.colSalePrice.VisibleIndex = 2;
            this.colSalePrice.Width = 120;
            // 
            // colQuantity
            // 
            this.colQuantity.Caption = "Tồn Kho";
            this.colQuantity.DisplayFormat.FormatString = "#,###,##0.##";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colQuantity.FieldName = "QUANTITY";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Visible = true;
            this.colQuantity.VisibleIndex = 1;
            this.colQuantity.Width = 80;
            // 
            // colQuantityUnit
            // 
            this.colQuantityUnit.Caption = "ĐVT";
            this.colQuantityUnit.FieldName = "QUANTITYUNITNAME";
            this.colQuantityUnit.Name = "colQuantityUnit";
            this.colQuantityUnit.OptionsColumn.AllowEdit = false;
            this.colQuantityUnit.Visible = true;
            this.colQuantityUnit.VisibleIndex = 0;
            // 
            // grvMain
            // 
            this.grvMain.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.grvMain.Appearance.FooterPanel.Options.UseFont = true;
            this.grvMain.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.grvMain.Appearance.GroupFooter.Options.UseFont = true;
            this.grvMain.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grvMain.Appearance.GroupRow.Options.UseFont = true;
            this.grvMain.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grvMain.Appearance.HeaderPanel.Options.UseFont = true;
            this.grvMain.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.grvMain.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.grvMain.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grvMain.Appearance.Row.Options.UseFont = true;
            this.grvMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colQuantityUnit,
            this.colQuantity,
            this.colSalePrice,
            this.colInputPrice,
            this.colBarCode});
            this.grvMain.DetailHeight = 431;
            this.grvMain.GridControl = this.grdMain;
            this.grvMain.Name = "grvMain";
            this.grvMain.OptionsBehavior.Editable = false;
            this.grvMain.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect;
            this.grvMain.OptionsView.ColumnAutoWidth = false;
            this.grvMain.OptionsView.ShowGroupPanel = false;
            this.grvMain.RowHeight = 50;
            // 
            // grdMain
            // 
            this.grdMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grdMain.Location = new System.Drawing.Point(394, 129);
            this.grdMain.MainView = this.grvMain;
            this.grdMain.Name = "grdMain";
            this.grdMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.searchProductUnit,
            this.repComboVATTypeID,
            this.repLookVATTYpeID,
            this.repVND});
            this.grdMain.Size = new System.Drawing.Size(610, 245);
            this.grdMain.TabIndex = 2;
            this.grdMain.TabStop = false;
            this.grdMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grvMain});
            // 
            // ucStore
            // 
            this.ucStore.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucStore.Appearance.Options.UseFont = true;
            this.ucStore.IsMultiSelect = false;
            this.ucStore.Location = new System.Drawing.Point(394, 381);
            this.ucStore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucStore.Name = "ucStore";
            this.ucStore.objStore = null;
            this.ucStore.OldStoreID = -1;
            this.ucStore.Size = new System.Drawing.Size(610, 25);
            this.ucStore.StoreID = -1;
            this.ucStore.StoreIDList = null;
            this.ucStore.StoreName = null;
            this.ucStore.TabIndex = 3;
            this.ucStore.ValueChanged += new System.EventHandler(this.ucStore_ValueChanged);
            // 
            // textBarcode
            // 
            this.textBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBarcode.EditValue = "";
            this.textBarcode.Location = new System.Drawing.Point(341, 58);
            this.textBarcode.MaximumSize = new System.Drawing.Size(300, 0);
            this.textBarcode.Name = "textBarcode";
            this.textBarcode.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textBarcode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBarcode.Properties.Appearance.Options.UseBackColor = true;
            this.textBarcode.Properties.Appearance.Options.UseFont = true;
            this.textBarcode.Properties.Appearance.Options.UseTextOptions = true;
            this.textBarcode.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.textBarcode.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBarcode.Properties.MaxLength = 50;
            this.textBarcode.Size = new System.Drawing.Size(300, 32);
            this.textBarcode.TabIndex = 0;
            this.textBarcode.ToolTip = "Bấm F2 để tiến hành quét mã vạch";
            this.textBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBarcode_KeyDown);
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseBackColor = true;
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Appearance.Options.UseTextOptions = true;
            this.labelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.labelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.labelControl3.Location = new System.Drawing.Point(0, 0);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(1024, 52);
            this.labelControl3.TabIndex = 1;
            this.labelControl3.Text = "TRA CỨU THÔNG TIN SẢN PHẨM";
            // 
            // labelProductName
            // 
            this.labelProductName.Appearance.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProductName.Appearance.ForeColor = System.Drawing.Color.Navy;
            this.labelProductName.Appearance.Options.UseFont = true;
            this.labelProductName.Appearance.Options.UseForeColor = true;
            this.labelProductName.Location = new System.Drawing.Point(394, 14);
            this.labelProductName.Name = "labelProductName";
            this.labelProductName.Size = new System.Drawing.Size(16, 33);
            this.labelProductName.TabIndex = 0;
            this.labelProductName.Text = "_";
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.labelControl3);
            this.panelControl1.Controls.Add(this.textBarcode);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1024, 100);
            this.panelControl1.TabIndex = 0;
            // 
            // panelControl2
            // 
            this.panelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.panelControl2.Controls.Add(this.ucStore);
            this.panelControl2.Controls.Add(this.grdMain);
            this.panelControl2.Controls.Add(this.labelDescription);
            this.panelControl2.Controls.Add(this.labelProductName);
            this.panelControl2.Controls.Add(this.mySlider);
            this.panelControl2.Controls.Add(this.pictureLogo);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl2.Location = new System.Drawing.Point(0, 100);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1024, 489);
            this.panelControl2.TabIndex = 1;
            // 
            // frmProductInformation
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 589);
            this.Controls.Add(this.panelControl2);
            this.Controls.Add(this.panelControl1);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmProductInformation";
            this.Load += new System.EventHandler(this.frmProductInformation_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmProductInformation_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.mySlider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repVND)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repLookVATTYpeID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repComboVATTypeID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchProductUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBarcode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.Controls.ImageSlider mySlider;
        private DevExpress.XtraEditors.LabelControl labelDescription;
        private DevExpress.XtraEditors.PictureEdit pictureLogo;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repVND;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repLookVATTYpeID;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repComboVATTypeID;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit searchProductUnit;
        private DevExpress.XtraGrid.Columns.GridColumn colBarCode;
        private DevExpress.XtraGrid.Columns.GridColumn colInputPrice;
        private DevExpress.XtraGrid.Columns.GridColumn colSalePrice;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantity;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantityUnit;
        private DevExpress.XtraGrid.Views.Grid.GridView grvMain;
        private DevExpress.XtraGrid.GridControl grdMain;
        private SYSCONTROL.StoreControl ucStore;
        private DevExpress.XtraEditors.TextEdit textBarcode;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelProductName;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.PanelControl panelControl2;
    }
}
