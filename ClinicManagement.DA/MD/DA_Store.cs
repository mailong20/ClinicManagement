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
    public partial class DA_Store
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objStore">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Store objStore, int intStoreID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_STORE_SEL");
                objIData.AddParameter("@" + Store.colStoreID, intStoreID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objStore == null)
                        objStore = new Store();
                    if (!Convert.IsDBNull(reader[Store.colStoreID])) objStore.StoreID = Convert.ToInt32(reader[Store.colStoreID]);
                    if (!Convert.IsDBNull(reader[Store.colStoreCode])) objStore.StoreCode = Convert.ToString(reader[Store.colStoreCode]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colStoreName])) objStore.StoreName = Convert.ToString(reader[Store.colStoreName]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colStoreShortName])) objStore.StoreShortName = Convert.ToString(reader[Store.colStoreShortName]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colStoreNameChar])) objStore.StoreNameChar = Convert.ToString(reader[Store.colStoreNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colStoreInfo])) objStore.StoreInfo = Convert.ToString(reader[Store.colStoreInfo]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colStorePhone])) objStore.StorePhone = Convert.ToString(reader[Store.colStorePhone]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colFax])) objStore.Fax = Convert.ToString(reader[Store.colFax]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colStoreAddress])) objStore.StoreAddress = Convert.ToString(reader[Store.colStoreAddress]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colEmail])) objStore.Email = Convert.ToString(reader[Store.colEmail]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colWebsite])) objStore.Website = Convert.ToString(reader[Store.colWebsite]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colBankAccountID])) objStore.BankAccountID = Convert.ToString(reader[Store.colBankAccountID]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colBankName])) objStore.BankName = Convert.ToString(reader[Store.colBankName]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colManagerName])) objStore.ManagerName = Convert.ToString(reader[Store.colManagerName]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colChiefAccountantName])) objStore.ChiefAccountantName = Convert.ToString(reader[Store.colChiefAccountantName]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colCompanyName])) objStore.CompanyName = Convert.ToString(reader[Store.colCompanyName]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colTaxID])) objStore.TaxID = Convert.ToString(reader[Store.colTaxID]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colInvoiceAddress])) objStore.InvoiceAddress = Convert.ToString(reader[Store.colInvoiceAddress]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colIsActive])) objStore.IsActive = Convert.ToBoolean(reader[Store.colIsActive]);
                    if (!Convert.IsDBNull(reader[Store.colCreatedUser])) objStore.CreatedUser = Convert.ToInt32(reader[Store.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Store.colCreatedDate])) objStore.CreatedDate = Convert.ToDateTime(reader[Store.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Store.colUpdatedUser])) objStore.UpdatedUser = Convert.ToInt32(reader[Store.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Store.colUpdatedDate])) objStore.UpdatedDate = Convert.ToDateTime(reader[Store.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Store.colIsDeleted])) objStore.IsDeleted = Convert.ToBoolean(reader[Store.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Store.colDeletedUser])) objStore.DeletedUser = Convert.ToInt32(reader[Store.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Store.colDeletedDate])) objStore.DeletedDate = Convert.ToDateTime(reader[Store.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[Store.colLogo])) objStore.Logo = (byte[])reader[Store.colLogo];
                    if (!Convert.IsDBNull(reader[Store.colCompanyPhone])) objStore.CompanyPhone = Convert.ToString(reader[Store.colCompanyPhone]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colSalesAccountant])) objStore.SalesAccountant = Convert.ToString(reader[Store.colSalesAccountant]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colStorekeeper1])) objStore.Storekeeper1 = Convert.ToString(reader[Store.colStorekeeper1]).Trim();
                    if (!Convert.IsDBNull(reader[Store.colStorekeeper2])) objStore.Storekeeper2 = Convert.ToString(reader[Store.colStorekeeper2]).Trim();

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin kho", objEx.ToString());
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
		/// <param name="objStore">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Store objStore)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objStore);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin kho", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Store -> Insert", Globals.ModuleName);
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
        /// <param name="objStore">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Store objStore)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_STORE_ADD");
                objIData.AddParameter("@" + Store.colStoreCode, objStore.StoreCode);
                objIData.AddParameter("@" + Store.colStoreName, objStore.StoreName);
                objIData.AddParameter("@" + Store.colStoreShortName, objStore.StoreShortName);
                objIData.AddParameter("@" + Store.colStoreNameChar, objStore.StoreNameChar);
                objIData.AddParameter("@" + Store.colStoreInfo, objStore.StoreInfo);
                objIData.AddParameter("@" + Store.colStorePhone, objStore.StorePhone);
                objIData.AddParameter("@" + Store.colFax, objStore.Fax);
                objIData.AddParameter("@" + Store.colStoreAddress, objStore.StoreAddress);
                objIData.AddParameter("@" + Store.colEmail, objStore.Email);
                objIData.AddParameter("@" + Store.colWebsite, objStore.Website);
                objIData.AddParameter("@" + Store.colBankAccountID, objStore.BankAccountID);
                objIData.AddParameter("@" + Store.colBankName, objStore.BankName);
                objIData.AddParameter("@" + Store.colManagerName, objStore.ManagerName);
                objIData.AddParameter("@" + Store.colChiefAccountantName, objStore.ChiefAccountantName);
                objIData.AddParameter("@" + Store.colCompanyName, objStore.CompanyName);
                objIData.AddParameter("@" + Store.colTaxID, objStore.TaxID);
                objIData.AddParameter("@" + Store.colInvoiceAddress, objStore.InvoiceAddress);
                objIData.AddParameter("@" + Store.colIsActive, objStore.IsActive);
                objIData.AddParameter("@" + Store.colCreatedUser, objStore.CreatedUser);
                objIData.AddParameter("@" + Store.colLogo, objStore.Logo, Library.DataAccess.Globals.DATATYPE.BINARY);
                objIData.AddParameter("@" + Store.colCompanyPhone, objStore.CompanyPhone);
                objIData.AddParameter("@" + Store.colSalesAccountant, objStore.SalesAccountant);
                objIData.AddParameter("@" + Store.colStorekeeper1, objStore.Storekeeper1);
                objIData.AddParameter("@" + Store.colStorekeeper2, objStore.Storekeeper2);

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
		/// <param name="objStore">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Store objStore)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objStore);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin kho", objEx.ToString());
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
        /// <param name="objStore">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Store objStore)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_STORE_UPD");
                objIData.AddParameter("@" + Store.colStoreID, objStore.StoreID);
                objIData.AddParameter("@" + Store.colStoreCode, objStore.StoreCode);
                objIData.AddParameter("@" + Store.colStoreName, objStore.StoreName);
                objIData.AddParameter("@" + Store.colStoreShortName, objStore.StoreShortName);
                objIData.AddParameter("@" + Store.colStoreNameChar, objStore.StoreNameChar);
                objIData.AddParameter("@" + Store.colStoreInfo, objStore.StoreInfo);
                objIData.AddParameter("@" + Store.colStorePhone, objStore.StorePhone);
                objIData.AddParameter("@" + Store.colFax, objStore.Fax);
                objIData.AddParameter("@" + Store.colStoreAddress, objStore.StoreAddress);
                objIData.AddParameter("@" + Store.colEmail, objStore.Email);
                objIData.AddParameter("@" + Store.colWebsite, objStore.Website);
                objIData.AddParameter("@" + Store.colBankAccountID, objStore.BankAccountID);
                objIData.AddParameter("@" + Store.colBankName, objStore.BankName);
                objIData.AddParameter("@" + Store.colManagerName, objStore.ManagerName);
                objIData.AddParameter("@" + Store.colChiefAccountantName, objStore.ChiefAccountantName);
                objIData.AddParameter("@" + Store.colCompanyName, objStore.CompanyName);
                objIData.AddParameter("@" + Store.colTaxID, objStore.TaxID);
                objIData.AddParameter("@" + Store.colInvoiceAddress, objStore.InvoiceAddress);
                objIData.AddParameter("@" + Store.colIsActive, objStore.IsActive);
                objIData.AddParameter("@" + Store.colUpdatedUser, objStore.UpdatedUser);
                objIData.AddParameter("@" + Store.colLogo, objStore.Logo, Library.DataAccess.Globals.DATATYPE.BINARY);
                objIData.AddParameter("@" + Store.colCompanyPhone, objStore.CompanyPhone);
                objIData.AddParameter("@" + Store.colSalesAccountant, objStore.SalesAccountant);
                objIData.AddParameter("@" + Store.colStorekeeper1, objStore.Storekeeper1);
                objIData.AddParameter("@" + Store.colStorekeeper2, objStore.Storekeeper2);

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
        /// <param name="objStore">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Store objStore)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objStore);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin kho", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Store -> Delete", Globals.ModuleName);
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
        /// <param name="objStore">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Store objStore)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_STORE_DEL");
                objIData.AddParameter("@" + Store.colStoreID, objStore.StoreID);
                objIData.AddParameter("@" + Store.colDeletedUser, objStore.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_STORE_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin kho", objEx.ToString());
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

