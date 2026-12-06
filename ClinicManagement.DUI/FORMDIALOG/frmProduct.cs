using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmProduct : DevExpress.XtraEditors.XtraForm
    {
        public int intProductID = -1;
        public ClinicManagement.BO.MD.Product objProduct = null;
        public bool bolIsReloadPage = false;
        public int intSubGroupID = 0;
        

        private DataTable dtbSubGroup = null;
        private DataTable dtbColor = null;
        private DataTable dtbSize = null;
        private bool bolIsUpdated = false;
        private  Library.WebCore.ResultMessage objResultMessage = null;
        
        public frmProduct()
        {
            InitializeComponent();
        }

        private void frmProduct_Load(object sender, EventArgs e)
        {
            InitControl();
            LoadSubGroup();
            LoadColor();
            LoadSize();
            if (intProductID > 0)
            {
                objResultMessage = new DA.MD.DA_Product().LoadTotalInfo(ref objProduct, intProductID);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    btnUpdate.Enabled = ctrlProductImage1.Enabled = ctrlProductQuantityUnit1.Enabled = false;
                }
            }
            if (objProduct != null)
            {
                bolIsUpdated = true;
                textProductCode.Text = objProduct.ProductCode;
                textProductName.Text = objProduct.ProductName;
                textInvoiceProductName.Text = objProduct.InvoiceProductName;
                lkuSubGroup.EditValue = objProduct.SubGroupID;
                ucVATType.VatTypeID = objProduct.VatTypeID;
                chkIsActive.Checked = objProduct.IsActive;
                checkIsScale.Checked = objProduct.IsScale;
                checkIsService.Checked = objProduct.IsService;
                chkIsCloseForm.Visible = false;
                lkuColor.EditValue = objProduct.ColorID;
                lkuSize.EditValue = objProduct.SizeID;
                textMinInStock.EditValue = objProduct.MinQuantityInStock;
                textDescription.Text = objProduct.Description;

                customerControl1.CustomerID = objProduct.CustomerID;
                decCommission.EditValue = objProduct.Commision;
                textAttributeName01.Text = objProduct.AttributeName01;
                textAttributeName02.Text = objProduct.AttributeName02;
                textAttributeName03.Text = objProduct.AttributeName03;
                textAttributeName04.Text = objProduct.AttributeName04;

                checkAttribute01.Checked = objProduct.Attribute01;
                decAttribute02.EditValue = objProduct.Attribute02;
                decAttribute03.EditValue = objProduct.Attribute03;
                textAttribute04.Text = objProduct.Attribute04;


                ctrlProductImage1.lstProductImage = objProduct.ProductImageList;
                ctrlProductImage1.RefreshGrid();
                ctrlProductQuantityUnit1.lstProductUnit = objProduct.ProductUnitList;
                ctrlProductQuantityUnit1.RefreshGrid();
            }
            else
            {
                string strBarCode = string.Empty;
                objResultMessage = new DA.MD.DA_Product().GetNewCode(ref strBarCode);
                if (!objResultMessage.IsError)
                {
                    textProductCode.Text = strBarCode;
                    ctrlProductQuantityUnit1.strProductCode = strBarCode;
                }

                chkIsActive.Checked = true;
                checkIsScale.Checked = false;
                checkIsService.Checked = false;
                if (intSubGroupID > 0)
                    lkuSubGroup.EditValue = intSubGroupID;
                //ctrlProductQuantityUnit1.strProductCode = textProductCode.Text.Trim();
                ctrlProductQuantityUnit1.btnAdd_Click(null, null);
            }
            textProductCode.Focus();
        }

        private void InitControl()
        {
            customerControl1.IsSupplier = true;
            ctrlProductQuantityUnit1.IsLoad = true;
            ucVATType.IsLoad = true;
            ucVATType.Enabled = Globals.Default.objConfigSystems.VATType == 0;
            if (ucVATType.Enabled)
                ucVATType.VatTypeID = Globals.Default.objConfigSystems.DefaultVATType;
        }
        private void LoadSubGroup()
        {
            if (dtbSubGroup == null)
            {
                dtbSubGroup = new DataTable();
                dtbSubGroup.Columns.Add(new DataColumn("SUBGROUPID", typeof(String)));
                dtbSubGroup.Columns.Add(new DataColumn("SUBGROUPCODE", typeof(String)));
                dtbSubGroup.Columns.Add(new DataColumn("SUBGROUPNAME", typeof(String)));
                dtbSubGroup.Columns.Add(new DataColumn("SUBGROUPCODENAME", typeof(String)));
            }
            else
                dtbSubGroup.Clear();

            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty
            };
            new DA.MD.DA_SubGroup().SearchData(ref dtbSubGroup, objKeyword);
            lkuSubGroup.Properties.DataSource = dtbSubGroup;
            lkuSubGroup.Properties.ValueMember = "SUBGROUPID";
            lkuSubGroup.Properties.DisplayMember = "SUBGROUPCODENAME";
        }

        private void LoadColor()
        {
            if (dtbColor == null)
            {
                dtbColor = new DataTable();
                dtbColor.Columns.Add(new DataColumn("COLORID", typeof(String)));
                dtbColor.Columns.Add(new DataColumn("COLORNAME", typeof(String)));
            }
            else
                dtbColor.Clear();

            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty
            };
            new DA.MD.DA_Color().SearchData(ref dtbColor, objKeyword);
            lkuColor.Properties.DataSource = dtbColor;
            lkuColor.Properties.ValueMember = "COLORID";
            lkuColor.Properties.DisplayMember = "COLORNAME";
        }

        private void LoadSize()
        {
            if (dtbSize == null)
            {
                dtbSize = new DataTable();
                dtbSize.Columns.Add(new DataColumn("SIZEID", typeof(String)));
                dtbSize.Columns.Add(new DataColumn("SIZENAME", typeof(String)));
            }
            else
                dtbSize.Clear();

            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty
            };
            new DA.MD.DA_Size().SearchData(ref dtbSize, objKeyword);
            lkuSize.Properties.DataSource = dtbSize;
            lkuSize.Properties.ValueMember = "SIZEID";
            lkuSize.Properties.DisplayMember = "SIZENAME";
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textProductCode.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập mã sản phẩm!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                textProductCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textProductName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên sản phẩm!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                textProductName.Focus();
                return false;
            }

            if (Convert.ToInt32(lkuSubGroup.EditValue) < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn nhóm sản phẩm!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                lkuSubGroup.Focus();
                return false;
            }

            if (ctrlProductQuantityUnit1.lstProductUnit == null || ctrlProductQuantityUnit1.lstProductUnit.Where(r => r.IsDeleted == false).Count() == 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn đơn vị tính cho sản phẩm!");
                xtraTabControl1.SelectedTabPage = tabpageUnit;
                return false;
            }

            if (ctrlProductQuantityUnit1.lstProductUnit.Where(r => r.IsDeleted == false & r.QuantityUnitID < 1).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Tên đơn vị tính không được để trống!");
                xtraTabControl1.SelectedTabPage = tabpageUnit;
                return false;
            }

            if (ctrlProductQuantityUnit1.lstProductUnit.Where(r => r.IsDeleted == false & r.Ratio < 1).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Tỷ lệ quy đổi không được nhỏ hơn 1!");
                xtraTabControl1.SelectedTabPage = tabpageUnit;
                return false;
            }

            var dupes = ctrlProductQuantityUnit1.lstProductUnit.Where(r=>r.IsDeleted == false).GroupBy(x => new { x.QuantityUnitID, x.QuantityUnitName })
                   .Where(x => x.Skip(1).Any());

            if (dupes.Any())
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không dược phép tạo trùng đơn vị tính!");
                xtraTabControl1.SelectedTabPage = tabpageUnit;
                return false;
            }

            ClinicManagement.BO.MD.ProductUnit objUnit = ctrlProductQuantityUnit1.lstProductUnit.Where(r => r.IsDeleted == false & r.IsDefault).FirstOrDefault();
            if (!objUnit.IsActive)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không được phép bỏ kích hoạt đơn vị mặc định!");
                xtraTabControl1.SelectedTabPage = tabpageUnit;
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
                objProduct = new BO.MD.Product();
            objProduct.ProductCode = textProductCode.Text.Trim();
            objProduct.ProductCodeChar = Globals.BoDauTiengViet(textProductCode.Text.Trim());
            objProduct.ProductName = textProductName.Text.Trim();
            objProduct.ProductNameChar = Globals.BoDauTiengViet(textProductName.Text.Trim());
            objProduct.InvoiceProductName = textInvoiceProductName.Text.Trim();
            objProduct.SubGroupID = Convert.ToInt32(lkuSubGroup.EditValue);
            objProduct.VatTypeID = ucVATType.VatTypeID;
            objProduct.IsActive = chkIsActive.Checked;
            objProduct.IsScale = checkIsScale.Checked;
            objProduct.IsService = checkIsService.Checked;
            objProduct.ColorID = Convert.ToInt32(lkuColor.EditValue);
            objProduct.SizeID = Convert.ToInt32(lkuSize.EditValue);
            objProduct.Description = textDescription.Text;
            objProduct.DescriptionChar = Globals.BoDauTiengViet(textDescription.Text);

            objProduct.CustomerID = customerControl1.CustomerID;
            objProduct.Commision = Convert.ToDecimal(decCommission.EditValue);
            objProduct.AttributeName01 = textAttributeName01.Text.Trim();
            objProduct.AttributeName02 = textAttributeName02.Text.Trim();
            objProduct.AttributeName03 = textAttributeName03.Text.Trim();
            objProduct.AttributeName04 = textAttributeName04.Text.Trim();

            objProduct.Attribute01 = checkAttribute01.Checked;
            objProduct.Attribute02 = Convert.ToInt32(decAttribute02.EditValue);
            objProduct.Attribute03 = Convert.ToDecimal(decAttribute03.EditValue);
            objProduct.Attribute04 = textAttribute04.Text.Trim();

            if (textMinInStock.EditValue == null|| string.IsNullOrEmpty(textMinInStock.EditValue.ToString()))
                objProduct.MinQuantityInStock = 0;
            else
                objProduct.MinQuantityInStock = Convert.ToDecimal(textMinInStock.EditValue);
            objProduct.ProductUnitList = ctrlProductQuantityUnit1.lstProductUnit;
            objProduct.ProductImageList = ctrlProductImage1.lstProductImage;
            ClinicManagement.BO.MD.ProductUnit objUnit = ctrlProductQuantityUnit1.lstProductUnit.Where(r => r.IsDeleted == false & r.IsDefault).FirstOrDefault();
            objProduct.QuantityUnitID = objUnit.QuantityUnitID; // don vi tinh mac dinh 
            if (bolIsUpdated)
            {
                objProduct.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Product().Update(objProduct);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objProduct.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Product().Insert(objProduct);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu sản phẩm thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                xtraTabControl1.SelectedTabPage = tabpageInfo;

                try
                {
                    string strCode = Regex.Match(textProductCode.Text, @"\d+").Value;
                    int intCode = Convert.ToInt32(strCode);
                    textProductCode.Text = (intCode + 1).ToString().PadLeft(6, '0');
                }
                catch
                { }
                textProductName.Focus();
                textProductName.SelectAll();
            }
        }

        private void frmProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.N)
            {
                if (xtraTabControl1.SelectedTabPage.Name == "tabpageUnit")
                    ctrlProductQuantityUnit1.btnAdd_Click(null, null);
            }
        }

        private void textProductCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void textProductName_TextChanged(object sender, EventArgs e)
        {
            if (!bolIsUpdated)
                textInvoiceProductName.Text = textProductName.Text;
        }

        private void textProductCode_TextChanged(object sender, EventArgs e)
        {
            ctrlProductQuantityUnit1.strProductCode = textProductCode.Text.Trim();
        }
    }
}
