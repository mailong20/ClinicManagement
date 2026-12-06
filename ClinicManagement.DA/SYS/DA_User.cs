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
    public partial class DA_User
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objUser">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage UserLogin(ref User objUser, string strUserName, string deviceName)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SYS_USER_LOGIN");
                objIData.AddParameter("@" + User.colUserName, strUserName);
                objIData.AddParameter("@" + User.colDeviceName, deviceName);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objUser == null)
                        objUser = new User();
                    if (!Convert.IsDBNull(reader[User.colUserID])) objUser.UserID = Convert.ToInt32(reader[User.colUserID]);
                    if (!Convert.IsDBNull(reader[User.colFullName])) objUser.FullName = Convert.ToString(reader[User.colFullName]).Trim();
                    if (!Convert.IsDBNull(reader[User.colUserName])) objUser.UserName = Convert.ToString(reader[User.colUserName]).Trim();
                    if (!Convert.IsDBNull(reader[User.colPassword])) objUser.Password = Convert.ToString(reader[User.colPassword]).Trim();
                    if (!Convert.IsDBNull(reader[User.colOffice])) objUser.Office = Convert.ToString(reader[User.colOffice]).Trim();
                    if (!Convert.IsDBNull(reader[User.colPhoneNumber])) objUser.PhoneNumber = Convert.ToString(reader[User.colPhoneNumber]).Trim();
                    if (!Convert.IsDBNull(reader[User.colEmail])) objUser.Email = Convert.ToString(reader[User.colEmail]).Trim();
                    if (!Convert.IsDBNull(reader[User.colFullNameChar])) objUser.FullNameChar = Convert.ToString(reader[User.colFullNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[User.colAddress])) objUser.Address = Convert.ToString(reader[User.colAddress]).Trim();
                    if (!Convert.IsDBNull(reader[User.colCMND])) objUser.CMND = Convert.ToString(reader[User.colCMND]).Trim();
                    if (!Convert.IsDBNull(reader[User.colIsActive])) objUser.IsActive = Convert.ToBoolean(reader[User.colIsActive]);
                    if (!Convert.IsDBNull(reader[User.colIsAdmin])) objUser.IsAdmin = Convert.ToBoolean(reader[User.colIsAdmin]);
                    if (!Convert.IsDBNull(reader[User.colCreatedUser])) objUser.CreatedUser = Convert.ToInt32(reader[User.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[User.colCreatedDate])) objUser.CreatedDate = Convert.ToDateTime(reader[User.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[User.colUpdatedUser])) objUser.UpdatedUser = Convert.ToInt32(reader[User.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[User.colUpdatedDate])) objUser.UpdatedDate = Convert.ToDateTime(reader[User.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[User.colIsDeleted])) objUser.IsDeleted = Convert.ToBoolean(reader[User.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[User.colDeletedUser])) objUser.DeletedUser = Convert.ToInt32(reader[User.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[User.colDeletedDate])) objUser.DeletedDate = Convert.ToDateTime(reader[User.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[User.colDepartmentID])) objUser.DepartmentID = Convert.ToInt32(reader[User.colDepartmentID]);
                    if (!Convert.IsDBNull(reader[User.colDefaultStoreID])) objUser.DefaultStoreID = Convert.ToInt32(reader[User.colDefaultStoreID]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin nhân viên", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_User -> LoadInfo", Globals.ModuleName);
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
		/// <param name="objUser">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref User objUser, int intUserID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SYS_USER_SEL");
                objIData.AddParameter("@" + User.colUserID, intUserID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objUser == null)
                        objUser = new User();
                    if (!Convert.IsDBNull(reader[User.colUserID])) objUser.UserID = Convert.ToInt32(reader[User.colUserID]);
                    if (!Convert.IsDBNull(reader[User.colFullName])) objUser.FullName = Convert.ToString(reader[User.colFullName]).Trim();
                    if (!Convert.IsDBNull(reader[User.colUserName])) objUser.UserName = Convert.ToString(reader[User.colUserName]).Trim();
                    if (!Convert.IsDBNull(reader[User.colPassword])) objUser.Password = Convert.ToString(reader[User.colPassword]).Trim();
                    if (!Convert.IsDBNull(reader[User.colOffice])) objUser.Office = Convert.ToString(reader[User.colOffice]).Trim();
                    if (!Convert.IsDBNull(reader[User.colPhoneNumber])) objUser.PhoneNumber = Convert.ToString(reader[User.colPhoneNumber]).Trim();
                    if (!Convert.IsDBNull(reader[User.colEmail])) objUser.Email = Convert.ToString(reader[User.colEmail]).Trim();
                    if (!Convert.IsDBNull(reader[User.colFullNameChar])) objUser.FullNameChar = Convert.ToString(reader[User.colFullNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[User.colAddress])) objUser.Address = Convert.ToString(reader[User.colAddress]).Trim();
                    if (!Convert.IsDBNull(reader[User.colCMND])) objUser.CMND = Convert.ToString(reader[User.colCMND]).Trim();
                    if (!Convert.IsDBNull(reader[User.colIsActive])) objUser.IsActive = Convert.ToBoolean(reader[User.colIsActive]);
                    if (!Convert.IsDBNull(reader[User.colIsAdmin])) objUser.IsAdmin = Convert.ToBoolean(reader[User.colIsAdmin]);
                    if (!Convert.IsDBNull(reader[User.colCreatedUser])) objUser.CreatedUser = Convert.ToInt32(reader[User.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[User.colCreatedDate])) objUser.CreatedDate = Convert.ToDateTime(reader[User.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[User.colUpdatedUser])) objUser.UpdatedUser = Convert.ToInt32(reader[User.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[User.colUpdatedDate])) objUser.UpdatedDate = Convert.ToDateTime(reader[User.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[User.colIsDeleted])) objUser.IsDeleted = Convert.ToBoolean(reader[User.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[User.colDeletedUser])) objUser.DeletedUser = Convert.ToInt32(reader[User.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[User.colDeletedDate])) objUser.DeletedDate = Convert.ToDateTime(reader[User.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[User.colDepartmentID])) objUser.DepartmentID = Convert.ToInt32(reader[User.colDepartmentID]);
                    if (!Convert.IsDBNull(reader[User.colStorePermission])) objUser.StorePermission = Convert.ToString(reader[User.colStorePermission]);
                    if (!Convert.IsDBNull(reader[User.colDefaultStoreID])) objUser.DefaultStoreID = Convert.ToInt32(reader[User.colDefaultStoreID]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin nhân viên", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_User -> LoadInfo", Globals.ModuleName);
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
		/// <param name="objUser">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(User objUser)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objUser);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin nhân viên", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_User -> Insert", Globals.ModuleName);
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
        /// <param name="objUser">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, User objUser)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SYS_USER_ADD");
                objIData.AddParameter("@" + User.colFullName, objUser.FullName);
                objIData.AddParameter("@" + User.colUserName, objUser.UserName);
                objIData.AddParameter("@" + User.colPassword, objUser.Password);
                objIData.AddParameter("@" + User.colOffice, objUser.Office);
                objIData.AddParameter("@" + User.colPhoneNumber, objUser.PhoneNumber);
                objIData.AddParameter("@" + User.colEmail, objUser.Email);
                objIData.AddParameter("@" + User.colFullNameChar, objUser.FullNameChar);
                objIData.AddParameter("@" + User.colAddress, objUser.Address);
                objIData.AddParameter("@" + User.colCMND, objUser.CMND);
                objIData.AddParameter("@" + User.colIsActive, objUser.IsActive);
                objIData.AddParameter("@" + User.colIsAdmin, objUser.IsAdmin);
                objIData.AddParameter("@" + User.colCreatedUser, objUser.CreatedUser);
                objIData.AddParameter("@" + User.colDepartmentID, objUser.DepartmentID);
                objIData.AddParameter("@" + User.colStorePermission, objUser.StorePermission);
                objIData.AddParameter("@" + User.colDefaultStoreID, objUser.DefaultStoreID);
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
		/// <param name="objUser">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(User objUser)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                //objIData.BeginTransaction();
                Update(objIData, objUser);
                
                //objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin nhân viên", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_User -> Update", Globals.ModuleName);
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
        /// <param name="objUser">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, User objUser)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SYS_USER_UPD");
                objIData.AddParameter("@" + User.colUserID, objUser.UserID);
                objIData.AddParameter("@" + User.colFullName, objUser.FullName);
                objIData.AddParameter("@" + User.colUserName, objUser.UserName);
                objIData.AddParameter("@" + User.colPassword, objUser.Password);
                objIData.AddParameter("@" + User.colOffice, objUser.Office);
                objIData.AddParameter("@" + User.colPhoneNumber, objUser.PhoneNumber);
                objIData.AddParameter("@" + User.colEmail, objUser.Email);
                objIData.AddParameter("@" + User.colFullNameChar, objUser.FullNameChar);
                objIData.AddParameter("@" + User.colAddress, objUser.Address);
                objIData.AddParameter("@" + User.colCMND, objUser.CMND);
                objIData.AddParameter("@" + User.colIsActive, objUser.IsActive);
                objIData.AddParameter("@" + User.colIsAdmin, objUser.IsAdmin);
                objIData.AddParameter("@" + User.colUpdatedUser, objUser.UpdatedUser);
                objIData.AddParameter("@" + User.colDepartmentID, objUser.DepartmentID);
                objIData.AddParameter("@" + User.colStorePermission, objUser.StorePermission);
                objIData.AddParameter("@" + User.colDefaultStoreID, objUser.DefaultStoreID);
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
		/// <param name="objUser">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage ChangePassword(int intUserID, string strNewPassword)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                ChangePassword(objIData, intUserID, strNewPassword);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi đổi mật khẩu nhân viên", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_User -> Update", Globals.ModuleName);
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
        /// <param name="objUser">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void ChangePassword(IData objIData, int intUserID, string strNewPassword)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SYS_USER_CHANGEPASSWORD");
                objIData.AddParameter("@" + User.colUserID, intUserID);
                objIData.AddParameter("@" + User.colPassword, strNewPassword);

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
        /// <param name="objUser">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(User objUser)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objUser);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin nhân viên", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_User -> Delete", Globals.ModuleName);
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
        /// <param name="objUser">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, User objUser)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SYS_USER_DEL");
                objIData.AddParameter("@" + User.colUserID, objUser.UserID);
                objIData.AddParameter("@" + User.colDeletedUser, objUser.DeletedUser);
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
                objIData.CreateNewStoredProcedure("SYS_USER_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin nhân viên", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Bank -> SearchData", Globals.ModuleName);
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
		public ResultMessage ViewOffice_Cache(ref DataTable dtbData)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("VIEW_OFFICE_CACHE");
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, 
                    "Lỗi danh sách bộ phận", objEx.ToString());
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
