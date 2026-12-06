using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Library.AppCore.LoadControls;
using DevExpress.XtraTreeList.Nodes;

namespace ClinicManagement.DUI.SYS
{
    public partial class frmPermissionUser : DevExpress.XtraEditors.XtraForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        public frmPermissionUser()
        {
            InitializeComponent();
            InitControl();
        }

        private void InitControl()
        {
            treePermission.OptionsView.ShowCheckBoxes = true;
            //treePermission.OptionsBehavior.AllowRecursiveNodeChecking = true;
        }

        private void frmPermissionUser_Load(object sender, EventArgs e)
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            LoadData();
        }

        private void LoadData()
        {
            DataTable dtbData = null;
            object[] objKeyword = new object[] {
                "@IsDeleted", false,
                "@KeyWord", ""
            };
            objResultMessage = new ClinicManagement.DA.SYS.DA_User().SearchData(ref dtbData, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtbData == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin nhân viên!");
                return;
            }
            grdControlMain.DataSource = dtbData;
            grdControlMain.RefreshDataSource();
        }

        private void LoadPermission(int intUserID)
        {
            object[] objKeyword = new object[] {
                "@UserID", intUserID
            };
            List<BO.SYS.PermissionUser> permissionUsers = null;
            objResultMessage = new ClinicManagement.DA.SYS.DA_PermissionUser().GetPermissionUser(ref permissionUsers, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (permissionUsers == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin nhân viên!");
                return;
            }
            treePermission.DataSource = permissionUsers;
            treePermission.ExpandAll();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!btnSearch.Enabled)
                return;
            btnSearch.Enabled = false;
        
            LoadData();

            btnSearch.Enabled = true;
        }

        private void textKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                LoadData();
        }

        private void grdControlMain_DoubleClick(object sender, EventArgs e)
        {
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn nhân viên!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            LoadPermission(Convert.ToInt32(row["USERID"]));
        }

        private void ctrlUserManager_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.Control && e.KeyCode == Keys.N)
            //    btnAdd_Click(null, null);
            //else if (e.Control && e.KeyCode == Keys.E)
            //    btnEdit_Click(null, null);
            //else if (e.Control && e.KeyCode == Keys.D)
            //    btnDeleted_Click(null, null);
            if (e.Control && e.KeyCode == Keys.S)
                btnSavePermission_Click(null, null);
            //else if (e.Control && e.KeyCode == Keys.P)
            //    Globals.PrintGrid(grdControlMain);
            //else if (e.Control && e.KeyCode == Keys.F)
            //{
            //    textKeyword.Focus();
            //    textKeyword.SelectAll();
            //}
        }

        private void btnSavePermission_Click(object sender, EventArgs e)
        {
            if (!btnSavePermission.Enabled)
                return;

            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn nhân viên!");
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
                return;

            if (treePermission.Nodes.Count() == 0)
            {
                MessageBoxObject.MessagesWarning(this, "Dữ liệu phân quyền rỗng!");
                return;
            }

            string list_checked_node = string.Empty;
            List<TreeListNode> nodes = treePermission.GetAllCheckedNodes();
            foreach (TreeListNode node in nodes)
            {
                list_checked_node += "<" + node.GetValue("PermissionID").ToString() + ">";
            }

            objResultMessage = new ClinicManagement.DA.SYS.DA_PermissionUser().Insert(Convert.ToInt32(row["USERID"]), Globals.Default.objLoginUser.UserID, list_checked_node);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }

            //Globals.LoadDataCache();
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Phân quyền thành công!");

        }

        private void treePermission_BeforeCheckNode(object sender, DevExpress.XtraTreeList.CheckNodeEventArgs e)
        {
            TreeListNode node = e.Node;
            if (node.Checked)
            {
                node.UncheckAll();
            }
            else
            {
                node.CheckAll();
            }
            while (node.ParentNode != null)
            {
                node = node.ParentNode;
                bool oneOfChildIsChecked = OneOfChildsIsChecked(node);
                if (oneOfChildIsChecked)
                {
                    node.CheckState = CheckState.Checked;
                }
                else
                {
                    node.CheckState = CheckState.Unchecked;
                }
            }
        }

        private bool OneOfChildsIsChecked(TreeListNode node)
        {
            bool result = false;
            foreach (TreeListNode item in node.Nodes)
            {
                if (item.CheckState == CheckState.Checked)
                {
                    result = true;
                }
            }
            return result;
        }


        private void grpPermission_CustomButtonChecked(object sender, DevExpress.XtraBars.Docking2010.BaseButtonEventArgs e)
        {
            treePermission.CheckAll();
        }

        private void grpPermission_CustomButtonUnchecked(object sender, DevExpress.XtraBars.Docking2010.BaseButtonEventArgs e)
        {
            treePermission.UncheckAll();
        }
    }
}
