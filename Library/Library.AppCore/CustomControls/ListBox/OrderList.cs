using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Library.AppCore.CustomControls.ListBox
{
    public partial class OrderList : UserControl
    {
        #region Variable
        private DataTable dtbDataSource = null;
        private string strValueMemberField = string.Empty;
        private List<object> lstValueMemberList;
        private bool bolIsEdit = false;
        #endregion
        #region Property
        /// <summary>
        /// Danh sách Giá trị được Order
        /// </summary>
        public List<object> ValueMemberList
        {            
            get {
                lstValueMemberList = new List<object>();
                if (bolIsEdit)
                {                    
                    dtbDataSource.AcceptChanges();
                    foreach (DataRow row in dtbDataSource.Rows)
                    {
                        lstValueMemberList.Add(row[strValueMemberField]);
                    }
                }
                return lstValueMemberList; 
            }
        }
        #endregion
        #region Constructor
        /// <summary>
        /// Hàm khơi tạo
        /// </summary>
        public OrderList()
        {
            InitializeComponent();
        }
        #endregion
        #region Function
        /// <summary>
        /// Khởi tạo dữ liệu
        /// </summary>
        /// <param name="dtbDataSource">Bảng dữ liệu</param>
        /// <param name="strValueMemberField">tên cột ID</param>
        /// <param name="strDisplayMemberField">Tên cột Tên</param>
        /// <param name="strOrderIndexField">Tên cột Index</param>
        /// <param name="objSelectedValue">Giá trị focus</param>
        public void InitOrderList(DataTable dtbDataSource, String strValueMemberField, String strDisplayMemberField,
            String strOrderIndexField, object objSelectedValue)
        {
            this.bolIsEdit = false;
            this.dtbDataSource = dtbDataSource;
            this.strValueMemberField = strValueMemberField;
            try
            {
                lstOrder.DataSource = dtbDataSource;
                lstOrder.ValueMember = strValueMemberField;
                lstOrder.DisplayMember = strDisplayMemberField;
                lstOrder.SelectedValue = objSelectedValue;
            }
            catch (Exception objExc)
            {
                LoadControls.MessageBoxObject.ShowWarningMessage(this, "Lỗi nạp danh sách hiển thị theo thứ tự", objExc.ToString());
            }
        }
        /// <summary>
        /// Xóa dữ liệu
        /// Refesh đối với trường hợp thêm mới
        /// </summary>
        public void ClearOrderList()
        {
            lstOrder.DataSource = null;
        }
        #endregion
        #region Event
        private void cmdMoveUp_Click(object sender, EventArgs e)
        {
            if (lstOrder.SelectedIndex > 0)
            {
                int intIndex = lstOrder.SelectedIndex;
                object[] objTemp = dtbDataSource.Rows[intIndex].ItemArray;
                dtbDataSource.Rows.RemoveAt(intIndex);
                DataRow objRow = dtbDataSource.NewRow();
                objRow.ItemArray = objTemp;
                dtbDataSource.Rows.InsertAt(objRow, intIndex - 1);
                lstOrder.SelectedIndex = intIndex - 1;
                bolIsEdit = true;
            }
        }

        private void cmdMoveDown_Click(object sender, EventArgs e)
        {
            if (lstOrder.SelectedIndex < lstOrder.Items.Count - 1 && lstOrder.SelectedIndex >= 0)
            {
                int intIndex = lstOrder.SelectedIndex;
                object[] objTemp = dtbDataSource.Rows[intIndex].ItemArray;
                dtbDataSource.Rows.RemoveAt(intIndex);
                DataRow objRow = dtbDataSource.NewRow();
                objRow.ItemArray = objTemp;
                dtbDataSource.Rows.InsertAt(objRow, intIndex + 1);
                lstOrder.SelectedIndex = intIndex + 1;
                bolIsEdit = true;
            }
        }

        private void lstOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmdMoveUp.Enabled = (lstOrder.SelectedIndex > 0);
            cmdMoveDown.Enabled = (lstOrder.SelectedIndex < lstOrder.Items.Count - 1);
        }
        #endregion
    }
}
