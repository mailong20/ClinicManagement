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
    public partial class DA_OutputVoucherDetail
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objOutputVoucherDetail">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref OutputVoucherDetail objOutputVoucherDetail, string strOutputVoucherDetailID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHERDETAIL_SEL");
                objIData.AddParameter("@" + OutputVoucherDetail.colOutputVoucherDetailID, strOutputVoucherDetailID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objOutputVoucherDetail == null)
                        objOutputVoucherDetail = new OutputVoucherDetail();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colOutputVoucherDetailID])) objOutputVoucherDetail.OutputVoucherDetailID = Convert.ToString(reader[OutputVoucherDetail.colOutputVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colOutputVoucherID])) objOutputVoucherDetail.OutputVoucherID = Convert.ToString(reader[OutputVoucherDetail.colOutputVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colProductUnitID])) objOutputVoucherDetail.ProductUnitID = Convert.ToInt32(reader[OutputVoucherDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colVATTypeID])) objOutputVoucherDetail.VATTypeID = Convert.ToInt32(reader[OutputVoucherDetail.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colRatio])) objOutputVoucherDetail.Ratio = Convert.ToDecimal(reader[OutputVoucherDetail.colRatio]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colProductStoreID])) objOutputVoucherDetail.ProductStoreID = Convert.ToString(reader[OutputVoucherDetail.colProductStoreID]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDiscountPercent])) objOutputVoucherDetail.DiscountPercent = Convert.ToDecimal(reader[OutputVoucherDetail.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colQuantity])) objOutputVoucherDetail.Quantity = Convert.ToDecimal(reader[OutputVoucherDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colSalePrice])) objOutputVoucherDetail.SalePrice = Convert.ToDecimal(reader[OutputVoucherDetail.colSalePrice]);
                    //if (!Convert.IsDBNull(reader[OutputVoucherDetail.colTotalAmount])) objOutputVoucherDetail.TotalAmount = Convert.ToDecimal(reader[OutputVoucherDetail.colTotalAmount]);
                    
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDescription])) objOutputVoucherDetail.Description = Convert.ToString(reader[OutputVoucherDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colCreatedUser])) objOutputVoucherDetail.CreatedUser = Convert.ToInt32(reader[OutputVoucherDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colCreatedDate])) objOutputVoucherDetail.CreatedDate = Convert.ToDateTime(reader[OutputVoucherDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colUpdatedUser])) objOutputVoucherDetail.UpdatedUser = Convert.ToInt32(reader[OutputVoucherDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colUpdatedDate])) objOutputVoucherDetail.UpdatedDate = Convert.ToDateTime(reader[OutputVoucherDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[OutputVoucherDetail.colIsDeleted])) objOutputVoucherDetail.IsDeleted = Convert.ToBoolean(reader[OutputVoucherDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDeletedUser])) objOutputVoucherDetail.DeletedUser = Convert.ToInt32(reader[OutputVoucherDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDeletedDate])) objOutputVoucherDetail.DeletedDate = Convert.ToDateTime(reader[OutputVoucherDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colProductCode])) objOutputVoucherDetail.ProductCode = Convert.ToString(reader[OutputVoucherDetail.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colProductName])) objOutputVoucherDetail.ProductName = Convert.ToString(reader[OutputVoucherDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colQuantityUnitName])) objOutputVoucherDetail.QuantityUnitName = Convert.ToString(reader[OutputVoucherDetail.colQuantityUnitName]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colIsPromotion])) objOutputVoucherDetail.IsPromotion = Convert.ToBoolean(reader[OutputVoucherDetail.colIsPromotion]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colCostPrice])) objOutputVoucherDetail.CostPrice = Convert.ToDecimal(reader[OutputVoucherDetail.colCostPrice]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDiscount])) objOutputVoucherDetail.Discount = Convert.ToDecimal(reader[OutputVoucherDetail.colDiscount]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colOrderIndex])) objOutputVoucherDetail.OrderIndex = Convert.ToInt32(reader[OutputVoucherDetail.colOrderIndex]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colBarCode])) objOutputVoucherDetail.BarCode = Convert.ToString(reader[OutputVoucherDetail.colBarCode]).Trim();

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chi tiết phiếu xuất", objEx.ToString());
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
		/// <param name="objOutputVoucherDetail">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(OutputVoucherDetail objOutputVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objOutputVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chi tiết phiếu xuất", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_OutputVoucherDetail -> Insert", Globals.ModuleName);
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
        /// <param name="objOutputVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, OutputVoucherDetail objOutputVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHERDETAIL_ADD");
                objIData.AddParameter("@" + OutputVoucherDetail.colOutputVoucherID, objOutputVoucherDetail.OutputVoucherID);
                objIData.AddParameter("@" + OutputVoucherDetail.colProductStoreID, objOutputVoucherDetail.ProductStoreID);
                objIData.AddParameter("@" + OutputVoucherDetail.colProductUnitID, objOutputVoucherDetail.ProductUnitID);
                objIData.AddParameter("@" + OutputVoucherDetail.colQuantity, objOutputVoucherDetail.Quantity);
                objIData.AddParameter("@" + OutputVoucherDetail.colSalePrice, objOutputVoucherDetail.SalePrice);
                objIData.AddParameter("@" + OutputVoucherDetail.colDiscountPercent, objOutputVoucherDetail.DiscountPercent);
                objIData.AddParameter("@" + OutputVoucherDetail.colVATTypeID, objOutputVoucherDetail.VATTypeID);
                objIData.AddParameter("@" + OutputVoucherDetail.colVAT, objOutputVoucherDetail.VAT);
                objIData.AddParameter("@" + OutputVoucherDetail.colRatio, objOutputVoucherDetail.Ratio);
                objIData.AddParameter("@" + OutputVoucherDetail.colDescription, objOutputVoucherDetail.Description);
                objIData.AddParameter("@" + OutputVoucherDetail.colCreatedUser, objOutputVoucherDetail.CreatedUser);
                objIData.AddParameter("@" + OutputVoucherDetail.colIsPromotion, objOutputVoucherDetail.IsPromotion);
                objIData.AddParameter("@" + OutputVoucherDetail.colCostPrice, objOutputVoucherDetail.CostPrice);
                objIData.AddParameter("@" + OutputVoucherDetail.colDiscount, objOutputVoucherDetail.Discount);
                objIData.AddParameter("@" + OutputVoucherDetail.colProductName, objOutputVoucherDetail.ProductName);
                objIData.AddParameter("@" + OutputVoucherDetail.colOrderIndex, objOutputVoucherDetail.OrderIndex);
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
		/// <param name="objOutputVoucherDetail">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(OutputVoucherDetail objOutputVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objOutputVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chi tiết phiếu xuất", objEx.ToString());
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
        /// <param name="objOutputVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, OutputVoucherDetail objOutputVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHERDETAIL_UPD");
                objIData.AddParameter("@" + OutputVoucherDetail.colOutputVoucherDetailID, objOutputVoucherDetail.OutputVoucherDetailID);
                objIData.AddParameter("@" + OutputVoucherDetail.colOutputVoucherID, objOutputVoucherDetail.OutputVoucherID);
                objIData.AddParameter("@" + OutputVoucherDetail.colProductUnitID, objOutputVoucherDetail.ProductUnitID);
                objIData.AddParameter("@" + OutputVoucherDetail.colProductStoreID, objOutputVoucherDetail.ProductStoreID);
                objIData.AddParameter("@" + OutputVoucherDetail.colQuantity, objOutputVoucherDetail.Quantity);
                objIData.AddParameter("@" + OutputVoucherDetail.colSalePrice, objOutputVoucherDetail.SalePrice);
                objIData.AddParameter("@" + OutputVoucherDetail.colDiscountPercent, objOutputVoucherDetail.DiscountPercent);
                objIData.AddParameter("@" + OutputVoucherDetail.colVATTypeID, objOutputVoucherDetail.VATTypeID);
                objIData.AddParameter("@" + OutputVoucherDetail.colVAT, objOutputVoucherDetail.VAT);
                objIData.AddParameter("@" + OutputVoucherDetail.colIsPromotion, objOutputVoucherDetail.IsPromotion);
                objIData.AddParameter("@" + OutputVoucherDetail.colCostPrice, objOutputVoucherDetail.CostPrice);
                objIData.AddParameter("@" + OutputVoucherDetail.colDiscount, objOutputVoucherDetail.Discount);
                objIData.AddParameter("@" + OutputVoucherDetail.colRatio, objOutputVoucherDetail.Ratio);
                objIData.AddParameter("@" + OutputVoucherDetail.colDescription, objOutputVoucherDetail.Description);
                objIData.AddParameter("@" + OutputVoucherDetail.colUpdatedUser, objOutputVoucherDetail.UpdatedUser);
                objIData.AddParameter("@" + OutputVoucherDetail.colProductName, objOutputVoucherDetail.ProductName);
                objIData.AddParameter("@" + OutputVoucherDetail.colOrderIndex, objOutputVoucherDetail.OrderIndex);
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
        /// <param name="objOutputVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(OutputVoucherDetail objOutputVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objOutputVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chi tiết phiếu xuất", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_OutputVoucherDetail -> Delete", Globals.ModuleName);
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
        /// <param name="objOutputVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, OutputVoucherDetail objOutputVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHERDETAIL_DEL");
                objIData.AddParameter("@" + OutputVoucherDetail.colOutputVoucherDetailID, objOutputVoucherDetail.OutputVoucherDetailID);
                objIData.AddParameter("@" + OutputVoucherDetail.colDeletedUser, objOutputVoucherDetail.DeletedUser);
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
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHERDETAIL_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết phiếu xuất", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<OutputVoucherDetail> lstOutputVoucherDetail, params object[] objKeywords)
        {
            OutputVoucherDetail objOutputVoucherDetail = null;
            if (lstOutputVoucherDetail == null)
                lstOutputVoucherDetail = new List<OutputVoucherDetail>();
            try
            {
                objIData.CreateNewStoredProcedure("PM_OUTPUTVOUCHERDETAIL_GET");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                while (reader.Read())
                {
                    objOutputVoucherDetail = new OutputVoucherDetail();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colOutputVoucherDetailID])) objOutputVoucherDetail.OutputVoucherDetailID = Convert.ToString(reader[OutputVoucherDetail.colOutputVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colOutputVoucherID])) objOutputVoucherDetail.OutputVoucherID = Convert.ToString(reader[OutputVoucherDetail.colOutputVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colProductUnitID])) objOutputVoucherDetail.ProductUnitID = Convert.ToInt32(reader[OutputVoucherDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colProductCode])) objOutputVoucherDetail.ProductCode = Convert.ToString(reader[OutputVoucherDetail.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colProductName])) objOutputVoucherDetail.ProductName = Convert.ToString(reader[OutputVoucherDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colQuantityUnitName])) objOutputVoucherDetail.QuantityUnitName = Convert.ToString(reader[OutputVoucherDetail.colQuantityUnitName]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colVATTypeID])) objOutputVoucherDetail.VATTypeID = Convert.ToInt32(reader[OutputVoucherDetail.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colRatio])) objOutputVoucherDetail.Ratio = Convert.ToDecimal(reader[OutputVoucherDetail.colRatio]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colProductStoreID])) objOutputVoucherDetail.ProductStoreID = Convert.ToString(reader[OutputVoucherDetail.colProductStoreID]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDiscountPercent])) objOutputVoucherDetail.DiscountPercent = Convert.ToDecimal(reader[OutputVoucherDetail.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colQuantity])) objOutputVoucherDetail.Quantity = Convert.ToDecimal(reader[OutputVoucherDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colSalePrice])) objOutputVoucherDetail.SalePrice = Convert.ToDecimal(reader[OutputVoucherDetail.colSalePrice]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colNewPrice])) objOutputVoucherDetail.NewPrice = Convert.ToDecimal(reader[OutputVoucherDetail.colNewPrice]);
                    //if (!Convert.IsDBNull(reader[OutputVoucherDetail.colTotalAmount])) objOutputVoucherDetail.TotalAmount = Convert.ToDecimal(reader[OutputVoucherDetail.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDescription])) objOutputVoucherDetail.Description = Convert.ToString(reader[OutputVoucherDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colCreatedUser])) objOutputVoucherDetail.CreatedUser = Convert.ToInt32(reader[OutputVoucherDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colCreatedDate])) objOutputVoucherDetail.CreatedDate = Convert.ToDateTime(reader[OutputVoucherDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colUpdatedUser])) objOutputVoucherDetail.UpdatedUser = Convert.ToInt32(reader[OutputVoucherDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colUpdatedDate])) objOutputVoucherDetail.UpdatedDate = Convert.ToDateTime(reader[OutputVoucherDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[OutputVoucherDetail.colIsDeleted])) objOutputVoucherDetail.IsDeleted = Convert.ToBoolean(reader[OutputVoucherDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDeletedUser])) objOutputVoucherDetail.DeletedUser = Convert.ToInt32(reader[OutputVoucherDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDeletedDate])) objOutputVoucherDetail.DeletedDate = Convert.ToDateTime(reader[OutputVoucherDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colIsPromotion])) objOutputVoucherDetail.IsPromotion = Convert.ToBoolean(reader[OutputVoucherDetail.colIsPromotion]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colCostPrice])) objOutputVoucherDetail.CostPrice = Convert.ToDecimal(reader[OutputVoucherDetail.colCostPrice]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colDiscount])) objOutputVoucherDetail.Discount = Convert.ToDecimal(reader[OutputVoucherDetail.colDiscount]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colOrderIndex])) objOutputVoucherDetail.OrderIndex = Convert.ToInt32(reader[OutputVoucherDetail.colOrderIndex]);
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colBarCode])) objOutputVoucherDetail.BarCode = Convert.ToString(reader[OutputVoucherDetail.colBarCode]).Trim();
                    if (!Convert.IsDBNull(reader[OutputVoucherDetail.colOldQuantity])) objOutputVoucherDetail.OldQuantity = Convert.ToDecimal(reader[OutputVoucherDetail.colOldQuantity]);

                    lstOutputVoucherDetail.Add(objOutputVoucherDetail);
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
