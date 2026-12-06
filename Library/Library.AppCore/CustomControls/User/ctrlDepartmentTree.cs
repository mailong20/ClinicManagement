using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace Library.AppCore.CustomControls.User
{
    public partial class ctrlDepartmentTree : UserControl
    {

        #region Variables

        private DataTable tblDepartment = null; // Biến toàn cục lưu danh sách phòng ban
        private DataTable dtbUser = null; // Biến toàn cục lưu danh sách người dùng
        private TreeNodeCollection objCurrentNode = null; // Biến toàn cục lưu Node hiện tại
        private ArrayList arrFoundNode = new ArrayList(); // Mảng chứa các Node tìm thấy
        private String strKeyword = ""; // Từ khóa tìm kiếm
        private int intSearchType = 0; // Loại tìm kiếm (1: UserName; 2: FullName)
        public event EventHandler OnNodeClick; // Sự kiện NodeClick
        private TreeNode objSelectedNode = null; // Node được chọn

        #endregion

        #region Properties

        public TreeNode SelectedNode
        {
            get { return objSelectedNode; }
            set { objSelectedNode = value; }
        }
        /// <summary>
        /// Menu popup của đối tượng
        /// </summary>
        public ContextMenu MyContextMenu
        {
            get { return this.ContextMenu; }
            set { this.ContextMenu = value; }
        }

        #endregion

        #region Contructors

        public ctrlDepartmentTree()
        {
            InitializeComponent();
        }

        #endregion

        #region Support Functions

        /// <summary>
        /// Kiểm tra phòng ban có mã intDepartmentID có là con của phòng ban có mã là intParentID hay không
        /// </summary>
        /// <param name="intParentID">Mã phòng ban cha</param>
        /// <param name="intDepartmentID">Mã phòng ban con</param>
        /// <returns></returns>
        private bool IsChildDepartment(int intParentID, int intDepartmentID)
        {
            DataRow[] objRow = tblDepartment.Select("ParentID = " + intParentID.ToString() + " and DepartmentID = " + intDepartmentID.ToString());
            return (objRow.Length > 0);
        }

        /// <summary>
        /// Kiểm tra phòng ban có mã là intDepartmentID có có phòng ban con hay không
        /// </summary>
        /// <param name="intDepartmentID">Mã phòng ban truyền vào</param>
        /// <returns></returns>
        private bool IsHasChild(int intDepartmentID)
        {
            DataRow[] objRow = tblDepartment.Select("ParentID = " + intDepartmentID.ToString());
            return (objRow.Length > 0);
        }

        /// <summary>
        /// Tạo cây phòng ban
        /// </summary>
        /// <param name="objParentNode"></param>
        /// <param name="intParentID"></param>
        private void CreateTreeDepartment(TreeNode objParentNode, int intParentID)
        {
            if (tblDepartment == null)
                return;

            DataRow[] objRow = tblDepartment.Select("ParentID = " + intParentID.ToString());

            for (int i = 0; i < objRow.Length; i++)
            {
                int intDepartmentID = Convert.ToInt32(objRow[i]["DepartmentID"]);
                String strDepartmentName = Convert.ToString(objRow[i]["DepartmentName"]).Trim();
                int intNewParentID = Convert.ToInt32(objRow[i]["ParentID"]);
                TreeNode objChildNode = new TreeNode(strDepartmentName);
                objChildNode.ImageIndex = 0;
                objChildNode.SelectedImageIndex = 0;
                
                DataRow[] objRowUser = dtbUser.Select("DepartmentID = " + intDepartmentID.ToString());

                if (objParentNode != null)
                {
                    objParentNode.Nodes.Add(objChildNode);
                    if (objRowUser.Length > 0)
                        CreateTreeUser(objChildNode, intDepartmentID);
                }
                else
                {
                    treeDepartment.Nodes.Add(objChildNode);
                    if (objRowUser.Length > 0)
                        CreateTreeUser(objChildNode, intDepartmentID);
                }

                if (IsHasChild(intDepartmentID) && !IsChildDepartment(intDepartmentID, intParentID))
                    CreateTreeDepartment(objChildNode, intDepartmentID);
            }
        }

        /// <summary>
        /// Tạo cây người dùng
        /// </summary>
        /// <param name="objParentNode"></param>
        /// <param name="intDepartmentID"></param>
        private void CreateTreeUser(TreeNode objParentNode, int intDepartmentID)
        {
            DataRow[] objRow = dtbUser.Select("DepartmentID = " + intDepartmentID.ToString());

            for (int i = 0; i < objRow.Length; i++)
            {
                String strUserName = objRow[i]["USERNAME"].ToString();
                String strFullName = objRow[i]["FULLNAME"].ToString().Trim();
                int intNewDepartmentID = Convert.ToInt32(objRow[i]["DepartmentID"]);
                TreeNode objChildNode = new TreeNode(strUserName + " - " + strFullName, 1, 1);
                objChildNode.ImageIndex = 1;
                objChildNode.SelectedImageIndex = 1;
                objChildNode.Tag = strUserName;
                if (objParentNode != null)
                    objParentNode.Nodes.Add(objChildNode);
                else
                    treeDepartment.Nodes.Add(objChildNode);
            }
        }
        
        /// <summary>
        /// Tìm kiếm người dùng trên cây (theo chuỗi tìm)
        /// </summary>
        /// <param name="strKeyword">Chuỗi tìm</param>
        /// <param name="intSearchType">Kiểu tìm (1: Search theo UserName; 2: Search theo FullName)</param>
        /// <param name="objBeginNode">Node bắt đầu tìm</param>
        /// <returns></returns>
        private bool QuickSearchUser(String strKeyword, int intSearchType, TreeNodeCollection objBeginNode)
        {
            int intIndex = 0;
            bool bolIsFound = false;
            TreeNodeCollection objNodes = objBeginNode;
            if (objBeginNode == null)
                objNodes = treeDepartment.Nodes;
            if (intSearchType == 1)
            {
                while (intIndex < objNodes.Count)
                {
                    objNodes[intIndex].Expand();
                    if (objNodes[intIndex].Tag != null && objNodes[intIndex].Tag.ToString().ToLower().Equals(strKeyword.ToLower().Trim())
                        && !arrFoundNode.Contains(objNodes[intIndex]))
                    {
                        treeDepartment.SelectedNode = objNodes[intIndex];
                        this.objCurrentNode = objNodes;
                        this.arrFoundNode.Add(objNodes[intIndex]);
                        bolIsFound = true;
                        break;
                    }
                    else if (objNodes[intIndex].Nodes.Count > 0)
                    {
                        if (QuickSearchUser(strKeyword, intSearchType, objNodes[intIndex].Nodes))
                        {
                            bolIsFound = true;
                            break;
                        }
                    }
                    intIndex++;
                }
            }
            else
            {
                while (intIndex < objNodes.Count)
                {
                    objNodes[intIndex].Expand();
                    if (objNodes[intIndex].Text.ToLower().Contains(strKeyword.ToLower().Trim()) && !arrFoundNode.Contains(objNodes[intIndex]))
                    {
                        treeDepartment.SelectedNode = objNodes[intIndex];
                        this.objCurrentNode = objNodes;
                        this.arrFoundNode.Add(objNodes[intIndex]);
                        bolIsFound = true;
                        break;
                    }
                    else if (objNodes[intIndex].Nodes.Count > 0)
                    {
                        if (QuickSearchUser(strKeyword, intSearchType, objNodes[intIndex].Nodes))
                        {
                            bolIsFound = true;
                            break;
                        }
                    }
                    intIndex++;
                }
            }
            if (!bolIsFound)
                this.objCurrentNode = null;
            return bolIsFound;
        }


        #endregion

        #region Event Functions

        private void treeDepartment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.F3 || e.KeyCode == Keys.F))
            {
                menuItemQuickSearchUser_Click(null, null);
            }
            else if (e.Control && (e.KeyCode == Keys.M))
            {
                treeDepartment.ExpandAll();
            }
            else if (e.Control && (e.KeyCode == Keys.D))
            {
                treeDepartment.CollapseAll();
            }
            else if (e.KeyCode == Keys.F3)
            {
                menuItemFindNext_Click(null, null);
            }
        }

        private void treeDepartment_AfterSelect(object sender, TreeViewEventArgs e)
        {
            this.objSelectedNode = treeDepartment.SelectedNode;
            if (this.OnNodeClick != null)
                this.OnNodeClick(sender, e);
        }

        #endregion

        private void menuItemQuickSearchUser_Click(object sender, System.EventArgs e)
        {
            frmUserQuickSearch frmSearch = new frmUserQuickSearch(strKeyword, intSearchType);
            frmSearch.ShowDialog();
            strKeyword = frmSearch.strKeyword;
            intSearchType = frmSearch.intSearchType;
            arrFoundNode = new ArrayList();
            if (frmSearch.bolIsSearch)
            {
                treeDepartment.ExpandAll();
                if (!QuickSearchUser(strKeyword, intSearchType, null))
                {
                    if (intSearchType == 1)
                    {
                        if (!QuickSearchUser(strKeyword, 2, null))
                        {
                            MessageBox.Show("Không tìm thấy người dùng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy người dùng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void menuItemFindNext_Click(object sender, System.EventArgs e)
        {
            if (!strKeyword.Equals(""))
            {
                treeDepartment.ExpandAll();
                if (!QuickSearchUser(strKeyword, intSearchType, null))
                {
                    if (intSearchType == 1)
                    {
                        if (!QuickSearchUser(strKeyword, 2, null))
                        {
                            MessageBox.Show("Không tìm thấy người dùng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy người dùng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void ctrlDepartmentTree_Load(object sender, EventArgs e)
        {
            this.ContextMenu = mnuAction;
        }

    }
}
