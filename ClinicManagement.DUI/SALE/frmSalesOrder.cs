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
using ClinicManagement.BO.PM;
using Library.AppCore.LoadControls;
using DevExpress.XtraGrid.Columns;
using Microsoft.Reporting.WinForms;

namespace ClinicManagement.DUI.SALE
{
    public partial class frmSalesOrder : DevExpress.XtraEditors.XtraForm
    {
        #region VARIABLE
        public bool IsSalesForm = false;
        public bool IsReturnForm = false;
        private ClinicManagement.BO.PM.OutputVoucher objOutputVoucher = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbProductUnit = null;
        private DataTable dtbVatType = null;
        private bool bolIsAllowEdit = false; // Quyền chỉnh sửa phiếu
        private bool bolIsAllowDeleted = false; // Quyền hủy phiếu
        private bool bolIsSum = Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["SelectedIsSum"]);
        List<BO.PM.OutputVoucherDetail> lstOutputVoucherDetail = new List<BO.PM.OutputVoucherDetail>();

        public bool IsShowFormDialog = false;
        public bool IsShowProductSearchControl = true;
        public bool bolIsReloadPage = false;
        public string VoucherID = string.Empty;
        public BO.SM.QuoteVoucher quoteVoucher = null;
        #endregion

        public frmSalesOrder(bool _IsShowFormDialog = false)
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
        }

        private void frmSalesOrder_Load(object sender, EventArgs e)
        {
            Permission("btnOutputVoucherReport");
            InitControl();
            if (!string.IsNullOrEmpty(VoucherID))
                LoadVoucehrInfo(VoucherID);
            else if (quoteVoucher != null)
            {
                // Tao phieu xuat từ bảng bảo giá
                CreatedFromQuotation(quoteVoucher);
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
            if (lstOutputVoucherDetail != null)
            {
                grdMain.DataSource = (from itm in lstOutputVoucherDetail
                                      where itm.IsDeleted == false
                                      orderby itm.OrderIndex
                                      select itm).ToList();
                grdMain.RefreshDataSource();
            }

            CalculatorTotalAmount(true);
            grvMain.MoveLastVisible();
        }

        private void InitControl()
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grvMain);
            ucCustomer.IsCustomer = true;
            timer1.Enabled = true;
            vndQuantity.GotFocus += VndQuantity_GotFocus;
            ucCustomer.ValueChanged += UcCustomer_ValueChanged;
            ucVATType.ValueChanged += UcVATType_ValueChanged;
            ucStore.ValueChanged += UcStore_ValueChanged;
            ucOutputType.ValueChanged += ucOutputType_ValueChanged;
            ucOutputType.InitControl(false);
            ucStore.InitControl(false, true);
            outputStatusControl1.InitControl(false);
            ucVATType.IsLoad = true;
            colVAT.Visible = Globals.Default.objConfigSystems.VATType == 0;
            ucVATType.VatTypeID = Globals.Default.objConfigSystems.DefaultVATType;
            ucCustomer.CustomerID = Globals.Default.objConfigSystems.CustomerIDDefault;
            ucSalesUser.UserID = Globals.Default.objLoginUser.UserID;
            comboPaymentMethod.SelectedItem = "TM";
            if (!bolIsUpdated && IsSalesForm)
            {
                DataRow[] rows = Globals.OutputTypeCache.Select("ISSALE = 1");
                if (rows.Length > 0)
                {
                    ucOutputType.OutputTypeID = Convert.ToInt32(rows[0]["OUTPUTTYPEID"]);
                    ucOutputType.Enabled = false;
                }
            }
            else if (!bolIsUpdated && IsReturnForm)
            {
                DataRow[] rows = Globals.OutputTypeCache.Select("ISRETURN = 1");
                if (rows.Length > 0)
                {
                    ucOutputType.OutputTypeID = Convert.ToInt32(rows[0]["OUTPUTTYPEID"]);
                    ucOutputType.Enabled = false;
                }
            }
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
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn ngày xuất hàng!");
                dateInputDate.Focus();
                return false;
            }
            if (ucOutputType.OutputTypeID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hình thức xuất!");
                ucOutputType.Focus();
                return false;
            }
            if (ucOutputType.OutputType == 4) // xuất chuyen noi bo
            {
                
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

            if (lstOutputVoucherDetail == null || lstOutputVoucherDetail.Where(r => !string.IsNullOrWhiteSpace(r.ProductCode)).Count() == 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn sản phẩm xuất hàng!");
                return false;
            }
            if (lstOutputVoucherDetail.Where(r => r.Quantity <= 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Số lượng xuất hàng phải lớn hơn 0!");
                return false;
            }
            //if (lstOutputVoucherDetail.Where(r => r.SalePrice < 0).Count() > 0)
            //{
            //    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Đơn giá hàng hóa không được nhỏ hơn 0!");
            //    return false;
            //}
            if (lstOutputVoucherDetail.Where(r => r.DiscountPercent < 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chiết khấu hàng hóa không được nhỏ hơn 0!");
                return false;
            }
            return true;
        }

        private void ClearData()
        {
            textDescription.Text = textVoucherID.Text = string.Empty;
            lstOutputVoucherDetail.Clear();
            vndDiscount.EditValue = vndSurcharge.EditValue = vndPaid.EditValue = vndCostTransfer.EditValue = vndPaymentFee.EditValue = 0;
            vndDiscountPercent.EditValue = 0.00;
            RefreshGrid();
            dateInputDate.EditValue = DateTime.Now;
            if (bolIsUpdated)
                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = bolIsAllowEdit;
            else
                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = true;
            if (!IsSalesForm && !IsReturnForm)
                ucOutputType.Enabled = true;

            ucCustomer.Focus();
            ucCustomer.FocusCustomer();
            textProductName.Text = string.Empty;
            vndQuantity.EditValue = 1.00;
            comboQuantityUnit.Properties.DataSource = null;
            textCustomerPhone.Text = string.Empty;
            textCustomerAddress.Text = string.Empty;
        }

        private void AddDetail(DataRow rowProduct, decimal quantity, bool bolIsSum)
        {
            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                return;
            }
            if (ucOutputType.OutputTypeID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hình thức xuất!");
                return;
            }

            if (lstOutputVoucherDetail == null)
                lstOutputVoucherDetail = new List<BO.PM.OutputVoucherDetail>();
            OutputVoucherDetail objDetail = null;

            if (bolIsSum && lstOutputVoucherDetail.Any(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"])))
            {
                objDetail = lstOutputVoucherDetail.First(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"]));
                objDetail.Quantity += quantity;
            }
            else
            {
                objDetail = new OutputVoucherDetail();
                objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
                objDetail.CreatedDate = DateTime.Now;
                objDetail.ProductStoreID = Convert.ToString(rowProduct["PRODUCTSTOREID"]);
                objDetail.ProductUnitID = Convert.ToInt32(rowProduct["PRODUCTUNITID"]);
                objDetail.ProductCode = Convert.ToString(rowProduct["PRODUCTCODE"]);
                objDetail.BarCode = Convert.ToString(rowProduct["BARCODE"]);
                objDetail.ProductName = Convert.ToString(rowProduct["PRODUCTNAME"]);
                objDetail.QuantityUnitName = Convert.ToString(rowProduct["QUANTITYUNITNAME"]);
                objDetail.Quantity = quantity;
                objDetail.CostPrice = Convert.ToDecimal(rowProduct["COSTPRICE"]);
                DataTable dtbPrice = null;
                objResultMessage = new ClinicManagement.DA.MD.DA_ProductUnit().GetPrice(ref dtbPrice,
                    objDetail.ProductUnitID,
                    ucCustomer.CustomerID,
                    quantity,
                    ucOutputType.OutputType == 1 ? 0 : ucOutputType.OutputType == 3 ? 1 : 0,
                    dateInputDate.EditValue != null ? Convert.ToDateTime(dateInputDate.EditValue) : DateTime.Now);
                if (dtbPrice != null && dtbPrice.Rows.Count > 0)
                {
                    objDetail.SalePrice = Convert.ToDecimal(dtbPrice.Rows[0]["SALEPRICE"]);
                }
                else
                    objDetail.SalePrice = Convert.ToDecimal(rowProduct["SALEPRICE"]);
                objDetail.VAT = Convert.ToDecimal(rowProduct["VAT"]);
                objDetail.VATTypeID = Convert.ToInt32(rowProduct["VATTYPEID"]);
                objDetail.DiscountPercent = 0;
                objDetail.Ratio = Convert.ToDecimal(rowProduct["RATIO"]);
                //objDetail.TotalAmount = Math.Round(objDetail.SalePrice * objDetail.Quantity * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
                objDetail.OrderIndex = lstOutputVoucherDetail.Count() + 1;
                lstOutputVoucherDetail.Add(objDetail);
                grvMain.FocusedRowHandle = grvMain.RowCount - 1;
            }

            textBarcode.Text = string.Empty;
            textBarcode.Focus();
            vndQuantity.EditValue = 1.00;
            comboQuantityUnit.Properties.DataSource = null;
            comboQuantityUnit.EditValue = null;
        }


        private BO.ACC.Voucher CreatedVoucher(BO.PM.OutputVoucher outputVoucher)
        {
            if (ucOutputType.VoucherTypeID < 1)
                return null;

            DataRow[] row = Globals.VoucherTypeCache.Select("VOUCHERTYPEID = " + ucOutputType.VoucherTypeID.ToString());
            int intIsSpend = 1;
            if (row.Length > 0)
                intIsSpend = Convert.ToInt32(row[0]["ISSPEND"]);

            BO.ACC.Voucher objVoucher = new BO.ACC.Voucher();

            objVoucher.VoucherID = textVoucherID.Text;
            objVoucher.IsSpend = intIsSpend;
            objVoucher.VoucherTypeID = ucOutputType.VoucherTypeID;
            objVoucher.StoreID = ucStore.StoreID;
            objVoucher.VoucherDate = outputVoucher.OutputDate.AddSeconds(1);
            objVoucher.Payer = outputVoucher.CustomerName;
            objVoucher.PayerChar = Globals.BoDauTiengViet(outputVoucher.CustomerName);
            objVoucher.Address = outputVoucher.CustomerAddress;
            objVoucher.Amount = (Convert.ToDecimal(vndPaid.EditValue) > Convert.ToDecimal(vndTotalAmount.EditValue) ? Convert.ToDecimal(vndTotalAmount.EditValue) : Convert.ToDecimal(vndPaid.EditValue));
            objVoucher.CustomerID = outputVoucher.CustomerID;
            objVoucher.PaymentMethod = comboPaymentMethod.SelectedItem.ToString();
            switch (ucOutputType.OutputType)
            {
                case 1: // XUẤT BÁN
                    objVoucher.PayFor = "Thu tiền hàng";
                    break;
                case 2: // XUẤT KHUYẾN MÃI
                    objVoucher.PayFor = "Thu tiền hàng khuyến mãi";
                    break;
                case 3: // xuất trả
                    objVoucher.PayFor = "Thu tiền hàng trả lại nhà cung cấp";
                    break;
                case 4: // xuất chuyển
                    objVoucher.PayFor = string.Empty;
                    break;
                case 5: // xuất dieu chỉnh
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

        private List<BO.ACC.VoucherDetail> CreatedVoucherDetail(BO.PM.OutputVoucher outputVoucher)
        {
            List<BO.ACC.VoucherDetail> voucherDetails = new List<BO.ACC.VoucherDetail>();

            //decimal decPaid = Convert.ToDecimal(vndPaid.EditValue);
            //foreach (BO.PM.OutputVoucherDetail objDetail in outputVoucher.OutputVoucherDetailList)
            //{
            //    BO.ACC.VoucherDetail
            //}

            return voucherDetails;
        }
        #endregion

        #region REFERENCE CONTROL EVENT
        private int ProductStoreSearchControl1_SelectedProduct(DataRow rowProduct, decimal quantity, bool bolIsSum)
        {
            AddDetail(rowProduct, quantity, bolIsSum);
            RefreshGrid();
            textBarcode.Focus();
            textBarcode.Text = string.Empty;
            return 1;
        }


        private void UcStore_ValueChanged(object sender, EventArgs e)
        {
            if (lstOutputVoucherDetail != null && lstOutputVoucherDetail.Count > 0 && ucStore.StoreID != ucStore.OldStoreID)
            {
                if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn thay đổi kho xuất? Chi tiết sản phẩm sẽ bị xóa.", 2) == DialogResult.No)
                {
                    ucStore.StoreID = ucStore.OldStoreID;
                    return;
                }
                else
                {
                    lstOutputVoucherDetail.Clear();
                    RefreshGrid();

                }
            }
            LoadCombobox();
            ucSalesUser.StoreID = ucStore.StoreID;
            ucSalesUser.InitControl(false, false, false);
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
                //ucSalesUser.UserID = ucCustomer.objCustomer.SalesUserID;
            }
            else
            {
                textCustomerPhone.Text = textCustomerAddress.Text = string.Empty;
            }
        }

        private void ucOutputType_ValueChanged(object sender, EventArgs e)
        {
            //textOutputVoucher.Visible = labelOutputVoucher.Visible = ucOutputType.OutputType == 3;
            if (ucOutputType.OutputType != 4)
            {
                labelCustomer.Text = "Mã khách hàng:";
                ucCustomer.Visible = true;
                if (ucOutputType.OutputType == 1)
                    ucCustomer.InitControl(true, false);
                else if (ucOutputType.OutputType == 3)
                    ucCustomer.InitControl(false, true);
            }
            else
            {
                // Xuất chuyển nội bộ
                labelCustomer.Text = "Chuyển đến:";
                ucCustomer.Visible = false;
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
                //buttonPrint_Click(null, null);
                Globals.PrintVoucher(objOutputVoucher, "ReportIDInvoice");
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
                // buttonPrint_Click(null, null);
                // Globals.PrintVoucher(objOutputVoucher, "ReportIDInvoice");
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu phiếu xuất thành công!");
                ClearData();
                this.DialogResult = DialogResult.OK;
            }
            btnUpdate.Enabled = true;

            //SYSFORM.frmPayment frm = new SYSFORM.frmPayment();
            //frm.TotalAmount = Convert.ToDecimal(vndTotalAmount.EditValue);
            //frm.ShowDialog();
            //return;
            //if (!btnUpdate.Enabled)
            //    return;
            //btnUpdate.Enabled = false;
            //if (UpdateVoucher())
            //{
            //    Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu phiếu xuất thành công!");
            //    ClearData();
            //    this.DialogResult = DialogResult.OK;
            //}
            //btnUpdate.Enabled = true;
        }

        private bool UpdateVoucher()
        {
            try
            {
                if (!ValidData())
                {
                    return false;
                }
                if (Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["ConfirmCreatedVoucher"])
                    && Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn lưu phiếu xuất kho?", 1) == DialogResult.No)
                {
                    return false;
                }
                if (!bolIsUpdated)
                    objOutputVoucher = new BO.PM.OutputVoucher();

                splashScreenManager1.ShowWaitForm();

                objOutputVoucher.OutputVoucherID = VoucherID;
                objOutputVoucher.StoreID = ucStore.StoreID;
                objOutputVoucher.OutputTypeID = ucOutputType.OutputTypeID;
                objOutputVoucher.OutputDate = Convert.ToDateTime(dateInputDate.EditValue);
                objOutputVoucher.SalesUserID = ucSalesUser.UserID;
                objOutputVoucher.OutputStatusID = outputStatusControl1.OutputStatusID;
                objOutputVoucher.VoucherNo = textVoucherNo.Text.Trim();
                if (ucOutputType.OutputType == 4)
                {

                }
                else
                {
                    objOutputVoucher.CustomerID = ucCustomer.CustomerID;
                    objOutputVoucher.CustomerName = !string.IsNullOrWhiteSpace(ucCustomer.textCustomerName.Text) ? ucCustomer.textCustomerName.Text.Trim() : ucCustomer.CustomerName;
                    objOutputVoucher.CustomerGroupCode = ucCustomer.objCustomer.CustomerGroupName;
                }
                objOutputVoucher.CustomerPhone = textCustomerPhone.Text.Trim();
                objOutputVoucher.CustomerAddress = textCustomerAddress.Text.Trim();
                objOutputVoucher.Description = textDescription.Text.Trim();
                objOutputVoucher.OutputVoucherDetailList = lstOutputVoucherDetail;
                objOutputVoucher.LoadingTeam = textLoadingTeam.Text.Trim();
                objOutputVoucher.LicensePlate = textLicensePlate.Text.Trim();
                objOutputVoucher.DiscountPercent = Convert.ToDecimal(vndDiscountPercent.EditValue);
                objOutputVoucher.VAT = ucVATType.VAT;
                objOutputVoucher.VATTypeID = ucVATType.VatTypeID;
                objOutputVoucher.PaymentMethod = comboPaymentMethod.SelectedItem.ToString();
                objOutputVoucher.Discount = Convert.ToDecimal(vndDiscount.EditValue);
                objOutputVoucher.Surcharge = Convert.ToDecimal(vndSurcharge.EditValue);
                objOutputVoucher.CostTransfer = Convert.ToDecimal(vndCostTransfer.EditValue);
                objOutputVoucher.PaymentFee = Convert.ToDecimal(vndPaymentFee.EditValue);

                objOutputVoucher.Amount = Convert.ToDecimal(vndAmount.EditValue);
                objOutputVoucher.VATAmount = Convert.ToDecimal(vndVATAmount.EditValue);
                objOutputVoucher.DiscountAmount = Convert.ToDecimal(vndDiscountAmount.EditValue);
                objOutputVoucher.TotalAmount = Convert.ToDecimal(vndTotalAmount.EditValue);
                objOutputVoucher.Paid = Convert.ToDecimal(vndPaid.EditValue);
                if (quoteVoucher != null)
                    objOutputVoucher.QuoteVoucherID = quoteVoucher.QuoteVoucherID.Trim();
                if (bolIsUpdated)
                {
                    objOutputVoucher.UpdatedUser = Globals.Default.objLoginUser.UserID;
                    objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().Update(objOutputVoucher);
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
                        objOutputVoucher.ACCVoucher = CreatedVoucher(objOutputVoucher);
                    }

                    objOutputVoucher.CreatedUser = Globals.Default.objLoginUser.UserID;
                    objOutputVoucher.CreatedUserName = Globals.Default.objLoginUser.FullName;
                    objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().Insert(objOutputVoucher);
                    if (objResultMessage.IsError)
                    {
                        Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                        return false;
                    }
                }

                bolIsReloadPage = true;
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                splashScreenManager1.CloseWaitForm();
            }
        }

        private void frmSalesOrder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                textBarcode.Focus();
                textBarcode.Text = string.Empty;
            }
            else if (e.KeyCode == Keys.F3)
            {
                if (grpDetail.CustomHeaderButtons[0].Properties.Checked)
                {
                    grpDetail_CustomButtonUnchecked(null, null);
                    grpDetail.CustomHeaderButtons[0].Properties.Checked = false;
                }
                else
                {
                    grpDetail_CustomButtonChecked(null, null);
                    grpDetail.CustomHeaderButtons[0].Properties.Checked = true;
                }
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
                vndPaid.Select();
            }
            else if (e.Control & e.KeyCode == Keys.N)
                mnuItemInsertDetail_Click(null, null);
            else if (e.Control & e.KeyCode == Keys.D)
                mnuItemDeleteDetail_Click(null, null);
        }

        private void SearchProductUnit_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit currentEditor = (sender as SearchLookUpEdit);
            DataRow[] rows = dtbProductUnit.Select("PRODUCTSTOREID = '" + currentEditor.EditValue.ToString() + "'");
            if (rows.Length > 0)
            {
                BO.PM.OutputVoucherDetail objDetail = (BO.PM.OutputVoucherDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
                objDetail.ProductUnitID = Convert.ToInt32(rows[0]["PRODUCTUNITID"]);
                objDetail.ProductStoreID = currentEditor.EditValue.ToString();
                objDetail.ProductName = rows[0]["PRODUCTNAME"].ToString();
                objDetail.ProductCode = rows[0]["PRODUCTCODE"].ToString();
                objDetail.BarCode = rows[0]["BARCODE"].ToString();
                objDetail.QuantityUnitName = rows[0]["QUANTITYUNITNAME"].ToString();
                objDetail.Quantity = 1;
                objDetail.SalePrice = Convert.ToDecimal(rows[0]["SALEPRICE"]);
                objDetail.CostPrice = Convert.ToDecimal(rows[0]["COSTPRICE"]);
                objDetail.DiscountPercent = 0;
                objDetail.VAT = Convert.ToDecimal(rows[0]["VAT"]);
                objDetail.VATTypeID = Convert.ToInt32(rows[0]["VATTYPEID"]);
                objDetail.Ratio = Convert.ToDecimal(rows[0]["RATIO"]);
                //objDetail.TotalAmount = Math.Round(objDetail.Quantity * objDetail.SalePrice * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
                grdMain.RefreshDataSource();
                CalculatorTotalAmount(true);
            }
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
            if (ucOutputType.OutputTypeID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hình thức xuất!");
                return;
            }

            if (lstOutputVoucherDetail == null)
                lstOutputVoucherDetail = new List<BO.PM.OutputVoucherDetail>();

            OutputVoucherDetail objDetail = new OutputVoucherDetail();
            objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
            objDetail.CreatedDate = DateTime.Now;
            objDetail.ProductStoreID = string.Empty;
            objDetail.ProductUnitID = 0;
            objDetail.ProductCode = string.Empty;
            objDetail.ProductName = string.Empty;
            objDetail.QuantityUnitName = string.Empty;
            objDetail.Quantity = 1;
            objDetail.SalePrice = 0;
            objDetail.CostPrice = 0;
            objDetail.VAT = 0;
            objDetail.VATTypeID = -1;
            objDetail.DiscountPercent = 0;
            objDetail.Ratio = 1;
            //objDetail.TotalAmount = 0;
            objDetail.OrderIndex = lstOutputVoucherDetail.Count() + 1;
            lstOutputVoucherDetail.Add(objDetail);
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
            OutputVoucherDetail objOutputVoucherDetail = (BO.PM.OutputVoucherDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
            if (objOutputVoucherDetail == null)
                return;
            string strProductName = objOutputVoucherDetail.ProductName;
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy sản phẩm [" + strProductName.Trim() + "]?", 2) == DialogResult.Yes)
            {
                foreach (var item in lstOutputVoucherDetail.Where(r => r.IsDeleted == false))
                {
                    if (item.OrderIndex > objOutputVoucherDetail.OrderIndex)
                        item.OrderIndex -= 1;
                }
                if (!string.IsNullOrEmpty(objOutputVoucherDetail.OutputVoucherDetailID))
                    objOutputVoucherDetail.IsDeleted = true;
                else
                    lstOutputVoucherDetail.Remove(objOutputVoucherDetail);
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
                objOutputVoucher.ReasonDeleted = frm.ContentString;
                objOutputVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().Delete(objOutputVoucher);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                bolIsReloadPage = true;
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy phiếu xuất thành công!");
                this.DialogResult = DialogResult.OK;
            }
        }

        #endregion

        #region CALCULATOR TOTALAMOUNT
        private void CalculatorTotalAmount(bool bolCalDetail)
        {
            try
            {
                if (lstOutputVoucherDetail != null)
                {
                    decimal amount = 0;
                    decimal taxamount = 0;
                    if (bolCalDetail)
                    {
                        foreach (var item in lstOutputVoucherDetail)
                        {
                            if (!item.IsDeleted)
                            {
                                amount += item.TotalAmount;
                                taxamount += (item.TotalAmount * item.VAT / 100);
                            }
                        }
                    }
                    else
                        amount = Convert.ToDecimal(vndAmount.EditValue);

                    vndAmount.EditValue = amount;

                    // CHIET KHAU %
                    decimal dispercent = Convert.ToDecimal(vndDiscountPercent.EditValue);
                    decimal dispercentAmount = 0;
                    dispercentAmount = Math.Round(amount * dispercent / 100, 0, MidpointRounding.AwayFromZero);
                    vndDiscountAmount.EditValue = dispercentAmount;

                    // THUE GTGT
                    int vat = ucVATType.VAT;
                    taxamount = Math.Round((amount - dispercentAmount) * vat / 100, 0, MidpointRounding.AwayFromZero);
                    vndVATAmount.EditValue = taxamount;

                    // PHÍ DỊCH VỤ
                    decimal discount = Convert.ToDecimal(vndDiscount.EditValue);
                    // PHÍ THANH TOÁN
                    decimal paymentFee = Convert.ToDecimal(vndPaymentFee.EditValue);
                    // PHÍ CỐ ĐỊNH
                    decimal costTransfer = Convert.ToDecimal(vndCostTransfer.EditValue);
                    // PHU THU
                    decimal surcharge = Convert.ToDecimal(vndSurcharge.EditValue);

                    // TONG TIEN
                    decimal totalAmount = 0;
                    totalAmount = Math.Round(amount + taxamount + surcharge - dispercentAmount - discount - costTransfer - paymentFee, 0, MidpointRounding.AwayFromZero);
                    vndTotalAmount.EditValue = totalAmount;
                    decimal paid = 0;
                    if (Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["AutoInputPayment"]))
                    {
                        paid = totalAmount;
                        vndPaid.EditValue = paid;
                    }
                    else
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
            if (e.Column.Name == "colQuantity" || e.Column.Name == "colSalePrice" || e.Column.Name == "colInputPrice" || e.Column.Name == "colDiscountPercent" || e.Column.Name == "colVAT")
            {
                BO.PM.OutputVoucherDetail objDetail = (BO.PM.OutputVoucherDetail)grvMain.GetRow(e.RowHandle);
                if (objDetail != null)
                {
                    //objDetail.TotalAmount = Math.Round(objDetail.Quantity * objDetail.SalePrice * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
                    CalculatorTotalAmount(true);
                }
            }
        }

        private void grvMain_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.Name == "colProductID")
            {
                BO.PM.OutputVoucherDetail objDetail = (BO.PM.OutputVoucherDetail)grvMain.GetRow(e.RowHandle);
                if (objDetail != null && dtbProductUnit != null && !string.IsNullOrEmpty(e.Value.ToString()))
                {
                    DataRow[] rows = dtbProductUnit.Select(string.Format("PRODUCTSTOREID = '{0}'", e.Value));
                    if (rows.Length > 0)
                    {
                        objDetail.ProductUnitID = Convert.ToInt32(rows[0]["PRODUCTUNITID"]);
                        objDetail.ProductCode = rows[0]["PRODUCTCODE"].ToString();
                        objDetail.ProductName = rows[0]["PRODUCTNAME"].ToString();
                        objDetail.ProductStoreID = e.Value.ToString();
                        objDetail.QuantityUnitName = rows[0]["QUANTITYUNITNAME"].ToString();
                        objDetail.CostPrice = Convert.ToDecimal(rows[0]["COSTPRICE"]);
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
            if (decPaid > 0 && decPaid >= decTotalAmount)
                outputStatusControl1.OutputStatusID = 4;
            else if (!bolIsUpdated)
                outputStatusControl1.OutputStatusID = 0;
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

        private void vndCostTransfer_EditValueChanged(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(vndCostTransfer.EditValue) > Convert.ToDecimal(vndTotalAmount.EditValue))
                vndCostTransfer.EditValue = vndTotalAmount.EditValue;
            CalculatorTotalAmount(false);
        }

        private void vndPaymentFee_EditValueChanged(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(vndPaymentFee.EditValue) > Convert.ToDecimal(vndTotalAmount.EditValue))
                vndPaymentFee.EditValue = vndTotalAmount.EditValue;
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
            BO.PM.OutputVoucherDetail objDetail = (BO.PM.OutputVoucherDetail)grvMain.GetFocusedRow();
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
            objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().LoadInfo(ref objOutputVoucher, strVoucherID);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }

            if (objOutputVoucher != null)
            {
                bolIsUpdated = true;
                timer1.Stop();
                textVoucherID.Text = VoucherID = objOutputVoucher.OutputVoucherID;
                ucOutputType.OutputTypeID = objOutputVoucher.OutputTypeID;
                ucStore.StoreID = objOutputVoucher.StoreID;
                textVoucherNo.Text = objOutputVoucher.VoucherNo;
                outputStatusControl1.OutputStatusID = objOutputVoucher.OutputStatusID;
                if (ucOutputType.OutputType == 4)
                {
                    
                }
                else
                {
                    ucCustomer.CustomerID = objOutputVoucher.CustomerID;
                    ucCustomer.CustomerName = objOutputVoucher.CustomerName;
                }
                textCustomerPhone.Text = objOutputVoucher.CustomerPhone;
                textCustomerAddress.Text = objOutputVoucher.CustomerAddress;
                dateInputDate.EditValue = objOutputVoucher.OutputDate;
                if (objOutputVoucher.SalesUserID > 0)
                    ucSalesUser.UserID = objOutputVoucher.SalesUserID;
                textDescription.Text = objOutputVoucher.Description;
                textLoadingTeam.Text = objOutputVoucher.LoadingTeam;
                textLicensePlate.Text = objOutputVoucher.LicensePlate;
                comboPaymentMethod.SelectedItem = objOutputVoucher.PaymentMethod;
                lstOutputVoucherDetail = objOutputVoucher.OutputVoucherDetailList;
                if (objOutputVoucher.IsDeleted)
                {
                    labelResonDeleted.Text = string.Format("- Hủy lúc: {0}\n- Lý do: {1}",
                        objOutputVoucher.DeletedDate.Value.ToString("dd/MM/yyyy HH:mm"),
                        objOutputVoucher.ReasonDeleted);
                    labelResonDeleted.Visible = objOutputVoucher.IsDeleted;
                }
                if (!lstOutputVoucherDetail.Any(r => r.OrderIndex != 0))
                {
                    int i_index = 1;
                    foreach (var item in lstOutputVoucherDetail)
                    {
                        item.OrderIndex = i_index;
                        i_index += 1;
                    }
                }
                RefreshGrid();
                ucVATType.VatTypeID = objOutputVoucher.VATTypeID;
                vndDiscountPercent.EditValue = objOutputVoucher.DiscountPercent;
                vndDiscount.EditValue = objOutputVoucher.Discount;
                vndSurcharge.EditValue = objOutputVoucher.Surcharge;
                vndCostTransfer.EditValue = objOutputVoucher.CostTransfer;
                vndPaymentFee.EditValue = objOutputVoucher.PaymentFee;

                vndAmount.EditValue = objOutputVoucher.Amount;
                vndDiscountAmount.EditValue = objOutputVoucher.DiscountAmount;
                vndVATAmount.EditValue = objOutputVoucher.VATAmount;
                vndTotalAmount.EditValue = objOutputVoucher.TotalAmount;
                vndPaid.EditValue = objOutputVoucher.Paid;
                CalculatorTotalAmount(false);

                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = !objOutputVoucher.IsDeleted & bolIsAllowEdit;
                btnDelete.Enabled = !objOutputVoucher.IsDeleted & bolIsAllowDeleted;
                grvMain.OptionsBehavior.Editable = !objOutputVoucher.IsDeleted;

                ucOutputType.Enabled = false;
                ucStore.Enabled = false;
                if (IsShowFormDialog)
                {
                    textVoucherID.ReadOnly = true;
                }
            }

            textVoucherID.Focus();

            return true;
        }

        private bool CreatedFromQuotation(BO.SM.QuoteVoucher objQuoteVoucher)
        {
            bolIsUpdated = false;
            ucStore.StoreID = objQuoteVoucher.StoreID;
            if (ucOutputType.OutputType == 4)
            {
            }
            else
            {
                ucCustomer.CustomerID = objQuoteVoucher.CustomerID;
                ucCustomer.CustomerName = objQuoteVoucher.CustomerName;
            }
            textCustomerPhone.Text = objQuoteVoucher.CustomerPhone;
            textCustomerAddress.Text = objQuoteVoucher.CustomerAddress;
            dateInputDate.EditValue = DateTime.Now;
            ucSalesUser.UserID = objQuoteVoucher.CreatedUser;
            textDescription.Text = objQuoteVoucher.Description;
            if (lstOutputVoucherDetail == null)
                lstOutputVoucherDetail = new List<BO.PM.OutputVoucherDetail>();
            foreach (var row in objQuoteVoucher.QuoteVoucherDetailList)
            {
                OutputVoucherDetail objDetail = null;
                //if (IsMergeDetail && lstOutputVoucherDetail.Any(r => r.ProductStoreID == row.ProductStoreID))
                //{
                //    objDetail = lstOutputVoucherDetail.First(r => r.ProductStoreID == row.ProductStoreID);
                //    objDetail.Quantity += row.Quantity;
                //}
                //else
                //{
                objDetail = new OutputVoucherDetail();
                objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
                objDetail.CreatedDate = DateTime.Now;
                objDetail.ProductStoreID = row.ProductStoreID;
                objDetail.ProductUnitID = row.ProductUnitID;
                objDetail.ProductCode = row.ProductCode;
                objDetail.ProductName = row.ProductName;
                objDetail.QuantityUnitName = row.QuantityUnitName;
                objDetail.Quantity = row.Quantity;
                objDetail.SalePrice = row.SalePrice;
                objDetail.VAT = row.VAT;
                objDetail.VATTypeID = row.VATTypeID;
                objDetail.Discount = row.Discount;
                objDetail.DiscountPercent = row.DiscountPercent;
                objDetail.Ratio = row.Ratio;
                //objDetail.TotalAmount = Math.Round(objDetail.SalePrice * objDetail.Quantity * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
                DataRow[] rows = dtbProductUnit.Select(string.Format("PRODUCTSTOREID = '{0}'", row.ProductStoreID));
                if (rows.Length > 0)
                {
                    objDetail.CostPrice = Convert.ToDecimal(rows[0]["COSTPRICE"]);
                }
                objDetail.OrderIndex = row.OrderIndex;
                lstOutputVoucherDetail.Add(objDetail);
                grvMain.FocusedRowHandle = grvMain.RowCount - 1;
                //}
            }
            RefreshGrid();
            ucVATType.VatTypeID = objQuoteVoucher.VATTypeID;
            vndDiscountPercent.EditValue = objQuoteVoucher.DiscountPercent;
            vndDiscount.EditValue = objQuoteVoucher.Discount;
            vndSurcharge.EditValue = objQuoteVoucher.Surcharge;


            vndAmount.EditValue = objQuoteVoucher.Amount;
            vndDiscountAmount.EditValue = objQuoteVoucher.DiscountAmount;
            vndVATAmount.EditValue = objQuoteVoucher.VATAmount;
            vndTotalAmount.EditValue = objQuoteVoucher.TotalAmount;
            vndPaid.EditValue = objQuoteVoucher.Paid;
            CalculatorTotalAmount(false);
            ucStore.Enabled = false;
            textVoucherID.Focus();
            return true;
        }
        #endregion

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (!buttonPrint.Enabled)
                return;
            if (objOutputVoucher == null)
                return;
            try
            {
                if (chkViewPrint.Checked)
                {
                    string reportPath = string.Empty;
                    ClinicManagement.BO.MD.Report objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDInvoice"]));
                    if (objReport != null)
                    {
                        reportPath = objReport.FileRDLC;
                    }
                    else
                        reportPath = "\\PRINTS\\rptOutputVoucher_A5_F.rdlc";

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    dsData.Value = objOutputVoucher.OutputVoucherDetailList.Where(r => r.IsDeleted == false).OrderBy(r=>r.OrderIndex).ToList();


                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "BILL_" + objOutputVoucher.OutputVoucherID + "_" + objOutputVoucher.OutputDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objOutputVoucher);
                    frm.reportDataSource = dsData;
                    frm.strFileRdlc = reportPath;
                    //frm.TopLevel = true;
                    frm.Show();

                }
                else
                {
                    Globals.PrintVoucher(objOutputVoucher, "ReportIDInvoice");
                }
            }
            catch (Exception ex)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, ex.Message);
            }
            finally
            {
            }
        }

        private void grdMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (grvMain.FocusedRowHandle > -1)
            {
                OutputVoucherDetail objOutputVoucherDetail = (OutputVoucherDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
                int old_index = objOutputVoucherDetail.OrderIndex;
                if (e.Control && e.KeyCode == Keys.Up)
                {
                    if (old_index == 1)
                        return;
                    foreach (var item in lstOutputVoucherDetail.Where(r => r.IsDeleted == false))
                    {
                        if (item.OrderIndex == objOutputVoucherDetail.OrderIndex - 1)
                            item.OrderIndex += 1;
                    }
                    objOutputVoucherDetail.OrderIndex -= 1;
                    RefreshGrid();
                    grvMain.FocusedRowHandle = objOutputVoucherDetail.OrderIndex;
                    grvMain.SelectRow(grvMain.FocusedRowHandle);
                }
                else if (e.Control && e.KeyCode == Keys.Down)
                {
                    if (old_index == lstOutputVoucherDetail.Where(r => r.IsDeleted == false).Count())
                        return;
                    foreach (var item in lstOutputVoucherDetail.Where(r => r.IsDeleted == false))
                    {
                        if (item.OrderIndex == objOutputVoucherDetail.OrderIndex + 1)
                            item.OrderIndex -= 1;
                    }
                    objOutputVoucherDetail.OrderIndex += 1;
                    RefreshGrid();
                    grvMain.FocusedRowHandle = objOutputVoucherDetail.OrderIndex - 2;
                    grvMain.SelectRow(grvMain.FocusedRowHandle);
                }

            }
        }

        private void textBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textBarcode.Text))
            {
                if (ucStore.StoreID < 1)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                    return;
                }

                SearchProduct();
            }
        }

        public bool SearchProduct()
        {
            object[] objKeyword = new object[] {
                "@STOREID", ucStore.StoreID,
                "@ISBARCODE", true,
                "@BARCODE", textBarcode.Text.Trim(),
                "@KEYWORD", string.Empty
            };

            objResultMessage = new ClinicManagement.DA.MD.DA_ProductStore().SearchData(ref dtbProductUnit, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }
            if (dtbProductUnit != null && dtbProductUnit.Rows.Count > 0)
            {
                textBarcode.Properties.Appearance.ForeColor = Color.Empty;
                textProductName.Text = dtbProductUnit.Rows[0]["PRODUCTNAME"].ToString();

                comboQuantityUnit.Properties.DataSource = dtbProductUnit;
                comboQuantityUnit.Properties.ValueMember = "PRODUCTUNITID";
                comboQuantityUnit.Properties.DisplayMember = "QUANTITYUNITNAME";
                comboQuantityUnit.EditValue = dtbProductUnit.Rows[0]["PRODUCTUNITID"].ToString();
                if (dtbProductUnit.Rows.Count == 1)
                {
                    AddDetail(dtbProductUnit.Rows[0], Convert.ToDecimal(vndQuantity.EditValue), bolIsSum);
                    RefreshGrid();
                }
                else
                {
                    comboQuantityUnit.Focus();
                }
                return true;
            }
            else
            {
                textBarcode.Properties.Appearance.ForeColor = Color.Red;
                textProductName.Text = "Không tìm thấy sản phẩm";
            }
            return false;
        }

        private void grpDetail_CustomButtonChecked(object sender, DevExpress.XtraBars.Docking2010.BaseButtonEventArgs e)
        {
            grvMain.OptionsBehavior.Editable = true;
        }

        private void grpDetail_CustomButtonUnchecked(object sender, DevExpress.XtraBars.Docking2010.BaseButtonEventArgs e)
        {
            grvMain.OptionsBehavior.Editable = false;
        }

        private void vndQuantity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && comboQuantityUnit.EditValue != null)
            {
                DataTable dtb = (DataTable)comboQuantityUnit.Properties.DataSource;
                DataRow[] row = dtb.Select("PRODUCTUNITID=" + comboQuantityUnit.EditValue.ToString());
                if (row.Length > 0)
                AddDetail(row[0], Convert.ToDecimal(vndQuantity.EditValue), bolIsSum);
                RefreshGrid();
            }
        }

        private void comboQuantityUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (this.GetNextControl(ActiveControl, true) != null)
                {
                    e.Handled = true;
                    vndQuantity.Focus();
                }
            }
        }

        private void VndQuantity_GotFocus(object sender, EventArgs e)
        {
            vndQuantity.SelectAll();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            dateInputDate.EditValue = DateTime.Now;
        }

        private void grpDetail_CustomButtonClick(object sender, DevExpress.XtraBars.Docking2010.BaseButtonEventArgs e)
        {
            if (lstOutputVoucherDetail != null && lstOutputVoucherDetail.Count > 0)
            {
                if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy sản phẩm đã chọn?", 2) == DialogResult.Yes)
                {
                    lstOutputVoucherDetail.Clear();
                    RefreshGrid();
                }
            }
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                return;
            }
            if (ucOutputType.OutputTypeID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn hình thức xuất!");
                return;
            }

            ClinicManagement.DUI.SEARCH.frmProductUnitSearch frm = new SEARCH.frmProductUnitSearch();
            frm.StoreID = ucStore.StoreID;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.ProductUnit != null)
                {
                    if (lstOutputVoucherDetail == null)
                        lstOutputVoucherDetail = new List<BO.PM.OutputVoucherDetail>();
                    OutputVoucherDetail objDetail = null;

                    if (bolIsSum && lstOutputVoucherDetail.Any(r => r.ProductStoreID == frm.ProductStoreID && r.ProductUnitID == frm.ProductUnit.ProductUnitID))
                    {
                        objDetail = lstOutputVoucherDetail.First(r => r.ProductStoreID == frm.ProductStoreID && r.ProductUnitID == frm.ProductUnit.ProductUnitID);
                        objDetail.Quantity += 1;
                        DataTable dtbPrice = null;
                        objResultMessage = new ClinicManagement.DA.MD.DA_ProductUnit().GetPrice(ref dtbPrice,
                            objDetail.ProductUnitID,
                            ucCustomer.CustomerID,
                            objDetail.Quantity,
                            0,
                            dateInputDate.EditValue != null ? Convert.ToDateTime(dateInputDate.EditValue) : DateTime.Now);
                        if (dtbPrice != null && dtbPrice.Rows.Count > 0)
                        {
                            objDetail.SalePrice = Convert.ToDecimal(dtbPrice.Rows[0]["SALEPRICE"]);
                        }
                    }
                    else
                    {
                        objDetail = new OutputVoucherDetail();
                        objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
                        objDetail.CreatedDate = DateTime.Now;
                        objDetail.ProductStoreID = frm.ProductStoreID;
                        objDetail.ProductUnitID = frm.ProductUnit.ProductUnitID;
                        objDetail.ProductCode = frm.ProductUnit.ProductCode;
                        objDetail.BarCode = frm.ProductUnit.BarCode;
                        objDetail.ProductName = frm.ProductUnit.ProductName;
                        objDetail.QuantityUnitName = frm.ProductUnit.QuantityUnitName;
                        objDetail.Quantity = 1;
                        objDetail.CostPrice = frm.ProductUnit.CostPrice;
                        DataTable dtbPrice = null;
                        objResultMessage = new ClinicManagement.DA.MD.DA_ProductUnit().GetPrice(ref dtbPrice,
                            objDetail.ProductUnitID,
                            ucCustomer.CustomerID,
                            objDetail.Quantity,
                            ucOutputType.OutputType == 1 ? 0 : ucOutputType.OutputType == 3 ? 1 : 0,
                            dateInputDate.EditValue != null ? Convert.ToDateTime(dateInputDate.EditValue) : DateTime.Now);
                        if (dtbPrice != null && dtbPrice.Rows.Count > 0)
                        {
                            objDetail.SalePrice = Convert.ToDecimal(dtbPrice.Rows[0]["SALEPRICE"]);
                        }
                        else
                            objDetail.SalePrice = frm.ProductUnit.SalePrice;
                        objDetail.VAT = frm.ProductUnit.Vat;
                        objDetail.VATTypeID = frm.ProductUnit.VatTypeID;
                        objDetail.DiscountPercent = 0;
                        objDetail.Ratio = frm.ProductUnit.Ratio;
                        //objDetail.TotalAmount = Math.Round(objDetail.SalePrice * objDetail.Quantity * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
                        objDetail.OrderIndex = lstOutputVoucherDetail.Count() + 1;
                        lstOutputVoucherDetail.Add(objDetail);
                        grvMain.FocusedRowHandle = grvMain.RowCount - 1;
                    }

                    RefreshGrid();

                    textBarcode.Text = string.Empty;
                    textBarcode.Focus();
                    vndQuantity.EditValue = 1.00;
                    comboQuantityUnit.Properties.DataSource = null;
                    comboQuantityUnit.EditValue = null;
                }
            }
        }

    }
}


