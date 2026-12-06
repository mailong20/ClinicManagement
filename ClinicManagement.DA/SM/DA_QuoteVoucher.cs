using ClinicManagement.BO.SM;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ClinicManagement.DA.SM
{
    public partial class DA_QuoteVoucher
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objQuoteVoucher">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref QuoteVoucher objQuoteVoucher, string strQuoteVoucherID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHER_SEL");
                objIData.AddParameter("@" + QuoteVoucher.colQuoteVoucherID, strQuoteVoucherID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objQuoteVoucher == null)
                        objQuoteVoucher = new QuoteVoucher();
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colQuoteVoucherID])) objQuoteVoucher.QuoteVoucherID = Convert.ToString(reader[QuoteVoucher.colQuoteVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colQuoteDate])) objQuoteVoucher.QuoteDate = Convert.ToDateTime(reader[QuoteVoucher.colQuoteDate]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colCustomerID])) objQuoteVoucher.CustomerID = Convert.ToInt32(reader[QuoteVoucher.colCustomerID]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colCustomerName])) objQuoteVoucher.CustomerName = Convert.ToString(reader[QuoteVoucher.colCustomerName]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colCustomerPhone])) objQuoteVoucher.CustomerPhone = Convert.ToString(reader[QuoteVoucher.colCustomerPhone]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colCustomerAddress])) objQuoteVoucher.CustomerAddress = Convert.ToString(reader[QuoteVoucher.colCustomerAddress]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colDescription])) objQuoteVoucher.Description = Convert.ToString(reader[QuoteVoucher.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colCreatedUser])) objQuoteVoucher.CreatedUser = Convert.ToInt32(reader[QuoteVoucher.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colCreatedDate])) objQuoteVoucher.CreatedDate = Convert.ToDateTime(reader[QuoteVoucher.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colUpdatedUser])) objQuoteVoucher.UpdatedUser = Convert.ToInt32(reader[QuoteVoucher.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colUpdatedDate])) objQuoteVoucher.UpdatedDate = Convert.ToDateTime(reader[QuoteVoucher.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colIsDeleted])) objQuoteVoucher.IsDeleted = Convert.ToBoolean(reader[QuoteVoucher.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colDeletedUser])) objQuoteVoucher.DeletedUser = Convert.ToInt32(reader[QuoteVoucher.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colDeletedDate])) objQuoteVoucher.DeletedDate = Convert.ToDateTime(reader[QuoteVoucher.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colReasonDeleted])) objQuoteVoucher.ReasonDeleted = Convert.ToString(reader[QuoteVoucher.colReasonDeleted]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colQuoteVoucherID])) objQuoteVoucher.QuoteVoucherID = Convert.ToString(reader[QuoteVoucher.colQuoteVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colStoreID])) objQuoteVoucher.StoreID = Convert.ToInt32(reader[QuoteVoucher.colStoreID]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colVATTypeID])) objQuoteVoucher.VATTypeID = Convert.ToInt32(reader[QuoteVoucher.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colVAT])) objQuoteVoucher.VAT = Convert.ToDecimal(reader[QuoteVoucher.colVAT]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colDiscountPercent])) objQuoteVoucher.DiscountPercent = Convert.ToDecimal(reader[QuoteVoucher.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colDiscount])) objQuoteVoucher.Discount = Convert.ToDecimal(reader[QuoteVoucher.colDiscount]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colSurcharge])) objQuoteVoucher.Surcharge = Convert.ToDecimal(reader[QuoteVoucher.colSurcharge]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colAmount])) objQuoteVoucher.Amount = Convert.ToDecimal(reader[QuoteVoucher.colAmount]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colDiscountAmount])) objQuoteVoucher.DiscountAmount = Convert.ToDecimal(reader[QuoteVoucher.colDiscountAmount]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colVATAmount])) objQuoteVoucher.VATAmount = Convert.ToDecimal(reader[QuoteVoucher.colVATAmount]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colTotalAmount])) objQuoteVoucher.TotalAmount = Convert.ToDecimal(reader[QuoteVoucher.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colPaid])) objQuoteVoucher.Paid = Convert.ToDecimal(reader[QuoteVoucher.colPaid]);
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colCreatedUserName])) objQuoteVoucher.CreatedUserName = Convert.ToString(reader[QuoteVoucher.colCreatedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucher.colCustomerTaxID])) objQuoteVoucher.CustomerTaxID = Convert.ToString(reader[QuoteVoucher.colCustomerTaxID]).Trim();
                }

                if (objQuoteVoucher != null)
                {
                    List<QuoteVoucherDetail> _lstQuoteVoucherDetail = null;
                    object[] objKeyword = new object[]
                        {
                            "@QuoteVoucherID", objQuoteVoucher.QuoteVoucherID
                        };
                    new DA_QuoteVoucherDetail().SearchDataToList(objIData, ref _lstQuoteVoucherDetail, objKeyword);
                    objQuoteVoucher.QuoteVoucherDetailList = _lstQuoteVoucherDetail;
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin phiếu báo giá", objEx.ToString());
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
		/// <param name="objQuoteVoucher">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(QuoteVoucher objQuoteVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                string strQuoteVoucherID = string.Empty;
                //Lưu phiếu xuất
                Insert(objIData, objQuoteVoucher, ref strQuoteVoucherID);
                if (!string.IsNullOrEmpty(strQuoteVoucherID))
                {
                    objQuoteVoucher.QuoteVoucherID = strQuoteVoucherID;
                    
                    // Lưu chi tiết phiếu xuất
                    if (objQuoteVoucher.QuoteVoucherDetailList != null && objQuoteVoucher.QuoteVoucherDetailList.Count() > 0)
                    {
                        foreach (QuoteVoucherDetail objQuoteVoucherDetail in objQuoteVoucher.QuoteVoucherDetailList)
                        {
                            objQuoteVoucherDetail.QuoteVoucherID = strQuoteVoucherID;
                            new DA_QuoteVoucherDetail().Insert(objIData, objQuoteVoucherDetail);
                        }
                    }

                    // Tạo phiếu thu tiền
                    if (objQuoteVoucher.ACCVoucher != null)
                    {
                        string strVoucherID = string.Empty;
                        objQuoteVoucher.ACCVoucher.Documents = string.Format("Phiếu số: {0} Ngày {1}", strQuoteVoucherID.Trim(), objQuoteVoucher.QuoteDate.ToString("dd/MM/yyyy"));
                        objQuoteVoucher.ACCVoucher.InCluding = "01";
                        new DA.ACC.DA_Voucher().Insert(objIData, objQuoteVoucher.ACCVoucher, ref strVoucherID);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin phiếu báo giá", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_QuoteVoucher -> Insert", Globals.ModuleName);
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
        /// <param name="objQuoteVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, QuoteVoucher objQuoteVoucher, ref string strQuoteVoucherID)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHER_ADD");
                objIData.AddParameter("@" + QuoteVoucher.colQuoteDate, objQuoteVoucher.QuoteDate);
                objIData.AddParameter("@" + QuoteVoucher.colCustomerID, objQuoteVoucher.CustomerID);
                objIData.AddParameter("@" + QuoteVoucher.colCustomerName, objQuoteVoucher.CustomerName);
                objIData.AddParameter("@" + QuoteVoucher.colCustomerPhone, objQuoteVoucher.CustomerPhone);
                objIData.AddParameter("@" + QuoteVoucher.colCustomerAddress, objQuoteVoucher.CustomerAddress);
                objIData.AddParameter("@" + QuoteVoucher.colDescription, objQuoteVoucher.Description);
                objIData.AddParameter("@" + QuoteVoucher.colCreatedUser, objQuoteVoucher.CreatedUser);
                objIData.AddParameter("@" + QuoteVoucher.colStoreID, objQuoteVoucher.StoreID);
                objIData.AddParameter("@" + QuoteVoucher.colVATTypeID, objQuoteVoucher.VATTypeID);
                objIData.AddParameter("@" + QuoteVoucher.colVAT, objQuoteVoucher.VAT);
                objIData.AddParameter("@" + QuoteVoucher.colDiscountPercent, objQuoteVoucher.DiscountPercent);
                objIData.AddParameter("@" + QuoteVoucher.colDiscount, objQuoteVoucher.Discount);
                objIData.AddParameter("@" + QuoteVoucher.colSurcharge, objQuoteVoucher.Surcharge);
                objIData.AddParameter("@" + QuoteVoucher.colAmount, objQuoteVoucher.Amount);
                objIData.AddParameter("@" + QuoteVoucher.colDiscountAmount, objQuoteVoucher.DiscountAmount);
                objIData.AddParameter("@" + QuoteVoucher.colVATAmount, objQuoteVoucher.VATAmount);
                objIData.AddParameter("@" + QuoteVoucher.colTotalAmount, objQuoteVoucher.TotalAmount);
                objIData.AddParameter("@" + QuoteVoucher.colPaid, objQuoteVoucher.Paid);

                strQuoteVoucherID = Convert.ToString(objIData.ExecStoreToString());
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
		/// <param name="objQuoteVoucher">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(QuoteVoucher objQuoteVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                Update(objIData, objQuoteVoucher);

                if (objQuoteVoucher.QuoteVoucherDetailList != null && objQuoteVoucher.QuoteVoucherDetailList.Count() > 0)
                {
                    foreach (QuoteVoucherDetail objQuoteVoucherDetail in objQuoteVoucher.QuoteVoucherDetailList)
                    {
                        if (string.IsNullOrWhiteSpace(objQuoteVoucherDetail.QuoteVoucherDetailID))
                        {
                            objQuoteVoucherDetail.QuoteVoucherID = objQuoteVoucher.QuoteVoucherID;
                            new DA_QuoteVoucherDetail().Insert(objIData, objQuoteVoucherDetail);
                        }
                        else if (objQuoteVoucherDetail.IsDeleted)
                            new DA_QuoteVoucherDetail().Delete(objIData, objQuoteVoucherDetail);
                        else
                            new DA_QuoteVoucherDetail().Update(objIData, objQuoteVoucherDetail);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin phiếu báo giá", objEx.ToString());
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
        /// <param name="objQuoteVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, QuoteVoucher objQuoteVoucher)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHER_UPD");
                objIData.AddParameter("@" + QuoteVoucher.colQuoteVoucherID, objQuoteVoucher.QuoteVoucherID);
                objIData.AddParameter("@" + QuoteVoucher.colQuoteDate, objQuoteVoucher.QuoteDate);
                objIData.AddParameter("@" + QuoteVoucher.colCustomerID, objQuoteVoucher.CustomerID);
                objIData.AddParameter("@" + QuoteVoucher.colCustomerName, objQuoteVoucher.CustomerName);
                objIData.AddParameter("@" + QuoteVoucher.colCustomerPhone, objQuoteVoucher.CustomerPhone);
                objIData.AddParameter("@" + QuoteVoucher.colCustomerAddress, objQuoteVoucher.CustomerAddress);
                objIData.AddParameter("@" + QuoteVoucher.colDescription, objQuoteVoucher.Description);
                objIData.AddParameter("@" + QuoteVoucher.colUpdatedUser, objQuoteVoucher.UpdatedUser);
                objIData.AddParameter("@" + QuoteVoucher.colStoreID, objQuoteVoucher.StoreID);
                objIData.AddParameter("@" + QuoteVoucher.colVATTypeID, objQuoteVoucher.VATTypeID);
                objIData.AddParameter("@" + QuoteVoucher.colVAT, objQuoteVoucher.VAT);
                objIData.AddParameter("@" + QuoteVoucher.colDiscountPercent, objQuoteVoucher.DiscountPercent);
                objIData.AddParameter("@" + QuoteVoucher.colDiscount, objQuoteVoucher.Discount);
                objIData.AddParameter("@" + QuoteVoucher.colSurcharge, objQuoteVoucher.Surcharge);
                objIData.AddParameter("@" + QuoteVoucher.colAmount, objQuoteVoucher.Amount);
                objIData.AddParameter("@" + QuoteVoucher.colDiscountAmount, objQuoteVoucher.DiscountAmount);
                objIData.AddParameter("@" + QuoteVoucher.colVATAmount, objQuoteVoucher.VATAmount);
                objIData.AddParameter("@" + QuoteVoucher.colTotalAmount, objQuoteVoucher.TotalAmount);
                objIData.AddParameter("@" + QuoteVoucher.colPaid, objQuoteVoucher.Paid);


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
        /// <param name="objQuoteVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(QuoteVoucher objQuoteVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objQuoteVoucher);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin phiếu báo giá", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_QuoteVoucher -> Delete", Globals.ModuleName);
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
        /// <param name="objQuoteVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, QuoteVoucher objQuoteVoucher)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHER_DEL");
                objIData.AddParameter("@" + QuoteVoucher.colQuoteVoucherID, objQuoteVoucher.QuoteVoucherID);
                objIData.AddParameter("@" + QuoteVoucher.colDeletedUser, objQuoteVoucher.DeletedUser);
                objIData.AddParameter("@" + QuoteVoucher.colReasonDeleted, objQuoteVoucher.ReasonDeleted);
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
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHER_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin phiếu báo giá", objEx.ToString());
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
