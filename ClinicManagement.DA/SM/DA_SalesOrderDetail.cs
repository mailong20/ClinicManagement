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
    public partial class DA_SalesOrderDetail
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objSaleOrderDetail">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref SaleOrderDetail objSaleOrderDetail, string strSaleOrderDetailID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SM_SALEORDERDETAIL_SEL");
                objIData.AddParameter("@" + SaleOrderDetail.colSaleOrderDetailID, strSaleOrderDetailID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objSaleOrderDetail == null)
                        objSaleOrderDetail = new SaleOrderDetail();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colSaleOrderDetailID])) objSaleOrderDetail.SaleOrderDetailID = Convert.ToString(reader[SaleOrderDetail.colSaleOrderDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colSaleOrderID])) objSaleOrderDetail.SaleOrderID = Convert.ToString(reader[SaleOrderDetail.colSaleOrderID]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colProductUnitID])) objSaleOrderDetail.ProductUnitID = Convert.ToInt32(reader[SaleOrderDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colProductName])) objSaleOrderDetail.ProductName = Convert.ToString(reader[SaleOrderDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colQuantity])) objSaleOrderDetail.Quantity = Convert.ToDecimal(reader[SaleOrderDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colSalePrice])) objSaleOrderDetail.SalePrice = Convert.ToDecimal(reader[SaleOrderDetail.colSalePrice]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colDescription])) objSaleOrderDetail.Description = Convert.ToString(reader[SaleOrderDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colCreatedUser])) objSaleOrderDetail.CreatedUser = Convert.ToInt32(reader[SaleOrderDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colCreatedDate])) objSaleOrderDetail.CreatedDate = Convert.ToDateTime(reader[SaleOrderDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colUpdatedUser])) objSaleOrderDetail.UpdatedUser = Convert.ToInt32(reader[SaleOrderDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colUpdatedDate])) objSaleOrderDetail.UpdatedDate = Convert.ToDateTime(reader[SaleOrderDetail.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colIsDeleted])) objSaleOrderDetail.IsDeleted = Convert.ToBoolean(reader[SaleOrderDetail.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colDeletedUser])) objSaleOrderDetail.DeletedUser = Convert.ToInt32(reader[SaleOrderDetail.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colDeletedDate])) objSaleOrderDetail.DeletedDate = Convert.ToDateTime(reader[SaleOrderDetail.colDeletedDate]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chi tiết đơn hàng", objEx.ToString());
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
		/// <param name="objSaleOrderDetail">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(SaleOrderDetail objSaleOrderDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objSaleOrderDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chi tiết đơn hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_SaleOrderDetail -> Insert", Globals.ModuleName);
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
        /// <param name="objSaleOrderDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, SaleOrderDetail objSaleOrderDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDERDETAIL_ADD");
                objIData.AddParameter("@" + SaleOrderDetail.colSaleOrderID, objSaleOrderDetail.SaleOrderID);
                objIData.AddParameter("@" + SaleOrderDetail.colProductUnitID, objSaleOrderDetail.ProductUnitID);
                objIData.AddParameter("@" + SaleOrderDetail.colProductName, objSaleOrderDetail.ProductName);
                objIData.AddParameter("@" + SaleOrderDetail.colQuantity, objSaleOrderDetail.Quantity);
                objIData.AddParameter("@" + SaleOrderDetail.colSalePrice, objSaleOrderDetail.SalePrice);
                objIData.AddParameter("@" + SaleOrderDetail.colDescription, objSaleOrderDetail.Description);
                objIData.AddParameter("@" + SaleOrderDetail.colCreatedUser, objSaleOrderDetail.CreatedUser);
                objIData.AddParameter("@" + SaleOrderDetail.colCampaignID, objSaleOrderDetail.CampaignID);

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
		/// <param name="objSaleOrderDetail">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(SaleOrderDetail objSaleOrderDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objSaleOrderDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chi tiết đơn hàng", objEx.ToString());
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
        /// <param name="objSaleOrderDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, SaleOrderDetail objSaleOrderDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDERDETAIL_UPD");
                objIData.AddParameter("@" + SaleOrderDetail.colSaleOrderDetailID, objSaleOrderDetail.SaleOrderDetailID);
                objIData.AddParameter("@" + SaleOrderDetail.colSaleOrderID, objSaleOrderDetail.SaleOrderID);
                objIData.AddParameter("@" + SaleOrderDetail.colProductUnitID, objSaleOrderDetail.ProductUnitID);
                objIData.AddParameter("@" + SaleOrderDetail.colProductName, objSaleOrderDetail.ProductName);
                objIData.AddParameter("@" + SaleOrderDetail.colQuantity, objSaleOrderDetail.Quantity);
                objIData.AddParameter("@" + SaleOrderDetail.colSalePrice, objSaleOrderDetail.SalePrice);
                objIData.AddParameter("@" + SaleOrderDetail.colDescription, objSaleOrderDetail.Description);
                objIData.AddParameter("@" + SaleOrderDetail.colUpdatedUser, objSaleOrderDetail.UpdatedUser);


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
        /// <param name="objSaleOrderDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(SaleOrderDetail objSaleOrderDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objSaleOrderDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chi tiết đơn hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_SaleOrderDetail -> Delete", Globals.ModuleName);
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
        /// <param name="objSaleOrderDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, SaleOrderDetail objSaleOrderDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDERDETAIL_DEL");
                objIData.AddParameter("@" + SaleOrderDetail.colSaleOrderDetailID, objSaleOrderDetail.SaleOrderDetailID);
                objIData.AddParameter("@" + SaleOrderDetail.colDeletedUser, objSaleOrderDetail.DeletedUser);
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
                objIData.CreateNewStoredProcedure("SM_SALEORDERDETAIL_SRH");
                //objIData.CreateNewStoredProcedure("SM_SALEORDERDETAIL_TEST");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết đơn hàng", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<SaleOrderDetail> lstSaleOrderDetail, params object[] objKeywords)
        {
            SaleOrderDetail objSaleOrderDetail = null;
            if (lstSaleOrderDetail == null)
                lstSaleOrderDetail = new List<SaleOrderDetail>();
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDERDETAIL_GET");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                while (reader.Read())
                {
                    objSaleOrderDetail = new SaleOrderDetail();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colSaleOrderDetailID])) objSaleOrderDetail.SaleOrderDetailID = Convert.ToString(reader[SaleOrderDetail.colSaleOrderDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colSaleOrderID])) objSaleOrderDetail.SaleOrderID = Convert.ToString(reader[SaleOrderDetail.colSaleOrderID]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colProductUnitID])) objSaleOrderDetail.ProductUnitID = Convert.ToInt32(reader[SaleOrderDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colProductName])) objSaleOrderDetail.ProductName = Convert.ToString(reader[SaleOrderDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colQuantity])) objSaleOrderDetail.Quantity = Convert.ToDecimal(reader[SaleOrderDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colSalePrice])) objSaleOrderDetail.SalePrice = Convert.ToDecimal(reader[SaleOrderDetail.colSalePrice]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colDescription])) objSaleOrderDetail.Description = Convert.ToString(reader[SaleOrderDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colCreatedUser])) objSaleOrderDetail.CreatedUser = Convert.ToInt32(reader[SaleOrderDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colCreatedDate])) objSaleOrderDetail.CreatedDate = Convert.ToDateTime(reader[SaleOrderDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colUpdatedUser])) objSaleOrderDetail.UpdatedUser = Convert.ToInt32(reader[SaleOrderDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colUpdatedDate])) objSaleOrderDetail.UpdatedDate = Convert.ToDateTime(reader[SaleOrderDetail.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colIsDeleted])) objSaleOrderDetail.IsDeleted = Convert.ToBoolean(reader[SaleOrderDetail.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colDeletedUser])) objSaleOrderDetail.DeletedUser = Convert.ToInt32(reader[SaleOrderDetail.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colDeletedDate])) objSaleOrderDetail.DeletedDate = Convert.ToDateTime(reader[SaleOrderDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[SaleOrderDetail.colQuantityUnitName])) objSaleOrderDetail.QuantityUnitName = Convert.ToString(reader[SaleOrderDetail.colQuantityUnitName]);
                    lstSaleOrderDetail.Add(objSaleOrderDetail);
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
