namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmCampaign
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCampaign));
            this.btnDeleted = new DevExpress.XtraEditors.SimpleButton();
            this.btnAdd = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.textCampaignCode = new DevExpress.XtraEditors.TextEdit();
            this.textDescription = new DevExpress.XtraEditors.MemoEdit();
            this.textCampaignName = new DevExpress.XtraEditors.TextEdit();
            this.grdMain = new DevExpress.XtraGrid.GridControl();
            this.grvMain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.searchProductUnit = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.repositoryItemSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn33 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repSpinAmount = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheckbox = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.gridColumn25 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn26 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn27 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn28 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn29 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn30 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repTextNumber = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.repRadioButton = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.repSpinRatio = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.chkIsCloseForm = new DevExpress.XtraEditors.CheckEdit();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCampaignCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCampaignName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchProductUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repTextNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repRadioButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinRatio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDeleted
            // 
            this.btnDeleted.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleted.Appearance.Options.UseFont = true;
            this.btnDeleted.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleted.ImageOptions.Image")));
            this.btnDeleted.Location = new System.Drawing.Point(118, 175);
            this.btnDeleted.Name = "btnDeleted";
            this.btnDeleted.Size = new System.Drawing.Size(100, 26);
            this.btnDeleted.TabIndex = 8;
            this.btnDeleted.Text = "HỦY";
            this.btnDeleted.Click += new System.EventHandler(this.BtnDeleted_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Appearance.Options.UseFont = true;
            this.btnAdd.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.ImageOptions.Image")));
            this.btnAdd.Location = new System.Drawing.Point(12, 175);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 26);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "THÊM MỚI";
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 12);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(93, 18);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Mã chiến dịch:";
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(483, 8);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.Properties.Appearance.Options.UseFont = true;
            this.chkIsActive.Properties.Caption = "Kích hoạt";
            this.chkIsActive.Size = new System.Drawing.Size(124, 22);
            this.chkIsActive.TabIndex = 2;
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(12, 65);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(43, 18);
            this.labelControl5.TabIndex = 5;
            this.labelControl5.Text = "Mô tả:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 40);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(99, 18);
            this.labelControl3.TabIndex = 3;
            this.labelControl3.Text = "Tên chiến dịch:";
            // 
            // textCampaignCode
            // 
            this.textCampaignCode.Location = new System.Drawing.Point(113, 9);
            this.textCampaignCode.Name = "textCampaignCode";
            this.textCampaignCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCampaignCode.Properties.Appearance.Options.UseFont = true;
            this.textCampaignCode.Properties.MaxLength = 50;
            this.textCampaignCode.Properties.ReadOnly = true;
            this.textCampaignCode.Size = new System.Drawing.Size(350, 24);
            this.textCampaignCode.TabIndex = 1;
            // 
            // textDescription
            // 
            this.textDescription.Location = new System.Drawing.Point(113, 65);
            this.textDescription.Name = "textDescription";
            this.textDescription.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.textDescription.Properties.Appearance.Options.UseFont = true;
            this.textDescription.Properties.MaxLength = 350;
            this.textDescription.Size = new System.Drawing.Size(350, 104);
            this.textDescription.TabIndex = 6;
            // 
            // textCampaignName
            // 
            this.textCampaignName.Location = new System.Drawing.Point(113, 37);
            this.textCampaignName.Name = "textCampaignName";
            this.textCampaignName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCampaignName.Properties.Appearance.Options.UseFont = true;
            this.textCampaignName.Properties.MaxLength = 500;
            this.textCampaignName.Size = new System.Drawing.Size(350, 24);
            this.textCampaignName.TabIndex = 4;
            // 
            // grdMain
            // 
            this.grdMain.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grdMain.Location = new System.Drawing.Point(11, 28);
            this.grdMain.MainView = this.grvMain;
            this.grdMain.Name = "grdMain";
            this.grdMain.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repCheckbox,
            this.searchProductUnit,
            this.repTextNumber,
            this.repRadioButton,
            this.repSpinRatio,
            this.repSpinAmount});
            this.grdMain.Size = new System.Drawing.Size(646, 215);
            this.grdMain.TabIndex = 9;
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
            this.grvMain.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn33,
            this.gridColumn6,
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
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Mã sản phẩm";
            this.gridColumn1.ColumnEdit = this.searchProductUnit;
            this.gridColumn1.FieldName = "ProductUnitID";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 150;
            // 
            // searchProductUnit
            // 
            this.searchProductUnit.AutoHeight = false;
            this.searchProductUnit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.searchProductUnit.DisplayMember = "PRODUCTCODE";
            this.searchProductUnit.Name = "searchProductUnit";
            this.searchProductUnit.NullText = "-- Chọn sản phẩm --";
            this.searchProductUnit.PopupView = this.repositoryItemSearchLookUpEdit1View;
            this.searchProductUnit.ValueMember = "PRODUCTUNITID";
            this.searchProductUnit.EditValueChanged += new System.EventHandler(this.SearchProductUnit_EditValueChanged);
            // 
            // repositoryItemSearchLookUpEdit1View
            // 
            this.repositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemSearchLookUpEdit1View.Appearance.Row.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn7,
            this.gridColumn8});
            this.repositoryItemSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemSearchLookUpEdit1View.Name = "repositoryItemSearchLookUpEdit1View";
            this.repositoryItemSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsView.ColumnAutoWidth = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Mã";
            this.gridColumn4.FieldName = "PRODUCTCODE";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 0;
            this.gridColumn4.Width = 80;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Tên sản phẩm";
            this.gridColumn5.FieldName = "PRODUCTNAME";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 1;
            this.gridColumn5.Width = 280;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "ĐVT";
            this.gridColumn7.FieldName = "QUANTITYUNITNAME";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 2;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "Id";
            this.gridColumn8.FieldNameSortGroup = "PRODUCTUNITID";
            this.gridColumn8.Name = "gridColumn8";
            // 
            // gridColumn33
            // 
            this.gridColumn33.Caption = "Tên sản phẩm";
            this.gridColumn33.FieldName = "ProductName";
            this.gridColumn33.Name = "gridColumn33";
            this.gridColumn33.OptionsColumn.AllowEdit = false;
            this.gridColumn33.ToolTip = "Tên sản phẩm";
            this.gridColumn33.Visible = true;
            this.gridColumn33.VisibleIndex = 1;
            this.gridColumn33.Width = 270;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "ĐVT";
            this.gridColumn6.FieldName = "QuantityUnitName";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.OptionsColumn.AllowEdit = false;
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 2;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Giá bán";
            this.gridColumn2.ColumnEdit = this.repSpinAmount;
            this.gridColumn2.FieldName = "SalePrice";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 3;
            this.gridColumn2.Width = 120;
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
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Kích hoạt";
            this.gridColumn3.ColumnEdit = this.repCheckbox;
            this.gridColumn3.FieldName = "IsActive";
            this.gridColumn3.Name = "gridColumn3";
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
            // chkIsCloseForm
            // 
            this.chkIsCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsCloseForm.EditValue = true;
            this.chkIsCloseForm.Location = new System.Drawing.Point(390, 470);
            this.chkIsCloseForm.Name = "chkIsCloseForm";
            this.chkIsCloseForm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsCloseForm.Properties.Appearance.Options.UseFont = true;
            this.chkIsCloseForm.Properties.Caption = "Đóng sau khi lưu";
            this.chkIsCloseForm.Size = new System.Drawing.Size(145, 22);
            this.chkIsCloseForm.TabIndex = 10;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.save_16x16;
            this.btnUpdate.Location = new System.Drawing.Point(541, 465);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(117, 32);
            this.btnUpdate.TabIndex = 11;
            this.btnUpdate.Text = "LƯU";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // groupControl2
            // 
            this.groupControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupControl2.Appearance.Options.UseFont = true;
            this.groupControl2.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupControl2.AppearanceCaption.Options.UseFont = true;
            this.groupControl2.Controls.Add(this.grdMain);
            this.groupControl2.Location = new System.Drawing.Point(1, 207);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(668, 250);
            this.groupControl2.TabIndex = 26;
            this.groupControl2.Text = "Thông tin sản phẩm";
            // 
            // frmCampaign
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(670, 510);
            this.Controls.Add(this.groupControl2);
            this.Controls.Add(this.chkIsCloseForm);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDeleted);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.textCampaignCode);
            this.Controls.Add(this.textDescription);
            this.Controls.Add(this.textCampaignName);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCampaign";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chiến dịch";
            this.Load += new System.EventHandler(this.frmCampaign_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCampaign_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCampaignCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textDescription.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textCampaignName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchProductUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheckbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repTextNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repRadioButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repSpinRatio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsCloseForm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnDeleted;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textCampaignCode;
        private DevExpress.XtraEditors.MemoEdit textDescription;
        private DevExpress.XtraEditors.TextEdit textCampaignName;
        private DevExpress.XtraGrid.GridControl grdMain;
        private DevExpress.XtraGrid.Views.Grid.GridView grvMain;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit searchProductUnit;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn33;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repSpinAmount;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheckbox;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn25;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn26;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn27;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn28;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn29;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn30;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repTextNumber;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repRadioButton;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repSpinRatio;
        private DevExpress.XtraEditors.CheckEdit chkIsCloseForm;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.GroupControl groupControl2;
    }
}