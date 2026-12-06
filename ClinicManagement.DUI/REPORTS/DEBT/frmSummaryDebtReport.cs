using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Library.AppCore.LoadControls;
using Microsoft.Reporting.WinForms;

namespace ClinicManagement.DUI.REPORTS.DEBT
{
    public partial class frmSummaryDebtReport : DevExpress.XtraEditors.XtraForm
    {
        private Library.WebCore.ResultMessage objResultMessage = null;
        private DateTime? dtFromDate = null;
        private DateTime? dtToDate = null;
        private bool IsCustomer = true;
        private string reportDate = null;

        public frmSummaryDebtReport()
        {
            InitializeComponent();
        }

        private void frmSummaryDebtReport_Load(object sender, EventArgs e)
        {
            this.InitControl();   
        }

        private void InitControl()
        {
            grdViewData.OptionsLayout.Columns.StoreLayout = true;
            grdViewData.OptionsLayout.StoreAllOptions = false;
            GridLayoutHelper.Load(this, grdViewData);

            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            dteFromDate.EditValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
            dteToDate.EditValue = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
        }

       
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (!btnSearch.Enabled)
                return;
            btnSearch.Enabled = false;
            if (!ValidData())
            {
                btnSearch.Enabled = true;
                return;
            }
            LoadData();

            btnSearch.Enabled = true;
        }

        private bool ValidData()
        {
            if (dteFromDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn từ ngày!");
                dteFromDate.Focus();
                return false;
            }
            if (dteToDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn đến ngày!");
                dteToDate.Focus();
                return false;
            }
            if (Convert.ToDateTime(dteToDate.EditValue) < Convert.ToDateTime(dteFromDate.EditValue))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Từ ngày không được lớn hơn đến ngày!");
                dteFromDate.Focus();
                return false;
            }

            TimeSpan tspan = Convert.ToDateTime(dteToDate.EditValue) - Convert.ToDateTime(dteFromDate.EditValue);
            if (tspan.TotalDays > Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"]))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, $"Chỉ xem báo cáo trong {Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["LimitDayReport"])} ngày!");
                dteFromDate.Focus();
                return false;
            }
            return true;
        }
        private void TextKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                LoadData();
        }

        private void LoadData()
        {
            try
            {
                splashScreenManager1.ShowWaitForm();

                dtFromDate = DateTime.Now.Date;
                dtToDate = DateTime.Now.Date;
                if (dteFromDate.EditValue != null)
                    dtFromDate = Convert.ToDateTime(dteFromDate.EditValue);
                if (dteToDate.EditValue != null)
                    dtToDate = Convert.ToDateTime(dteToDate.EditValue);

                reportDate = $"Từ ngày {dtFromDate:dd/MM/yyyy} đến ngày {dtToDate:dd/MM/yyyy}";
                IsCustomer = rdoIsCustomer.SelectedIndex == 0;              

                DataTable dtbData = null;
                object[] objKeyword = new object[] {
                    "@CustomerID", customerControl1.CustomerID,
                    "@IsCustomer", rdoIsCustomer.SelectedIndex,
                    "@FromDate", dtFromDate.Value,
                    "@ToDate", dtToDate.Value
                };
                objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbData, "INV_SUMMARYDEBT_REPORT", objKeyword);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                if (dtbData == null)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin dữ liệu báo cáo!");
                    return;
                }
                //colCustomerCode.Visible = colCustomerName.Visible = rdoObjectView.SelectedIndex == 0;
                //colCusGroupCode.Visible = colCusGroupName.Visible = rdoObjectView.SelectedIndex == 1;
                //if (rdoObjectView.SelectedIndex == 0)
                //{
                //    colCustomerCode.VisibleIndex = 1;
                //    colCustomerName.VisibleIndex = 2;
                //}
                //else if(rdoObjectView.SelectedIndex == 1)
                //{
                //    colCusGroupCode.VisibleIndex = 1;
                //    colCusGroupName.VisibleIndex = 2;
                //    colCusGroupName.GroupIndex = -1;
                //    colCusGroupName.Width = 250;
                //    colCusGroupCode.GroupIndex = -1;
                //}
                grdControlMain.DataSource = dtbData;
                grdControlMain.RefreshDataSource();
            }
            finally
            {
                splashScreenManager1.CloseWaitForm();
            }
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (!btnExportExcel.Enabled)
                return;
            Library.AppCore.Other.GridDevExportToExcel.ExportToExcel(grdControlMain, "Report_SummaryDebt_" + string.Format("{0:yyMMdd}", DateTime.Now));
        }


        private void GrdControlMain_DoubleClick(object sender, EventArgs e)
        {
            mnuItemDetail_Click(null, null);
        }

        private void GrdViewData_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "colNo" && e.RowHandle > -1)
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (!buttonPrint.Enabled)
                return;
            buttonPrint.Enabled = false;
            ReportDataSource dsData = new ReportDataSource();
            dsData.Name = "dsCongNo";
            dsData.Value = grdControlMain.DataSource;
    
            string rptName = "\\PRINTS\\" + (IsCustomer ? "rptSummaryDebtCus.rdlc" : "rptSummaryDebtCus.rdlc");
            PRINTS.frmPrints frm = new PRINTS.frmPrints();
            frm.display_name = "Bảng công nợ tổng hợp";
            frm.reportParameters = Globals.SetReportParameters(1, 
                IsCustomer ? "BẢNG CÔNG NỢ TỔNG HỢP KHÁCH HÀNG" : "BẢNG CÔNG NỢ TỔNG HỢP NHÀ CUNG CẤP",
                reportDate);
            frm.reportDataSource = dsData;
            frm.strFileRdlc = rptName;
            frm.Show();
            buttonPrint.Enabled = true;
        }

        private void frmSummaryDebtReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                BtnExportExcel_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.P)
                buttonPrint_Click(null, null);
        }

        private void mnuItemDebtValidationReport_Click(object sender, EventArgs e)
        {
            if (!mnuItemDebtValidationReport.Enabled)
                return;
            mnuItemDebtValidationReport.Enabled = false;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn khách hàng!");
                mnuItemDebtValidationReport.Enabled = true;
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
            {
                mnuItemDebtValidationReport.Enabled = true;
                return;
            }

            int intIsType = Convert.ToInt32(row["ISTYPE"]);// 0_Customer, 1_Supplier, 2_ALL
            DataTable dtbValidation = null;
            object[] objKeyword = new object[] {
                "@CustomerID", row["CUSTOMERID"],
                "@IsType", intIsType, 
                "@FromDate", dtFromDate.Value,
                "@ToDate", dtToDate.Value
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbValidation, "INV_DEBTVALIDATION_REPORT", objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                mnuItemDebtValidationReport.Enabled = true;
                return;
            }
            if (dtbValidation == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin dữ liệu báo cáo!");
                mnuItemDebtValidationReport.Enabled = true;
                return;
            }

            var data = CreatedDetailDebt(intIsType, dtbValidation);

            var objStore = Globals.GetStoreInfoFromCache(Globals.Default.objLoginUser.DefaultStoreID);
            string store_logo = string.Empty;
            try
            {
                if (objStore.Logo != null)
                {
                    store_logo = Convert.ToBase64String(objStore.Logo);
                }
            }
            catch
            { }

            List<ReportParameter> listParams = new List<ReportParameter>();
            listParams.Add(new ReportParameter("CompanyName", objStore.CompanyName));
            listParams.Add(new ReportParameter("CompanyInfo", "Điện thoại: " + objStore.CompanyPhone +
                "   -   Mã số thuế: " + objStore.TaxID
                + "\n" + objStore.InvoiceAddress
                + (!string.IsNullOrWhiteSpace(objStore.BankAccountID) ? "\nSố tài khoản: " + objStore.BankAccountID + " - " + objStore.BankName : "")));

            listParams.Add(new ReportParameter("DataFilter", "Từ " + dtFromDate.Value.ToString("dd/MM/yyyy") + " đến " + dtToDate.Value.ToString("dd/MM/yyyy")));
            listParams.Add(new ReportParameter("CustomerName", row["CUSTOMERNAME"].ToString()));
            listParams.Add(new ReportParameter("CustomerPhone", row["CUSTOMERPHONE"].ToString()));
            listParams.Add(new ReportParameter("CustomerAddress", row["CUSTOMERADDRESS"].ToString()));
            listParams.Add(new ReportParameter("CustomerTaxID", row["CUSTOMERTAXID"].ToString()));
            listParams.Add(new ReportParameter("AmountWord", ClinicManagement.DUI.SYSTEM.NumberToWord.ConvertNumberToWord(Math.Abs(Convert.ToDecimal(row["END_DEBT"])))));
            listParams.Add(new ReportParameter("BeginDebt", row["BEGIN_DEBT"].ToString()));
            listParams.Add(new ReportParameter("Debt", row["END_DEBT"].ToString()));
            listParams.Add(new ReportParameter("StoreLogo", store_logo));
            listParams.Add(new ReportParameter("TotalAmount", row["AMOUNT"].ToString()));
            listParams.Add(new ReportParameter("TotalReturn", row["RETURN_AMOUNT"].ToString()));
            listParams.Add(new ReportParameter("TotalPaid", row["PAID"].ToString()));

            string strFile_RDLC = string.Empty;
            switch (Convert.ToInt32(row["ISTYPE"]))
            {
                case 0: // customer
                    
                    strFile_RDLC = "\\PRINTS\\rptDebtValidation_Cus.rdlc";
                    break;
                case 1: // vendor
                    strFile_RDLC = "\\PRINTS\\rptDebtValidation_Ven.rdlc";
                    break;
            }
            try
            {
                
                ReportDataSource dsData = new ReportDataSource();
                dsData.Name = "dsDetail";
                dsData.Value = data;
                PRINTS.frmPrints frm = new PRINTS.frmPrints();
                frm.reportParameters = listParams.ToArray();
                frm.reportDataSource = dsData;
                frm.strFileRdlc = strFile_RDLC;
                //frm.TopLevel = true;
                frm.Show();

            }
            catch (Exception ex)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, ex.Message);
            }
            finally
            {
                mnuItemDebtValidationReport.Enabled = true;
            }
        }


        private List<DebtValidation> CreatedDetailDebt(int isType,  DataTable data_table)
        {
            var data = data_table.AsEnumerable()
                   .OrderBy(r => r.Field<DateTime>("VOUCHERDATE"))
                   .ThenBy(r => r.Field<String>("VOUCHERID"))
                   .ThenBy(r => r.Field<int>("ISTYPE"))
                   .CopyToDataTable();

            DebtValidation detail = null;

            List<DebtValidation> debtValidations = new List<DebtValidation>();
            detail = new DebtValidation();
            DataRow[] rows = data.Select("ISTYPE = -1");
            detail.Debt = Convert.ToDecimal(rows[0]["TOTALAMOUNT"]);
            detail.VoucherDate = Convert.ToDateTime(rows[0]["VOUCHERDATE"]);
            detail.Description = Convert.ToString(rows[0]["PRODUCTNAME"]);
            detail.DebtType = (int)Globals.EDEBTVALIDATION.BEGIN_DEBT;
            debtValidations.Add(detail);

            foreach (DataRow row in data.Rows)
            {
                if (isType != 1 && Convert.ToInt32(row["ISTYPE"]) == 0) // CHI TIET XUAT
                {
                    detail = new DebtValidation();
                    detail.DebtType = (int)Globals.EDEBTVALIDATION.PRODUCT;
                    detail.ID = row["VOUCHERID"].ToString();
                    detail.VoucherID = row["VOUCHERID"].ToString();
                    detail.VoucherDate = Convert.ToDateTime(row["VOUCHERDATE"]);
                    detail.Description = row["PRODUCTNAME"].ToString();
                    detail.QuantityUnit = row["QUANTITYUNITNAME"].ToString();
                    detail.Quantity = Convert.ToDecimal(row["QUANTITY"]);
                    detail.Price = Convert.ToDecimal(row["PRICE"]);
                    detail.Amount = Convert.ToDecimal(row["AMOUNT"]);
                    detail.DiscountAmountWord = row["DISCOUNTAMOUNTWORD"].ToString();
                    detail.DiscountAmount = Convert.ToDecimal(row["DISCOUNTAMOUNT"]);
                    detail.VATAmountWord = row["VATAMOUNTWORD"].ToString();
                    detail.VATAmount = Convert.ToDecimal(row["VATAMOUNT"]);
                    detail.Discount = Convert.ToDecimal(row["DISCOUNT"]);
                    detail.Surcharge = Convert.ToDecimal(row["SURCHARGE"]);
                    detail.TotalAmount = Convert.ToDecimal(row["TOTALAMOUNT"]);
                    debtValidations.Add(detail);
                }
                else if (isType != 1 && Convert.ToInt32(row["ISTYPE"]) == 1) // PHIEU THU
                {
                    detail = new DebtValidation();
                    detail.DebtType = (int)Globals.EDEBTVALIDATION.PAID;
                    detail.ID = row["VOUCHERID"].ToString();
                    detail.VoucherID = row["VOUCHERID"].ToString();
                    detail.VoucherDate = Convert.ToDateTime(row["VOUCHERDATE"]);
                    detail.Description = row["PRODUCTNAME"].ToString();
                    detail.QuantityUnit = String.Empty;
                    detail.Paid = Convert.ToDecimal(row["AMOUNT"]);
                    debtValidations.Add(detail);
                }
                else if (isType != 1 && Convert.ToInt32(row["ISTYPE"]) == 2) // CHI TIET NHẬP TRẢ
                {
                    detail = new DebtValidation();
                    detail.DebtType = (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN;
                    detail.ID = row["VOUCHERID"].ToString();
                    detail.VoucherID = row["VOUCHERID"].ToString();
                    detail.VoucherDate = Convert.ToDateTime(row["VOUCHERDATE"]);
                    detail.Description = row["PRODUCTNAME"].ToString();
                    detail.QuantityUnit = row["QUANTITYUNITNAME"].ToString();
                    detail.Quantity = Convert.ToDecimal(row["QUANTITY"]);
                    detail.Price = Convert.ToDecimal(row["PRICE"]);
                    detail.Amount = Convert.ToDecimal(row["AMOUNT"]);
                    detail.DiscountAmountWord = row["DISCOUNTAMOUNTWORD"].ToString();
                    detail.DiscountAmount = Convert.ToDecimal(row["DISCOUNTAMOUNT"]);
                    detail.VATAmountWord = row["VATAMOUNTWORD"].ToString();
                    detail.VATAmount = Convert.ToDecimal(row["VATAMOUNT"]);
                    detail.Discount = Convert.ToDecimal(row["DISCOUNT"]);
                    detail.Surcharge = Convert.ToDecimal(row["SURCHARGE"]);
                    detail.TotalAmount = Convert.ToDecimal(row["TOTALAMOUNT"]);
                    debtValidations.Add(detail);
                }
                else if (isType != 0 && Convert.ToInt32(row["ISTYPE"]) == 3) // CHI TIET NHẬP HÀNG MỚI
                {
                    detail = new DebtValidation();
                    detail.DebtType = (int)Globals.EDEBTVALIDATION.PRODUCT;
                    detail.ID = row["VOUCHERID"].ToString();
                    detail.VoucherID = row["VOUCHERID"].ToString();
                    detail.VoucherDate = Convert.ToDateTime(row["VOUCHERDATE"]);
                    detail.Description = row["PRODUCTNAME"].ToString();
                    detail.QuantityUnit = row["QUANTITYUNITNAME"].ToString();
                    detail.Quantity = Convert.ToDecimal(row["QUANTITY"]);
                    detail.Price = Convert.ToDecimal(row["PRICE"]);
                    detail.Amount = Convert.ToDecimal(row["AMOUNT"]);
                    detail.DiscountAmountWord = row["DISCOUNTAMOUNTWORD"].ToString();
                    detail.DiscountAmount = Convert.ToDecimal(row["DISCOUNTAMOUNT"]);
                    detail.VATAmountWord = row["VATAMOUNTWORD"].ToString();
                    detail.VATAmount = Convert.ToDecimal(row["VATAMOUNT"]);
                    detail.Discount = Convert.ToDecimal(row["DISCOUNT"]);
                    detail.Surcharge = Convert.ToDecimal(row["SURCHARGE"]);
                    detail.TotalAmount = Convert.ToDecimal(row["TOTALAMOUNT"]);
                    debtValidations.Add(detail);
                }
                else if (isType != 0 && Convert.ToInt32(row["ISTYPE"]) == 4) // PHIEU CHI
                {
                    detail = new DebtValidation();
                    detail.DebtType = (int)Globals.EDEBTVALIDATION.PAID;
                    detail.ID = row["VOUCHERID"].ToString();
                    detail.VoucherID = row["VOUCHERID"].ToString();
                    detail.VoucherDate = Convert.ToDateTime(row["VOUCHERDATE"]);
                    detail.Description = row["PRODUCTNAME"].ToString();
                    detail.QuantityUnit = String.Empty;
                    detail.Paid = Convert.ToDecimal(row["AMOUNT"]);
                    debtValidations.Add(detail);
                }
                else if (isType != 0 && Convert.ToInt32(row["ISTYPE"]) == 5) // CHI TIET XUAT TRA
                {
                    detail = new DebtValidation();
                    detail.DebtType = (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN;
                    detail.ID = row["VOUCHERID"].ToString();
                    detail.VoucherID = row["VOUCHERID"].ToString();
                    detail.VoucherDate = Convert.ToDateTime(row["VOUCHERDATE"]);
                    detail.Description = row["PRODUCTNAME"].ToString();
                    detail.QuantityUnit = row["QUANTITYUNITNAME"].ToString();
                    detail.Quantity = Convert.ToDecimal(row["QUANTITY"]);
                    detail.Price = Convert.ToDecimal(row["PRICE"]);
                    detail.Amount = Convert.ToDecimal(row["AMOUNT"]);
                    detail.DiscountAmountWord = row["DISCOUNTAMOUNTWORD"].ToString();
                    detail.DiscountAmount = Convert.ToDecimal(row["DISCOUNTAMOUNT"]);
                    detail.VATAmountWord = row["VATAMOUNTWORD"].ToString();
                    detail.VATAmount = Convert.ToDecimal(row["VATAMOUNT"]);
                    detail.Discount = Convert.ToDecimal(row["DISCOUNT"]);
                    detail.Surcharge = Convert.ToDecimal(row["SURCHARGE"]);
                    detail.TotalAmount = Convert.ToDecimal(row["TOTALAMOUNT"]);
                    debtValidations.Add(detail);
                }
            }

            var lstTam = debtValidations.OrderBy(r => r.VoucherDate).ThenBy(r => r.DebtType).ToList();
            string ID = "";
            for (int i = 1; i <= lstTam.Count(); i++)
            {
                if (i == lstTam.Count())
                {
                    if (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT | lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN)
                    {
                        if (lstTam[i - 1].DiscountAmount > 0)
                        {
                            detail = new DebtValidation();
                            detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                            detail.ID = lstTam[i - 1].VoucherID;
                            detail.VoucherDate = lstTam[i - 1].VoucherDate;
                            detail.Description = lstTam[i - 1].DiscountAmountWord;
                            detail.Amount = lstTam[i - 1].DiscountAmount;
                            debtValidations.Add(detail);
                        }
                        if (lstTam[i - 1].VATAmount > 0)
                        {
                            detail = new DebtValidation();
                            detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                            detail.ID = lstTam[i - 1].VoucherID;
                            detail.VoucherDate = lstTam[i - 1].VoucherDate;
                            detail.Description = lstTam[i - 1].VATAmountWord;
                            detail.Amount = lstTam[i - 1].VATAmount;
                            debtValidations.Add(detail);
                        }
                        if (lstTam[i - 1].Discount > 0)
                        {
                            detail = new DebtValidation();
                            detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                            detail.ID = lstTam[i - 1].VoucherID;
                            detail.VoucherDate = lstTam[i - 1].VoucherDate;
                            detail.Description = "Giảm";
                            detail.Amount = lstTam[i - 1].Discount;
                            debtValidations.Add(detail);
                        }
                        if (lstTam[i - 1].Surcharge > 0)
                        {
                            detail = new DebtValidation();
                            detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                            detail.ID = lstTam[i - 1].VoucherID;
                            detail.VoucherDate = lstTam[i - 1].VoucherDate;
                            detail.Description = "Phụ thu";
                            detail.Amount = lstTam[i - 1].Surcharge;
                            debtValidations.Add(detail);
                        }
                        detail = new DebtValidation();
                        detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.AMOUNT : (int)Globals.EDEBTVALIDATION.AMOUNT_RETURN);
                        detail.ID = lstTam[i - 1].VoucherID;
                        detail.VoucherDate = lstTam[i - 1].VoucherDate;
                        detail.Description = "CỘNG TIỀN";
                        detail.Amount = lstTam[i - 1].TotalAmount;
                        debtValidations.Add(detail);
                    }
                    else if (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PAID)
                    { 

                    }
                }
                else
                {
                    if (lstTam[i].DebtType != lstTam[i - 1].DebtType)
                    {
                        if (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT | lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN)
                        {
                            if (lstTam[i - 1].DiscountAmount > 0)
                            {
                                detail = new DebtValidation();
                                detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                                detail.ID = lstTam[i - 1].ID; // VoucherID
                                detail.VoucherDate = lstTam[i - 1].VoucherDate;
                                detail.Description = lstTam[i - 1].DiscountAmountWord;
                                detail.Amount = lstTam[i - 1].DiscountAmount;
                                debtValidations.Add(detail);
                            }
                            if (lstTam[i - 1].VATAmount > 0)
                            {
                                detail = new DebtValidation();
                                detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                                detail.ID = lstTam[i - 1].ID; // VoucherID
                                detail.VoucherDate = lstTam[i - 1].VoucherDate;
                                detail.Description = lstTam[i - 1].VATAmountWord;
                                detail.Amount = lstTam[i - 1].VATAmount;
                                debtValidations.Add(detail);
                            }
                            if (lstTam[i - 1].Discount > 0)
                            {
                                detail = new DebtValidation();
                                detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                                detail.ID = lstTam[i - 1].ID; // VoucherID
                                detail.VoucherDate = lstTam[i - 1].VoucherDate;
                                detail.Description = "Giảm";
                                detail.Amount = lstTam[i - 1].Discount;
                                debtValidations.Add(detail);
                            }
                            if (lstTam[i - 1].Surcharge > 0)
                            {
                                detail = new DebtValidation();
                                detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                                detail.ID = lstTam[i - 1].ID; // VoucherID
                                detail.VoucherDate = lstTam[i - 1].VoucherDate;
                                detail.Description = "Phụ thu";
                                detail.Amount = lstTam[i - 1].Surcharge;
                                debtValidations.Add(detail);
                            }
                            detail = new DebtValidation();
                            detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.AMOUNT : (int)Globals.EDEBTVALIDATION.AMOUNT_RETURN);
                            detail.ID = lstTam[i - 1].ID; // VoucherID
                            detail.VoucherDate = lstTam[i - 1].VoucherDate;
                            detail.Description = "CỘNG TIỀN";
                            detail.Amount = lstTam[i - 1].TotalAmount;
                            debtValidations.Add(detail);
                        }
                        else if (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PAID)
                        {

                        }
                        ID = lstTam[i].VoucherID.Trim();
                    }
                    else if (lstTam[i].ID != ID)
                    {
                        if (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT | lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN)
                        {
                            if (lstTam[i - 1].DiscountAmount > 0)
                            {
                                detail = new DebtValidation();
                                detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                                detail.ID = lstTam[i - 1].ID; // VoucherID
                                detail.VoucherDate = lstTam[i - 1].VoucherDate;
                                detail.Description = lstTam[i - 1].DiscountAmountWord;
                                detail.Amount = lstTam[i - 1].DiscountAmount;
                                debtValidations.Add(detail);
                            }
                            if (lstTam[i - 1].VATAmount > 0)
                            {
                                detail = new DebtValidation();
                                detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                                detail.ID = lstTam[i - 1].ID; // VoucherID
                                detail.VoucherDate = lstTam[i - 1].VoucherDate;
                                detail.Description = lstTam[i - 1].VATAmountWord;
                                detail.Amount = lstTam[i - 1].VATAmount;
                                debtValidations.Add(detail);
                            }
                            if (lstTam[i - 1].Discount > 0)
                            {
                                detail = new DebtValidation();
                                detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                                detail.ID = lstTam[i - 1].ID; // VoucherID
                                detail.VoucherDate = lstTam[i - 1].VoucherDate;
                                detail.Description = "Giảm";
                                detail.Amount = lstTam[i - 1].Discount;
                                debtValidations.Add(detail);
                            }
                            if (lstTam[i - 1].Surcharge > 0)
                            {
                                detail = new DebtValidation();
                                detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.PRODUCT_OT : (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT);
                                detail.ID = lstTam[i - 1].ID; // VoucherID
                                detail.VoucherDate = lstTam[i - 1].VoucherDate;
                                detail.Description = "Phụ thu";
                                detail.Amount = lstTam[i - 1].Surcharge;
                                debtValidations.Add(detail);
                            }
                            detail = new DebtValidation();
                            detail.DebtType = (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PRODUCT ? (int)Globals.EDEBTVALIDATION.AMOUNT : (int)Globals.EDEBTVALIDATION.AMOUNT_RETURN);
                            detail.ID = lstTam[i - 1].ID; // VoucherID
                            detail.VoucherDate = lstTam[i - 1].VoucherDate;
                            detail.Description = "CỘNG TIỀN";
                            detail.Amount = lstTam[i - 1].TotalAmount;
                            debtValidations.Add(detail);
                        }
                        else if (lstTam[i - 1].DebtType == (int)Globals.EDEBTVALIDATION.PAID)
                        {

                        }
                        ID = lstTam[i].VoucherID.Trim();
                    }
                    else
                    {
                        ID = lstTam[i].VoucherID.Trim();
                        lstTam[i].VoucherID = "";
                    }

                    
                }
            }

            List<DebtValidation> SortedList = debtValidations.OrderBy(r => r.VoucherDate).ThenBy(r => r.DebtType).ThenBy(r => r.ID).ToList();
            int no = 1;
            for (int j = 0; j < SortedList.Count; j++)
            {
                if (j == 0)
                {
                    SortedList[j].Num = no;
                    no += 1;
                }
                else
                {
                    if (!string.IsNullOrEmpty(SortedList[j].VoucherID) && SortedList[j].VoucherID != "")
                    {
                        SortedList[j].Num = no;
                        no += 1;
                    }
                    switch (SortedList[j].DebtType)
                    {
                        case (int)Globals.EDEBTVALIDATION.PRODUCT:
                            SortedList[j].Debt = SortedList[j - 1].Debt;
                            break;
                        case (int)Globals.EDEBTVALIDATION.PRODUCT_OT:
                            //SortedList[j].Num = no;
                            //no += 1;
                            SortedList[j].Debt = SortedList[j - 1].Debt;
                            break;
                        case (int)Globals.EDEBTVALIDATION.PAID:
                            //SortedList[j].Num = no;
                            //no += 1;
                            SortedList[j].Debt = SortedList[j - 1].Debt - SortedList[j].Paid;
                            break;
                        case (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN:
                            //SortedList[j].Num = no;
                            //no += 1;
                            SortedList[j].Debt = SortedList[j - 1].Debt;
                            break;
                        case (int)Globals.EDEBTVALIDATION.PRODUCT_RETURN_OT:
                            //SortedList[j].Num = no;
                            //no += 1;
                            SortedList[j].Debt = SortedList[j - 1].Debt;
                            break;
                        case (int)Globals.EDEBTVALIDATION.AMOUNT:
                            SortedList[j].Debt = SortedList[j].Amount + SortedList[j - 1].Debt;
                            break;
                        case (int)Globals.EDEBTVALIDATION.AMOUNT_RETURN:
                            SortedList[j].Debt = SortedList[j - 1].Debt - SortedList[j].Amount;
                            break;
                    }
                }

            }

            return SortedList;
        }

        private void mnuItemDetail_Click(object sender, EventArgs e)
        {
            
            if (!mnuItemDetail.Enabled)
                return;
            mnuItemDetail.Enabled = false;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn khách hàng!");
                mnuItemDetail.Enabled = true;
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
            {
                mnuItemDetail.Enabled = true;
                return;
            }

            DataTable dtbValidation = null;
            object[] objKeyword = new object[] {
                "@CustomerID", row["CUSTOMERID"], // rdoObjectView.SelectedIndex == 0 ? row["CUSTOMERID"] : 0,
                "@CustomerGroupID", 0, // rdoObjectView.SelectedIndex == 1 ? row["CUSTOMERGROUPID"]: 0,
                "@IsType", 1, // 1_Suplier
                "@FromDate", dtFromDate.Value,
                "@ToDate", dtToDate.Value,
                "@ReportType", 0
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbValidation, "INV_DEBTDETAIL_REPORT", objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                mnuItemDetail.Enabled = true;
                return;
            }
            if (dtbValidation == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin dữ liệu báo cáo!");
                mnuItemDetail.Enabled = true;
                return;
            }

            frmDetailDebtReport frm = new frmDetailDebtReport();
            frm.dtbData = dtbValidation;
            frm.Show();
            mnuItemDetail.Enabled = true;
        }


        private void rdoObjectView_SelectedIndexChanged(object sender, EventArgs e)
        {
            BtnSearch_Click(null, null);
            mnuItemDebtReport.Text = "Sổ chi tiết công nợ phải " + (rdoIsCustomer.SelectedIndex == 0 ? "thu" : "chi");
        }

        private void mnuItemPaymentHistory_Click(object sender, EventArgs e)
        {
            if (!mnuItemDetail.Enabled)
                return;
            mnuItemDetail.Enabled = false;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn khách hàng!");
                mnuItemDetail.Enabled = true;
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
            {
                mnuItemDetail.Enabled = true;
                return;
            }

            DataTable dtbValidation = null;
            object[] objKeyword = new object[] {
                "@CustomerID", row["CUSTOMERID"], //rdoObjectView.SelectedIndex == 0 ? row["CUSTOMERID"] : 0,
                "@CustomerGroupID", 0, // rdoObjectView.SelectedIndex == 1 ? row["CUSTOMERGROUPID"]: 0,
                "@IsType", 1, // 1_Suplier
                "@FromDate", dtFromDate.Value,
                "@ToDate", dtToDate.Value,
                "@ReportType", 1
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbValidation, "INV_DEBTDETAIL_REPORT", objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                mnuItemDetail.Enabled = true;
                return;
            }
            if (dtbValidation == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin dữ liệu báo cáo!");
                mnuItemDetail.Enabled = true;
                return;
            }

            frmDetailDebtReport frm = new frmDetailDebtReport();
            frm.dtbData = dtbValidation;
            frm.Show();
            mnuItemDetail.Enabled = true;
        }


        private class DebtValidation
        {
            public int Num { get; set; }
            public int DebtType { get; set; }
            public string ID { get; set; }
            public string VoucherID { get; set; }
            public DateTime VoucherDate { get; set; }
            public string Description { get; set; }
            public string QuantityUnit { get; set; }
            public decimal Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal Amount { get; set; }
            public decimal Paid { get; set; }
            public decimal Debt { get; set; }
            public string DiscountAmountWord { get; set; }
            public decimal DiscountAmount { get; set; }
            public string VATAmountWord { get; set; }
            public decimal VATAmount { get; set; }
            public decimal Discount { get; set; }
            public decimal Surcharge { get; set; }
            public decimal TotalAmount { get; set; }

        }

        private void mnuItemDebtReport_Click(object sender, EventArgs e)
        {
            if (!mnuItemDebtReport.Enabled)
                return;
            mnuItemDebtReport.Enabled = false;
            if (grdViewData.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn khách hàng!");
                mnuItemDebtReport.Enabled = true;
                return;
            }
            DataRow row = (DataRow)grdViewData.GetDataRow(grdViewData.FocusedRowHandle);
            if (row == null)
            {
                mnuItemDebtReport.Enabled = true;
                return;
            }

            int intIsType = Convert.ToInt32(row["ISTYPE"]);// 0_Customer, 1_Supplier, 2_ALL
            DataTable dtbValidation = null;
            object[] objKeyword = new object[] {
                "@CustomerID", row["CUSTOMERID"],
                "@FromDate", dtFromDate.Value,
                "@ToDate", dtToDate.Value
            };
            objResultMessage = new ClinicManagement.DA.DA_SystemCore().GetDataTable(ref dtbValidation, "INV_DEBTSUMVALIDATION_REPORT", objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                mnuItemDebtReport.Enabled = true;
                return;
            }
            if (dtbValidation == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Không tìm thấy thông tin dữ liệu báo cáo!");
                mnuItemDebtReport.Enabled = true;
                return;
            }


            var objStore = Globals.GetStoreInfoFromCache(Globals.Default.objLoginUser.DefaultStoreID);
            string store_logo = string.Empty;
            try
            {
                if (objStore.Logo != null)
                {
                    store_logo = Convert.ToBase64String(objStore.Logo);
                }
            }
            catch
            { }

            List<ReportParameter> listParams = new List<ReportParameter>();
            listParams.Add(new ReportParameter("CompanyName", objStore.CompanyName));
            listParams.Add(new ReportParameter("CompanyInfo", "Điện thoại: " + objStore.CompanyPhone +
                "   -   Mã số thuế: " + objStore.TaxID
                + "\n" + objStore.InvoiceAddress
                + (!string.IsNullOrWhiteSpace(objStore.BankAccountID) ? "\nSố tài khoản: " + objStore.BankAccountID + " - " + objStore.BankName : "")));

            listParams.Add(new ReportParameter("DataFilter", "Từ " + dtFromDate.Value.ToString("dd/MM/yyyy") + " đến " + dtToDate.Value.ToString("dd/MM/yyyy")));
            listParams.Add(new ReportParameter("CustomerName", row["CUSTOMERNAME"].ToString()));
            listParams.Add(new ReportParameter("CustomerPhone", row["CUSTOMERPHONE"].ToString()));
            listParams.Add(new ReportParameter("CustomerAddress", row["CUSTOMERADDRESS"].ToString()));
            listParams.Add(new ReportParameter("CustomerTaxID", row["CUSTOMERTAXID"].ToString()));
            listParams.Add(new ReportParameter("AmountWord", ClinicManagement.DUI.SYSTEM.NumberToWord.ConvertNumberToWord(Math.Abs(Convert.ToDecimal(row["END_DEBT"])))));
            listParams.Add(new ReportParameter("BeginDebt", row["BEGIN_DEBT"].ToString()));
            listParams.Add(new ReportParameter("Debt", row["END_DEBT"].ToString()));
            listParams.Add(new ReportParameter("StoreLogo", store_logo));
            listParams.Add(new ReportParameter("TotalAmount", row["AMOUNT"].ToString()));
            listParams.Add(new ReportParameter("TotalReturn", row["RETURN_AMOUNT"].ToString()));
            listParams.Add(new ReportParameter("TotalPaid", row["PAID"].ToString()));
            listParams.Add(new ReportParameter("VoucherType", intIsType == 0 ? "THU" : "CHI"));

            string strFile_RDLC = string.Empty;
            switch (Convert.ToInt32(row["ISTYPE"]))
            {
                case 0: // customer

                    strFile_RDLC = "\\PRINTS\\rptDebtSumValidation_Cus.rdlc";
                    break;
                case 1: // vendor
                    strFile_RDLC = "\\PRINTS\\rptDebtSumValidation_Cus.rdlc";
                    break;
            }
            try
            {

                ReportDataSource dsData = new ReportDataSource();
                dsData.Name = "dsDetail";
                dsData.Value = dtbValidation;
                PRINTS.frmPrints frm = new PRINTS.frmPrints();
                frm.reportParameters = listParams.ToArray();
                frm.reportDataSource = dsData;
                frm.strFileRdlc = strFile_RDLC;
                //frm.TopLevel = true;
                frm.Show();

            }
            catch (Exception ex)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, ex.Message);
            }
            finally
            {
                mnuItemDebtReport.Enabled = true;
            }
        }
    }
}
