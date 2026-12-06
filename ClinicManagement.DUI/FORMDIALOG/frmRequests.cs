using System;
using System.Data;
using System.Windows.Forms;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmRequests : DevExpress.XtraEditors.XtraForm
    {
        private DataTable dtbUser = null;
        private DataTable dtbBank = null;
        public ClinicManagement.BO.ACC.Requests objRequests = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmRequests()
        {
            InitializeComponent();
            cboRequestStatus.ValueChanged += new EventHandler(cboRequestStatus_ValueChanged);
        }

        private void VisibleControl()
        {
            cboRequestStatus.Enabled = (Globals.Default.objLoginUser.Office == "KT" | Globals.Default.objLoginUser.Office == "QL");
            grpRequestReviewed.Enabled = (Globals.Default.objLoginUser.Office == "KT" | Globals.Default.objLoginUser.Office == "QL");
            if (objRequests != null)
            {
                grpRequestInfo.Enabled = objRequests.Status == "N";
                if (Globals.Default.objLoginUser.Office != "KT" & Globals.Default.objLoginUser.Office != "QL" & Globals.Default.objLoginUser.UserID != objRequests.RequestUser)
                    btnUpdate.Enabled = false;
            }
        }


        protected void cboRequestStatus_ValueChanged(object sender, EventArgs e)
        {
            grpRequestReviewed.Enabled = cboRequestStatus.StatusID != "N";
            if (cboRequestStatus.StatusID != "N")
            {
                textReviewedUser.Text = Globals.Default.objLoginUser.UserName + '-' + Globals.Default.objLoginUser.FullName;
                dateReviewedDate.EditValue = DateTime.Now;
            }
            else
            {
                textReviewedUser.Text = string.Empty;
                dateReviewedDate.EditValue = null;
            }
        }

        private void frmRequests_Load(object sender, EventArgs e)
        {
            InitControl();
            if (objRequests != null)
            {
                bolIsUpdated = true;
                textRequestID.Text = objRequests.RequestID.ToString();
                textRequestUser.Text = objRequests.RequestUserName;
                dateRequestDate.EditValue = objRequests.RequestDate;

                lkuBankID.EditValue = objRequests.BankID;
                textBankAccount.Text = objRequests.BankAccountName;
                textBankName.Text = objRequests.BankName;
                textAmount.EditValue = objRequests.Amount;

                cboRequestStatus.StatusID = objRequests.Status;

                if (objRequests.ReviewedDate != null)
                    dateReviewedDate.EditValue = Convert.ToDateTime(objRequests.ReviewedDate);
                if (objRequests.ReviewedUser > 0)
                    textReviewedUser.Text = objRequests.ReviewedUserName;
                textReviewedNote.Text = objRequests.ReviewedNote;
                textReAmount.EditValue = objRequests.TransfAmount;

                if (objRequests.TransfDate != null)
                    dateTransfDate.EditValue = Convert.ToDateTime(objRequests.TransfDate);
                if (objRequests.TransfUser > 0)
                    lkuTransfUser.EditValue = objRequests.TransfUser;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                textRequestUser.Text = Globals.Default.objLoginUser.UserName + '-' + Globals.Default.objLoginUser.FullName;
                dateRequestDate.EditValue = DateTime.Now;
                cboRequestStatus.Enabled = false;
                cboRequestStatus.StatusID = "N";
                grpRequestReviewed.Enabled = false;
            }

            VisibleControl();
        }

        private bool ValidData()
        {
            if (Convert.ToInt32(lkuBankID.EditValue) < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn số tài khoản!");
                lkuBankID.Focus();
                return false;
            }

            if (Convert.ToDecimal(textAmount.EditValue.ToString()) <= 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập số tiền!");
                textAmount.Focus();
                return false;
            }

            if (cboRequestStatus.StatusID != "N" && string.IsNullOrEmpty(textReviewedNote.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập ghi chú duyệt!");
                textReviewedNote.Focus();
                return false;
            }

            if (cboRequestStatus.StatusID == "A" && Convert.ToDecimal(textReAmount.EditValue.ToString()) <= 0)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập số tiền duyệt!");
                textReAmount.Focus();
                return false;
            }

            if (cboRequestStatus.StatusID == "A" && Convert.ToInt32(lkuTransfUser.EditValue) < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn người chuyển tiền!");
                lkuTransfUser.Focus();
                return false;
            }

            if (cboRequestStatus.StatusID == "A" && dateTransfDate.EditValue == null)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập ngày chuyển tiền!");
                dateTransfDate.Focus();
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
                objRequests = new BO.ACC.Requests();

            objRequests.Status = cboRequestStatus.StatusID;
            if (!bolIsUpdated | cboRequestStatus.StatusID == "N") // Add
            {
                objRequests.RequestDate = DateTime.Now;
                objRequests.RequestUser = Globals.Default.objLoginUser.UserID;
                objRequests.RequestUserName = Globals.Default.objLoginUser.FullName;
                objRequests.BankID = (int)lkuBankID.EditValue;
                objRequests.BankAccount = lkuBankID.Text;
                objRequests.BankAccountName = textBankAccount.Text.Trim();
                objRequests.BankName = textBankName.Text.Trim();
                objRequests.Amount = Convert.ToDecimal(textAmount.EditValue);
                
            }
            else
            {
                if (cboRequestStatus.StatusID != "N")
                {
                    if (objRequests.ReviewedUser == 0)
                    {
                        objRequests.ReviewedDate = DateTime.Now;
                        objRequests.ReviewedUser = Globals.Default.objLoginUser.UserID;
                        objRequests.ReviewedUserName = Globals.Default.objLoginUser.FullName;
                    }
                    objRequests.ReviewedNote = textReviewedNote.Text;
                }


                if (cboRequestStatus.StatusID == "A") // Approve
                {
                    objRequests.TransfUser = (int)lkuTransfUser.EditValue;
                    objRequests.TransfAmount = Convert.ToDecimal(textReAmount.EditValue);
                    if (dateTransfDate.EditValue != null)
                        objRequests.TransfDate = Convert.ToDateTime(dateTransfDate.EditValue);
                }
            }
            
            if (bolIsUpdated)
            {
                objRequests.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.ACC.DA_Requests().Update(objRequests);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objRequests.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.ACC.DA_Requests().Insert(objRequests);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu phiếu yêu cầu thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textRequestID.Focus();
                textRequestID.SelectAll();
            }
        }

        private void InitControl()
        {
            cboRequestStatus.IsLoad = true;

            if (dtbUser == null)
            {
                dtbUser = new DataTable();
                dtbUser.Columns.Add(new DataColumn("USERID", typeof(Int32)));
                dtbUser.Columns.Add(new DataColumn("USERNAME", typeof(String)));
                dtbUser.Columns.Add(new DataColumn("FULLNAME", typeof(String)));
            }
            else
                dtbUser.Clear();

            object[] objKeyword = new object[] {
                "@IsDeleted", 0,
                "@IsActive", 1,
                "@KeyWord", string.Empty
            };
            new DA.SYS.DA_User().SearchData(ref dtbUser, objKeyword);
            lkuTransfUser.Properties.DataSource = dtbUser;
            lkuTransfUser.Properties.ValueMember = "USERID";
            lkuTransfUser.Properties.DisplayMember = "FULLNAME";

            if (dtbBank == null)
            {
                dtbBank = new DataTable();
                dtbBank.Columns.Add(new DataColumn("BANKID", typeof(Int32)));
                dtbBank.Columns.Add(new DataColumn("BANKACCOUNT", typeof(String)));
                dtbBank.Columns.Add(new DataColumn("BANKACCOUNTNAME", typeof(String)));
                dtbBank.Columns.Add(new DataColumn("BANKNAME", typeof(String)));
            }
            else
                dtbBank.Clear();

            object[] objKeyword1 = new object[] {
                "@IsDeleted", 0,
                "@SALESUSERID", (objRequests != null? objRequests.RequestUser : Globals.Default.objLoginUser.UserID),
                "@IsActive", 1,
                "@KeyWord", string.Empty
            };
            new DA.MD.DA_BankAccount().SearchData(ref dtbBank, objKeyword1);
            lkuBankID.Properties.DataSource = dtbBank;
            lkuBankID.Properties.ValueMember = "BANKID";
            lkuBankID.Properties.DisplayMember = "BANKACCOUNT";
        }

        private void frmRequests_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void LkuBankID_EditValueChanged(object sender, EventArgs e)
        {
            int BankID = (int)lkuBankID.EditValue;
            if (dtbBank != null)
            {
                DataRow[] row = dtbBank.Select("BANKID = '" + BankID + "'");
                if (row.Length > 0)
                {
                    textBankAccount.Text = Convert.ToString(row[0]["BANKACCOUNTNAME"]);
                    textBankName.Text = Convert.ToString(row[0]["BANKNAME"]);
                }
            }
        }
    }
}
