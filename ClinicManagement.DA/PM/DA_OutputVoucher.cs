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
    public partial class DA_OutputVoucher
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objOutputVoucher">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref OutputVoucher objOutputVoucher, string strOutputVoucherID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHER_SEL");
                objIData.AddParameter("@" + OutputVoucher.colOutputVoucherID, strOutputVoucherID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objOutputVoucher == null)
                        objOutputVoucher = new OutputVoucher();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colOutputVoucherID])) objOutputVoucher.OutputVoucherID = Convert.ToString(reader[OutputVoucher.colOutputVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colOutputDate])) objOutputVoucher.OutputDate = Convert.ToDateTime(reader[OutputVoucher.colOutputDate]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colOutputTypeID])) objOutputVoucher.OutputTypeID = Convert.ToInt32(reader[OutputVoucher.colOutputTypeID]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colCustomerID])) objOutputVoucher.CustomerID = Convert.ToInt32(reader[OutputVoucher.colCustomerID]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colCustomerName])) objOutputVoucher.CustomerName = Convert.ToString(reader[OutputVoucher.colCustomerName]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colCustomerPhone])) objOutputVoucher.CustomerPhone = Convert.ToString(reader[OutputVoucher.colCustomerPhone]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colCustomerAddress])) objOutputVoucher.CustomerAddress = Convert.ToString(reader[OutputVoucher.colCustomerAddress]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colDescription])) objOutputVoucher.Description = Convert.ToString(reader[OutputVoucher.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colCreatedUser])) objOutputVoucher.CreatedUser = Convert.ToInt32(reader[OutputVoucher.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colCreatedDate])) objOutputVoucher.CreatedDate = Convert.ToDateTime(reader[OutputVoucher.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colUpdatedUser])) objOutputVoucher.UpdatedUser = Convert.ToInt32(reader[OutputVoucher.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colUpdatedDate])) objOutputVoucher.UpdatedDate = Convert.ToDateTime(reader[OutputVoucher.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colIsDeleted])) objOutputVoucher.IsDeleted = Convert.ToBoolean(reader[OutputVoucher.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colDeletedUser])) objOutputVoucher.DeletedUser = Convert.ToInt32(reader[OutputVoucher.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colDeletedDate])) objOutputVoucher.DeletedDate = Convert.ToDateTime(reader[OutputVoucher.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colReasonDeleted])) objOutputVoucher.ReasonDeleted = Convert.ToString(reader[OutputVoucher.colReasonDeleted]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colQuoteVoucherID])) objOutputVoucher.QuoteVoucherID = Convert.ToString(reader[OutputVoucher.colQuoteVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colStoreID])) objOutputVoucher.StoreID = Convert.ToInt32(reader[OutputVoucher.colStoreID]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colVATTypeID])) objOutputVoucher.VATTypeID = Convert.ToInt32(reader[OutputVoucher.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colVAT])) objOutputVoucher.VAT = Convert.ToDecimal(reader[OutputVoucher.colVAT]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colDiscountPercent])) objOutputVoucher.DiscountPercent = Convert.ToDecimal(reader[OutputVoucher.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colDiscount])) objOutputVoucher.Discount = Convert.ToDecimal(reader[OutputVoucher.colDiscount]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colSurcharge])) objOutputVoucher.Surcharge = Convert.ToDecimal(reader[OutputVoucher.colSurcharge]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colAmount])) objOutputVoucher.Amount = Convert.ToDecimal(reader[OutputVoucher.colAmount]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colDiscountAmount])) objOutputVoucher.DiscountAmount = Convert.ToDecimal(reader[OutputVoucher.colDiscountAmount]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colVATAmount])) objOutputVoucher.VATAmount = Convert.ToDecimal(reader[OutputVoucher.colVATAmount]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colTotalAmount])) objOutputVoucher.TotalAmount = Convert.ToDecimal(reader[OutputVoucher.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colPaid])) objOutputVoucher.Paid = Convert.ToDecimal(reader[OutputVoucher.colPaid]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colSalesUserID])) objOutputVoucher.SalesUserID = Convert.ToInt32(reader[OutputVoucher.colSalesUserID]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colCreatedUserName])) objOutputVoucher.CreatedUserName = Convert.ToString(reader[OutputVoucher.colCreatedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colCostTransfer])) objOutputVoucher.CostTransfer = Convert.ToDecimal(reader[OutputVoucher.colCostTransfer]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colPaymentFee])) objOutputVoucher.PaymentFee = Convert.ToDecimal(reader[OutputVoucher.colPaymentFee]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colPaidOff])) objOutputVoucher.PaidOff = Convert.ToDecimal(reader[OutputVoucher.colPaidOff]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colVoucherNo])) objOutputVoucher.VoucherNo = Convert.ToString(reader[OutputVoucher.colVoucherNo]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colOutputStatusID])) objOutputVoucher.OutputStatusID = Convert.ToInt32(reader[OutputVoucher.colOutputStatusID]);
                    if (!Convert.IsDBNull(reader[OutputVoucher.colCustomerGroupCode])) objOutputVoucher.CustomerGroupCode = Convert.ToString(reader[OutputVoucher.colCustomerGroupCode]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colLoadingTeam])) objOutputVoucher.LoadingTeam = Convert.ToString(reader[OutputVoucher.colLoadingTeam]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colLicensePlate])) objOutputVoucher.LicensePlate = Convert.ToString(reader[OutputVoucher.colLicensePlate]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colPaymentMethod])) objOutputVoucher.PaymentMethod = Convert.ToString(reader[OutputVoucher.colPaymentMethod]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucher.colOutputType])) objOutputVoucher.OutputType = Convert.ToInt32(reader[OutputVoucher.colOutputType]);
                }

                if (objOutputVoucher != null)
                {
                    List<OutputVoucherDetail> _lstOutputVoucherDetail = null;
                    object[] objKeyword = new object[]
                        {
                            "@OutputVoucherID", objOutputVoucher.OutputVoucherID
                        };
                    new DA_OutputVoucherDetail().SearchDataToList(objIData, ref _lstOutputVoucherDetail, objKeyword);
                    objOutputVoucher.OutputVoucherDetailList = _lstOutputVoucherDetail;
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin phiếu xuất hàng", objEx.ToString());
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
		/// <param name="objOutputVoucher">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(OutputVoucher objOutputVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                string strOutputVoucherID = string.Empty;
                //Lưu phiếu xuất
                Insert(objIData, objOutputVoucher, ref strOutputVoucherID);
                if (!string.IsNullOrEmpty(strOutputVoucherID))
                {
                    objOutputVoucher.OutputVoucherID = strOutputVoucherID;
                    
                    // Lưu chi tiết phiếu xuất
                    if (objOutputVoucher.OutputVoucherDetailList != null && objOutputVoucher.OutputVoucherDetailList.Count() > 0)
                    {
                        foreach (OutputVoucherDetail objOutputVoucherDetail in objOutputVoucher.OutputVoucherDetailList)
                        {
                            objOutputVoucherDetail.OutputVoucherID = strOutputVoucherID;
                            new DA_OutputVoucherDetail().Insert(objIData, objOutputVoucherDetail);
                        }
                    }

                    // Tạo phiếu nhập chuyển
                    if (objOutputVoucher.InputVoucher != null)
                    {
                        string strInputVoucherID = string.Empty;
                        objOutputVoucher.InputVoucher.OutputVoucherID =
                            objOutputVoucher.InputVoucher.VoucherNo = strOutputVoucherID.Trim();

                        new DA.PM.DA_InputVoucher().Insert(objIData, objOutputVoucher.InputVoucher, ref strInputVoucherID);

                        // Lưu chi tiết phiếu nhập
                        if (objOutputVoucher.InputVoucher.InputVoucherDetailList != null && objOutputVoucher.InputVoucher.InputVoucherDetailList.Count() > 0)
                        {
                            foreach (InputVoucherDetail objInputVoucherDetail in objOutputVoucher.InputVoucher.InputVoucherDetailList)
                            {
                                objInputVoucherDetail.InputVoucherID = strInputVoucherID;
                                new DA_InputVoucherDetail().Insert(objIData, objInputVoucherDetail);
                            }
                        }
                    }

                    // Tạo phiếu thu tiền
                    if (objOutputVoucher.ACCVoucher != null)
                    {
                        string strVoucherID = string.Empty;
                        objOutputVoucher.ACCVoucher.Documents = string.Format("Phiếu số: {0} Ngày {1}", strOutputVoucherID.Trim(), objOutputVoucher.OutputDate.ToString("dd/MM/yyyy"));
                        objOutputVoucher.ACCVoucher.InCluding = "01";
                        objOutputVoucher.ACCVoucher.RelatedVoucherID = strOutputVoucherID.Trim();
                        new DA.ACC.DA_Voucher().Insert(objIData, objOutputVoucher.ACCVoucher, ref strVoucherID);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin phiếu xuất hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_OutputVoucher -> Insert", Globals.ModuleName);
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
        /// <param name="objOutputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, OutputVoucher objOutputVoucher, ref string strOutputVoucherID)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHER_ADD");
                objIData.AddParameter("@" + OutputVoucher.colOutputDate, objOutputVoucher.OutputDate);
                objIData.AddParameter("@" + OutputVoucher.colOutputTypeID, objOutputVoucher.OutputTypeID);
                objIData.AddParameter("@" + OutputVoucher.colCustomerID, objOutputVoucher.CustomerID);
                objIData.AddParameter("@" + OutputVoucher.colCustomerName, objOutputVoucher.CustomerName);
                objIData.AddParameter("@" + OutputVoucher.colCustomerPhone, objOutputVoucher.CustomerPhone);
                objIData.AddParameter("@" + OutputVoucher.colCustomerAddress, objOutputVoucher.CustomerAddress);
                objIData.AddParameter("@" + OutputVoucher.colDescription, objOutputVoucher.Description);
                objIData.AddParameter("@" + OutputVoucher.colQuoteVoucherID, objOutputVoucher.QuoteVoucherID);
                objIData.AddParameter("@" + OutputVoucher.colCreatedUser, objOutputVoucher.CreatedUser);
                objIData.AddParameter("@" + OutputVoucher.colStoreID, objOutputVoucher.StoreID);
                objIData.AddParameter("@" + OutputVoucher.colVATTypeID, objOutputVoucher.VATTypeID);
                objIData.AddParameter("@" + OutputVoucher.colVAT, objOutputVoucher.VAT);
                objIData.AddParameter("@" + OutputVoucher.colDiscountPercent, objOutputVoucher.DiscountPercent);
                objIData.AddParameter("@" + OutputVoucher.colDiscount, objOutputVoucher.Discount);
                objIData.AddParameter("@" + OutputVoucher.colSurcharge, objOutputVoucher.Surcharge);
                objIData.AddParameter("@" + OutputVoucher.colAmount, objOutputVoucher.Amount);
                objIData.AddParameter("@" + OutputVoucher.colDiscountAmount, objOutputVoucher.DiscountAmount);
                objIData.AddParameter("@" + OutputVoucher.colVATAmount, objOutputVoucher.VATAmount);
                objIData.AddParameter("@" + OutputVoucher.colTotalAmount, objOutputVoucher.TotalAmount);
                objIData.AddParameter("@" + OutputVoucher.colPaid, objOutputVoucher.Paid);
                objIData.AddParameter("@" + OutputVoucher.colSalesUserID, objOutputVoucher.SalesUserID);
                objIData.AddParameter("@" + OutputVoucher.colCostTransfer, objOutputVoucher.CostTransfer);
                objIData.AddParameter("@" + OutputVoucher.colPaymentFee, objOutputVoucher.PaymentFee);
                objIData.AddParameter("@" + OutputVoucher.colVoucherNo, objOutputVoucher.VoucherNo);
                objIData.AddParameter("@" + OutputVoucher.colOutputStatusID, objOutputVoucher.OutputStatusID);
                objIData.AddParameter("@" + OutputVoucher.colLoadingTeam, objOutputVoucher.LoadingTeam);
                objIData.AddParameter("@" + OutputVoucher.colLicensePlate, objOutputVoucher.LicensePlate);

                strOutputVoucherID = Convert.ToString(objIData.ExecStoreToString());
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
		/// <param name="objOutputVoucher">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(OutputVoucher objOutputVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                Update(objIData, objOutputVoucher);

                if (objOutputVoucher.OutputVoucherDetailList != null && objOutputVoucher.OutputVoucherDetailList.Count() > 0)
                {
                    foreach (OutputVoucherDetail objOutputVoucherDetail in objOutputVoucher.OutputVoucherDetailList)
                    {
                        if (string.IsNullOrWhiteSpace(objOutputVoucherDetail.OutputVoucherDetailID))
                        {
                            objOutputVoucherDetail.OutputVoucherID = objOutputVoucher.OutputVoucherID;
                            new DA_OutputVoucherDetail().Insert(objIData, objOutputVoucherDetail);
                        }
                        else if (objOutputVoucherDetail.IsDeleted)
                            new DA_OutputVoucherDetail().Delete(objIData, objOutputVoucherDetail);
                        else
                            new DA_OutputVoucherDetail().Update(objIData, objOutputVoucherDetail);
                    }
                }

                // Tạo phiếu nhập chuyển
                if (objOutputVoucher.InputVoucher != null)
                {
                    string strInputVoucherID = string.Empty;
                    new DA.PM.DA_InputVoucher().Update(objIData, objOutputVoucher.InputVoucher);

                    // Lưu chi tiết phiếu nhập
                    if (objOutputVoucher.InputVoucher.InputVoucherDetailList != null && objOutputVoucher.InputVoucher.InputVoucherDetailList.Count() > 0)
                    {
                        foreach (InputVoucherDetail objInputVoucherDetail in objOutputVoucher.InputVoucher.InputVoucherDetailList)
                        {
                            if (string.IsNullOrWhiteSpace(objInputVoucherDetail.InputVoucherDetailID))
                                new DA_InputVoucherDetail().Insert(objIData, objInputVoucherDetail);
                            else if (objInputVoucherDetail.IsDeleted)
                                new DA_InputVoucherDetail().Delete(objIData, objInputVoucherDetail);
                            else
                                new DA_InputVoucherDetail().Update(objIData, objInputVoucherDetail);
                        }
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin phiếu xuất hàng", objEx.ToString());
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
        /// <param name="objOutputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, OutputVoucher objOutputVoucher)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHER_UPD");
                objIData.AddParameter("@" + OutputVoucher.colOutputVoucherID, objOutputVoucher.OutputVoucherID);
                objIData.AddParameter("@" + OutputVoucher.colOutputDate, objOutputVoucher.OutputDate);
                objIData.AddParameter("@" + OutputVoucher.colOutputTypeID, objOutputVoucher.OutputTypeID);
                objIData.AddParameter("@" + OutputVoucher.colCustomerID, objOutputVoucher.CustomerID);
                objIData.AddParameter("@" + OutputVoucher.colCustomerName, objOutputVoucher.CustomerName);
                objIData.AddParameter("@" + OutputVoucher.colCustomerPhone, objOutputVoucher.CustomerPhone);
                objIData.AddParameter("@" + OutputVoucher.colCustomerAddress, objOutputVoucher.CustomerAddress);
                objIData.AddParameter("@" + OutputVoucher.colDescription, objOutputVoucher.Description);
                objIData.AddParameter("@" + OutputVoucher.colUpdatedUser, objOutputVoucher.UpdatedUser);
                objIData.AddParameter("@" + OutputVoucher.colStoreID, objOutputVoucher.StoreID);
                objIData.AddParameter("@" + OutputVoucher.colVATTypeID, objOutputVoucher.VATTypeID);
                objIData.AddParameter("@" + OutputVoucher.colVAT, objOutputVoucher.VAT);
                objIData.AddParameter("@" + OutputVoucher.colDiscountPercent, objOutputVoucher.DiscountPercent);
                objIData.AddParameter("@" + OutputVoucher.colDiscount, objOutputVoucher.Discount);
                objIData.AddParameter("@" + OutputVoucher.colSurcharge, objOutputVoucher.Surcharge);
                objIData.AddParameter("@" + OutputVoucher.colAmount, objOutputVoucher.Amount);
                objIData.AddParameter("@" + OutputVoucher.colDiscountAmount, objOutputVoucher.DiscountAmount);
                objIData.AddParameter("@" + OutputVoucher.colVATAmount, objOutputVoucher.VATAmount);
                objIData.AddParameter("@" + OutputVoucher.colTotalAmount, objOutputVoucher.TotalAmount);
                objIData.AddParameter("@" + OutputVoucher.colPaid, objOutputVoucher.Paid);
                objIData.AddParameter("@" + OutputVoucher.colSalesUserID, objOutputVoucher.SalesUserID);
                objIData.AddParameter("@" + OutputVoucher.colCostTransfer, objOutputVoucher.CostTransfer);
                objIData.AddParameter("@" + OutputVoucher.colVoucherNo, objOutputVoucher.VoucherNo);
                objIData.AddParameter("@" + OutputVoucher.colOutputStatusID, objOutputVoucher.OutputStatusID);
                objIData.AddParameter("@" + OutputVoucher.colPaymentFee, objOutputVoucher.PaymentFee);
                objIData.AddParameter("@" + OutputVoucher.colLoadingTeam, objOutputVoucher.LoadingTeam);
                objIData.AddParameter("@" + OutputVoucher.colLicensePlate, objOutputVoucher.LicensePlate);
                objIData.AddParameter("@" + OutputVoucher.colPaymentMethod, objOutputVoucher.PaymentMethod);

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
        /// <param name="objOutputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(OutputVoucher objOutputVoucher)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                Delete(objIData, objOutputVoucher);

                if (objOutputVoucher.InputVoucher != null)
                {
                    new DA.PM.DA_InputVoucher().Delete(objIData, objOutputVoucher.InputVoucher);
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin phiếu xuất hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_OutputVoucher -> Delete", Globals.ModuleName);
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
        /// <param name="objOutputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, OutputVoucher objOutputVoucher)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHER_DEL");
                objIData.AddParameter("@" + OutputVoucher.colOutputVoucherID, objOutputVoucher.OutputVoucherID);
                objIData.AddParameter("@" + OutputVoucher.colDeletedUser, objOutputVoucher.DeletedUser);
                objIData.AddParameter("@" + OutputVoucher.colReasonDeleted, objOutputVoucher.ReasonDeleted);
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
        /// <param name="objOutputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage UpdateStatus(string outputVoucherID, int outputStatusID, int userid)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                UpdateStatus(objIData, outputVoucherID, outputStatusID, userid);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi cập nhật thông tin phiếu xuất hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_OutputVoucher -> Delete", Globals.ModuleName);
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
        /// <param name="objOutputVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void UpdateStatus(IData objIData, string outputVoucherID, int outputStatusID, int userid)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHER_UPD_STATUS");
                objIData.AddParameter("@" + OutputVoucher.colOutputVoucherID, outputVoucherID);
                objIData.AddParameter("@" + OutputVoucher.colOutputStatusID, outputStatusID);
                objIData.AddParameter("@" + OutputVoucher.colUpdatedUser, userid);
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
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHER_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin phiếu xuất hàng", objEx.ToString());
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
