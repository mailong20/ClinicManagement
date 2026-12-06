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
    public partial class DA_Customer
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objCUSTOMER">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Customer objCustomer, int intCustomerID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_CUSTOMER_SEL");
                objIData.AddParameter("@" + Customer.colCustomerID, intCustomerID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objCustomer == null)
                        objCustomer = new Customer();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerID])) objCustomer.CustomerID = Convert.ToInt32(reader[Customer.colCustomerID]);
                    if (!Convert.IsDBNull(reader[Customer.colCustomerGroupID])) objCustomer.CustomerGroupID = Convert.ToInt32(reader[Customer.colCustomerGroupID]);
                    if (!Convert.IsDBNull(reader[Customer.colCustomerCode])) objCustomer.CustomerCode = Convert.ToString(reader[Customer.colCustomerCode]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerCodeChar])) objCustomer.CustomerCodeChar = Convert.ToString(reader[Customer.colCustomerCodeChar]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerName])) objCustomer.CustomerName = Convert.ToString(reader[Customer.colCustomerName]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerNameChar])) objCustomer.CustomerNameChar = Convert.ToString(reader[Customer.colCustomerNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerPhone])) objCustomer.CustomerPhone = Convert.ToString(reader[Customer.colCustomerPhone]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerAddress])) objCustomer.CustomerAddress = Convert.ToString(reader[Customer.colCustomerAddress]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerAddressChar])) objCustomer.CustomerAddressChar = Convert.ToString(reader[Customer.colCustomerAddressChar]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerFax])) objCustomer.CustomerFax = Convert.ToString(reader[Customer.colCustomerFax]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerEmail])) objCustomer.CustomerEmail = Convert.ToString(reader[Customer.colCustomerEmail]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colPriceTypeID])) objCustomer.PriceTypeID = Convert.ToInt32(reader[Customer.colPriceTypeID]);
                    if (!Convert.IsDBNull(reader[Customer.colCustomerNo])) objCustomer.CustomerNo = Convert.ToString(reader[Customer.colCustomerNo]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colBeginDebt])) objCustomer.BeginDebt = Convert.ToDecimal(reader[Customer.colBeginDebt]);
                    if (!Convert.IsDBNull(reader[Customer.colContactName])) objCustomer.ContactName = Convert.ToString(reader[Customer.colContactName]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colContactNameChar])) objCustomer.ContactNameChar = Convert.ToString(reader[Customer.colContactNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCompanyName])) objCustomer.CompanyName = Convert.ToString(reader[Customer.colCompanyName]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCompanyNameChar])) objCustomer.CompanyNameChar = Convert.ToString(reader[Customer.colCompanyNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerTaxID])) objCustomer.CustomerTaxID = Convert.ToString(reader[Customer.colCustomerTaxID]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colInvoiceAddress])) objCustomer.InvoiceAddress = Convert.ToString(reader[Customer.colInvoiceAddress]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colInvoiceAddressChar])) objCustomer.InvoiceAddressChar = Convert.ToString(reader[Customer.colInvoiceAddressChar]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerBankAccountID])) objCustomer.CustomerBankAccountID = Convert.ToString(reader[Customer.colCustomerBankAccountID]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colCustomerBankName])) objCustomer.CustomerBankName = Convert.ToString(reader[Customer.colCustomerBankName]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colMaxDebt])) objCustomer.MaxDebt = Convert.ToDecimal(reader[Customer.colMaxDebt]);
                    if (!Convert.IsDBNull(reader[Customer.colBirthDay])) objCustomer.BirthDay = Convert.ToDateTime(reader[Customer.colBirthDay]);
                    if (!Convert.IsDBNull(reader[Customer.colCreatedUser])) objCustomer.CreatedUser = Convert.ToInt32(reader[Customer.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Customer.colCreatedDate])) objCustomer.CreatedDate = Convert.ToDateTime(reader[Customer.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Customer.colUpdatedUser])) objCustomer.UpdatedUser = Convert.ToInt32(reader[Customer.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Customer.colUpdatedDate])) objCustomer.UpdatedDate = Convert.ToDateTime(reader[Customer.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Customer.colIsDeleted])) objCustomer.IsDeleted = Convert.ToBoolean(reader[Customer.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Customer.colIsActive])) objCustomer.IsActive = Convert.ToBoolean(reader[Customer.colIsActive]);
                    if (!Convert.IsDBNull(reader[Customer.colDeletedUser])) objCustomer.DeletedUser = Convert.ToInt32(reader[Customer.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Customer.colDeletedDate])) objCustomer.DeletedDate = Convert.ToDateTime(reader[Customer.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[Customer.colLimitPaymentDate])) objCustomer.LimitPaymentDate = Convert.ToInt32(reader[Customer.colLimitPaymentDate]);
                    if (!Convert.IsDBNull(reader[Customer.colIsCustomer])) objCustomer.IsCustomer = Convert.ToBoolean(reader[Customer.colIsCustomer]);
                    if (!Convert.IsDBNull(reader[Customer.colIsVendor])) objCustomer.IsVendor = Convert.ToBoolean(reader[Customer.colIsVendor]);
                    if (!Convert.IsDBNull(reader[Customer.colContactPhone])) objCustomer.ContactPhone = Convert.ToString(reader[Customer.colContactPhone]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colDeliveryAddress])) objCustomer.DeliveryAddress = Convert.ToString(reader[Customer.colDeliveryAddress]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colGender])) objCustomer.Gender = Convert.ToInt32(reader[Customer.colGender]);
                    if (!Convert.IsDBNull(reader[Customer.colJob])) objCustomer.Job = Convert.ToString(reader[Customer.colJob]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colFacebook])) objCustomer.Facebook = Convert.ToString(reader[Customer.colFacebook]).Trim();
                    if (!Convert.IsDBNull(reader[Customer.colSalesUserID])) objCustomer.SalesUserID = Convert.ToInt32(reader[Customer.colSalesUserID]);
                    if (!Convert.IsDBNull(reader[Customer.colCustomerGroupName])) objCustomer.CustomerGroupName = Convert.ToString(reader[Customer.colCustomerGroupName]).Trim();
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin khách hàng", objEx.ToString());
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
		/// <param name="objCustomer">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(ref Customer objCustomer)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, ref objCustomer);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin khách hàng", objEx.ToString());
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
        /// <param name="objCustomer">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, ref Customer objCustomer)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CUSTOMER_ADD");
                objIData.AddParameter("@" + Customer.colCustomerGroupID, objCustomer.CustomerGroupID);
                objIData.AddParameter("@" + Customer.colCustomerCode, objCustomer.CustomerCode);
                objIData.AddParameter("@" + Customer.colCustomerCodeChar, objCustomer.CustomerCodeChar);
                objIData.AddParameter("@" + Customer.colCustomerName, objCustomer.CustomerName);
                objIData.AddParameter("@" + Customer.colCustomerNameChar, objCustomer.CustomerNameChar);
                objIData.AddParameter("@" + Customer.colCustomerPhone, objCustomer.CustomerPhone);
                objIData.AddParameter("@" + Customer.colCustomerAddress, objCustomer.CustomerAddress);
                objIData.AddParameter("@" + Customer.colCustomerAddressChar, objCustomer.CustomerAddressChar);
                objIData.AddParameter("@" + Customer.colCustomerFax, objCustomer.CustomerFax);
                objIData.AddParameter("@" + Customer.colCustomerEmail, objCustomer.CustomerEmail);
                objIData.AddParameter("@" + Customer.colPriceTypeID, objCustomer.PriceTypeID);
                objIData.AddParameter("@" + Customer.colCustomerNo, objCustomer.CustomerNo);
                objIData.AddParameter("@" + Customer.colBeginDebt, objCustomer.BeginDebt);
                objIData.AddParameter("@" + Customer.colContactName, objCustomer.ContactName);
                objIData.AddParameter("@" + Customer.colContactNameChar, objCustomer.ContactNameChar);
                objIData.AddParameter("@" + Customer.colCompanyName, objCustomer.CompanyName);
                objIData.AddParameter("@" + Customer.colCompanyNameChar, objCustomer.CompanyNameChar);
                objIData.AddParameter("@" + Customer.colCustomerTaxID, objCustomer.CustomerTaxID);
                objIData.AddParameter("@" + Customer.colInvoiceAddress, objCustomer.InvoiceAddress);
                objIData.AddParameter("@" + Customer.colInvoiceAddressChar, objCustomer.InvoiceAddressChar);
                objIData.AddParameter("@" + Customer.colCustomerBankAccountID, objCustomer.CustomerBankAccountID);
                objIData.AddParameter("@" + Customer.colCustomerBankName, objCustomer.CustomerBankName);
                objIData.AddParameter("@" + Customer.colMaxDebt, objCustomer.MaxDebt);
                if (objCustomer.BirthDay == null)
                    objIData.AddParameter("@" + Customer.colBirthDay, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + Customer.colBirthDay, objCustomer.BirthDay);
                objIData.AddParameter("@" + Customer.colCreatedUser, objCustomer.CreatedUser);
                objIData.AddParameter("@" + Customer.colIsActive, objCustomer.IsActive);
                objIData.AddParameter("@" + Customer.colLimitPaymentDate, objCustomer.LimitPaymentDate);
                objIData.AddParameter("@" + Customer.colIsCustomer, objCustomer.IsCustomer);
                objIData.AddParameter("@" + Customer.colIsVendor, objCustomer.IsVendor);
                objIData.AddParameter("@" + Customer.colContactPhone, objCustomer.ContactPhone);
                objIData.AddParameter("@" + Customer.colDeliveryAddress, objCustomer.DeliveryAddress);
                objIData.AddParameter("@" + Customer.colGender, objCustomer.Gender);
                objIData.AddParameter("@" + Customer.colJob, objCustomer.Job);
                objIData.AddParameter("@" + Customer.colFacebook, objCustomer.Facebook);
                objIData.AddParameter("@" + Customer.colSalesUserID, objCustomer.SalesUserID);

                string strCustomerID = objIData.ExecStoreToString();
                objCustomer.CustomerID = Convert.ToInt32(strCustomerID);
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
		/// <param name="objCustomer">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Customer objCustomer)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, objCustomer);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin khách hàng", objEx.ToString());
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
        /// <param name="objCustomer">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Customer objCustomer)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CUSTOMER_UPD");
                objIData.AddParameter("@" + Customer.colCustomerID, objCustomer.CustomerID);
                objIData.AddParameter("@" + Customer.colCustomerGroupID, objCustomer.CustomerGroupID);
                objIData.AddParameter("@" + Customer.colCustomerCode, objCustomer.CustomerCode);
                objIData.AddParameter("@" + Customer.colCustomerCodeChar, objCustomer.CustomerCodeChar);
                objIData.AddParameter("@" + Customer.colCustomerName, objCustomer.CustomerName);
                objIData.AddParameter("@" + Customer.colCustomerNameChar, objCustomer.CustomerNameChar);
                objIData.AddParameter("@" + Customer.colCustomerPhone, objCustomer.CustomerPhone);
                objIData.AddParameter("@" + Customer.colCustomerAddress, objCustomer.CustomerAddress);
                objIData.AddParameter("@" + Customer.colCustomerAddressChar, objCustomer.CustomerAddressChar);
                objIData.AddParameter("@" + Customer.colCustomerFax, objCustomer.CustomerFax);
                objIData.AddParameter("@" + Customer.colCustomerEmail, objCustomer.CustomerEmail);
                objIData.AddParameter("@" + Customer.colPriceTypeID, objCustomer.PriceTypeID);
                objIData.AddParameter("@" + Customer.colCustomerNo, objCustomer.CustomerNo);
                objIData.AddParameter("@" + Customer.colBeginDebt, objCustomer.BeginDebt);
                objIData.AddParameter("@" + Customer.colContactName, objCustomer.ContactName);
                objIData.AddParameter("@" + Customer.colContactNameChar, objCustomer.ContactNameChar);
                objIData.AddParameter("@" + Customer.colCompanyName, objCustomer.CompanyName);
                objIData.AddParameter("@" + Customer.colCompanyNameChar, objCustomer.CompanyNameChar);
                objIData.AddParameter("@" + Customer.colCustomerTaxID, objCustomer.CustomerTaxID);
                objIData.AddParameter("@" + Customer.colInvoiceAddress, objCustomer.InvoiceAddress);
                objIData.AddParameter("@" + Customer.colInvoiceAddressChar, objCustomer.InvoiceAddressChar);
                objIData.AddParameter("@" + Customer.colCustomerBankAccountID, objCustomer.CustomerBankAccountID);
                objIData.AddParameter("@" + Customer.colCustomerBankName, objCustomer.CustomerBankName);
                objIData.AddParameter("@" + Customer.colMaxDebt, objCustomer.MaxDebt);
                if (objCustomer.BirthDay == null)
                    objIData.AddParameter("@" + Customer.colBirthDay, DBNull.Value, SqlDbType.DateTime);
                else
                    objIData.AddParameter("@" + Customer.colBirthDay, objCustomer.BirthDay);
                objIData.AddParameter("@" + Customer.colUpdatedUser, objCustomer.UpdatedUser);
                objIData.AddParameter("@" + Customer.colIsActive, objCustomer.IsActive);
                objIData.AddParameter("@" + Customer.colLimitPaymentDate, objCustomer.LimitPaymentDate);
                objIData.AddParameter("@" + Customer.colIsCustomer, objCustomer.IsCustomer);
                objIData.AddParameter("@" + Customer.colIsVendor, objCustomer.IsVendor);
                objIData.AddParameter("@" + Customer.colContactPhone, objCustomer.ContactPhone);
                objIData.AddParameter("@" + Customer.colDeliveryAddress, objCustomer.DeliveryAddress);
                objIData.AddParameter("@" + Customer.colGender, objCustomer.Gender);
                objIData.AddParameter("@" + Customer.colJob, objCustomer.Job);
                objIData.AddParameter("@" + Customer.colFacebook, objCustomer.Facebook);
                objIData.AddParameter("@" + Customer.colSalesUserID, objCustomer.SalesUserID);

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
        /// <param name="objCustomer">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Customer objCustomer)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objCustomer);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin khách hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_CUSTOMER -> Delete", Globals.ModuleName);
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
        /// <param name="objCustomer">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Customer objCustomer)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CUSTOMER_DEL");
                objIData.AddParameter("@" + Customer.colCustomerID, objCustomer.CustomerID);
                objIData.AddParameter("@" + Customer.colDeletedUser, objCustomer.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_CUSTOMER_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin khách hàng", objEx.ToString());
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
		public ResultMessage SearchByCode(ref DataTable dtbData, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_CUSTOMER_CUSTOMSRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin khách hàng", objEx.ToString());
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
		/// <param name="strCustomerCode">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage GetNewCode(ref string strCustomerCode)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                GetNewCode(objIData, ref strCustomerCode);
                
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi tạo mã khách hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_InputVoucher -> Insert", Globals.ModuleName);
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
        /// <param name="strCustomerCode">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void GetNewCode(IData objIData, ref string strCustomerCode)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CUSTOMER_NEWCODE");
                strCustomerCode = Convert.ToString(objIData.ExecStoreToString());
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
        /// Get công nợ cũ khách hàng
        /// </summary>
        /// <param name="beginDebt"></param>
        /// <param name="fromDate"></param>
        /// <param name="intCustomerId"></param>
        /// <returns></returns>
        public ResultMessage GetBeginDebt(ref decimal beginDebt, DateTime fromDate, int intCustomerId)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                GetBeginDebt(objIData, ref beginDebt, fromDate, intCustomerId);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi lấy nợ cũ khách hàng", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }


        /// <summary>
        /// Get nơ cũ
        /// </summary>
        /// <param name="objIData"></param>
        /// <param name="beginDebt"></param>
        /// <param name="fromDate"></param>
        /// <param name="intCustomerId"></param>
        public void GetBeginDebt(IData objIData, ref decimal beginDebt, DateTime fromDate, int intCustomerId)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CUSTOMER_GETBEGINDEBT");
                objIData.AddParameter("@CustomerID", intCustomerId);
                objIData.AddParameter("@FromDate", fromDate);
                beginDebt = Convert.ToDecimal(objIData.ExecStoreToString());
                
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
		/// Import Excel
		/// </summary>
		/// <param name="intCreatedUser">Đối tượng truyền vào</param>
		/// <param name="jsonData">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage ImportExcel(int intCreatedUser, string jsonData)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();
                ImportExcel(objIData, intCreatedUser, jsonData);
                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi import khách hàng", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }


        /// <summary>
        /// Import Excel
        /// </summary>
        /// <param name="objIData">Đối tượng Kết nối CSDL</param>
        /// <param name="intCreatedUser">Đối tượng truyền vào</param>
        /// <param name="jsonData">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void ImportExcel(IData objIData, int intCreatedUser, string jsonData)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CUSTOMER_IMPORT");
                objIData.AddParameter("@" + Product.colCreatedUser, intCreatedUser);
                objIData.AddParameter("@JSONDATA", jsonData);
                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }
    }
}
