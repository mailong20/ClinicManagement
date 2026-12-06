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

namespace ClinicManagement.DUI.PAGE
{
    public partial class ctrlProductImage : DevExpress.XtraEditors.XtraUserControl
    {
        public List<ClinicManagement.BO.MD.ProductImage> lstProductImage = new List<BO.MD.ProductImage>();
        public ctrlProductImage()
        {
            InitializeComponent();
        }

        private void cboImageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboImageSize.SelectedIndex == 0)
            {
                textHeight.EditValue = "0";
                textWidth.EditValue = "0";
            }
            else
            {
                string[] arr = cboImageSize.Text.Split('x');
                textHeight.EditValue = arr[1].ToString().Trim();
                textWidth.EditValue = arr[0].ToString().Trim();
            }
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            grdSubGroup_DoubleClick(null, null);
        }

        private void grdSubGroup_DoubleClick(object sender, EventArgs e)
        {
            if (gridViewProductImage.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn hình ảnh!");
                return;
            }
            BO.MD.ProductImage objImage = (BO.MD.ProductImage)gridViewProductImage.GetRow(gridViewProductImage.FocusedRowHandle);
            if (objImage == null)
                return;

            string strUrl = string.Empty;
            string strHtml = string.Empty;
            if (!string.IsNullOrWhiteSpace(objImage.UrlPath))
                strUrl = objImage.UrlPath;
            else
                strUrl = objImage.LocalPath;

            if (textHeight.EditValue != null && textWidth.EditValue != null && textHeight.EditValue.ToString() != "" && Convert.ToInt32(textHeight.EditValue) > 0
                && textWidth.EditValue.ToString() != "" && Convert.ToInt32(textWidth.EditValue) > 0)
            {
                strHtml =string.Format(ClinicManagement.DUI.Properties.Settings.Default.htmlImageSize, strUrl, textWidth.EditValue.ToString(), textHeight.EditValue.ToString());
            }
            else
                strHtml = string.Format(ClinicManagement.DUI.Properties.Settings.Default.htmlImage, strUrl);
            webBrowser1.DocumentText = strHtml;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!btnAdd.Enabled)
                return;
            OpenFileDialog openFileAnh = new System.Windows.Forms.OpenFileDialog();
            openFileAnh.Title = "Chọn file ảnh";
            openFileAnh.Filter = "Image Files (*.bmp, *.jpg, *.jpeg, *.png)|*.bmp;*.jpg;*.jpeg;*.png";
            openFileAnh.Multiselect = true;
            if (openFileAnh.ShowDialog() == DialogResult.OK)
            {
                foreach (string str in openFileAnh.FileNames)
                {
                    ClinicManagement.BO.MD.ProductImage objImage = new BO.MD.ProductImage();
                    string[] arr = str.Split('\\');
                    objImage.ImageName = arr[arr.Length - 1].ToString();
                    objImage.ImageNameChar = Globals.BoDauTiengViet(objImage.ImageName);
                    objImage.LocalPath = str;
                    objImage.CreatedUser = Globals.Default.objLoginUser.UserID;
                    objImage.CreatedUserName = Globals.Default.objLoginUser.UserID.ToString() + " - " + Globals.Default.objLoginUser.FullName;
                    objImage.CreatedDate = DateTime.Now;
                    objImage.IsDeleted = false;
                    objImage.IsActive = true;

                    if (lstProductImage == null)
                        lstProductImage = new List<BO.MD.ProductImage>();
                    lstProductImage.Add(objImage);
                }
                RefreshGrid();
            }
        }

        private void btnDeleted_Click(object sender, EventArgs e)
        {

            if (!btnDeleted.Enabled)
                return;

            if (gridViewProductImage.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn hình ảnh để hủy!");
                return;
            }
            BO.MD.ProductImage objImage = (BO.MD.ProductImage)gridViewProductImage.GetRow(gridViewProductImage.FocusedRowHandle);
            if (objImage == null)
                return;
            string strImageName = objImage.ImageName;// row["ImageName"].ToString();
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy hình ảnh [" + strImageName.Trim() + "]?", 2) == DialogResult.Yes)
            {
                string strImageID = objImage.ImageID;// row["ImageID"].ToString();

                if (string.IsNullOrWhiteSpace(strImageID))
                {
                    lstProductImage.Remove(objImage);
                }
                else
                {
                    objImage.IsDeleted = true;
                    objImage.DeletedUser = Globals.Default.objLoginUser.UserID;
                }
                RefreshGrid();
            }
        }

        public void RefreshGrid()
        {
            if (lstProductImage != null)
            {
                grdProductImage.DataSource = (from itm in lstProductImage
                                              where itm.IsDeleted == false
                                              select itm).ToList();
                grdProductImage.RefreshDataSource();
            }
        }

        private void ctrlProductImage_Load(object sender, EventArgs e)
        {
            cboImageSize.SelectedIndex = 0;
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(gridViewProductImage);
        }

        private void buttonOpenForm_Click(object sender, EventArgs e)
        {
            if (!buttonOpenForm.Enabled)
                return;

            FORMDIALOG.frmProductImage frm = new FORMDIALOG.frmProductImage();
            frm.lstProductImage = lstProductImage;
            frm.ShowDialog();
        }

        public void SetHideButton(bool bolIsEnable)
        {
            buttonOpenForm.Visible = bolIsEnable;
            btnAdd.Enabled = btnDeleted.Enabled = bolIsEnable;
            gridViewProductImage.OptionsBehavior.Editable = bolIsEnable;
        }

    }
}
