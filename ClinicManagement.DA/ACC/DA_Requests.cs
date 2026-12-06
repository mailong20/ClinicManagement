using ClinicManagement.BO.ACC;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ClinicManagement.DA.ACC
{
    public partial class DA_Requests
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objRequests">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Requests objRequests, int intRequestsID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("ACC_REQUESTS_SEL");
                objIData.AddParameter("@" + Requests.colRequestID, intRequestsID.ToString());
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objRequests == null)
                        objRequests = new Requests();
                    if (!Convert.IsDBNull(reader[Requests.colRequestID])) objRequests.RequestID = Convert.ToInt32(reader[Requests.colRequestID]);
                    if (!Convert.IsDBNull(reader[Requests.colRequestUser])) objRequests.RequestUser = Convert.ToInt32(reader[Requests.colRequestUser]);
                    if (!Convert.IsDBNull(reader[Requests.colRequestDate])) objRequests.RequestDate = Convert.ToDateTime(reader[Requests.colRequestDate]);
                    if (!Convert.IsDBNull(reader[Requests.colAmount])) objRequests.Amount = Convert.ToDecimal(reader[Requests.colAmount]);
                    if (!Convert.IsDBNull(reader[Requests.colBankAccountName])) objRequests.BankAccountName = Convert.ToString(reader[Requests.colBankAccountName]).Trim();
                    if (!Convert.IsDBNull(reader[Requests.colBankID])) objRequests.BankID = Convert.ToInt32(reader[Requests.colBankID]);
                    if (!Convert.IsDBNull(reader[Requests.colBankAccount])) objRequests.BankAccount = Convert.ToString(reader[Requests.colBankAccount]).Trim();
                    if (!Convert.IsDBNull(reader[Requests.colBankName])) objRequests.BankName = Convert.ToString(reader[Requests.colBankName]).Trim();
                    if (!Convert.IsDBNull(reader[Requests.colReviewedUser])) objRequests.ReviewedUser = Convert.ToInt32(reader[Requests.colReviewedUser]);
                    if (!Convert.IsDBNull(reader[Requests.colReviewedDate])) objRequests.ReviewedDate = Convert.ToDateTime(reader[Requests.colReviewedDate]);
                    if (!Convert.IsDBNull(reader[Requests.colStatus])) objRequests.Status = Convert.ToString(reader[Requests.colStatus]).Trim();
                    if (!Convert.IsDBNull(reader[Requests.colReviewedNote])) objRequests.ReviewedNote = Convert.ToString(reader[Requests.colReviewedNote]).Trim();
                    if (!Convert.IsDBNull(reader[Requests.colTransfUser])) objRequests.TransfUser = Convert.ToInt32(reader[Requests.colTransfUser]);
                    if (!Convert.IsDBNull(reader[Requests.colTransfAmount])) objRequests.TransfAmount = Convert.ToDecimal(reader[Requests.colTransfAmount]);
                    if (!Convert.IsDBNull(reader[Requests.colTransfDate])) objRequests.TransfDate = Convert.ToDateTime(reader[Requests.colTransfDate]);
                    if (!Convert.IsDBNull(reader[Requests.colCreatedUser])) objRequests.CreatedUser = Convert.ToInt32(reader[Requests.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Requests.colCreatedDate])) objRequests.CreatedDate = Convert.ToDateTime(reader[Requests.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Requests.colUpdatedUser])) objRequests.UpdatedUser = Convert.ToInt32(reader[Requests.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Requests.colUpdatedDate])) objRequests.UpdatedDate = Convert.ToDateTime(reader[Requests.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Requests.colIsDeleted])) objRequests.IsDeleted = Convert.ToBoolean(reader[Requests.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Requests.colDeletedUser])) objRequests.DeletedUser = Convert.ToInt32(reader[Requests.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Requests.colDeletedDate])) objRequests.DeletedDate = Convert.ToDateTime(reader[Requests.colDeletedDate]);

                    if (!Convert.IsDBNull(reader[Requests.colRequestUserName])) objRequests.RequestUserName = Convert.ToString(reader[Requests.colRequestUserName]).Trim();
                    if (!Convert.IsDBNull(reader[Requests.colReviewedUserName])) objRequests.ReviewedUserName = Convert.ToString(reader[Requests.colReviewedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[Requests.colTransfUserName])) objRequests.TransfUserName = Convert.ToString(reader[Requests.colTransfUserName]).Trim();

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin phiếu", objEx.ToString());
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
		/// <param name="objRequests">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Requests objRequests)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();
                Insert(objIData, objRequests);

                BO.SYS.Notification objNoti = new BO.SYS.Notification()
                {
                    UserID = 0,
                    TitleText = "Yêu cầu xin chi phí",
                    ContentText = objRequests.RequestUserName + " xin chi phí với số tiền: " + objRequests.Amount.ToString("N0") + "đ",
                    FormName = "",
                    CreatedUser = objRequests.CreatedUser,
                    IsAllUser = false,
                    Office = "<KT><QL>",
                    IsActive = true,
                    NotiType = 0 // Alarm
                };

                new SYS.DA_Notification().Insert(objIData, objNoti);

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin phiếu", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Requests -> Insert", Globals.ModuleName);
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
        /// <param name="objRequests">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Requests objRequests)
        {
            try
            {
                objIData.CreateNewStoredProcedure("ACC_REQUESTS_ADD");
                objIData.AddParameter("@" + Requests.colRequestUser, objRequests.RequestUser);
                objIData.AddParameter("@" + Requests.colRequestDate, objRequests.RequestDate);
                objIData.AddParameter("@" + Requests.colAmount, objRequests.Amount);
                objIData.AddParameter("@" + Requests.colBankAccountName, objRequests.BankAccountName);
                objIData.AddParameter("@" + Requests.colBankID, objRequests.BankID);
                objIData.AddParameter("@" + Requests.colBankAccount, objRequests.BankAccount);
                objIData.AddParameter("@" + Requests.colBankName, objRequests.BankName);
                objIData.AddParameter("@" + Requests.colReviewedUser, objRequests.ReviewedUser);
                if (objRequests.ReviewedDate == null)
                    objIData.AddParameter("@" + Requests.colReviewedDate, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + Requests.colReviewedDate, objRequests.ReviewedDate);
                objIData.AddParameter("@" + Requests.colStatus, objRequests.Status);
                objIData.AddParameter("@" + Requests.colReviewedNote, objRequests.ReviewedNote);
                objIData.AddParameter("@" + Requests.colTransfUser, objRequests.TransfUser);
                objIData.AddParameter("@" + Requests.colTransfAmount, objRequests.TransfAmount);
                if (objRequests.TransfDate == null)
                    objIData.AddParameter("@" + Requests.colTransfDate, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + Requests.colTransfDate, objRequests.TransfDate);
                objIData.AddParameter("@" + Requests.colCreatedUser, objRequests.CreatedUser);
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
		/// <param name="objRequests">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Requests objRequests)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                objIData.BeginTransaction();

                Update(objIData, objRequests);

                if (objRequests.Status != "N" & !objRequests.IsDeleted)
                {
                    BO.SYS.Notification objNoti = new BO.SYS.Notification()
                    {
                        UserID = objRequests.RequestUser,
                        FormName = "",
                        CreatedUser = objRequests.UpdatedUser,
                        IsAllUser = false,
                        Office = "",
                        IsActive = true
                    };

                    if (objRequests.Status == "A")
                    {
                        objNoti.NotiType = 1;
                        objNoti.TitleText = "Duyệt yêu cầu xin chi phí";
                        objNoti.ContentText = objRequests.ReviewedUserName + " đồng ý yêu cầu xin chi phí với số tiền: " + objRequests.TransfAmount.ToString("N0") + "đ";
                    }
                    else
                    {
                        objNoti.NotiType = 2;
                        objNoti.TitleText = "Duyệt yêu cầu xin chi phí";
                        objNoti.ContentText = objRequests.ReviewedUserName + " từ chối yêu cầu xin chi phí với số tiền: " + objRequests.Amount.ToString("N0") + "đ";
                    }

                    new SYS.DA_Notification().Insert(objIData, objNoti);
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin phiếu", objEx.ToString());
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
        /// <param name="objRequests">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Requests objRequests)
        {
            try
            {
                objIData.CreateNewStoredProcedure("ACC_REQUESTS_UPD");
                objIData.AddParameter("@" + Requests.colRequestID, objRequests.RequestID);
                objIData.AddParameter("@" + Requests.colRequestUser, objRequests.RequestUser);
                objIData.AddParameter("@" + Requests.colRequestDate, objRequests.RequestDate);
                objIData.AddParameter("@" + Requests.colAmount, objRequests.Amount);
                objIData.AddParameter("@" + Requests.colBankID, objRequests.BankID);
                objIData.AddParameter("@" + Requests.colBankAccount, objRequests.BankAccount);
                objIData.AddParameter("@" + Requests.colBankAccountName, objRequests.BankAccountName);
                objIData.AddParameter("@" + Requests.colBankName, objRequests.BankName);
                objIData.AddParameter("@" + Requests.colReviewedUser, objRequests.ReviewedUser);
                if (objRequests.ReviewedDate == null)
                    objIData.AddParameter("@" + Requests.colReviewedDate, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + Requests.colReviewedDate, objRequests.ReviewedDate);
                objIData.AddParameter("@" + Requests.colStatus, objRequests.Status);
                objIData.AddParameter("@" + Requests.colReviewedNote, objRequests.ReviewedNote);
                objIData.AddParameter("@" + Requests.colTransfUser, objRequests.TransfUser);
                objIData.AddParameter("@" + Requests.colTransfAmount, objRequests.TransfAmount);
                if (objRequests.TransfDate == null)
                    objIData.AddParameter("@" + Requests.colTransfDate, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + Requests.colTransfDate, objRequests.TransfDate);
                objIData.AddParameter("@" + Requests.colUpdatedUser, objRequests.UpdatedUser);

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
        /// <param name="objRequests">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Requests objRequests)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objRequests);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin phiếu", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Requests -> Delete", Globals.ModuleName);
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
        /// <param name="objRequests">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Requests objRequests)
        {
            try
            {
                objIData.CreateNewStoredProcedure("ACC_REQUESTS_DEL");
                objIData.AddParameter("@" + Requests.colRequestID, objRequests.RequestID);
                objIData.AddParameter("@" + Requests.colDeletedUser, objRequests.DeletedUser);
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
                objIData.CreateNewStoredProcedure("ACC_REQUESTS_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin phiếu", objEx.ToString());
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
