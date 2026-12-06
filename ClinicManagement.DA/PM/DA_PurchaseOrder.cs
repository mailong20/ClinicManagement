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
    public partial class DA_PurchaseOrder
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objPurchaseOrder">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref PurchaseOrder objPurchaseOrder, string strPurchaseOrderID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDER_SEL");
                objIData.AddParameter("@" + PurchaseOrder.colPurchaseOrderID, strPurchaseOrderID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objPurchaseOrder == null)
                        objPurchaseOrder = new PurchaseOrder();
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colPurchaseOrderID])) objPurchaseOrder.PurchaseOrderID = Convert.ToString(reader[PurchaseOrder.colPurchaseOrderID]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colOrderDate])) objPurchaseOrder.OrderDate = Convert.ToDateTime(reader[PurchaseOrder.colOrderDate]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colEstimatedTimeOfDeli])) objPurchaseOrder.EstimatedTimeOfDeli = Convert.ToDateTime(reader[PurchaseOrder.colEstimatedTimeOfDeli]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colCustomerID])) objPurchaseOrder.CustomerID = Convert.ToInt32(reader[PurchaseOrder.colCustomerID]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colCustomerName])) objPurchaseOrder.CustomerName = Convert.ToString(reader[PurchaseOrder.colCustomerName]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colCustomerPhone])) objPurchaseOrder.CustomerPhone = Convert.ToString(reader[PurchaseOrder.colCustomerPhone]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colCustomerAddress])) objPurchaseOrder.CustomerAddress = Convert.ToString(reader[PurchaseOrder.colCustomerAddress]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colDescription])) objPurchaseOrder.Description = Convert.ToString(reader[PurchaseOrder.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colCreatedUser])) objPurchaseOrder.CreatedUser = Convert.ToInt32(reader[PurchaseOrder.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colCreatedDate])) objPurchaseOrder.CreatedDate = Convert.ToDateTime(reader[PurchaseOrder.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colUpdatedUser])) objPurchaseOrder.UpdatedUser = Convert.ToInt32(reader[PurchaseOrder.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colUpdatedDate])) objPurchaseOrder.UpdatedDate = Convert.ToDateTime(reader[PurchaseOrder.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colIsDeleted])) objPurchaseOrder.IsDeleted = Convert.ToBoolean(reader[PurchaseOrder.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colDeletedUser])) objPurchaseOrder.DeletedUser = Convert.ToInt32(reader[PurchaseOrder.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colDeletedDate])) objPurchaseOrder.DeletedDate = Convert.ToDateTime(reader[PurchaseOrder.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colReasonDeleted])) objPurchaseOrder.ReasonDeleted = Convert.ToString(reader[PurchaseOrder.colReasonDeleted]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colStoreID])) objPurchaseOrder.StoreID = Convert.ToInt32(reader[PurchaseOrder.colStoreID]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colVATTypeID])) objPurchaseOrder.VATTypeID = Convert.ToInt32(reader[PurchaseOrder.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colVAT])) objPurchaseOrder.VAT = Convert.ToDecimal(reader[PurchaseOrder.colVAT]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colDiscountPercent])) objPurchaseOrder.DiscountPercent = Convert.ToDecimal(reader[PurchaseOrder.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colDiscount])) objPurchaseOrder.Discount = Convert.ToDecimal(reader[PurchaseOrder.colDiscount]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colSurcharge])) objPurchaseOrder.Surcharge = Convert.ToDecimal(reader[PurchaseOrder.colSurcharge]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colAmount])) objPurchaseOrder.Amount = Convert.ToDecimal(reader[PurchaseOrder.colAmount]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colDiscountAmount])) objPurchaseOrder.DiscountAmount = Convert.ToDecimal(reader[PurchaseOrder.colDiscountAmount]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colVATAmount])) objPurchaseOrder.VATAmount = Convert.ToDecimal(reader[PurchaseOrder.colVATAmount]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colTotalAmount])) objPurchaseOrder.TotalAmount = Convert.ToDecimal(reader[PurchaseOrder.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colPaid])) objPurchaseOrder.Paid = Convert.ToDecimal(reader[PurchaseOrder.colPaid]);
                    if (!Convert.IsDBNull(reader[PurchaseOrder.colVoucherNo])) objPurchaseOrder.VoucherNo = Convert.ToString(reader[PurchaseOrder.colVoucherNo]).Trim();
                }

                if (objPurchaseOrder != null)
                {
                    List<PurchaseOrderDetail> _lstPurchaseOrderDetail = null;
                    object[] objKeyword = new object[]
                        {
                            "@PURCHASEORDERID", objPurchaseOrder.PurchaseOrderID
                        };
                    new DA_PurchaseOrderDetail().SearchDataToList(objIData, ref _lstPurchaseOrderDetail, objKeyword);
                    objPurchaseOrder.PurchaseOrderDetailList = _lstPurchaseOrderDetail;
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin phiếu đặt hàng", objEx.ToString());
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
		/// <param name="objPurchaseOrder">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(PurchaseOrder objPurchaseOrder)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                string strPurchaseOrderID = string.Empty;
                Insert(objIData, objPurchaseOrder, ref strPurchaseOrderID);
                if (!string.IsNullOrEmpty(strPurchaseOrderID))
                {
                    objPurchaseOrder.PurchaseOrderID = strPurchaseOrderID;

                    // Lưu chi tiết phiếu nhập
                    if (objPurchaseOrder.PurchaseOrderDetailList != null && objPurchaseOrder.PurchaseOrderDetailList.Count() > 0)
                    {
                        foreach (PurchaseOrderDetail objPurchaseOrderDetail in objPurchaseOrder.PurchaseOrderDetailList)
                        {
                            objPurchaseOrderDetail.PurchaseOrderID = strPurchaseOrderID;
                            new DA_PurchaseOrderDetail().Insert(objIData, objPurchaseOrderDetail);
                        }
                    }

                    // Tạo phiếu chi tiền
                    if (objPurchaseOrder.ACCVoucher != null)
                    {
                        string strVoucherID = string.Empty;
                        objPurchaseOrder.ACCVoucher.Documents = string.Format("Phiếu số: {0} Ngày {1}", strPurchaseOrderID.Trim(), objPurchaseOrder.OrderDate.ToString("dd/MM/yyyy"));
                        objPurchaseOrder.ACCVoucher.InCluding = "01";
                        new DA.ACC.DA_Voucher().Insert(objIData, objPurchaseOrder.ACCVoucher, ref strVoucherID);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin phiếu đặt hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_PurchaseOrder -> Insert", Globals.ModuleName);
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
        /// <param name="objPurchaseOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, PurchaseOrder objPurchaseOrder, ref string strPurchaseOrderID)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDER_ADD");
                objIData.AddParameter("@" + PurchaseOrder.colOrderDate, objPurchaseOrder.OrderDate);
                if (objPurchaseOrder.EstimatedTimeOfDeli == null)
                    objIData.AddParameter("@" + PurchaseOrder.colEstimatedTimeOfDeli, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + PurchaseOrder.colEstimatedTimeOfDeli, objPurchaseOrder.EstimatedTimeOfDeli);
                objIData.AddParameter("@" + PurchaseOrder.colCustomerID, objPurchaseOrder.CustomerID);
                objIData.AddParameter("@" + PurchaseOrder.colCustomerName, objPurchaseOrder.CustomerName);
                objIData.AddParameter("@" + PurchaseOrder.colCustomerPhone, objPurchaseOrder.CustomerPhone);
                objIData.AddParameter("@" + PurchaseOrder.colCustomerAddress, objPurchaseOrder.CustomerAddress);
                objIData.AddParameter("@" + PurchaseOrder.colDescription, objPurchaseOrder.Description);
                objIData.AddParameter("@" + PurchaseOrder.colCreatedUser, objPurchaseOrder.CreatedUser);
                objIData.AddParameter("@" + PurchaseOrder.colStoreID, objPurchaseOrder.StoreID);
                objIData.AddParameter("@" + PurchaseOrder.colVATTypeID, objPurchaseOrder.VATTypeID);
                objIData.AddParameter("@" + PurchaseOrder.colVAT, objPurchaseOrder.VAT);
                objIData.AddParameter("@" + PurchaseOrder.colDiscountPercent, objPurchaseOrder.DiscountPercent);
                objIData.AddParameter("@" + PurchaseOrder.colDiscount, objPurchaseOrder.Discount);
                objIData.AddParameter("@" + PurchaseOrder.colSurcharge, objPurchaseOrder.Surcharge);
                objIData.AddParameter("@" + PurchaseOrder.colAmount, objPurchaseOrder.Amount);
                objIData.AddParameter("@" + PurchaseOrder.colDiscountAmount, objPurchaseOrder.DiscountAmount);
                objIData.AddParameter("@" + PurchaseOrder.colVATAmount, objPurchaseOrder.VATAmount);
                objIData.AddParameter("@" + PurchaseOrder.colTotalAmount, objPurchaseOrder.TotalAmount);
                objIData.AddParameter("@" + PurchaseOrder.colPaid, objPurchaseOrder.Paid);
                objIData.AddParameter("@" + PurchaseOrder.colVoucherNo, objPurchaseOrder.VoucherNo);

                strPurchaseOrderID = Convert.ToString(objIData.ExecStoreToString());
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
		/// <param name="objPurchaseOrder">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(PurchaseOrder objPurchaseOrder)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                Update(objIData, objPurchaseOrder);

                if (objPurchaseOrder.PurchaseOrderDetailList != null && objPurchaseOrder.PurchaseOrderDetailList.Count() > 0)
                {
                    foreach (PurchaseOrderDetail objPurchaseOrderDetail in objPurchaseOrder.PurchaseOrderDetailList)
                    {
                        if (string.IsNullOrWhiteSpace(objPurchaseOrderDetail.PurchaseOrderDetailID))
                        {
                            objPurchaseOrderDetail.PurchaseOrderID = objPurchaseOrder.PurchaseOrderID;
                            new DA_PurchaseOrderDetail().Insert(objIData, objPurchaseOrderDetail);
                        }
                        else if (objPurchaseOrderDetail.IsDeleted)
                            new DA_PurchaseOrderDetail().Delete(objIData, objPurchaseOrderDetail);
                        else
                            new DA_PurchaseOrderDetail().Update(objIData, objPurchaseOrderDetail);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin phiếu đặt hàng", objEx.ToString());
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
        /// <param name="objPurchaseOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, PurchaseOrder objPurchaseOrder)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDER_UPD");
                objIData.AddParameter("@" + PurchaseOrder.colPurchaseOrderID, objPurchaseOrder.PurchaseOrderID);
                objIData.AddParameter("@" + PurchaseOrder.colOrderDate, objPurchaseOrder.OrderDate);
                if (objPurchaseOrder.EstimatedTimeOfDeli == null)
                    objIData.AddParameter("@" + PurchaseOrder.colEstimatedTimeOfDeli, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + PurchaseOrder.colEstimatedTimeOfDeli, objPurchaseOrder.EstimatedTimeOfDeli);
                objIData.AddParameter("@" + PurchaseOrder.colCustomerID, objPurchaseOrder.CustomerID);
                objIData.AddParameter("@" + PurchaseOrder.colCustomerName, objPurchaseOrder.CustomerName);
                objIData.AddParameter("@" + PurchaseOrder.colCustomerPhone, objPurchaseOrder.CustomerPhone);
                objIData.AddParameter("@" + PurchaseOrder.colCustomerAddress, objPurchaseOrder.CustomerAddress);
                objIData.AddParameter("@" + PurchaseOrder.colDescription, objPurchaseOrder.Description);
                objIData.AddParameter("@" + PurchaseOrder.colUpdatedUser, objPurchaseOrder.UpdatedUser);
                objIData.AddParameter("@" + PurchaseOrder.colStoreID, objPurchaseOrder.StoreID);
                objIData.AddParameter("@" + PurchaseOrder.colVATTypeID, objPurchaseOrder.VATTypeID);
                objIData.AddParameter("@" + PurchaseOrder.colVAT, objPurchaseOrder.VAT);
                objIData.AddParameter("@" + PurchaseOrder.colDiscountPercent, objPurchaseOrder.DiscountPercent);
                objIData.AddParameter("@" + PurchaseOrder.colDiscount, objPurchaseOrder.Discount);
                objIData.AddParameter("@" + PurchaseOrder.colSurcharge, objPurchaseOrder.Surcharge);
                objIData.AddParameter("@" + PurchaseOrder.colAmount, objPurchaseOrder.Amount);
                objIData.AddParameter("@" + PurchaseOrder.colDiscountAmount, objPurchaseOrder.DiscountAmount);
                objIData.AddParameter("@" + PurchaseOrder.colVATAmount, objPurchaseOrder.VATAmount);
                objIData.AddParameter("@" + PurchaseOrder.colTotalAmount, objPurchaseOrder.TotalAmount);
                objIData.AddParameter("@" + PurchaseOrder.colPaid, objPurchaseOrder.Paid);
                objIData.AddParameter("@" + PurchaseOrder.colVoucherNo, objPurchaseOrder.VoucherNo);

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
        /// <param name="objPurchaseOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(PurchaseOrder objPurchaseOrder)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objPurchaseOrder);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin phiếu đặt hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_PurchaseOrder -> Delete", Globals.ModuleName);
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
        /// <param name="objPurchaseOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, PurchaseOrder objPurchaseOrder)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDER_DEL");
                objIData.AddParameter("@" + PurchaseOrder.colPurchaseOrderID, objPurchaseOrder.PurchaseOrderID);
                objIData.AddParameter("@" + PurchaseOrder.colDeletedUser, objPurchaseOrder.DeletedUser);
                objIData.AddParameter("@" + PurchaseOrder.colReasonDeleted, objPurchaseOrder.ReasonDeleted);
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
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDER_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin phiếu đặt hàng", objEx.ToString());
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
