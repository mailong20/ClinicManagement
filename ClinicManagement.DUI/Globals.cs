using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.IO;
using ClinicManagement.DA.MD;
using Library.AppCore.LoadControls;
using DevExpress.XtraEditors;
using GenCode128;

namespace ClinicManagement
{
    class Globals
    {
        private Globals() { }
        private static Globals _default = null;
        private ClinicManagement.BO.SYS.User _user;
        private ClinicManagement.BO.SYS.ConfigSystems _ConfigSystems;
        public static DataTable OutputTypeCache = null;
        public static DataTable InputTypeCache = null;
        public static DataTable VoucherTypeCache = null;
        public static DataTable StoreCache = null;
        public static DataTable VATTypeCache = null;
        public static DataTable UserStoreCache = null;
        public static DataTable UserCache = null;
        public static DataTable ReportCache = null;
        public static DataTable CustomerGroupCache = null;
        public static DataTable OutputStatusCache = null;
        public static bool bolViewInputPrice = false;
        public static bool bolViewSalePrice = false;
        
        public static List<BO.SYS.PermissionUser> permissionUsers = null;

        public ClinicManagement.BO.SYS.User objLoginUser
        {
            get { return _user; }
        }

        public ClinicManagement.BO.SYS.ConfigSystems objConfigSystems
        {
            get { return _ConfigSystems; }
        }

        public static void Create(ClinicManagement.BO.SYS.User user)
        {
            _default = new Globals();
            _default._user = user;
        }

        public static Globals Default
        {
            get
            {
                if (_default == null)
                {
                    throw new NotImplementedException();
                }
                return _default;
            }
        }

        #region "ENUM"
        public enum EDEBTVALIDATION
        {
            BEGIN_DEBT = 0,
            PRODUCT = 1,
            PRODUCT_OT = 2,
            AMOUNT = 3, // 2
            PRODUCT_RETURN = 4, // 3
            PRODUCT_RETURN_OT = 5,
            AMOUNT_RETURN = 6, // 4
            PAID = 7, // 5
            AMOUNT_PAID = 8 // 6
        }


        #endregion

        #region BỎ DẤU TIẾNG VIỆT
        public static string BoDauTiengViet(string accented)
        {
            if (string.IsNullOrWhiteSpace(accented))
                return "";
            Regex regex = new System.Text.RegularExpressions.Regex("\\p{IsCombiningDiacriticalMarks}+");
            accented = accented.Trim();
            string strFormD = accented.Normalize(NormalizationForm.FormD);
            return regex.Replace(strFormD, string.Empty).Replace("đ", "d").Replace("Đ", "D").ToLower();
        }
        #endregion

        #region CACHE
        public static void SaveSplitterPosition(SplitContainerControl split, int minValue = 400)
        {
            if (split.SplitterPosition < minValue)
                return;

            ClinicManagement.DUI.Properties.Settings.Default["ProductSplit"] = split.SplitterPosition;
            ClinicManagement.DUI.Properties.Settings.Default.Save();
        }

        public static string FormatDateToString(DateTime dateTime)
        {
            return string.Format("Ngày {0} tháng {1} năm {2}", dateTime.ToString("dd"), dateTime.ToString("MM"), dateTime.ToString("yyyy"));
        }

        public static BO.MD.Store GetStoreInfoFromCache(int intStoreID)
        {
            ClinicManagement.BO.MD.Store objStore = null;

            if (StoreCache != null)
            {
                DataRow[] rows = StoreCache.Select("STOREID = " + intStoreID.ToString());
                if (rows.Length > 0)
                {
                    objStore = new BO.MD.Store();
                    objStore.StoreID = Convert.ToInt32(rows[0]["STOREID"]);
                    objStore.StoreCode = Convert.ToString(rows[0]["STORECODE"]);
                    objStore.StoreName = Convert.ToString(rows[0]["STORENAME"]);
                    objStore.StoreShortName = Convert.ToString(rows[0]["STORESHORTNAME"]);
                    objStore.StoreNameChar = Convert.ToString(rows[0]["STORENAMECHAR"]);
                    objStore.StoreInfo = Convert.ToString(rows[0]["STOREINFO"]);
                    objStore.StorePhone = Convert.ToString(rows[0]["STOREPHONE"]);
                    objStore.Fax = Convert.ToString(rows[0]["FAX"]);
                    objStore.StoreAddress = Convert.ToString(rows[0]["STOREADDRESS"]);
                    objStore.Email = Convert.ToString(rows[0]["EMAIL"]);
                    objStore.Website = Convert.ToString(rows[0]["WEBSITE"]);
                    objStore.BankAccountID = Convert.ToString(rows[0]["BANKACCOUNTID"]);
                    objStore.BankName = Convert.ToString(rows[0]["BANKNAME"]);
                    objStore.ManagerName = Convert.ToString(rows[0]["MANAGERNAME"]);
                    objStore.ChiefAccountantName = Convert.ToString(rows[0]["CHIEFACCOUNTANTNAME"]);
                    objStore.SalesAccountant = Convert.ToString(rows[0]["SALESACCOUNTANT"]);
                    objStore.Storekeeper1 = Convert.ToString(rows[0]["STOREKEEPER1"]);
                    objStore.Storekeeper2 = Convert.ToString(rows[0]["STOREKEEPER2"]);
                    objStore.CompanyName = Convert.ToString(rows[0]["COMPANYNAME"]);
                    objStore.TaxID = Convert.ToString(rows[0]["TAXID"]);
                    objStore.InvoiceAddress = Convert.ToString(rows[0]["INVOICEADDRESS"]);
                    objStore.CompanyPhone = Convert.ToString(rows[0]["COMPANYPHONE"]);
                    objStore.IsActive = Convert.ToBoolean(rows[0]["ISACTIVE"]);
                    objStore.Logo = (byte[])rows[0]["LOGO"];
                }
            }

            return objStore;
        }

        public static BO.MD.Report GetReportInfoFromCache(int intReportID)
        {
            ClinicManagement.BO.MD.Report objReport = null;

            if (ReportCache != null)
            {
                DataRow[] rows = ReportCache.Select("REPORTID = " + intReportID.ToString());
                if (rows.Length > 0)
                {
                    objReport = new BO.MD.Report();
                    objReport.ReportID = Convert.ToInt32(rows[0]["REPORTID"]);
                    objReport.ReportName = Convert.ToString(rows[0]["REPORTNAME"]);
                    objReport.FileRDLC = Convert.ToString(rows[0]["FILERDLC"]);
                    objReport.PageSize = Convert.ToString(rows[0]["PAGESIZE"]);
                    objReport.PrinterName = Convert.ToString(rows[0]["PRINTERNAME"]);
                    objReport.Description = Convert.ToString(rows[0]["DESCRIPTION"]);
                    objReport.SizeWidth = Convert.ToDecimal(rows[0]["SIZEWIDTH"]);
                    objReport.SizeHeigth = Convert.ToDecimal(rows[0]["SIZEHEIGTH"]);
                    objReport.PixelWidth = Convert.ToDecimal(rows[0]["PIXELWIDTH"]);
                    objReport.IsActive = Convert.ToBoolean(rows[0]["ISACTIVE"]);
                    objReport.MarginTop = Convert.ToDecimal(rows[0]["MARGINTOP"]);
                    objReport.MarginBottom = Convert.ToDecimal(rows[0]["MARGINBOTTOM"]);
                    objReport.MarginLeft = Convert.ToDecimal(rows[0]["MARGINLEFT"]);
                    objReport.MarginRigth = Convert.ToDecimal(rows[0]["MARGINRIGTH"]);
                    objReport.Copies = Convert.ToInt32(rows[0]["COPIES"]);
                    objReport.Landscape = Convert.ToBoolean(rows[0]["LANDSCAPE"]);
                    
                }
            }
            return objReport;
        }

        
        public static void LoadDataCache()
        {
            try
            {
                new DA.SYS.DA_ConfigSystems().LoadInfo(ref _default._ConfigSystems, -1);

                object[] objKeyword1 = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty
                };
                new DA.MD.DA_OutputType().SearchData(ref OutputTypeCache, objKeyword1);
                new DA.MD.DA_InputType().SearchData(ref InputTypeCache, objKeyword1);

                object[] objKeyword2 = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty,
                "@IsSpend", 0
                };
                new DA.MD.DA_VoucherType().SearchData(ref VoucherTypeCache, objKeyword2);

                new DA.MD.DA_Report().SearchData(ref ReportCache, objKeyword1);

                object[] objKey = new object[]
                {
                    "@ISPERMISSION", false,
                    "@USERID", Globals.Default.objLoginUser.UserID
                };
                new ClinicManagement.DA.DA_SystemCore().Store_Cache(ref StoreCache, objKey);


                new DA.DA_SystemCore().ViewVatType_Cache(ref VATTypeCache);
                new DA.DA_SystemCore().SysUser_Cache(ref UserStoreCache, 0);
                new DA.DA_SystemCore().SysUser_Cache(ref UserCache, -1);
                new DA.DA_SystemCore().ViewOutputStatus_Cache(ref OutputStatusCache);

                object[] objKeyword = new object[] {
                    "@IsDeleted", 0,
                    "@IsActive", 1,
                    "@KeyWord", string.Empty
                };
                new ClinicManagement.DA.MD.DA_CustomerGroup().SearchData(ref CustomerGroupCache, objKeyword);

            } catch 
            { }
        }

        public static void PrintGrid(DevExpress.XtraGrid.GridControl grid)
        {
            // Check whether the GridControl can be printed.
            if (!grid.IsPrintingAvailable)
            {
                MessageBox.Show("The 'DevExpress.XtraPrinting' library is not found", "Error");
                return;
            }
            if (grid.Views[0].DataRowCount == 0)
                return;
            ((DevExpress.XtraGrid.Views.Grid.GridView)grid.Views[0]).OptionsPrint.AutoWidth = true;
            // Print.
            grid.ShowPrintPreview();
        }
        #endregion

        #region PERMISSION



        #endregion

        #region SET REPORT PARAMETERS

        public static ReportParameter[] SetReportParameters(BO.ACC.Voucher voucher)
        {
            var objStore = GetStoreInfoFromCache(voucher.StoreID);

            ReportParameter[] rptParams = new ReportParameter[]
            {
                new ReportParameter("CompanyName", objStore.CompanyName),
                new ReportParameter("CompanyInfo", objStore.StoreAddress),
                new ReportParameter("BookNo", voucher.VoucherDate.Year.ToString()),
                new ReportParameter("VoucherType", voucher.IsSpend == 1 ? "PHIẾU THU" : "PHIẾU CHI"),
                new ReportParameter("SerialNumber",voucher.VoucherID.Trim()), //  voucher.SerialNo.ToString().PadLeft(5, '0')),
                new ReportParameter("Debit", voucher.DebitAccount),
                new ReportParameter("Credit", voucher.CreditAccount),
                new ReportParameter("VoucherDate", FormatDateToString(voucher.VoucherDate)),
                new ReportParameter("Payer", voucher.Payer),
                new ReportParameter("Address", voucher.Address),
                new ReportParameter("Amount", voucher.Amount.ToString("N0")),
                new ReportParameter("PayFor", voucher.PayFor),
                new ReportParameter("AmountWord", ClinicManagement.DUI.SYSTEM.NumberToWord.ConvertNumberToWord(voucher.Amount)),
                new ReportParameter("Documents", voucher.Documents),
                new ReportParameter("InCluding", voucher.InCluding),
                new ReportParameter("Director", voucher.ExecutiveDirector),
                new ReportParameter("ChiefAccountant", voucher.ChiefAccountant),
                new ReportParameter("PayerType1", voucher.IsSpend == 1 ? "Người nộp tiền" : "Người nhận tiền"),
                new ReportParameter("PayerType2", voucher.IsSpend == 1 ? "Người thu tiền" : "Người chi tiền")
            };

            return rptParams;
        }

        public static ReportParameter[] SetReportParameters(BO.PM.OutputVoucher voucher)
        {
            var objStore = GetStoreInfoFromCache(voucher.StoreID);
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

            //BarcodeLib.Barcode barcode = new BarcodeLib.Barcode();
            //barcode.EncodedType = BarcodeLib.TYPE.EAN13;
            MemoryStream MS = new MemoryStream();
            Code128Rendering.MakeBarcodeImage(voucher.OutputVoucherID.Trim(), 2, true).Save(MS, System.Drawing.Imaging.ImageFormat.Png);
            string base64String = Convert.ToBase64String(MS.ToArray());

            var rptParams = new List<ReportParameter>
            {
                new ReportParameter("CompanyName", objStore.CompanyName),
                new ReportParameter("CompanyInfo", objStore.StoreInfo),
                new ReportParameter("ThankYouMessage", "多 Cám ơn Quý khách 謝"),
                //new ReportParameter("CompanyInfo", "Điện thoại: " + objStore.CompanyPhone
                //+ "\n" + objStore.InvoiceAddress
                //+ (!string.IsNullOrWhiteSpace(objStore.BankAccountID) ? "\nSố tài khoản: " + objStore.BankAccountID + " - " + objStore.BankName: "")),
                new ReportParameter("StoreShortName", objStore.StoreShortName),
                new ReportParameter("StoreAddress", objStore.StoreAddress),
                new ReportParameter("StorePhone", objStore.StorePhone),
                new ReportParameter("StoreEmail", objStore.Email),
                new ReportParameter("StoreWebsite", objStore.Website),
                new ReportParameter("StoreLogo", store_logo),

                //new ReportParameter("BankAccountID", objStore.BankAccountID),
                //new ReportParameter("BankName", objStore.BankName),
                //new ReportParameter("SalesAccountant", objStore.SalesAccountant),
                //new ReportParameter("ChiefAccountantName", objStore.ChiefAccountantName),
                //new ReportParameter("Storekeeper1", objStore.Storekeeper1),
                //new ReportParameter("Storekeeper2", objStore.Storekeeper2),

                new ReportParameter("VoucherType", voucher.OutputType == 1 ? "PHIẾU GIAO HÀNG" : voucher.OutputType == 3 ? "PHIẾU XUẤT TRẢ HÀNG" : "PHIẾU XUẤT KHO"),
                new ReportParameter("SerialNumber", voucher.OutputVoucherID.Trim()),
                new ReportParameter("VoucherDate", voucher.OutputDate.ToString()),
                new ReportParameter("VoucherDateShort", voucher.OutputDate.ToString("dd/MM/yyyy")),
                new ReportParameter("CreatedUserName", voucher.CreatedUserName),
                new ReportParameter("VoucherNo", voucher.VoucherNo),
                new ReportParameter("BarcodeVoucher", base64String),
                new ReportParameter("Description", voucher.Description),

                new ReportParameter("CustomerName", voucher.CustomerName),
                new ReportParameter("CustomerPhone", voucher.CustomerPhone),
                new ReportParameter("CustomerAddress", voucher.CustomerAddress),
                new ReportParameter("CustomerGroupCode", voucher.CustomerGroupCode)
            };

            // Thêm các param liên quan giá bán nếu cần
            if (Globals.bolViewSalePrice)
            {
                rptParams.AddRange(new ReportParameter[]
                {
                    new ReportParameter("DiscountPercent", voucher.DiscountPercent.ToString()),
                    new ReportParameter("VAT", voucher.VAT.ToString()),
                    new ReportParameter("Discount", voucher.Discount.ToString()),
                    new ReportParameter("Surcharge", voucher.Surcharge.ToString()),
                    new ReportParameter("VATAmount", voucher.VATAmount.ToString()),
                    new ReportParameter("DiscountAmount", voucher.DiscountAmount.ToString()),
                    new ReportParameter("CostTransfer", voucher.CostTransfer.ToString()),
                    new ReportParameter("PaymentFee", voucher.PaymentFee.ToString()),
                    new ReportParameter("Paid", voucher.Paid.ToString()),
                });

                //decimal beginDebt = 0;
                //if (voucher.OutputType == 1)
                //{
                //    new DA_Customer().GetBeginDebt(ref beginDebt, voucher.OutputDate, voucher.CustomerID);
                //}
                //decimal totalAmount = voucher.TotalAmount + beginDebt;
                rptParams.AddRange(new ReportParameter[]
                {
                    new ReportParameter("AmountWord", ClinicManagement.DUI.SYSTEM.NumberToWord.ConvertNumberToWord(voucher.TotalAmount)),
                    //new ReportParameter("BeginDebt", beginDebt.ToString()),
                    new ReportParameter("TotalAmount", voucher.TotalAmount.ToString()),
                    new ReportParameter("RemainingDebt", Math.Abs(voucher.TotalAmount - voucher.Paid).ToString()),
                    new ReportParameter("RemainingDebtWord", "Còn lại:")
                });
            }

            return rptParams.ToArray();
        }

        public static ReportParameter[] SetReportParameters(BO.PM.InputVoucher voucher)
        {
            var objStore = GetStoreInfoFromCache(voucher.StoreID);

            var rptParams = new List<ReportParameter>
            {
                new ReportParameter("CompanyName", objStore.CompanyName),
                new ReportParameter("CompanyInfo", objStore.StoreInfo),
                //new ReportParameter("CompanyInfo", "Điện thoại: " + objStore.CompanyPhone
                //+ "\n" + objStore.InvoiceAddress
                //+ (!string.IsNullOrWhiteSpace(objStore.BankAccountID) ? "\nSố tài khoản: " + objStore.BankAccountID + " - " + objStore.BankName: "")),
                new ReportParameter("VoucherType", voucher.IsReturn ? "PHIẾU TRẢ HÀNG" : "PHIẾU NHẬP KHO"),
                new ReportParameter("SerialNumber", voucher.InputVoucherID.Trim()),
                new ReportParameter("VoucherDate", FormatDateToString(voucher.InputDate)),
                new ReportParameter("VoucherDateShort", voucher.InputDate.ToString("dd/MM/yyyy HH:mm")),
                new ReportParameter("CustomerName", voucher.CustomerName),
                new ReportParameter("CustomerPhone", voucher.CustomerPhone),
                new ReportParameter("CustomerAddress", voucher.CustomerAddress),
                new ReportParameter("Description", voucher.Description),
                new ReportParameter("IsReturn", voucher.IsReturn.ToString()),
            };

            if (Globals.bolViewInputPrice)
            {
                rptParams.AddRange(new ReportParameter[]
                {
                    //new ReportParameter("AmountWord", ClinicManagement.DUI.SYSTEM.NumberToWord.ConvertNumberToWord(voucher.TotalAmount)),
                    new ReportParameter("DiscountPercent", voucher.DiscountPercent.ToString()),
                    new ReportParameter("VAT", voucher.VAT.ToString()),
                    new ReportParameter("Discount", voucher.Discount.ToString()),
                    new ReportParameter("Surcharge", voucher.Surcharge.ToString()),
                    new ReportParameter("VATAmount", voucher.VATAmount.ToString()),
                    new ReportParameter("DiscountAmount", voucher.DiscountAmount.ToString()),
                    //new ReportParameter("TotalAmount", voucher.TotalAmount.ToString()),
                    new ReportParameter("Paid", voucher.Paid.ToString()),
                    //new ReportParameter("RemainingDebt", Math.Abs(voucher.TotalAmount - voucher.Paid).ToString()),
                    //new ReportParameter("RemainingDebtWord", (voucher.Paid >= voucher.TotalAmount ? "Tiền thừa:" : "Công nợ:"))
                });

                //decimal beginDebt = 0;
                //new DA_Customer().GetBeginDebt(ref beginDebt, voucher.InputDate, voucher.CustomerID);
                if (voucher.IsReturn)
                {
                    // Trả hàng
                    //decimal totalAmount = voucher.TotalAmount;
                    rptParams.AddRange(new ReportParameter[]
                    {
                    
                        //new ReportParameter("BeginDebt", beginDebt.ToString()),
                        new ReportParameter("TotalAmount", voucher.TotalAmount.ToString()),
                        new ReportParameter("AmountWord", ClinicManagement.DUI.SYSTEM.NumberToWord.ConvertNumberToWord(voucher.TotalAmount)),
                        new ReportParameter("RemainingDebt", Math.Abs(voucher.TotalAmount + voucher.Paid).ToString()),
                        new ReportParameter("RemainingDebtWord", (voucher.Paid > 0 ? "Đã chi tiền mặt" : "Giảm công nợ"))
                    });
                }
                else
                {
                    decimal totalAmount = voucher.TotalAmount;
                    rptParams.AddRange(new ReportParameter[]
                    {
                        new ReportParameter("AmountWord", ClinicManagement.DUI.SYSTEM.NumberToWord.ConvertNumberToWord(totalAmount)),
                        //new ReportParameter("BeginDebt", beginDebt.ToString()),
                        new ReportParameter("TotalAmount", totalAmount.ToString()),
                        new ReportParameter("RemainingDebt", Math.Abs(totalAmount - voucher.Paid).ToString()),
                    });
                }

                
            }

            return rptParams.ToArray();
        }

        public static ReportParameter[] SetReportParameters(BO.PM.PurchaseOrder voucher)
        {
            var objStore = GetStoreInfoFromCache(voucher.StoreID);

            var rptParams = new List<ReportParameter>
            {
                new ReportParameter("CompanyName", objStore.CompanyName),
                new ReportParameter("CompanyInfo", objStore.StoreInfo),
                //new ReportParameter("CompanyInfo", "Điện thoại: " + objStore.CompanyPhone
                //+ "\n" + objStore.InvoiceAddress
                //+ (!string.IsNullOrWhiteSpace(objStore.BankAccountID) ? "\nSố tài khoản: " + objStore.BankAccountID + " - " + objStore.BankName: "")),
                new ReportParameter("VoucherType", "ĐƠN ĐẶT HÀNG"),
                new ReportParameter("SerialNumber", voucher.PurchaseOrderID.Trim()),
                new ReportParameter("VoucherDate", FormatDateToString(voucher.OrderDate)),
                new ReportParameter("VoucherDateShort", voucher.OrderDate.ToString("dd/MM/yyyy HH:mm")),
                new ReportParameter("CustomerName", voucher.CustomerName),
                new ReportParameter("CustomerPhone", voucher.CustomerPhone),
                new ReportParameter("CustomerAddress", voucher.CustomerAddress),
                new ReportParameter("Description", voucher.Description),
                
            };

            if (Globals.bolViewInputPrice)
            {
                rptParams.AddRange(new ReportParameter[]
                {
                    new ReportParameter("AmountWord", ClinicManagement.DUI.SYSTEM.NumberToWord.ConvertNumberToWord(voucher.TotalAmount)),
                    new ReportParameter("DiscountPercent", voucher.DiscountPercent.ToString()),
                    new ReportParameter("VAT", voucher.VAT.ToString()),
                    new ReportParameter("Discount", voucher.Discount.ToString()),
                    new ReportParameter("Surcharge", voucher.Surcharge.ToString()),
                    new ReportParameter("VATAmount", voucher.VATAmount.ToString()),
                    new ReportParameter("DiscountAmount", voucher.DiscountAmount.ToString()),
                    new ReportParameter("TotalAmount", voucher.TotalAmount.ToString()),
                    new ReportParameter("Paid", voucher.Paid.ToString()),
                    new ReportParameter("RemainingDebt", Math.Abs(voucher.TotalAmount - voucher.Paid).ToString()),
                    new ReportParameter("RemainingDebtWord", (voucher.Paid >= voucher.TotalAmount ? "Tiền thừa:" : "Công nợ:"))
                });
            }

            return rptParams.ToArray();
        }

        public static ReportParameter[] SetReportParameters(BO.SM.QuoteVoucher voucher)
        {
            var objStore = GetStoreInfoFromCache(voucher.StoreID);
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

            var rptParams = new List<ReportParameter>
            {
                new ReportParameter("CompanyName", objStore.CompanyName),
                new ReportParameter("StoreShortName", objStore.StoreShortName),
                new ReportParameter("StoreAddress", objStore.StoreAddress),
                new ReportParameter("StorePhone", objStore.StorePhone),
                new ReportParameter("StoreEmail", objStore.Email),
                new ReportParameter("StoreWebsite", objStore.Website),
                new ReportParameter("CompanyInfo", objStore.StoreInfo),
                //new ReportParameter("CompanyInfo", "Điện thoại: " + objStore.CompanyPhone 
                //+ "\n" + objStore.InvoiceAddress
                //+ (!string.IsNullOrWhiteSpace(objStore.BankAccountID) ? "\nSố tài khoản: " + objStore.BankAccountID + " - " + objStore.BankName: "")),
                new ReportParameter("StoreLogo", store_logo),

                new ReportParameter("VoucherType", "PHIẾU ĐẶT HÀNG"),
                new ReportParameter("SerialNumber", voucher.QuoteVoucherID.Trim()),
                new ReportParameter("VoucherDate", FormatDateToString(voucher.QuoteDate)),
                new ReportParameter("VoucherDateShort", voucher.QuoteDate.ToString("dd/MM/yyyy HH:mm")),

                new ReportParameter("CustomerName", voucher.CustomerName),
                new ReportParameter("CustomerPhone", voucher.CustomerPhone),
                new ReportParameter("CustomerAddress", voucher.CustomerAddress),
                new ReportParameter("CustomerTaxCode", voucher.CustomerTaxID),
                new ReportParameter("Description", voucher.Description),
                new ReportParameter("CreatedUserName", voucher.CreatedUserName)
            };

            if (Globals.bolViewInputPrice)
            {
                rptParams.AddRange(new ReportParameter[]
                {
                    new ReportParameter("AmountWord", ClinicManagement.DUI.SYSTEM.NumberToWord.ConvertNumberToWord(voucher.TotalAmount)),
                    new ReportParameter("DiscountPercent", voucher.DiscountPercent.ToString()),
                    new ReportParameter("VAT", voucher.VAT.ToString()),
                    new ReportParameter("Discount", voucher.Discount.ToString()),
                    new ReportParameter("Surcharge", voucher.Surcharge.ToString()),
                    new ReportParameter("VATAmount", voucher.VATAmount.ToString()),
                    new ReportParameter("DiscountAmount", voucher.DiscountAmount.ToString()),
                    new ReportParameter("TotalAmount", voucher.TotalAmount.ToString()),
                    new ReportParameter("Paid", voucher.Paid.ToString()),
                    new ReportParameter("RemainingDebt", Math.Abs(voucher.TotalAmount - voucher.Paid).ToString()),
                    new ReportParameter("RemainingDebtWord", (voucher.Paid >= voucher.TotalAmount ? "Tiền thừa:" : "Công nợ:")),
                });
            }

            return rptParams.ToArray();
        }

        public static ReportParameter[] SetReportParameters(int intStoreId, string voucherType, string reportDate)
        {
            var objStore = GetStoreInfoFromCache(intStoreId);
            //string store_logo = string.Empty;
            //try
            //{
            //    if (objStore.Logo != null)
            //    {
            //        store_logo = Convert.ToBase64String(objStore.Logo);
            //    }
            //}
            //catch
            //{ }

            var rptParams = new List<ReportParameter>
            {
                new ReportParameter("CompanyName", objStore.CompanyName),
                //new ReportParameter("StoreShortName", objStore.StoreShortName),
                //new ReportParameter("StoreAddress", objStore.StoreAddress),
                //new ReportParameter("StorePhone", objStore.StorePhone),
                //new ReportParameter("StoreEmail", objStore.Email),
                //new ReportParameter("StoreWebsite", objStore.Website),
                new ReportParameter("CompanyInfo", objStore.StoreInfo),
                //new ReportParameter("StoreLogo", store_logo),
                new ReportParameter("VoucherType", voucherType),
                new ReportParameter("ReportDate", reportDate),
                new ReportParameter("PrintDate", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")),
            };
            return rptParams.ToArray();
        }
        #endregion

        #region AUTO PRINT TO PRINTER
        public static void PrintVoucher(BO.ACC.Voucher objVoucher)
        {
            ClinicManagement.BO.MD.Report objReport = GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDVoucher"]));
            if (objReport != null)
            {
                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Application.StartupPath + objReport.FileRDLC;
                localReport.EnableExternalImages = true;
                localReport.SetParameters(SetReportParameters(objVoucher));

                int copies = objReport.Copies <= 0 ? 1 : objReport.Copies;
                for (int i = 0; i < copies; i++)
                {
                    DUI.PRINTS.PrintReport.PrintToPrinter(localReport, objReport);
                }
            }
        }

        public static void PrintVoucher(BO.PM.OutputVoucher objVoucher, string ReportID)
        {
            ClinicManagement.BO.MD.Report objReport = GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default[ReportID]));
            if (objReport != null)
            {
                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Application.StartupPath + objReport.FileRDLC;
                localReport.EnableExternalImages = true;
                localReport.SetParameters(SetReportParameters(objVoucher));

                ReportDataSource dsData = new ReportDataSource();
                dsData.Name = "dsDetail";
                var list = objVoucher.OutputVoucherDetailList.Where(r => r.IsDeleted == false).OrderBy(r => r.OrderIndex).ToList();
                if (!Globals.bolViewSalePrice)
                    list.ForEach(item => { item.SalePrice = 0; item.DiscountPercent = 0; item.VAT = 0; item.Discount = 0; });
                dsData.Value = list;

                localReport.DataSources.Clear();
                localReport.DataSources.Add(dsData);
                int copies = objReport.Copies <= 0 ? 1 : objReport.Copies;

                for (int i = 0; i < copies; i++)
                {
                    DUI.PRINTS.PrintReport.PrintToPrinter(localReport, objReport);
                }
            }
            else
                MessageBoxObject.MessagesWarning(null, "Chưa cấu hình mẫu in mặc định!");
        }

        public static void PrintVoucher(BO.PM.InputVoucher objVoucher)
        {
            ClinicManagement.BO.MD.Report objReport = GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDInputVoucher"]));
            
            if (objReport != null)
            {
                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Application.StartupPath + objReport.FileRDLC;
                localReport.EnableExternalImages = true;
                localReport.SetParameters(SetReportParameters(objVoucher));

                ReportDataSource dsData = new ReportDataSource();
                dsData.Name = "dsDetail";

                var list = objVoucher.InputVoucherDetailList.Where(r => r.IsDeleted == false).OrderBy(r => r.OrderIndex).ToList();
                if (!Globals.bolViewSalePrice)
                    list.ForEach(item => { item.InputPrice = 0; item.DiscountPercent = 0; item.VAT = 0;});
                dsData.Value = list;

                localReport.DataSources.Clear();
                localReport.DataSources.Add(dsData);

                int copies = objReport.Copies <= 0 ? 1 : objReport.Copies;

                for (int i = 0; i < copies; i++)
                {
                    DUI.PRINTS.PrintReport.PrintToPrinter(localReport, objReport);
                }
            }
            else
                MessageBoxObject.MessagesWarning(null, "Chưa cấu hình mẫu in mặc định!");
        }

        public static void PrintVoucher(BO.SM.QuoteVoucher objVoucher)
        {
            ClinicManagement.BO.MD.Report objReport = GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDQuoteVoucher"]));
            
            if (objReport != null)
            {
                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Application.StartupPath + objReport.FileRDLC;
                localReport.EnableExternalImages = true;
                localReport.SetParameters(SetReportParameters(objVoucher));

                ReportDataSource dsData = new ReportDataSource();
                dsData.Name = "dsDetail";

                var list = objVoucher.QuoteVoucherDetailList.Where(r => r.IsDeleted == false).ToList();
                if (!Globals.bolViewSalePrice)
                    list.ForEach(item => { item.SalePrice = 0; item.DiscountPercent = 0; item.VAT = 0; item.Discount = 0; });
                dsData.Value = list;

                localReport.DataSources.Clear();
                localReport.DataSources.Add(dsData);

                int copies = objReport.Copies <= 0 ? 1 : objReport.Copies;

                for (int i = 0; i < copies; i++)
                {
                    DUI.PRINTS.PrintReport.PrintToPrinter(localReport, objReport);
                }
            }
            else
                MessageBoxObject.MessagesWarning(null, "Chưa cấu hình mẫu in mặc định!");
        }

        public static void PrintVoucher(BO.PM.PurchaseOrder objVoucher)
        {
            ClinicManagement.BO.MD.Report objReport = GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDPurchaseOrder"]));

            if (objReport != null)
            {
                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Application.StartupPath + objReport.FileRDLC;
                localReport.EnableExternalImages = true;
                localReport.SetParameters(SetReportParameters(objVoucher));

                ReportDataSource dsData = new ReportDataSource();
                dsData.Name = "dsDetail";

                var list = objVoucher.PurchaseOrderDetailList.Where(r => r.IsDeleted == false).ToList();
                if (!Globals.bolViewInputPrice)
                    list.ForEach(item => { item.InputPrice = 0; item.DiscountPercent = 0; item.VAT = 0; });
                dsData.Value = list;

                localReport.DataSources.Clear();
                localReport.DataSources.Add(dsData);

                int copies = objReport.Copies <= 0 ? 1 : objReport.Copies;

                for (int i = 0; i < copies; i++)
                {
                    DUI.PRINTS.PrintReport.PrintToPrinter(localReport, objReport);
                }
            }
            else
                MessageBoxObject.MessagesWarning(null, "Chưa cấu hình mẫu in mặc định!");
        }

        public static void PrintBarCode(LocalReport localReport, int intReportID)
        {
            ClinicManagement.BO.MD.Report objReport = GetReportInfoFromCache(intReportID);
            if (objReport != null)
            {
                DUI.PRINTS.PrintReport.PrintToPrinter(localReport, objReport);
            }
        }
        #endregion

        #region PRICE
        public static decimal GetSalePrice(
            int productUnitId,
            int customerId,
            decimal quantity,
            int outputType,
            DateTime orderDate,
            decimal decSalePrice)
        {
            //if (customerId <= 0)
            //{
            //    // Không có khách → dùng giá mặc định
            //    return decSalePrice;
            //}

            DataTable dtPrice = null;

            var result = new DA_ProductUnit().GetPrice(
                ref dtPrice,
                productUnitId,
                customerId,
                quantity,
                outputType,
                orderDate
            );

            // Có giá theo PriceLevel
            if (dtPrice?.Rows.Count > 0 &&
                dtPrice.Rows[0]["SALEPRICE"] != DBNull.Value)
            {
                return Convert.ToDecimal(dtPrice.Rows[0]["SALEPRICE"]);
            }

            // Không có → fallback giá SALEPRICE
            return decSalePrice;
        }
        #endregion
    }
}
