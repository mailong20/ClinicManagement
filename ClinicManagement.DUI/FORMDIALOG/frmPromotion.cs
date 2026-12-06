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
using System.Text.RegularExpressions;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmPromotion : DevExpress.XtraEditors.XtraForm
    {
        public int intPromotionID = -1;
        public ClinicManagement.BO.MD.Promotion objPromotion = null;
        public bool bolIsReloadPage = false;
        public int intSubGroupID = 0;
        
        private bool bolIsUpdated = false;
        private  Library.WebCore.ResultMessage objResultMessage = null;
        
        public frmPromotion()
        {
            InitializeComponent();
        }

        private void frmPromotion_Load(object sender, EventArgs e)
        {
            InitControl();
            if (intPromotionID > 0)
            {
                objResultMessage = new DA.MD.DA_Promotion().LoadTotalInfo(ref objPromotion, intPromotionID);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    btnUpdate.Enabled = false;
                }
            }
            if (objPromotion != null)
            {
                bolIsUpdated = true;
                textPromotionCode.Text = objPromotion.PromotionID.ToString();
                textPromotionName.Text = objPromotion.PromotionName;
                chkIsActive.Checked = objPromotion.IsActive;
                //    checkIsScale.Checked = objPromotion.IsScale;
                //    checkIsService.Checked = objPromotion.IsService;
                //    chkIsCloseForm.Visible = false;
                //    lkuColor.EditValue = objPromotion.ColorID;
                //    lkuSize.EditValue = objPromotion.SizeID;
                //    textMinInStock.EditValue = objPromotion.MinQuantityInStock;
                //    textDescription.Text = objPromotion.Description;

                //    customerControl1.CustomerID = objPromotion.CustomerID;
                //    decCommission.EditValue = objPromotion.Commision;
                //    textAttributeName01.Text = objPromotion.AttributeName01;
                //    textAttributeName02.Text = objPromotion.AttributeName02;
                //    textAttributeName03.Text = objPromotion.AttributeName03;
                //    textAttributeName04.Text = objPromotion.AttributeName04;

                //    checkAttribute01.Checked = objPromotion.Attribute01;
                //    decAttribute02.EditValue = objPromotion.Attribute02;
                //    decAttribute03.EditValue = objPromotion.Attribute03;
                //    textAttribute04.Text = objPromotion.Attribute04;


                //    ctrlPromotionImage1.lstPromotionImage = objPromotion.PromotionImageList;
                //    ctrlPromotionImage1.RefreshGrid();
                //    ctrlPromotionQuantityUnit1.lstPromotionUnit = objPromotion.PromotionUnitList;
                //    ctrlPromotionQuantityUnit1.RefreshGrid();
            }
            else
            {
                //    string strBarCode = string.Empty;
                //    objResultMessage = new DA.MD.DA_Promotion().GetNewCode(ref strBarCode);
                //    if (!objResultMessage.IsError)
                //    {
                //        textPromotionCode.Text = strBarCode;
                //        ctrlPromotionQuantityUnit1.strPromotionCode = strBarCode;
                //    }

                //    chkIsActive.Checked = true;
                //    checkIsScale.Checked = false;
                //    checkIsService.Checked = false;
                //    if (intSubGroupID > 0)
                //        lkuSubGroup.EditValue = intSubGroupID;
            }
            textPromotionCode.Focus();
        }

        private void InitControl()
        {
            ucCusGroup.InitControl(true, false);
            ucSubGroup.InitControl(true, false);
        }


        private bool ValidData()
        {

            if (string.IsNullOrWhiteSpace(textPromotionName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên chương trình!");
                mainTabControl.SelectedTabPage = pageInfo;
                textPromotionName.Focus();
                return false;
            }

            if (checkDiscountPercent.Checked && (vndDiscountPercent.EditValue == null || Convert.ToDecimal(vndDiscountPercent.EditValue) <= 0))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập phần trăm giảm!");
                mainTabControl.SelectedTabPage = pageInfo;
                vndDiscountPercent.Focus();
                return false;
            }

            if (checkDiscountPercent.Checked && (vndDiscountAmount.EditValue == null || Convert.ToDecimal(vndDiscountAmount.EditValue) <= 0))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập số tiền giảm!");
                mainTabControl.SelectedTabPage = pageInfo;
                vndDiscountAmount.Focus();
                return false;
            }

            if (radioApplyObjectType.SelectedIndex == 1 && string.IsNullOrEmpty(ucSubGroup.SubGroupIDList))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn nhóm sản phẩm!");
                mainTabControl.SelectedTabPage = pageInfo;
                ucSubGroup.Focus();
                return false;
            }

            if (radioApplyObjectType.SelectedIndex == 2)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn sản phẩm!");
                mainTabControl.SelectedTabPage = pageInfo;
                return false;
            }

            if (string.IsNullOrEmpty(ucStore.StoreIDList))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn chi nhánh áp dụng!");
                mainTabControl.SelectedTabPage = pageInfo;
                ucStore.Focus();
                return false;
            }

            if (dateFromDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn ngày bắt đầu!");
                mainTabControl.SelectedTabPage = pageInfo;
                dateFromDate.Focus();
                return false;
            }

            if (dateToDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn ngày kết thúc!");
                mainTabControl.SelectedTabPage = pageInfo;
                dateToDate.Focus();
                return false;
            }
            if (Convert.ToDateTime(dateToDate.EditValue).Date < Convert.ToDateTime(dateFromDate.EditValue).Date)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Ngày kết thúc không được nhỏ hơn ngày bắt đầu!");
                mainTabControl.SelectedTabPage = pageInfo;
                dateToDate.Focus();
                return false;
            }

            if (checkApplyDayOfWeek.Checked && checkDayOfWeek.CheckedItemsCount == 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn các thứ trong tuần!");
                mainTabControl.SelectedTabPage = pageInfo;
                checkDayOfWeek.Focus();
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
                objPromotion = new BO.MD.Promotion();
            else
                objPromotion.PromotionID = Convert.ToInt32(textPromotionCode.Text.Trim());
            objPromotion.PromotionName = textPromotionName.Text.Trim();
            objPromotion.IsActive = chkIsActive.Checked;
            //objPromotion.IsScale = checkIsScale.Checked;
            //objPromotion.IsService = checkIsService.Checked;
            //objPromotion.ColorID = Convert.ToInt32(lkuColor.EditValue);
            //objPromotion.SizeID = Convert.ToInt32(lkuSize.EditValue);
            objPromotion.Description = textDescription.Text;

            //objPromotion.CustomerID = customerControl1.CustomerID;
            //objPromotion.Commision = Convert.ToDecimal(decCommission.EditValue);
            //objPromotion.AttributeName01 = textAttributeName01.Text.Trim();
            //objPromotion.AttributeName02 = textAttributeName02.Text.Trim();
            //objPromotion.AttributeName03 = textAttributeName03.Text.Trim();
            //objPromotion.AttributeName04 = textAttributeName04.Text.Trim();

            //objPromotion.Attribute01 = checkAttribute01.Checked;
            //objPromotion.Attribute02 = Convert.ToInt32(decAttribute02.EditValue);
            //objPromotion.Attribute03 = Convert.ToDecimal(decAttribute03.EditValue);
            //objPromotion.Attribute04 = textAttribute04.Text.Trim();

            //if (textMinInStock.EditValue == null|| string.IsNullOrEmpty(textMinInStock.EditValue.ToString()))
            //    objPromotion.MinQuantityInStock = 0;
            //else
            //    objPromotion.MinQuantityInStock = Convert.ToDecimal(textMinInStock.EditValue);
            //objPromotion.PromotionUnitList = ctrlPromotionQuantityUnit1.lstPromotionUnit;
            //objPromotion.PromotionImageList = ctrlPromotionImage1.lstPromotionImage;
            //ClinicManagement.BO.MD.PromotionUnit objUnit = ctrlPromotionQuantityUnit1.lstPromotionUnit.Where(r => r.IsDeleted == false & r.IsDefault).FirstOrDefault();
            //objPromotion.QuantityUnitID = objUnit.QuantityUnitID; // don vi tinh mac dinh 
            //if (bolIsUpdated)
            //{
            //    objPromotion.UpdatedUser = Globals.Default.objLoginUser.UserID;
            //    objResultMessage = new ClinicManagement.DA.MD.DA_Promotion().Update(objPromotion);
            //    if (objResultMessage.IsError)
            //    {
            //        Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
            //        return;
            //    }
            //}
            //else
            //{
            //    objPromotion.CreatedUser = Globals.Default.objLoginUser.UserID;
            //    objResultMessage = new ClinicManagement.DA.MD.DA_Promotion().Insert(objPromotion);
            //    if (objResultMessage.IsError)
            //    {
            //        Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
            //        return;
            //    }
            //}
            //bolIsReloadPage = true;
            //Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu chương trình thành công!");
            //if (bolIsUpdated || chkIsCloseForm.Checked)
            //    this.DialogResult = DialogResult.OK;
            //else
            //{
            //    try
            //    {
            //        string strCode = Regex.Match(textPromotionCode.Text, @"\d+").Value;
            //        int intCode = Convert.ToInt32(strCode);
            //        textPromotionCode.Text = (intCode + 1).ToString().PadLeft(6, '0');
            //    }
            //    catch
            //    { }
            //    textPromotionName.Focus();
            //    textPromotionName.SelectAll();
            //}
        }

        private void frmPromotion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.N)
            {
            }
        }

        private void textPromotionCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

 
        private void checkApplyDayOfWeek_CheckedChanged(object sender, EventArgs e)
        {
            checkDayOfWeek.Enabled = checkApplyDayOfWeek.Checked;
        }

        private void checkDiscountPercent_CheckedChanged(object sender, EventArgs e)
        {
            checkDiscountAmount.Checked = !checkDiscountPercent.Checked;
            vndDiscountPercent.Visible = checkDiscountPercent.Checked;
            vndDiscountAmount.Visible = !checkDiscountPercent.Checked;
            labelDiscountUnit.Text = checkDiscountPercent.Checked ? "%" : "vnđ";
            labelDiscount.Text = checkDiscountPercent.Checked ? "Phần trăm giảm" : "Số tiền giảm";
        }

        private void checkDiscountAmount_CheckedChanged(object sender, EventArgs e)
        {
            checkDiscountPercent.Checked = !checkDiscountAmount.Checked;
        }

        private void radioApplyObject_SelectedIndexChanged(object sender, EventArgs e)
        {
            panelCustomerGroup.Visible = radioApplyObject.SelectedIndex == 1;
            panelMembership.Visible = radioApplyObject.SelectedIndex == 2;
            if (radioApplyObject.SelectedIndex == 2)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Đối tượng áp dụng chưa được phát triển!");
                radioApplyObject.SelectedIndex = 0;
            }
        }

        private void radioApplyObjectType_SelectedIndexChanged(object sender, EventArgs e)
        {
            panelSalesOrder.Visible = radioApplyObjectType.SelectedIndex == 0;
            panelSubGroup.Visible = radioApplyObjectType.SelectedIndex == 1;
            pageProducts.PageEnabled = radioApplyObjectType.SelectedIndex == 2;
        }

        private void checkMinAmount_CheckedChanged(object sender, EventArgs e)
        {
            vndMinAmount.Visible = checkMinAmount.Checked;
            if (!checkMinAmount.Checked)
                vndMinAmount.EditValue = 0;
        }
    }
}
