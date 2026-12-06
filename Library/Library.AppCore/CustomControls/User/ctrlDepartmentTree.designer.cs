namespace Library.AppCore.CustomControls.User
{
    partial class ctrlDepartmentTree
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlDepartmentTree));
            this.treeDepartment = new System.Windows.Forms.TreeView();
            this.imgUser = new System.Windows.Forms.ImageList(this.components);
            this.mnuAction = new System.Windows.Forms.ContextMenu();
            this.menuItemQuickSearchUser = new System.Windows.Forms.MenuItem();
            this.menuItemFindNext = new System.Windows.Forms.MenuItem();
            this.SuspendLayout();
            // 
            // treeDepartment
            // 
            this.treeDepartment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeDepartment.ImageIndex = 0;
            this.treeDepartment.ImageList = this.imgUser;
            this.treeDepartment.Location = new System.Drawing.Point(0, 0);
            this.treeDepartment.Margin = new System.Windows.Forms.Padding(4);
            this.treeDepartment.Name = "treeDepartment";
            this.treeDepartment.SelectedImageIndex = 0;
            this.treeDepartment.Size = new System.Drawing.Size(266, 432);
            this.treeDepartment.TabIndex = 0;
            this.treeDepartment.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeDepartment_AfterSelect);
            this.treeDepartment.KeyDown += new System.Windows.Forms.KeyEventHandler(this.treeDepartment_KeyDown);
            // 
            // imgUser
            // 
            this.imgUser.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgUser.ImageStream")));
            this.imgUser.TransparentColor = System.Drawing.Color.Transparent;
            this.imgUser.Images.SetKeyName(0, "folder-customer.ico");
            this.imgUser.Images.SetKeyName(1, "administrator.ico");
            // 
            // mnuAction
            // 
            this.mnuAction.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItemQuickSearchUser,
            this.menuItemFindNext});
            // 
            // menuItemQuickSearchUser
            // 
            this.menuItemQuickSearchUser.Index = 0;
            this.menuItemQuickSearchUser.Shortcut = System.Windows.Forms.Shortcut.CtrlF;
            this.menuItemQuickSearchUser.Text = "Tìm nhanh";
            this.menuItemQuickSearchUser.Click += new System.EventHandler(this.menuItemQuickSearchUser_Click);
            // 
            // menuItemFindNext
            // 
            this.menuItemFindNext.Index = 1;
            this.menuItemFindNext.Shortcut = System.Windows.Forms.Shortcut.F3;
            this.menuItemFindNext.Text = "Tìm tiếp";
            this.menuItemFindNext.Click += new System.EventHandler(this.menuItemFindNext_Click);
            // 
            // ctrlDepartmentTree
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.treeDepartment);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ctrlDepartmentTree";
            this.Size = new System.Drawing.Size(266, 432);
            this.Load += new System.EventHandler(this.ctrlDepartmentTree_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView treeDepartment;
        private System.Windows.Forms.ImageList imgUser;
        private System.Windows.Forms.ContextMenu mnuAction;
        private System.Windows.Forms.MenuItem menuItemQuickSearchUser;
        private System.Windows.Forms.MenuItem menuItemFindNext;
    }
}
