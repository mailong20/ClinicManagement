using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ClinicManagement.BO.PM;
using Library.AppCore.LoadControls;
using DevExpress.XtraGrid.Columns;
using Microsoft.Reporting.WinForms;

namespace ClinicManagement.DUI.PM
{
    public partial class frmQuickInputVoucher : DevExpress.XtraEditors.XtraForm
    {
        #region VARIABLE
        private ClinicManagement.BO.PM.InputVoucher objInputVoucher = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbProductUnit = null;
        private DataTable dtbVatType = null;
        private bool bolIsAllowEdit = false; // Quyền chỉnh sửa phiếu
        private bool bolIsAllowDeleted = false; // Quyền hủy phiếu

        List<BO.PM.InputVoucherDetail> lstInputVoucherDetail = new List<BO.PM.InputVoucherDetail>();


        private bool IsShowFormDialog = false;
        public bool IsShowProductSearchControl = true;
        public bool bolIsReloadPage = false;
        public string VoucherID = string.Empty; // mã phiếu nhập INPUTVOUCHERID
        public bool IsReturnForm = false; // form nhập trả hàng
        public BO.PM.PurchaseOrder objPurchaseOrder = null;
        public DataTable dtbDataOrder = null; // nhập hàng từ đơn đặt hàng
        #endregion

        public frmQuickInputVoucher(bool _IsShowFormDialog = false)
        {
            InitializeComponent();
            IsShowFormDialog = _IsShowFormDialog;
            if (IsShowFormDialog && !Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["WindowsState"]))
                this.WindowState = FormWindowState.Maximized;
        }

        public void Permission(string control_name)
        {
            var permision = Globals.permissionUsers.Where(r => r.PermissionType == 2 & r.ControlName == control_name).FirstOrDefault();
            if (permision != null)
            {
                var permissions = Globals.permissionUsers.Where(r => r.PermissionType == 3 & r.ParentID == permision.PermissionCode);
                if (permissions != null)
                {
                    foreach (var row in permissions)
                    {
                        switch (row.ControlName)
                        {
                            case "btnEdit":
                                bolIsAllowEdit = row.Active;
                                break;
                            case "btnDeleted":
                                bolIsAllowDeleted = row.Active;
                                break;
                        }
                    }
                }
            }

            colInputPrice.Visible = colTotalAmount.Visible = grpFooter.Visible =
                colVAT.Visible = colDiscountPercent.Visible = Globals.bolViewInputPrice;
        }

        private void frmQuickInputVoucher_Load(object sender, EventArgs e)
        {
            Permission("btnInputVoucherReport");
            InitControl();
            if (!string.IsNullOrEmpty(VoucherID))
                LoadVoucehrInfo(VoucherID);
            else if (!bolIsUpdated && objPurchaseOrder != null)
            {
                InitPurchaseOrder();
            }
            else
            {
                dateInputDate.EditValue = DateTime.Now;
                btnDelete.Enabled = false;
                labelResonDeleted.Visible = false;
            }
        }

        #region PRIVATE METHOD
        public void RefreshGrid()
        {
            if (lstInputVoucherDetail != null)
            {
                grdMain.DataSource = (from itm in lstInputVoucherDetail
                                      where itm.IsDeleted == false
                                      select itm).ToList();
                grdMain.RefreshDataSource();
            }

            CalculatorTotalAmount(true);
            grvMain.MoveLastVisible();
        }

        private void InitControl()
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grvMain);
            
            if (IsReturnForm)
                ucCustomer.IsCustomer = true;
            else
                ucCustomer.IsSupplier = true;
            ucCustomer.ValueChanged += UcCustomer_ValueChanged;
            ucVATType.ValueChanged += UcVATType_ValueChanged;
            ucStore.ValueChanged += UcStore_ValueChanged;
            ucInputType.ValueChanged += UcInputType_ValueChanged;
            productStoreSearchControl1.SelectedProduct += ProductStoreSearchControl1_SelectedProduct;
            ucInputType.InitControl(false);
            ucInputType.InputTypeID = 1;
            ucStore.InitControl(false, true);
            ucStoreChanged.InitControl(false, false);
            ucVATType.IsLoad = true;
            colVAT.Visible = Globals.Default.objConfigSystems.VATType == 0;
            ucVATType.VatTypeID = Globals.Default.objConfigSystems.DefaultVATType;
            comboPaymentMethod.SelectedItem = "TM";
            if (!bolIsUpdated && IsReturnForm)
            {
                DataRow[] rows = Globals.InputTypeCache.Select("ISRETURN = 1");
                if (rows.Length > 0)
                {
                    ucInputType.InputTypeID = Convert.ToInt32(rows[0]["InputTypeID"]);
                    ucInputType.Enabled = false;
                }
            }
            if (IsReturnForm)
                productStoreSearchControl1.PriceMode = 1;
            else
                productStoreSearchControl1.PriceMode = 2;
        }

        private void LoadCombobox()
        {
            if (dtbProductUnit == null)
            {
                dtbProductUnit = new DataTable();
                dtbProductUnit.Columns.Add(new DataColumn("PRODUCTSTOREID", typeof(String)));
                dtbProductUnit.Columns.Add(new DataColumn("PRODUCTUNITID", typeof(Int32)));
                dtbProductUnit.Columns.Add(new DataColumn("PRODUCTCODE", typeof(String)));
                dtbProductUnit.Columns.Add(new DataColumn("PRODUCTNAME", typeof(String)));
                dtbProductUnit.Columns.Add(new DataColumn("QUANTITYUNITNAME", typeof(String)));
                dtbProductUnit.Columns.Add(new DataColumn("INPUTPRICE", typeof(Decimal)));
            }
            else
                dtbProductUnit.Clear();

            object[] objKeyword = new object[] {
                "@STOREID", ucStore.StoreID,
                "@ISBARCODE", 0,
                "@BARCODE", "",
                "@KEYWORD", ""
            };
            new DA.MD.DA_ProductStore().SearchData(ref dtbProductUnit, objKeyword);
            searchProductUnit.DataSource = dtbProductUnit;

            if (dtbVatType == null)
            {
                dtbVatType = new DataTable();
                dtbVatType.Columns.Add(new DataColumn("VATTYPEID", typeof(Int32)));
                dtbVatType.Columns.Add(new DataColumn("VATTYPENAME", typeof(String)));
                dtbVatType.Columns.Add(new DataColumn("VAT", typeof(Int32)));
            }
            else
                dtbVatType.Clear();


            new DA.DA_SystemCore().ViewVatType_Cache(ref dtbVatType);
            repLookVATTYpeID.DataSource = dtbVatType;
            repLookVATTYpeID.ValueMember = "VATTYPEID";
            repLookVATTYpeID.DisplayMember = "VATTYPENAME";

        }

        private bool ValidData()
        {
            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                return false;
            }

            if (dateInputDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn ngày nhập hàng!");
                dateInputDate.Focus();
                return false;
            }
            if (ucInputType.InputTypeID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hình thức nhập!");
                ucInputType.Focus();
                return false;
            }

            if (ucInputType.InputType == 3)
            {
                if (ucStoreChanged.StoreID < 1)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh chuyển đến!");
                    return false;
                }
            }
            else
            {
                if (ucCustomer.CustomerID <= 0)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn khách hàng!");
                    ucCustomer.Focus();
                    return false;
                }
            }
            if (lstInputVoucherDetail == null || lstInputVoucherDetail.Where(r => !string.IsNullOrWhiteSpace(r.ProductCode)).Count() == 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn sản phẩm nhập hàng!");
                return false;
            }
            if (lstInputVoucherDetail.Where(r => r.Quantity <= 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Số lượng nhập hàng phải lớn hơn 0!");
                return false;
            }
            if (lstInputVoucherDetail.Where(r => r.InputPrice < 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Đơn giá hàng hóa không được nhỏ hơn 0!");
                return false;
            }
            if (lstInputVoucherDetail.Where(r => r.DiscountPercent < 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chiết khấu hàng hóa không được nhỏ hơn 0!");
                return false;
            }
            return true;
        }

        private void ClearData()
        {
            textDescription.Text = textVoucherID.Text = string.Empty;
            lstInputVoucherDetail.Clear();
            vndDiscount.EditValue = vndSurcharge.EditValue = vndPaid.EditValue = 0;
            vndDiscountPercent.EditValue = 0.00;
            RefreshGrid();
            productStoreSearchControl1.ClearSearch();
            dateInputDate.EditValue = DateTime.Now;
            if (bolIsUpdated)
                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = bolIsAllowEdit;
            else
                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = true;
            if (!IsReturnForm)
                ucInputType.Enabled = true;

            ucCustomer.Focus();
            ucCustomer.FocusCustomer();
        }

        private void AddDetail(DataRow rowProduct, decimal quantity, bool bolIsSum)
        {
            if (ucInputType.InputTypeID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hình thức nhập!");
                return;
            }
            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                return;
            }
            if (lstInputVoucherDetail == null)
                lstInputVoucherDetail = new List<BO.PM.InputVoucherDetail>();
            InputVoucherDetail objDetail = null;


            if (bolIsSum && lstInputVoucherDetail.Any(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"])))
            {
                objDetail = lstInputVoucherDetail.First(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"]));
                objDetail.Quantity += quantity;
            }
            else
            {
                objDetail = new InputVoucherDetail();
                objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
                objDetail.CreatedDate = DateTime.Now;
                objDetail.ProductStoreID = Convert.ToString(rowProduct["PRODUCTSTOREID"]);
                objDetail.ProductUnitID = Convert.ToInt32(rowProduct["PRODUCTUNITID"]);
                objDetail.ProductCode = Convert.ToString(rowProduct["PRODUCTCODE"]);
                objDetail.ProductName = Convert.ToString(rowProduct["PRODUCTNAME"]);
                objDetail.QuantityUnitName = Convert.ToString(rowProduct["QUANTITYUNITNAME"]);
                objDetail.Quantity = quantity;

                if (ucInputType.InputType == 2) // nhập trả
                {
                    //DataTable dtbPrice = null;
                    //objResultMessage = new ClinicManagement.DA.MD.DA_ProductUnit().GetPrice(ref dtbPrice,
                    //    objDetail.ProductUnitID,
                    //    ucCustomer.CustomerID,
                    //    ucStore.StoreID,
                    //    dateInputDate.EditValue != null ? Convert.ToDateTime(dateInputDate.EditValue) : DateTime.Now,
                    //    ucInputType.InputType == 2 ? 2 : 0);
                    //if (dtbPrice != null && dtbPrice.Rows.Count > 0)
                    //{
                    //    objDetail.InputPrice = Convert.ToDecimal(dtbPrice.Rows[0]["SALEPRICE"]);
                    //}
                    //else
                    //    objDetail.InputPrice = Convert.ToDecimal(rowProduct["SALEPRICE"]);
                }
                else
                    objDetail.InputPrice = Convert.ToDecimal(rowProduct["INPUTPRICE"]);

                objDetail.VAT = Convert.ToDecimal(rowProduct["VAT"]);
                objDetail.VATTypeID = Convert.ToInt32(rowProduct["VATTYPEID"]);
                objDetail.DiscountPercent = 0;
                objDetail.Ratio = Convert.ToDecimal(rowProduct["RATIO"]);
                //objDetail.TotalAmount = Math.Round(objDetail.InputPrice * objDetail.Quantity * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);

                lstInputVoucherDetail.Add(objDetail);
                grvMain.FocusedRowHandle = grvMain.RowCount - 1;
            }

        }

        private BO.ACC.Voucher CreatedVoucher(BO.PM.InputVoucher inputVoucher)
        {
            if (ucInputType.VoucherTypeID < 1)
                return null;

            DataRow[] row = Globals.VoucherTypeCache.Select("VOUCHERTYPEID = " + ucInputType.VoucherTypeID.ToString());
            int intIsSpend = 1;
            if (row.Length > 0)
                intIsSpend = Convert.ToInt32(row[0]["ISSPEND"]);

            BO.ACC.Voucher objVoucher = new BO.ACC.Voucher();

            objVoucher.VoucherID = textVoucherID.Text;
            objVoucher.IsSpend = intIsSpend;
            objVoucher.VoucherTypeID = ucInputType.VoucherTypeID;
            objVoucher.StoreID = ucStore.StoreID;
            objVoucher.VoucherDate = inputVoucher.InputDate.AddSeconds(1);
            objVoucher.Payer = inputVoucher.CustomerName;
            objVoucher.PayerChar = Globals.BoDauTiengViet(inputVoucher.CustomerName);
            objVoucher.Address = inputVoucher.CustomerAddress;
            objVoucher.Amount = (Convert.ToDecimal(vndPaid.EditValue) > Convert.ToDecimal(vndTotalAmount.EditValue) ? Convert.ToDecimal(vndTotalAmount.EditValue) : Convert.ToDecimal(vndPaid.EditValue));
            objVoucher.CustomerID = inputVoucher.CustomerID;
            objVoucher.PaymentMethod = comboPaymentMethod.SelectedItem.ToString();
            switch (ucInputType.InputType)
            {
                case 1: // phieu nhập kho tu nha cung cap
                    objVoucher.PayFor = "Chi trả tiền hàng";
                    break;
                case 2: // nhập trả 
                    objVoucher.PayFor = "Chi trả tiền khách trả lại hàng";
                    break;
                case 3: // nhập chuyển kho
                    objVoucher.PayFor = string.Empty;
                    break;
                case 4: // nhập hàng khuyến mãi
                    objVoucher.PayFor = "Chi tiền hàng khuyến mãi";
                    break;
                case 5: // nhập dieu chỉnh
                    objVoucher.PayFor = string.Empty;
                    break;
            }

            objVoucher.PayForChar = Globals.BoDauTiengViet(objVoucher.PayFor);

            objVoucher.Documents = string.Empty;
            objVoucher.InCluding = string.Empty;
            objVoucher.DebitAccount = string.Empty;
            objVoucher.CreditAccount = string.Empty;

            objVoucher.Description = string.Empty;
            objVoucher.Cashier = Globals.Default.objLoginUser.UserID;
            objVoucher.CreatedUser = Globals.Default.objLoginUser.UserID;
            objVoucher.ExecutiveDirector = string.Empty;
            objVoucher.ChiefAccountant = string.Empty;
            objVoucher.VoucherDetailList = null;


            return objVoucher;
        }

        private void InitPurchaseOrder()
        {
            ucInputType.InputTypeID = 1;
            ucCustomer.CustomerID = objPurchaseOrder.CustomerID;
            //textCustomerPhone.Text = objPurchaseOrder.CustomerPhone;
            ucStore.StoreID = objPurchaseOrder.StoreID;
            dateInputDate.EditValue = DateTime.Now;
            foreach (DataRow row in dtbDataOrder.Rows)
            {
                AddDetail(row, Convert.ToDecimal(row["QUANTITY"]), true);
            }
            RefreshGrid();
        }
        #endregion

        #region REFERENCE CONTROL EVENT
        private int ProductStoreSearchControl1_SelectedProduct(DataRow rowProduct, decimal quantity, bool bolIsSum)
        {
            AddDetail(rowProduct, quantity, bolIsSum);
            RefreshGrid();
            productStoreSearchControl1.ResetQuantity();
            return 1;
        }

        private void UcStore_ValueChanged(object sender, EventArgs e)
        {
            if (lstInputVoucherDetail != null && lstInputVoucherDetail.Count > 0 && ucStore.StoreID != ucStore.OldStoreID)
            {
                if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn thay đổi kho nhập? Chi tiết sản phẩm sẽ bị xóa.", 2) == DialogResult.No)
                {
                    ucStore.StoreID = ucStore.OldStoreID;
                    return;
                }
                else
                {
                    lstInputVoucherDetail.Clear();
                    RefreshGrid();
                }
            }
            productStoreSearchControl1.StoreID = ucStore.StoreID;
            LoadCombobox();
        }

        private void UcVATType_ValueChanged(object sender, EventArgs e)
        {
            CalculatorTotalAmount(false);
        }

        private void UcCustomer_ValueChanged(object sender, EventArgs e)
        {
            if (ucCustomer.objCustomer != null)
            {
                textCustomerPhone.Text = ucCustomer.objCustomer.CustomerPhone;
                textCustomerAddress.Text = ucCustomer.objCustomer.CustomerAddress;
            }
            else
            {
                textCustomerPhone.Text = textCustomerAddress.Text = string.Empty;
            }
        }

        private void UcInputType_ValueChanged(object sender, EventArgs e)
        {
            ucStoreChanged.Visible = ucInputType.InputType == 3;
            //textOutputVoucher.Visible = labelOutputVoucher.Visible =
            ucCustomer.Visible = ucInputType.InputType != 3;

            if (ucInputType.InputType != 3)
            {
                labelOutputVoucher.Text = "Chứng từ:";
                labelCustomer.Text = "Mã khách hàng:";
                textOutputVoucher.Text = string.Empty;
                grpDetail.CustomHeaderButtons[0].Properties.Visible = true;
                colProductID.OptionsColumn.AllowEdit = true;
                mnuItemInsertDetail.Enabled = true;
                splitContainerControl1.IsSplitterFixed = true;
                ucCustomer.InitControl(false, true);
                if (ucInputType.InputType == 1)
                    ucCustomer.InitControl(false, true);
                else if (ucInputType.InputType == 2)
                    ucCustomer.InitControl(true, false);
            }
            else
            {
                if (!bolIsUpdated && lstInputVoucherDetail != null && lstInputVoucherDetail.Count > 0)
                {
                    if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn thay đổi hình thức nhập? Chi tiết sản phẩm sẽ bị xóa.", 2) == DialogResult.No)
                    {
                        ucInputType.InputTypeID = ucInputType.OldInputTypeID;
                        return;
                    }
                }
                labelOutputVoucher.Text = "Phiếu xuất:";
                labelCustomer.Text = "Kho/Chi nhánh:";
                lstInputVoucherDetail.Clear();
                IsShowProductSearchControl = true;
                grpSearchProduct_CustomButtonClick(null, null);
                grpDetail.CustomHeaderButtons[0].Properties.Visible = false;
                colProductID.OptionsColumn.AllowEdit = false;
                mnuItemInsertDetail.Enabled = false;
                splitContainerControl1.IsSplitterFixed = false;
                textOutputVoucher.Focus();
                RefreshGrid();
            }

        }
        #endregion

        #region PRIVATE CONTROL EVENT
        private void btnUpdateAndPrint_Click(object sender, EventArgs e)
        {
            if (!btnUpdateAndPrint.Enabled)
                return;

            btnUpdateAndPrint.Enabled = false;

            if (UpdateVoucher())
            {
                buttonPrint_Click(null, null);
                ClearData();
                this.DialogResult = DialogResult.OK;
            }
            btnUpdateAndPrint.Enabled = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;
            btnUpdate.Enabled = false;

            if (UpdateVoucher())
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu phiếu nhập thành công!");
                ClearData();
                this.DialogResult = DialogResult.OK;
            }
            btnUpdate.Enabled = true;
        }

        private bool UpdateVoucher()
        {
            if (!ValidData())
            {
                return false;
            }
            if (Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["ConfirmCreatedVoucher"])
                && Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn lưu phiếu nhập kho?", 1) == DialogResult.No)
            {
                return false;
            }
            if (!bolIsUpdated)
                objInputVoucher = new BO.PM.InputVoucher();

            objInputVoucher.InputVoucherID = VoucherID;
            objInputVoucher.StoreID = ucStore.StoreID;
            objInputVoucher.InputTypeID = ucInputType.InputTypeID;
            objInputVoucher.InputDate = Convert.ToDateTime(dateInputDate.EditValue);

            if (ucInputType.InputType == 3)
            {
                objInputVoucher.OutputVoucherID = textOutputVoucher.Text.Trim().ToUpper();
                objInputVoucher.CustomerID = ucStoreChanged.StoreID;
                objInputVoucher.CustomerName = ucStoreChanged.StoreName;
            }
            else
            {
                objInputVoucher.VoucherNo = textOutputVoucher.Text.Trim().ToUpper();
                objInputVoucher.CustomerID = ucCustomer.CustomerID;
                objInputVoucher.CustomerName = ucCustomer.CustomerName;
            }
            objInputVoucher.CustomerPhone = textCustomerPhone.Text.Trim();
            objInputVoucher.CustomerAddress = textCustomerAddress.Text.Trim();

            objInputVoucher.Description = textDescription.Text.Trim();
            objInputVoucher.InputVoucherDetailList = lstInputVoucherDetail;
            objInputVoucher.PaymentMethod = comboPaymentMethod.SelectedItem.ToString();
            objInputVoucher.DiscountPercent = Convert.ToDecimal(vndDiscountPercent.EditValue);
            objInputVoucher.VAT = ucVATType.VAT;
            objInputVoucher.VATTypeID = ucVATType.VatTypeID;
            objInputVoucher.Discount = Convert.ToDecimal(vndDiscount.EditValue);
            objInputVoucher.Surcharge = Convert.ToDecimal(vndSurcharge.EditValue);

            objInputVoucher.Amount = Convert.ToDecimal(vndAmount.EditValue);
            objInputVoucher.VATAmount = Convert.ToDecimal(vndVATAmount.EditValue);
            objInputVoucher.DiscountAmount = Convert.ToDecimal(vndDiscountAmount.EditValue);
            objInputVoucher.TotalAmount = Convert.ToDecimal(vndTotalAmount.EditValue);
            objInputVoucher.Paid = Convert.ToDecimal(vndPaid.EditValue);
            if (bolIsUpdated)
            {
                objInputVoucher.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucher().Update(objInputVoucher);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return false;
                }
            }
            else
            {
                if (Convert.ToDecimal(vndPaid.EditValue) > 0)
                {
                    // Tạo phiếu thu tiền
                    objInputVoucher.ACCVoucher = CreatedVoucher(objInputVoucher);
                }
                if (objPurchaseOrder != null)
                    objInputVoucher.PurchaseOrderID = objPurchaseOrder.PurchaseOrderID;

                objInputVoucher.CreatedUser = Globals.Default.objLoginUser.UserID;
                //objInputVoucher.CreatedUserName = Globals.Default.objLoginUser.FullName;
                objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucher().Insert(objInputVoucher);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return false;
                }

            }

            bolIsReloadPage = true;
            return true;
        }

        private void frmQuickInputVoucher_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                productStoreSearchControl1.Focus();
                productStoreSearchControl1.FocusSearchProduct();
            }
            else if (e.KeyCode == Keys.F4)
            {
                ucCustomer.Focus();
                ucCustomer.OpenDialogFindCustomer();
            }
            else if (e.KeyCode == Keys.F5)
                btnUpdate_Click(null, null);
            else if (e.KeyCode == Keys.F6)
                btnUpdateAndPrint_Click(null, null);
            else if (e.KeyCode == Keys.F7)
            {
                vndPaid.Focus();
                vndPaid.SelectAll();
            }
        }

        private void SearchProductUnit_EditValueChanged(object sender, EventArgs e)
        {
            //SearchLookUpEdit currentEditor = (sender as SearchLookUpEdit);
            //DataRow[] rows = dtbProductUnit.Select("PRODUCTSTOREID = '" + currentEditor.EditValue.ToString() + "'");
            //if (rows.Length > 0)
            //{
            //    BO.PM.InputVoucherDetail objDetail = (BO.PM.InputVoucherDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
            //    objDetail.ProductUnitID = Convert.ToInt32(rows[0]["PRODUCTUNITID"]);
            //    objDetail.ProductStoreID = currentEditor.EditValue.ToString();
            //    objDetail.ProductName = rows[0]["PRODUCTNAME"].ToString();
            //    objDetail.ProductCode = rows[0]["PRODUCTCODE"].ToString();
            //    objDetail.QuantityUnitName = rows[0]["QUANTITYUNITNAME"].ToString();
            //    objDetail.Quantity = 1;
            //    if (ucInputType.InputType == 2)
            //        objDetail.InputPrice = Convert.ToDecimal(rows[0]["SALEPRICE"]);
            //    else
            //        objDetail.InputPrice = Convert.ToDecimal(rows[0]["INPUTPRICE"]);
            //    objDetail.DiscountPercent = 0;
            //    objDetail.VAT = Convert.ToDecimal(rows[0]["VAT"]);
            //    objDetail.VATTypeID = Convert.ToInt32(rows[0]["VATTYPEID"]);
            //    objDetail.Ratio = Convert.ToDecimal(rows[0]["RATIO"]);
            //    objDetail.TotalAmount = Math.Round(objDetail.Quantity * objDetail.InputPrice * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
            //    grdMain.RefreshDataSource();
            //    CalculatorTotalAmount(true);
            //}
        }

        private void mnuItemInsertDetail_Click(object sender, EventArgs e)
        {
            if (!mnuItemInsertDetail.Enabled)
                return;
            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                return;
            }
            if (ucInputType.InputTypeID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hình thức nhập!");
                return;
            }

            if (lstInputVoucherDetail == null)
                lstInputVoucherDetail = new List<BO.PM.InputVoucherDetail>();

            InputVoucherDetail objDetail = new InputVoucherDetail();
            objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
            objDetail.CreatedDate = DateTime.Now;
            objDetail.ProductStoreID = string.Empty;
            objDetail.ProductUnitID = 0;
            objDetail.ProductCode = string.Empty;
            objDetail.ProductName = string.Empty;
            objDetail.QuantityUnitName = string.Empty;
            objDetail.Quantity = 1;
            objDetail.InputPrice = 0;
            objDetail.VAT = 0;
            objDetail.VATTypeID = -1;
            objDetail.DiscountPercent = 0;
            objDetail.Ratio = 1;

            lstInputVoucherDetail.Add(objDetail);
            RefreshGrid();
            grdMain.Focus();
            grvMain.FocusedRowHandle = grvMain.RowCount - 1;
            DevExpress.XtraGrid.Views.Base.ColumnView view = (DevExpress.XtraGrid.Views.Base.ColumnView)grdMain.FocusedView;
            GridColumn column = view.Columns[0];
            if (column != null)
                grvMain.FocusedColumn = column;
        }

        private void mnuItemDeleteDetail_Click(object sender, EventArgs e)
        {
            if (!mnuItemDeleteDetail.Enabled)
                return;

            if (grvMain.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn sản phẩm để hủy!");
                return;
            }
            InputVoucherDetail objInputVoucherDetail = (BO.PM.InputVoucherDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
            if (objInputVoucherDetail == null)
                return;
            string strProductName = objInputVoucherDetail.ProductName;
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy sản phẩm [" + strProductName.Trim() + "]?", 2) == DialogResult.Yes)
            {
                if (!string.IsNullOrEmpty(objInputVoucherDetail.InputVoucherDetailID))
                    objInputVoucherDetail.IsDeleted = true;
                else
                    lstInputVoucherDetail.Remove(objInputVoucherDetail);
                RefreshGrid();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!btnDelete.Enabled)
                return;

            SYSFORM.frmInputString frm = new SYSFORM.frmInputString();
            frm.IsAllowEmpty = false;
            frm.Text = "Lý do hủy phiếu";
            frm.ShowDialog();
            if (!string.IsNullOrEmpty(frm.ContentString))
            {
                objInputVoucher.ReasonDeleted = frm.ContentString;
                objInputVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucher().Delete(objInputVoucher);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                bolIsReloadPage = true;
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy phiếu nhập thành công!");
                this.DialogResult = DialogResult.OK;
            }
        }


        private void grpSearchProduct_CustomButtonClick(object sender, DevExpress.XtraBars.Docking2010.BaseButtonEventArgs e)
        {
            // Ẩn ProductSearchControl
            if (!IsShowProductSearchControl)
                return;
            if (IsShowProductSearchControl)
            {
                this.splitContainerControl1.SplitterPosition = 2;
                productStoreSearchControl1.Enabled = false;
            }
            IsShowProductSearchControl = !IsShowProductSearchControl;
        }

        private void grpDetail_CustomButtonClick(object sender, DevExpress.XtraBars.Docking2010.BaseButtonEventArgs e)
        {
            if (IsShowProductSearchControl)
                return;
            if (!IsShowProductSearchControl)
            {
                this.splitContainerControl1.SplitterPosition = 650;
                productStoreSearchControl1.Enabled = true;
            }
            IsShowProductSearchControl = !IsShowProductSearchControl;
        }
        #endregion

        #region CALCULATOR TOTALAMOUNT
        private void CalculatorTotalAmount(bool bolCalDetail)
        {
            try
            {
                if (lstInputVoucherDetail != null)
                {
                    decimal amount = 0;
                    decimal taxamount = 0;
                    decimal dispercentAmount = 0;
                    if (bolCalDetail)
                    {
                        foreach (var item in lstInputVoucherDetail)
                        {
                            if (!item.IsDeleted)
                            {
                                amount += item.TotalAmount;
                                taxamount += (item.TotalAmount * item.VAT / 100);
                            }
                        }
                    }
                    else
                    {
                        amount = Convert.ToDecimal(vndAmount.EditValue);
                        //taxamount = Convert.ToDecimal(vndVATAmount.EditValue);
                    }

                    vndAmount.EditValue = amount;

                    // CHIET KHAU %
                    decimal dispercent = Convert.ToDecimal(vndDiscountPercent.EditValue);
                    dispercentAmount = Math.Round(amount * dispercent / 100, 0, MidpointRounding.AwayFromZero);
                    vndDiscountAmount.EditValue = dispercentAmount;

                    // THUE GTGT
                    int vat = ucVATType.VAT;
                    if (taxamount == 0)
                        taxamount = Math.Round((amount - dispercentAmount) * vat / 100, 0, MidpointRounding.AwayFromZero);
                    vndVATAmount.EditValue = taxamount;

                    // GIẢM TIỀN
                    decimal discount = Convert.ToDecimal(vndDiscount.EditValue);
                    // PHU THU
                    decimal surcharge = Convert.ToDecimal(vndSurcharge.EditValue);

                    // TONG TIEN
                    decimal totalAmount = 0;
                    totalAmount = Math.Round(amount + taxamount + surcharge - dispercentAmount - discount, 0, MidpointRounding.AwayFromZero);
                    vndTotalAmount.EditValue = totalAmount;
                    decimal paid = 0;
                    paid = Convert.ToDecimal(vndPaid.EditValue);

                    vndRemainingDebt.EditValue = Math.Abs(totalAmount - paid);
                    labelRemainingDebt.Text = (paid > totalAmount ? "Tiền thừa:" : "Công nợ:");
                }
            }
            catch 
            {

            }
        }

        private void grvMain_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.Name == "colQuantity" || e.Column.Name == "colInputPrice" || e.Column.Name == "colDiscountPercent" || e.Column.Name == "colVAT")
            {
                BO.PM.InputVoucherDetail objDetail = (BO.PM.InputVoucherDetail)grvMain.GetRow(e.RowHandle);
                if (objDetail != null)
                {
                    //objDetail.TotalAmount = Math.Round(objDetail.Quantity * objDetail.InputPrice * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
                    CalculatorTotalAmount(true);
                }
            }
        }

        private void grvMain_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.Name == "colProductID")
            {
                BO.PM.InputVoucherDetail objDetail = (BO.PM.InputVoucherDetail)grvMain.GetRow(e.RowHandle);
                if (objDetail != null && dtbProductUnit != null && Convert.ToInt32(e.Value) > 0)
                {
                    DataRow[] rows = dtbProductUnit.Select(string.Format("PRODUCTUNITID = {0}", e.Value));
                    if (rows.Length > 0)
                    {
                        objDetail.ProductUnitID = Convert.ToInt32(e.Value);
                        objDetail.ProductCode = rows[0]["PRODUCTCODE"].ToString();
                        objDetail.ProductName = rows[0]["PRODUCTNAME"].ToString();
                        objDetail.ProductStoreID = rows[0]["PRODUCTSTOREID"].ToString();
                        objDetail.QuantityUnitName = rows[0]["QUANTITYUNITNAME"].ToString();
                        if (objDetail.Quantity <= 0)
                            objDetail.Quantity = 1;
                        grvMain.RefreshData();
                    }
                }
            }
        }

        private void vndPaid_EditValueChanged(object sender, EventArgs e)
        {
            decimal decTotalAmount = 0;
            decimal decPaid = 0;
            decTotalAmount = Convert.ToDecimal(vndTotalAmount.EditValue);
            decPaid = Convert.ToDecimal(vndPaid.EditValue);

            vndRemainingDebt.EditValue = Math.Abs(decTotalAmount - decPaid);
            labelRemainingDebt.Text = (decPaid > decTotalAmount ? "Tiền thừa:" : "Công nợ:");
        }

        private void vndSurcharge_EditValueChanged(object sender, EventArgs e)
        {
            CalculatorTotalAmount(false);
        }

        private void vndDiscount_EditValueChanged(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(vndDiscount.EditValue) > Convert.ToDecimal(vndTotalAmount.EditValue))
                vndDiscount.EditValue = vndTotalAmount.EditValue;
            CalculatorTotalAmount(false);
        }

        private void vndDiscountPercent_EditValueChanged(object sender, EventArgs e)
        {
            CalculatorTotalAmount(false);
        }

        private void VndDiscountPercent_GotFocus(object sender, System.EventArgs e)
        {
            this.BeginInvoke(new Action(() => ((TextEdit)sender).SelectAll()));
        }

        private void repLookVATTYpeID_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit edit = sender as LookUpEdit;
            BO.PM.InputVoucherDetail objDetail = (BO.PM.InputVoucherDetail)grvMain.GetFocusedRow();
            if (objDetail != null)
            {
                DataRow[] rowVAT = dtbVatType.Select("VATTYPEID = " + edit.EditValue.ToString());
                if (rowVAT.Length > 0)
                {
                    objDetail.VAT = Convert.ToDecimal(rowVAT[0]["VAT"]);
                    CalculatorTotalAmount(true);
                }
            }
        }

        #endregion

        #region LOAD VOUCHER INFO
        private void textVoucherID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textVoucherID.Text))
                LoadVoucehrInfo(textVoucherID.Text.ToUpper());
        }

        private bool LoadVoucehrInfo(string strVoucherID)
        {
            objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucher().LoadInfo(ref objInputVoucher, strVoucherID);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }

            if (objInputVoucher != null)
            {
                bolIsUpdated = true;
                textVoucherID.Text = VoucherID = objInputVoucher.InputVoucherID;
                ucInputType.InputTypeID = objInputVoucher.InputTypeID;
                ucStore.StoreID = objInputVoucher.StoreID;
                IsReturnForm = ucInputType.InputType == 2;
                if (ucInputType.InputType == 3)
                {
                    ucStoreChanged.StoreID = objInputVoucher.CustomerID;
                    textOutputVoucher.Text = objInputVoucher.OutputVoucherID;
                    ucStoreChanged.Enabled = false;
                    textOutputVoucher.ReadOnly = true;
                }
                else
                {
                    textOutputVoucher.Text = objInputVoucher.VoucherNo;
                    ucCustomer.CustomerID = objInputVoucher.CustomerID;
                    ucCustomer.CustomerName = objInputVoucher.CustomerName;
                }
                textCustomerPhone.Text = objInputVoucher.CustomerPhone;
                textCustomerAddress.Text = objInputVoucher.CustomerAddress;
                dateInputDate.EditValue = objInputVoucher.InputDate;

                textDescription.Text = objInputVoucher.Description;
                comboPaymentMethod.SelectedItem = objInputVoucher.PaymentMethod;
                lstInputVoucherDetail = objInputVoucher.InputVoucherDetailList;
                if (objInputVoucher.IsDeleted)
                {
                    labelResonDeleted.Text = string.Format("- Hủy lúc: {0}\n- Lý do: {1}",
                        objInputVoucher.DeletedDate.Value.ToString("dd/MM/yyyy HH:mm"),
                        objInputVoucher.ReasonDeleted);
                    labelResonDeleted.Visible = objInputVoucher.IsDeleted;
                }
                RefreshGrid();
                ucVATType.VatTypeID = objInputVoucher.VATTypeID;
                vndDiscountPercent.EditValue = objInputVoucher.DiscountPercent;
                vndDiscount.EditValue = objInputVoucher.Discount;
                vndSurcharge.EditValue = objInputVoucher.Surcharge;


                vndAmount.EditValue = objInputVoucher.Amount;
                vndDiscountAmount.EditValue = objInputVoucher.DiscountAmount;
                vndVATAmount.EditValue = objInputVoucher.VATAmount;
                vndTotalAmount.EditValue = objInputVoucher.TotalAmount;
                vndPaid.EditValue = objInputVoucher.Paid;
                CalculatorTotalAmount(false);

                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = !objInputVoucher.IsDeleted & bolIsAllowEdit;
                btnDelete.Enabled = !objInputVoucher.IsDeleted & bolIsAllowDeleted;
                grvMain.OptionsBehavior.Editable = !objInputVoucher.IsDeleted;

                ucInputType.Enabled = false;
                ucStore.Enabled = false;
                if (IsShowFormDialog)
                {
                    textVoucherID.ReadOnly = true;
                    this.splitContainerControl1.SplitterPosition = 2;
                    productStoreSearchControl1.Enabled = false;
                }
            }

            textVoucherID.Focus();
            if (IsReturnForm)
                productStoreSearchControl1.PriceMode = 1;
            else
                productStoreSearchControl1.PriceMode = 2;
            return true;
        }
        #endregion

        #region GET OUTPUTVOUCHER
        private void textOutputVoucher_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textOutputVoucher.Text))
            {
                if (ucStore.StoreID < 1)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                    return;
                }
                if (ucInputType.InputTypeID < 1)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hình thức nhập!");
                    return;
                }

                DataTable dtbData = null;
                object[] objKeyword = new object[] {
                    "@StoreID", ucStore.StoreID,
                    "@OutputVoucherID", textOutputVoucher.Text.Trim().ToUpper()
                };
                objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "PM_GETOUTPUTTRANSFER", objKeyword);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                if (dtbData == null || dtbData.Rows.Count == 0)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin phiếu xuất hoặc đã nhập kho!");
                    return;
                }

                foreach (DataRow row in dtbData.Rows)
                {
                    AddDetail(row, Convert.ToDecimal(row["QUANTITY"]), false);
                }
                RefreshGrid();
                ucStoreChanged.StoreID = Convert.ToInt32(dtbData.Rows[0]["STOREID"]);
                textCustomerAddress.Text = Convert.ToString(dtbData.Rows[0]["STOREADDRESS"]);
                textCustomerPhone.Text = Convert.ToString(dtbData.Rows[0]["STOREPHONE"]);
            }
        }

        #endregion

        #region PRINT VOUCHER
        private void buttonPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (!buttonPrint.Enabled)
                    return;
                if (objInputVoucher == null)
                    return;

                buttonPrint.Enabled = false;
                if (chkViewPrint.Checked)
                {
                    string reportPath = string.Empty;

                    ClinicManagement.BO.MD.Report objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDInputVoucher"]));
                    
                    if (objReport != null)
                    {
                        reportPath = objReport.FileRDLC;
                    }
                    else
                        reportPath = "\\PRINTS\\rptInputVoucher_A4.rdlc";

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    dsData.Value = objInputVoucher.InputVoucherDetailList.Where(r => r.IsDeleted == false).ToList();


                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "NH_" + objInputVoucher.InputVoucherID + "_" + objInputVoucher.InputDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objInputVoucher);
                    frm.reportDataSource = dsData;
                    frm.strFileRdlc = reportPath;
                    //frm.TopLevel = true;
                    frm.Show();

                }
                else
                {
                    Globals.PrintVoucher(objInputVoucher);
                }

                buttonPrint.Enabled = true;
            }
            catch (Exception ex)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, ex.Message);
            }
            finally
            {
            }
        }

        #endregion

        private void repDateTime_QueryPopUp(object sender, CancelEventArgs e)
        {
            DateEdit edit = sender as DateEdit;
            if (edit.EditValue == null || edit.EditValue is DBNull)
                edit.EditValue = DateTime.Now.AddMonths(6);
        }

        private void textCustomerPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(textCustomerPhone.Text))
            {
                ucCustomer.FindCustomerByKeyword(textCustomerPhone.Text.Trim());
            }
        }
    }
}


