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
    public partial class DA_PurchaseOrderDetail
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objPurchaseOrderDetail">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref PurchaseOrderDetail objPurchaseOrderDetail, string strPurchaseOrderDetailID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDERDETAIL_SEL");
                objIData.AddParameter("@" + PurchaseOrderDetail.colPurchaseOrderDetailID, strPurchaseOrderDetailID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objPurchaseOrderDetail == null)
                        objPurchaseOrderDetail = new PurchaseOrderDetail();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colPurchaseOrderDetailID])) objPurchaseOrderDetail.PurchaseOrderDetailID = Convert.ToString(reader[PurchaseOrderDetail.colPurchaseOrderDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colPurchaseOrderID])) objPurchaseOrderDetail.PurchaseOrderID = Convert.ToString(reader[PurchaseOrderDetail.colPurchaseOrderID]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colProductUnitID])) objPurchaseOrderDetail.ProductUnitID = Convert.ToInt32(reader[PurchaseOrderDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colVATTypeID])) objPurchaseOrderDetail.VATTypeID = Convert.ToInt32(reader[PurchaseOrderDetail.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colRatio])) objPurchaseOrderDetail.Ratio = Convert.ToDecimal(reader[PurchaseOrderDetail.colRatio]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colProductStoreID])) objPurchaseOrderDetail.ProductStoreID = Convert.ToString(reader[PurchaseOrderDetail.colProductStoreID]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colDiscountPercent])) objPurchaseOrderDetail.DiscountPercent = Convert.ToDecimal(reader[PurchaseOrderDetail.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colQuantity])) objPurchaseOrderDetail.Quantity = Convert.ToDecimal(reader[PurchaseOrderDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colInputPrice])) objPurchaseOrderDetail.InputPrice = Convert.ToDecimal(reader[PurchaseOrderDetail.colInputPrice]);
                    //if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colTotalAmount])) objPurchaseOrderDetail.TotalAmount = Convert.ToDecimal(reader[PurchaseOrderDetail.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colDescription])) objPurchaseOrderDetail.Description = Convert.ToString(reader[PurchaseOrderDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colCreatedUser])) objPurchaseOrderDetail.CreatedUser = Convert.ToInt32(reader[PurchaseOrderDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colCreatedDate])) objPurchaseOrderDetail.CreatedDate = Convert.ToDateTime(reader[PurchaseOrderDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colUpdatedUser])) objPurchaseOrderDetail.UpdatedUser = Convert.ToInt32(reader[PurchaseOrderDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colUpdatedDate])) objPurchaseOrderDetail.UpdatedDate = Convert.ToDateTime(reader[PurchaseOrderDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colIsDeleted])) objPurchaseOrderDetail.IsDeleted = Convert.ToBoolean(reader[PurchaseOrderDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colDeletedUser])) objPurchaseOrderDetail.DeletedUser = Convert.ToInt32(reader[PurchaseOrderDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colDeletedDate])) objPurchaseOrderDetail.DeletedDate = Convert.ToDateTime(reader[PurchaseOrderDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colProductCode])) objPurchaseOrderDetail.ProductCode = Convert.ToString(reader[PurchaseOrderDetail.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colProductName])) objPurchaseOrderDetail.ProductName = Convert.ToString(reader[PurchaseOrderDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colQuantityUnitName])) objPurchaseOrderDetail.QuantityUnitName = Convert.ToString(reader[PurchaseOrderDetail.colQuantityUnitName]).Trim();

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chi tiết phiếu đặt hàng", objEx.ToString());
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
		/// <param name="objPurchaseOrderDetail">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(PurchaseOrderDetail objPurchaseOrderDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objPurchaseOrderDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chi tiết phiếu đặt hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_PurchaseOrderDetail -> Insert", Globals.ModuleName);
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
        /// <param name="objPurchaseOrderDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, PurchaseOrderDetail objPurchaseOrderDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDERDETAIL_ADD");
                objIData.AddParameter("@" + PurchaseOrderDetail.colPurchaseOrderID, objPurchaseOrderDetail.PurchaseOrderID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colProductStoreID, objPurchaseOrderDetail.ProductStoreID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colProductUnitID, objPurchaseOrderDetail.ProductUnitID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colQuantity, objPurchaseOrderDetail.Quantity);
                objIData.AddParameter("@" + PurchaseOrderDetail.colInputPrice, objPurchaseOrderDetail.InputPrice);
                objIData.AddParameter("@" + PurchaseOrderDetail.colDiscountPercent, objPurchaseOrderDetail.DiscountPercent);
                objIData.AddParameter("@" + PurchaseOrderDetail.colVATTypeID, objPurchaseOrderDetail.VATTypeID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colVAT, objPurchaseOrderDetail.VAT);
                objIData.AddParameter("@" + PurchaseOrderDetail.colRatio, objPurchaseOrderDetail.Ratio);
                objIData.AddParameter("@" + PurchaseOrderDetail.colDescription, objPurchaseOrderDetail.Description);
                objIData.AddParameter("@" + PurchaseOrderDetail.colCreatedUser, objPurchaseOrderDetail.CreatedUser);
                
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
		/// <param name="objPurchaseOrderDetail">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(PurchaseOrderDetail objPurchaseOrderDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objPurchaseOrderDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chi tiết phiếu đặt hàng", objEx.ToString());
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
        /// <param name="objPurchaseOrderDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, PurchaseOrderDetail objPurchaseOrderDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDERDETAIL_UPD");
                objIData.AddParameter("@" + PurchaseOrderDetail.colPurchaseOrderDetailID, objPurchaseOrderDetail.PurchaseOrderDetailID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colPurchaseOrderID, objPurchaseOrderDetail.PurchaseOrderID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colProductUnitID, objPurchaseOrderDetail.ProductUnitID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colProductStoreID, objPurchaseOrderDetail.ProductStoreID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colQuantity, objPurchaseOrderDetail.Quantity);
                objIData.AddParameter("@" + PurchaseOrderDetail.colInputPrice, objPurchaseOrderDetail.InputPrice);
                objIData.AddParameter("@" + PurchaseOrderDetail.colVATTypeID, objPurchaseOrderDetail.VATTypeID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colVAT, objPurchaseOrderDetail.VAT);
                objIData.AddParameter("@" + PurchaseOrderDetail.colRatio, objPurchaseOrderDetail.Ratio);
                objIData.AddParameter("@" + PurchaseOrderDetail.colDiscountPercent, objPurchaseOrderDetail.DiscountPercent);
                objIData.AddParameter("@" + PurchaseOrderDetail.colDescription, objPurchaseOrderDetail.Description);
                objIData.AddParameter("@" + PurchaseOrderDetail.colUpdatedUser, objPurchaseOrderDetail.UpdatedUser);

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
        /// <param name="objPurchaseOrderDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(PurchaseOrderDetail objPurchaseOrderDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objPurchaseOrderDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chi tiết phiếu đặt hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_PurchaseOrderDetail -> Delete", Globals.ModuleName);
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
        /// <param name="objPurchaseOrderDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, PurchaseOrderDetail objPurchaseOrderDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDERDETAIL_DEL");
                objIData.AddParameter("@" + PurchaseOrderDetail.colPurchaseOrderDetailID, objPurchaseOrderDetail.PurchaseOrderDetailID);
                objIData.AddParameter("@" + PurchaseOrderDetail.colDeletedUser, objPurchaseOrderDetail.DeletedUser);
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
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDERDETAIL_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết phiếu đặt hàng", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<PurchaseOrderDetail> lstPurchaseOrderDetail, params object[] objKeywords)
        {
            PurchaseOrderDetail objPurchaseOrderDetail = null;
            if (lstPurchaseOrderDetail == null)
                lstPurchaseOrderDetail = new List<PurchaseOrderDetail>();
            try
            {
                objIData.CreateNewStoredProcedure("PM_PURCHASEORDERDETAIL_GET");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                while (reader.Read())
                {
                    objPurchaseOrderDetail = new PurchaseOrderDetail();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colPurchaseOrderDetailID])) objPurchaseOrderDetail.PurchaseOrderDetailID = Convert.ToString(reader[PurchaseOrderDetail.colPurchaseOrderDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colPurchaseOrderID])) objPurchaseOrderDetail.PurchaseOrderID = Convert.ToString(reader[PurchaseOrderDetail.colPurchaseOrderID]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colProductUnitID])) objPurchaseOrderDetail.ProductUnitID = Convert.ToInt32(reader[PurchaseOrderDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colProductCode])) objPurchaseOrderDetail.ProductCode = Convert.ToString(reader[PurchaseOrderDetail.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colProductName])) objPurchaseOrderDetail.ProductName = Convert.ToString(reader[PurchaseOrderDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colQuantityUnitName])) objPurchaseOrderDetail.QuantityUnitName = Convert.ToString(reader[PurchaseOrderDetail.colQuantityUnitName]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colVATTypeID])) objPurchaseOrderDetail.VATTypeID = Convert.ToInt32(reader[PurchaseOrderDetail.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colRatio])) objPurchaseOrderDetail.Ratio = Convert.ToDecimal(reader[PurchaseOrderDetail.colRatio]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colProductStoreID])) objPurchaseOrderDetail.ProductStoreID = Convert.ToString(reader[PurchaseOrderDetail.colProductStoreID]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colDiscountPercent])) objPurchaseOrderDetail.DiscountPercent = Convert.ToDecimal(reader[PurchaseOrderDetail.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colQuantity])) objPurchaseOrderDetail.Quantity = Convert.ToDecimal(reader[PurchaseOrderDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colInputPrice])) objPurchaseOrderDetail.InputPrice = Convert.ToDecimal(reader[PurchaseOrderDetail.colInputPrice]);
                    //if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colTotalAmount])) objPurchaseOrderDetail.TotalAmount = Convert.ToDecimal(reader[PurchaseOrderDetail.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colDescription])) objPurchaseOrderDetail.Description = Convert.ToString(reader[PurchaseOrderDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colCreatedUser])) objPurchaseOrderDetail.CreatedUser = Convert.ToInt32(reader[PurchaseOrderDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colCreatedDate])) objPurchaseOrderDetail.CreatedDate = Convert.ToDateTime(reader[PurchaseOrderDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colUpdatedUser])) objPurchaseOrderDetail.UpdatedUser = Convert.ToInt32(reader[PurchaseOrderDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colUpdatedDate])) objPurchaseOrderDetail.UpdatedDate = Convert.ToDateTime(reader[PurchaseOrderDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colIsDeleted])) objPurchaseOrderDetail.IsDeleted = Convert.ToBoolean(reader[PurchaseOrderDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colDeletedUser])) objPurchaseOrderDetail.DeletedUser = Convert.ToInt32(reader[PurchaseOrderDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[PurchaseOrderDetail.colDeletedDate])) objPurchaseOrderDetail.DeletedDate = Convert.ToDateTime(reader[PurchaseOrderDetail.colDeletedDate]);
                    
                    lstPurchaseOrderDetail.Add(objPurchaseOrderDetail);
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
