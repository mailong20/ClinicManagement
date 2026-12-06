using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ClinicManagement.BO.SM;
using Library.AppCore.LoadControls;
using DevExpress.XtraGrid.Columns;
using Microsoft.Reporting.WinForms;
using DevExpress.XtraGrid.Views.Grid;

namespace ClinicManagement.DUI.SALE
{
    public partial class frmQuoteVoucher : DevExpress.XtraEditors.XtraForm
    {
        #region VARIABLE
        private ClinicManagement.BO.SM.QuoteVoucher objQuoteVoucher = null;
        
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbProductUnit = null;
        private DataTable dtbVatType = null;
        private bool bolIsAllowEdit = false; // Quyền chỉnh sửa phiếu
        private bool bolIsAllowDeleted = false; // Quyền hủy phiếu

        List<BO.SM.QuoteVoucherDetail> lstQuoteVoucherDetail = new List<BO.SM.QuoteVoucherDetail>();

        private bool IsShowFormDialog = false;
        public bool IsShowProductSearchControl = true;
        public bool bolIsReloadPage = false;
        public string VoucherID = string.Empty;
        public ClinicManagement.BO.SM.QuoteVoucher objQuoteVoucherCopy = null;
        #endregion

        public frmQuoteVoucher(bool _IsShowFormDialog = false)
        {
            InitializeComponent();
            IsShowFormDialog = _IsShowFormDialog;
            if (IsShowFormDialog && !Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["WindowsState"]))
                this.WindowState = FormWindowState.Maximized;
        }

        private void frmQuoteVoucher_Load(object sender, EventArgs e)
        {
            Permission("btnQuoteManager");
            InitControl();
            if (!string.IsNullOrEmpty(VoucherID))
                LoadVoucehrInfo(VoucherID);
            else if (objQuoteVoucherCopy != null)
                CopyQuotation();
            else
            {
                dateInputDate.EditValue = DateTime.Now;
                btnDelete.Enabled = false;
                labelResonDeleted.Visible = false;
            }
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

            colSalePrice.Visible = colTotalAmount.Visible = grpFooter.Visible =
                colDiscountPercent.Visible = colVAT.Visible = Globals.bolViewSalePrice;
        }

        #region PRIVATE METHOD
        public void RefreshGrid(bool isFresh = true)
        {
            if (lstQuoteVoucherDetail != null)
            {
                grdMain.DataSource = (from itm in lstQuoteVoucherDetail
                                      where itm.IsDeleted == false
                                      orderby itm.OrderIndex
                                      select itm).ToList();
                if (isFresh)
                    grdMain.RefreshDataSource();
            }

            CalculatorTotalAmount(true);
            grvMain.MoveLastVisible();
        }

        private void InitControl()
        {
            splitContainerControl1.SplitterPosition = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ProductSplit"]);
            grvMain.OptionsBehavior.AutoSelectAllInEditor = true;
            grvMain.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseUp;
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grvMain);
            productStoreSearchControl1.PriceMode = 1;
            ucCustomer.ValueChanged += UcCustomer_ValueChanged;
            ucCustomer.InitControl(true, false);
            ucVATType.ValueChanged += UcVATType_ValueChanged;
            ucStore.ValueChanged += UcStore_ValueChanged;
            productStoreSearchControl1.SelectedProduct += ProductStoreSearchControl1_SelectedProduct;
            ucStore.InitControl(false, true);
            ucVATType.IsLoad = true;
            colVAT.Visible = Globals.Default.objConfigSystems.VATType == 0;
            ucVATType.VatTypeID = Globals.Default.objConfigSystems.DefaultVATType;
            timer1.Enabled = true;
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
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn ngày đặt hàng!");
                dateInputDate.Focus();
                return false;
            }

            if (ucCustomer.CustomerID <= 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn khách hàng!");
                ucCustomer.Focus();
                return false;
            }

            if (lstQuoteVoucherDetail == null || lstQuoteVoucherDetail.Where(r => !string.IsNullOrWhiteSpace(r.ProductCode)).Count() == 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn sản phẩm đặt hàng!");
                return false;
            }
            if (lstQuoteVoucherDetail.Where(r => r.Quantity < 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Số lượng không được nhỏ hơn 0!");
                return false;
            }
            if (lstQuoteVoucherDetail.Where(r => r.SalePrice < 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Đơn giá hàng hóa không được nhỏ hơn 0!");
                return false;
            }
            if (lstQuoteVoucherDetail.Where(r => r.DiscountPercent < 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chiết khấu hàng hóa không được nhỏ hơn 0!");
                return false;
            }
            return true;
        }

        private void ClearData()
        {
            textDescription.Text = textVoucherID.Text = string.Empty;
            lstQuoteVoucherDetail.Clear();
            vndDiscount.EditValue = vndSurcharge.EditValue = vndPaid.EditValue = 0;
            vndDiscountPercent.EditValue = 0.00;
            ucVATType.VatTypeID = Globals.Default.objConfigSystems.DefaultVATType;
            RefreshGrid();
            productStoreSearchControl1.ClearSearch();
            dateInputDate.EditValue = DateTime.Now;
            if (bolIsUpdated)
                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = bolIsAllowEdit;
            else
                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = true;
            ucCustomer.Focus();
            ucCustomer.FocusCustomer();
        }

        private void AddDetail(DataRow rowProduct, decimal quantity, bool bolIsSum)
        {
            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh!");
                return;
            }

            if (lstQuoteVoucherDetail == null)
                lstQuoteVoucherDetail = new List<BO.SM.QuoteVoucherDetail>();
            QuoteVoucherDetail objDetail = null;

            DateTime orderDate = dateInputDate.EditValue is DateTime dt
                    ? dt
                    : DateTime.Now;

            if (Convert.ToInt32(rowProduct["PRODUCTUNITID"]) != Globals.Default.objConfigSystems.ProductUnitIDDefault
                && bolIsSum 
                && lstQuoteVoucherDetail.Any(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"])))
            {
                objDetail = lstQuoteVoucherDetail.First(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"]));
                objDetail.Quantity += quantity;

                objDetail.SalePrice = Globals.GetSalePrice(
                     objDetail.ProductUnitID,
                     ucCustomer.CustomerID,
                     objDetail.Quantity,
                     0,
                     orderDate,
                     Convert.ToDecimal(rowProduct["SALEPRICE"])
                 );
            }
            else
            {
                objDetail = new QuoteVoucherDetail();
                objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
                objDetail.CreatedDate = DateTime.Now;
                objDetail.ProductStoreID = Convert.ToString(rowProduct["PRODUCTSTOREID"]);
                objDetail.ProductUnitID = Convert.ToInt32(rowProduct["PRODUCTUNITID"]);
                objDetail.ProductCode = Convert.ToString(rowProduct["PRODUCTCODE"]);
                objDetail.ProductName = Convert.ToString(rowProduct["PRODUCTNAME"]);
                objDetail.QuantityUnitName = Convert.ToString(rowProduct["QUANTITYUNITNAME"]);
                objDetail.Quantity = quantity;
                objDetail.SalePrice = Globals.GetSalePrice(
                    objDetail.ProductUnitID,
                    ucCustomer.CustomerID,
                    objDetail.Quantity,
                    0,
                    orderDate,
                    Convert.ToDecimal(rowProduct["SALEPRICE"])
                );
                objDetail.VAT = Convert.ToDecimal(rowProduct["VAT"]);
                objDetail.VATTypeID = Convert.ToInt32(rowProduct["VATTYPEID"]);
                objDetail.DiscountPercent = 0;
                objDetail.Ratio = Convert.ToDecimal(rowProduct["RATIO"]);
                //objDetail.TotalAmount = Math.Round(objDetail.SalePrice * objDetail.Quantity * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
                objDetail.OrderIndex = lstQuoteVoucherDetail.Where(x => !x.IsDeleted).Count() + 1;
                lstQuoteVoucherDetail.Add(objDetail);
                grvMain.FocusedRowHandle = grvMain.RowCount - 1;
            }
        }


        private BO.ACC.Voucher CreatedVoucher(BO.SM.QuoteVoucher QuoteVoucher)
        {
            return null;
            //DataRow[] row = Globals.VoucherTypeCache.Select("VOUCHERTYPEID = 1" + ucQuoteType.VoucherTypeID.ToString());
            //int intIsSpend = 1;
            //if (row.Length > 0)
            //    intIsSpend = Convert.ToInt32(row[0]["ISSPEND"]);

            //BO.ACC.Voucher objVoucher = new BO.ACC.Voucher();

            //objVoucher.VoucherID = textVoucherID.Text;
            //objVoucher.IsSpend = intIsSpend;
            //objVoucher.VoucherTypeID = ucQuoteType.VoucherTypeID;
            //objVoucher.StoreID = ucStore.StoreID;
            //objVoucher.VoucherDate = QuoteVoucher.QuoteDate.AddSeconds(1);
            //objVoucher.Payer = QuoteVoucher.CustomerName;
            //objVoucher.PayerChar = Globals.BoDauTiengViet(QuoteVoucher.CustomerName);
            //objVoucher.Address = QuoteVoucher.CustomerAddress;
            //objVoucher.Amount = (Convert.ToDecimal(vndPaid.EditValue) > Convert.ToDecimal(vndTotalAmount.EditValue)? Convert.ToDecimal(vndTotalAmount.EditValue): Convert.ToDecimal(vndPaid.EditValue));
            //switch (ucQuoteType.QuoteType)
            //{
            //    case 1: // XUẤT BÁN
            //        objVoucher.PayFor = "Thu tiền hàng";
            //        break;
            //    case 2: // XUẤT KHUYẾN MÃI
            //        objVoucher.PayFor = "Thu tiền hàng khuyến mãi";
            //        break;
            //    case 3: // xuất trả
            //        objVoucher.PayFor = "Thu tiền hàng trả lại nhà cung cấp";
            //        break;
            //    case 4: // xuất chuyển
            //        objVoucher.PayFor = string.Empty;
            //        break;
            //    case 5: // xuất dieu chỉnh
            //        objVoucher.PayFor = string.Empty;
            //        break;
            //}

            //objVoucher.PayForChar = Globals.BoDauTiengViet(objVoucher.PayFor);

            //objVoucher.Documents = string.Empty;
            //objVoucher.InCluding = string.Empty;
            //objVoucher.DebitAccount = string.Empty;
            //objVoucher.CreditAccount = string.Empty;

            //objVoucher.Description = string.Empty;
            //objVoucher.Cashier = Globals.Default.objLoginUser.UserID;
            //objVoucher.CreatedUser = Globals.Default.objLoginUser.UserID;
            //objVoucher.ExecutiveDirector = string.Empty;
            //objVoucher.ChiefAccountant = string.Empty;
            //objVoucher.VoucherDetailList = null;


            //return objVoucher;
        }

        private List<BO.ACC.VoucherDetail> CreatedVoucherDetail(BO.SM.QuoteVoucher QuoteVoucher)
        {
            List<BO.ACC.VoucherDetail> voucherDetails = new List<BO.ACC.VoucherDetail>();

            //decimal decPaid = Convert.ToDecimal(vndPaid.EditValue);
            //foreach (BO.SM.QuoteVoucherDetail objDetail in QuoteVoucher.QuoteVoucherDetailList)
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
            productStoreSearchControl1.ResetQuantity();
            return 1;
        }

        private void UcStore_ValueChanged(object sender, EventArgs e)
        {
            if (lstQuoteVoucherDetail != null && lstQuoteVoucherDetail.Count > 0 && ucStore.StoreID != ucStore.OldStoreID)
            {
                if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn thay đổi kho đặt hàng? Chi tiết sản phẩm sẽ bị xóa.", 2) == DialogResult.No)
                {
                    ucStore.StoreID = ucStore.OldStoreID;
                    return;
                }
                else
                {
                    lstQuoteVoucherDetail.Clear();
                    RefreshGrid();
                }
            }
            LoadCombobox();
            productStoreSearchControl1.StoreID = ucStore.StoreID;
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

        #endregion

        #region PRIVATE CONTROL EVENT

        private void btnUpdateAndPrint_Click(object sender, EventArgs e)
        {
            if (!btnUpdateAndPrint.Enabled)
                return;

            btnUpdateAndPrint.Enabled = false;

            if (UpdateVoucher())
            {
                Globals.PrintVoucher(objQuoteVoucher);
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
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu phiếu đặt hàng thành công!");
                ClearData();
                this.DialogResult = DialogResult.OK;
            }
            btnUpdate.Enabled = true;
        }

        private bool UpdateVoucher()
        {
            grvMain.PostEditor();        // Kết thúc edit cell hiện tại
            grvMain.UpdateCurrentRow();  // Commit dữ liệu dòng vào datasource

            if (!ValidData())
            {
                return false;
            }
            if (Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["ConfirmCreatedVoucher"])
                && Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn lưu phiếu đặt hàng?", 1) == DialogResult.No)
            {
                return false;
            }
            if (!bolIsUpdated)
                objQuoteVoucher = new BO.SM.QuoteVoucher();

            SetDataVoucher();

            if (bolIsUpdated)
            {
                objQuoteVoucher.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.SM.DA_QuoteVoucher().Update(objQuoteVoucher);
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
                    //objQuoteVoucher.ACCVoucher = CreatedVoucher(objQuoteVoucher);
                }

                objQuoteVoucher.CreatedUser = Globals.Default.objLoginUser.UserID;
                objQuoteVoucher.CreatedUserName = Globals.Default.objLoginUser.FullName;
                objResultMessage = new ClinicManagement.DA.SM.DA_QuoteVoucher().Insert(objQuoteVoucher);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return false;
                }
            }

            bolIsReloadPage = true;
            return true;
        }

        private void SetDataVoucher()
        {
            ucCustomer.FocusCustomer();
            CalculatorTotalAmount(true);

            objQuoteVoucher.QuoteVoucherID = VoucherID;
            objQuoteVoucher.StoreID = ucStore.StoreID;
            objQuoteVoucher.QuoteDate = Convert.ToDateTime(dateInputDate.EditValue);
            objQuoteVoucher.CustomerID = ucCustomer.CustomerID;
            if (ucCustomer.objCustomer != null)
                objQuoteVoucher.CustomerTaxID = ucCustomer.objCustomer.CustomerTaxID;
            objQuoteVoucher.CustomerName = !string.IsNullOrWhiteSpace(ucCustomer.textCustomerName.Text) ? ucCustomer.textCustomerName.Text.Trim() : ucCustomer.CustomerName;
            objQuoteVoucher.CustomerPhone = textCustomerPhone.Text.Trim();
            objQuoteVoucher.CustomerAddress = textCustomerAddress.Text.Trim();
            objQuoteVoucher.Description = textDescription.Text.Trim();
            objQuoteVoucher.QuoteVoucherDetailList = lstQuoteVoucherDetail;

            objQuoteVoucher.DiscountPercent = Convert.ToDecimal(vndDiscountPercent.EditValue);
            objQuoteVoucher.VAT = ucVATType.VAT;
            objQuoteVoucher.VATTypeID = ucVATType.VatTypeID;
            objQuoteVoucher.Discount = Convert.ToDecimal(vndDiscount.EditValue);
            objQuoteVoucher.Surcharge = Convert.ToDecimal(vndSurcharge.EditValue);

            objQuoteVoucher.Amount = Convert.ToDecimal(vndAmount.EditValue);
            objQuoteVoucher.VATAmount = Convert.ToDecimal(vndVATAmount.EditValue);
            objQuoteVoucher.DiscountAmount = Convert.ToDecimal(vndDiscountAmount.EditValue);
            objQuoteVoucher.TotalAmount = Convert.ToDecimal(vndTotalAmount.EditValue);
            objQuoteVoucher.Paid = Convert.ToDecimal(vndPaid.EditValue);
        }

        private void frmQuoteVoucher_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                productStoreSearchControl1.Focus();
                productStoreSearchControl1.FocusSearchProduct();
            }
            else if (e.KeyCode == Keys.F3)
            {
                productStoreSearchControl1.ChangeFilterMode();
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
                buttonPrint_Click(null, null);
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
                BO.SM.QuoteVoucherDetail objDetail = (BO.SM.QuoteVoucherDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
                objDetail.ProductUnitID = Convert.ToInt32(rows[0]["PRODUCTUNITID"]);
                objDetail.ProductStoreID = currentEditor.EditValue.ToString();
                objDetail.ProductName = rows[0]["PRODUCTNAME"].ToString();
                objDetail.ProductCode = rows[0]["PRODUCTCODE"].ToString();
                objDetail.QuantityUnitName = rows[0]["QUANTITYUNITNAME"].ToString();
                objDetail.Quantity = 1;
                objDetail.SalePrice = Convert.ToDecimal(rows[0]["SALEPRICE"]);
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

            if (lstQuoteVoucherDetail == null)
                lstQuoteVoucherDetail = new List<BO.SM.QuoteVoucherDetail>();

            QuoteVoucherDetail objDetail = new QuoteVoucherDetail();
            objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
            objDetail.CreatedDate = DateTime.Now;
            objDetail.ProductStoreID = string.Empty;
            objDetail.ProductUnitID = 0;
            objDetail.ProductCode = string.Empty;
            objDetail.ProductName = string.Empty;
            objDetail.QuantityUnitName = string.Empty;
            objDetail.Quantity = 1;
            objDetail.SalePrice = 0;
            objDetail.VAT = 0;
            objDetail.VATTypeID = -1;
            objDetail.DiscountPercent = 0;
            objDetail.Ratio = 1;
            //objDetail.TotalAmount = 0;
            objDetail.OrderIndex = lstQuoteVoucherDetail.Where(x => !x.IsDeleted).Count() + 1;

            lstQuoteVoucherDetail.Add(objDetail);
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
            QuoteVoucherDetail objQuoteVoucherDetail = (BO.SM.QuoteVoucherDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
            if (objQuoteVoucherDetail == null)
                return;
            string strProductName = objQuoteVoucherDetail.ProductName;
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy sản phẩm [" + strProductName.Trim() + "]?", 2) == DialogResult.Yes)
            {
                foreach (var item in lstQuoteVoucherDetail.Where(r => r.IsDeleted == false))
                {
                    if (item.OrderIndex > objQuoteVoucherDetail.OrderIndex)
                        item.OrderIndex -= 1;
                }
                if (!string.IsNullOrEmpty(objQuoteVoucherDetail.QuoteVoucherDetailID))
                    objQuoteVoucherDetail.IsDeleted = true;
                else
                    lstQuoteVoucherDetail.Remove(objQuoteVoucherDetail);
                RefreshGrid();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!btnDelete.Enabled)
                return;
            //if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy phiếu?", 1) == DialogResult.No)
            //{
            //    return;
            //}

            //objQuoteVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;
            //objResultMessage = new ClinicManagement.DA.SM.DA_QuoteVoucher().Delete(objQuoteVoucher);
            //if (objResultMessage.IsError)
            //{
            //    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
            //    return;
            //}
            //bolIsReloadPage = true;
            //Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy phiếu đặt hàng thành công!");
            //this.DialogResult = DialogResult.OK;

            SYSFORM.frmInputString frm = new SYSFORM.frmInputString();
            frm.IsAllowEmpty = false;
            frm.Text = "Lý do hủy phiếu";
            frm.ShowDialog();
            if (!string.IsNullOrEmpty(frm.ContentString))
            {
                objQuoteVoucher.ReasonDeleted = frm.ContentString;
                objQuoteVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.SM.DA_QuoteVoucher().Delete(objQuoteVoucher);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                bolIsReloadPage = true;
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy phiếu đặt hàng thành công!");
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
            if (e.Button.Properties.Caption == "")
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
            else if (e.Button.Properties.Caption == "Xóa")
            {
                if (grvMain.FocusedRowHandle < 0)
                {
                    MessageBoxObject.MessagesWarning(this, "Vui lòng chọn sản phẩm để hủy!");
                    return;
                }
                QuoteVoucherDetail objDetail = (BO.SM.QuoteVoucherDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
                if (objDetail == null)
                    return;
                string strProductName = objDetail.ProductName;
                if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy sản phẩm [" + strProductName.Trim() + "]?", 2) == DialogResult.Yes)
                {
                    foreach (var item in lstQuoteVoucherDetail.Where(r => r.IsDeleted == false))
                    {
                        if (item.OrderIndex > objDetail.OrderIndex)
                            item.OrderIndex -= 1;
                    }
                    if (!string.IsNullOrEmpty(objDetail.QuoteVoucherDetailID))
                        objDetail.IsDeleted = true;
                    else
                        lstQuoteVoucherDetail.Remove(objDetail);
                    RefreshGrid();
                }
            }
            else if (e.Button.Properties.Caption == "Xóa tất cả")
            {
                if (lstQuoteVoucherDetail != null && lstQuoteVoucherDetail.Count > 0 &&
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn xóa tất cả sản phẩm đã chọn?", 2) == DialogResult.Yes)
                {
                    foreach (var item in lstQuoteVoucherDetail.Where(x => !string.IsNullOrEmpty(x.QuoteVoucherDetailID)))
                    {
                        item.IsDeleted = true;
                    }
                    lstQuoteVoucherDetail.RemoveAll(x => string.IsNullOrEmpty(x.QuoteVoucherDetailID));

                    RefreshGrid();
                }
            }
        }
        #endregion

        #region CALCULATOR TOTALAMOUNT
        private void CalculatorTotalAmount(bool bolCalDetail)
        {
            try
            {
                grvMain.PostEditor();        // Kết thúc edit cell hiện tại
                grvMain.UpdateCurrentRow();  // Commit dữ liệu dòng vào datasource
                if (lstQuoteVoucherDetail != null)
                {
                    decimal amount = 0;
                    decimal taxamount = 0;
                    if (bolCalDetail)
                    {
                        foreach (var item in lstQuoteVoucherDetail)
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
            if (e.Column.Name == "colQuantity" || e.Column.Name == "colSalePrice" || e.Column.Name == "colInputPrice" || e.Column.Name == "colDiscountPercent" || e.Column.Name == "colVAT")
            {
                BO.SM.QuoteVoucherDetail objDetail = (BO.SM.QuoteVoucherDetail)grvMain.GetRow(e.RowHandle);
                if (objDetail != null)
                {
                    if (e.Column.Name == "colQuantity")
                    {
                        objDetail.SalePrice = Globals.GetSalePrice(
                            objDetail.ProductUnitID,
                            ucCustomer.CustomerID,
                            objDetail.Quantity,
                            0,
                            dateInputDate.EditValue != null ? Convert.ToDateTime(dateInputDate.EditValue) : DateTime.Now,
                            objDetail.SalePrice
                        );
                    }
                    CalculatorTotalAmount(true);
                }
            }


        }

        private void grvMain_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.Name == "colProductID")
            {
                BO.SM.QuoteVoucherDetail objDetail = (BO.SM.QuoteVoucherDetail)grvMain.GetRow(e.RowHandle);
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
            BO.SM.QuoteVoucherDetail objDetail = (BO.SM.QuoteVoucherDetail)grvMain.GetFocusedRow();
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
            objResultMessage = new ClinicManagement.DA.SM.DA_QuoteVoucher().LoadInfo(ref objQuoteVoucher, strVoucherID);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }

            if (objQuoteVoucher != null)
            {
                timer1.Enabled = false;
                bolIsUpdated = true;
                textVoucherID.Text = VoucherID = objQuoteVoucher.QuoteVoucherID;
                ucStore.StoreID = objQuoteVoucher.StoreID;
                ucCustomer.CustomerID = objQuoteVoucher.CustomerID;
                ucCustomer.CustomerName = objQuoteVoucher.CustomerName;
                textCustomerPhone.Text = objQuoteVoucher.CustomerPhone;
                textCustomerAddress.Text = objQuoteVoucher.CustomerAddress;
                dateInputDate.EditValue = objQuoteVoucher.QuoteDate;

                textDescription.Text = objQuoteVoucher.Description;
                lstQuoteVoucherDetail = objQuoteVoucher.QuoteVoucherDetailList;
                if (objQuoteVoucher.IsDeleted)
                {
                    labelResonDeleted.Text = string.Format("- Hủy lúc: {0}\n- Lý do: {1}",
                        objQuoteVoucher.DeletedDate.Value.ToString("dd/MM/yyyy HH:mm"),
                        objQuoteVoucher.ReasonDeleted);
                    labelResonDeleted.Visible = objQuoteVoucher.IsDeleted;
                }
                if (!lstQuoteVoucherDetail.Any(r => r.OrderIndex != 0))
                {
                    int i_index = 1;
                    foreach (var item in lstQuoteVoucherDetail)
                    {
                        item.OrderIndex = i_index;
                        i_index += 1;
                    }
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

                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = !objQuoteVoucher.IsDeleted & bolIsAllowEdit;
                btnDelete.Enabled = !objQuoteVoucher.IsDeleted & bolIsAllowDeleted;
                grvMain.OptionsBehavior.Editable = !objQuoteVoucher.IsDeleted;

                ucStore.Enabled = false;
                if (IsShowFormDialog)
                {
                    textVoucherID.ReadOnly = true;
                    //this.splitContainerControl1.SplitterPosition = 2;
                    //productStoreSearchControl1.Enabled = false;
                }
            }

            textVoucherID.Focus();

            return true;
        }

        private bool CopyQuotation()
        {
            if (objQuoteVoucherCopy != null)
            {
                bolIsUpdated = false;
                ucStore.StoreID = objQuoteVoucherCopy.StoreID;
                ucCustomer.CustomerID = objQuoteVoucherCopy.CustomerID;
                ucCustomer.CustomerName = objQuoteVoucherCopy.CustomerName;
                textCustomerPhone.Text = objQuoteVoucherCopy.CustomerPhone;
                textCustomerAddress.Text = objQuoteVoucherCopy.CustomerAddress;
                dateInputDate.EditValue = objQuoteVoucherCopy.QuoteDate;

                textDescription.Text = objQuoteVoucherCopy.Description;
                lstQuoteVoucherDetail = objQuoteVoucherCopy.QuoteVoucherDetailList;
                if (!lstQuoteVoucherDetail.Any(r => r.OrderIndex != 0))
                {
                    int i_index = 1;
                    foreach (var item in lstQuoteVoucherDetail)
                    {
                        item.OrderIndex = i_index;
                        i_index += 1;
                    }
                }

                RefreshGrid();
                ucVATType.VatTypeID = objQuoteVoucherCopy.VATTypeID;
                vndDiscountPercent.EditValue = objQuoteVoucherCopy.DiscountPercent;
                vndDiscount.EditValue = objQuoteVoucherCopy.Discount;
                vndSurcharge.EditValue = objQuoteVoucherCopy.Surcharge;


                vndAmount.EditValue = objQuoteVoucherCopy.Amount;
                vndDiscountAmount.EditValue = objQuoteVoucherCopy.DiscountAmount;
                vndVATAmount.EditValue = objQuoteVoucherCopy.VATAmount;
                vndTotalAmount.EditValue = objQuoteVoucherCopy.TotalAmount;
                vndPaid.EditValue = objQuoteVoucherCopy.Paid;
                CalculatorTotalAmount(false);

                //btnUpdate.Enabled = btnUpdateAndPrint.Enabled = !objQuoteVoucherCopy.IsDeleted & bolIsAllowEdit;
                //btnDelete.Enabled = false;
                //grvMain.OptionsBehavior.Editable = !objQuoteVoucherCopy.IsDeleted;

                ucStore.Enabled = false;
                if (IsShowFormDialog)
                {
                    textVoucherID.ReadOnly = true;
                    //this.splitContainerControl1.SplitterPosition = 2;
                    // productStoreSearchControl1.Enabled = false;
                }

                objQuoteVoucherCopy = null;
            }

            textVoucherID.Focus();

            return true;
        }
        #endregion

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (!buttonPrint.Enabled)
                return;

            grvMain.PostEditor();        // Kết thúc edit cell hiện tại
            grvMain.UpdateCurrentRow();  // Commit dữ liệu dòng vào datasource

            if (!ValidData())
            {
                return;
            }

            try
            {
                if (objQuoteVoucher == null)
                    objQuoteVoucher = new QuoteVoucher();
                SetDataVoucher();
                
                if (chkViewPrint.Checked)
                {
                    string reportPath = string.Empty;
                    ClinicManagement.BO.MD.Report objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDQuoteVoucher"]));
                    if (objReport != null)
                    {
                        reportPath = objReport.FileRDLC;
                    }
                    else
                        reportPath = "\\PRINTS\\rptQuoteVoucher_A4.rdlc";

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    dsData.Value = objQuoteVoucher.QuoteVoucherDetailList.Where(r=>r.IsDeleted == false).OrderBy(r => r.OrderIndex).ToList();

                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "BG_" + objQuoteVoucher.QuoteVoucherID + "_" + objQuoteVoucher.QuoteDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objQuoteVoucher);
                    frm.reportDataSource = dsData;
                    frm.strFileRdlc = reportPath;
                    frm.Show();
                }
                else
                {
                    if (objQuoteVoucher == null)
                        return;
                    Globals.PrintVoucher(objQuoteVoucher);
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
                QuoteVoucherDetail objQuoteVoucherDetail = (QuoteVoucherDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
                int old_index = objQuoteVoucherDetail.OrderIndex;
                if (e.Control && e.KeyCode == Keys.Up)
                {
                    if (old_index == 1)
                        return;
                    foreach (var item in lstQuoteVoucherDetail.Where(r=>r.IsDeleted == false))
                    {
                        if (item.OrderIndex == objQuoteVoucherDetail.OrderIndex - 1)
                            item.OrderIndex += 1;

                    }
                    objQuoteVoucherDetail.OrderIndex -= 1;
                    RefreshGrid(true);
                    grvMain.FocusedRowHandle = objQuoteVoucherDetail.OrderIndex;
                    grvMain.SelectRow(grvMain.FocusedRowHandle);
                }
                else if (e.Control && e.KeyCode == Keys.Down)
                {
                    if (old_index == lstQuoteVoucherDetail.Where(r => r.IsDeleted == false).Count())
                        return;
                    foreach (var item in lstQuoteVoucherDetail.Where(r => r.IsDeleted == false))
                    {
                        if (item.OrderIndex == objQuoteVoucherDetail.OrderIndex + 1)
                            item.OrderIndex -= 1;
                    }
                    objQuoteVoucherDetail.OrderIndex += 1;
                    RefreshGrid(true);
                    grvMain.FocusedRowHandle = objQuoteVoucherDetail.OrderIndex - 2;
                    grvMain.SelectRow(grvMain.FocusedRowHandle);
                }
                
            }
        }

        private void textCustomerPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(textCustomerPhone.Text))
            {
                ucCustomer.FindCustomerByKeyword(textCustomerPhone.Text.Trim());
            }
        }

        private void mnuItemDeleteAllDetail_Click(object sender, EventArgs e)
        {
            if (lstQuoteVoucherDetail != null && lstQuoteVoucherDetail.Count > 0 &&
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn xóa tất cả sản phẩm đã chọn?", 2) == DialogResult.Yes)
            {
                foreach (var item in lstQuoteVoucherDetail.Where(x => !string.IsNullOrEmpty(x.QuoteVoucherDetailID)))
                {
                    item.IsDeleted = true;
                }
                lstQuoteVoucherDetail.RemoveAll(x => string.IsNullOrEmpty(x.QuoteVoucherDetailID));

                RefreshGrid();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            dateInputDate.EditValue = DateTime.Now;
        }

        private void splitContainerControl1_SplitterPositionChanged(object sender, EventArgs e)
        {
            Globals.SaveSplitterPosition(splitContainerControl1);
        }

        private void grvMain_ShowingEditor(object sender, System.ComponentModel.CancelEventArgs e)
        {
            GridView view = sender as GridView;

            if (view.FocusedColumn.FieldName == "ProductName")
            {
                int productUnitId = Convert.ToInt32(
                    view.GetFocusedRowCellValue("ProductUnitID")
                );

                if (productUnitId != Globals.Default.objConfigSystems.ProductUnitIDDefault)
                {
                    e.Cancel = true; // ❌ không cho edit
                }
            }
        }
    }
}


