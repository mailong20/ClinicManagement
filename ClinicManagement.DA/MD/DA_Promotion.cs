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
    public partial class DA_Promotion
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objPromotion">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Promotion objPromotion, int intPromotionID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PROMOTION_SEL");
                objIData.AddParameter("@" + Promotion.colPromotionID, intPromotionID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objPromotion == null)
                        objPromotion = new Promotion();
                    if (!Convert.IsDBNull(reader[Promotion.colPromotionID])) objPromotion.PromotionID = Convert.ToInt32(reader[Promotion.colPromotionID]);
                    if (!Convert.IsDBNull(reader[Promotion.colPromotionName])) objPromotion.PromotionName = Convert.ToString(reader[Promotion.colPromotionName]).Trim();
                    if (!Convert.IsDBNull(reader[Promotion.colApplyType])) objPromotion.ApplyType = Convert.ToInt32(reader[Promotion.colApplyType]);
                    if (!Convert.IsDBNull(reader[Promotion.colFromDate])) objPromotion.FromDate = Convert.ToDateTime(reader[Promotion.colFromDate]);
                    if (!Convert.IsDBNull(reader[Promotion.colToDate])) objPromotion.ToDate = Convert.ToDateTime(reader[Promotion.colToDate]);
                    if (!Convert.IsDBNull(reader[Promotion.colApplyOnBill])) objPromotion.ApplyOnBill = Convert.ToBoolean(reader[Promotion.colApplyOnBill]);
                    if (!Convert.IsDBNull(reader[Promotion.colIsDiscountPercent])) objPromotion.IsDiscountPercent = Convert.ToBoolean(reader[Promotion.colIsDiscountPercent]);
                    if (!Convert.IsDBNull(reader[Promotion.colDiscount])) objPromotion.Discount = Convert.ToDecimal(reader[Promotion.colDiscount]);
                    if (!Convert.IsDBNull(reader[Promotion.colRoundMode])) objPromotion.RoundMode = Convert.ToInt32(reader[Promotion.colRoundMode]);
                    if (!Convert.IsDBNull(reader[Promotion.colDescription])) objPromotion.Description = Convert.ToString(reader[Promotion.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Promotion.colCreatedUser])) objPromotion.CreatedUser = Convert.ToInt32(reader[Promotion.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Promotion.colCreatedDate])) objPromotion.CreatedDate = Convert.ToDateTime(reader[Promotion.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Promotion.colUpdatedUser])) objPromotion.UpdatedUser = Convert.ToInt32(reader[Promotion.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Promotion.colUpdatedDate])) objPromotion.UpdatedDate = Convert.ToDateTime(reader[Promotion.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Promotion.colIsDeleted])) objPromotion.IsDeleted = Convert.ToBoolean(reader[Promotion.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Promotion.colDeletedUser])) objPromotion.DeletedUser = Convert.ToInt32(reader[Promotion.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Promotion.colDeletedDate])) objPromotion.DeletedDate = Convert.ToDateTime(reader[Promotion.colDeletedDate]);
                    
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chương trình khuyến mãi", objEx.ToString());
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
        /// <param name="objPromotion">Đối tượng trả về</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage LoadTotalInfo(ref Promotion objPromotion, int intPromotionID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PROMOTION_SEL");
                objIData.AddParameter("@" + Promotion.colPromotionID, intPromotionID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objPromotion == null)
                        objPromotion = new Promotion();
                    if (!Convert.IsDBNull(reader[Promotion.colPromotionID])) objPromotion.PromotionID = Convert.ToInt32(reader[Promotion.colPromotionID]);
                    if (!Convert.IsDBNull(reader[Promotion.colPromotionName])) objPromotion.PromotionName = Convert.ToString(reader[Promotion.colPromotionName]).Trim();
                    if (!Convert.IsDBNull(reader[Promotion.colApplyType])) objPromotion.ApplyType = Convert.ToInt32(reader[Promotion.colApplyType]);
                    if (!Convert.IsDBNull(reader[Promotion.colFromDate])) objPromotion.FromDate = Convert.ToDateTime(reader[Promotion.colFromDate]);
                    if (!Convert.IsDBNull(reader[Promotion.colToDate])) objPromotion.ToDate = Convert.ToDateTime(reader[Promotion.colToDate]);
                    if (!Convert.IsDBNull(reader[Promotion.colApplyOnBill])) objPromotion.ApplyOnBill = Convert.ToBoolean(reader[Promotion.colApplyOnBill]);
                    if (!Convert.IsDBNull(reader[Promotion.colIsDiscountPercent])) objPromotion.IsDiscountPercent = Convert.ToBoolean(reader[Promotion.colIsDiscountPercent]);
                    if (!Convert.IsDBNull(reader[Promotion.colDiscount])) objPromotion.Discount = Convert.ToDecimal(reader[Promotion.colDiscount]);
                    if (!Convert.IsDBNull(reader[Promotion.colRoundMode])) objPromotion.RoundMode = Convert.ToInt32(reader[Promotion.colRoundMode]);
                    if (!Convert.IsDBNull(reader[Promotion.colDescription])) objPromotion.Description = Convert.ToString(reader[Promotion.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Promotion.colCreatedUser])) objPromotion.CreatedUser = Convert.ToInt32(reader[Promotion.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Promotion.colCreatedDate])) objPromotion.CreatedDate = Convert.ToDateTime(reader[Promotion.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Promotion.colUpdatedUser])) objPromotion.UpdatedUser = Convert.ToInt32(reader[Promotion.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Promotion.colUpdatedDate])) objPromotion.UpdatedDate = Convert.ToDateTime(reader[Promotion.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Promotion.colIsDeleted])) objPromotion.IsDeleted = Convert.ToBoolean(reader[Promotion.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Promotion.colDeletedUser])) objPromotion.DeletedUser = Convert.ToInt32(reader[Promotion.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Promotion.colDeletedDate])) objPromotion.DeletedDate = Convert.ToDateTime(reader[Promotion.colDeletedDate]);
                }
                reader.Close();

                if (objPromotion != null)
                {
                    List<PromotionDetail> _lstDetail = null;
                    object[] objKeyword = new object[]
                        {
                            "@ISDELETED", 0,
                            "@ISACTIVE", 1,
                            "@PROMOTIONID", objPromotion.PromotionID,
                            "@KEYWORD", string.Empty
                        };
                    new DA_PromotionDetail().SearchDataToList(objIData, ref _lstDetail, objKeyword);
                    objPromotion.PromotionDetailList = _lstDetail;

                   
                }
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chương trình khuyến mãi", objEx.ToString());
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
		/// <param name="objPromotion">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Promotion objPromotion)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                int intPromotionID = -1;
                Insert(objIData, objPromotion, ref intPromotionID);

                if (intPromotionID > 0)
                {
                    objPromotion.PromotionID = intPromotionID;

                    if (objPromotion.PromotionDetailList != null && objPromotion.PromotionDetailList.Count() > 0)
                    {
                        foreach (PromotionDetail objImage in objPromotion.PromotionDetailList)
                        {
                            objImage.CreatedUser = objPromotion.CreatedUser;
                            objImage.PromotionID = intPromotionID;
                            new DA_PromotionDetail().Insert(objIData, objImage);
                        }
                    }

                }
                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chương trình khuyến mãi", objEx.ToString());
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
        /// <param name="objPromotion">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Promotion objPromotion, ref int intPromotionID)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PROMOTION_ADD");
                objIData.AddParameter("@" + Promotion.colPromotionName, objPromotion.PromotionName);
                objIData.AddParameter("@" + Promotion.colApplyType, objPromotion.ApplyType);
                objIData.AddParameter("@" + Promotion.colFromDate, objPromotion.FromDate);
                objIData.AddParameter("@" + Promotion.colToDate, objPromotion.ToDate);
                objIData.AddParameter("@" + Promotion.colApplyOnBill, objPromotion.ApplyOnBill);
                objIData.AddParameter("@" + Promotion.colIsDiscountPercent, objPromotion.IsDiscountPercent);
                objIData.AddParameter("@" + Promotion.colDiscount, objPromotion.Discount);
                objIData.AddParameter("@" + Promotion.colRoundMode, objPromotion.RoundMode);
                objIData.AddParameter("@" + Promotion.colDescription, objPromotion.Description);

                objIData.AddParameter("@" + Promotion.colIsActive, objPromotion.IsActive);
                objIData.AddParameter("@" + Promotion.colCreatedUser, objPromotion.CreatedUser);
                intPromotionID = Convert.ToInt32(objIData.ExecStoreToString());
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
		/// <param name="objPromotion">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Promotion objPromotion)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();
                Update(objIData, objPromotion);

                if (objPromotion.PromotionDetailList != null && objPromotion.PromotionDetailList.Count() > 0)
                {
                    foreach (PromotionDetail objDetail in objPromotion.PromotionDetailList)
                    {
                        if (string.IsNullOrWhiteSpace(objDetail.PromotionDetailID))
                        {
                            objDetail.CreatedUser = objPromotion.CreatedUser;
                            objDetail.PromotionID = objPromotion.PromotionID;
                            new DA_PromotionDetail().Insert(objIData, objDetail);
                        }
                        else if (objDetail.IsDeleted)
                        {
                            objDetail.DeletedUser = objPromotion.DeletedUser;
                            new DA_PromotionDetail().Delete(objIData, objDetail);
                        }
                        else
                        {
                            objDetail.UpdatedUser = objPromotion.UpdatedUser;
                            new DA_PromotionDetail().Update(objIData, objDetail);
                        }
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chương trình khuyến mãi", objEx.ToString());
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
        /// <param name="objPromotion">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Promotion objPromotion)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PROMOTION_UPD");
                objIData.AddParameter("@" + Promotion.colPromotionID, objPromotion.PromotionID);
                objIData.AddParameter("@" + Promotion.colPromotionName, objPromotion.PromotionName);
                objIData.AddParameter("@" + Promotion.colApplyType, objPromotion.ApplyType);
                objIData.AddParameter("@" + Promotion.colFromDate, objPromotion.FromDate);
                objIData.AddParameter("@" + Promotion.colToDate, objPromotion.ToDate);
                objIData.AddParameter("@" + Promotion.colApplyOnBill, objPromotion.ApplyOnBill);
                objIData.AddParameter("@" + Promotion.colIsDiscountPercent, objPromotion.IsDiscountPercent);
                objIData.AddParameter("@" + Promotion.colDiscount, objPromotion.Discount);
                objIData.AddParameter("@" + Promotion.colRoundMode, objPromotion.RoundMode);
                objIData.AddParameter("@" + Promotion.colDescription, objPromotion.Description);
                objIData.AddParameter("@" + Promotion.colIsActive, objPromotion.IsActive);
                objIData.AddParameter("@" + Promotion.colUpdatedUser, objPromotion.UpdatedUser);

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
        /// <param name="objPromotion">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Promotion objPromotion)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objPromotion);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chương trình khuyến mãi", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Promotion -> Delete", Globals.ModuleName);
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
        /// <param name="objPromotion">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Promotion objPromotion)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PROMOTION_DEL");
                objIData.AddParameter("@" + Promotion.colPromotionID, objPromotion.PromotionID);
                objIData.AddParameter("@" + Promotion.colDeletedUser, objPromotion.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_PROMOTION_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chương trình khuyến mãi", objEx.ToString());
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
