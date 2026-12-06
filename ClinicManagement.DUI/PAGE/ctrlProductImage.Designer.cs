namespace ClinicManagement.DUI.PAGE
{
    partial class ctrlProductImage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlProductImage));
            this.cboImageSize = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnDeleted = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.buttonOpenForm = new DevExpress.XtraEditors.SimpleButton();
            this.textHeight = new DevExpress.XtraEditors.TextEdit();
            this.textWidth = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.btnAdd = new DevExpress.XtraEditors.SimpleButton();
            this.grdProductImage = new DevExpress.XtraGrid.GridControl();
            this.gridViewProductImage = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn16 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn33 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.gridColumn25 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn26 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn27 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn28 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn29 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn30 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.cboImageSize.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textHeight.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textWidth.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdProductImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewProductImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            this.SuspendLayout();
            // 
            // cboImageSize
            // 
            this.cboImageSize.Location = new System.Drawing.Point(287, 11);
            this.cboImageSize.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboImageSize.Name = "cboImageSize";
            this.cboImageSize.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboImageSize.Properties.Appearance.Options.UseFont = true;
            this.cboImageSize.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboImageSize.Properties.Items.AddRange(new object[] {
            "-- Chọn size ảnh --",
            "400 x 300",
            "640 x 480",
            "800 x 600",
            "800 x 700",
            "1024 x 768",
            "1920 x 1080"});
            this.cboImageSize.Properties.NullText = "-- Chọn size ảnh --";
            this.cboImageSize.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboImageSize.Size = new System.Drawing.Size(151, 24);
            this.cboImageSize.TabIndex = 6;
            this.cboImageSize.SelectedIndexChanged += new System.EventHandler(this.cboImageSize_SelectedIndexChanged);
            // 
            // btnDeleted
            // 
            this.btnDeleted.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleted.Appearance.Options.UseFont = true;
            this.btnDeleted.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleted.ImageOptions.Image")));
            this.btnDeleted.Location = new System.Drawing.Point(147, 7);
            this.btnDeleted.Name = "btnDeleted";
            this.btnDeleted.Size = new System.Drawing.Size(117, 32);
            this.btnDeleted.TabIndex = 2;
            this.btnDeleted.Text = "HỦY";
            this.btnDeleted.Click += new System.EventHandler(this.btnDeleted_Click);
            // 
            // panelControl2
            // 
            this.panelControl2.Controls.Add(this.buttonOpenForm);
            this.panelControl2.Controls.Add(this.textHeight);
            this.panelControl2.Controls.Add(this.textWidth);
            this.panelControl2.Controls.Add(this.labelControl2);
            this.panelControl2.Controls.Add(this.labelControl1);
            this.panelControl2.Controls.Add(this.cboImageSize);
            this.panelControl2.Controls.Add(this.btnDeleted);
            this.panelControl2.Controls.Add(this.btnAdd);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl2.Location = new System.Drawing.Point(0, 0);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(915, 45);
            this.panelControl2.TabIndex = 7;
            // 
            // buttonOpenForm
            // 
            this.buttonOpenForm.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonOpenForm.Appearance.Options.UseFont = true;
            this.buttonOpenForm.Dock = System.Windows.Forms.DockStyle.Right;
            this.buttonOpenForm.ImageOptions.Image = global::ClinicManagement.DUI.Properties.Resources.importimage_32x32;
            this.buttonOpenForm.Location = new System.Drawing.Point(866, 2);
            this.buttonOpenForm.Name = "buttonOpenForm";
            this.buttonOpenForm.Size = new System.Drawing.Size(47, 41);
            this.buttonOpenForm.TabIndex = 9;
            this.buttonOpenForm.Text = "Mở rộng";
            this.buttonOpenForm.ToolTip = "Mở cửa sổ mới";
            this.buttonOpenForm.Click += new System.EventHandler(this.buttonOpenForm_Click);
            // 
            // textHeight
            // 
            this.textHeight.Location = new System.Drawing.Point(643, 11);
            this.textHeight.Name = "textHeight";
            this.textHeight.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.textHeight.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textHeight.Properties.Appearance.Options.UseFont = true;
            this.textHeight.Properties.MaxLength = 6;
            this.textHeight.Properties.NullText = "0";
            this.textHeight.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.textHeight.Size = new System.Drawing.Size(91, 24);
            this.textHeight.TabIndex = 8;
            // 
            // textWidth
            // 
            this.textWidth.Location = new System.Drawing.Point(495, 11);
            this.textWidth.Name = "textWidth";
            this.textWidth.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.textWidth.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textWidth.Properties.Appearance.Options.UseFont = true;
            this.textWidth.Properties.MaxLength = 6;
            this.textWidth.Properties.NullText = "0";
            this.textWidth.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.textWidth.Size = new System.Drawing.Size(91, 24);
            this.textWidth.TabIndex = 8;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(593, 14);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(46, 18);
            this.labelControl2.TabIndex = 7;
            this.labelControl2.Text = "Height:";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(445, 14);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(42, 18);
            this.labelControl1.TabIndex = 7;
            this.labelControl1.Text = "Width:";
            // 
            // btnAdd
            // 
            this.btnAdd.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Appearance.Options.UseFont = true;
            this.btnAdd.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.ImageOptions.Image")));
            this.btnAdd.Location = new System.Drawing.Point(22, 7);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(117, 32);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "THÊM MỚI";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grdProductImage
            // 
            this.grdProductImage.Dock = System.Windows.Forms.DockStyle.Top;
            this.grdProductImage.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grdProductImage.Location = new System.Drawing.Point(0, 45);
            this.grdProductImage.MainView = this.gridViewProductImage;
            this.grdProductImage.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grdProductImage.Name = "grdProductImage";
            this.grdProductImage.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCheckEdit1});
            this.grdProductImage.Size = new System.Drawing.Size(915, 158);
            this.grdProductImage.TabIndex = 8;
            this.grdProductImage.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewProductImage});
            this.grdProductImage.DoubleClick += new System.EventHandler(this.grdSubGroup_DoubleClick);
            // 
            // gridViewProductImage
            // 
            this.gridViewProductImage.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewProductImage.Appearance.FooterPanel.Options.UseFont = true;
            this.gridViewProductImage.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewProductImage.Appearance.GroupFooter.Options.UseFont = true;
            this.gridViewProductImage.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewProductImage.Appearance.GroupRow.Options.UseFont = true;
            this.gridViewProductImage.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewProductImage.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridViewProductImage.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.gridViewProductImage.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.gridViewProductImage.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridViewProductImage.Appearance.Row.Options.UseFont = true;
            this.gridViewProductImage.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn16,
            this.gridColumn33,
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn25,
            this.gridColumn26,
            this.gridColumn27,
            this.gridColumn28,
            this.gridColumn29,
            this.gridColumn30});
            this.gridViewProductImage.DetailHeight = 485;
            this.gridViewProductImage.GridControl = this.grdProductImage;
            this.gridViewProductImage.Name = "gridViewProductImage";
            this.gridViewProductImage.OptionsNavigation.UseTabKey = false;
            this.gridViewProductImage.OptionsView.ColumnAutoWidth = false;
            this.gridViewProductImage.OptionsView.ShowGroupPanel = false;
            this.gridViewProductImage.RowHeight = 31;
            // 
            // gridColumn16
            // 
            this.gridColumn16.Caption = "Tên file ảnh";
            this.gridColumn16.FieldName = "ImageName";
            this.gridColumn16.MinWidth = 23;
            this.gridColumn16.Name = "gridColumn16";
            this.gridColumn16.OptionsColumn.AllowEdit = false;
            this.gridColumn16.OptionsColumn.TabStop = false;
            this.gridColumn16.Visible = true;
            this.gridColumn16.VisibleIndex = 0;
            this.gridColumn16.Width = 309;
            // 
            // gridColumn33
            // 
            this.gridColumn33.Caption = "Mô tả";
            this.gridColumn33.FieldName = "Description";
            this.gridColumn33.MinWidth = 23;
            this.gridColumn33.Name = "gridColumn33";
            this.gridColumn33.Visible = true;
            this.gridColumn33.VisibleIndex = 1;
            this.gridColumn33.Width = 229;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Local path";
            this.gridColumn1.FieldName = "LocalPath";
            this.gridColumn1.MinWidth = 23;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.OptionsColumn.AllowEdit = false;
            this.gridColumn1.OptionsColumn.TabStop = false;
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 2;
            this.gridColumn1.Width = 171;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Url path";
            this.gridColumn2.FieldName = "UrlPath";
            this.gridColumn2.MinWidth = 23;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.OptionsColumn.AllowEdit = false;
            this.gridColumn2.OptionsColumn.TabStop = false;
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 3;
            this.gridColumn2.Width = 171;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Kích hoạt";
            this.gridColumn3.ColumnEdit = this.repositoryItemCheckEdit1;
            this.gridColumn3.FieldName = "IsActive";
            this.gridColumn3.MinWidth = 23;
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 4;
            this.gridColumn3.Width = 91;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // gridColumn25
            // 
            this.gridColumn25.Caption = "Người tạo";
            this.gridColumn25.FieldName = "CreatedUserName";
            this.gridColumn25.MinWidth = 23;
            this.gridColumn25.Name = "gridColumn25";
            this.gridColumn25.OptionsColumn.AllowEdit = false;
            this.gridColumn25.OptionsColumn.TabStop = false;
            this.gridColumn25.Visible = true;
            this.gridColumn25.VisibleIndex = 5;
            this.gridColumn25.Width = 206;
            // 
            // gridColumn26
            // 
            this.gridColumn26.Caption = "Ngày tạo";
            this.gridColumn26.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn26.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn26.FieldName = "CreatedDate";
            this.gridColumn26.MinWidth = 23;
            this.gridColumn26.Name = "gridColumn26";
            this.gridColumn26.OptionsColumn.AllowEdit = false;
            this.gridColumn26.OptionsColumn.TabStop = false;
            this.gridColumn26.Visible = true;
            this.gridColumn26.VisibleIndex = 6;
            this.gridColumn26.Width = 160;
            // 
            // gridColumn27
            // 
            this.gridColumn27.Caption = "Người cập nhật";
            this.gridColumn27.FieldName = "UpdatedUserName";
            this.gridColumn27.MinWidth = 23;
            this.gridColumn27.Name = "gridColumn27";
            this.gridColumn27.OptionsColumn.AllowEdit = false;
            this.gridColumn27.OptionsColumn.TabStop = false;
            this.gridColumn27.Visible = true;
            this.gridColumn27.VisibleIndex = 7;
            this.gridColumn27.Width = 206;
            // 
            // gridColumn28
            // 
            this.gridColumn28.Caption = "Ngày cập nhật";
            this.gridColumn28.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn28.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn28.FieldName = "UpdatedDate";
            this.gridColumn28.MinWidth = 23;
            this.gridColumn28.Name = "gridColumn28";
            this.gridColumn28.OptionsColumn.AllowEdit = false;
            this.gridColumn28.OptionsColumn.TabStop = false;
            this.gridColumn28.Visible = true;
            this.gridColumn28.VisibleIndex = 8;
            this.gridColumn28.Width = 160;
            // 
            // gridColumn29
            // 
            this.gridColumn29.Caption = "Người hủy";
            this.gridColumn29.FieldName = "DELETEDUSERNAME";
            this.gridColumn29.MinWidth = 23;
            this.gridColumn29.Name = "gridColumn29";
            this.gridColumn29.OptionsColumn.AllowEdit = false;
            this.gridColumn29.OptionsColumn.TabStop = false;
            this.gridColumn29.Width = 206;
            // 
            // gridColumn30
            // 
            this.gridColumn30.Caption = "Ngày hủy";
            this.gridColumn30.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.gridColumn30.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridColumn30.FieldName = "DELETEDDATE";
            this.gridColumn30.MinWidth = 23;
            this.gridColumn30.Name = "gridColumn30";
            this.gridColumn30.OptionsColumn.AllowEdit = false;
            this.gridColumn30.OptionsColumn.TabStop = false;
            this.gridColumn30.Width = 160;
            // 
            // webBrowser1
            // 
            this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser1.Location = new System.Drawing.Point(0, 203);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(23, 22);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(915, 416);
            this.webBrowser1.TabIndex = 9;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // ctrlProductImage
            // 
            this.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.webBrowser1);
            this.Controls.Add(this.grdProductImage);
            this.Controls.Add(this.panelControl2);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ctrlProductImage";
            this.Size = new System.Drawing.Size(915, 619);
            this.Load += new System.EventHandler(this.ctrlProductImage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cboImageSize.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textHeight.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textWidth.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdProductImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewProductImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraEditors.ComboBoxEdit cboImageSize;
        private DevExpress.XtraEditors.SimpleButton btnDeleted;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit textWidth;
        private DevExpress.XtraEditors.TextEdit textHeight;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.SimpleButton buttonOpenForm;
        private DevExpress.XtraGrid.GridControl grdProductImage;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewProductImage;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn16;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn33;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn25;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn26;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn27;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn28;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn29;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn30;
        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.Timer timer1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
    }
}
