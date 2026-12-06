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
    public partial class DA_QuoteVoucherDetail
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objQuoteVoucherDetail">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref QuoteVoucherDetail objQuoteVoucherDetail, string strQuoteVoucherDetailID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHERDETAIL_SEL");
                objIData.AddParameter("@" + QuoteVoucherDetail.colQuoteVoucherDetailID, strQuoteVoucherDetailID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objQuoteVoucherDetail == null)
                        objQuoteVoucherDetail = new QuoteVoucherDetail();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colQuoteVoucherDetailID])) objQuoteVoucherDetail.QuoteVoucherDetailID = Convert.ToString(reader[QuoteVoucherDetail.colQuoteVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colQuoteVoucherID])) objQuoteVoucherDetail.QuoteVoucherID = Convert.ToString(reader[QuoteVoucherDetail.colQuoteVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colProductUnitID])) objQuoteVoucherDetail.ProductUnitID = Convert.ToInt32(reader[QuoteVoucherDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colVATTypeID])) objQuoteVoucherDetail.VATTypeID = Convert.ToInt32(reader[QuoteVoucherDetail.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colRatio])) objQuoteVoucherDetail.Ratio = Convert.ToDecimal(reader[QuoteVoucherDetail.colRatio]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colProductStoreID])) objQuoteVoucherDetail.ProductStoreID = Convert.ToString(reader[QuoteVoucherDetail.colProductStoreID]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDiscountPercent])) objQuoteVoucherDetail.DiscountPercent = Convert.ToDecimal(reader[QuoteVoucherDetail.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colQuantity])) objQuoteVoucherDetail.Quantity = Convert.ToDecimal(reader[QuoteVoucherDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colSalePrice])) objQuoteVoucherDetail.SalePrice = Convert.ToDecimal(reader[QuoteVoucherDetail.colSalePrice]);
                    //if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colTotalAmount])) objQuoteVoucherDetail.TotalAmount = Convert.ToDecimal(reader[QuoteVoucherDetail.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDescription])) objQuoteVoucherDetail.Description = Convert.ToString(reader[QuoteVoucherDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colCreatedUser])) objQuoteVoucherDetail.CreatedUser = Convert.ToInt32(reader[QuoteVoucherDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colCreatedDate])) objQuoteVoucherDetail.CreatedDate = Convert.ToDateTime(reader[QuoteVoucherDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colUpdatedUser])) objQuoteVoucherDetail.UpdatedUser = Convert.ToInt32(reader[QuoteVoucherDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colUpdatedDate])) objQuoteVoucherDetail.UpdatedDate = Convert.ToDateTime(reader[QuoteVoucherDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colIsDeleted])) objQuoteVoucherDetail.IsDeleted = Convert.ToBoolean(reader[QuoteVoucherDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDeletedUser])) objQuoteVoucherDetail.DeletedUser = Convert.ToInt32(reader[QuoteVoucherDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDeletedDate])) objQuoteVoucherDetail.DeletedDate = Convert.ToDateTime(reader[QuoteVoucherDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colProductCode])) objQuoteVoucherDetail.ProductCode = Convert.ToString(reader[QuoteVoucherDetail.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colProductName])) objQuoteVoucherDetail.ProductName = Convert.ToString(reader[QuoteVoucherDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colQuantityUnitName])) objQuoteVoucherDetail.QuantityUnitName = Convert.ToString(reader[QuoteVoucherDetail.colQuantityUnitName]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colIsPromotion])) objQuoteVoucherDetail.IsPromotion = Convert.ToBoolean(reader[QuoteVoucherDetail.colIsPromotion]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDiscount])) objQuoteVoucherDetail.Discount = Convert.ToDecimal(reader[QuoteVoucherDetail.colDiscount]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colOrderIndex])) objQuoteVoucherDetail.OrderIndex = Convert.ToInt32(reader[QuoteVoucherDetail.colOrderIndex]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colNewPrice])) objQuoteVoucherDetail.NewPrice = Convert.ToDecimal(reader[QuoteVoucherDetail.colNewPrice]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chi tiết báo giá", objEx.ToString());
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
		/// <param name="objQuoteVoucherDetail">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(QuoteVoucherDetail objQuoteVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objQuoteVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chi tiết báo giá", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_QuoteVoucherDetail -> Insert", Globals.ModuleName);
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
        /// <param name="objQuoteVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, QuoteVoucherDetail objQuoteVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHERDETAIL_ADD");
                objIData.AddParameter("@" + QuoteVoucherDetail.colQuoteVoucherID, objQuoteVoucherDetail.QuoteVoucherID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colProductStoreID, objQuoteVoucherDetail.ProductStoreID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colProductUnitID, objQuoteVoucherDetail.ProductUnitID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colQuantity, objQuoteVoucherDetail.Quantity);
                objIData.AddParameter("@" + QuoteVoucherDetail.colSalePrice, objQuoteVoucherDetail.SalePrice);
                objIData.AddParameter("@" + QuoteVoucherDetail.colDiscountPercent, objQuoteVoucherDetail.DiscountPercent);
                objIData.AddParameter("@" + QuoteVoucherDetail.colVATTypeID, objQuoteVoucherDetail.VATTypeID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colVAT, objQuoteVoucherDetail.VAT);
                objIData.AddParameter("@" + QuoteVoucherDetail.colRatio, objQuoteVoucherDetail.Ratio);
                objIData.AddParameter("@" + QuoteVoucherDetail.colDescription, objQuoteVoucherDetail.Description);
                objIData.AddParameter("@" + QuoteVoucherDetail.colCreatedUser, objQuoteVoucherDetail.CreatedUser);
                objIData.AddParameter("@" + QuoteVoucherDetail.colIsPromotion, objQuoteVoucherDetail.IsPromotion);
                objIData.AddParameter("@" + QuoteVoucherDetail.colProductName, objQuoteVoucherDetail.ProductName);
                objIData.AddParameter("@" + QuoteVoucherDetail.colQuantityUnitName, objQuoteVoucherDetail.QuantityUnitName);
                objIData.AddParameter("@" + QuoteVoucherDetail.colDiscount, objQuoteVoucherDetail.Discount);
                objIData.AddParameter("@" + QuoteVoucherDetail.colOrderIndex, objQuoteVoucherDetail.OrderIndex);
                objIData.ExecNonQuery();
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
		/// <param name="objQuoteVoucherDetail">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(QuoteVoucherDetail objQuoteVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objQuoteVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chi tiết báo giá", objEx.ToString());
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
        /// <param name="objQuoteVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, QuoteVoucherDetail objQuoteVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHERDETAIL_UPD");
                objIData.AddParameter("@" + QuoteVoucherDetail.colQuoteVoucherDetailID, objQuoteVoucherDetail.QuoteVoucherDetailID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colQuoteVoucherID, objQuoteVoucherDetail.QuoteVoucherID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colProductUnitID, objQuoteVoucherDetail.ProductUnitID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colProductStoreID, objQuoteVoucherDetail.ProductStoreID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colQuantity, objQuoteVoucherDetail.Quantity);
                objIData.AddParameter("@" + QuoteVoucherDetail.colSalePrice, objQuoteVoucherDetail.SalePrice);
                objIData.AddParameter("@" + QuoteVoucherDetail.colDiscountPercent, objQuoteVoucherDetail.DiscountPercent);
                objIData.AddParameter("@" + QuoteVoucherDetail.colVATTypeID, objQuoteVoucherDetail.VATTypeID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colVAT, objQuoteVoucherDetail.VAT);
                objIData.AddParameter("@" + QuoteVoucherDetail.colIsPromotion, objQuoteVoucherDetail.IsPromotion);
                objIData.AddParameter("@" + QuoteVoucherDetail.colProductName, objQuoteVoucherDetail.ProductName);
                objIData.AddParameter("@" + QuoteVoucherDetail.colQuantityUnitName, objQuoteVoucherDetail.QuantityUnitName);
                objIData.AddParameter("@" + QuoteVoucherDetail.colDiscount, objQuoteVoucherDetail.Discount);
                objIData.AddParameter("@" + QuoteVoucherDetail.colRatio, objQuoteVoucherDetail.Ratio);
                objIData.AddParameter("@" + QuoteVoucherDetail.colDescription, objQuoteVoucherDetail.Description);
                objIData.AddParameter("@" + QuoteVoucherDetail.colUpdatedUser, objQuoteVoucherDetail.UpdatedUser);
                objIData.AddParameter("@" + QuoteVoucherDetail.colOrderIndex, objQuoteVoucherDetail.OrderIndex);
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
        /// <param name="objQuoteVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(QuoteVoucherDetail objQuoteVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objQuoteVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chi tiết báo giá", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_QuoteVoucherDetail -> Delete", Globals.ModuleName);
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
        /// <param name="objQuoteVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, QuoteVoucherDetail objQuoteVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHERDETAIL_DEL");
                objIData.AddParameter("@" + QuoteVoucherDetail.colQuoteVoucherDetailID, objQuoteVoucherDetail.QuoteVoucherDetailID);
                objIData.AddParameter("@" + QuoteVoucherDetail.colDeletedUser, objQuoteVoucherDetail.DeletedUser);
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
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHERDETAIL_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết báo giá", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<QuoteVoucherDetail> lstQuoteVoucherDetail, params object[] objKeywords)
        {
            QuoteVoucherDetail objQuoteVoucherDetail = null;
            if (lstQuoteVoucherDetail == null)
                lstQuoteVoucherDetail = new List<QuoteVoucherDetail>();
            try
            {
                objIData.CreateNewStoredProcedure("SM_QUOTEVOUCHERDETAIL_GET");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                while (reader.Read())
                {
                    objQuoteVoucherDetail = new QuoteVoucherDetail();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colQuoteVoucherDetailID])) objQuoteVoucherDetail.QuoteVoucherDetailID = Convert.ToString(reader[QuoteVoucherDetail.colQuoteVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colQuoteVoucherID])) objQuoteVoucherDetail.QuoteVoucherID = Convert.ToString(reader[QuoteVoucherDetail.colQuoteVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colProductUnitID])) objQuoteVoucherDetail.ProductUnitID = Convert.ToInt32(reader[QuoteVoucherDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colProductCode])) objQuoteVoucherDetail.ProductCode = Convert.ToString(reader[QuoteVoucherDetail.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colProductName])) objQuoteVoucherDetail.ProductName = Convert.ToString(reader[QuoteVoucherDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colQuantityUnitName])) objQuoteVoucherDetail.QuantityUnitName = Convert.ToString(reader[QuoteVoucherDetail.colQuantityUnitName]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colVATTypeID])) objQuoteVoucherDetail.VATTypeID = Convert.ToInt32(reader[QuoteVoucherDetail.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colRatio])) objQuoteVoucherDetail.Ratio = Convert.ToDecimal(reader[QuoteVoucherDetail.colRatio]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colProductStoreID])) objQuoteVoucherDetail.ProductStoreID = Convert.ToString(reader[QuoteVoucherDetail.colProductStoreID]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDiscountPercent])) objQuoteVoucherDetail.DiscountPercent = Convert.ToDecimal(reader[QuoteVoucherDetail.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colQuantity])) objQuoteVoucherDetail.Quantity = Convert.ToDecimal(reader[QuoteVoucherDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colSalePrice])) objQuoteVoucherDetail.SalePrice = Convert.ToDecimal(reader[QuoteVoucherDetail.colSalePrice]);
                    //if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colTotalAmount])) objQuoteVoucherDetail.TotalAmount = Convert.ToDecimal(reader[QuoteVoucherDetail.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDescription])) objQuoteVoucherDetail.Description = Convert.ToString(reader[QuoteVoucherDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colCreatedUser])) objQuoteVoucherDetail.CreatedUser = Convert.ToInt32(reader[QuoteVoucherDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colCreatedDate])) objQuoteVoucherDetail.CreatedDate = Convert.ToDateTime(reader[QuoteVoucherDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colUpdatedUser])) objQuoteVoucherDetail.UpdatedUser = Convert.ToInt32(reader[QuoteVoucherDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colUpdatedDate])) objQuoteVoucherDetail.UpdatedDate = Convert.ToDateTime(reader[QuoteVoucherDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colIsDeleted])) objQuoteVoucherDetail.IsDeleted = Convert.ToBoolean(reader[QuoteVoucherDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDeletedUser])) objQuoteVoucherDetail.DeletedUser = Convert.ToInt32(reader[QuoteVoucherDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDeletedDate])) objQuoteVoucherDetail.DeletedDate = Convert.ToDateTime(reader[QuoteVoucherDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colIsPromotion])) objQuoteVoucherDetail.IsPromotion = Convert.ToBoolean(reader[QuoteVoucherDetail.colIsPromotion]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colDiscount])) objQuoteVoucherDetail.Discount = Convert.ToDecimal(reader[QuoteVoucherDetail.colDiscount]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colOrderIndex])) objQuoteVoucherDetail.OrderIndex = Convert.ToInt32(reader[QuoteVoucherDetail.colOrderIndex]);
                    if (!Convert.IsDBNull(reader[QuoteVoucherDetail.colNewPrice])) objQuoteVoucherDetail.NewPrice = Convert.ToDecimal(reader[QuoteVoucherDetail.colNewPrice]);
                    lstQuoteVoucherDetail.Add(objQuoteVoucherDetail);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }
    }
}
