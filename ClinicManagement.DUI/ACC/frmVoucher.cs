using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ClinicManagement.DA.MD;

namespace ClinicManagement.DUI.ACC
{
    public partial class frmVoucher : DevExpress.XtraEditors.XtraForm
    {
        public int bolIsSpend = 1; //1 - Phiếu thu ; -1 Phiếu chi
        public string voucherID = string.Empty;
        public bool bolIsReloadPage = false;
        public ClinicManagement.BO.PM.OutputVoucher outputVoucher = null;
        public ClinicManagement.BO.PM.InputVoucher inputVoucher = null;

        private bool bolIsUpdated = false;
        private int intCustomerID = 0;

        private ClinicManagement.BO.ACC.Voucher objVoucher = null;
        Library.WebCore.ResultMessage objResultMessage = null;
        List<BO.ACC.VoucherDetail> lstVoucherDetail = new List<BO.ACC.VoucherDetail>();

        public frmVoucher()
        {
            InitializeComponent();
        }

        private void frmVoucher_Load(object sender, EventArgs e)
        {
            InitControl();
            if (!string.IsNullOrEmpty(voucherID))
            {
                LoadVoucherInfo(voucherID);
            }
            else
            {
                comboPaymentMethod.SelectedItem = "TM"; 
                dateVoucherDate.EditValue = DateTime.Now;
            }
            if (!bolIsUpdated & outputVoucher != null)
            {
                ucStore.StoreID = outputVoucher.StoreID;
                DataRow[] rows = Globals.OutputTypeCache.Select("OUTPUTTYPEID = " + outputVoucher.OutputTypeID.ToString());
                if (rows.Length > 0)
                    ucVoucherType.VoucherTypeID = Convert.ToInt32(rows[0]["VOUCHERTYPEID"]);
                intCustomerID = outputVoucher.CustomerID;
                textPayer.Text = outputVoucher.CustomerName;
                textAddress.Text = outputVoucher.CustomerAddress;
                textDocument.Text = string.Format("Phiếu số: {0} Ngày {1}", outputVoucher.OutputVoucherID.Trim(), outputVoucher.OutputDate.ToString("dd/MM/yyyy"));
                vndAmount.EditValue = outputVoucher.TotalAmount - outputVoucher.PaidOff;
                textPayFor.Text = "Thu tiền hàng";
                if (Convert.ToBoolean(rows[0]["ISSALE"])) // XUẤT BÁN
                    textPayFor.Text = "Thu tiền hàng";
                else if (Convert.ToBoolean(rows[0]["ISPROMOTION"])) // Xxuất khuyến mãi
                    textPayFor.Text = "Thu tiền hàng khuyến mãi";
                else if (Convert.ToBoolean(rows[0]["ISRETURN"])) // xuất trả
                    textPayFor.Text = "Thu tiền hàng trả lại nhà cung cấp";
                else if (Convert.ToBoolean(rows[0]["ISSTORECHANGE"])) // xuất chuyển
                    textPayFor.Text = string.Empty;
                else if (Convert.ToBoolean(rows[0]["ISADJUSTED"])) //xuất dieu chỉnh
                    textPayFor.Text = string.Empty;
            }
            else if (!bolIsUpdated & inputVoucher != null)
            {
                ucStore.StoreID = inputVoucher.StoreID;
                DataRow[] rows = Globals.InputTypeCache.Select("INPUTTYPEID = " + inputVoucher.InputTypeID.ToString());
                if (rows.Length > 0)
                    ucVoucherType.VoucherTypeID = Convert.ToInt32(rows[0]["VOUCHERTYPEID"]);
                intCustomerID = inputVoucher.CustomerID;
                textPayer.Text = inputVoucher.CustomerName;
                textAddress.Text = inputVoucher.CustomerAddress;
                textDocument.Text = string.Format("Phiếu số: {0} Ngày {1}", inputVoucher.InputVoucherID.Trim(), inputVoucher.InputDate.ToString("dd/MM/yyyy"));
                vndAmount.EditValue = inputVoucher.TotalAmount - inputVoucher.PaidOff;
                textPayFor.Text = "Chi trả tiền hàng";
                if (Convert.ToBoolean(rows[0]["ISINPUTNEW"])) // phieu nhập kho tu nha cung cap
                    textPayFor.Text = "Chi trả tiền hàng";
                else if (Convert.ToBoolean(rows[0]["ISRETURN"])) // nhập trả 
                    textPayFor.Text = "Chi tiền khách trả lại hàng";
                else if (Convert.ToBoolean(rows[0]["ISSTORECHANGE"])) // nhập chuyển kho
                    textPayFor.Text = string.Empty;
                else if (Convert.ToBoolean(rows[0]["ISPROMOTION"])) // nhập hàng khuyến mãi
                    textPayFor.Text = "Chi tiền hàng khuyến mãi";
                else if (Convert.ToBoolean(rows[0]["ISADJUSTED"])) // nhập dieu chỉnh
                    textPayFor.Text = string.Empty;
            }
        }

        private void InitControl()
        {
            ucStore.ValueChanged += UcStore_ValueChanged;
            if (bolIsSpend == 1)
            {
                this.Text = "Phiếu thu";
                labelPayer.Text = "Tên người nộp:";
                labelCashier.Text = "Người thu tiền:";
            }
            else
            {
                this.Text = "Phiếu chi";
                labelPayer.Text = "Tên người nhận:";
                labelCashier.Text = "Người chi tiền:";
            }
            objVoucher = null;
            ucVoucherType.InitControl(bolIsSpend, false);
            ucStore.InitControl(false, true);
            ucCashier.InitControl(false, false, false);
        }

        private void LoadVoucherInfo(string strVoucherID)
        {
            if (!string.IsNullOrEmpty(strVoucherID))
            {
                BO.ACC.Voucher voucher = null;
                objResultMessage = new DA.ACC.DA_Voucher().LoadInfo(ref voucher, strVoucherID);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    btnUpdate.Enabled = btnDelete.Enabled = buttonPrint.Enabled = false;
                }
                else if (voucher == null || voucher.IsSpend != bolIsSpend)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, string.Format("Phiếu {0} không tồn tại!", strVoucherID));
                }
                else
                {
                    voucherID = strVoucherID.Trim();
                    objVoucher = voucher;
                }
            }
            if (objVoucher != null)
            {
                bolIsUpdated = true;
                textVoucherID.Text = objVoucher.VoucherID;
                ucStore.StoreID = objVoucher.StoreID;
                ucVoucherType.VoucherTypeID = objVoucher.VoucherTypeID;
                dateVoucherDate.EditValue = objVoucher.VoucherDate;
                textPayer.Text = objVoucher.Payer;
                intCustomerID = objVoucher.CustomerID;
                textAddress.Text = objVoucher.Address;
                vndAmount.EditValue = objVoucher.Amount;
                textPayFor.Text = objVoucher.PayFor;
                textDocument.Text = objVoucher.Documents;

                textDebit.Text = objVoucher.DebitAccount;
                textCredit.Text = objVoucher.CreditAccount;
                textDescription.Text = objVoucher.Description;
                ucCashier.UserID = objVoucher.Cashier;
                textDirector.Text = objVoucher.ExecutiveDirector;
                textChiefAccountant.Text = objVoucher.ChiefAccountant;
                lstVoucherDetail = objVoucher.VoucherDetailList;
                textBookNo.Text = objVoucher.VoucherDate.Year.ToString();
                textSerialNumber.Text = objVoucher.SerialNo.ToString().PadLeft(5, '0');
                comboPaymentMethod.SelectedItem = objVoucher.PaymentMethod;
                lstVoucherDetail = objVoucher.VoucherDetailList;
                if (objVoucher.IsDeleted)
                {
                    labelReasonDeleted.Text = string.Format("- Hủy lúc: {0}\n- Lý do: {1}",
                        objVoucher.DeletedDate.Value.ToString("dd/MM/yyyy HH:mm"),
                        objVoucher.ReasonDeleted);
                    labelReasonDeleted.Visible = objVoucher.IsDeleted;
                }
                btnDelete.Enabled = btnUpdate.Enabled = buttonPrint.Enabled = chkViewPrint.Enabled = !objVoucher.IsDeleted;
                ucStore.Enabled = ucVoucherType.Enabled = false;

                if (bolIsSpend == 1)
                {
                    this.Text = "Phiếu thu";
                    labelPayer.Text = "Tên người nộp:";
                    labelCashier.Text = "Người thu tiền:";
                }
                else
                {
                    this.Text = "Phiếu chi";
                    labelPayer.Text = "Tên người nhận:";
                    labelCashier.Text = "Người chi tiền:";
                }
            }
            else
            {
                dateVoucherDate.EditValue = DateTime.Now;
            }
            textVoucherID.Focus();
        }
        
        private void UcStore_ValueChanged(object sender, EventArgs e)
        {
            if (ucStore.objStore != null)
            {
                textChiefAccountant.Text = ucStore.objStore.ChiefAccountantName;
                textDirector.Text = ucStore.objStore.ManagerName;
                ucCashier.StoreID = ucStore.StoreID;
                ucCashier.InitControl(false, false);
            }
        }

        private bool ValidData()
        {
            if (ucStore.StoreID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa kho/chi nhánh!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                ucStore.Focus();
                return false;
            }

            if (dateVoucherDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập ngày lập phiếu!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                textVoucherID.Focus();
                return false;
            }

            if (ucVoucherType.VoucherTypeID < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn loại phiếu!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                ucVoucherType.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textPayer.Text))
            {
                if (bolIsSpend == 1)
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên người nộp!");
                else
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên người nhận!");
                
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                textPayer.Focus();
                return false;
            }

            if (vndAmount.EditValue == null || Convert.ToDecimal(vndAmount.Text) <= 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Số tiền phải lớn hơn 0!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                vndAmount.Focus();
                return false;
            }

            //if (string.IsNullOrWhiteSpace(textPayFor.Text))
            //{
            //    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập lý do!");
            //    xtraTabControl1.SelectedTabPage = tabpageInfo;
            //    textPayFor.Focus();
            //    return false;
            //}

            if (vndAmount.EditValue == null || Convert.ToDecimal(vndAmount.EditValue) <= 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập số tiền!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                vndAmount.Focus();
                return false;
            }

            if (lstVoucherDetail != null && lstVoucherDetail.Where(r => string.IsNullOrEmpty(r.Content)).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Nội dung chi tiết không được bỏ trống!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                return false;
            }

            if (lstVoucherDetail != null && lstVoucherDetail.Where(r => r.Amount <= 0).Count() > 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Số tiền chi tiết phải lớn hơn 0!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                return false;
            }

            if (lstVoucherDetail != null && lstVoucherDetail.Count > 0 && lstVoucherDetail.Sum(r => r.Amount) != Convert.ToDecimal(vndAmount.EditValue))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Số tiền chi tiết phải bằng số tiền trên phiếu!");
                xtraTabControl1.SelectedTabPage = tabpageInfo;
                return false;
            }
            return true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnDelete.Enabled)
                return;
            if (!ValidData())
                return;
            if (!bolIsUpdated)
                objVoucher = new BO.ACC.Voucher();

            objVoucher.VoucherID = voucherID;
            objVoucher.IsSpend = bolIsSpend;
            objVoucher.VoucherTypeID = ucVoucherType.VoucherTypeID;
            objVoucher.StoreID = ucStore.StoreID;
            objVoucher.VoucherDate = Convert.ToDateTime(dateVoucherDate.EditValue);
            objVoucher.Payer = textPayer.Text.Trim();
            objVoucher.CustomerID = intCustomerID;
            objVoucher.PayerChar = Globals.BoDauTiengViet(textPayer.Text.Trim());
            objVoucher.Address = textAddress.Text.Trim();
            objVoucher.Amount = Convert.ToDecimal(vndAmount.EditValue);
            objVoucher.PayFor = textPayFor.Text;
            objVoucher.PayForChar = Globals.BoDauTiengViet(textPayFor.Text);
            objVoucher.PaymentMethod = comboPaymentMethod.SelectedItem.ToString();
            objVoucher.Documents = textDocument.Text.Trim();
            if (!string.IsNullOrEmpty(textDocument.Text.Trim()))
                objVoucher.InCluding = "01";
            else
                objVoucher.InCluding = string.Empty;
            if (outputVoucher != null)
                objVoucher.RelatedVoucherID = outputVoucher.OutputVoucherID;
            else if (inputVoucher != null)
                objVoucher.RelatedVoucherID = inputVoucher.InputVoucherID;
            objVoucher.DebitAccount = textDebit.Text;
            objVoucher.CreditAccount = textCredit.Text;

            objVoucher.Description = textDescription.Text;
            objVoucher.Cashier = ucCashier.UserID;
            objVoucher.ExecutiveDirector = textDirector.Text;
            objVoucher.ChiefAccountant = textChiefAccountant.Text;
            objVoucher.VoucherDetailList = lstVoucherDetail;

            string refvoucherID = string.Empty;

            if (bolIsUpdated)
            {
                objVoucher.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.ACC.DA_Voucher().Update(objVoucher);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
                textVoucherID.Text = objVoucher.VoucherID;
            }
            else
            {
                objVoucher.CreatedUser = Globals.Default.objLoginUser.UserID;
                
                objResultMessage = new ClinicManagement.DA.ACC.DA_Voucher().Insert(objVoucher, ref refvoucherID);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu phiếu thành công!");

            if (!string.IsNullOrEmpty(refvoucherID))
            {
                this.bolIsUpdated = true;
                this.voucherID = refvoucherID;
                LoadVoucherInfo(refvoucherID);
            }
            xtraTabControl1.SelectedTabPage = tabpageInfo;
            textVoucherID.Focus();
            textVoucherID.SelectAll();
        }

        private void frmVoucher_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void textVoucherID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        private void dteVoucherDate_EditValueChanged(object sender, EventArgs e)
        {
            if (dateVoucherDate.EditValue != null)
                textBookNo.Text = Convert.ToDateTime(dateVoucherDate.EditValue).Year.ToString();
            else
                textBookNo.Text = "";
        }

        private void BtnSearchCustomer_Click(object sender, EventArgs e)
        {
            ClinicManagement.DUI.SEARCH.frmCustomerSearch frm = new SEARCH.frmCustomerSearch();
            frm.strKeyWord = textPayer.Text;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.customer != null)
                {
                    BO.MD.Customer customer = frm.customer;
                    textPayer.Text = customer.CustomerName;
                    textAddress.Text = customer.CustomerAddress;
                    intCustomerID = customer.CustomerID;
                    decimal beginDebt = 0;
                    new DA_Customer().GetBeginDebt(ref beginDebt, DateTime.Now, intCustomerID);
                    vndBeginDebt.EditValue = beginDebt;
                    Caculator();
                    vndAmount.Focus();
                }
            }
        }

        public void Caculator()
        {
            decimal beginDebt = Convert.ToDecimal(vndBeginDebt.EditValue);
            decimal amount = Convert.ToDecimal(vndAmount.EditValue);
            if (amount > beginDebt)
                vndRemain.EditValue = 0;
            else
                vndRemain.EditValue = beginDebt - amount;
        }

       
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!btnDelete.Enabled)
                return;

            //SYSFORM.frmInputString frm = new SYSFORM.frmInputString();
            //frm.IsAllowEmpty = false;
            //frm.Text = "Lý do hủy phiếu";
            //frm.ShowDialog();
            //if (!string.IsNullOrEmpty(frm.ContentString))
            //{
            //    objVoucher.ReasonDeleted = frm.ContentString;
            //    objVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;
            //    objResultMessage = new ClinicManagement.DA.ACC.DA_Voucher().Delete(objVoucher);
            //    if (objResultMessage.IsError)
            //    {
            //        Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
            //        return;
            //    }
            //    bolIsReloadPage = true;
            //    Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy phiếu thành công!");
            //    this.DialogResult = DialogResult.OK;
            //}

            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy phiếu?", 1) == DialogResult.No)
            {
                return;
            }

            objVoucher.DeletedUser = Globals.Default.objLoginUser.UserID;
            objResultMessage = new ClinicManagement.DA.ACC.DA_Voucher().Delete(objVoucher);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Hủy phiếu thành công!");
            this.DialogResult = DialogResult.OK;
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (!buttonPrint.Enabled)
                return;
            if (objVoucher == null)
                return;


            if (chkViewPrint.Checked)
            {
                string reportPath = string.Empty;

                ClinicManagement.BO.MD.Report objReport = Globals.GetReportInfoFromCache(Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["ReportIDVoucher"]));
                if (objReport != null)
                {
                    reportPath = objReport.FileRDLC;
                }
                else
                    reportPath = "\\PRINTS\\rptVoucher_A5.rdlc";
                try
                {
                    PRINTS.frmPrints frm = new PRINTS.frmPrints();
                    frm.reportParameters = Globals.SetReportParameters(objVoucher);
                    frm.strFileRdlc = reportPath;
                    frm.Show();
                }
                catch (Exception ex)
                {
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, ex.Message);
                }
                finally
                {
                }
        }
            else
            {
                Globals.PrintVoucher(objVoucher);
            }
        }

        private void textVoucherID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textVoucherID.Text))
                LoadVoucherInfo(textVoucherID.Text.Trim());

        }

        private void textPayer_TextChanged(object sender, EventArgs e)
        {
            if (textPayer.Text.Trim() == "")
                intCustomerID = 0;
        }

        private void textPayer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrEmpty(textPayer.Text))
                {
                    BtnSearchCustomer_Click(null, null);
                }
            }
        }

        private void vndAmount_EditValueChanged(object sender, EventArgs e)
        {
            Caculator();
        }
    }
}
