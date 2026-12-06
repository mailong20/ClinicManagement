using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Security.Cryptography;
using ClinicManagement.BO.MD;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmCampaign : DevExpress.XtraEditors.XtraForm
    {
        public int intCampaignID = -1;
        public ClinicManagement.BO.MD.Campaign objCampaign = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public List<ClinicManagement.BO.MD.CampaignDetail> lstCampaignDetail = new List<BO.MD.CampaignDetail>();
        private DataTable dtbProductUnit = null;
        public frmCampaign()
        {
            InitializeComponent();
        }

        private void frmCampaign_Load(object sender, EventArgs e)
        {
            InitControl();
            if (intCampaignID > 0)
            {
                objResultMessage = new DA.MD.DA_Campaign().LoadTotalInfo(ref objCampaign, intCampaignID);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    //btnUpdate.Enabled = ctrlCampaignImage1.Enabled = ctrlCampaignQuantityUnit1.Enabled = false;
                }
            }
            if (objCampaign != null)
            {
                bolIsUpdated = true;
                textCampaignCode.Text = objCampaign.CampaignID.ToString();
                textCampaignName.Text = objCampaign.CampaignName;
                chkIsActive.Checked = objCampaign.IsActive;
                textDescription.Text = objCampaign.Description;
                chkIsCloseForm.Visible = false;
                lstCampaignDetail = objCampaign.CampaignDetailList;
                RefreshGrid();
            }
            else
            {
                chkIsActive.Checked = true;
            }
            textCampaignCode.Focus();
        }

        public void RefreshGrid()
        {
            if (lstCampaignDetail != null)
            {
                grdMain.DataSource = (from itm in lstCampaignDetail
                                      where itm.IsDeleted == false
                                      select itm).ToList();
                grdMain.RefreshDataSource();
            }
        }


        private void InitControl()
        {
            LoadCombobox();
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textCampaignName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên chiến dịch!");
                textCampaignName.Focus();
                return false;
            }

            if (lstCampaignDetail == null || lstCampaignDetail.Where(r => !string.IsNullOrWhiteSpace(r.ProductCode)).Count() == 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn sản phẩm cho chiến dịch!");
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
            if (!bolIsUpdated)
                objCampaign = new BO.MD.Campaign();
            objCampaign.CampaignName = textCampaignName.Text.Trim();
            objCampaign.CampaignNameChar = Globals.BoDauTiengViet(textCampaignName.Text.Trim());
            objCampaign.IsActive = chkIsActive.Checked;
            objCampaign.Description = textDescription.Text.Trim();
            objCampaign.CampaignDetailList = lstCampaignDetail;
            if (bolIsUpdated)
            {
                objCampaign.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Campaign().Update(objCampaign);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objCampaign.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Campaign().Insert(objCampaign);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu chiến dịch thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textCampaignName.Focus();
                textCampaignName.SelectAll();
            }
        }

        private void frmCampaign_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!btnAdd.Enabled)
                return;
            if (lstCampaignDetail == null)
                lstCampaignDetail = new List<BO.MD.CampaignDetail>();
            CampaignDetail objUnit = new CampaignDetail();
            objUnit.CreatedUser = Globals.Default.objLoginUser.UserID;
            objUnit.CreatedUserName = Globals.Default.objLoginUser.UserID.ToString() + " - " + Globals.Default.objLoginUser.FullName;
            objUnit.CreatedDate = DateTime.Now;
            objUnit.IsActive = true;
            lstCampaignDetail.Add(objUnit);
            RefreshGrid();
        }

        private void BtnDeleted_Click(object sender, EventArgs e)
        {
            if (!btnDeleted.Enabled)
                return;

            if (grvMain.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn sản phẩm để hủy!");
                return;
            }
            BO.MD.CampaignDetail objCampaignDetail = (BO.MD.CampaignDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
            if (objCampaignDetail == null)
                return;
            string strProductName = objCampaignDetail.ProductName;
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy sản phẩm [" + strProductName.Trim() + "]?", 2) == DialogResult.Yes)
            {
                if (objCampaignDetail.CampaignDetailID > 0)
                    objCampaignDetail.IsDeleted = true;
                else
                    lstCampaignDetail.Remove(objCampaignDetail);
                RefreshGrid();
            }
        }

        private void LoadCombobox()
        {
            if (dtbProductUnit == null)
            {
                dtbProductUnit = new DataTable();
                dtbProductUnit.Columns.Add(new DataColumn("PRODUCTUNITID", typeof(Int32)));
                dtbProductUnit.Columns.Add(new DataColumn("PRODUCTCODE", typeof(String)));
                dtbProductUnit.Columns.Add(new DataColumn("PRODUCTNAME", typeof(String)));
                dtbProductUnit.Columns.Add(new DataColumn("QUANTITYUNITNAME", typeof(String)));
            }
            else
                dtbProductUnit.Clear();

            object[] objKeyword = new object[]
                {
                    "@ISDELETED", 0,
                    "@ISACTIVE", 1,
                    "@KEYWORD", string.Empty
                };
            new DA.MD.DA_ProductUnit().SearchData(ref dtbProductUnit, objKeyword);
            searchProductUnit.DataSource = dtbProductUnit;
        }

        private void SearchProductUnit_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit currentEditor = (sender as SearchLookUpEdit);
            DataRow[] rows = dtbProductUnit.Select("PRODUCTUNITID = " + currentEditor.EditValue.ToString());
            if (rows.Length > 0)
            {
                BO.MD.CampaignDetail objCampaignDetail = (BO.MD.CampaignDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
                objCampaignDetail.ProductUnitID = (int)currentEditor.EditValue;
                objCampaignDetail.ProductName = rows[0]["PRODUCTNAME"].ToString();
                objCampaignDetail.ProductCode = rows[0]["PRODUCTCODE"].ToString();
                objCampaignDetail.QuantityUnitName = rows[0]["QUANTITYUNITNAME"].ToString();
                RefreshGrid();
            }
        }
    }
}
