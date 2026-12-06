using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmProductInformation : DevExpress.XtraEditors.XtraForm
    {
        #region VARIABLE
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataSet dtsProduct = null;
        #endregion

        public frmProductInformation()
        {
            InitializeComponent();
        }


        private void InitControl()
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grvMain);
            pictureLogo.Image = Image.FromFile(@"./img/logo-erp.png");
            ucStore.InitControl(false, false);
            colInputPrice.Visible = false;

            //Increase image sliding animation duration (default is 700 ms)
            mySlider.AutoSlide = DevExpress.XtraEditors.Controls.AutoSlide.Forward;
            mySlider.AnimationTime = 300;
            //Display images at the center of ImageSlider in their original size
            mySlider.LayoutMode = DevExpress.Utils.Drawing.ImageLayoutMode.ZoomInside;
        }

        private void frmProductInformation_Load(object sender, EventArgs e)
        {
            InitControl();
        }

   

        private void frmProductInformation_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                textBarcode.Focus();
                textBarcode.SelectAll();
            }
        }

        private void textBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(textBarcode.Text.Trim()))
            {
                SearchProduct();
            }
        }

        private void SearchProduct()
        {
            if (string.IsNullOrEmpty(textBarcode.Text.Trim()))
                return;
            object[] objKeyword = new object[] {
                "@STOREID", ucStore.StoreID,
                "@BARCODE", textBarcode.Text.Trim(),
                "@KEYWORD", Globals.BoDauTiengViet(textBarcode.Text)
            };
            string[] para_out = { "v_out1", "v_out2" };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataSet(ref dtsProduct, "MD_PRODUCT_INFO", para_out, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            if (dtsProduct != null && dtsProduct.Tables.Count > 0 && dtsProduct.Tables[0].Rows.Count > 0)
            {
                textBarcode.Properties.Appearance.ForeColor = Color.Empty;
                DataTable dtbProductInfo = dtsProduct.Tables[0];
                DataTable dtbImage = dtsProduct.Tables[1];
                labelProductName.Text = dtbProductInfo.Rows[0]["PRODUCTNAME"].ToString();
                labelDescription.Text = dtbProductInfo.Rows[0]["DESCRIPTION"].ToString();
                grdMain.DataSource = dtbProductInfo;
                grdMain.RefreshDataSource();

                mySlider.Images.Clear();
                mySlider.Visible = dtbImage.Rows.Count > 0;
                foreach (DataRow row in dtbImage.Rows)
                {
                    try
                    {
                        mySlider.Images.Add(Image.FromFile(row["LOCALPATH"].ToString()));
                    }
                    catch { }
                    //mySlider.Images.Add(Image.FromFile("http://103.113.83.194:9001/api/w/files/8609a60d08b1495e9a1d671da83ae8e1.jpg"));
                }
                //Slide to the next image
                //mySlider.SlideNext();
            }
            else
            {
                textBarcode.Properties.Appearance.ForeColor = Color.Red;
                labelProductName.Text = "Không tìm thấy sản phẩm";
                labelDescription.Text = "_";
                mySlider.Visible = false;
                grdMain.DataSource = null;
                grdMain.RefreshDataSource();
            }
        }

        private void ucStore_ValueChanged(object sender, EventArgs e)
        {
            SearchProduct();
        }
    }
}
