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
    public partial class DA_BankAccount
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objBankAccount">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref BankAccount objBankAccount, int intBankID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_BANKACCOUNT_SEL");
                objIData.AddParameter("@" + BankAccount.colBankID, intBankID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objBankAccount == null)
                        objBankAccount = new BankAccount();
                    if (!Convert.IsDBNull(reader[BankAccount.colBankID])) objBankAccount.BankID = Convert.ToInt32(reader[BankAccount.colBankID]);
                    if (!Convert.IsDBNull(reader[BankAccount.colBankAccount])) objBankAccount.BankAccountNo = Convert.ToString(reader[BankAccount.colBankAccount]).Trim();
                    if (!Convert.IsDBNull(reader[BankAccount.colBankAccountName])) objBankAccount.BankAccountName = Convert.ToString(reader[BankAccount.colBankAccountName]).Trim();
                    if (!Convert.IsDBNull(reader[BankAccount.colBankName])) objBankAccount.BankName = Convert.ToString(reader[BankAccount.colBankName]).Trim();
                    if (!Convert.IsDBNull(reader[BankAccount.colSalesUserID])) objBankAccount.SalesUserID = Convert.ToInt32(reader[BankAccount.colSalesUserID]);
                    if (!Convert.IsDBNull(reader[BankAccount.colDescription])) objBankAccount.Description = Convert.ToString(reader[BankAccount.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[BankAccount.colIsActive])) objBankAccount.IsActive = Convert.ToBoolean(reader[BankAccount.colIsActive]);
                    if (!Convert.IsDBNull(reader[BankAccount.colCreatedUser])) objBankAccount.CreatedUser = Convert.ToInt32(reader[BankAccount.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[BankAccount.colCreatedDate])) objBankAccount.CreatedDate = Convert.ToDateTime(reader[BankAccount.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[BankAccount.colUpdatedUser])) objBankAccount.UpdatedUser = Convert.ToInt32(reader[BankAccount.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[BankAccount.colUpdatedDate])) objBankAccount.UpdatedDate = Convert.ToDateTime(reader[BankAccount.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[BankAccount.colIsDeleted])) objBankAccount.IsDeleted = Convert.ToBoolean(reader[BankAccount.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[BankAccount.colDeletedUser])) objBankAccount.DeletedUser = Convert.ToInt32(reader[BankAccount.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[BankAccount.colDeletedDate])) objBankAccount.DeletedDate = Convert.ToDateTime(reader[BankAccount.colDeletedDate]);


                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin số tài khoản", objEx.ToString());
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
		/// <param name="objBankAccount">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(BankAccount objBankAccount)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objBankAccount);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin số tài khoản", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_BankAccount -> Insert", Globals.ModuleName);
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
        /// <param name="objBankAccount">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, BankAccount objBankAccount)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_BANKACCOUNT_ADD");
                objIData.AddParameter("@" + BankAccount.colBankAccount, objBankAccount.BankAccountNo);
                objIData.AddParameter("@" + BankAccount.colBankAccountName, objBankAccount.BankAccountName);
                objIData.AddParameter("@" + BankAccount.colBankName, objBankAccount.BankName);
                objIData.AddParameter("@" + BankAccount.colSalesUserID, objBankAccount.SalesUserID);
                objIData.AddParameter("@" + BankAccount.colDescription, objBankAccount.Description);
                objIData.AddParameter("@" + BankAccount.colIsActive, objBankAccount.IsActive);
                objIData.AddParameter("@" + BankAccount.colCreatedUser, objBankAccount.CreatedUser);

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
		/// <param name="objBankAccount">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(BankAccount objBankAccount)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objBankAccount);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin số tài khoản", objEx.ToString());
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
        /// <param name="objBankAccount">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, BankAccount objBankAccount)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_BANKACCOUNT_UPD");
                objIData.AddParameter("@" + BankAccount.colBankID, objBankAccount.BankID);
                objIData.AddParameter("@" + BankAccount.colBankAccount, objBankAccount.BankAccountNo);
                objIData.AddParameter("@" + BankAccount.colBankAccountName, objBankAccount.BankAccountName);
                objIData.AddParameter("@" + BankAccount.colBankName, objBankAccount.BankName);
                objIData.AddParameter("@" + BankAccount.colSalesUserID, objBankAccount.SalesUserID);
                objIData.AddParameter("@" + BankAccount.colDescription, objBankAccount.Description);
                objIData.AddParameter("@" + BankAccount.colIsActive, objBankAccount.IsActive);
                objIData.AddParameter("@" + BankAccount.colUpdatedUser, objBankAccount.UpdatedUser);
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
        /// <param name="objBankAccount">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(BankAccount objBankAccount)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objBankAccount);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin số tài khoản", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_BankAccount -> Delete", Globals.ModuleName);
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
        /// <param name="objBankAccount">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, BankAccount objBankAccount)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_BANKACCOUNT_DEL");
                objIData.AddParameter("@" + BankAccount.colBankID, objBankAccount.BankID);
                objIData.AddParameter("@" + BankAccount.colDeletedUser, objBankAccount.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_BANKACCOUNT_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin số tài khoản", objEx.ToString());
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
