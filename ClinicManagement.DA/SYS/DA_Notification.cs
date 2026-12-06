using ClinicManagement.BO.SYS;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ClinicManagement.DA.SYS
{
    public partial class DA_Notification
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objNotification">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Notification objNotification, int intNotificationID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SYS_NOTIFICATION_SEL");
                objIData.AddParameter("@" + Notification.colNotificationID, intNotificationID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objNotification == null)
                        objNotification = new Notification();
                    if (!Convert.IsDBNull(reader[Notification.colNotificationID])) objNotification.NotificationID = Convert.ToString(reader[Notification.colNotificationID]).Trim();
                    if (!Convert.IsDBNull(reader[Notification.colUserID])) objNotification.UserID = Convert.ToInt32(reader[Notification.colUserID]);
                    if (!Convert.IsDBNull(reader[Notification.colTitleText])) objNotification.TitleText = Convert.ToString(reader[Notification.colTitleText]).Trim();
                    if (!Convert.IsDBNull(reader[Notification.colContentText])) objNotification.ContentText = Convert.ToString(reader[Notification.colContentText]).Trim();
                    if (!Convert.IsDBNull(reader[Notification.colNotiType])) objNotification.NotiType = Convert.ToInt32(reader[Notification.colNotiType]);
                    if (!Convert.IsDBNull(reader[Notification.colFormName])) objNotification.FormName = Convert.ToString(reader[Notification.colFormName]).Trim();
                    if (!Convert.IsDBNull(reader[Notification.colIsActive])) objNotification.IsActive = Convert.ToBoolean(reader[Notification.colIsActive]);
                    if (!Convert.IsDBNull(reader[Notification.colCreatedUser])) objNotification.CreatedUser = Convert.ToInt32(reader[Notification.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Notification.colCreatedDate])) objNotification.CreatedDate = Convert.ToDateTime(reader[Notification.colCreatedDate]);
                    //if (!Convert.IsDBNull(reader[Notification.colIsAllUser])) objNotification.IsAllUser = Convert.ToBoolean(reader[Notification.colIsAllUser]);
                    //if (!Convert.IsDBNull(reader[Notification.colOffice])) objNotification.Office = Convert.ToString(reader[Notification.colOffice]).Trim();

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin Notification", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Notification -> LoadInfo", Globals.ModuleName);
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
		/// <param name="objNotification">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Get(ref Notification objNotification, int intUserID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SYS_NOTIFICATION_GET");
                objIData.AddParameter("@" + Notification.colUserID, intUserID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objNotification == null)
                        objNotification = new Notification();
                    if (!Convert.IsDBNull(reader[Notification.colNotificationID])) objNotification.NotificationID = Convert.ToString(reader[Notification.colNotificationID]).Trim();
                    if (!Convert.IsDBNull(reader[Notification.colUserID])) objNotification.UserID = Convert.ToInt32(reader[Notification.colUserID]);
                    if (!Convert.IsDBNull(reader[Notification.colTitleText])) objNotification.TitleText = Convert.ToString(reader[Notification.colTitleText]).Trim();
                    if (!Convert.IsDBNull(reader[Notification.colContentText])) objNotification.ContentText = Convert.ToString(reader[Notification.colContentText]).Trim();
                    if (!Convert.IsDBNull(reader[Notification.colNotiType])) objNotification.NotiType = Convert.ToInt32(reader[Notification.colNotiType]);
                    if (!Convert.IsDBNull(reader[Notification.colFormName])) objNotification.FormName = Convert.ToString(reader[Notification.colFormName]).Trim();
                    if (!Convert.IsDBNull(reader[Notification.colIsActive])) objNotification.IsActive = Convert.ToBoolean(reader[Notification.colIsActive]);
                    if (!Convert.IsDBNull(reader[Notification.colCreatedUser])) objNotification.CreatedUser = Convert.ToInt32(reader[Notification.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Notification.colCreatedDate])) objNotification.CreatedDate = Convert.ToDateTime(reader[Notification.colCreatedDate]);
                    //if (!Convert.IsDBNull(reader[Notification.colIsAllUser])) objNotification.IsAllUser = Convert.ToBoolean(reader[Notification.colIsAllUser]);
                    //if (!Convert.IsDBNull(reader[Notification.colOffice])) objNotification.Office = Convert.ToString(reader[Notification.colOffice]).Trim();

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin Notification", objEx.ToString());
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
		/// <param name="objNotification">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Notification objNotification)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objNotification);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin Notification", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Notification -> Insert", Globals.ModuleName);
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
        /// <param name="objNotification">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Notification objNotification)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SYS_NOTIFICATION_ADD");
                objIData.AddParameter("@" + Notification.colUserID, objNotification.UserID);
                objIData.AddParameter("@" + Notification.colTitleText, objNotification.TitleText);
                objIData.AddParameter("@" + Notification.colContentText, objNotification.ContentText);
                objIData.AddParameter("@" + Notification.colNotiType, objNotification.NotiType);
                objIData.AddParameter("@" + Notification.colFormName, objNotification.FormName);
                objIData.AddParameter("@" + Notification.colCreatedUser, objNotification.CreatedUser);
                objIData.AddParameter("@" + Notification.colIsAllUser, objNotification.IsAllUser);
                objIData.AddParameter("@" + Notification.colOffice, objNotification.Office);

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
		/// <param name="objNotification">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Notification objNotification)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objNotification);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin Notification", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Notification -> Update", Globals.ModuleName);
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
        /// <param name="objNotification">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Notification objNotification)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SYS_NOTIFICATION_UPD");
                objIData.AddParameter("@" + Notification.colNotificationID, objNotification.NotificationID);
                //objIData.AddParameter("@" + Notification.colUserID, objNotification.UserID);
                //objIData.AddParameter("@" + Notification.colTitleText, objNotification.TitleText);
                //objIData.AddParameter("@" + Notification.colContentText, objNotification.ContentText);
                //objIData.AddParameter("@" + Notification.colNotiType, objNotification.NotiType);
                //objIData.AddParameter("@" + Notification.colFormName, objNotification.FormName);
                objIData.AddParameter("@" + Notification.colIsActive, objNotification.IsActive);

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
        /// <param name="objNotification">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Notification objNotification)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objNotification);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin Notification", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Notification -> Delete", Globals.ModuleName);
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
        /// <param name="objNotification">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Notification objNotification)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SYS_NOTIFICATION_DEL");
                objIData.AddParameter("@" + Notification.colNotificationID, objNotification.NotificationID);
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
                objIData.CreateNewStoredProcedure("SYS_NOTIFICATION_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin Notification", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Bank -> SearchData", Globals.ModuleName);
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
