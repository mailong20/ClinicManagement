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
    public partial class DA_PromotionDetail
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objPromotionDetail">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref PromotionDetail objPromotionDetail, string strPromotionDetailID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PROMOTIONDETAIL_SEL");
                objIData.AddParameter("@" + PromotionDetail.colPromotionDetailID, strPromotionDetailID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objPromotionDetail == null)
                        objPromotionDetail = new PromotionDetail();
                    if (!Convert.IsDBNull(reader[PromotionDetail.colPromotionDetailID])) objPromotionDetail.PromotionDetailID = Convert.ToString(reader[PromotionDetail.colPromotionDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[PromotionDetail.colPromotionID])) objPromotionDetail.PromotionID = Convert.ToInt32(reader[PromotionDetail.colPromotionID]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colSubGroupID])) objPromotionDetail.SubGroupID = Convert.ToInt32(reader[PromotionDetail.colSubGroupID]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colProductUnitID])) objPromotionDetail.ProductUnitID = Convert.ToInt32(reader[PromotionDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colDiscount])) objPromotionDetail.Discount = Convert.ToDecimal(reader[PromotionDetail.colDiscount]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colCreatedUser])) objPromotionDetail.CreatedUser = Convert.ToInt32(reader[PromotionDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colCreatedDate])) objPromotionDetail.CreatedDate = Convert.ToDateTime(reader[PromotionDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colUpdatedUser])) objPromotionDetail.UpdatedUser = Convert.ToInt32(reader[PromotionDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colUpdatedDate])) objPromotionDetail.UpdatedDate = Convert.ToDateTime(reader[PromotionDetail.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colIsDeleted])) objPromotionDetail.IsDeleted = Convert.ToBoolean(reader[PromotionDetail.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colDeletedUser])) objPromotionDetail.DeletedUser = Convert.ToInt32(reader[PromotionDetail.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colDeletedDate])) objPromotionDetail.DeletedDate = Convert.ToDateTime(reader[PromotionDetail.colDeletedDate]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chi tiết CTKM", objEx.ToString());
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
		/// <param name="objPromotionDetail">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(PromotionDetail objPromotionDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objPromotionDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chi tiết CTKM", objEx.ToString());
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
        /// <param name="objPromotionDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, PromotionDetail objPromotionDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PROMOTIONDETAIL_ADD");
                objIData.AddParameter("@" + PromotionDetail.colPromotionID, objPromotionDetail.PromotionID);
                objIData.AddParameter("@" + PromotionDetail.colSubGroupID, objPromotionDetail.SubGroupID);
                objIData.AddParameter("@" + PromotionDetail.colProductUnitID, objPromotionDetail.ProductUnitID);
                objIData.AddParameter("@" + PromotionDetail.colDiscount, objPromotionDetail.Discount);
                objIData.AddParameter("@" + PromotionDetail.colCreatedUser, objPromotionDetail.CreatedUser);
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
		/// <param name="objPromotionDetail">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(PromotionDetail objPromotionDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, objPromotionDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chi tiết CTKM", objEx.ToString());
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
        /// <param name="objPromotionDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, PromotionDetail objPromotionDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PROMOTIONDETAIL_UPD");
                objIData.AddParameter("@" + PromotionDetail.colPromotionDetailID, objPromotionDetail.PromotionDetailID);
                objIData.AddParameter("@" + PromotionDetail.colPromotionID, objPromotionDetail.PromotionID);
                objIData.AddParameter("@" + PromotionDetail.colSubGroupID, objPromotionDetail.SubGroupID);
                objIData.AddParameter("@" + PromotionDetail.colProductUnitID, objPromotionDetail.ProductUnitID);
                objIData.AddParameter("@" + PromotionDetail.colDiscount, objPromotionDetail.Discount);
                objIData.AddParameter("@" + PromotionDetail.colUpdatedUser, objPromotionDetail.UpdatedUser);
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
        /// <param name="objPromotionDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(PromotionDetail objPromotionDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objPromotionDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chi tiết CTKM", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_PromotionDetail -> Delete", Globals.ModuleName);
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
        /// <param name="objPromotionDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, PromotionDetail objPromotionDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PROMOTIONDETAIL_DEL");
                objIData.AddParameter("@" + PromotionDetail.colPromotionDetailID, objPromotionDetail.PromotionDetailID);
                objIData.AddParameter("@" + PromotionDetail.colDeletedUser, objPromotionDetail.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_PROMOTIONDETAIL_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết CTKM", objEx.ToString());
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
		public ResultMessage SearchDataToList(ref List<PromotionDetail> lstPromotionDetail, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            
            try
            {
                objIData.Connect();
                SearchDataToList(objIData, ref lstPromotionDetail, objKeywords);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết CTKM", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<PromotionDetail> lstPromotionDetail, params object[] objKeywords)
        {
            PromotionDetail objPromotionDetail = null;
            try
            {
                objIData.CreateNewStoredProcedure("MD_PROMOTIONDETAIL_SRH");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (lstPromotionDetail == null)
                    lstPromotionDetail = new List<PromotionDetail>();
                while (reader.Read())
                {
                    objPromotionDetail = new PromotionDetail();
                    if (!Convert.IsDBNull(reader[PromotionDetail.colPromotionDetailID])) objPromotionDetail.PromotionDetailID = Convert.ToString(reader[PromotionDetail.colPromotionDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[PromotionDetail.colPromotionID])) objPromotionDetail.PromotionID = Convert.ToInt32(reader[PromotionDetail.colPromotionID]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colSubGroupID])) objPromotionDetail.SubGroupID = Convert.ToInt32(reader[PromotionDetail.colSubGroupID]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colProductUnitID])) objPromotionDetail.ProductUnitID = Convert.ToInt32(reader[PromotionDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colDiscount])) objPromotionDetail.Discount = Convert.ToDecimal(reader[PromotionDetail.colDiscount]);

                    if (!Convert.IsDBNull(reader[PromotionDetail.colCreatedUser])) objPromotionDetail.CreatedUser = Convert.ToInt32(reader[PromotionDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colCreatedDate])) objPromotionDetail.CreatedDate = Convert.ToDateTime(reader[PromotionDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colUpdatedUser])) objPromotionDetail.UpdatedUser = Convert.ToInt32(reader[PromotionDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colUpdatedDate])) objPromotionDetail.UpdatedDate = Convert.ToDateTime(reader[PromotionDetail.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colIsDeleted])) objPromotionDetail.IsDeleted = Convert.ToBoolean(reader[PromotionDetail.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colDeletedUser])) objPromotionDetail.DeletedUser = Convert.ToInt32(reader[PromotionDetail.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colDeletedDate])) objPromotionDetail.DeletedDate = Convert.ToDateTime(reader[PromotionDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[PromotionDetail.colCreatedUserName])) objPromotionDetail.CreatedUserName = Convert.ToString(reader[PromotionDetail.colCreatedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[PromotionDetail.colUpdatedUserName])) objPromotionDetail.UpdatedUserName = Convert.ToString(reader[PromotionDetail.colUpdatedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[PromotionDetail.colDeletedUserName])) objPromotionDetail.DeletedUserName = Convert.ToString(reader[PromotionDetail.colDeletedUserName]).Trim();
                    lstPromotionDetail.Add(objPromotionDetail);
                }
                reader.Close();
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
		/// <param name="objProduct">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(List<PromotionDetail> PromotionDetailList, int intUpdatedUser)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                if (PromotionDetailList != null && PromotionDetailList.Count() > 0)
                {
                    foreach (PromotionDetail objPromotionDetail in PromotionDetailList)
                    {
                        objPromotionDetail.UpdatedUser = intUpdatedUser;
                        new DA_PromotionDetail().Update(objIData, objPromotionDetail);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin sản phẩm", objEx.ToString());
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
