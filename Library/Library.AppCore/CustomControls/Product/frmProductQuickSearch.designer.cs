namespace Library.AppCore.CustomControls.Product
{
    partial class frmProductQuickSearch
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductQuickSearch));
            this.chkProductID = new System.Windows.Forms.CheckBox();
            this.chkProductName = new System.Windows.Forms.CheckBox();
            this.cmdSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.chkIMEI = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // chkProductID
            // 
            this.chkProductID.AutoSize = true;
            this.chkProductID.Checked = true;
            this.chkProductID.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkProductID.Location = new System.Drawing.Point(56, 52);
            this.chkProductID.Margin = new System.Windows.Forms.Padding(4);
            this.chkProductID.Name = "chkProductID";
            this.chkProductID.Size = new System.Drawing.Size(108, 20);
            this.chkProductID.TabIndex = 2;
            this.chkProductID.Text = "Mã sản phẩm";
            this.chkProductID.UseVisualStyleBackColor = true;
            // 
            // chkProductName
            // 
            this.chkProductName.AutoSize = true;
            this.chkProductName.Checked = true;
            this.chkProductName.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkProductName.Location = new System.Drawing.Point(166, 52);
            this.chkProductName.Margin = new System.Windows.Forms.Padding(4);
            this.chkProductName.Name = "chkProductName";
            this.chkProductName.Size = new System.Drawing.Size(113, 20);
            this.chkProductName.TabIndex = 1;
            this.chkProductName.Text = "Tên sản phẩm";
            this.chkProductName.UseVisualStyleBackColor = true;
            // 
            // cmdSearch
            // 
            this.cmdSearch.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.cmdSearch.Image = ((System.Drawing.Image)(resources.GetObject("cmdSearch.Image")));
            this.cmdSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdSearch.Location = new System.Drawing.Point(359, 18);
            this.cmdSearch.Margin = new System.Windows.Forms.Padding(4);
            this.cmdSearch.Name = "cmdSearch";
            this.cmdSearch.Size = new System.Drawing.Size(66, 25);
            this.cmdSearch.TabIndex = 3;
            this.cmdSearch.Text = "Tìm";
            this.cmdSearch.UseVisualStyleBackColor = true;
            this.cmdSearch.Click += new System.EventHandler(this.cmdSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(56, 19);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.MaxLength = 200;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(295, 22);
            this.txtSearch.TabIndex = 0;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(14, 22);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(34, 16);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Tìm:";
            // 
            // chkIMEI
            // 
            this.chkIMEI.AutoSize = true;
            this.chkIMEI.Checked = true;
            this.chkIMEI.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIMEI.Location = new System.Drawing.Point(281, 52);
            this.chkIMEI.Margin = new System.Windows.Forms.Padding(4);
            this.chkIMEI.Name = "chkIMEI";
            this.chkIMEI.Size = new System.Drawing.Size(53, 20);
            this.chkIMEI.TabIndex = 2;
            this.chkIMEI.Text = "IMEI";
            this.chkIMEI.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(106, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(221, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "(Nhấn F3 để tiếp tục tìm từ khoá này)";
            // 
            // frmProductQuickSearch
            // 
            this.AcceptButton = this.cmdSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(433, 100);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.cmdSearch);
            this.Controls.Add(this.chkProductName);
            this.Controls.Add(this.chkIMEI);
            this.Controls.Add(this.chkProductID);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmProductQuickSearch";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tìm kiếm";
            this.Load += new System.EventHandler(this.frmSearchProduct_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        public System.Windows.Forms.CheckBox chkProductID;
        public System.Windows.Forms.CheckBox chkProductName;
        public System.Windows.Forms.CheckBox chkIMEI;
        private System.Windows.Forms.Label label1;
    }
}