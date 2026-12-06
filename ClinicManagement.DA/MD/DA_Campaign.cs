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
    public partial class DA_Campaign
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objCampaign">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Campaign objCampaign, int intCampaignID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_CAMPAIGN_SEL");
                objIData.AddParameter("@" + Campaign.colCampaignID, intCampaignID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objCampaign == null)
                        objCampaign = new Campaign();
                    if (!Convert.IsDBNull(reader[Campaign.colCampaignID])) objCampaign.CampaignID = Convert.ToInt32(reader[Campaign.colCampaignID]);
                    if (!Convert.IsDBNull(reader[Campaign.colCampaignName])) objCampaign.CampaignName = Convert.ToString(reader[Campaign.colCampaignName]).Trim();
                    if (!Convert.IsDBNull(reader[Campaign.colCampaignNameChar])) objCampaign.CampaignNameChar = Convert.ToString(reader[Campaign.colCampaignNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Campaign.colDescription])) objCampaign.Description = Convert.ToString(reader[Campaign.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Campaign.colIsActive])) objCampaign.IsActive = Convert.ToBoolean(reader[Campaign.colIsActive]);
                    if (!Convert.IsDBNull(reader[Campaign.colCreatedUser])) objCampaign.CreatedUser = Convert.ToInt32(reader[Campaign.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Campaign.colCreatedDate])) objCampaign.CreatedDate = Convert.ToDateTime(reader[Campaign.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Campaign.colUpdatedUser])) objCampaign.UpdatedUser = Convert.ToInt32(reader[Campaign.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Campaign.colUpdatedDate])) objCampaign.UpdatedDate = Convert.ToDateTime(reader[Campaign.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Campaign.colIsDeleted])) objCampaign.IsDeleted = Convert.ToBoolean(reader[Campaign.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Campaign.colDeletedUser])) objCampaign.DeletedUser = Convert.ToInt32(reader[Campaign.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Campaign.colDeletedDate])) objCampaign.DeletedDate = Convert.ToDateTime(reader[Campaign.colDeletedDate]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chiến dịch", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        /// <summary>
        /// Nạp thông tin 
        /// </summary>
        /// <param name="objCampaign">Đối tượng trả về</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage LoadTotalInfo(ref Campaign objCampaign, int intCampaignID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_CAMPAIGN_SEL");
                objIData.AddParameter("@" + Campaign.colCampaignID, intCampaignID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objCampaign == null)
                        objCampaign = new Campaign();
                    if (!Convert.IsDBNull(reader[Campaign.colCampaignID])) objCampaign.CampaignID = Convert.ToInt32(reader[Campaign.colCampaignID]);
                    if (!Convert.IsDBNull(reader[Campaign.colCampaignName])) objCampaign.CampaignName = Convert.ToString(reader[Campaign.colCampaignName]).Trim();
                    if (!Convert.IsDBNull(reader[Campaign.colCampaignNameChar])) objCampaign.CampaignNameChar = Convert.ToString(reader[Campaign.colCampaignNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Campaign.colDescription])) objCampaign.Description = Convert.ToString(reader[Campaign.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Campaign.colIsActive])) objCampaign.IsActive = Convert.ToBoolean(reader[Campaign.colIsActive]);
                    if (!Convert.IsDBNull(reader[Campaign.colCreatedUser])) objCampaign.CreatedUser = Convert.ToInt32(reader[Campaign.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Campaign.colCreatedDate])) objCampaign.CreatedDate = Convert.ToDateTime(reader[Campaign.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Campaign.colUpdatedUser])) objCampaign.UpdatedUser = Convert.ToInt32(reader[Campaign.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Campaign.colUpdatedDate])) objCampaign.UpdatedDate = Convert.ToDateTime(reader[Campaign.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Campaign.colIsDeleted])) objCampaign.IsDeleted = Convert.ToBoolean(reader[Campaign.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Campaign.colDeletedUser])) objCampaign.DeletedUser = Convert.ToInt32(reader[Campaign.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Campaign.colDeletedDate])) objCampaign.DeletedDate = Convert.ToDateTime(reader[Campaign.colDeletedDate]);
                }
                reader.Close();

                if (objCampaign != null)
                {
                    List<CampaignDetail> _lstCampaignDetail = null;
                    object[] objKeyword = new object[]
                        {
                            "@CAMPAIGNID", objCampaign.CampaignID,
                            "@KEYWORD", string.Empty
                        };
                    new DA_CampaignDetail().SearchDataToList(objIData, ref _lstCampaignDetail, objKeyword);
                    objCampaign.CampaignDetailList = _lstCampaignDetail;

                }
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chiến dịch", objEx.ToString());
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
		/// <param name="objCampaign">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Campaign objCampaign)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                int intCampaignID = -1;
                Insert(objIData, objCampaign, ref intCampaignID);

                if (intCampaignID > 0)
                {
                    objCampaign.CampaignID = intCampaignID;

                    if (objCampaign.CampaignDetailList != null && objCampaign.CampaignDetailList.Count() > 0)
                    {
                        foreach (CampaignDetail objDetail in objCampaign.CampaignDetailList)
                        {
                            objDetail.CampaignID = intCampaignID;
                            new DA_CampaignDetail().Insert(objIData, objDetail);
                        }
                    }
                    
                }
                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chiến dịch", objEx.ToString());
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
        /// <param name="objCampaign">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Campaign objCampaign, ref int intCampaignID)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CAMPAIGN_ADD");
                objIData.AddParameter("@" + Campaign.colCampaignName, objCampaign.CampaignName);
                objIData.AddParameter("@" + Campaign.colCampaignNameChar, objCampaign.CampaignNameChar);
                objIData.AddParameter("@" + Campaign.colIsActive, objCampaign.IsActive);
                objIData.AddParameter("@" + Campaign.colDescription, objCampaign.Description);
                objIData.AddParameter("@" + Campaign.colCreatedUser, objCampaign.CreatedUser);
                intCampaignID = Convert.ToInt32(objIData.ExecStoreToString());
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
		/// <param name="objCampaign">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Campaign objCampaign)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();
                Update(objIData, objCampaign);

                if (objCampaign.CampaignDetailList != null && objCampaign.CampaignDetailList.Count() > 0)
                {
                    foreach (CampaignDetail objCampaignDetail in objCampaign.CampaignDetailList)
                    {
                        if (objCampaignDetail.CampaignDetailID == 0)
                        {
                            objCampaignDetail.CampaignID = objCampaign.CampaignID;
                            new DA_CampaignDetail().Insert(objIData, objCampaignDetail);
                        }
                        else if (objCampaignDetail.IsDeleted)
                        {
                            objCampaignDetail.DeletedUser = objCampaign.UpdatedUser;
                            new DA_CampaignDetail().Delete(objIData, objCampaignDetail);
                        }
                        else
                        {
                            objCampaignDetail.UpdatedUser = objCampaign.UpdatedUser;
                            new DA_CampaignDetail().Update(objIData, objCampaignDetail);
                        }
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chiến dịch", objEx.ToString());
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
        /// <param name="objCampaign">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Campaign objCampaign)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CAMPAIGN_UPD");
                objIData.AddParameter("@" + Campaign.colCampaignID, objCampaign.CampaignID);
                objIData.AddParameter("@" + Campaign.colCampaignName, objCampaign.CampaignName);
                objIData.AddParameter("@" + Campaign.colCampaignNameChar, objCampaign.CampaignNameChar);
                objIData.AddParameter("@" + Campaign.colIsActive, objCampaign.IsActive);
                objIData.AddParameter("@" + Campaign.colDescription, objCampaign.Description);
                objIData.AddParameter("@" + Campaign.colUpdatedUser, objCampaign.UpdatedUser);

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
        /// <param name="objCampaign">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Campaign objCampaign)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objCampaign);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chiến dịch", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Campaign -> Delete", Globals.ModuleName);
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
        /// <param name="objCampaign">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Campaign objCampaign)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CAMPAIGN_DEL");
                objIData.AddParameter("@" + Campaign.colCampaignID, objCampaign.CampaignID);
                objIData.AddParameter("@" + Campaign.colDeletedUser, objCampaign.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_CAMPAIGN_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chiến dịch", objEx.ToString());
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
