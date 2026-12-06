using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ClinicManagement.BO.PM;
using Library.AppCore.LoadControls;
using DevExpress.XtraGrid.Columns;
using Microsoft.Reporting.WinForms;
using System.Drawing;
using ClinicManagement.DA;
using ClinicManagement.DA.MD;
using DevExpress.XtraGrid.Views.Grid;

namespace ClinicManagement.DUI.PM
{
    public partial class frmOutputVoucher : DevExpress.XtraEditors.XtraForm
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

        List<BO.PM.OutputVoucherDetail> lstOutputVoucherDetail = new List<BO.PM.OutputVoucherDetail>();

        private bool IsShowFormDialog = false;
        public bool IsShowProductSearchControl = true;
        public bool bolIsReloadPage = false;
        public string VoucherID = string.Empty;
        public BO.SM.QuoteVoucher quoteVoucher = null;
        #endregion

        public frmOutputVoucher(bool _IsShowFormDialog = false)
        {
            InitializeComponent();
            IsShowFormDialog = _IsShowFormDialog;
            if (!Convert.ToBoolean(ClinicManagement.DUI.Properties.Settings.Default["WindowsState"]))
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

            colSalePrice.Visible = colTotalAmount.Visible = grpFooter.Visible = Globals.bolViewSalePrice;
            // colDiscountPercent.Visible = colVAT.Visible = 
        }

        private void frmOutputVoucher_Load(object sender, EventArgs e)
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
            splitContainerControl1.SplitterPosition = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ProductSplit"]);
            grvMain.OptionsBehavior.AutoSelectAllInEditor = true;
            grvMain.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseUp;
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grvMain);
            timer1.Enabled = true;
            ucCustomer.IsCustomer = true;

            ucCustomer.ValueChanged += UcCustomer_ValueChanged;
            ucVATType.ValueChanged += UcVATType_ValueChanged;
            ucStore.ValueChanged += UcStore_ValueChanged;
            ucStoreChanged.ValueChanged += UcStoreChanged_ValueChanged;
            ucOutputType.ValueChanged += ucOutputType_ValueChanged;
            productStoreSearchControl1.SelectedProduct += ProductStoreSearchControl1_SelectedProduct;
            ucOutputType.InitControl(false);
            ucOutputType.OutputTypeID = 1;
            ucStore.InitControl(false, true);
            ucStoreChanged.InitControl(false, false);
            outputStatusControl1.InitControl(false);
            ucVATType.IsLoad = true;
            colVAT.Visible = Globals.Default.objConfigSystems.VATType == 0;
            ucVATType.VatTypeID = Globals.Default.objConfigSystems.DefaultVATType;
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
                productStoreSearchControl1.PriceMode = 2;
            }

            if (IsReturnForm)
                productStoreSearchControl1.PriceMode = 2;
            else
                productStoreSearchControl1.PriceMode = 1;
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

        private bool ValidData(bool isCheckStock = true)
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
                if (ucStoreChanged.StoreID < 1)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn Kho/Chi nhánh được chuyển đến!");
                    return false;
                }
                if (ucStoreChanged.StoreID == ucStore.StoreID)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Kho được chuyển đến không được trùng với kho xuất!");
                    ucStoreChanged.Focus();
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

            if (lstOutputVoucherDetail == null || lstOutputVoucherDetail.Where(r => !r.IsDeleted && !string.IsNullOrWhiteSpace(r.ProductCode)).Count() == 0)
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

            if (isCheckStock)
            {
                // kiem tra tồn kho
                var result = lstOutputVoucherDetail
                    .Where(x => x.IsDeleted == false)
                    .Select(x => new
                    {
                        ProductStoreID = x.ProductStoreID,
                        Quantity = x.Quantity,
                        OldQuantity = x.OldQuantity
                    })
                    .ToList();
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(result);
                DataTable checkProduct = null;
                new DA_SystemCore().CheckProductStock(ref checkProduct, bolIsUpdated, json);
                if (checkProduct != null && checkProduct.Rows.Count > 0)
                {
                    SYSFORM.frmConfirmStock frm = new SYSFORM.frmConfirmStock();
                    frm.dtbData = checkProduct;
                    if (frm.ShowDialog() != DialogResult.OK)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private void ClearData()
        {
            textDescription.Text = textVoucherID.Text = string.Empty;
            lstOutputVoucherDetail.Clear();
            vndDiscount.EditValue = vndSurcharge.EditValue = vndPaid.EditValue = vndCostTransfer.EditValue = 0;
            vndDiscountPercent.EditValue = 0.00;
            ucVATType.VatTypeID = Globals.Default.objConfigSystems.DefaultVATType;
            RefreshGrid();
            productStoreSearchControl1.ClearSearch();
            dateInputDate.EditValue = DateTime.Now;
            if (bolIsUpdated)
                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = bolIsAllowEdit;
            else
                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = true;
            if (!IsSalesForm && !IsReturnForm)
                ucOutputType.Enabled = true;

            ucCustomer.Focus();
            ucCustomer.FocusCustomer();
            UcCustomer_ValueChanged(null, null);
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

            DateTime orderDate = dateInputDate.EditValue is DateTime dt
                    ? dt
                    : DateTime.Now;

            int outputType = 0;
            if (ucOutputType.OutputType == 1)
                outputType = 0; // Xuất bán hàng
            else if (ucOutputType.OutputType == 3)
                outputType = 1; // Xuất trả
            else if (ucOutputType.OutputType > 3)
                outputType = 2; // Nhập trả

            if (Convert.ToInt32(rowProduct["PRODUCTUNITID"]) != Globals.Default.objConfigSystems.ProductUnitIDDefault 
                && bolIsSum 
                && lstOutputVoucherDetail.Any(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) 
                && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"]))
                )
            {
                objDetail = lstOutputVoucherDetail.First(r => r.ProductStoreID == Convert.ToString(rowProduct["PRODUCTSTOREID"]) && r.ProductUnitID == Convert.ToInt32(rowProduct["PRODUCTUNITID"]));
                objDetail.Quantity += quantity;
                objDetail.SalePrice = Globals.GetSalePrice(
                    objDetail.ProductUnitID,
                    ucCustomer.CustomerID,
                    objDetail.Quantity,
                    outputType,
                    orderDate,
                    Convert.ToDecimal(rowProduct["SALEPRICE"])
                );
            }
            else
            {
                objDetail = new OutputVoucherDetail();
                objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
                objDetail.CreatedDate = DateTime.Now;
                objDetail.ProductStoreID = Convert.ToString(rowProduct["PRODUCTSTOREID"]);
                objDetail.ProductUnitID = Convert.ToInt32(rowProduct["PRODUCTUNITID"]);
                objDetail.ProductCode = Convert.ToString(rowProduct["PRODUCTCODE"]);
                objDetail.ProductName = Convert.ToString(rowProduct["PRODUCTNAME"]);
                objDetail.QuantityUnitName = Convert.ToString(rowProduct["QUANTITYUNITNAME"]);
                objDetail.Quantity = quantity;
                objDetail.CostPrice = Convert.ToDecimal(rowProduct["COSTPRICE"]);

                objDetail.SalePrice = Globals.GetSalePrice(
                    objDetail.ProductUnitID,
                    ucCustomer.CustomerID,
                    objDetail.Quantity,
                    outputType,
                    orderDate,
                    Convert.ToDecimal(rowProduct["SALEPRICE"])
                );

                objDetail.VAT = Convert.ToDecimal(rowProduct["VAT"]);
                objDetail.VATTypeID = Convert.ToInt32(rowProduct["VATTYPEID"]);
                objDetail.DiscountPercent = 0;
                objDetail.Ratio = Convert.ToDecimal(rowProduct["RATIO"]);
                //objDetail.TotalAmount = Math.Round(objDetail.SalePrice * objDetail.Quantity * (100 - objDetail.DiscountPercent) / 100, 0, MidpointRounding.AwayFromZero);
                objDetail.OrderIndex = lstOutputVoucherDetail.Where(x => !x.IsDeleted).Count() + 1;
                lstOutputVoucherDetail.Add(objDetail);
                grvMain.FocusedRowHandle = grvMain.RowCount - 1;
            }

        }

        #region CHUYỂN KHO
        
        private BO.PM.InputVoucher CreatedInputVoucher(BO.PM.OutputVoucher outputVoucher)
        {
            if (ucOutputType.OutputType != 4)
                return null;

            DataTable dtbData = null;
            string productUnitID = string.Join(
                "",
                objOutputVoucher.OutputVoucherDetailList.Select(x => $"<{x.ProductUnitID}>")
                );
            object[] objKeyword = new object[] {
                    "@StoreID", ucStoreChanged.StoreID,
                    "@PRODUCTUNITID", productUnitID
                };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "PM_GETPRODUCTTRANSFER", objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                throw new Exception();
            }

            BO.PM.InputVoucher objInputVoucher = new InputVoucher();
            objInputVoucher.CreatedUser = Globals.Default.objLoginUser.UserID;
            objInputVoucher.StoreID = ucStoreChanged.StoreID;
            objInputVoucher.InputTypeID = Convert.ToInt32(Globals.InputTypeCache.Select("ISSTORECHANGE=1")[0]["INPUTTYPEID"]);
            objInputVoucher.InputDate = Convert.ToDateTime(dateInputDate.EditValue).AddSeconds(5);
            
            objInputVoucher.CustomerID = ucStore.StoreID;
            objInputVoucher.CustomerName = ucStore.StoreName;
            objInputVoucher.CustomerPhone = textCustomerPhone.Text.Trim();
            objInputVoucher.CustomerAddress = textCustomerAddress.Text.Trim();
            objInputVoucher.Description = textDescription.Text.Trim();
            objInputVoucher.InputVoucherDetailList = new List<InputVoucherDetail>();

            InputVoucherDetail objDetail = null;
            foreach (var item in outputVoucher.OutputVoucherDetailList)
            {
                objDetail = new InputVoucherDetail();
                objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
                objDetail.CreatedDate = DateTime.Now;
                var rows = dtbData.Select("PRODUCTUNITID=" + item.ProductUnitID);
                if (rows.Length > 0)
                    objDetail.ProductStoreID = Convert.ToString(rows[0]["PRODUCTSTOREID"]);
                objDetail.ProductUnitID = item.ProductUnitID;
                objDetail.ProductCode = item.ProductCode;
                objDetail.ProductName = item.ProductName;
                objDetail.QuantityUnitName = item.QuantityUnitName;
                objDetail.Quantity = item.Quantity;
                objDetail.InputPrice = item.SalePrice;
                objDetail.VAT = item.VAT;
                objDetail.VATTypeID = item.VATTypeID;
                objDetail.DiscountPercent = item.DiscountPercent;
                objDetail.Ratio = item.Ratio;
                objDetail.OrderIndex = objInputVoucher.InputVoucherDetailList.Count() + 1;
                objInputVoucher.InputVoucherDetailList.Add(objDetail);
            }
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
            objInputVoucher.Paid = 0;

            return objInputVoucher;
        }

        private BO.PM.InputVoucher UpdateInputVoucher(BO.PM.OutputVoucher outputVoucher)
        {
            if (ucOutputType.OutputType != 4)
                return null;

            DataTable dtbData = null;
            string productUnitID = string.Join(
                "",
                objOutputVoucher.OutputVoucherDetailList.Where(x=>x.IsDeleted==false).Select(x => $"<{x.ProductUnitID}>")
                );
            object[] objKeyword = new object[] {
                    "@StoreID", ucStoreChanged.StoreID,
                    "@PRODUCTUNITID", productUnitID
                };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "PM_GETPRODUCTTRANSFER", objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                throw new Exception();
            }

            // Load phiếu nhập
            BO.PM.InputVoucher objInputVoucher = null;
            objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucher().LoadInfo(ref objInputVoucher, null, objOutputVoucher.OutputVoucherID);
            if (objResultMessage.IsError || objInputVoucher == null)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                throw new Exception();
            }

            //objInputVoucher.StoreID = ucStoreChanged.StoreID;
            objInputVoucher.UpdatedUser = Globals.Default.objLoginUser.UserID;
            objInputVoucher.InputTypeID = Convert.ToInt32(Globals.InputTypeCache.Select("ISSTORECHANGE=1")[0]["INPUTTYPEID"]);
            objInputVoucher.InputDate = Convert.ToDateTime(dateInputDate.EditValue).AddSeconds(5);
            //objInputVoucher.CustomerID = ucStore.StoreID;
            objInputVoucher.CustomerName = ucStore.StoreName;
            objInputVoucher.CustomerPhone = textCustomerPhone.Text.Trim();
            objInputVoucher.CustomerAddress = textCustomerAddress.Text.Trim();
            objInputVoucher.Description = textDescription.Text.Trim();
            objInputVoucher.InputVoucherDetailList
                .ForEach(x => x.IsDeleted = true);
            
            InputVoucherDetail objDetail = null;
            foreach (var item in outputVoucher.OutputVoucherDetailList.Where(x=> x.IsDeleted == false))
            {
                objDetail = new InputVoucherDetail();
                objDetail.InputVoucherID = objInputVoucher.InputVoucherID;
                objDetail.CreatedUser = Globals.Default.objLoginUser.UserID;
                objDetail.CreatedDate = DateTime.Now;
                var rows = dtbData.Select("PRODUCTUNITID=" + item.ProductUnitID);
                if (rows.Length > 0)
                    objDetail.ProductStoreID = Convert.ToString(rows[0]["PRODUCTSTOREID"]);
                objDetail.ProductUnitID = item.ProductUnitID;
                objDetail.ProductCode = item.ProductCode;
                objDetail.ProductName = item.ProductName;
                objDetail.QuantityUnitName = item.QuantityUnitName;
                objDetail.Quantity = item.Quantity;
                objDetail.InputPrice = item.SalePrice;
                objDetail.VAT = item.VAT;
                objDetail.VATTypeID = item.VATTypeID;
                objDetail.DiscountPercent = item.DiscountPercent;
                objDetail.Ratio = item.Ratio;
                objDetail.OrderIndex = objInputVoucher.InputVoucherDetailList.Where(x => x.IsDeleted == false).Count() + 1;
                objInputVoucher.InputVoucherDetailList.Add(objDetail);
            }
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
            objInputVoucher.Paid = 0;

            return objInputVoucher;
        }

        private BO.PM.InputVoucher DeleteInputVoucher(BO.PM.OutputVoucher outputVoucher)
        {
            if (ucOutputType.OutputType != 4)
                return null;

            // Load phiếu nhập
            BO.PM.InputVoucher objInputVoucher = null;
            objResultMessage = new ClinicManagement.DA.PM.DA_InputVoucher().LoadInfo(ref objInputVoucher, null, outputVoucher.OutputVoucherID);
            if (objResultMessage.IsError || objInputVoucher == null)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                throw new Exception();
            }

            objInputVoucher.ReasonDeleted = objOutputVoucher.ReasonDeleted;
            objInputVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;

            return objInputVoucher;
        }
        #endregion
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
            productStoreSearchControl1.ResetQuantity();
            return 1;
        }

        private void UcStoreChanged_ValueChanged(object sender, EventArgs e)
        {
            if (ucOutputType.OutputType == 4)
            {
                textCustomerPhone.Text = ucStoreChanged.objStore.StorePhone;
                textCustomerAddress.Text = ucStoreChanged.objStore.StoreAddress;
            }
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
            productStoreSearchControl1.StoreID = ucStore.StoreID;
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
                ucSalesUser.UserID = ucCustomer.objCustomer.SalesUserID;
                LoadBeginDebt();
            }
            else
            {
                textCustomerPhone.Text = textCustomerAddress.Text = string.Empty;
            }
        }

        private void LoadBeginDebt()
        {
            decimal beginDebt = 0;
            if (ucCustomer.objCustomer != null)
            {
                new DA_Customer().GetBeginDebt(ref beginDebt, Convert.ToDateTime(dateInputDate.EditValue), ucCustomer.objCustomer.CustomerID);
            }
            //vndBeginDebt.EditValue = beginDebt;
            CalculatorTotalAmount(false);
        }

        private void ucOutputType_ValueChanged(object sender, EventArgs e)
        {
            //textOutputVoucher.Visible = labelOutputVoucher.Visible = ucOutputType.OutputType == 3;
            if (ucOutputType.OutputType != 4)
            {
                labelCustomer.Text = "Khách hàng:";
                ucCustomer.Visible = true;
                ucStoreChanged.Visible = false;
                //textOutputVoucher.Text = string.Empty;
                //grpDetail.CustomHeaderButtons[0].Properties.Visible = true;
                //colProductID.OptionsColumn.AllowEdit = true;
                //mnuItemInsertDetail.Enabled = true;
                //splitContainerControl1.IsSplitterFixed = true;
                if (ucOutputType.OutputType == 1)
                    ucCustomer.InitControl(true, false);
                else if (ucOutputType.OutputType == 3)
                    ucCustomer.InitControl(false, true);
                else if (ucOutputType.OutputType == 5)
                    productStoreSearchControl1.PriceMode = 2;
            }
            else
            {
                // Xuất chuyển nội bộ
                labelCustomer.Text = "Chuyển đến:";
                ucCustomer.Visible = false;
                ucStoreChanged.Visible = true;
                productStoreSearchControl1.PriceMode = 2;

                //if (!bolIsUpdated && lstOutputVoucherDetail.Count > 0)
                //{
                //    if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn thay đổi hình thức xuất? Chi tiết sản phẩm sẽ bị xóa.") == DialogResult.No)
                //    {
                //        ucOutputType.OutputTypeID = ucOutputType.OldOutputTypeID;
                //        return;
                //    }
                //}
                //lstOutputVoucherDetail.Clear();
                //IsShowProductSearchControl = true;
                //grpSearchProduct_CustomButtonClick(null, null);
                //grpDetail.CustomHeaderButtons[0].Properties.Visible = false;
                //colProductID.OptionsColumn.AllowEdit = false;
                //mnuItemInsertDetail.Enabled = false;
                //splitContainerControl1.IsSplitterFixed = false;
                //textOutputVoucher.Focus();
                //RefreshGrid();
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
                // in tư động
                Globals.PrintVoucher(objOutputVoucher, "ReportIDOutputVoucher");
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
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu phiếu xuất thành công!");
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
                && Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn lưu phiếu xuất kho?", 1) == DialogResult.No)
            {
                return false;
            }
            if (!bolIsUpdated)
                objOutputVoucher = new BO.PM.OutputVoucher();

            SetDataVoucher();

            if (quoteVoucher != null)
                objOutputVoucher.QuoteVoucherID = quoteVoucher.QuoteVoucherID.Trim();
            if (bolIsUpdated)
            {
                if (ucOutputType.OutputType == 4) // xuat chuyen nội bộ
                {
                    // Cập phieu nhập kho
                    objOutputVoucher.InputVoucher = UpdateInputVoucher(objOutputVoucher);
                }
                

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
                if (ucOutputType.OutputType == 4) // xuat chuyen nội bộ
                {
                    // Tao phieu nhập kho
                    objOutputVoucher.InputVoucher = CreatedInputVoucher(objOutputVoucher);
                }
                else if (Convert.ToDecimal(vndPaid.EditValue) > 0)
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


        private void SetDataVoucher()
        {
            ucCustomer.FocusCustomer();
            CalculatorTotalAmount(true);

            objOutputVoucher.OutputVoucherID = VoucherID;
            objOutputVoucher.StoreID = ucStore.StoreID;
            objOutputVoucher.OutputTypeID = ucOutputType.OutputTypeID;
            objOutputVoucher.OutputDate = Convert.ToDateTime(dateInputDate.EditValue);
            objOutputVoucher.SalesUserID = ucSalesUser.UserID;
            objOutputVoucher.VoucherNo = textVoucherNo.Text.Trim();
            objOutputVoucher.OutputStatusID = outputStatusControl1.OutputStatusID;
            objOutputVoucher.OutputType = ucOutputType.OutputType;
            if (ucOutputType.OutputType == 4) // xuat chuyen nội bộ
            {
                objOutputVoucher.CustomerID = ucStoreChanged.StoreID;
                objOutputVoucher.CustomerName = ucStoreChanged.StoreName;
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
            //objOutputVoucher.LoadingTeam = textLoadingTeam.Text.Trim();
            //objOutputVoucher.LicensePlate = textLicensePlate.Text.Trim();
            objOutputVoucher.PaymentMethod = comboPaymentMethod.SelectedItem.ToString();

            objOutputVoucher.OutputVoucherDetailList = lstOutputVoucherDetail;

            objOutputVoucher.DiscountPercent = Convert.ToDecimal(vndDiscountPercent.EditValue);
            objOutputVoucher.VAT = ucVATType.VAT;
            objOutputVoucher.VATTypeID = ucVATType.VatTypeID;
            objOutputVoucher.Discount = Convert.ToDecimal(vndDiscount.EditValue);
            objOutputVoucher.Surcharge = Convert.ToDecimal(vndSurcharge.EditValue);
            objOutputVoucher.CostTransfer = Convert.ToDecimal(vndCostTransfer.EditValue);
            objOutputVoucher.PaymentFee = Convert.ToDecimal(vndPaymentFee.EditValue);

            objOutputVoucher.Amount = Convert.ToDecimal(vndAmount.EditValue);
            objOutputVoucher.VATAmount = Convert.ToDecimal(vndVATAmount.EditValue);
            objOutputVoucher.DiscountAmount = Convert.ToDecimal(vndDiscountAmount.EditValue);
            objOutputVoucher.TotalAmount = Convert.ToDecimal(vndTotalAmount.EditValue);
            objOutputVoucher.Paid = Convert.ToDecimal(vndPaid.EditValue);
        }

        private void frmOutputVoucher_KeyDown(object sender, KeyEventArgs e)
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
            objDetail.OrderIndex = lstOutputVoucherDetail.Where(x => !x.IsDeleted).Count() + 1;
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

            //if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy phiếu?", 1) == DialogResult.No)
            //{
            //    return;
            //}

            //objOutputVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;
            //objResultMessage = new ClinicManagement.DA.PM.DA_OutputVoucher().Delete(objOutputVoucher);
            //if (objResultMessage.IsError)
            //{
            //    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
            //    return;
            //}
            //bolIsReloadPage = true;
            //Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy phiếu xuất thành công!");
            //this.DialogResult = DialogResult.OK;

            SYSFORM.frmInputString frm = new SYSFORM.frmInputString();
            frm.IsAllowEmpty = false;
            frm.Text = "Lý do hủy phiếu";
            frm.ShowDialog();
            if (!string.IsNullOrEmpty(frm.ContentString))
            {
                objOutputVoucher.ReasonDeleted = frm.ContentString;
                objOutputVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;

                if (ucOutputType.OutputType == 4) // xuat chuyen nội bộ
                {
                    // Cập phieu nhập kho
                    objOutputVoucher.InputVoucher = DeleteInputVoucher(objOutputVoucher);
                }

                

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
            else if (e.Button.Properties.Caption == "Xóa tất cả")
            {
                if (lstOutputVoucherDetail != null && lstOutputVoucherDetail.Count > 0 &&
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn xóa tất cả sản phẩm đã chọn?", 2) == DialogResult.Yes)
                {
                    foreach (var item in lstOutputVoucherDetail.Where(x => !string.IsNullOrEmpty(x.OutputVoucherDetailID)))
                    {
                        item.IsDeleted = true;
                    }
                    lstOutputVoucherDetail.RemoveAll(x => string.IsNullOrEmpty(x.OutputVoucherDetailID));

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
                    
                    decimal beginDebt = 0;

                    // TONG TIEN
                    decimal totalAmount = 0;
                    totalAmount = Math.Round(amount + beginDebt + taxamount + surcharge - dispercentAmount - discount - costTransfer - paymentFee, 0, MidpointRounding.AwayFromZero);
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
                BO.PM.OutputVoucherDetail objDetail = (BO.PM.OutputVoucherDetail)grvMain.GetRow(e.RowHandle);
                if (objDetail != null)
                {
                    if (e.Column.Name == "colQuantity")
                    {
                        int outputType = 0;
                        if (ucOutputType.OutputType == 1)
                            outputType = 0; // Xuất bán hàng
                        else if (ucOutputType.OutputType == 3)
                            outputType = 1; // Nhập trả
                        else if (ucOutputType.OutputType > 3)
                            outputType = 2; // Lấy giá nhập

                        objDetail.SalePrice = Globals.GetSalePrice(
                            objDetail.ProductUnitID,
                            ucCustomer.CustomerID,
                            objDetail.Quantity,
                            outputType,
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
            //decimal decTotalAmount = 0;
            //decimal decPaid = 0;
            //decTotalAmount = Convert.ToDecimal(vndTotalAmount.EditValue);
            //decPaid = Convert.ToDecimal(vndPaid.EditValue);

            //vndRemainingDebt.EditValue = Math.Abs(decTotalAmount - decPaid);
            //labelRemainingDebt.Text = (decPaid > decTotalAmount ? "Tiền thừa:" : "Công nợ:");
            //if (decPaid > 0 && decPaid >= decTotalAmount)
            //    outputStatusControl1.OutputStatusID = 4;
            //else if (!bolIsUpdated)
            //    outputStatusControl1.OutputStatusID = 0;

            decimal decTotalAmount = 0;
            decimal decPaid = 0;

            // Chặn lỗi EditValue null
            decimal.TryParse(vndTotalAmount.EditValue?.ToString(), out decTotalAmount);
            decimal.TryParse(vndPaid.EditValue?.ToString(), out decPaid);

            // Không cho trả quá tổng nợ
            if (decPaid > decTotalAmount)
            {
                decPaid = decTotalAmount;
                vndPaid.EditValue = decTotalAmount;   // Gán lại giá trị đúng bằng tổng
            }

            // Tính công nợ còn lại
            vndRemainingDebt.EditValue = decTotalAmount - decPaid;

            // Cập nhật OutputStatus
            if (decPaid > 0 && decPaid >= decTotalAmount)
                outputStatusControl1.OutputStatusID = 4;
            else if (!bolIsUpdated)
                outputStatusControl1.OutputStatusID = 0;
        }

        private void vndSurcharge_EditValueChanged(object sender, EventArgs e)
        {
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
                IsReturnForm = ucOutputType.OutputType == 3;
                if (ucOutputType.OutputType == 4) // chuyển kho
                {
                    ucStoreChanged.StoreID = objOutputVoucher.CustomerID;
                    ucStoreChanged.Enabled = false;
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
                //textLoadingTeam.Text = objOutputVoucher.LoadingTeam;
                //textLicensePlate.Text = objOutputVoucher.LicensePlate;
                lstOutputVoucherDetail = objOutputVoucher.OutputVoucherDetailList;
                comboPaymentMethod.SelectedItem = objOutputVoucher.PaymentMethod;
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
                LoadBeginDebt();
                CalculatorTotalAmount(false);

                btnUpdate.Enabled = btnUpdateAndPrint.Enabled = !objOutputVoucher.IsDeleted & bolIsAllowEdit;
                btnDelete.Enabled = !objOutputVoucher.IsDeleted & bolIsAllowDeleted;
                grvMain.OptionsBehavior.Editable = !objOutputVoucher.IsDeleted;

                ucOutputType.Enabled = false;
                ucStore.Enabled = false;
                //if (IsShowFormDialog)
                //{
                //    textVoucherID.ReadOnly = true;
                //    this.splitContainerControl1.SplitterPosition = 2;
                //    productStoreSearchControl1.Enabled = false;
                //}
            }

            textVoucherID.Focus();
            if (IsReturnForm)
                productStoreSearchControl1.PriceMode = 2;
            else
                productStoreSearchControl1.PriceMode = 1;
            return true;
        }

        private bool CreatedFromQuotation(BO.SM.QuoteVoucher objQuoteVoucher)
        {
            bolIsUpdated = false;
            ucStore.StoreID = objQuoteVoucher.StoreID;
            if (ucOutputType.OutputType == 4)
            {
                ucStoreChanged.StoreID = objQuoteVoucher.CustomerID;
                ucStoreChanged.Enabled = false;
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
                objDetail.NewPrice = row.NewPrice;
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
            CalculatorTotalAmount(true);
            //this.splitContainerControl1.SplitterPosition = 2;
            //btnUpdate.Enabled = btnUpdateAndPrint.Enabled = !objOutputVoucher.IsDeleted;
            //btnDelete.Enabled = !objOutputVoucher.IsDeleted;
            //grvMain.OptionsBehavior.Editable = !objOutputVoucher.IsDeleted;

            //ucOutputType.Enabled = false;
            ucStore.Enabled = false;
            //if (IsShowFormDialog)
            //{
            //    textVoucherID.ReadOnly = true;
            //    this.splitContainerControl1.SplitterPosition = 2;
            //    productStoreSearchControl1.Enabled = false;
            //}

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

            if (!ValidData(false))
            {
                return;
            }
            try
            {
                if (objOutputVoucher == null)
                    objOutputVoucher = new OutputVoucher();
                SetDataVoucher();

                if (chkViewPrint.Checked)
                {
                    string reportPath = string.Empty;

                    ClinicManagement.BO.MD.Report objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDOutputVoucher"]));
                    if (objReport != null)
                        reportPath = objReport.FileRDLC;
                    else
                        reportPath = "\\PRINTS\\rptOutputVoucher_A5_F.rdlc";

                    ReportDataSource dsData = new ReportDataSource();
                    dsData.Name = "dsDetail";
                    dsData.Value = objOutputVoucher.OutputVoucherDetailList.Where(r=>r.IsDeleted == false).OrderBy(r => r.OrderIndex).ToList();

                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.display_name = "GH_" + objOutputVoucher.OutputVoucherID + "_" + objOutputVoucher.OutputDate.ToString("ddMMyy");
                    frm.reportParameters = Globals.SetReportParameters(objOutputVoucher);
                    frm.reportDataSource = dsData;
                    frm.strFileRdlc = reportPath;
                    //frm.TopLevel = true;
                    frm.Show();
                }
                else
                {
                    if (objOutputVoucher != null)
                        Globals.PrintVoucher(objOutputVoucher, "ReportIDOutputVoucher");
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

        private void textCustomerPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(textCustomerPhone.Text))
            {
                ucCustomer.FindCustomerByKeyword(textCustomerPhone.Text.Trim());
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            dateInputDate.EditValue = DateTime.Now;
        }

        private void labelDateTime_DoubleClick(object sender, EventArgs e)
        {
            timer1.Enabled = labelDateTime.ForeColor.Name == "Red";
            if (labelDateTime.ForeColor.Name == "Red")
            {
                labelDateTime.ForeColor = Color.Empty;
                dateInputDate.ForeColor = Color.Empty;
                dateInputDate.EditValue = DateTime.Now;
                LoadBeginDebt();
            }
            else
            {
                labelDateTime.ForeColor = Color.Red;
                dateInputDate.ForeColor = Color.Red;
            }
        }

        private void dateInputDate_EditValueChanged(object sender, EventArgs e)
        {
            if (!timer1.Enabled)
                LoadBeginDebt();
        }

        private void mnuItemDeleteAllDetail_Click(object sender, EventArgs e)
        {
            if (lstOutputVoucherDetail != null && lstOutputVoucherDetail.Count > 0 &&
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn xóa tất cả sản phẩm đã chọn?", 2) == DialogResult.Yes)
            {
                foreach (var item in lstOutputVoucherDetail.Where(x => !string.IsNullOrEmpty(x.OutputVoucherDetailID)))
                {
                    item.IsDeleted = true;
                }
                lstOutputVoucherDetail.RemoveAll(x => string.IsNullOrEmpty(x.OutputVoucherDetailID));

                RefreshGrid();
            }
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

        private void productStoreSearchControl1_Load(object sender, EventArgs e)
        {

        }
    }
}


