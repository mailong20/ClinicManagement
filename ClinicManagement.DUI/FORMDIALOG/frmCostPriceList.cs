using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ClinicManagement.DA.MD;
using ClinicManagement.BO.MD;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmCostPriceList : DevExpress.XtraEditors.XtraForm
    {
        private DataTable dtbStore = null;
        private Library.WebCore.ResultMessage objResultMessage = null;

        public int intProductID = -1;
        public string strProductCode = string.Empty;
        public string strProductName = string.Empty;
        public ClinicManagement.BO.MD.Product objProduct = null;
        public List<ProductUnit> _lstProductUnit = null;
        public bool bolIsReloadPage = false;

        public frmCostPriceList()
        {
            InitializeComponent();
        }

        private void frmPriceList_Load(object sender, EventArgs e)
        {
            //chkApplyAllBranch.Enabled = Globals.Default.objLoginUser.IsAdmin;
            //groupStore.Enabled = Globals.Default.objLoginUser.IsAdmin;
            InitControl();
            if (intProductID > 0) //objUser != null)
            {
                objResultMessage = new DA.MD.DA_Product().LoadTotalInfo(ref objProduct, intProductID);
                if (objResultMessage.IsError)
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);

                textProductCode.Text = objProduct.ProductCode;
                textProductName.Text = objProduct.ProductName;
                
                object[] objKeyword2 = new object[]
                {
                    "@ISDELETED", 0,
                    "@ISACTIVE", 1,
                    "@PRODUCTID", intProductID,
                    "@QUANTITYUNITID", -1,
                    "@KEYWORD", string.Empty
                };
                objResultMessage = new DA_ProductUnit().SearchDataToList(ref _lstProductUnit, objKeyword2);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                ctrlProductQuantityUnit1.lstProductUnit = _lstProductUnit;
                ctrlProductQuantityUnit1.RefreshGrid();
                if (_lstProductUnit.Count > 0)
                {
                    textBarcode.Text = _lstProductUnit[0].BarCode;
                    ctrlProductQuantityUnit1.Focus();
                    ctrlProductQuantityUnit1.FocusCellPrice(0);
                }
            }
        }

        private void InitControl()
        {
            //LoadStore();
            ctrlProductQuantityUnit1.IsLoad = true;
            ctrlProductQuantityUnit1.InitControlByPriceList();
        }

        private void LoadStore()
        {
            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@KeyWord", "",
                "@IsActive", -1
            };

            new DA.MD.DA_Store().SearchData(ref dtbStore, objKeyword);
            checkListStore.DataSource = dtbStore;
            checkListStore.ValueMember = "STOREID";
            checkListStore.DisplayMember = "STORENAME";
        }

        private bool ValidData()
        {
            ClinicManagement.BO.MD.ProductUnit objUnit = ctrlProductQuantityUnit1.lstProductUnit.Where(r => r.IsDeleted == false & r.IsDefault).FirstOrDefault();
            if (!objUnit.IsActive)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không được phép bỏ kích hoạt đơn vị mặc định!");
                return false;
            }

            return true;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;
            if (!ValidData())
                return;

            objProduct.ProductName = textProductName.Text.Trim();
            objProduct.ProductNameChar = Globals.BoDauTiengViet(textProductName.Text.Trim());
            objResultMessage = new ClinicManagement.DA.MD.DA_Product().Update(objProduct, false);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }

            objResultMessage = new ClinicManagement.DA.MD.DA_ProductUnit().Update(ctrlProductQuantityUnit1.lstProductUnit, Globals.Default.objLoginUser.UserID);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu bảng giá thành công!");
            if (chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textProductCode.Focus();
                textProductCode.SelectAll();
            }
        }

        private void frmPriceList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

    }
}
