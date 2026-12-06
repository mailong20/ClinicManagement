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
using DevExpress.XtraGrid.Views.Grid;

namespace ClinicManagement.DUI.PM
{
    public partial class frmPurchaseOrder : DevExpress.XtraEditors.XtraForm
    {
        #region VARIABLE
        private ClinicManagement.BO.PM.PurchaseOrder objPurchaseOrder = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbProductUnit = null;
        private DataTable dtbVatType = null;
        private bool bolIsAllowEdit = false; // Quyền chỉnh sửa phiếu
        private bool bolIsAllowDeleted = false; // Quyền hủy phiếu

        List<BO.PM.PurchaseOrderDetail> lstPurchaseOrderDetail = new List<BO.PM.PurchaseOrderDetail>();


        public bool IsShowFormDialog = false;
        public bool IsShowProductSearchControl = true;
        public bool bolIsReloadPage = false;
        public string VoucherID = string.Empty;
        public bool IsReturnForm = false;
        #endregion

        public frmPurchaseOrder(bool _IsShowFormDialog = false)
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

        private void frmPurchaseOrder_Load(object sender, EventArgs e)
        {
            Permission("btnPurchaseOrderReport");
            InitControl();
            if (!string.IsNullOrEmpty(VoucherID))
                LoadVoucehrInfo(VoucherID);
            else
            {
                dateOrderDate.EditValue = DateTime.Now;
                btnDelete.Enabled = false;
                labelResonDeleted.Visible = false;
            }
        }

        #region PRIVATE METHOD
        public void RefreshGrid()
        {
            if (lstPurchaseOrderDetail != null)
            {
                grdMain.DataSource = (from itm in lstPurchaseOrderDetail
                                      where itm.IsDeleted == false
                                      select itm).ToList();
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
            productStoreSearchControl1.PriceMode = 2;
            if (IsReturnForm)
                ucCustomer.IsCustomer = true;
            else
                ucCustomer.IsSupplier = true;
            ucCustomer.ValueChanged += UcCustomer_ValueChanged;
            ucVATType.ValueChanged += UcVATType_ValueChanged;
            ucStore.ValueChanged += UcStore_ValueChanged;
            productStoreSearchControl1.SelectedProduct += ProductStoreSearchControl1_SelectedProduct;
            ucStore.InitControl(false, true);
            ucVATType.IsLoad = true;
            colVAT.Visible = Globals.Default.objConfigSystems.VATType == 0;
            ucVATType.VatTypeID = Globals.Default.objConfigSystems.DefaultVATType;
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

            if (dateOrderDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn ngày đặt hàng!");
                dateOrderDate.Focus();
                return false;
            }

            if (dateEstimatedTimeOfDeli.EditValue != null && Convert.ToDateTime(dateEstimatedTimeOfDeli.EditValue).Date < Convert.ToDateTime(dateOrderDate.EditValue).Date)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Ngày dự kiến giao phải lớn hơn ngày đặt hàng!");
                dateEstimatedTimeOfDeli.Focus();
                return false;
            }

            if (ucCustomer.CustomerID <= 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn khách hàng!");
                ucCustomer.Focus();
                return false;
            }
            if (lstPurchaseOrderDetail == null || lstPurchaseOrderDetail.Where(r => !string.IsNullOrWhiteSpace(r.ProductCode)).Count() == 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn sản phẩm đặt hàng!");
                return false;
            }
            if (lstPurchaseOrderDetail.Where(r => r.Quantity <= 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Số lượng đặt hàng phải lớn hơn 0!");
                return false;
            }
            if (lstPurchaseOrderDetail.Where(r => r.InputPrice < 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Đơn giá hàng hóa không được nhỏ hơn 0!");
                return false;
            }
            if (lstPurchaseOrderDetail.Where(r => r.DiscountPercent < 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Chiết khấu hàng hóa không được nhỏ hơn 0!");
                return false;
            }
            return true;
        }

        private void ClearData()
        {
            textDescription.Text = textVoucherID.Text = string.Empty;
            lstPurchaseOrderDetail.Clear();
            vndDiscount.EditValue = vndSurcharge.EditValue = vndPaid.EditValue = 0;
            vndDiscountPercent.EditValue = 0.00;
            ucVATType.VatTypeID = Globals.Default.objConfigSystems.DefaultVATType;
            RefreshGrid();
            productStoreSearchControl1.ClearSearch();
            dateOrderDate.EditValue = DateTime.Now;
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
            if (lstPurchaseOrderDetail == null)
                lstPurchaseOrderDetail = new List<BO.PM.PurchaseOrderDetail>();
            PurchaseOrderDetail objDetail = null;


            if (bolIsSum && lstPurchaseOrderDetail.Any(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"])))
            {
                objDetail = lstPurchaseOrderDetail.First(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"]));
                objDetail.Quantity += quantity;
            }
            else
            {
                objDetail = new PurchaseOrderDetail();
                objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
                objDetail.CreatedDate = DateTime.Now;
                objDetail.ProductStoreID = Convert.ToString(rowProduct["PRODUCTSTOREID"]);
                objDetail.ProductUnitID = Convert.ToInt32(rowProduct["PRODUCTUNITID"]);
                objDetail.ProductCode = Convert.ToString(rowProduct["PRODUCTCODE"]);
                objDetail.ProductName = Convert.ToString(rowProduct["PRODUCTNAME"]);
                objDetail.QuantityUnitName = Convert.ToString(rowProduct["QUANTITYUNITNAME"]);
                objDetail.Quantity = quantity;
                objDetail.InputPrice = Globals.GetSalePrice(
                            objDetail.ProductUnitID,
                            ucCustomer.CustomerID,
                            objDetail.Quantity,
                            2,
                            dateOrderDate.EditValue != null ? Convert.ToDateTime(dateOrderDate.EditValue) : DateTime.Now,
                            Convert.ToDecimal(rowProduct["INPUTPRICE"])
                        );
                //objDetail.InputPrice = Convert.ToDecimal(rowProduct["INPUTPRICE"]);
                objDetail.VAT = Convert.ToDecimal(rowProduct["VAT"]);
                objDetail.VATTypeID = Convert.ToInt32(rowProduct["VATTYPEID"]);
                objDetail.DiscountPercent = 0;
                objDetail.Ratio = Convert.ToDecimal(rowProduct["RATIO"]);
                //objDetail.TotalAmount = Math.Round(objDetail.InputPrice * objDetail.Quantity * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);

                lstPurchaseOrderDetail.Add(objDetail);
                grvMain.FocusedRowHandle = grvMain.RowCount - 1;
            }

        }

        private BO.ACC.Voucher CreatedVoucher(BO.PM.PurchaseOrder PurchaseOrder)
        {
            DataRow[] row = Globals.VoucherTypeCache.Select("VOUCHERTYPEID = 1");
            int intIsSpend = 1;
            if (row.Length > 0)
                intIsSpend = Convert.ToInt32(row[0]["ISSPEND"]);

            BO.ACC.Voucher objVoucher = new BO.ACC.Voucher();

            objVoucher.VoucherID = textVoucherID.Text;
            objVoucher.IsSpend = intIsSpend;
            objVoucher.VoucherTypeID = Convert.ToInt32(row[0]["VOUCHERTYPEID"]);
            objVoucher.StoreID = ucStore.StoreID;
            objVoucher.VoucherDate = PurchaseOrder.OrderDate.AddSeconds(1);
            objVoucher.Payer = PurchaseOrder.CustomerName;
            objVoucher.PayerChar = Globals.BoDauTiengViet(PurchaseOrder.CustomerName);
            objVoucher.Address = PurchaseOrder.CustomerAddress;
            objVoucher.Amount = (Convert.ToDecimal(vndPaid.EditValue) > Convert.ToDecimal(vndTotalAmount.EditValue) ? Convert.ToDecimal(vndTotalAmount.EditValue) : Convert.ToDecimal(vndPaid.EditValue));
            objVoucher.CustomerID = PurchaseOrder.CustomerID;
            objVoucher.PayFor = "Chi tiền đặt hàng";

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
            if (lstPurchaseOrderDetail != null && lstPurchaseOrderDetail.Count > 0 && ucStore.StoreID != ucStore.OldStoreID)
            {
                if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn thay đổi kho đặt hàng? Chi tiết sản phẩm sẽ bị xóa.", 2) == DialogResult.No)
                {
                    ucStore.StoreID = ucStore.OldStoreID;
                    return;
                }
                else
                {
                    lstPurchaseOrderDetail.Clear();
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

        #endregion

        #region PRIVATE CONTROL EVENT
        private void btnUpdateAndPrint_Click(object sender, EventArgs e)
        {
            if (!btnUpdateAndPrint.Enabled)
                return;

            btnUpdateAndPrint.Enabled = false;

            if (UpdateVoucher())
            {
                Globals.PrintVoucher(objPurchaseOrder);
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
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu đơn đặt hàng thành công!");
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
                && Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn lưu đơn đặt hàng?", 1) == DialogResult.No)
            {
                return false;
            }
            if (!bolIsUpdated)
                objPurchaseOrder = new BO.PM.PurchaseOrder();

            SetDataVoucher();

            if (bolIsUpdated)
            {
                objPurchaseOrder.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.PM.DA_PurchaseOrder().Update(objPurchaseOrder);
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
                    objPurchaseOrder.ACCVoucher = CreatedVoucher(objPurchaseOrder);
                }
                objPurchaseOrder.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.PM.DA_PurchaseOrder().Insert(objPurchaseOrder);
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
            objPurchaseOrder.PurchaseOrderID = VoucherID;
            objPurchaseOrder.StoreID = ucStore.StoreID;
            if (dateEstimatedTimeOfDeli.EditValue != null)
                objPurchaseOrder.EstimatedTimeOfDeli = Convert.ToDateTime(dateEstimatedTimeOfDeli.EditValue);
            else
                objPurchaseOrder.EstimatedTimeOfDeli = null;
            objPurchaseOrder.OrderDate = Convert.ToDateTime(dateOrderDate.EditValue);
            objPurchaseOrder.VoucherNo = textOutputVoucher.Text.Trim().ToUpper();
            objPurchaseOrder.CustomerID = ucCustomer.CustomerID;
            objPurchaseOrder.CustomerName = ucCustomer.CustomerName;
            objPurchaseOrder.CustomerPhone = textCustomerPhone.Text.Trim();
            objPurchaseOrder.CustomerAddress = textCustomerAddress.Text.Trim();

            objPurchaseOrder.Description = textDescription.Text.Trim();
            objPurchaseOrder.PurchaseOrderDetailList = lstPurchaseOrderDetail;

            objPurchaseOrder.DiscountPercent = Convert.ToDecimal(vndDiscountPercent.EditValue);
            objPurchaseOrder.VAT = ucVATType.VAT;
            objPurchaseOrder.VATTypeID = ucVATType.VatTypeID;
            objPurchaseOrder.Discount = Convert.ToDecimal(vndDiscount.EditValue);
            objPurchaseOrder.Surcharge = Convert.ToDecimal(vndSurcharge.EditValue);

            objPurchaseOrder.Amount = Convert.ToDecimal(vndAmount.EditValue);
            objPurchaseOrder.VATAmount = Convert.ToDecimal(vndVATAmount.EditValue);
            objPurchaseOrder.DiscountAmount = Convert.ToDecimal(vndDiscountAmount.EditValue);
            objPurchaseOrder.TotalAmount = Convert.ToDecimal(vndTotalAmount.EditValue);
            objPurchaseOrder.Paid = Convert.ToDecimal(vndPaid.EditValue);
        }

        private void frmPurchaseOrder_KeyDown(object sender, KeyEventArgs e)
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
            else if (e.KeyCode == Keys.F8)
            {
                vndPaid.Focus();
                vndPaid.SelectAll();
            }
        }

        private void SearchProductUnit_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit currentEditor = (sender as SearchLookUpEdit);
            DataRow[] rows = dtbProductUnit.Select("PRODUCTSTOREID = '" + currentEditor.EditValue.ToString() + "'");
            if (rows.Length > 0)
            {
                BO.PM.PurchaseOrderDetail objDetail = (BO.PM.PurchaseOrderDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
                objDetail.ProductUnitID = Convert.ToInt32(rows[0]["PRODUCTUNITID"]);
                objDetail.ProductStoreID = currentEditor.EditValue.ToString();
                objDetail.ProductName = rows[0]["PRODUCTNAME"].ToString();
                objDetail.ProductCode = rows[0]["PRODUCTCODE"].ToString();
                objDetail.QuantityUnitName = rows[0]["QUANTITYUNITNAME"].ToString();
                objDetail.Quantity = 1;
                objDetail.InputPrice = Convert.ToDecimal(rows[0]["INPUTPRICE"]);
                objDetail.DiscountPercent = 0;
                objDetail.VAT = Convert.ToDecimal(rows[0]["VAT"]);
                objDetail.VATTypeID = Convert.ToInt32(rows[0]["VATTYPEID"]);
                objDetail.Ratio = Convert.ToDecimal(rows[0]["RATIO"]);
                //objDetail.TotalAmount = Math.Round(objDetail.Quantity * objDetail.InputPrice * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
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

            if (lstPurchaseOrderDetail == null)
                lstPurchaseOrderDetail = new List<BO.PM.PurchaseOrderDetail>();

            PurchaseOrderDetail objDetail = new PurchaseOrderDetail();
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
            //objDetail.TotalAmount = 0;

            lstPurchaseOrderDetail.Add(objDetail);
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
            PurchaseOrderDetail objPurchaseOrderDetail = (BO.PM.PurchaseOrderDetail)grvMain.GetRow(grvMain.FocusedRowHandle);
            if (objPurchaseOrderDetail == null)
                return;
            string strProductName = objPurchaseOrderDetail.ProductName;
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy sản phẩm [" + strProductName.Trim() + "]?", 2) == DialogResult.Yes)
            {
                if (!string.IsNullOrEmpty(objPurchaseOrderDetail.PurchaseOrderDetailID))
                    objPurchaseOrderDetail.IsDeleted = true;
                else
                    lstPurchaseOrderDetail.Remove(objPurchaseOrderDetail);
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

            //objPurchaseOrder.DeletedUser = Globals.Default.objLoginUser.UserID;
            //objResultMessage = new ClinicManagement.DA.PM.DA_PurchaseOrder().Delete(objPurchaseOrder);
            //if (objResultMessage.IsError)
            //{
            //    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
            //    return;
            //}
            //bolIsReloadPage = true;
            //Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy đơn đặt hàng thành công!");
            //this.DialogResult = DialogResult.OK;

            SYSFORM.frmInputString frm = new SYSFORM.frmInputString();
            frm.IsAllowEmpty = false;
            frm.Text = "Lý do hủy phiếu";
            frm.ShowDialog();
            if (!string.IsNullOrEmpty(frm.ContentString))
            {
                objPurchaseOrder.ReasonDeleted = frm.ContentString;
                objPurchaseOrder.DeletedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.PM.DA_PurchaseOrder().Delete(objPurchaseOrder);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                bolIsReloadPage = true;
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy đơn đặt hàng thành công!");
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
                grvMain.PostEditor();        // Kết thúc edit cell hiện tại
                grvMain.UpdateCurrentRow();  // Commit dữ liệu dòng vào datasource

                if (lstPurchaseOrderDetail != null)
                {
                    decimal amount = 0;
                    decimal taxamount = 0;
                    decimal dispercentAmount = 0;
                    if (bolCalDetail)
                    {
                        foreach (var item in lstPurchaseOrderDetail)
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
                        taxamount = Convert.ToDecimal(vndVATAmount.EditValue);
                    }

                    vndAmount.EditValue = amount;

                    // CHIET KHAU %
                    decimal dispercent = Convert.ToDecimal(vndDiscountPercent.EditValue);
                    dispercentAmount = Math.Round(amount * dispercent / 100, 4, MidpointRounding.AwayFromZero);
                    vndDiscountAmount.EditValue = dispercentAmount;

                    // THUE GTGT
                    int vat = ucVATType.VAT;
                    if (taxamount == 0)
                        taxamount = Math.Round((amount - dispercentAmount) * vat / 100, 4, MidpointRounding.AwayFromZero);
                    vndVATAmount.EditValue = taxamount;

                    // GIẢM TIỀN
                    decimal discount = Convert.ToDecimal(vndDiscount.EditValue);
                    // PHU THU
                    decimal surcharge = Convert.ToDecimal(vndSurcharge.EditValue);

                    // TONG TIEN
                    decimal totalAmount = 0;
                    totalAmount = Math.Round(amount + taxamount + surcharge - dispercentAmount - discount, 4, MidpointRounding.AwayFromZero);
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
                BO.PM.PurchaseOrderDetail objDetail = (BO.PM.PurchaseOrderDetail)grvMain.GetRow(e.RowHandle);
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
                BO.PM.PurchaseOrderDetail objDetail = (BO.PM.PurchaseOrderDetail)grvMain.GetRow(e.RowHandle);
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
            BO.PM.PurchaseOrderDetail objDetail = (BO.PM.PurchaseOrderDetail)grvMain.GetFocusedRow();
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
            objResultMessage = new ClinicManagement.DA.PM.DA_PurchaseOrder().LoadInfo(ref objPurchaseOrder, strVoucherID);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return false;
            }

            if (objPurchaseOrder != null)
            {
                bolIsUpdated = true;
                textVoucherID.Text = VoucherID = objPurchaseOrder.PurchaseOrderID;
                ucStore.StoreID = objPurchaseOrder.StoreID;

                
                textOutputVoucher.Text = objPurchaseOrder.VoucherNo;
                ucCustomer.CustomerID = objPurchaseOrder.CustomerID;
                ucCustomer.CustomerName = objPurchaseOrder.CustomerName;
                textCustomerPhone.Text = objPurchaseOrder.CustomerPhone;
                textCustomerAddress.Text = objPurchaseOrder.CustomerAddress;
                dateOrderDate.EditValue = objPurchaseOrder.OrderDate;
                if (objPurchaseOrder.EstimatedTimeOfDeli != null)
                    dateEstimatedTimeOfDeli.EditValue = objPurchaseOrder.EstimatedTimeOfDeli.Value;
                textDescription.Text = objPurchaseOrder.Description;
                lstPurchaseOrderDetail = objPurchaseOrder.PurchaseOrderDetailList;
                if (objPurchaseOrder.IsDeleted)
                {
                    labelResonDeleted.Text = string.Format("- Hủy lúc: {0}\n- Lý do: {1}",
                        objPurchaseOrder.DeletedDate.Value.ToString("dd/MM/yyyy HH:mm"),
                        objPurchaseOrder.ReasonDeleted);
                    labelResonDeleted.Visible = objPurchaseOrder.IsDeleted;
                }
                RefreshGrid();
                ucVATType.VatTypeID = objPurchaseOrder.VATTypeID;
                vndDiscountPercent.EditValue = objPurchaseOrder.DiscountPercent;
                vndDiscount.EditValue = objPurchaseOrder.Discount;
                vndSurcharge.EditValue = objPurchaseOrder.Surcharge;


                vndAmount.EditValue = objPurchaseOrder.Amount;
                vndDiscountAmount.EditValue = objPurchaseOrder.DiscountAmount;
                vndVATAmount.EditValue = objPurchaseOrder.VATAmount;
                vndTotalAmount.EditValue = objPurchaseOrder.TotalAmount;
                vndPaid.EditValue = objPurchaseOrder.Paid;
                CalculatorTotalAmount(false);

                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = !objPurchaseOrder.IsDeleted & bolIsAllowEdit;
                btnDelete.Enabled = !objPurchaseOrder.IsDeleted & bolIsAllowDeleted;
                grvMain.OptionsBehavior.Editable = !objPurchaseOrder.IsDeleted;

                ucStore.Enabled = false;
                //if (IsShowFormDialog)
                //{
                //    textVoucherID.ReadOnly = true;
                //    this.splitContainerControl1.SplitterPosition = 2;
                //    productStoreSearchControl1.Enabled = false;
                //}
            }

            textVoucherID.Focus();

            return true;
        }
        #endregion


        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (!buttonPrint.Enabled)
                return;
            buttonPrint.Enabled = false;
            try
            {
                grvMain.PostEditor();        // Kết thúc edit cell hiện tại
                grvMain.UpdateCurrentRow();
                
                if (objPurchaseOrder == null)
                    objPurchaseOrder = new PurchaseOrder();

                SetDataVoucher();

                if (chkViewPrint.Checked)
                {
                    string reportPath = string.Empty;

                    ClinicManagement.BO.MD.Report objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDPurchaseOrder"]));
                    if (objReport != null)
                    {
                        reportPath = objReport.FileRDLC;
                    }
                    else
                        reportPath = "\\PRINTS\\rptPurchaseOrder_A4.rdlc";

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    dsData.Value = objPurchaseOrder.PurchaseOrderDetailList.Where(r => r.IsDeleted == false).ToList();


                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "DH_" + objPurchaseOrder.PurchaseOrderID + "_" + objPurchaseOrder.OrderDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objPurchaseOrder);
                    frm.reportDataSource = dsData;
                    frm.strFileRdlc = reportPath;
                    //frm.TopLevel = true;
                    frm.Show();

                }
                else
                {
                    Globals.PrintVoucher(objPurchaseOrder);
                }
            }
            catch (Exception ex)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, ex.Message);
            }
            finally
            {
                buttonPrint.Enabled = true;
            }
        }

        private void textCustomerPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(textCustomerPhone.Text))
            {
                ucCustomer.FindCustomerByKeyword(textCustomerPhone.Text.Trim());
            }
        }

        private void splitContainerControl1_SplitterPositionChanged(object sender, EventArgs e)
        {
            Globals.SaveSplitterPosition(splitContainerControl1);
        }

        private void grvMain_ShowingEditor(object sender, CancelEventArgs e)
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


