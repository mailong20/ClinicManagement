using ClinicManagement.BO.ACC;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ClinicManagement.DA.ACC
{
    public partial class DA_Voucher
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objVoucher">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Voucher objVoucher, string strVoucherID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("CM_VOUCHER_SEL");
                objIData.AddParameter("@" + Voucher.colVoucherID, strVoucherID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objVoucher == null)
                        objVoucher = new Voucher();
                    if (!Convert.IsDBNull(reader[Voucher.colVoucherID])) objVoucher.VoucherID = Convert.ToString(reader[Voucher.colVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colVoucherTypeID])) objVoucher.VoucherTypeID = Convert.ToInt32(reader[Voucher.colVoucherTypeID]);
                    if (!Convert.IsDBNull(reader[Voucher.colSerialNo])) objVoucher.SerialNo = Convert.ToInt32(reader[Voucher.colSerialNo]);

                    if (!Convert.IsDBNull(reader[Voucher.colVoucherDate])) objVoucher.VoucherDate = Convert.ToDateTime(reader[Voucher.colVoucherDate]);
                    if (!Convert.IsDBNull(reader[Voucher.colStoreID])) objVoucher.StoreID = Convert.ToInt32(reader[Voucher.colStoreID]);
                    if (!Convert.IsDBNull(reader[Voucher.colPayer])) objVoucher.Payer = Convert.ToString(reader[Voucher.colPayer]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colPayerChar])) objVoucher.PayerChar = Convert.ToString(reader[Voucher.colPayerChar]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colIsSpend])) objVoucher.IsSpend = Convert.ToInt32(reader[Voucher.colIsSpend]);
                    if (!Convert.IsDBNull(reader[Voucher.colAddress])) objVoucher.Address = Convert.ToString(reader[Voucher.colAddress]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colPayFor])) objVoucher.PayFor = Convert.ToString(reader[Voucher.colPayFor]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colPayForChar])) objVoucher.PayForChar = Convert.ToString(reader[Voucher.colPayForChar]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colAmount])) objVoucher.Amount = Convert.ToDecimal(reader[Voucher.colAmount]);
                    if (!Convert.IsDBNull(reader[Voucher.colInCluding])) objVoucher.InCluding = Convert.ToString(reader[Voucher.colInCluding]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colDocuments])) objVoucher.Documents = Convert.ToString(reader[Voucher.colDocuments]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colDebitAccount])) objVoucher.DebitAccount = Convert.ToString(reader[Voucher.colDebitAccount]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colCreditAccount])) objVoucher.CreditAccount = Convert.ToString(reader[Voucher.colCreditAccount]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colExchangeRate])) objVoucher.ExchangeRate = Convert.ToString(reader[Voucher.colExchangeRate]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colConvertTo])) objVoucher.ConvertTo = Convert.ToString(reader[Voucher.colConvertTo]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colDescription])) objVoucher.Description = Convert.ToString(reader[Voucher.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colCustomerID])) objVoucher.CustomerID = Convert.ToInt32(reader[Voucher.colCustomerID]);
                    if (!Convert.IsDBNull(reader[Voucher.colCashier])) objVoucher.Cashier = Convert.ToInt32(reader[Voucher.colCashier]);
                    if (!Convert.IsDBNull(reader[Voucher.colCashierName])) objVoucher.CashierName = Convert.ToString(reader[Voucher.colCashierName]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colCreatedUser])) objVoucher.CreatedUser = Convert.ToInt32(reader[Voucher.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Voucher.colCreatedDate])) objVoucher.CreatedDate = Convert.ToDateTime(reader[Voucher.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Voucher.colUpdatedUser])) objVoucher.UpdatedUser = Convert.ToInt32(reader[Voucher.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Voucher.colUpdatedDate])) objVoucher.UpdatedDate = Convert.ToDateTime(reader[Voucher.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Voucher.colIsDeleted])) objVoucher.IsDeleted = Convert.ToBoolean(reader[Voucher.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Voucher.colDeletedUser])) objVoucher.DeletedUser = Convert.ToInt32(reader[Voucher.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Voucher.colDeletedDate])) objVoucher.DeletedDate = Convert.ToDateTime(reader[Voucher.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[Voucher.colReasonDeleted])) objVoucher.ReasonDeleted = Convert.ToString(reader[Voucher.colReasonDeleted]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colExecutiveDirector])) objVoucher.ExecutiveDirector = Convert.ToString(reader[Voucher.colExecutiveDirector]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colChiefAccountant])) objVoucher.ChiefAccountant = Convert.ToString(reader[Voucher.colChiefAccountant]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colRelatedVoucherID])) objVoucher.RelatedVoucherID = Convert.ToString(reader[Voucher.colRelatedVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[Voucher.colPaymentMethod])) objVoucher.PaymentMethod = Convert.ToString(reader[Voucher.colPaymentMethod]).Trim();
                    if (objVoucher != null)
                    {
                        List<VoucherDetail> _lstVoucherDetail = null;
                        object[] objKeyword = new object[] {
                            "@VOUCHERID", objVoucher.VoucherID
                        };
                        new DA_VoucherDetail().SearchDataToList(objIData, ref _lstVoucherDetail, objKeyword);
                        objVoucher.VoucherDetailList = _lstVoucherDetail;
                    }
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin phiếu", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        /// <summary>
		/// Thêm thông tin 
		/// </summary>
		/// <param name="objVoucher">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Voucher objVoucher, ref string voucherID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();
                Insert(objIData, objVoucher, ref voucherID);
                if (!string.IsNullOrEmpty(voucherID) && objVoucher.VoucherDetailList != null && objVoucher.VoucherDetailList.Count > 0)
                {
                    objVoucher.VoucherID = voucherID;
                    foreach (VoucherDetail detail in objVoucher.VoucherDetailList)
                    {
                        detail.VoucherID = voucherID;
                        detail.CreatedUser = objVoucher.CreatedUser;
                        new DA_VoucherDetail().Insert(objIData, detail);
                    }
                }
                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin phiếu", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Voucher -> Insert", Globals.ModuleName);
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }


        /// <summary>
        /// Thêm thông tin 
        /// </summary>
        /// <param name="objIData">Đối tượng Kết nối CSDL</param>
        /// <param name="objVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Voucher objVoucher, ref string strVoucherID)
        {
            try
            {
                objIData.CreateNewStoredProcedure("CM_VOUCHER_ADD");
                objIData.AddParameter("@" + Voucher.colVoucherDate, objVoucher.VoucherDate);
                objIData.AddParameter("@" + Voucher.colVoucherTypeID, objVoucher.VoucherTypeID);
                objIData.AddParameter("@" + Voucher.colStoreID, objVoucher.StoreID);
                objIData.AddParameter("@" + Voucher.colPayer, objVoucher.Payer);
                objIData.AddParameter("@" + Voucher.colPayerChar, objVoucher.PayerChar);
                objIData.AddParameter("@" + Voucher.colIsSpend, objVoucher.IsSpend);
                objIData.AddParameter("@" + Voucher.colAddress, objVoucher.Address);
                objIData.AddParameter("@" + Voucher.colPayFor, objVoucher.PayFor);
                objIData.AddParameter("@" + Voucher.colPayForChar, objVoucher.PayForChar);
                objIData.AddParameter("@" + Voucher.colAmount, objVoucher.Amount);
                objIData.AddParameter("@" + Voucher.colInCluding, objVoucher.InCluding);
                objIData.AddParameter("@" + Voucher.colDocuments, objVoucher.Documents);
                objIData.AddParameter("@" + Voucher.colDebitAccount, objVoucher.DebitAccount);
                objIData.AddParameter("@" + Voucher.colCreditAccount, objVoucher.CreditAccount);
                objIData.AddParameter("@" + Voucher.colExchangeRate, objVoucher.ExchangeRate);
                objIData.AddParameter("@" + Voucher.colConvertTo, objVoucher.ConvertTo);
                objIData.AddParameter("@" + Voucher.colDescription, objVoucher.Description);
                objIData.AddParameter("@" + Voucher.colCustomerID, objVoucher.CustomerID);
                objIData.AddParameter("@" + Voucher.colCashier, objVoucher.Cashier);
                objIData.AddParameter("@" + Voucher.colCreatedUser, objVoucher.CreatedUser);
                objIData.AddParameter("@" + Voucher.colExecutiveDirector, objVoucher.ExecutiveDirector);
                objIData.AddParameter("@" + Voucher.colChiefAccountant, objVoucher.ChiefAccountant);
                objIData.AddParameter("@" + Voucher.colRelatedVoucherID, objVoucher.RelatedVoucherID);
                objIData.AddParameter("@" + Voucher.colPaymentMethod, objVoucher.PaymentMethod);
                strVoucherID = Convert.ToString(objIData.ExecStoreToString());
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
		/// Cập nhật thông tin 
		/// </summary>
		/// <param name="objVoucher">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Voucher objVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                Update(objIData, objVoucher);

                if (objVoucher.VoucherDetailList != null && objVoucher.VoucherDetailList.Count() > 0)
                {
                    foreach (VoucherDetail detail in objVoucher.VoucherDetailList)
                    {
                        if (string.IsNullOrWhiteSpace(detail.VoucherDetailID))
                        {
                            detail.VoucherID = objVoucher.VoucherID;
                            new DA_VoucherDetail().Insert(objIData, detail);
                        }
                        else if (detail.IsDeleted)
                            new DA_VoucherDetail().Delete(objIData, detail);
                        else
                            new DA_VoucherDetail().Update(objIData, detail);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin phiếu", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }


        /// <summary>
        /// Cập nhật thông tin 
        /// </summary>
        /// <param name="objIData">Đối tượng Kết nối CSDL</param>
        /// <param name="objVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Voucher objVoucher)
        {
            try
            {
                objIData.CreateNewStoredProcedure("CM_VOUCHER_UPD");
                objIData.AddParameter("@" + Voucher.colVoucherID, objVoucher.VoucherID);
                objIData.AddParameter("@" + Voucher.colVoucherTypeID, objVoucher.VoucherTypeID);
                objIData.AddParameter("@" + Voucher.colVoucherDate, objVoucher.VoucherDate);
                objIData.AddParameter("@" + Voucher.colStoreID, objVoucher.StoreID);
                objIData.AddParameter("@" + Voucher.colPayer, objVoucher.Payer);
                objIData.AddParameter("@" + Voucher.colPayerChar, objVoucher.PayerChar);
                objIData.AddParameter("@" + Voucher.colIsSpend, objVoucher.IsSpend);
                objIData.AddParameter("@" + Voucher.colAddress, objVoucher.Address);
                objIData.AddParameter("@" + Voucher.colPayFor, objVoucher.PayFor);
                objIData.AddParameter("@" + Voucher.colPayForChar, objVoucher.PayForChar);
                objIData.AddParameter("@" + Voucher.colAmount, objVoucher.Amount);
                objIData.AddParameter("@" + Voucher.colInCluding, objVoucher.InCluding);
                objIData.AddParameter("@" + Voucher.colDocuments, objVoucher.Documents);
                objIData.AddParameter("@" + Voucher.colDebitAccount, objVoucher.DebitAccount);
                objIData.AddParameter("@" + Voucher.colCreditAccount, objVoucher.CreditAccount);
                objIData.AddParameter("@" + Voucher.colExchangeRate, objVoucher.ExchangeRate);
                objIData.AddParameter("@" + Voucher.colConvertTo, objVoucher.ConvertTo);
                objIData.AddParameter("@" + Voucher.colDescription, objVoucher.Description);
                objIData.AddParameter("@" + Voucher.colCustomerID, objVoucher.CustomerID);
                objIData.AddParameter("@" + Voucher.colCashier, objVoucher.Cashier);
                objIData.AddParameter("@" + Voucher.colUpdatedUser, objVoucher.UpdatedUser);
                objIData.AddParameter("@" + Voucher.colExecutiveDirector, objVoucher.ExecutiveDirector);
                objIData.AddParameter("@" + Voucher.colChiefAccountant, objVoucher.ChiefAccountant);
                objIData.AddParameter("@" + Voucher.colRelatedVoucherID, objVoucher.RelatedVoucherID);
                objIData.AddParameter("@" + Voucher.colPaymentMethod, objVoucher.PaymentMethod);
                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }


        /// <summary>
        /// Xóa thông tin 
        /// </summary>
        /// <param name="objVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Voucher objVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objVoucher);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin phiếu", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Voucher -> Delete", Globals.ModuleName);
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }


        /// <summary>
        /// Xóa thông tin 
        /// </summary>
        /// <param name="objIData">Đối tượng Kết nối CSDL</param>
        /// <param name="objVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Voucher objVoucher)
        {
            try
            {
                objIData.CreateNewStoredProcedure("CM_VOUCHER_DEL");
                objIData.AddParameter("@" + Voucher.colVoucherID, objVoucher.VoucherID);
                objIData.AddParameter("@" + Voucher.colDeletedUser, objVoucher.DeletedUser);
                objIData.AddParameter("@" + Voucher.colReasonDeleted, objVoucher.ReasonDeleted);
                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
		/// Tìm kiếm thông tin 
		/// </summary>
		/// <param name="dtbData">Dữ liệu trả về</param>
		/// <param name="objKeywords">Điều kiện tìm kiếm truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage SearchData(ref DataTable dtbData, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("CM_VOUCHER_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin phiếu", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

    }
}
