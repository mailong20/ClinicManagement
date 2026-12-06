using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.LookAndFeel;
using Tulpep.NotificationWindow;
using System.Diagnostics;
using DevExpress.XtraBars;
using System.IO;
using System;
using System.Threading;
using DevExpress.XtraTab;

namespace ClinicManagement.DUI
{
    public partial class frmMain : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        Library.WebCore.ResultMessage objResultMessage = null;
        BO.SYS.Notification objNoti = null;
        private Thread thread;
        private int intTabpageIndex = 0;
        
        private DevExpress.XtraTab.XtraTabPage lastClosedTab = null;

        public frmMain()
        {
            InitializeComponent();
            
        }


        private void frmMain_Shown(object sender, EventArgs e)
        {
            this.Top = 1;
            if (!LogIn(true))
            {
                Application.Exit();
            }
            else
            {
                LoginSuccess();
            }
            UserLookAndFeel.Default.SetSkinStyle(ClinicManagement.DUI.Properties.Settings.Default["skinRibbonGalleryBarItemIndex"].ToString());
        }

        /// <summary>
        /// Login app
        /// </summary>

        #region SYSTEMS

        private bool LogIn(bool IsAutoLogin = true)
        {
            frmLoginForm frm = new frmLoginForm();
            frm.IsAutoLogin = IsAutoLogin;
            if (frm.ShowDialog() == DialogResult.OK)
            {
               //BarAndDockingController controller = new BarAndDockingController();
               // var ao = new AppearanceObject() { Font = new Font("Tahoma", 50) };
               // controller.AppearancesRibbon.Item.Assign(ao);
               // controller.AppearancesRibbon.ItemHovered.Assign(ao);
               // controller.AppearancesRibbon.ItemPressed.Assign(ao);
               // controller.AppearancesRibbon.ItemDisabled.Assign(ao);
               // controller.AppearancesRibbon.PageHeader.Assign(ao);
               // controller.AppearancesRibbon.PageGroupCaption.Assign(ao);
               // ribbonControl1.Controller = controller;
                return true;
            }
            else
                return false;
        }

        private void LoginSuccess()
        {
            splashWaiting.ShowWaitForm();
            Globals.LoadDataCache();
            intTabpageIndex = 0;
            SetPermission();
            ribMainMenu.Visible = true;
            timer1.Start();
            splashWaiting.CloseWaitForm();
            if (intTabpageIndex > 0)
                CreatedDashboard();
            labelLoginUser.Caption = Globals.Default.objLoginUser.UserName + " đang đăng nhập ...";
        }

        /// <summary>
        /// Tạo tabpage Dashboard
        /// </summary>
        private void CreatedDashboard()
        {
            MAIN.frmDashboard frm = new MAIN.frmDashboard();
            frm.Permission(Globals.permissionUsers, "frmDashboard");
            CreateTabPage(frm, "Tổng quan");
            intTabpageIndex = 1;
        }


        private void barItemReloadCache_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!barItemReloadCache.Enabled)
                return;
            barItemReloadCache.Enabled = false;
            splashWaiting.ShowWaitForm();
            Globals.LoadDataCache();
            splashWaiting.CloseWaitForm();
            barItemReloadCache.Enabled = true;
        }
        #endregion

        #region TABPAGE MANAGER
        private void mainTabControl_CloseButtonClick(object sender, EventArgs e)
        {
            DevExpress.XtraTab.ViewInfo.ClosePageButtonEventArgs arg = e as DevExpress.XtraTab.ViewInfo.ClosePageButtonEventArgs;
            var page = arg.Page as DevExpress.XtraTab.XtraTabPage;
            if (page.Text == "Tổng quan")
                return;
            if (page.Controls.Count > 0)
            {
                var form = page.Controls[0] as DevExpress.XtraEditors.XtraForm;
                form.Close();
            }
            lastClosedTab = page;
            mainTabControl.TabPages.Remove(arg.Page as DevExpress.XtraTab.XtraTabPage);
        }

       
        private void CreateTabPage(XtraForm form, string strCaption)
        {
            try
            {
                splashWaiting.ShowWaitForm();
                if (strCaption == "Bán hàng")
                {
                    if (mainTabControl.TabPages.Where(r => r.Text.StartsWith(strCaption)).Count() > 2)
                    {
                        mainTabControl.SelectedTabPage = mainTabControl.TabPages.Where(r => r.Text.StartsWith(strCaption)).First();
                        return;
                    }


                    if (mainTabControl.TabPages.Where(r => r.Text == strCaption + " - 01").Count() == 0)
                        strCaption = strCaption + " - 01";
                    else if (mainTabControl.TabPages.Where(r => r.Text == strCaption + " - 02").Count() == 0)
                        strCaption = strCaption + " - 02";
                    else if (mainTabControl.TabPages.Where(r => r.Text == strCaption + " - 03").Count() == 0)
                        strCaption = strCaption + " - 03";
                }
                else
                {
                    if (mainTabControl.TabPages.Where(r => r.Text == strCaption).Count() > 0)
                    {
                        for (int i = 0; i < mainTabControl.TabPages.Count; i++)
                        {
                            if (mainTabControl.TabPages[i].Text == strCaption)
                            {
                                mainTabControl.SelectedTabPage = mainTabControl.TabPages[i];
                                break;
                            }
                        }
                        return;
                    }
                }

                DevExpress.XtraTab.XtraTabPage tabPage = new DevExpress.XtraTab.XtraTabPage();
                tabPage.Name = Guid.NewGuid().ToString();
                tabPage.Text = strCaption;
                form.Name = Guid.NewGuid().ToString();
                form.Dock = DockStyle.Fill;
                form.TopLevel = false;
                form.Parent = tabPage;
                form.ShowIcon = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Tag = Globals.BoDauTiengViet(strCaption).Replace(" ", "-");
                tabPage.Appearance.Header.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                tabPage.Appearance.Header.Options.UseFont = true;
                mainTabControl.TabPages.Add(tabPage);
                mainTabControl.SelectedTabPage = tabPage;
                mainTabControl.TabPages.Move(mainTabControl.TabPages.Count, tabPage);
                form.Show();
                form.Focus();
            }
            finally {
                splashWaiting.CloseWaitForm();
            }
        }

        private void mainTabControl_MouseDown(object sender, MouseEventArgs e)
        {
            //if (e.Button == System.Windows.Forms.MouseButtons.Right)
            //{
            //    XtraTabHitInfo hi = mainTabControl.CalcHitInfo(e.Location);
            //    if (hi.HitTest == XtraTabHitTest.PageHeader)
            //    {
            //        foreach (DevExpress.XtraTab.XtraTabPage page in mainTabControl.TabPages)
            //            if (hi.Page != page)
            //            {
            //                //page.PageVisible = false;
            //                mainTabControl.TabPages.Remove(page);
            //            }
            //    }
            //}
        }
        #endregion

        #region HỆ THỐNG
        /// <summary>
        /// LogOut app
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogOut_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (mainTabControl.TabPages.Count > 0)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(this, "Bạn muốn đăng xuất khỏi chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;
            }
            ribMainMenu.Visible = false;
            mainTabControl.TabPages.Clear();
            Globals.bolViewInputPrice = Globals.bolViewSalePrice = false;
            labelLoginUser.Caption = "...";
            if (!LogIn(false))
            {
                Application.Exit();
            }
            else
            {
                LoginSuccess();
            }
        }

        /// <summary>
        /// Change password user
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnChangePassword_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FORMDIALOG.frmChangePassword frm = new FORMDIALOG.frmChangePassword();
            frm.ShowDialog();
        }

        private void skinRibbonGalleryBarItem1_GalleryItemClick(object sender, DevExpress.XtraBars.Ribbon.GalleryItemClickEventArgs e)
        {
            // Lưu cấu hình themes
            ClinicManagement.DUI.Properties.Settings.Default["skinRibbonGalleryBarItemIndex"] = e.Item.Caption;
            ClinicManagement.DUI.Properties.Settings.Default.Save();
        }

        private void BtnSetupPrinter_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnSetupPrinter.Enabled)
                return;
            SYSFORM.frmConfigReport frm = new SYSFORM.frmConfigReport();
            CreateTabPage(frm, "Cấu hình biểu mẫu, in ấn");
        }

        private void BtnConfigSystem_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnConfigSystem.Enabled)
                return;
            SYSFORM.frmConfigSystems frm = new SYSFORM.frmConfigSystems();
            frm.Permission(Globals.permissionUsers, "btnConfigSystem");
            CreateTabPage(frm, "Cấu hình hệ thống");
        }

        private void BtnNotificationManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnNotificationManager.Enabled)
                return;
            SYS.frmNotificationManager frm = new SYS.frmNotificationManager();
            CreateTabPage(frm, "Thông báo");
        }

        #endregion

        #region CHỨC NĂNG

        private void btnAppointment_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnAppointment.Enabled)
                return;

          //  CL.frmAppointmentManager frm = new CL.frmAppointmentManager();
           // CreateTabPage(frm, "Lịch hẹn");
        }


        private void btnSaleManager_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnSaleManager.Enabled)
                return;
            PM.frmOutputVoucherManager frm = new PM.frmOutputVoucherManager();
            frm.IsSaleForm = true;
            frm.Permission(Globals.permissionUsers, "btnOutputVoucherReport");
            CreateTabPage(frm, "Hóa đơn bán hàng");
        }

        
        private void btnSaleOrder_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }


        private void btnInVoucher_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnInVoucher.Enabled)
                return;
            ACC.frmVoucherManager frm = new ACC.frmVoucherManager();
            frm.IsSpend = 1;
            frm.Permission(Globals.permissionUsers, "btnInVoucher");
            CreateTabPage(frm, "Phiếu thu");
        }

        private void BtnOutVoucher_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnOutVoucher.Enabled)
                return;
            ACC.frmVoucherManager frm = new ACC.frmVoucherManager();
            frm.IsSpend = -1;
            frm.Permission(Globals.permissionUsers, "btnOutVoucher");
            CreateTabPage(frm, "Phiếu chi");
        }

        private void BtnInputVoucher_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnInputVoucher.Enabled)
                return;
            PM.frmInputVoucher frm = new PM.frmInputVoucher();
            CreateTabPage(frm, "Phiếu nhập kho");
        }

        private void btnInputVoucherReport_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnInputVoucherReport.Enabled)
                return;
            PM.frmInputVoucherManager frm = new PM.frmInputVoucherManager();
            frm.Permission(Globals.permissionUsers, "btnInputVoucherReport");
            CreateTabPage(frm, "Danh sách phiếu nhập");
        }

        private void btnInputVoucherDetail_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnInputVoucherDetail.Enabled)
                return;
            PM.frmInputVoucherDetailManager frm = new PM.frmInputVoucherDetailManager();
            CreateTabPage(frm, "Chi tiết phiếu nhập");
        }

        private void BtnOutputVoucher_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnOutputVoucher.Enabled)
                return;
            PM.frmOutputVoucher frm = new PM.frmOutputVoucher();
            CreateTabPage(frm, "Phiếu xuất kho");
        }
        private void btnOutputVoucherReport_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnOutputVoucherReport.Enabled)
                return;
            PM.frmOutputVoucherManager frm = new PM.frmOutputVoucherManager();
            frm.Permission(Globals.permissionUsers, "btnOutputVoucherReport");
            CreateTabPage(frm, "Danh sách phiếu xuất");
        }

        private void btnOutputVoucherDetail_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnOutputVoucherDetail.Enabled)
                return;
            PM.frmOutputVoucherDetailManager frm = new PM.frmOutputVoucherDetailManager();
            CreateTabPage(frm, "Chi tiết phiếu xuất");
        }
        private void btnInReturn_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnInReturn.Enabled)
                return;
            PM.frmInputVoucher frm = new PM.frmInputVoucher();
            frm.IsReturnForm = true;
            CreateTabPage(frm, "Nhập trả hàng");
        }

        private void btnOutReturn_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnInReturn.Enabled)
                return;
            PM.frmOutputVoucher frm = new PM.frmOutputVoucher();
            frm.IsReturnForm = true;
            CreateTabPage(frm, "Xuất trả hàng");
        }

        private void btnQuote_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnQuote.Enabled)
                return;
            SALE.frmQuoteVoucher frm = new SALE.frmQuoteVoucher();
            CreateTabPage(frm, "Đặt hàng");
        }

        //private void btnQuotationVoucherDetail_ItemClick(object sender, ItemClickEventArgs e)
        //{
        //    if (!btnQuotationVoucherDetail.Enabled)
        //        return;
        //    SALE.frmQuoteVoucherDetailManager frm = new SALE.frmQuoteVoucherDetailManager();
        //    CreateTabPage(frm, "Chi tiết báo giá");
        //}
        private void btnQuoteManager_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnQuoteManager.Enabled)
                return;
            SALE.frmQuoteVoucherManager frm = new SALE.frmQuoteVoucherManager();
            frm.Permission(Globals.permissionUsers, "btnQuoteManager");
            CreateTabPage(frm, "Phiếu đặt hàng");
        }

        private void btnPurchaseOrder_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnPurchaseOrder.Enabled)
                return;
            PM.frmPurchaseOrder frm = new PM.frmPurchaseOrder();
            CreateTabPage(frm, "Đặt hàng nhà cung cấp");
        }

        private void btnPurchaseOrderReport_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnPurchaseOrderReport.Enabled)
                return;
            PM.frmPurchaseOrderManager frm = new PM.frmPurchaseOrderManager();
            frm.Permission(Globals.permissionUsers, "btnPurchaseOrderReport");
            CreateTabPage(frm, "Phiếu đặt hàng ncc");
        }

        #endregion

        #region DANH MỤC

        private void btnUserManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnUserManager.Enabled)
                return;
            SYS.frmUserManager frm = new SYS.frmUserManager();
            frm.Permission(Globals.permissionUsers, "btnUserManager");
            CreateTabPage(frm, "Danh mục nhân viên");
        }

        private void BtnBankAccountManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnBankAccountManager.Enabled)
                return;
            MD.frmBankAccountManager frm = new MD.frmBankAccountManager();
            frm.Permission(Globals.permissionUsers, "btnBankAccountManager");
            CreateTabPage(frm, "Danh mục số tài khoản");
        }

        private void btnPromotionManager_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnPromotionManager.Enabled)
                return;
            MD.frmPromotionManager frm = new MD.frmPromotionManager();
            frm.Permission(Globals.permissionUsers, "btnPromotionManager");
            CreateTabPage(frm, "Chương trình khuyến mãi");
        }

        private void btnReportManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnReportManager.Enabled)
                return;
            MD.frmReportManager frm = new MD.frmReportManager();
            frm.Permission(Globals.permissionUsers, "btnReportManager");
            CreateTabPage(frm, "Danh mục biểu mẫu, in ấn");
        }

        private void btnCustomerManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnCustomerManager.Enabled)
                return;
            MD.frmCustomerManager frm = new MD.frmCustomerManager();
            frm.Permission(Globals.permissionUsers, "btnCustomerManager");
            CreateTabPage(frm, "Danh mục khách hàng");
        }

        private void btnQuantityUnitManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnQuantityUnitManager.Enabled)
                return;
            MD.frmQuantityUnitManager frm = new MD.frmQuantityUnitManager();
            frm.Permission(Globals.permissionUsers, "btnQuantityUnitManager");
            CreateTabPage(frm, "Danh mục đơn vị tính");

        }

        //private void btnPriceListManager_ItemClick(object sender, ItemClickEventArgs e)
        //{
        //    if (!btnPriceListManager.Enabled)
        //        return;
        //    MD.frmPriceListManager frm = new MD.frmPriceListManager();
        //    frm.Permission(Globals.permissionUsers, "btnPriceListManager");
        //    CreateTabPage(frm, "Bảng giá sản phẩm");
        //}

        private void btnStockManager_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnStockManager.Enabled)
                return;
            MD.frmCostPriceListManager frm = new MD.frmCostPriceListManager();
            frm.Permission(Globals.permissionUsers, "btnStockManager");
            CreateTabPage(frm, "Tồn kho sản phẩm");
        }

        private void btnInputTypeManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnInputTypeManager.Enabled)
                return;
            MD.frmInputTypeManager frm = new MD.frmInputTypeManager();
            frm.Permission(Globals.permissionUsers, "btnInputTypeManager");
            CreateTabPage(frm, "Hình thức nhập");
        }

        private void btnOutputTypeManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnOutputTypeManager.Enabled)
                return;
            MD.frmOutputTypeManager frm = new MD.frmOutputTypeManager();
            frm.Permission(Globals.permissionUsers, "btnOutputTypeManager");
            CreateTabPage(frm, "Hình thức xuất");
        }

        private void btnProductManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnProductManager.Enabled)
                return;
            MD.frmProductManager frm = new MD.frmProductManager();
            frm.Permission(Globals.permissionUsers, "btnProductManager");
            CreateTabPage(frm, "Danh mục sản phẩm");
        }
        private void btnStoreManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnStoreManager.Enabled)
                return;
            MD.frmStoreManager frm = new MD.frmStoreManager();
            frm.Permission(Globals.permissionUsers, "btnStoreManager");
            CreateTabPage(frm, "Danh mục kho");
        }

        private void BtnVoucherTypeManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnVoucherTypeManager.Enabled)
                return;
            MD.frmVoucherTypeManager frm = new MD.frmVoucherTypeManager();
            frm.Permission(Globals.permissionUsers, "btnVoucherTypeManager");
            CreateTabPage(frm, "Danh mục loại phiếu thu chi");
        }
        private void btnColorManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnColorManager.Enabled)
                return;
            MD.frmColorManager frm = new MD.frmColorManager();
            frm.Permission(Globals.permissionUsers, "btnColorManager");
            CreateTabPage(frm, "Danh mục màu sắc");
        }

        private void btnSizeManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnSizeManager.Enabled)
                return;
            MD.frmSizeManager frm = new MD.frmSizeManager();
            frm.Permission(Globals.permissionUsers, "btnSizeManager");
            CreateTabPage(frm, "Danh mục size");
        }

        private void BtnPrintBarCode_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnPrintBarCode.Enabled)
                return;
            SYSFORM.frmPrintBarCode frm = new SYSFORM.frmPrintBarCode();
            frm.Permission(Globals.permissionUsers, "btnPrintBarCode");
            CreateTabPage(frm, "In mã vạch");
        }


        private void BtnPermissionManager_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnPermissionManager.Enabled)
                return;
            SYS.frmPermissionUser frm = new SYS.frmPermissionUser();
            CreateTabPage(frm, "Phân quyền");
        }

        #endregion

        #region BÁO CÁO

        private void btnReportProfit_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnReportProfit.Enabled)
                return;
            REPORTS.REVENUE.frmProfitReport frm = new REPORTS.REVENUE.frmProfitReport();
            CreateTabPage(frm, "Báo cáo lợi nhuận");
        }
        private void btnReportRevenue_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnReportRevenue.Enabled)
                return;
            REPORTS.REVENUE.frmDailyReport frm = new REPORTS.REVENUE.frmDailyReport();
            CreateTabPage(frm, "Báo cáo doanh thu");
        }

        private void btnReportInputVoucher_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnReportInputVoucher.Enabled)
                return;
            REPORTS.STOCK.frmInStockReport frm = new REPORTS.STOCK.frmInStockReport();
            CreateTabPage(frm, "Báo cáo nhập hàng");  
        }


        private void btnCloseStock_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnCloseStock.Enabled)
                return;
            PM.frmClosingInventory frm = new PM.frmClosingInventory();
            frm.Permission(Globals.permissionUsers, "btnCloseStock");
            CreateTabPage(frm, "Chốt tồn kho");
        }

        private void btnReportOutputVoucher_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnReportOutputVoucher.Enabled)
                return;
            REPORTS.STOCK.frmOutStockReport frm = new REPORTS.STOCK.frmOutStockReport();
            CreateTabPage(frm, "Báo cáo xuất hàng");
        }

        private void btnReportStockCard_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnReportStockCard.Enabled)
                return;
            REPORTS.STOCK.frmStockCard frm = new REPORTS.STOCK.frmStockCard();
            CreateTabPage(frm, "Thẻ kho");
        }

        private void btnReportInStock_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnReportInStock.Enabled)
                return;
            REPORTS.STOCK.frmSummaryStockReport frm = new REPORTS.STOCK.frmSummaryStockReport();
            CreateTabPage(frm, "Báo cáo Nhập-Xuất-Tồn");
        }


        private void btnReportSummaryDebt_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnReportSummaryDebt.Enabled)
                return;
            REPORTS.DEBT.frmSummaryDebtReport frm = new REPORTS.DEBT.frmSummaryDebtReport();
            CreateTabPage(frm, "Báo cáo Công nợ");
        }

        private void btnReportSummaryVoucher_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnReportSummaryVoucher.Enabled)
                return;
            REPORTS.REVENUE.frmSummaryVoucherReport frm = new REPORTS.REVENUE.frmSummaryVoucherReport();
            CreateTabPage(frm, "Báo cáo Thu chi");
        }

        private void btnReportSalesOfStaff_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnReportSalesOfStaff.Enabled)
                return;
            REPORTS.SALES.frmSalesOfStaffReport frm = new REPORTS.SALES.frmSalesOfStaffReport();
            CreateTabPage(frm, "Doanh số nhân viên");
        }

        private void btnReportSalesOfCustomer_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnReportSalesOfCustomer.Enabled)
                return;
            REPORTS.SALES.frmSalesOfCustomerReport frm = new REPORTS.SALES.frmSalesOfCustomerReport();
            CreateTabPage(frm, "Doanh số khách hàng");
        }

        private void btnMoneyfundReport_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnMoneyfundReport.Enabled)
                return;
            REPORTS.CASHBOOK.frmCashBookReport frm = new REPORTS.CASHBOOK.frmCashBookReport();
            CreateTabPage(frm, "Báo cáo Quỹ tiền");
        }

        private void btnReportSalesOfProducts_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!btnReportSalesOfProducts.Enabled)
                return;
            REPORTS.SALES.frmSalesOfProductReport frm = new REPORTS.SALES.frmSalesOfProductReport();
            CreateTabPage(frm, "Doanh số sản phẩm");


        }
        #endregion

        #region TRỢ GIÚP
        private void BtnHelp_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Chức năng đang phát triển. Quay lại sau!");
        }

        private void BtnSupportTeamview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (File.Exists(@"C:\Program Files (x86)\TeamViewer\Teamviewer.exe"))
                    Process.Start(@"C:\Program Files (x86)\TeamViewer\Teamviewer.exe");
                else if (File.Exists(@"C:\Program Files\TeamViewer\Teamviewer.exe"))
                    Process.Start(@"C:\Program Files\TeamViewer\Teamviewer.exe");
            }
            catch
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Vui lòng tải và cài đặt Teamviewer vào máy. (https://www.teamviewer.com/)!");
            }
        }

        private void btnInfoApplication_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!btnInfoApplication.Enabled)
                return;
            HP.frmSoftwareInfo frm = new HP.frmSoftwareInfo();
            frm.ShowDialog();
        }




        #endregion

        #region SET PERMISSION
        private void LoadPermission(int intUserID)
        {
            object[] objKeyword = new object[] {
                "@UserID", intUserID
            };
            if (Globals.permissionUsers != null)
                Globals.permissionUsers.Clear();
            objResultMessage = new ClinicManagement.DA.SYS.DA_PermissionUser().GetPermissionUser(ref Globals.permissionUsers, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
            }
        }

        private void SetPermissionControl(BarItem ctrl, BO.SYS.PermissionUser permissionUser)
        {
            switch (permissionUser.Action)
            {
                case 0:
                    ctrl.Visibility = permissionUser.Active ? BarItemVisibility.Always : BarItemVisibility.Never;
                    break;
                case 1:
                    ctrl.Enabled = permissionUser.Active;
                    break;
            }
        }

        private void SetPermission()
        {
            try
            {
                LoadPermission(Globals.Default.objLoginUser.UserID);
                if (Globals.permissionUsers != null)
                {
                    foreach (var row in Globals.permissionUsers.Where(r => r.PermissionType == 0).ToList())
                    {
                        var rib_page = ribMainMenu.Pages.Where(r => r.Name == row.ControlName).FirstOrDefault();
                        if (rib_page != null)
                        {
                            rib_page.Visible = row.Active;
                            foreach (var row_group in Globals.permissionUsers.Where(r => r.ParentID == row.PermissionID && r.PermissionType == 1).ToList())
                            {
                                if (row_group.ControlName == "viewInputPrice")
                                    Globals.bolViewInputPrice = row_group.Active;
                                else if (row_group.ControlName == "viewSalePrice")
                                    Globals.bolViewSalePrice = row_group.Active;
                                var rib_page_group = rib_page.Groups.Where(r => r.Name == row_group.ControlName).FirstOrDefault();
                                if (rib_page_group != null)
                                    rib_page_group.Visible = row_group.Active;
                            }
                        }
                        else if (row.ControlName == "frmDashboard" && row.Active)
                            intTabpageIndex = 1;
                    }
                    var main_permissions = Globals.permissionUsers.Where(r => r.PermissionType == 2).ToList();
                    var list = ribMainMenu.Items.ToList();
                    foreach (var row in main_permissions)
                    {
                        if (row.ControlName == "btnSaleManager")
                        { 
                        }
                        BarItem ctrl = list.Where(r => r.Name == row.ControlName).FirstOrDefault();
                        if (ctrl != null)
                            SetPermissionControl(ctrl, row);
                    }
                }
            }
            catch { }
        }


        #endregion

        #region NOTIFICATION
        private void Timer1_Tick(object sender, EventArgs e)
        {
            // Tạo ra một Thread con, để chạy song song với Thread chính (main thread).
            if (thread == null || !thread.IsAlive)
            {
                thread = new Thread(new ThreadStart(() => { CreateNotification(); Completed(); }));
                thread.IsBackground = true;
                thread.Start();
            }
        }

        private void Completed()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)delegate () { Completed(); });
                return;
            }

            if (objNoti != null)
            {
                PopupNotifier popup = new PopupNotifier()
                {
                    TitleText = objNoti.TitleText,
                    ContentText = objNoti.ContentText,
                    Delay = 10000,
                    ShowCloseButton = true,
                    TitleFont = new Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
                    ContentFont = new Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
                    ImagePadding = new Padding(5, 5, 5, 5),
                    TitlePadding = new Padding(0, 5, 0, 0)
                };
                popup.Click += Popup_Click;
                popup.Close += Popup_Close;
                if (objNoti.NotiType == 0) // THÔNG BÁO - ICON CHUÔNG
                {
                    popup.Image = Properties.Resources.bell_32;
                    System.Media.SystemSounds.Hand.Play();
                }
                else if (objNoti.NotiType == 1) // THÔNG BÁO - ICON INFO
                {
                    popup.Image = Properties.Resources.Information32;
                    System.Media.SystemSounds.Asterisk.Play();
                }
                else if (objNoti.NotiType == 2) // CẢNH BÁO - ICON WARNING
                {
                    popup.Image = Properties.Resources.Warning_32;
                    System.Media.SystemSounds.Beep.Play();
                }
                //((System.Media.SystemSound)System.Media.SystemSounds.Beep).Play();
                //System.Media.SystemSounds.Beep.Play();
                popup.Popup();
            }
        }

        private void CreateNotification()
        {
            objNoti = null;
            objResultMessage = new DA.SYS.DA_Notification().Get(ref objNoti, Globals.Default.objLoginUser.UserID);
        }

        private void Popup_Close(object sender, EventArgs e)
        {
            if (objNoti != null)
            {
                objNoti.IsActive = false;
                objResultMessage = new DA.SYS.DA_Notification().Update(objNoti);
                if (objResultMessage.IsError)
                {
                    //Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                }
                else
                    objNoti = null;
            }
        }

        private void Popup_Click(object sender, EventArgs e)
        {
            if (objNoti != null)
            {
                BtnNotificationManager_ItemClick(null, null);
            }
        }









        #endregion

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void mainTabControl_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hitInfo = mainTabControl.CalcHitInfo(e.Location);
                string ht = hitInfo.HitTest.ToString();
                if (ht.Contains("Header")|| ht.Contains("None"))
                {
                    if (hitInfo.Page != null)
                        mainTabControl.SelectedTabPage = hitInfo.Page;
                    mnuCloseTab.Show(mainTabControl, e.Location);
                }
            }
        }

        private void miCloseOtherTabs_Click(object sender, EventArgs e)
        {
            int index = mainTabControl.SelectedTabPageIndex;

            // trái
            for (int i = index - 1; i > 0; i--)
                mainTabControl.TabPages.RemoveAt(i);

            // phải
            for (int i = mainTabControl.TabPages.Count - 1; i > index; i--)
                mainTabControl.TabPages.RemoveAt(i);
        }

        private void miCloseAllTabs_Click(object sender, EventArgs e)
        {
            for (int i = mainTabControl.TabPages.Count - 1; i > 0; i--)
            {
                mainTabControl.TabPages.RemoveAt(i);
            }
        }

        private void miCloseTabsToRight_Click(object sender, EventArgs e)
        {
            int index = mainTabControl.SelectedTabPageIndex;

            for (int i = mainTabControl.TabPages.Count - 1; i > index; i--)
            {
                mainTabControl.TabPages.RemoveAt(i);
            }
        }

        private void miCloseTabsToLeft_Click(object sender, EventArgs e)
        {
            int index = mainTabControl.SelectedTabPageIndex;

            for (int i = index - 1; i > 0; i--)
            {
                mainTabControl.TabPages.RemoveAt(i);
            }
        }

        private void miReopenClosedTab_Click(object sender, EventArgs e)
        {
            if (lastClosedTab != null)
            {
                string caption = lastClosedTab.Text;
                switch (caption)
                {
                    // ===== HỆ THỐNG =====
                    case "Cấu hình biểu mẫu, in ấn":
                        CreateTabPage(new SYSFORM.frmConfigReport(), caption);
                        break;

                    case "Cấu hình hệ thống":
                        CreateTabPage(new SYSFORM.frmConfigSystems(), caption);
                        break;

                    case "Thông báo":
                        CreateTabPage(new SYS.frmNotificationManager(), caption);
                        break;


                    // ===== CHỨC NĂNG =====
                    case "Hóa đơn bán hàng":
                        var saleManager = new PM.frmOutputVoucherManager();
                        saleManager.IsSaleForm = true;
                        saleManager.Permission(Globals.permissionUsers, "btnOutputVoucherReport");
                        CreateTabPage(saleManager, caption);
                        break;

                    case "Bán hàng":
                        var saleOrder = new PM.frmQuickSalesOrder();
                        saleOrder.IsSalesForm = true;
                        CreateTabPage(saleOrder, caption);
                        break;

                    case "Phiếu thu":
                        var inVoucher = new ACC.frmVoucherManager();
                        inVoucher.IsSpend = 1;
                        inVoucher.Permission(Globals.permissionUsers, "btnInVoucher");
                        CreateTabPage(inVoucher, caption);
                        break;

                    case "Phiếu chi":
                        var outVoucher = new ACC.frmVoucherManager();
                        outVoucher.IsSpend = -1;
                        outVoucher.Permission(Globals.permissionUsers, "btnOutVoucher");
                        CreateTabPage(outVoucher, caption);
                        break;

                    case "Phiếu nhập kho":
                        CreateTabPage(new PM.frmInputVoucher(), caption);
                        break;

                    case "Danh sách phiếu nhập":
                        var ivReport = new PM.frmInputVoucherManager();
                        ivReport.Permission(Globals.permissionUsers, "btnInputVoucherReport");
                        CreateTabPage(ivReport, caption);
                        break;

                    case "Chi tiết phiếu nhập":
                        CreateTabPage(new PM.frmInputVoucherDetailManager(), caption);
                        break;

                    case "Phiếu xuất kho":
                        CreateTabPage(new PM.frmOutputVoucher(), caption);
                        break;

                    case "Danh sách phiếu xuất":
                        var ovReport = new PM.frmOutputVoucherManager();
                        ovReport.Permission(Globals.permissionUsers, "btnOutputVoucherReport");
                        CreateTabPage(ovReport, caption);
                        break;

                    case "Chi tiết phiếu xuất":
                        CreateTabPage(new PM.frmOutputVoucherDetailManager(), caption);
                        break;

                    case "Nhập trả hàng":
                        var inReturn = new PM.frmInputVoucher();
                        inReturn.IsReturnForm = true;
                        CreateTabPage(inReturn, caption);
                        break;

                    case "Xuất trả hàng":
                        var outReturn = new PM.frmOutputVoucher();
                        outReturn.IsReturnForm = true;
                        CreateTabPage(outReturn, caption);
                        break;

                    case "Đặt hàng":
                        CreateTabPage(new SALE.frmQuoteVoucher(), caption);
                        break;

                    case "Phiếu đặt hàng":
                        var quoteMgr = new SALE.frmQuoteVoucherManager();
                        quoteMgr.Permission(Globals.permissionUsers, "btnQuoteManager");
                        CreateTabPage(quoteMgr, caption);
                        break;

                    case "Đặt hàng nhà cung cấp":
                        CreateTabPage(new PM.frmPurchaseOrder(), caption);
                        break;

                    case "Phiếu đặt hàng ncc":
                        var poMgr = new PM.frmPurchaseOrderManager();
                        poMgr.Permission(Globals.permissionUsers, "btnPurchaseOrderReport");
                        CreateTabPage(poMgr, caption);
                        break;


                    // ===== DANH MỤC =====
                    case "Danh mục nhân viên":
                        var userMgr = new SYS.frmUserManager();
                        userMgr.Permission(Globals.permissionUsers, "btnUserManager");
                        CreateTabPage(userMgr, caption);
                        break;

                    case "Danh mục số tài khoản":
                        var bankMgr = new MD.frmBankAccountManager();
                        bankMgr.Permission(Globals.permissionUsers, "btnBankAccountManager");
                        CreateTabPage(bankMgr, caption);
                        break;

                    case "Chương trình khuyến mãi":
                        var promoMgr = new MD.frmPromotionManager();
                        promoMgr.Permission(Globals.permissionUsers, "btnPromotionManager");
                        CreateTabPage(promoMgr, caption);
                        break;

                    case "Danh mục biểu mẫu, in ấn":
                        var reportMgr = new MD.frmReportManager();
                        reportMgr.Permission(Globals.permissionUsers, "btnReportManager");
                        CreateTabPage(reportMgr, caption);
                        break;

                    case "Danh mục khách hàng":
                        var customerMgr = new MD.frmCustomerManager();
                        customerMgr.Permission(Globals.permissionUsers, "btnCustomerManager");
                        CreateTabPage(customerMgr, caption);
                        break;

                    case "Danh mục đơn vị tính":
                        var unitMgr = new MD.frmQuantityUnitManager();
                        unitMgr.Permission(Globals.permissionUsers, "btnQuantityUnitManager");
                        CreateTabPage(unitMgr, caption);
                        break;

                    case "Tồn kho sản phẩm":
                        var stockMgr = new MD.frmCostPriceListManager();
                        stockMgr.Permission(Globals.permissionUsers, "btnStockManager");
                        CreateTabPage(stockMgr, caption);
                        break;

                    case "Hình thức nhập":
                        var inputTypeMgr = new MD.frmInputTypeManager();
                        inputTypeMgr.Permission(Globals.permissionUsers, "btnInputTypeManager");
                        CreateTabPage(inputTypeMgr, caption);
                        break;

                    case "Hình thức xuất":
                        var outputTypeMgr = new MD.frmOutputTypeManager();
                        outputTypeMgr.Permission(Globals.permissionUsers, "btnOutputTypeManager");
                        CreateTabPage(outputTypeMgr, caption);
                        break;

                    case "Danh mục sản phẩm":
                        var productMgr = new MD.frmProductManager();
                        productMgr.Permission(Globals.permissionUsers, "btnProductManager");
                        CreateTabPage(productMgr, caption);
                        break;

                    case "Danh mục kho/chi nhánh":
                        var storeMgr = new MD.frmStoreManager();
                        storeMgr.Permission(Globals.permissionUsers, "btnStoreManager");
                        CreateTabPage(storeMgr, caption);
                        break;

                    case "Danh mục loại phiếu thu chi":
                        var vTypeMgr = new MD.frmVoucherTypeManager();
                        vTypeMgr.Permission(Globals.permissionUsers, "btnVoucherTypeManager");
                        CreateTabPage(vTypeMgr, caption);
                        break;

                    case "Danh mục màu sắc":
                        var colorMgr = new MD.frmColorManager();
                        colorMgr.Permission(Globals.permissionUsers, "btnColorManager");
                        CreateTabPage(colorMgr, caption);
                        break;

                    case "Danh mục size/kích thước":
                        var sizeMgr = new MD.frmSizeManager();
                        sizeMgr.Permission(Globals.permissionUsers, "btnSizeManager");
                        CreateTabPage(sizeMgr, caption);
                        break;

                    case "In mã vạch":
                        var barcode = new SYSFORM.frmPrintBarCode();
                        barcode.Permission(Globals.permissionUsers, "btnPrintBarCode");
                        CreateTabPage(barcode, caption);
                        break;

                    case "Phân quyền":
                        CreateTabPage(new SYS.frmPermissionUser(), caption);
                        break;


                    // ===== BÁO CÁO =====
                    case "Báo cáo lợi nhuận":
                        CreateTabPage(new REPORTS.REVENUE.frmProfitReport(), caption);
                        break;

                    case "Báo cáo doanh thu":
                        CreateTabPage(new REPORTS.REVENUE.frmDailyReport(), caption);
                        break;

                    case "Báo cáo nhập hàng":
                        CreateTabPage(new REPORTS.STOCK.frmInStockReport(), caption);
                        break;

                    case "Chốt tồn kho":
                        var closeStock = new PM.frmClosingInventory();
                        closeStock.Permission(Globals.permissionUsers, "btnCloseStock");
                        CreateTabPage(closeStock, caption);
                        break;

                    case "Báo cáo xuất hàng":
                        CreateTabPage(new REPORTS.STOCK.frmOutStockReport(), caption);
                        break;

                    case "Thẻ kho":
                        CreateTabPage(new REPORTS.STOCK.frmStockCard(), caption);
                        break;

                    case "Báo cáo Nhập-Xuất-Tồn":
                        CreateTabPage(new REPORTS.STOCK.frmSummaryStockReport(), caption);
                        break;

                    case "Báo cáo Công nợ":
                        CreateTabPage(new REPORTS.DEBT.frmSummaryDebtReport(), caption);
                        break;

                    case "Báo cáo Thu chi":
                        CreateTabPage(new REPORTS.REVENUE.frmSummaryVoucherReport(), caption);
                        break;

                    case "Doanh số nhân viên":
                        CreateTabPage(new REPORTS.SALES.frmSalesOfStaffReport(), caption);
                        break;

                    case "Doanh số khách hàng":
                        CreateTabPage(new REPORTS.SALES.frmSalesOfCustomerReport(), caption);
                        break;

                    case "Báo cáo Quỹ tiền":
                        CreateTabPage(new REPORTS.CASHBOOK.frmCashBookReport(), caption);
                        break;

                    case "Doanh số sản phẩm":
                        CreateTabPage(new REPORTS.SALES.frmSalesOfProductReport(), caption);
                        break;


                    // ===== DEFAULT =====
                    default:
                        MessageBox.Show("Không tìm thấy màn hình tương ứng với: " + caption);
                        break;
                }
            }
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            ClearTempFolder();
            SaveLayouts();
        }

        private void SaveLayouts()
        {
            foreach (XtraTabPage tab in mainTabControl.TabPages)
            {
                var form = tab.Controls.OfType<XtraForm>().FirstOrDefault();
                if (form == null) continue;

                foreach (var grid in form.Controls
                                         .OfType<DevExpress.XtraGrid.GridControl>())
                {
                    var gridView = grid.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
                    if (gridView != null)
                    {
                        GridLayoutHelper.Save(form, gridView);
                    }
                }
            }
        }

        private static void ClearTempFolder()
        {
            string tempPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TEMP");

            if (!Directory.Exists(tempPath))
                return;

            try
            {
                foreach (string file in Directory.GetFiles(tempPath))
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch { /* bỏ qua file đang bị lock */ }
                }

                foreach (string dir in Directory.GetDirectories(tempPath))
                {
                    try
                    {
                        Directory.Delete(dir, true);
                    }
                    catch { }
                }
            }
            catch
            {
                // không throw để tránh crash lúc thoát
            }
        }
        
    }
}