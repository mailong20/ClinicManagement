using ClinicManagement.BO.MD;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ClinicManagement.DA.MD
{
    public partial class DA_PriceList
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objPriceList">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref PriceList objPriceList, int intPriceListID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRICELIST_SEL");
                objIData.AddParameter("@" + PriceList.colPriceListID, intPriceListID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objPriceList == null)
                        objPriceList = new PriceList();
                    if (!Convert.IsDBNull(reader[PriceList.colPriceListID])) objPriceList.PriceListID = Convert.ToInt32(reader[PriceList.colPriceListID]);
                    if (!Convert.IsDBNull(reader[PriceList.colPriceListName])) objPriceList.PriceListName = Convert.ToString(reader[PriceList.colPriceListName]).Trim();
                    if (!Convert.IsDBNull(reader[PriceList.colCustomerGroupIDList])) objPriceList.CustomerGroupIDList = Convert.ToString(reader[PriceList.colCustomerGroupIDList]).Trim();
                    if (!Convert.IsDBNull(reader[PriceList.colFromDate])) objPriceList.FromDate = Convert.ToDateTime(reader[PriceList.colFromDate]);
                    if (!Convert.IsDBNull(reader[PriceList.colToDate])) objPriceList.ToDate = Convert.ToDateTime(reader[PriceList.colToDate]);
                    if (!Convert.IsDBNull(reader[PriceList.colIsActive])) objPriceList.IsActive = Convert.ToBoolean(reader[PriceList.colIsActive]);
                    if (!Convert.IsDBNull(reader[PriceList.colCreatedUser])) objPriceList.CreatedUser = Convert.ToInt32(reader[PriceList.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[PriceList.colCreatedDate])) objPriceList.CreatedDate = Convert.ToDateTime(reader[PriceList.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[PriceList.colUpdatedUser])) objPriceList.UpdatedUser = Convert.ToInt32(reader[PriceList.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[PriceList.colUpdatedDate])) objPriceList.UpdatedDate = Convert.ToDateTime(reader[PriceList.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[PriceList.colIsDeleted])) objPriceList.IsDeleted = Convert.ToBoolean(reader[PriceList.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[PriceList.colDeletedUser])) objPriceList.DeletedUser = Convert.ToInt32(reader[PriceList.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[PriceList.colDeletedDate])) objPriceList.DeletedDate = Convert.ToDateTime(reader[PriceList.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[PriceList.colIsDecreased])) objPriceList.IsDecreased = Convert.ToBoolean(reader[PriceList.colIsDecreased]);
                    if (!Convert.IsDBNull(reader[PriceList.colIsDiscountPercent])) objPriceList.IsDiscountPercent = Convert.ToBoolean(reader[PriceList.colIsDiscountPercent]);
                    if (!Convert.IsDBNull(reader[PriceList.colDiscount])) objPriceList.Discount = Convert.ToDecimal(reader[PriceList.colDiscount]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin bảng giá", objEx.ToString());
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
		/// <param name="objPriceList">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(PriceList objPriceList)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objPriceList);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin bảng giá", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_PriceList -> Insert", Globals.ModuleName);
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
        /// <param name="objPriceList">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, PriceList objPriceList)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRICELIST_ADD");
                objIData.AddParameter("@" + PriceList.colPriceListName, objPriceList.PriceListName);
                objIData.AddParameter("@" + PriceList.colFromDate, objPriceList.FromDate);
                objIData.AddParameter("@" + PriceList.colToDate, objPriceList.ToDate);
                objIData.AddParameter("@" + PriceList.colIsActive, objPriceList.IsActive);
                objIData.AddParameter("@" + PriceList.colCreatedUser, objPriceList.CreatedUser);
                objIData.AddParameter("@" + PriceList.colCustomerGroupIDList, objPriceList.CustomerGroupIDList);
                objIData.AddParameter("@" + PriceList.colIsDecreased, objPriceList.IsDecreased);
                objIData.AddParameter("@" + PriceList.colIsDiscountPercent, objPriceList.IsDiscountPercent);
                objIData.AddParameter("@" + PriceList.colDiscount, objPriceList.Discount);
                objIData.AddParameter("@" + PriceList.colJsonData, objPriceList.JsonData);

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
		/// <param name="objPriceList">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(PriceList objPriceList)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objPriceList);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin bảng giá", objEx.ToString());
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
        /// <param name="objPriceList">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, PriceList objPriceList)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRICELIST_UPD");
                objIData.AddParameter("@" + PriceList.colPriceListID, objPriceList.PriceListID);
                objIData.AddParameter("@" + PriceList.colPriceListName, objPriceList.PriceListName);
                objIData.AddParameter("@" + PriceList.colFromDate, objPriceList.FromDate);
                objIData.AddParameter("@" + PriceList.colToDate, objPriceList.ToDate);
                objIData.AddParameter("@" + PriceList.colIsActive, objPriceList.IsActive);
                objIData.AddParameter("@" + PriceList.colCustomerGroupIDList, objPriceList.CustomerGroupIDList);
                objIData.AddParameter("@" + PriceList.colUpdatedUser, objPriceList.UpdatedUser);
                objIData.AddParameter("@" + PriceList.colIsDecreased, objPriceList.IsDecreased);
                objIData.AddParameter("@" + PriceList.colIsDiscountPercent, objPriceList.IsDiscountPercent);
                objIData.AddParameter("@" + PriceList.colDiscount, objPriceList.Discount);
                objIData.AddParameter("@" + PriceList.colJsonData, objPriceList.JsonData);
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
        /// <param name="objPriceList">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(PriceList objPriceList)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objPriceList);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin bảng giá", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_PriceList -> Delete", Globals.ModuleName);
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
        /// <param name="objPriceList">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, PriceList objPriceList)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRICELIST_DEL");
                objIData.AddParameter("@" + PriceList.colPriceListID, objPriceList.PriceListID);
                objIData.AddParameter("@" + PriceList.colDeletedUser, objPriceList.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_PRICELIST_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin bảng giá", objEx.ToString());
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
