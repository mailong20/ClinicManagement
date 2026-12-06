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
    public partial class DA_CampaignDetail
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objCampaignDetail">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref CampaignDetail objCampaignDetail, string strCampaignDetailID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_CAMPAIGNDETAIL_SEL");
                objIData.AddParameter("@" + CampaignDetail.colCampaignDetailID, strCampaignDetailID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objCampaignDetail == null)
                        objCampaignDetail = new CampaignDetail();
                    if (!Convert.IsDBNull(reader[CampaignDetail.colCampaignDetailID])) objCampaignDetail.CampaignDetailID = Convert.ToInt32(reader[CampaignDetail.colCampaignDetailID]);
                    if (!Convert.IsDBNull(reader[CampaignDetail.colCampaignID])) objCampaignDetail.CampaignID = Convert.ToInt32(reader[CampaignDetail.colCampaignID]);
                    if (!Convert.IsDBNull(reader[CampaignDetail.colProductUnitID])) objCampaignDetail.ProductUnitID = Convert.ToInt32(reader[CampaignDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[CampaignDetail.colSalePrice])) objCampaignDetail.SalePrice = Convert.ToDecimal(reader[CampaignDetail.colSalePrice]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colIsActive])) objCampaignDetail.IsActive = Convert.ToBoolean(reader[CampaignDetail.colIsActive]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colCreatedUser])) objCampaignDetail.CreatedUser = Convert.ToInt32(reader[CampaignDetail.colCreatedUser]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colCreatedDate])) objCampaignDetail.CreatedDate = Convert.ToDateTime(reader[CampaignDetail.colCreatedDate]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colUpdatedUser])) objCampaignDetail.UpdatedUser = Convert.ToInt32(reader[CampaignDetail.colUpdatedUser]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colUpdatedDate])) objCampaignDetail.UpdatedDate = Convert.ToDateTime(reader[CampaignDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colIsDeleted])) objCampaignDetail.IsDeleted = Convert.ToBoolean(reader[CampaignDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colDeletedUser])) objCampaignDetail.DeletedUser = Convert.ToInt32(reader[CampaignDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colDeletedDate])) objCampaignDetail.DeletedDate = Convert.ToDateTime(reader[CampaignDetail.colDeletedDate]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chi tiết chiến dịch", objEx.ToString());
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
		/// <param name="objCampaignDetail">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(CampaignDetail objCampaignDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objCampaignDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chi tiết chiến dịch", objEx.ToString());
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
        /// <param name="objCampaignDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, CampaignDetail objCampaignDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CAMPAIGNDETAIL_ADD");
                objIData.AddParameter("@" + CampaignDetail.colProductUnitID, objCampaignDetail.ProductUnitID);
                objIData.AddParameter("@" + CampaignDetail.colCampaignID, objCampaignDetail.CampaignID);
                objIData.AddParameter("@" + CampaignDetail.colSalePrice, objCampaignDetail.SalePrice);
                //objIData.AddParameter("@" + CampaignDetail.colIsActive, objCampaignDetail.IsActive);
                //objIData.AddParameter("@" + CampaignDetail.colCreatedUser, objCampaignDetail.CreatedUser);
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
		/// <param name="objCampaignDetail">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(CampaignDetail objCampaignDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, objCampaignDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chi tiết chiến dịch", objEx.ToString());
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
        /// <param name="objCampaignDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, CampaignDetail objCampaignDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CAMPAIGNDETAIL_UPD");
                objIData.AddParameter("@" + CampaignDetail.colCampaignDetailID, objCampaignDetail.CampaignDetailID);
                objIData.AddParameter("@" + CampaignDetail.colCampaignID, objCampaignDetail.CampaignID);
                objIData.AddParameter("@" + CampaignDetail.colProductUnitID, objCampaignDetail.ProductUnitID);
                objIData.AddParameter("@" + CampaignDetail.colSalePrice, objCampaignDetail.SalePrice);
                //objIData.AddParameter("@" + CampaignDetail.colIsActive, objCampaignDetail.IsActive);
                objIData.AddParameter("@" + CampaignDetail.colUpdatedUser, objCampaignDetail.UpdatedUser);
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
        /// <param name="objCampaignDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(CampaignDetail objCampaignDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objCampaignDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chi tiết chiến dịch", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_CampaignDetail -> Delete", Globals.ModuleName);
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
        /// <param name="objCampaignDetail">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, CampaignDetail objCampaignDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CAMPAIGNDETAIL_DEL");
                objIData.AddParameter("@" + CampaignDetail.colCampaignDetailID, objCampaignDetail.CampaignDetailID);
                objIData.AddParameter("@" + CampaignDetail.colDeletedUser, objCampaignDetail.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_CAMPAIGNDETAIL_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết chiến dịch", objEx.ToString());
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
		public ResultMessage SearchDataToList(ref List<CampaignDetail> lstCampaignDetail, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            
            try
            {
                objIData.Connect();
                SearchDataToList(objIData, ref lstCampaignDetail, objKeywords);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết chiến dịch", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<CampaignDetail> lstCampaignDetail, params object[] objKeywords)
        {
            CampaignDetail objCampaignDetail = null;
            try
            {
                objIData.CreateNewStoredProcedure("MD_CAMPAIGNDETAIL_SRH");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (lstCampaignDetail == null)
                    lstCampaignDetail = new List<CampaignDetail>();
                while (reader.Read())
                {
                    objCampaignDetail = new CampaignDetail();
                    if (!Convert.IsDBNull(reader[CampaignDetail.colCampaignDetailID])) objCampaignDetail.CampaignDetailID = Convert.ToInt32(reader[CampaignDetail.colCampaignDetailID]);
                    if (!Convert.IsDBNull(reader[CampaignDetail.colCampaignID])) objCampaignDetail.CampaignID = Convert.ToInt32(reader[CampaignDetail.colCampaignID]);
                    if (!Convert.IsDBNull(reader[CampaignDetail.colProductUnitID])) objCampaignDetail.ProductUnitID = Convert.ToInt32(reader[CampaignDetail.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[CampaignDetail.colSalePrice])) objCampaignDetail.SalePrice = Convert.ToDecimal(reader[CampaignDetail.colSalePrice]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colIsActive])) objCampaignDetail.IsActive = Convert.ToBoolean(reader[CampaignDetail.colIsActive]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colCreatedUser])) objCampaignDetail.CreatedUser = Convert.ToInt32(reader[CampaignDetail.colCreatedUser]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colCreatedDate])) objCampaignDetail.CreatedDate = Convert.ToDateTime(reader[CampaignDetail.colCreatedDate]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colUpdatedUser])) objCampaignDetail.UpdatedUser = Convert.ToInt32(reader[CampaignDetail.colUpdatedUser]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colUpdatedDate])) objCampaignDetail.UpdatedDate = Convert.ToDateTime(reader[CampaignDetail.colUpdatedDate]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colIsDeleted])) objCampaignDetail.IsDeleted = Convert.ToBoolean(reader[CampaignDetail.colIsDeleted]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colDeletedUser])) objCampaignDetail.DeletedUser = Convert.ToInt32(reader[CampaignDetail.colDeletedUser]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colDeletedDate])) objCampaignDetail.DeletedDate = Convert.ToDateTime(reader[CampaignDetail.colDeletedDate]);
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colCreatedUserName])) objCampaignDetail.CreatedUserName = Convert.ToString(reader[CampaignDetail.colCreatedUserName]).Trim();
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colUpdatedUserName])) objCampaignDetail.UpdatedUserName = Convert.ToString(reader[CampaignDetail.colUpdatedUserName]).Trim();
                    //if (!Convert.IsDBNull(reader[CampaignDetail.colDeletedUserName])) objCampaignDetail.DeletedUserName = Convert.ToString(reader[CampaignDetail.colDeletedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[CampaignDetail.colProductID])) objCampaignDetail.ProductID = Convert.ToInt32(reader[CampaignDetail.colProductID]);
                    if (!Convert.IsDBNull(reader[CampaignDetail.colProductName])) objCampaignDetail.ProductName = Convert.ToString(reader[CampaignDetail.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[CampaignDetail.colQuantityUnitName])) objCampaignDetail.QuantityUnitName = Convert.ToString(reader[CampaignDetail.colQuantityUnitName]).Trim();
                    if (!Convert.IsDBNull(reader[CampaignDetail.colProductCode])) objCampaignDetail.ProductCode = Convert.ToString(reader[CampaignDetail.colProductCode]).Trim();
                    lstCampaignDetail.Add(objCampaignDetail);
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
