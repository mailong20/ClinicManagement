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
    public partial class DA_InputVoucherDetail
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objInputVoucherDetail">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref InputVoucherDetail objInputVoucherDetail, string strInputVoucherDetailID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHERDETAIL_SEL");
                objIData.AddParameter("@" + InputVoucherDetail.colInputVoucherDetailID, strInputVoucherDetailID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objInputVoucherDetail == null)
                        objInputVoucherDetail = new InputVoucherDetail();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colInputVoucherDetailID])) objInputVoucherDetail.InputVoucherDetailID = Convert.ToString(reader[InputVoucherDetail.colInputVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colInputVoucherID])) objInputVoucherDetail.InputVoucherID = Convert.ToString(reader[InputVoucherDetail.colInputVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colProductUnitID])) objInputVoucherDetail.ProductUnitID = Convert.ToInt32(reader[InputVoucherDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colVATTypeID])) objInputVoucherDetail.VATTypeID = Convert.ToInt32(reader[InputVoucherDetail.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colRatio])) objInputVoucherDetail.Ratio = Convert.ToDecimal(reader[InputVoucherDetail.colRatio]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colProductStoreID])) objInputVoucherDetail.ProductStoreID = Convert.ToString(reader[InputVoucherDetail.colProductStoreID]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colDiscountPercent])) objInputVoucherDetail.DiscountPercent = Convert.ToDecimal(reader[InputVoucherDetail.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colQuantity])) objInputVoucherDetail.Quantity = Convert.ToDecimal(reader[InputVoucherDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colInputPrice])) objInputVoucherDetail.InputPrice = Convert.ToDecimal(reader[InputVoucherDetail.colInputPrice]);
                    //if (!Convert.IsDBNull(reader[InputVoucherDetail.colTotalAmount])) objInputVoucherDetail.TotalAmount = Convert.ToDecimal(reader[InputVoucherDetail.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colDescription])) objInputVoucherDetail.Description = Convert.ToString(reader[InputVoucherDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colCreatedUser])) objInputVoucherDetail.CreatedUser = Convert.ToInt32(reader[InputVoucherDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colCreatedDate])) objInputVoucherDetail.CreatedDate = Convert.ToDateTime(reader[InputVoucherDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colUpdatedUser])) objInputVoucherDetail.UpdatedUser = Convert.ToInt32(reader[InputVoucherDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colUpdatedDate])) objInputVoucherDetail.UpdatedDate = Convert.ToDateTime(reader[InputVoucherDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[InputVoucherDetail.colIsDeleted])) objInputVoucherDetail.IsDeleted = Convert.ToBoolean(reader[InputVoucherDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[InputVoucherDetail.colDeletedUser])) objInputVoucherDetail.DeletedUser = Convert.ToInt32(reader[InputVoucherDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[InputVoucherDetail.colDeletedDate])) objInputVoucherDetail.DeletedDate = Convert.ToDateTime(reader[InputVoucherDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colProductCode])) objInputVoucherDetail.ProductCode = Convert.ToString(reader[InputVoucherDetail.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colProductName])) objInputVoucherDetail.ProductName = Convert.ToString(reader[InputVoucherDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colQuantityUnitName])) objInputVoucherDetail.QuantityUnitName = Convert.ToString(reader[InputVoucherDetail.colQuantityUnitName]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colExpiryDate])) objInputVoucherDetail.ExpiryDate = Convert.ToDateTime(reader[InputVoucherDetail.colExpiryDate]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colOrderIndex])) objInputVoucherDetail.OrderIndex = Convert.ToInt32(reader[InputVoucherDetail.colOrderIndex]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chi tiết phiếu nhập", objEx.ToString());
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
		/// <param name="objInputVoucherDetail">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(InputVoucherDetail objInputVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objInputVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chi tiết phiếu nhập", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_InputVoucherDetail -> Insert", Globals.ModuleName);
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
        /// <param name="objInputVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, InputVoucherDetail objInputVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHERDETAIL_ADD");
                objIData.AddParameter("@" + InputVoucherDetail.colInputVoucherID, objInputVoucherDetail.InputVoucherID);
                objIData.AddParameter("@" + InputVoucherDetail.colProductStoreID, objInputVoucherDetail.ProductStoreID);
                objIData.AddParameter("@" + InputVoucherDetail.colProductUnitID, objInputVoucherDetail.ProductUnitID);
                objIData.AddParameter("@" + InputVoucherDetail.colQuantity, objInputVoucherDetail.Quantity);
                objIData.AddParameter("@" + InputVoucherDetail.colInputPrice, objInputVoucherDetail.InputPrice);
                objIData.AddParameter("@" + InputVoucherDetail.colDiscountPercent, objInputVoucherDetail.DiscountPercent);
                objIData.AddParameter("@" + InputVoucherDetail.colVATTypeID, objInputVoucherDetail.VATTypeID);
                objIData.AddParameter("@" + InputVoucherDetail.colVAT, objInputVoucherDetail.VAT);
                objIData.AddParameter("@" + InputVoucherDetail.colRatio, objInputVoucherDetail.Ratio);
                objIData.AddParameter("@" + InputVoucherDetail.colDescription, objInputVoucherDetail.Description);
                objIData.AddParameter("@" + InputVoucherDetail.colCreatedUser, objInputVoucherDetail.CreatedUser);
                objIData.AddParameter("@" + InputVoucherDetail.colOrderIndex, objInputVoucherDetail.OrderIndex);
                if (objInputVoucherDetail.ExpiryDate == null)
                    objIData.AddParameter("@" + InputVoucherDetail.colExpiryDate, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + InputVoucherDetail.colExpiryDate, objInputVoucherDetail.ExpiryDate);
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
		/// <param name="objInputVoucherDetail">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(InputVoucherDetail objInputVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objInputVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chi tiết phiếu nhập", objEx.ToString());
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
        /// <param name="objInputVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, InputVoucherDetail objInputVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHERDETAIL_UPD");
                objIData.AddParameter("@" + InputVoucherDetail.colInputVoucherDetailID, objInputVoucherDetail.InputVoucherDetailID);
                objIData.AddParameter("@" + InputVoucherDetail.colInputVoucherID, objInputVoucherDetail.InputVoucherID);
                objIData.AddParameter("@" + InputVoucherDetail.colProductUnitID, objInputVoucherDetail.ProductUnitID);
                objIData.AddParameter("@" + InputVoucherDetail.colProductStoreID, objInputVoucherDetail.ProductStoreID);
                objIData.AddParameter("@" + InputVoucherDetail.colQuantity, objInputVoucherDetail.Quantity);
                objIData.AddParameter("@" + InputVoucherDetail.colInputPrice, objInputVoucherDetail.InputPrice);
                objIData.AddParameter("@" + InputVoucherDetail.colVATTypeID, objInputVoucherDetail.VATTypeID);
                objIData.AddParameter("@" + InputVoucherDetail.colVAT, objInputVoucherDetail.VAT);
                objIData.AddParameter("@" + InputVoucherDetail.colRatio, objInputVoucherDetail.Ratio);
                objIData.AddParameter("@" + InputVoucherDetail.colDiscountPercent, objInputVoucherDetail.DiscountPercent);
                objIData.AddParameter("@" + InputVoucherDetail.colDescription, objInputVoucherDetail.Description);
                objIData.AddParameter("@" + InputVoucherDetail.colUpdatedUser, objInputVoucherDetail.UpdatedUser);
                if (objInputVoucherDetail.ExpiryDate == null)
                    objIData.AddParameter("@" + InputVoucherDetail.colExpiryDate, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + InputVoucherDetail.colExpiryDate, objInputVoucherDetail.ExpiryDate);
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
        /// <param name="objInputVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(InputVoucherDetail objInputVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objInputVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chi tiết phiếu nhập", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_InputVoucherDetail -> Delete", Globals.ModuleName);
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
        /// <param name="objInputVoucherDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, InputVoucherDetail objInputVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHERDETAIL_DEL");
                objIData.AddParameter("@" + InputVoucherDetail.colInputVoucherDetailID, objInputVoucherDetail.InputVoucherDetailID);
                objIData.AddParameter("@" + InputVoucherDetail.colDeletedUser, objInputVoucherDetail.DeletedUser);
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
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHERDETAIL_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết phiếu nhập", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        /// <summary>
		/// Tìm kiếm thông tin 
		/// </summary>
		/// <param name="dtbData">Dữ liệu trả về</param>
		/// <param name="objKeywords">Điều kiện tìm kiếm truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage SearchDataToTable(ref DataTable dtbData, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHERDETAIL_GET");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết phiếu nhập", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<InputVoucherDetail> lstInputVoucherDetail, params object[] objKeywords)
        {
            InputVoucherDetail objInputVoucherDetail = null;
            if (lstInputVoucherDetail == null)
                lstInputVoucherDetail = new List<InputVoucherDetail>();
            try
            {
                objIData.CreateNewStoredProcedure("PM_INPUTVOUCHERDETAIL_GET");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                while (reader.Read())
                {
                    objInputVoucherDetail = new InputVoucherDetail();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colInputVoucherDetailID])) objInputVoucherDetail.InputVoucherDetailID = Convert.ToString(reader[InputVoucherDetail.colInputVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colInputVoucherID])) objInputVoucherDetail.InputVoucherID = Convert.ToString(reader[InputVoucherDetail.colInputVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colProductUnitID])) objInputVoucherDetail.ProductUnitID = Convert.ToInt32(reader[InputVoucherDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colProductCode])) objInputVoucherDetail.ProductCode = Convert.ToString(reader[InputVoucherDetail.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colProductName])) objInputVoucherDetail.ProductName = Convert.ToString(reader[InputVoucherDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colQuantityUnitName])) objInputVoucherDetail.QuantityUnitName = Convert.ToString(reader[InputVoucherDetail.colQuantityUnitName]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colVATTypeID])) objInputVoucherDetail.VATTypeID = Convert.ToInt32(reader[InputVoucherDetail.colVATTypeID]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colRatio])) objInputVoucherDetail.Ratio = Convert.ToDecimal(reader[InputVoucherDetail.colRatio]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colProductStoreID])) objInputVoucherDetail.ProductStoreID = Convert.ToString(reader[InputVoucherDetail.colProductStoreID]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colDiscountPercent])) objInputVoucherDetail.DiscountPercent = Convert.ToDecimal(reader[InputVoucherDetail.colDiscountPercent]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colQuantity])) objInputVoucherDetail.Quantity = Convert.ToDecimal(reader[InputVoucherDetail.colQuantity]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colInputPrice])) objInputVoucherDetail.InputPrice = Convert.ToDecimal(reader[InputVoucherDetail.colInputPrice]);
                    //if (!Convert.IsDBNull(reader[InputVoucherDetail.colTotalAmount])) objInputVoucherDetail.TotalAmount = Convert.ToDecimal(reader[InputVoucherDetail.colTotalAmount]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colDescription])) objInputVoucherDetail.Description = Convert.ToString(reader[InputVoucherDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colCreatedUser])) objInputVoucherDetail.CreatedUser = Convert.ToInt32(reader[InputVoucherDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colCreatedDate])) objInputVoucherDetail.CreatedDate = Convert.ToDateTime(reader[InputVoucherDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colUpdatedUser])) objInputVoucherDetail.UpdatedUser = Convert.ToInt32(reader[InputVoucherDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colUpdatedDate])) objInputVoucherDetail.UpdatedDate = Convert.ToDateTime(reader[InputVoucherDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[InputVoucherDetail.colIsDeleted])) objInputVoucherDetail.IsDeleted = Convert.ToBoolean(reader[InputVoucherDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[InputVoucherDetail.colDeletedUser])) objInputVoucherDetail.DeletedUser = Convert.ToInt32(reader[InputVoucherDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[InputVoucherDetail.colDeletedDate])) objInputVoucherDetail.DeletedDate = Convert.ToDateTime(reader[InputVoucherDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colExpiryDate])) objInputVoucherDetail.ExpiryDate = Convert.ToDateTime(reader[InputVoucherDetail.colExpiryDate]);
                    if (!Convert.IsDBNull(reader[InputVoucherDetail.colOrderIndex])) objInputVoucherDetail.OrderIndex = Convert.ToInt32(reader[InputVoucherDetail.colOrderIndex]);
                    lstInputVoucherDetail.Add(objInputVoucherDetail);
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
