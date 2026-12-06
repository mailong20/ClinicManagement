using ClinicManagement.BO.PM;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ClinicManagement.DA.PM
{
    public partial class DA_InputVoucher
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objInputVoucher">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref InputVoucher objInputVoucher, string strInputVoucherID = null, string strOutputVoucherId = null)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHER_SEL");
                objIData.AddParameter("@" + InputVoucher.colInputVoucherID, strInputVoucherID);
                objIData.AddParameter("@" + InputVoucher.colOutputVoucherID, strOutputVoucherId);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objInputVoucher == null)
                        objInputVoucher = new InputVoucher();
                    if (!Convert.IsDBNull(reader[InputVoucher.colInputVoucherID])) objInputVoucher.InputVoucherID = Convert.ToString(reader[InputVoucher.colInputVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colInputDate])) objInputVoucher.InputDate = Convert.ToDateTime(reader[InputVoucher.colInputDate]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colInputTypeID])) objInputVoucher.InputTypeID = Convert.ToInt32(reader[InputVoucher.colInputTypeID]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colCustomerID])) objInputVoucher.CustomerID = Convert.ToInt32(reader[InputVoucher.colCustomerID]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colCustomerName])) objInputVoucher.CustomerName = Convert.ToString(reader[InputVoucher.colCustomerName]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colCustomerPhone])) objInputVoucher.CustomerPhone = Convert.ToString(reader[InputVoucher.colCustomerPhone]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colCustomerAddress])) objInputVoucher.CustomerAddress = Convert.ToString(reader[InputVoucher.colCustomerAddress]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colDescription])) objInputVoucher.Description = Convert.ToString(reader[InputVoucher.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colCreatedUser])) objInputVoucher.CreatedUser = Convert.ToInt32(reader[InputVoucher.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colCreatedDate])) objInputVoucher.CreatedDate = Convert.ToDateTime(reader[InputVoucher.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colUpdatedUser])) objInputVoucher.UpdatedUser = Convert.ToInt32(reader[InputVoucher.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colUpdatedDate])) objInputVoucher.UpdatedDate = Convert.ToDateTime(reader[InputVoucher.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colIsDeleted])) objInputVoucher.IsDeleted = Convert.ToBoolean(reader[InputVoucher.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colDeletedUser])) objInputVoucher.DeletedUser = Convert.ToInt32(reader[InputVoucher.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colDeletedDate])) objInputVoucher.DeletedDate = Convert.ToDateTime(reader[InputVoucher.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colReasonDeleted])) objInputVoucher.ReasonDeleted = Convert.ToString(reader[InputVoucher.colReasonDeleted]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colOutputVoucherID])) objInputVoucher.OutputVoucherID = Convert.ToString(reader[InputVoucher.colOutputVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colStoreID])) objInputVoucher.StoreID = Convert.ToInt32(reader[InputVoucher.colStoreID]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colVATTypeID])) objInputVoucher.VATTypeID = Convert.ToInt32(reader[InputVoucher.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colVAT])) objInputVoucher.VAT = Convert.ToDecimal(reader[InputVoucher.colVAT]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colDiscountPercent])) objInputVoucher.DiscountPercent = Convert.ToDecimal(reader[InputVoucher.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colDiscount])) objInputVoucher.Discount = Convert.ToDecimal(reader[InputVoucher.colDiscount]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colSurcharge])) objInputVoucher.Surcharge = Convert.ToDecimal(reader[InputVoucher.colSurcharge]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colAmount])) objInputVoucher.Amount = Convert.ToDecimal(reader[InputVoucher.colAmount]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colDiscountAmount])) objInputVoucher.DiscountAmount = Convert.ToDecimal(reader[InputVoucher.colDiscountAmount]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colVATAmount])) objInputVoucher.VATAmount = Convert.ToDecimal(reader[InputVoucher.colVATAmount]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colTotalAmount])) objInputVoucher.TotalAmount = Convert.ToDecimal(reader[InputVoucher.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colPaid])) objInputVoucher.Paid = Convert.ToDecimal(reader[InputVoucher.colPaid]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colVoucherNo])) objInputVoucher.VoucherNo = Convert.ToString(reader[InputVoucher.colVoucherNo]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colPurchaseOrderID])) objInputVoucher.PurchaseOrderID = Convert.ToString(reader[InputVoucher.colPurchaseOrderID]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colPaidOff])) objInputVoucher.PaidOff = Convert.ToDecimal(reader[InputVoucher.colPaidOff]);
                    if (!Convert.IsDBNull(reader[InputVoucher.colPaymentMethod])) objInputVoucher.PaymentMethod = Convert.ToString(reader[InputVoucher.colPaymentMethod]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucher.colIsReturn])) objInputVoucher.IsReturn = Convert.ToBoolean(reader[InputVoucher.colIsReturn]);
                }

                if (objInputVoucher != null)
                {
                    List<InputVoucherDetail> _lstInputVoucherDetail = null;
                    object[] objKeyword = new object[]
                        {
                            "@InputVoucherID", objInputVoucher.InputVoucherID
                        };
                    new DA_InputVoucherDetail().SearchDataToList(objIData, ref _lstInputVoucherDetail, objKeyword);
                    objInputVoucher.InputVoucherDetailList = _lstInputVoucherDetail;
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin phiếu nhập hàng", objEx.ToString());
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
		/// <param name="objInputVoucher">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(InputVoucher objInputVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                string strInputVoucherID = string.Empty;
                Insert(objIData, objInputVoucher, ref strInputVoucherID);
                if (!string.IsNullOrEmpty(strInputVoucherID))
                {
                    objInputVoucher.InputVoucherID = strInputVoucherID;

                    // Lưu chi tiết phiếu nhập
                    if (objInputVoucher.InputVoucherDetailList != null && objInputVoucher.InputVoucherDetailList.Count() > 0)
                    {
                        foreach (InputVoucherDetail objInputVoucherDetail in objInputVoucher.InputVoucherDetailList)
                        {
                            objInputVoucherDetail.InputVoucherID = strInputVoucherID;
                            new DA_InputVoucherDetail().Insert(objIData, objInputVoucherDetail);
                        }
                    }

                    // Tạo phiếu chi tiền
                    if (objInputVoucher.ACCVoucher != null)
                    {
                        string strVoucherID = string.Empty;
                        objInputVoucher.ACCVoucher.Documents = string.Format("Phiếu số: {0} Ngày {1}", strInputVoucherID.Trim(), objInputVoucher.InputDate.ToString("dd/MM/yyyy"));
                        objInputVoucher.ACCVoucher.InCluding = "01";
                        objInputVoucher.ACCVoucher.RelatedVoucherID = strInputVoucherID.Trim();
                        new DA.ACC.DA_Voucher().Insert(objIData, objInputVoucher.ACCVoucher, ref strVoucherID);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin phiếu nhập hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_InputVoucher -> Insert", Globals.ModuleName);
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
        /// <param name="objInputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, InputVoucher objInputVoucher, ref string strInputVoucherID)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHER_ADD");
                objIData.AddParameter("@" + InputVoucher.colInputDate, objInputVoucher.InputDate);
                objIData.AddParameter("@" + InputVoucher.colInputTypeID, objInputVoucher.InputTypeID);
                objIData.AddParameter("@" + InputVoucher.colCustomerID, objInputVoucher.CustomerID);
                objIData.AddParameter("@" + InputVoucher.colCustomerName, objInputVoucher.CustomerName);
                objIData.AddParameter("@" + InputVoucher.colCustomerPhone, objInputVoucher.CustomerPhone);
                objIData.AddParameter("@" + InputVoucher.colCustomerAddress, objInputVoucher.CustomerAddress);
                objIData.AddParameter("@" + InputVoucher.colDescription, objInputVoucher.Description);
                objIData.AddParameter("@" + InputVoucher.colCreatedUser, objInputVoucher.CreatedUser);
                objIData.AddParameter("@" + InputVoucher.colOutputVoucherID, objInputVoucher.OutputVoucherID);
                objIData.AddParameter("@" + InputVoucher.colStoreID, objInputVoucher.StoreID);
                objIData.AddParameter("@" + InputVoucher.colVATTypeID, objInputVoucher.VATTypeID);
                objIData.AddParameter("@" + InputVoucher.colVAT, objInputVoucher.VAT);
                objIData.AddParameter("@" + InputVoucher.colDiscountPercent, objInputVoucher.DiscountPercent);
                objIData.AddParameter("@" + InputVoucher.colDiscount, objInputVoucher.Discount);
                objIData.AddParameter("@" + InputVoucher.colSurcharge, objInputVoucher.Surcharge);
                objIData.AddParameter("@" + InputVoucher.colAmount, objInputVoucher.Amount);
                objIData.AddParameter("@" + InputVoucher.colDiscountAmount, objInputVoucher.DiscountAmount);
                objIData.AddParameter("@" + InputVoucher.colVATAmount, objInputVoucher.VATAmount);
                objIData.AddParameter("@" + InputVoucher.colTotalAmount, objInputVoucher.TotalAmount);
                objIData.AddParameter("@" + InputVoucher.colPaid, objInputVoucher.Paid);
                objIData.AddParameter("@" + InputVoucher.colVoucherNo, objInputVoucher.VoucherNo);
                objIData.AddParameter("@" + InputVoucher.colPurchaseOrderID, objInputVoucher.PurchaseOrderID);

                strInputVoucherID = Convert.ToString(objIData.ExecStoreToString());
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
		/// <param name="objInputVoucher">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(InputVoucher objInputVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                Update(objIData, objInputVoucher);

                if (objInputVoucher.InputVoucherDetailList != null && objInputVoucher.InputVoucherDetailList.Count() > 0)
                {
                    foreach (InputVoucherDetail objInputVoucherDetail in objInputVoucher.InputVoucherDetailList)
                    {
                        if (string.IsNullOrWhiteSpace(objInputVoucherDetail.InputVoucherDetailID))
                        {
                            objInputVoucherDetail.InputVoucherID = objInputVoucher.InputVoucherID;
                            new DA_InputVoucherDetail().Insert(objIData, objInputVoucherDetail);
                        }
                        else if (objInputVoucherDetail.IsDeleted)
                            new DA_InputVoucherDetail().Delete(objIData, objInputVoucherDetail);
                        else
                            new DA_InputVoucherDetail().Update(objIData, objInputVoucherDetail);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin phiếu nhập hàng", objEx.ToString());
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
        /// <param name="objInputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, InputVoucher objInputVoucher)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHER_UPD");
                objIData.AddParameter("@" + InputVoucher.colInputVoucherID, objInputVoucher.InputVoucherID);
                objIData.AddParameter("@" + InputVoucher.colInputDate, objInputVoucher.InputDate);
                objIData.AddParameter("@" + InputVoucher.colInputTypeID, objInputVoucher.InputTypeID);
                objIData.AddParameter("@" + InputVoucher.colCustomerID, objInputVoucher.CustomerID);
                objIData.AddParameter("@" + InputVoucher.colCustomerName, objInputVoucher.CustomerName);
                objIData.AddParameter("@" + InputVoucher.colCustomerPhone, objInputVoucher.CustomerPhone);
                objIData.AddParameter("@" + InputVoucher.colCustomerAddress, objInputVoucher.CustomerAddress);
                objIData.AddParameter("@" + InputVoucher.colDescription, objInputVoucher.Description);
                objIData.AddParameter("@" + InputVoucher.colUpdatedUser, objInputVoucher.UpdatedUser);
                objIData.AddParameter("@" + InputVoucher.colOutputVoucherID, objInputVoucher.OutputVoucherID);
                objIData.AddParameter("@" + InputVoucher.colStoreID, objInputVoucher.StoreID);
                objIData.AddParameter("@" + InputVoucher.colVATTypeID, objInputVoucher.VATTypeID);
                objIData.AddParameter("@" + InputVoucher.colVAT, objInputVoucher.VAT);
                objIData.AddParameter("@" + InputVoucher.colDiscountPercent, objInputVoucher.DiscountPercent);
                objIData.AddParameter("@" + InputVoucher.colDiscount, objInputVoucher.Discount);
                objIData.AddParameter("@" + InputVoucher.colSurcharge, objInputVoucher.Surcharge);
                objIData.AddParameter("@" + InputVoucher.colAmount, objInputVoucher.Amount);
                objIData.AddParameter("@" + InputVoucher.colDiscountAmount, objInputVoucher.DiscountAmount);
                objIData.AddParameter("@" + InputVoucher.colVATAmount, objInputVoucher.VATAmount);
                objIData.AddParameter("@" + InputVoucher.colTotalAmount, objInputVoucher.TotalAmount);
                objIData.AddParameter("@" + InputVoucher.colPaid, objInputVoucher.Paid);
                objIData.AddParameter("@" + InputVoucher.colVoucherNo, objInputVoucher.VoucherNo);
                objIData.AddParameter("@" + InputVoucher.colPaymentMethod, objInputVoucher.PaymentMethod);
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
        /// <param name="objInputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(InputVoucher objInputVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objInputVoucher);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin phiếu nhập hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_InputVoucher -> Delete", Globals.ModuleName);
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
        /// <param name="objInputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, InputVoucher objInputVoucher)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHER_DEL");
                objIData.AddParameter("@" + InputVoucher.colInputVoucherID, objInputVoucher.InputVoucherID);
                objIData.AddParameter("@" + InputVoucher.colDeletedUser, objInputVoucher.DeletedUser);
                objIData.AddParameter("@" + InputVoucher.colReasonDeleted, objInputVoucher.ReasonDeleted);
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
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHER_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin phiếu nhập hàng", objEx.ToString());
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
