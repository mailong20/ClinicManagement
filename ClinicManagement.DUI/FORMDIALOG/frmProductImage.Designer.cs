namespace ClinicManagement.DUI.FORMDIALOG
{
    partial class frmProductImage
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
            this.ctrlProductImage1 = new ClinicManagement.DUI.PAGE.ctrlProductImage();
            this.SuspendLayout();
            // 
            // ctrlProductImage1
            // 
            this.ctrlProductImage1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlProductImage1.Appearance.Options.UseFont = true;
            this.ctrlProductImage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ctrlProductImage1.Location = new System.Drawing.Point(0, 0);
            this.ctrlProductImage1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ctrlProductImage1.Name = "ctrlProductImage1";
            this.ctrlProductImage1.Size = new System.Drawing.Size(834, 661);
            this.ctrlProductImage1.TabIndex = 0;
            // 
            // frmProductImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 661);
            this.Controls.Add(this.ctrlProductImage1);
            this.KeyPreview = true;
            this.Name = "frmProductImage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hình ảnh sản phẩm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmProductImage_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmProductImage_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private PAGE.ctrlProductImage ctrlProductImage1;
    }
}