namespace ClinicManagement.DUI.PM
{
    partial class frmQuickSalesOrder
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
            DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions buttonImageOptions5 = new DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuickSalesOrder));
            DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions buttonImageOptions6 = new DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions();
            DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions buttonImageOptions7 = new DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions();
            DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions buttonImageOptions1 = new DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions();
            this.searchProductUnit = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.searchProductUnitView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.textVoucherID = new DevExpress.XtraEditors.TextEdit();
            this.textDescription = new DevExpress.XtraEditors.MemoEdit();
            this.grdMain = new DevExpress.XtraGrid.GridControl();
            this.mnuAction = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuItemInsertDetail = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuItemDeleteDetail = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuItemDeleteAllDetail = new System.Windows.Forms.ToolStripMenuItem();
            this.grvMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIndex = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQuantityUnit = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQuantity = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalePrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repVND = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colDiscountPercent = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colVAT = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repLookVATTYpeID = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.colTotalAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn25 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn26 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn27 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn28 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn29 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn30 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repComboVATTypeID = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            this.grpDetail = new DevExpress.XtraEditors.GroupControl();
            this.dateInputDate = new DevExpress.XtraEditors.DateEdit();
            this.labelDateTime = new DevExpress.XtraEditors.LabelControl();
            this.textCustomerAddress = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.textCustomerPhone = new DevExpress.XtraEditors.TextEdit();
            this.labelResonDeleted = new DevExpress.XtraEditors.LabelControl();
            this.btnDelete = new DevExpress.XtraEditors.SimpleButton();
            this.grpInfo = new DevExpress.XtraEditors.GroupControl();
            this.ucCustomer = new ClinicManagement.DUI.SYSCONTROL.CustomerControl();
            this.ucStoreChanged = new ClinicManagement.DUI.SYSCONTROL.StoreControl();
            this.labelCustomer = new DevExpress.XtraEditors.LabelControl();
            this.ucStore = new ClinicManagement.DUI.SYSCONTROL.StoreControl();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.grpVoucherInfo = new DevExpress.XtraEditors.GroupControl();
            this.textVoucherNo = new DevExpress.XtraEditors.TextEdit();
            this.labelOutputVoucher = new DevExpress.XtraEditors.LabelControl();
            this.ucSalesUser = new ClinicManagement.DUI.SYSCONTROL.SysUserControl();
            this.labelControl19 = new DevExpress.XtraEditors.LabelControl();
            this.ucOutputType = new ClinicManagement.DUI.SYSCONTROL.OutputTypeControl();
            this.labelSalesUser = new DevExpress.XtraEditors.LabelControl();
            this.comboPaymentMethod = new DevExpress.XtraEditors.ComboBoxEdit();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl16 = new DevExpress.XtraEditors.LabelControl();
            this.outputStatusControl1 = new ClinicManagement.DUI.SYSCONTROL.OutputStatusControl();
            this.vndDiscountAmount = new DevExpress.XtraEditors.TextEdit();
            this.labelControl12 = new DevExpress.XtraEditors.LabelControl();
            this.vndDiscountPercent = new DevExpress.XtraEditors.TextEdit();
            this.ucVATType = new ClinicManagement.DUI.SYSCONTROL.VatTypeControl();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            this.vndVATAmount = new DevExpress.XtraEditors.TextEdit();
            this.grpFooter = new DevExpress.XtraEditors.GroupControl();
            this.labelControl20 = new DevExpress.XtraEditors.LabelControl();
            this.vndTotalDebt = new DevExpress.XtraEditors.TextEdit();
            this.labelControl11 = new DevExpress.XtraEditors.LabelControl();
            this.vndBeginDebt = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.vndPaymentFee = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.vndCostTransfer = new DevExpress.XtraEditors.TextEdit();
            this.labelRemainingDebt = new DevExpress.XtraEditors.LabelControl();
            this.vndRemainingDebt = new DevExpress.XtraEditors.TextEdit();
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            this.vndPaid = new DevExpress.XtraEditors.TextEdit();
            this.labelControl14 = new DevExpress.XtraEditors.LabelControl();
            this.vndSurcharge = new DevExpress.XtraEditors.TextEdit();
            this.labelControl13 = new DevExpress.XtraEditors.LabelControl();
            this.vndDiscount = new DevExpress.XtraEditors.TextEdit();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.vndTotalAmount = new DevExpress.XtraEditors.TextEdit();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.vndAmount = new DevExpress.XtraEditors.TextEdit();
            this.chkViewPrint = new DevExpress.XtraEditors.CheckEdit();
            this.buttonPrint = new DevExpress.XtraEditors.SimpleButton();
            this.productStoreSearchControl1 = new ClinicManagement.DUI.SEARCH.ProductStoreSearchControl();
            this.grpSearchProduct = new DevExpress.XtraEditors.GroupControl();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.btnUpdateAndPrint = new DevExpress.XtraEditors.SimpleButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnCreatedOrder = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.searchProductUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchProductUnitView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).BeginInit();
            this.mnuAction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repVND)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repLookVATTYpeID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repComboVATTypeID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetail)).BeginInit();
            this.grpDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateInputDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateInputDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCustomerAddress.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCustomerPhone.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpInfo)).BeginInit();
            this.grpInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpVoucherInfo)).BeginInit();
            this.grpVoucherInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboPaymentMethod.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndDiscountAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndDiscountPercent.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndVATAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpFooter)).BeginInit();
            this.grpFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.vndTotalDebt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndBeginDebt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndPaymentFee.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndCostTransfer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndRemainingDebt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndPaid.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndSurcharge.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndDiscount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndTotalAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkViewPrint.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSearchProduct)).BeginInit();
            this.grpSearchProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            this.SuspendLayout();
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
            this.searchProductUnit.PopupView = this.searchProductUnitView;
            this.searchProductUnit.ValueMember = "PRODUCTSTOREID";
            this.searchProductUnit.EditValueChanged += new System.EventHandler(this.SearchProductUnit_EditValueChanged);
            // 
            // searchProductUnitView
            // 
            this.searchProductUnitView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchProductUnitView.Appearance.HeaderPanel.Options.UseFont = true;
            this.searchProductUnitView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchProductUnitView.Appearance.Row.Options.UseFont = true;
            this.searchProductUnitView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn7,
            this.gridColumn10,
            this.gridColumn8,
            this.gridColumn9});
            this.searchProductUnitView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.searchProductUnitView.Name = "searchProductUnitView";
            this.searchProductUnitView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.searchProductUnitView.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Mã hàng";
            this.gridColumn4.FieldName = "PRODUCTCODE";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 0;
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
            // gridColumn7
            // 
            this.gridColumn7.Caption = "ĐVT";
            this.gridColumn7.FieldName = "QUANTITYUNITNAME";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 2;
            this.gridColumn7.Width = 66;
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
            // gridColumn8
            // 
            this.gridColumn8.Caption = "PRODUCT STORE ID";
            this.gridColumn8.FieldName = "PRODUCTSTOREID";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Width = 20;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "PRODUCT UNIT ID";
            this.gridColumn9.FieldName = "PRODUCTUNITID";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Width = 20;
            // 
            // repCheckbox
            // 
            this.repCheckbox.AutoHeight = false;
            this.repCheckbox.Name = "repCheckbox";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(49, 58);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(60, 18);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Số phiếu:";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(56, 143);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(53, 18);
            this.labelControl5.TabIndex = 7;
            this.labelControl5.Text = "Ghi chú:";
            // 
            // textVoucherID
            // 
            this.textVoucherID.EditValue = "";
            this.textVoucherID.Location = new System.Drawing.Point(116, 53);
            this.textVoucherID.Name = "textVoucherID";
            this.textVoucherID.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.textVoucherID.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textVoucherID.Properties.Appearance.Options.UseBackColor = true;
            this.textVoucherID.Properties.Appearance.Options.UseFont = true;
            this.textVoucherID.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textVoucherID.Properties.MaxLength = 20;
            this.textVoucherID.Size = new System.Drawing.Size(180, 26);
            this.textVoucherID.TabIndex = 1;
            this.textVoucherID.TabStop = false;
            this.textVoucherID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textVoucherID_KeyDown);
            // 
            // textDescription
            // 
            this.textDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textDescription.Location = new System.Drawing.Point(116, 140);
            this.textDescription.Name = "textDescription";
            this.textDescription.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.textDescription.Properties.Appearance.Options.UseFont = true;
            this.textDescription.Properties.MaxLength = 350;
            this.textDescription.Size = new System.Drawing.Size(472, 25);
            this.textDescription.TabIndex = 8;
            // 
            // grdMain
            // 
            this.grdMain.ContextMenuStrip = this.mnuAction;
            this.grdMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grdMain.Location = new System.Drawing.Point(2, 29);
            this.grdMain.MainView = this.grvMain;
            this.grdMain.Name = "grdMain";
            this.grdMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.searchProductUnit,
            this.repComboVATTypeID,
            this.repLookVATTYpeID,
            this.repVND});
            this.grdMain.Size = new System.Drawing.Size(770, 454);
            this.grdMain.TabIndex = 0;
            this.grdMain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grvMain});
            this.grdMain.KeyDown += new System.Windows.Forms.KeyEventHandler(this.grdMain_KeyDown);
            // 
            // mnuAction
            // 
            this.mnuAction.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuAction.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuItemInsertDetail,
            this.mnuItemDeleteDetail,
            this.mnuItemDeleteAllDetail});
            this.mnuAction.Name = "mnuAction";
            this.mnuAction.Size = new System.Drawing.Size(218, 76);
            // 
            // mnuItemInsertDetail
            // 
            this.mnuItemInsertDetail.Enabled = false;
            this.mnuItemInsertDetail.Image = global::ClinicManagement.DUI.Properties.Resources.add_16x16;
            this.mnuItemInsertDetail.Name = "mnuItemInsertDetail";
            this.mnuItemInsertDetail.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuItemInsertDetail.Size = new System.Drawing.Size(217, 24);
            this.mnuItemInsertDetail.Text = "Thêm chi tiết";
            this.mnuItemInsertDetail.Visible = false;
            this.mnuItemInsertDetail.Click += new System.EventHandler(this.mnuItemInsertDetail_Click);
            // 
            // mnuItemDeleteDetail
            // 
            this.mnuItemDeleteDetail.Image = global::ClinicManagement.DUI.Properties.Resources.cancel_16x16;
            this.mnuItemDeleteDetail.Name = "mnuItemDeleteDetail";
            this.mnuItemDeleteDetail.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.mnuItemDeleteDetail.Size = new System.Drawing.Size(217, 24);
            this.mnuItemDeleteDetail.Text = "Xóa chi tiết";
            this.mnuItemDeleteDetail.Click += new System.EventHandler(this.mnuItemDeleteDetail_Click);
            // 
            // mnuItemDeleteAllDetail
            // 
            this.mnuItemDeleteAllDetail.Image = global::ClinicManagement.DUI.Properties.Resources.recycle_bin;
            this.mnuItemDeleteAllDetail.Name = "mnuItemDeleteAllDetail";
            this.mnuItemDeleteAllDetail.Size = new System.Drawing.Size(217, 24);
            this.mnuItemDeleteAllDetail.Text = "Xóa tất cả";
            this.mnuItemDeleteAllDetail.Click += new System.EventHandler(this.mnuItemDeleteAllDetail_Click);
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
            this.grvMain.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grvMain.Appearance.Row.Options.UseFont = true;
            this.grvMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIndex,
            this.gridColumn1,
            this.colProductID,
            this.colProductName,
            this.colQuantityUnit,
            this.colQuantity,
            this.colSalePrice,
            this.colDiscountPercent,
            this.colVAT,
            this.colTotalAmount,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn25,
            this.gridColumn26,
            this.gridColumn27,
            this.gridColumn28,
            this.gridColumn29,
            this.gridColumn30});
            this.grvMain.DetailHeight = 431;
            this.grvMain.GridControl = this.grdMain;
            this.grvMain.Name = "grvMain";
            this.grvMain.OptionsView.ColumnAutoWidth = false;
            this.grvMain.OptionsView.ShowGroupPanel = false;
            this.grvMain.RowHeight = 30;
            this.grvMain.ShowingEditor += new System.ComponentModel.CancelEventHandler(this.grvMain_ShowingEditor);
            this.grvMain.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.grvMain_CellValueChanged);
            this.grvMain.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.grvMain_CellValueChanging);
            // 
            // colIndex
            // 
            this.colIndex.Caption = "STT";
            this.colIndex.FieldName = "OrderIndex";
            this.colIndex.Name = "colIndex";
            this.colIndex.OptionsColumn.AllowEdit = false;
            this.colIndex.Visible = true;
            this.colIndex.VisibleIndex = 0;
            this.colIndex.Width = 40;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Mã";
            this.gridColumn1.FieldName = "ProductCode";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.OptionsColumn.AllowEdit = false;
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 1;
            this.gridColumn1.Width = 120;
            // 
            // colProductID
            // 
            this.colProductID.Caption = "Mã sản phẩm";
            this.colProductID.ColumnEdit = this.searchProductUnit;
            this.colProductID.FieldName = "ProductStoreID";
            this.colProductID.Name = "colProductID";
            this.colProductID.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "ProductUnitID", "{0}")});
            this.colProductID.Width = 100;
            // 
            // colProductName
            // 
            this.colProductName.Caption = "Tên hàng hóa, dịch vụ";
            this.colProductName.FieldName = "ProductName";
            this.colProductName.Name = "colProductName";
            this.colProductName.ToolTip = "Tên sản phẩm";
            this.colProductName.Visible = true;
            this.colProductName.VisibleIndex = 2;
            this.colProductName.Width = 270;
            // 
            // colQuantityUnit
            // 
            this.colQuantityUnit.Caption = "ĐVT";
            this.colQuantityUnit.FieldName = "QuantityUnitName";
            this.colQuantityUnit.Name = "colQuantityUnit";
            this.colQuantityUnit.OptionsColumn.AllowEdit = false;
            this.colQuantityUnit.Visible = true;
            this.colQuantityUnit.VisibleIndex = 3;
            this.colQuantityUnit.Width = 60;
            // 
            // colQuantity
            // 
            this.colQuantity.Caption = "Số lượng";
            this.colQuantity.DisplayFormat.FormatString = "#,##0.####";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colQuantity.FieldName = "Quantity";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Visible = true;
            this.colQuantity.VisibleIndex = 4;
            // 
            // colSalePrice
            // 
            this.colSalePrice.Caption = "Đơn giá";
            this.colSalePrice.ColumnEdit = this.repVND;
            this.colSalePrice.DisplayFormat.FormatString = "#,##0.####";
            this.colSalePrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSalePrice.FieldName = "SalePrice";
            this.colSalePrice.Name = "colSalePrice";
            this.colSalePrice.OptionsColumn.ShowInCustomizationForm = false;
            this.colSalePrice.Visible = true;
            this.colSalePrice.VisibleIndex = 5;
            this.colSalePrice.Width = 90;
            // 
            // repVND
            // 
            this.repVND.AllowMouseWheel = false;
            this.repVND.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repVND.Appearance.Options.UseFont = true;
            this.repVND.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repVND.AppearanceFocused.Options.UseFont = true;
            this.repVND.AppearanceReadOnly.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repVND.AppearanceReadOnly.Options.UseFont = true;
            this.repVND.AutoHeight = false;
            this.repVND.DisplayFormat.FormatString = "#,##0.####";
            this.repVND.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repVND.EditFormat.FormatString = "N4";
            this.repVND.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repVND.Mask.EditMask = "N4";
            this.repVND.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.repVND.MaxLength = 12;
            this.repVND.Name = "repVND";
            this.repVND.NullText = "0";
            // 
            // colDiscountPercent
            // 
            this.colDiscountPercent.Caption = "CK (%)";
            this.colDiscountPercent.DisplayFormat.FormatString = "N2";
            this.colDiscountPercent.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colDiscountPercent.FieldName = "DiscountPercent";
            this.colDiscountPercent.Name = "colDiscountPercent";
            this.colDiscountPercent.OptionsColumn.ShowInCustomizationForm = false;
            this.colDiscountPercent.Visible = true;
            this.colDiscountPercent.VisibleIndex = 6;
            // 
            // colVAT
            // 
            this.colVAT.Caption = "VAT";
            this.colVAT.ColumnEdit = this.repLookVATTYpeID;
            this.colVAT.FieldName = "VATTypeID";
            this.colVAT.Name = "colVAT";
            this.colVAT.OptionsColumn.ShowInCustomizationForm = false;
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
            this.repLookVATTYpeID.EditValueChanged += new System.EventHandler(this.repLookVATTYpeID_EditValueChanged);
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.AppearanceCell.ForeColor = System.Drawing.Color.Red;
            this.colTotalAmount.AppearanceCell.Options.UseForeColor = true;
            this.colTotalAmount.Caption = "Thành tiền";
            this.colTotalAmount.DisplayFormat.FormatString = "N0";
            this.colTotalAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTotalAmount.FieldName = "TotalAmount";
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.OptionsColumn.AllowEdit = false;
            this.colTotalAmount.OptionsColumn.ShowInCustomizationForm = false;
            this.colTotalAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalAmount", "{0:N0}")});
            this.colTotalAmount.Visible = true;
            this.colTotalAmount.VisibleIndex = 7;
            this.colTotalAmount.Width = 110;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Ghi chú";
            this.gridColumn2.FieldName = "Description";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 8;
            this.gridColumn2.Width = 250;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Kích hoạt";
            this.gridColumn3.ColumnEdit = this.repCheckbox;
            this.gridColumn3.FieldName = "IsActive";
            this.gridColumn3.Name = "gridColumn3";
            // 
            // gridColumn25
            // 
            this.gridColumn25.Caption = "Người tạo";
            this.gridColumn25.FieldName = "CreatedUserName";
            this.gridColumn25.Name = "gridColumn25";
            this.gridColumn25.OptionsColumn.AllowEdit = false;
            this.gridColumn25.Width = 180;
            // 
            // gridColumn26
            // 
            this.gridColumn26.Caption = "Ngày tạo";
            this.gridColumn26.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn26.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn26.FieldName = "CreatedDate";
            this.gridColumn26.Name = "gridColumn26";
            this.gridColumn26.OptionsColumn.AllowEdit = false;
            this.gridColumn26.Width = 140;
            // 
            // gridColumn27
            // 
            this.gridColumn27.Caption = "Người cập nhật";
            this.gridColumn27.FieldName = "UpdatedUserName";
            this.gridColumn27.Name = "gridColumn27";
            this.gridColumn27.OptionsColumn.AllowEdit = false;
            this.gridColumn27.Width = 180;
            // 
            // gridColumn28
            // 
            this.gridColumn28.Caption = "Ngày cập nhật";
            this.gridColumn28.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn28.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn28.FieldName = "UpdatedDate";
            this.gridColumn28.Name = "gridColumn28";
            this.gridColumn28.OptionsColumn.AllowEdit = false;
            this.gridColumn28.Width = 140;
            // 
            // gridColumn29
            // 
            this.gridColumn29.Caption = "Người hủy";
            this.gridColumn29.FieldName = "DeletedUserName";
            this.gridColumn29.Name = "gridColumn29";
            this.gridColumn29.OptionsColumn.AllowEdit = false;
            this.gridColumn29.Width = 180;
            // 
            // gridColumn30
            // 
            this.gridColumn30.Caption = "Ngày hủy";
            this.gridColumn30.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn30.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn30.FieldName = "DeletedDate";
            this.gridColumn30.Name = "gridColumn30";
            this.gridColumn30.OptionsColumn.AllowEdit = false;
            this.gridColumn30.Width = 140;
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
            // btnUpdate
            // 
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(1188, 43);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "LƯU - F5";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // grpDetail
            // 
            this.grpDetail.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDetail.Appearance.Options.UseFont = true;
            this.grpDetail.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDetail.AppearanceCaption.Options.UseFont = true;
            this.grpDetail.Controls.Add(this.grdMain);
            buttonImageOptions5.Image = ((System.Drawing.Image)(resources.GetObject("buttonImageOptions5.Image")));
            buttonImageOptions6.Image = global::ClinicManagement.DUI.Properties.Resources.cancel_16x16;
            buttonImageOptions6.Location = DevExpress.XtraEditors.ButtonPanel.ImageLocation.BeforeText;
            buttonImageOptions7.Image = ((System.Drawing.Image)(resources.GetObject("buttonImageOptions7.Image")));
            this.grpDetail.CustomHeaderButtons.AddRange(new DevExpress.XtraEditors.ButtonPanel.IBaseButton[] {
            new DevExpress.XtraEditors.ButtonsPanelControl.GroupBoxButton("", true, buttonImageOptions5, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, null, -1),
            new DevExpress.XtraEditors.ButtonsPanelControl.GroupBoxButton("Xóa", true, buttonImageOptions6, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, null, -1),
            new DevExpress.XtraEditors.ButtonsPanelControl.GroupBoxButton("Xóa tất cả", true, buttonImageOptions7, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, null, -1)});
            this.grpDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetail.Location = new System.Drawing.Point(0, 0);
            this.grpDetail.Name = "grpDetail";
            this.grpDetail.Size = new System.Drawing.Size(774, 485);
            this.grpDetail.TabIndex = 0;
            this.grpDetail.Text = "Thông tin sản phẩm";
            this.grpDetail.CustomButtonClick += new DevExpress.XtraBars.Docking2010.BaseButtonEventHandler(this.grpDetail_CustomButtonClick);
            // 
            // dateInputDate
            // 
            this.dateInputDate.EditValue = null;
            this.dateInputDate.Location = new System.Drawing.Point(410, 55);
            this.dateInputDate.Name = "dateInputDate";
            this.dateInputDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateInputDate.Properties.Appearance.Options.UseFont = true;
            this.dateInputDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateInputDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateInputDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm:ss";
            this.dateInputDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateInputDate.Properties.EditFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.dateInputDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateInputDate.Properties.Mask.EditMask = "dd/MM/yyyy HH:mm";
            this.dateInputDate.Size = new System.Drawing.Size(178, 24);
            this.dateInputDate.TabIndex = 1;
            this.dateInputDate.EditValueChanged += new System.EventHandler(this.dateInputDate_EditValueChanged);
            // 
            // labelDateTime
            // 
            this.labelDateTime.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDateTime.Appearance.Options.UseFont = true;
            this.labelDateTime.Location = new System.Drawing.Point(325, 57);
            this.labelDateTime.Name = "labelDateTime";
            this.labelDateTime.Size = new System.Drawing.Size(62, 18);
            this.labelDateTime.TabIndex = 0;
            this.labelDateTime.Text = "Ngày lập:";
            this.labelDateTime.DoubleClick += new System.EventHandler(this.labelDateTime_DoubleClick);
            // 
            // textCustomerAddress
            // 
            this.textCustomerAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textCustomerAddress.Location = new System.Drawing.Point(233, 111);
            this.textCustomerAddress.Name = "textCustomerAddress";
            this.textCustomerAddress.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCustomerAddress.Properties.Appearance.Options.UseFont = true;
            this.textCustomerAddress.Properties.MaxLength = 500;
            this.textCustomerAddress.Size = new System.Drawing.Size(355, 24);
            this.textCustomerAddress.TabIndex = 6;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(40, 115);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(69, 18);
            this.labelControl4.TabIndex = 4;
            this.labelControl4.Text = "Điện thoại:";
            // 
            // textCustomerPhone
            // 
            this.textCustomerPhone.EditValue = "";
            this.textCustomerPhone.Location = new System.Drawing.Point(116, 111);
            this.textCustomerPhone.Name = "textCustomerPhone";
            this.textCustomerPhone.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCustomerPhone.Properties.Appearance.Options.UseFont = true;
            this.textCustomerPhone.Properties.MaxLength = 50;
            this.textCustomerPhone.Size = new System.Drawing.Size(111, 24);
            this.textCustomerPhone.TabIndex = 5;
            this.textCustomerPhone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textCustomerPhone_KeyDown);
            // 
            // labelResonDeleted
            // 
            this.labelResonDeleted.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelResonDeleted.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelResonDeleted.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelResonDeleted.Appearance.Options.UseFont = true;
            this.labelResonDeleted.Appearance.Options.UseForeColor = true;
            this.labelResonDeleted.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.labelResonDeleted.Location = new System.Drawing.Point(12, 676);
            this.labelResonDeleted.Name = "labelResonDeleted";
            this.labelResonDeleted.Size = new System.Drawing.Size(550, 46);
            this.labelResonDeleted.TabIndex = 8;
            this.labelResonDeleted.Text = "Lý do hủy:";
            this.labelResonDeleted.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Appearance.Options.UseFont = true;
            this.btnDelete.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.cancel_16x16;
            this.btnDelete.Location = new System.Drawing.Point(1314, 680);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(117, 32);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "HỦY PHIẾU";
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // grpInfo
            // 
            this.grpInfo.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInfo.Appearance.Options.UseFont = true;
            this.grpInfo.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInfo.AppearanceCaption.Options.UseFont = true;
            this.grpInfo.Controls.Add(this.ucCustomer);
            this.grpInfo.Controls.Add(this.ucStoreChanged);
            this.grpInfo.Controls.Add(this.labelCustomer);
            this.grpInfo.Controls.Add(this.ucStore);
            this.grpInfo.Controls.Add(this.textDescription);
            this.grpInfo.Controls.Add(this.labelControl4);
            this.grpInfo.Controls.Add(this.labelControl5);
            this.grpInfo.Controls.Add(this.textCustomerPhone);
            this.grpInfo.Controls.Add(this.labelControl7);
            this.grpInfo.Controls.Add(this.textCustomerAddress);
            this.grpInfo.Controls.Add(this.textVoucherID);
            this.grpInfo.Controls.Add(this.labelControl1);
            this.grpInfo.Controls.Add(this.labelDateTime);
            this.grpInfo.Controls.Add(this.dateInputDate);
            this.grpInfo.Location = new System.Drawing.Point(6, 6);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(600, 175);
            this.grpInfo.TabIndex = 0;
            this.grpInfo.Text = "Thông tin chung";
            // 
            // ucCustomer
            // 
            this.ucCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ucCustomer.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucCustomer.Appearance.Options.UseFont = true;
            this.ucCustomer.CustomerID = -1;
            this.ucCustomer.CustomerName = null;
            this.ucCustomer.IsCustomer = false;
            this.ucCustomer.IsSupplier = false;
            this.ucCustomer.Location = new System.Drawing.Point(116, 83);
            this.ucCustomer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucCustomer.Name = "ucCustomer";
            this.ucCustomer.objCustomer = null;
            this.ucCustomer.Size = new System.Drawing.Size(473, 25);
            this.ucCustomer.TabIndex = 3;
            // 
            // ucStoreChanged
            // 
            this.ucStoreChanged.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ucStoreChanged.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucStoreChanged.Appearance.Options.UseFont = true;
            this.ucStoreChanged.IsMultiSelect = false;
            this.ucStoreChanged.Location = new System.Drawing.Point(116, 83);
            this.ucStoreChanged.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucStoreChanged.Name = "ucStoreChanged";
            this.ucStoreChanged.objStore = null;
            this.ucStoreChanged.OldStoreID = -1;
            this.ucStoreChanged.Size = new System.Drawing.Size(472, 25);
            this.ucStoreChanged.StoreID = -1;
            this.ucStoreChanged.StoreIDList = null;
            this.ucStoreChanged.StoreName = null;
            this.ucStoreChanged.TabIndex = 1;
            this.ucStoreChanged.Visible = false;
            // 
            // labelCustomer
            // 
            this.labelCustomer.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCustomer.Appearance.Options.UseFont = true;
            this.labelCustomer.Location = new System.Drawing.Point(27, 87);
            this.labelCustomer.Name = "labelCustomer";
            this.labelCustomer.Size = new System.Drawing.Size(82, 18);
            this.labelCustomer.TabIndex = 2;
            this.labelCustomer.Text = "Khách hàng:";
            // 
            // ucStore
            // 
            this.ucStore.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucStore.Appearance.Options.UseFont = true;
            this.ucStore.IsMultiSelect = false;
            this.ucStore.Location = new System.Drawing.Point(116, 24);
            this.ucStore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucStore.Name = "ucStore";
            this.ucStore.objStore = null;
            this.ucStore.OldStoreID = -1;
            this.ucStore.Size = new System.Drawing.Size(472, 25);
            this.ucStore.StoreID = -1;
            this.ucStore.StoreIDList = null;
            this.ucStore.StoreName = null;
            this.ucStore.TabIndex = 5;
            this.ucStore.TabStop = false;
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(40, 28);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(69, 18);
            this.labelControl7.TabIndex = 4;
            this.labelControl7.Text = "Chi nhánh:";
            // 
            // grpVoucherInfo
            // 
            this.grpVoucherInfo.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpVoucherInfo.Appearance.Options.UseFont = true;
            this.grpVoucherInfo.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpVoucherInfo.AppearanceCaption.Options.UseFont = true;
            this.grpVoucherInfo.Controls.Add(this.textVoucherNo);
            this.grpVoucherInfo.Controls.Add(this.labelOutputVoucher);
            this.grpVoucherInfo.Controls.Add(this.ucSalesUser);
            this.grpVoucherInfo.Controls.Add(this.labelControl19);
            this.grpVoucherInfo.Controls.Add(this.ucOutputType);
            this.grpVoucherInfo.Controls.Add(this.labelSalesUser);
            this.grpVoucherInfo.Controls.Add(this.comboPaymentMethod);
            this.grpVoucherInfo.Controls.Add(this.labelControl6);
            this.grpVoucherInfo.Controls.Add(this.labelControl16);
            this.grpVoucherInfo.Controls.Add(this.outputStatusControl1);
            this.grpVoucherInfo.Location = new System.Drawing.Point(16, 293);
            this.grpVoucherInfo.Name = "grpVoucherInfo";
            this.grpVoucherInfo.Size = new System.Drawing.Size(1376, 147);
            this.grpVoucherInfo.TabIndex = 1;
            this.grpVoucherInfo.Text = "Chứng từ";
            this.grpVoucherInfo.Visible = false;
            // 
            // textVoucherNo
            // 
            this.textVoucherNo.EditValue = "";
            this.textVoucherNo.Location = new System.Drawing.Point(127, 86);
            this.textVoucherNo.Name = "textVoucherNo";
            this.textVoucherNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textVoucherNo.Properties.Appearance.Options.UseFont = true;
            this.textVoucherNo.Properties.MaxLength = 150;
            this.textVoucherNo.Size = new System.Drawing.Size(150, 26);
            this.textVoucherNo.TabIndex = 9;
            this.textVoucherNo.TabStop = false;
            // 
            // labelOutputVoucher
            // 
            this.labelOutputVoucher.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelOutputVoucher.Appearance.Options.UseFont = true;
            this.labelOutputVoucher.Location = new System.Drawing.Point(9, 90);
            this.labelOutputVoucher.Name = "labelOutputVoucher";
            this.labelOutputVoucher.Size = new System.Drawing.Size(66, 18);
            this.labelOutputVoucher.TabIndex = 8;
            this.labelOutputVoucher.Text = "Chứng từ:";
            // 
            // ucSalesUser
            // 
            this.ucSalesUser.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucSalesUser.Appearance.Options.UseFont = true;
            this.ucSalesUser.FullName = null;
            this.ucSalesUser.IsMultiSelect = false;
            this.ucSalesUser.Location = new System.Drawing.Point(337, 87);
            this.ucSalesUser.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucSalesUser.Name = "ucSalesUser";
            this.ucSalesUser.objUser = null;
            this.ucSalesUser.OldUserID = -1;
            this.ucSalesUser.Size = new System.Drawing.Size(162, 25);
            this.ucSalesUser.StoreID = -1;
            this.ucSalesUser.TabIndex = 11;
            this.ucSalesUser.TabStop = false;
            this.ucSalesUser.UserID = -1;
            this.ucSalesUser.UserIDList = null;
            this.ucSalesUser.UserName = null;
            // 
            // labelControl19
            // 
            this.labelControl19.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl19.Appearance.Options.UseFont = true;
            this.labelControl19.Location = new System.Drawing.Point(508, 60);
            this.labelControl19.Name = "labelControl19";
            this.labelControl19.Size = new System.Drawing.Size(92, 18);
            this.labelControl19.TabIndex = 2;
            this.labelControl19.Text = "Hình thức TT:";
            // 
            // ucOutputType
            // 
            this.ucOutputType.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucOutputType.Appearance.Options.UseFont = true;
            this.ucOutputType.IsMultiSelect = false;
            this.ucOutputType.Location = new System.Drawing.Point(127, 58);
            this.ucOutputType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucOutputType.Name = "ucOutputType";
            this.ucOutputType.OldOutputTypeID = -1;
            this.ucOutputType.OutputType = -1;
            this.ucOutputType.OutputTypeID = -1;
            this.ucOutputType.OutputTypeIDList = "";
            this.ucOutputType.OutputTypeName = "";
            this.ucOutputType.Size = new System.Drawing.Size(372, 25);
            this.ucOutputType.TabIndex = 7;
            this.ucOutputType.TabStop = false;
            this.ucOutputType.VoucherTypeID = -1;
            // 
            // labelSalesUser
            // 
            this.labelSalesUser.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSalesUser.Appearance.Options.UseFont = true;
            this.labelSalesUser.Location = new System.Drawing.Point(283, 90);
            this.labelSalesUser.Name = "labelSalesUser";
            this.labelSalesUser.Size = new System.Drawing.Size(43, 18);
            this.labelSalesUser.TabIndex = 10;
            this.labelSalesUser.Text = "NVBH:";
            // 
            // comboPaymentMethod
            // 
            this.comboPaymentMethod.EditValue = "-- HTTT --";
            this.comboPaymentMethod.Location = new System.Drawing.Point(610, 57);
            this.comboPaymentMethod.Name = "comboPaymentMethod";
            this.comboPaymentMethod.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboPaymentMethod.Properties.Appearance.Options.UseFont = true;
            this.comboPaymentMethod.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboPaymentMethod.Properties.AppearanceDropDown.Options.UseFont = true;
            this.comboPaymentMethod.Properties.AppearanceItemHighlight.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboPaymentMethod.Properties.AppearanceItemHighlight.Options.UseFont = true;
            this.comboPaymentMethod.Properties.AppearanceItemSelected.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboPaymentMethod.Properties.AppearanceItemSelected.Options.UseFont = true;
            this.comboPaymentMethod.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboPaymentMethod.Properties.Items.AddRange(new object[] {
            "TM",
            "CK"});
            this.comboPaymentMethod.Properties.NullText = "-- Chọn giới tính --";
            this.comboPaymentMethod.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.comboPaymentMethod.Size = new System.Drawing.Size(157, 24);
            this.comboPaymentMethod.TabIndex = 3;
            this.comboPaymentMethod.TabStop = false;
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(8, 61);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(101, 18);
            this.labelControl6.TabIndex = 6;
            this.labelControl6.Text = "Hình thức xuất:";
            // 
            // labelControl16
            // 
            this.labelControl16.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl16.Appearance.Options.UseFont = true;
            this.labelControl16.Location = new System.Drawing.Point(528, 32);
            this.labelControl16.Name = "labelControl16";
            this.labelControl16.Size = new System.Drawing.Size(72, 18);
            this.labelControl16.TabIndex = 0;
            this.labelControl16.Text = "Trạng thái:";
            // 
            // outputStatusControl1
            // 
            this.outputStatusControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.outputStatusControl1.Appearance.Options.UseFont = true;
            this.outputStatusControl1.IsMultiSelect = false;
            this.outputStatusControl1.Location = new System.Drawing.Point(610, 29);
            this.outputStatusControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.outputStatusControl1.Name = "outputStatusControl1";
            this.outputStatusControl1.OldOutputStatusID = -1;
            this.outputStatusControl1.OutputStatusID = -1;
            this.outputStatusControl1.OutputStatusIDList = "";
            this.outputStatusControl1.OutputStatusName = "";
            this.outputStatusControl1.Size = new System.Drawing.Size(157, 25);
            this.outputStatusControl1.TabIndex = 1;
            this.outputStatusControl1.TabStop = false;
            // 
            // vndDiscountAmount
            // 
            this.vndDiscountAmount.EditValue = "0";
            this.vndDiscountAmount.Location = new System.Drawing.Point(168, 55);
            this.vndDiscountAmount.Name = "vndDiscountAmount";
            this.vndDiscountAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndDiscountAmount.Properties.Appearance.Options.UseFont = true;
            this.vndDiscountAmount.Properties.Appearance.Options.UseTextOptions = true;
            this.vndDiscountAmount.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndDiscountAmount.Properties.DisplayFormat.FormatString = "N0";
            this.vndDiscountAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndDiscountAmount.Properties.EditFormat.FormatString = "N0";
            this.vndDiscountAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndDiscountAmount.Properties.Mask.EditMask = "N0";
            this.vndDiscountAmount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndDiscountAmount.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndDiscountAmount.Properties.MaxLength = 23;
            this.vndDiscountAmount.Properties.ReadOnly = true;
            this.vndDiscountAmount.Size = new System.Drawing.Size(106, 24);
            this.vndDiscountAmount.TabIndex = 16;
            this.vndDiscountAmount.TabStop = false;
            // 
            // labelControl12
            // 
            this.labelControl12.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl12.Appearance.Options.UseFont = true;
            this.labelControl12.Location = new System.Drawing.Point(44, 58);
            this.labelControl12.Name = "labelControl12";
            this.labelControl12.Size = new System.Drawing.Size(43, 18);
            this.labelControl12.TabIndex = 4;
            this.labelControl12.Text = "CK %:";
            // 
            // vndDiscountPercent
            // 
            this.vndDiscountPercent.EditValue = "0.00";
            this.vndDiscountPercent.Location = new System.Drawing.Point(93, 55);
            this.vndDiscountPercent.Name = "vndDiscountPercent";
            this.vndDiscountPercent.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndDiscountPercent.Properties.Appearance.Options.UseFont = true;
            this.vndDiscountPercent.Properties.Appearance.Options.UseTextOptions = true;
            this.vndDiscountPercent.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndDiscountPercent.Properties.DisplayFormat.FormatString = "N2";
            this.vndDiscountPercent.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndDiscountPercent.Properties.EditFormat.FormatString = "N2";
            this.vndDiscountPercent.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndDiscountPercent.Properties.Mask.EditMask = "N2";
            this.vndDiscountPercent.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndDiscountPercent.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndDiscountPercent.Properties.MaxLength = 15;
            this.vndDiscountPercent.Size = new System.Drawing.Size(69, 24);
            this.vndDiscountPercent.TabIndex = 5;
            this.vndDiscountPercent.TabStop = false;
            this.vndDiscountPercent.EditValueChanged += new System.EventHandler(this.vndDiscountPercent_EditValueChanged);
            this.vndDiscountPercent.GotFocus += new System.EventHandler(this.VndDiscountPercent_GotFocus);
            // 
            // ucVATType
            // 
            this.ucVATType.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucVATType.Appearance.Options.UseFont = true;
            this.ucVATType.IsLoad = false;
            this.ucVATType.Location = new System.Drawing.Point(93, 83);
            this.ucVATType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucVATType.Name = "ucVATType";
            this.ucVATType.Size = new System.Drawing.Size(69, 25);
            this.ucVATType.TabIndex = 7;
            this.ucVATType.TabStop = false;
            this.ucVATType.VAT = 0;
            this.ucVATType.VatTypeID = -1;
            this.ucVATType.VatTypeName = "";
            // 
            // labelControl10
            // 
            this.labelControl10.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl10.Appearance.Options.UseFont = true;
            this.labelControl10.Location = new System.Drawing.Point(15, 86);
            this.labelControl10.Name = "labelControl10";
            this.labelControl10.Size = new System.Drawing.Size(72, 18);
            this.labelControl10.TabIndex = 6;
            this.labelControl10.Text = "Thuế suất:";
            // 
            // vndVATAmount
            // 
            this.vndVATAmount.EditValue = "0";
            this.vndVATAmount.Location = new System.Drawing.Point(168, 83);
            this.vndVATAmount.Name = "vndVATAmount";
            this.vndVATAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndVATAmount.Properties.Appearance.Options.UseFont = true;
            this.vndVATAmount.Properties.Appearance.Options.UseTextOptions = true;
            this.vndVATAmount.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndVATAmount.Properties.DisplayFormat.FormatString = "N0";
            this.vndVATAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndVATAmount.Properties.EditFormat.FormatString = "N0";
            this.vndVATAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndVATAmount.Properties.Mask.EditMask = "N0";
            this.vndVATAmount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndVATAmount.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndVATAmount.Properties.MaxLength = 23;
            this.vndVATAmount.Properties.ReadOnly = true;
            this.vndVATAmount.Size = new System.Drawing.Size(106, 24);
            this.vndVATAmount.TabIndex = 17;
            this.vndVATAmount.TabStop = false;
            // 
            // grpFooter
            // 
            this.grpFooter.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFooter.Appearance.Options.UseFont = true;
            this.grpFooter.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFooter.AppearanceCaption.Options.UseFont = true;
            this.grpFooter.Controls.Add(this.labelControl20);
            this.grpFooter.Controls.Add(this.vndTotalDebt);
            this.grpFooter.Controls.Add(this.labelControl11);
            this.grpFooter.Controls.Add(this.vndBeginDebt);
            this.grpFooter.Controls.Add(this.labelControl3);
            this.grpFooter.Controls.Add(this.vndPaymentFee);
            this.grpFooter.Controls.Add(this.labelControl2);
            this.grpFooter.Controls.Add(this.vndCostTransfer);
            this.grpFooter.Controls.Add(this.labelRemainingDebt);
            this.grpFooter.Controls.Add(this.vndRemainingDebt);
            this.grpFooter.Controls.Add(this.labelControl15);
            this.grpFooter.Controls.Add(this.vndDiscountAmount);
            this.grpFooter.Controls.Add(this.vndPaid);
            this.grpFooter.Controls.Add(this.labelControl12);
            this.grpFooter.Controls.Add(this.labelControl14);
            this.grpFooter.Controls.Add(this.vndSurcharge);
            this.grpFooter.Controls.Add(this.vndDiscountPercent);
            this.grpFooter.Controls.Add(this.ucVATType);
            this.grpFooter.Controls.Add(this.labelControl13);
            this.grpFooter.Controls.Add(this.labelControl10);
            this.grpFooter.Controls.Add(this.vndDiscount);
            this.grpFooter.Controls.Add(this.vndVATAmount);
            this.grpFooter.Controls.Add(this.labelControl9);
            this.grpFooter.Controls.Add(this.vndTotalAmount);
            this.grpFooter.Controls.Add(this.labelControl8);
            this.grpFooter.Controls.Add(this.vndAmount);
            this.grpFooter.Location = new System.Drawing.Point(612, 6);
            this.grpFooter.Name = "grpFooter";
            this.grpFooter.Size = new System.Drawing.Size(575, 175);
            this.grpFooter.TabIndex = 2;
            this.grpFooter.Text = "Tổng cộng";
            // 
            // labelControl20
            // 
            this.labelControl20.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl20.Appearance.Options.UseFont = true;
            this.labelControl20.Location = new System.Drawing.Point(319, 34);
            this.labelControl20.Name = "labelControl20";
            this.labelControl20.Size = new System.Drawing.Size(74, 18);
            this.labelControl20.TabIndex = 29;
            this.labelControl20.Text = "Tổng tiền:";
            // 
            // vndTotalDebt
            // 
            this.vndTotalDebt.EditValue = "0";
            this.vndTotalDebt.Location = new System.Drawing.Point(124, 166);
            this.vndTotalDebt.Name = "vndTotalDebt";
            this.vndTotalDebt.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndTotalDebt.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.vndTotalDebt.Properties.Appearance.Options.UseFont = true;
            this.vndTotalDebt.Properties.Appearance.Options.UseForeColor = true;
            this.vndTotalDebt.Properties.Appearance.Options.UseTextOptions = true;
            this.vndTotalDebt.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndTotalDebt.Properties.DisplayFormat.FormatString = "N0";
            this.vndTotalDebt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndTotalDebt.Properties.EditFormat.FormatString = "N0";
            this.vndTotalDebt.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndTotalDebt.Properties.Mask.EditMask = "N0";
            this.vndTotalDebt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndTotalDebt.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndTotalDebt.Properties.MaxLength = 23;
            this.vndTotalDebt.Properties.ReadOnly = true;
            this.vndTotalDebt.Size = new System.Drawing.Size(150, 30);
            this.vndTotalDebt.TabIndex = 30;
            this.vndTotalDebt.TabStop = false;
            this.vndTotalDebt.Visible = false;
            // 
            // labelControl11
            // 
            this.labelControl11.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl11.Appearance.Options.UseFont = true;
            this.labelControl11.Location = new System.Drawing.Point(62, 142);
            this.labelControl11.Name = "labelControl11";
            this.labelControl11.Size = new System.Drawing.Size(47, 18);
            this.labelControl11.TabIndex = 28;
            this.labelControl11.Text = "Nợ cũ:";
            this.labelControl11.Visible = false;
            // 
            // vndBeginDebt
            // 
            this.vndBeginDebt.EditValue = "0";
            this.vndBeginDebt.Location = new System.Drawing.Point(124, 139);
            this.vndBeginDebt.Name = "vndBeginDebt";
            this.vndBeginDebt.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndBeginDebt.Properties.Appearance.Options.UseFont = true;
            this.vndBeginDebt.Properties.Appearance.Options.UseTextOptions = true;
            this.vndBeginDebt.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndBeginDebt.Properties.DisplayFormat.FormatString = "N0";
            this.vndBeginDebt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndBeginDebt.Properties.EditFormat.FormatString = "N0";
            this.vndBeginDebt.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndBeginDebt.Properties.Mask.EditMask = "N0";
            this.vndBeginDebt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndBeginDebt.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndBeginDebt.Properties.MaxLength = 15;
            this.vndBeginDebt.Properties.ReadOnly = true;
            this.vndBeginDebt.Size = new System.Drawing.Size(150, 24);
            this.vndBeginDebt.TabIndex = 27;
            this.vndBeginDebt.TabStop = false;
            this.vndBeginDebt.Visible = false;
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(10, 235);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(84, 18);
            this.labelControl3.TabIndex = 8;
            this.labelControl3.Text = "- Phí dịch vụ:";
            this.labelControl3.Visible = false;
            // 
            // vndPaymentFee
            // 
            this.vndPaymentFee.EditValue = "0";
            this.vndPaymentFee.Location = new System.Drawing.Point(124, 232);
            this.vndPaymentFee.Name = "vndPaymentFee";
            this.vndPaymentFee.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndPaymentFee.Properties.Appearance.Options.UseFont = true;
            this.vndPaymentFee.Properties.Appearance.Options.UseTextOptions = true;
            this.vndPaymentFee.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndPaymentFee.Properties.DisplayFormat.FormatString = "N0";
            this.vndPaymentFee.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndPaymentFee.Properties.EditFormat.FormatString = "N0";
            this.vndPaymentFee.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndPaymentFee.Properties.Mask.EditMask = "N0";
            this.vndPaymentFee.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndPaymentFee.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndPaymentFee.Properties.MaxLength = 15;
            this.vndPaymentFee.Size = new System.Drawing.Size(150, 24);
            this.vndPaymentFee.TabIndex = 7;
            this.vndPaymentFee.Visible = false;
            this.vndPaymentFee.EditValueChanged += new System.EventHandler(this.vndPaymentFee_EditValueChanged);
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(9, 206);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(109, 18);
            this.labelControl2.TabIndex = 6;
            this.labelControl2.Text = "- Phí thanh toán:";
            this.labelControl2.Visible = false;
            // 
            // vndCostTransfer
            // 
            this.vndCostTransfer.EditValue = "0";
            this.vndCostTransfer.Location = new System.Drawing.Point(124, 203);
            this.vndCostTransfer.Name = "vndCostTransfer";
            this.vndCostTransfer.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndCostTransfer.Properties.Appearance.Options.UseFont = true;
            this.vndCostTransfer.Properties.Appearance.Options.UseTextOptions = true;
            this.vndCostTransfer.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndCostTransfer.Properties.DisplayFormat.FormatString = "#,###,###,##0.##";
            this.vndCostTransfer.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndCostTransfer.Properties.EditFormat.FormatString = "#,###,###,##0.##";
            this.vndCostTransfer.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndCostTransfer.Properties.Mask.EditMask = "#,###,###,##0.##";
            this.vndCostTransfer.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndCostTransfer.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndCostTransfer.Properties.MaxLength = 15;
            this.vndCostTransfer.Size = new System.Drawing.Size(150, 24);
            this.vndCostTransfer.TabIndex = 5;
            this.vndCostTransfer.Visible = false;
            this.vndCostTransfer.EditValueChanged += new System.EventHandler(this.vndCostTransfer_EditValueChanged);
            // 
            // labelRemainingDebt
            // 
            this.labelRemainingDebt.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRemainingDebt.Appearance.Options.UseFont = true;
            this.labelRemainingDebt.Appearance.Options.UseTextOptions = true;
            this.labelRemainingDebt.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.labelRemainingDebt.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.labelRemainingDebt.Location = new System.Drawing.Point(297, 98);
            this.labelRemainingDebt.Name = "labelRemainingDebt";
            this.labelRemainingDebt.Size = new System.Drawing.Size(96, 22);
            this.labelRemainingDebt.TabIndex = 14;
            this.labelRemainingDebt.Text = "Còn lại:";
            // 
            // vndRemainingDebt
            // 
            this.vndRemainingDebt.EditValue = "0";
            this.vndRemainingDebt.Location = new System.Drawing.Point(408, 96);
            this.vndRemainingDebt.Name = "vndRemainingDebt";
            this.vndRemainingDebt.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndRemainingDebt.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.vndRemainingDebt.Properties.Appearance.Options.UseFont = true;
            this.vndRemainingDebt.Properties.Appearance.Options.UseForeColor = true;
            this.vndRemainingDebt.Properties.Appearance.Options.UseTextOptions = true;
            this.vndRemainingDebt.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndRemainingDebt.Properties.DisplayFormat.FormatString = "N0";
            this.vndRemainingDebt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndRemainingDebt.Properties.EditFormat.FormatString = "N0";
            this.vndRemainingDebt.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndRemainingDebt.Properties.Mask.EditMask = "N0";
            this.vndRemainingDebt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndRemainingDebt.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndRemainingDebt.Properties.MaxLength = 23;
            this.vndRemainingDebt.Properties.ReadOnly = true;
            this.vndRemainingDebt.Size = new System.Drawing.Size(150, 26);
            this.vndRemainingDebt.TabIndex = 15;
            this.vndRemainingDebt.TabStop = false;
            // 
            // labelControl15
            // 
            this.labelControl15.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl15.Appearance.Options.UseFont = true;
            this.labelControl15.Location = new System.Drawing.Point(306, 68);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(87, 18);
            this.labelControl15.TabIndex = 4;
            this.labelControl15.Text = "Thanh toán:";
            // 
            // vndPaid
            // 
            this.vndPaid.EditValue = "0";
            this.vndPaid.Location = new System.Drawing.Point(408, 64);
            this.vndPaid.Name = "vndPaid";
            this.vndPaid.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndPaid.Properties.Appearance.ForeColor = System.Drawing.Color.Green;
            this.vndPaid.Properties.Appearance.Options.UseFont = true;
            this.vndPaid.Properties.Appearance.Options.UseForeColor = true;
            this.vndPaid.Properties.Appearance.Options.UseTextOptions = true;
            this.vndPaid.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndPaid.Properties.DisplayFormat.FormatString = "N0";
            this.vndPaid.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndPaid.Properties.EditFormat.FormatString = "N0";
            this.vndPaid.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndPaid.Properties.Mask.EditMask = "N0";
            this.vndPaid.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndPaid.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndPaid.Properties.MaxLength = 15;
            this.vndPaid.Size = new System.Drawing.Size(150, 26);
            this.vndPaid.TabIndex = 5;
            this.vndPaid.EditValueChanged += new System.EventHandler(this.vndPaid_EditValueChanged);
            this.vndPaid.GotFocus += new System.EventHandler(this.VndDiscountPercent_GotFocus);
            // 
            // labelControl14
            // 
            this.labelControl14.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl14.Appearance.Options.UseFont = true;
            this.labelControl14.Location = new System.Drawing.Point(338, 147);
            this.labelControl14.Name = "labelControl14";
            this.labelControl14.Size = new System.Drawing.Size(55, 18);
            this.labelControl14.TabIndex = 0;
            this.labelControl14.Text = "Phụ thu:";
            this.labelControl14.Visible = false;
            // 
            // vndSurcharge
            // 
            this.vndSurcharge.EditValue = "0";
            this.vndSurcharge.Location = new System.Drawing.Point(408, 144);
            this.vndSurcharge.Name = "vndSurcharge";
            this.vndSurcharge.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndSurcharge.Properties.Appearance.Options.UseFont = true;
            this.vndSurcharge.Properties.Appearance.Options.UseTextOptions = true;
            this.vndSurcharge.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndSurcharge.Properties.DisplayFormat.FormatString = "N0";
            this.vndSurcharge.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndSurcharge.Properties.EditFormat.FormatString = "N0";
            this.vndSurcharge.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndSurcharge.Properties.Mask.EditMask = "N0";
            this.vndSurcharge.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndSurcharge.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndSurcharge.Properties.MaxLength = 15;
            this.vndSurcharge.Size = new System.Drawing.Size(150, 24);
            this.vndSurcharge.TabIndex = 1;
            this.vndSurcharge.Visible = false;
            this.vndSurcharge.EditValueChanged += new System.EventHandler(this.vndSurcharge_EditValueChanged);
            this.vndSurcharge.GotFocus += new System.EventHandler(this.VndDiscountPercent_GotFocus);
            // 
            // labelControl13
            // 
            this.labelControl13.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl13.Appearance.Options.UseFont = true;
            this.labelControl13.Location = new System.Drawing.Point(21, 114);
            this.labelControl13.Name = "labelControl13";
            this.labelControl13.Size = new System.Drawing.Size(66, 18);
            this.labelControl13.TabIndex = 2;
            this.labelControl13.Text = "Giảm tiền:";
            // 
            // vndDiscount
            // 
            this.vndDiscount.EditValue = "0";
            this.vndDiscount.Location = new System.Drawing.Point(93, 111);
            this.vndDiscount.Name = "vndDiscount";
            this.vndDiscount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndDiscount.Properties.Appearance.ForeColor = System.Drawing.Color.Green;
            this.vndDiscount.Properties.Appearance.Options.UseFont = true;
            this.vndDiscount.Properties.Appearance.Options.UseForeColor = true;
            this.vndDiscount.Properties.Appearance.Options.UseTextOptions = true;
            this.vndDiscount.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndDiscount.Properties.DisplayFormat.FormatString = "N0";
            this.vndDiscount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndDiscount.Properties.EditFormat.FormatString = "N0";
            this.vndDiscount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndDiscount.Properties.Mask.EditMask = "N0";
            this.vndDiscount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndDiscount.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndDiscount.Properties.MaxLength = 15;
            this.vndDiscount.Size = new System.Drawing.Size(181, 24);
            this.vndDiscount.TabIndex = 3;
            this.vndDiscount.EditValueChanged += new System.EventHandler(this.vndDiscount_EditValueChanged);
            this.vndDiscount.GotFocus += new System.EventHandler(this.VndDiscountPercent_GotFocus);
            // 
            // labelControl9
            // 
            this.labelControl9.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Appearance.Options.UseFont = true;
            this.labelControl9.Location = new System.Drawing.Point(-4, 170);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(113, 18);
            this.labelControl9.TabIndex = 19;
            this.labelControl9.Text = "Tổng cộng tiền:";
            this.labelControl9.Visible = false;
            // 
            // vndTotalAmount
            // 
            this.vndTotalAmount.EditValue = "0";
            this.vndTotalAmount.Location = new System.Drawing.Point(408, 28);
            this.vndTotalAmount.Name = "vndTotalAmount";
            this.vndTotalAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndTotalAmount.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.vndTotalAmount.Properties.Appearance.Options.UseFont = true;
            this.vndTotalAmount.Properties.Appearance.Options.UseForeColor = true;
            this.vndTotalAmount.Properties.Appearance.Options.UseTextOptions = true;
            this.vndTotalAmount.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndTotalAmount.Properties.DisplayFormat.FormatString = "N0";
            this.vndTotalAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndTotalAmount.Properties.EditFormat.FormatString = "N0";
            this.vndTotalAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndTotalAmount.Properties.Mask.EditMask = "N0";
            this.vndTotalAmount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndTotalAmount.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndTotalAmount.Properties.MaxLength = 23;
            this.vndTotalAmount.Properties.ReadOnly = true;
            this.vndTotalAmount.Size = new System.Drawing.Size(150, 30);
            this.vndTotalAmount.TabIndex = 20;
            this.vndTotalAmount.TabStop = false;
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl8.Appearance.Options.UseFont = true;
            this.labelControl8.Location = new System.Drawing.Point(12, 31);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(75, 18);
            this.labelControl8.TabIndex = 18;
            this.labelControl8.Text = "Cộng tiền:";
            // 
            // vndAmount
            // 
            this.vndAmount.EditValue = "0";
            this.vndAmount.Location = new System.Drawing.Point(93, 28);
            this.vndAmount.Name = "vndAmount";
            this.vndAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vndAmount.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.vndAmount.Properties.Appearance.Options.UseFont = true;
            this.vndAmount.Properties.Appearance.Options.UseForeColor = true;
            this.vndAmount.Properties.Appearance.Options.UseTextOptions = true;
            this.vndAmount.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.vndAmount.Properties.DisplayFormat.FormatString = "N0";
            this.vndAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndAmount.Properties.EditFormat.FormatString = "N0";
            this.vndAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.vndAmount.Properties.Mask.EditMask = "N0";
            this.vndAmount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.vndAmount.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.vndAmount.Properties.MaxLength = 23;
            this.vndAmount.Properties.ReadOnly = true;
            this.vndAmount.Size = new System.Drawing.Size(181, 24);
            this.vndAmount.TabIndex = 19;
            this.vndAmount.TabStop = false;
            // 
            // chkViewPrint
            // 
            this.chkViewPrint.EditValue = true;
            this.chkViewPrint.Location = new System.Drawing.Point(1311, 123);
            this.chkViewPrint.Name = "chkViewPrint";
            this.chkViewPrint.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkViewPrint.Properties.Appearance.Options.UseFont = true;
            this.chkViewPrint.Properties.Caption = "Xem trước";
            this.chkViewPrint.Size = new System.Drawing.Size(141, 22);
            this.chkViewPrint.TabIndex = 7;
            // 
            // buttonPrint
            // 
            this.buttonPrint.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPrint.Appearance.Options.UseFont = true;
            this.buttonPrint.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.print_16x16;
            this.buttonPrint.Location = new System.Drawing.Point(1188, 117);
            this.buttonPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(117, 32);
            this.buttonPrint.TabIndex = 6;
            this.buttonPrint.Text = "IN PHIẾU";
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // productStoreSearchControl1
            // 
            this.productStoreSearchControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productStoreSearchControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productStoreSearchControl1.Location = new System.Drawing.Point(2, 29);
            this.productStoreSearchControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.productStoreSearchControl1.Name = "productStoreSearchControl1";
            this.productStoreSearchControl1.PriceMode = 0;
            this.productStoreSearchControl1.Size = new System.Drawing.Size(646, 454);
            this.productStoreSearchControl1.StoreID = 0;
            this.productStoreSearchControl1.TabIndex = 11;
            // 
            // grpSearchProduct
            // 
            this.grpSearchProduct.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSearchProduct.Appearance.Options.UseFont = true;
            this.grpSearchProduct.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSearchProduct.AppearanceCaption.Options.UseFont = true;
            this.grpSearchProduct.Controls.Add(this.productStoreSearchControl1);
            this.grpSearchProduct.Controls.Add(this.grpVoucherInfo);
            buttonImageOptions1.Image = ((System.Drawing.Image)(resources.GetObject("buttonImageOptions1.Image")));
            this.grpSearchProduct.CustomHeaderButtons.AddRange(new DevExpress.XtraEditors.ButtonPanel.IBaseButton[] {
            new DevExpress.XtraEditors.ButtonsPanelControl.GroupBoxButton("", true, buttonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, null, -1)});
            this.grpSearchProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSearchProduct.Location = new System.Drawing.Point(0, 0);
            this.grpSearchProduct.Name = "grpSearchProduct";
            this.grpSearchProduct.Size = new System.Drawing.Size(650, 485);
            this.grpSearchProduct.TabIndex = 0;
            this.grpSearchProduct.Text = "Tìm kiếm sản phẩm";
            this.grpSearchProduct.CustomButtonClick += new DevExpress.XtraBars.Docking2010.BaseButtonEventHandler(this.grpSearchProduct_CustomButtonClick);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainerControl1.Location = new System.Drawing.Point(6, 185);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.grpSearchProduct);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.grpDetail);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1429, 485);
            this.splitContainerControl1.SplitterPosition = 650;
            this.splitContainerControl1.TabIndex = 1;
            this.splitContainerControl1.Text = "splitContainerControl1";
            this.splitContainerControl1.SplitterPositionChanged += new System.EventHandler(this.splitContainerControl1_SplitterPositionChanged);
            // 
            // btnUpdateAndPrint
            // 
            this.btnUpdateAndPrint.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateAndPrint.Appearance.Options.UseFont = true;
            this.btnUpdateAndPrint.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdateAndPrint.Location = new System.Drawing.Point(1188, 80);
            this.btnUpdateAndPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdateAndPrint.Name = "btnUpdateAndPrint";
            this.btnUpdateAndPrint.Size = new System.Drawing.Size(117, 32);
            this.btnUpdateAndPrint.TabIndex = 5;
            this.btnUpdateAndPrint.Text = "LƯU && IN -F6";
            this.btnUpdateAndPrint.Click += new System.EventHandler(this.btnUpdateAndPrint_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnCreatedOrder
            // 
            this.btnCreatedOrder.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreatedOrder.Appearance.Options.UseFont = true;
            this.btnCreatedOrder.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnCreatedOrder.ImageOptions.Image")));
            this.btnCreatedOrder.Location = new System.Drawing.Point(1188, 6);
            this.btnCreatedOrder.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCreatedOrder.Name = "btnCreatedOrder";
            this.btnCreatedOrder.Size = new System.Drawing.Size(117, 32);
            this.btnCreatedOrder.TabIndex = 3;
            this.btnCreatedOrder.Text = "ĐẶT HÀNG";
            this.btnCreatedOrder.Click += new System.EventHandler(this.btnCreatedOrder_Click);
            // 
            // frmQuickSalesOrder
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1443, 725);
            this.Controls.Add(this.btnCreatedOrder);
            this.Controls.Add(this.btnUpdateAndPrint);
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.chkViewPrint);
            this.Controls.Add(this.buttonPrint);
            this.Controls.Add(this.grpFooter);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.labelResonDeleted);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmQuickSalesOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bán hàng";
            this.Load += new System.EventHandler(this.frmQuickSalesOrder_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmQuickSalesOrder_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.searchProductUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchProductUnitView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).EndInit();
            this.mnuAction.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repVND)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repLookVATTYpeID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repComboVATTypeID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetail)).EndInit();
            this.grpDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dateInputDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateInputDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCustomerAddress.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCustomerPhone.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpInfo)).EndInit();
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpVoucherInfo)).EndInit();
            this.grpVoucherInfo.ResumeLayout(false);
            this.grpVoucherInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textVoucherNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboPaymentMethod.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndDiscountAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndDiscountPercent.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndVATAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpFooter)).EndInit();
            this.grpFooter.ResumeLayout(false);
            this.grpFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.vndTotalDebt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndBeginDebt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndPaymentFee.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndCostTransfer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndRemainingDebt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndPaid.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndSurcharge.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndDiscount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndTotalAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vndAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkViewPrint.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSearchProduct)).EndInit();
            this.grpSearchProduct.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        

        #endregion
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.TextEdit textVoucherID;
        private DevExpress.XtraEditors.MemoEdit textDescription;
        private DevExpress.XtraGrid.GridControl grdMain;
        private DevExpress.XtraGrid.Views.Grid.GridView grvMain;
        private DevExpress.XtraGrid.Columns.GridColumn colProductID;
        private DevExpress.XtraGrid.Columns.GridColumn colProductName;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantityUnit;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn25;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn26;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn27;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn28;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn29;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn30;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.GroupControl grpDetail;
        private DevExpress.XtraEditors.DateEdit dateInputDate;
        private DevExpress.XtraEditors.LabelControl labelDateTime;
        private DevExpress.XtraEditors.TextEdit textCustomerAddress;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.TextEdit textCustomerPhone;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantity;
        private DevExpress.XtraGrid.Columns.GridColumn colSalePrice;
        private DevExpress.XtraEditors.LabelControl labelResonDeleted;
        private DevExpress.XtraEditors.SimpleButton btnDelete;
        private DevExpress.XtraEditors.GroupControl grpInfo;
        private DevExpress.XtraEditors.GroupControl grpVoucherInfo;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.LabelControl labelCustomer;
        private DevExpress.XtraEditors.GroupControl grpFooter;
        private DevExpress.XtraEditors.TextEdit vndAmount;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.TextEdit vndTotalAmount;
        private DevExpress.XtraEditors.LabelControl labelControl10;
        private DevExpress.XtraEditors.TextEdit vndVATAmount;
        private SYSCONTROL.VatTypeControl ucVATType;
        private DevExpress.XtraEditors.TextEdit vndDiscountPercent;
        private DevExpress.XtraEditors.LabelControl labelControl12;
        private DevExpress.XtraEditors.TextEdit vndDiscountAmount;
        private DevExpress.XtraEditors.TextEdit vndDiscount;
        private DevExpress.XtraEditors.LabelControl labelControl14;
        private DevExpress.XtraEditors.TextEdit vndSurcharge;
        private DevExpress.XtraEditors.LabelControl labelControl15;
        private DevExpress.XtraEditors.TextEdit vndPaid;
        private DevExpress.XtraEditors.LabelControl labelRemainingDebt;
        private DevExpress.XtraEditors.TextEdit vndRemainingDebt;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit searchProductUnit; 
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Columns.GridColumn colDiscountPercent;
        private DevExpress.XtraGrid.Columns.GridColumn colVAT;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalAmount;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraEditors.CheckEdit chkViewPrint;
        private DevExpress.XtraEditors.SimpleButton buttonPrint;
        private SEARCH.ProductStoreSearchControl productStoreSearchControl1;
        private DevExpress.XtraEditors.GroupControl grpSearchProduct;
        private DevExpress.XtraGrid.Views.Grid.GridView searchProductUnitView;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repLookVATTYpeID;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repComboVATTypeID;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private System.Windows.Forms.ContextMenuStrip mnuAction;
        private System.Windows.Forms.ToolStripMenuItem mnuItemDeleteDetail;
        private System.Windows.Forms.ToolStripMenuItem mnuItemInsertDetail;
        private DevExpress.XtraEditors.LabelControl labelSalesUser;
        private SYSCONTROL.OutputTypeControl ucOutputType;
        private SYSCONTROL.CustomerControl ucCustomer;
        private SYSCONTROL.StoreControl ucStore;
        private SYSCONTROL.StoreControl ucStoreChanged;
        private DevExpress.XtraEditors.SimpleButton btnUpdateAndPrint;
        private SYSCONTROL.SysUserControl ucSalesUser;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repVND;
        private DevExpress.XtraGrid.Columns.GridColumn colIndex;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.TextEdit textVoucherNo;
        private DevExpress.XtraEditors.LabelControl labelOutputVoucher;
        private DevExpress.XtraEditors.LabelControl labelControl16;
        private SYSCONTROL.OutputStatusControl outputStatusControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl19;
        private DevExpress.XtraEditors.ComboBoxEdit comboPaymentMethod;
        private DevExpress.XtraEditors.TextEdit vndPaymentFee;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit vndCostTransfer;
        private DevExpress.XtraEditors.LabelControl labelControl13;
        private DevExpress.XtraEditors.TextEdit vndBeginDebt;
        private System.Windows.Forms.Timer timer1;
        private DevExpress.XtraEditors.LabelControl labelControl11;
        private DevExpress.XtraEditors.LabelControl labelControl20;
        private DevExpress.XtraEditors.TextEdit vndTotalDebt;
        private DevExpress.XtraEditors.SimpleButton btnCreatedOrder;
        private System.Windows.Forms.ToolStripMenuItem mnuItemDeleteAllDetail;
    }
}