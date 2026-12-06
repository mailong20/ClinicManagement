using ClinicManagement.BO.SM;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ClinicManagement.DA.SM
{
    public partial class DA_SalesOrder
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objSaleOrder">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref SaleOrder objSaleOrder, string strSaleOrderID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SM_SALEORDER_SEL");
                objIData.AddParameter("@" + SaleOrder.colSaleOrderID, strSaleOrderID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objSaleOrder == null)
                        objSaleOrder = new SaleOrder();
                    if (!Convert.IsDBNull(reader[SaleOrder.colSaleOrderID])) objSaleOrder.SaleOrderID = Convert.ToString(reader[SaleOrder.colSaleOrderID]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrder.colSaleOrderDate])) objSaleOrder.SaleOrderDate = Convert.ToDateTime(reader[SaleOrder.colSaleOrderDate]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colSaleOrderCode])) objSaleOrder.SaleOrderCode = Convert.ToString(reader[SaleOrder.colSaleOrderCode]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrder.colCustomerID])) objSaleOrder.CustomerID = Convert.ToInt32(reader[SaleOrder.colCustomerID]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colCustomerName])) objSaleOrder.CustomerName = Convert.ToString(reader[SaleOrder.colCustomerName]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrder.colCustomerPhone])) objSaleOrder.CustomerPhone = Convert.ToString(reader[SaleOrder.colCustomerPhone]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrder.colCustomerAddress])) objSaleOrder.CustomerAddress = Convert.ToString(reader[SaleOrder.colCustomerAddress]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrder.colSalesUserID])) objSaleOrder.SalesUserID = Convert.ToInt32(reader[SaleOrder.colSalesUserID]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colCampaignID])) objSaleOrder.CampaignID = Convert.ToInt32(reader[SaleOrder.colCampaignID]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colStatusID])) objSaleOrder.StatusID = Convert.ToInt32(reader[SaleOrder.colStatusID]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colIsMultiple])) objSaleOrder.IsMultiple = Convert.ToBoolean(reader[SaleOrder.colIsMultiple]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colCreatedUser])) objSaleOrder.CreatedUser = Convert.ToInt32(reader[SaleOrder.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colCreatedDate])) objSaleOrder.CreatedDate = Convert.ToDateTime(reader[SaleOrder.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colUpdatedUser])) objSaleOrder.UpdatedUser = Convert.ToInt32(reader[SaleOrder.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colUpdatedDate])) objSaleOrder.UpdatedDate = Convert.ToDateTime(reader[SaleOrder.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colIsDeleted])) objSaleOrder.IsDeleted = Convert.ToBoolean(reader[SaleOrder.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colDeletedUser])) objSaleOrder.DeletedUser = Convert.ToInt32(reader[SaleOrder.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colDeletedDate])) objSaleOrder.DeletedDate = Convert.ToDateTime(reader[SaleOrder.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colDescription])) objSaleOrder.Description = Convert.ToString(reader[SaleOrder.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[SaleOrder.colSalesStatusID])) objSaleOrder.SalesStatusID = Convert.ToInt32(reader[SaleOrder.colSalesStatusID]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colDepartmentID])) objSaleOrder.DepartmentID = Convert.ToInt32(reader[SaleOrder.colDepartmentID]);
                    if (!Convert.IsDBNull(reader[SaleOrder.colReasonDeleted])) objSaleOrder.ReasonDeleted = Convert.ToString(reader[SaleOrder.colReasonDeleted]).Trim();

                }

                if (objSaleOrder != null)
                {
                    List<SaleOrderDetail> _lstSaleOrderDetail = null;
                    object[] objKeyword = new object[]
                        {
                            "@SALEORDERID", objSaleOrder.SaleOrderID
                        };
                    new DA_SalesOrderDetail().SearchDataToList(objIData, ref _lstSaleOrderDetail, objKeyword);
                    objSaleOrder.SaleOrderDetailList = _lstSaleOrderDetail;
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin đơn hàng", objEx.ToString());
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
		/// <param name="objSaleOrder">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(SaleOrder objSaleOrder)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                string strSaleOrderID = string.Empty;
                Insert(objIData, objSaleOrder, ref strSaleOrderID);
                if (!string.IsNullOrEmpty(strSaleOrderID))
                {
                    objSaleOrder.SaleOrderID = strSaleOrderID;

                    if (objSaleOrder.SaleOrderDetailList != null && objSaleOrder.SaleOrderDetailList.Count() > 0)
                    {
                        foreach (SaleOrderDetail objSaleOrderDetail in objSaleOrder.SaleOrderDetailList)
                        {
                            objSaleOrderDetail.SaleOrderID = strSaleOrderID;
                            new DA_SalesOrderDetail().Insert(objIData, objSaleOrderDetail);
                        }
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin đơn hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_SaleOrder -> Insert", Globals.ModuleName);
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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, SaleOrder objSaleOrder, ref string strSaleOrderID)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDER_ADD");
                objIData.AddParameter("@" + SaleOrder.colSaleOrderDate, objSaleOrder.SaleOrderDate);
                objIData.AddParameter("@" + SaleOrder.colSaleOrderCode, objSaleOrder.SaleOrderCode);
                objIData.AddParameter("@" + SaleOrder.colCustomerID, objSaleOrder.CustomerID);
                objIData.AddParameter("@" + SaleOrder.colCustomerName, objSaleOrder.CustomerName);
                objIData.AddParameter("@" + SaleOrder.colCustomerPhone, objSaleOrder.CustomerPhone);
                objIData.AddParameter("@" + SaleOrder.colCustomerAddress, objSaleOrder.CustomerAddress);
                objIData.AddParameter("@" + SaleOrder.colSalesUserID, objSaleOrder.SalesUserID);
                objIData.AddParameter("@" + SaleOrder.colCampaignID, objSaleOrder.CampaignID);
                objIData.AddParameter("@" + SaleOrder.colDescription, objSaleOrder.Description);
                objIData.AddParameter("@" + SaleOrder.colStatusID, objSaleOrder.StatusID);
                objIData.AddParameter("@" + SaleOrder.colSpreadSheetID, objSaleOrder.SpreadSheetID);
                objIData.AddParameter("@" + SaleOrder.colIsMultiple, objSaleOrder.IsMultiple);
                objIData.AddParameter("@" + SaleOrder.colCreatedUser, objSaleOrder.CreatedUser);

                strSaleOrderID = Convert.ToString(objIData.ExecStoreToString());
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
		/// <param name="objSaleOrder">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(SaleOrder objSaleOrder)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                Update(objIData, objSaleOrder);

                if (objSaleOrder.SaleOrderDetailList != null && objSaleOrder.SaleOrderDetailList.Count() > 0)
                {
                    foreach (SaleOrderDetail objSaleOrderDetail in objSaleOrder.SaleOrderDetailList)
                    {
                        if (string.IsNullOrWhiteSpace(objSaleOrderDetail.SaleOrderDetailID))
                        {
                            objSaleOrderDetail.SaleOrderID = objSaleOrder.SaleOrderID;
                            new DA_SalesOrderDetail().Insert(objIData, objSaleOrderDetail);
                        }
                        else if (objSaleOrderDetail.IsDeleted)
                            new DA_SalesOrderDetail().Delete(objIData, objSaleOrderDetail);
                        else
                            new DA_SalesOrderDetail().Update(objIData, objSaleOrderDetail);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin đơn hàng", objEx.ToString());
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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, SaleOrder objSaleOrder)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDER_UPD");
                objIData.AddParameter("@" + SaleOrder.colSaleOrderID, objSaleOrder.SaleOrderID);
                objIData.AddParameter("@" + SaleOrder.colSaleOrderDate, objSaleOrder.SaleOrderDate);
                objIData.AddParameter("@" + SaleOrder.colSaleOrderCode, objSaleOrder.SaleOrderCode);
                objIData.AddParameter("@" + SaleOrder.colCustomerID, objSaleOrder.CustomerID);
                objIData.AddParameter("@" + SaleOrder.colCustomerName, objSaleOrder.CustomerName);
                objIData.AddParameter("@" + SaleOrder.colCustomerPhone, objSaleOrder.CustomerPhone);
                objIData.AddParameter("@" + SaleOrder.colCustomerAddress, objSaleOrder.CustomerAddress);
                objIData.AddParameter("@" + SaleOrder.colSalesUserID, objSaleOrder.SalesUserID);
                objIData.AddParameter("@" + SaleOrder.colCampaignID, objSaleOrder.CampaignID);
                objIData.AddParameter("@" + SaleOrder.colDescription, objSaleOrder.Description);
                objIData.AddParameter("@" + SaleOrder.colStatusID, objSaleOrder.StatusID);
                objIData.AddParameter("@" + SaleOrder.colSalesStatusID, objSaleOrder.SalesStatusID);
                objIData.AddParameter("@" + SaleOrder.colIsMultiple, objSaleOrder.IsMultiple);
                objIData.AddParameter("@" + SaleOrder.colUpdatedUser, objSaleOrder.UpdatedUser);
                objIData.AddParameter("@" + SaleOrder.colDepartmentID, objSaleOrder.DepartmentID);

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
		/// <param name="objSaleOrder">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage UpdateStatusSales(SaleOrder objSaleOrder)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                UpdateStatusSales(objIData, objSaleOrder);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin đơn hàng", objEx.ToString());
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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void UpdateStatusSales(IData objIData, SaleOrder objSaleOrder)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDER_UPDSTT");
                objIData.AddParameter("@" + SaleOrder.colSaleOrderID, objSaleOrder.SaleOrderID);
                objIData.AddParameter("@" + SaleOrder.colSalesStatusID, objSaleOrder.SalesStatusID);
                objIData.AddParameter("@" + SaleOrder.colUpdatedUser, objSaleOrder.UpdatedUser);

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
		/// <param name="objSaleOrder">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage UpdateDepartment(int departmentID, string salesOrderIDList, int updatedUser)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                UpdateDepartment(objIData, departmentID, salesOrderIDList, updatedUser);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin đơn hàng", objEx.ToString());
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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void UpdateDepartment(IData objIData, int departmentID, string salesOrderIDList, int updatedUser)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDER_UPDDEP");
                objIData.AddParameter("@SALEORDERIDLIST", salesOrderIDList);
                objIData.AddParameter("@" + SaleOrder.colDepartmentID, departmentID);
                objIData.AddParameter("@" + SaleOrder.colUpdatedUser, updatedUser);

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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <param name="lstOrderIndex">Danh sách OrderIndex</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage UpdateStatusSaleOrder(int statusID, int statusSalesID, string salesOrderIDList, int updatedUser)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                UpdateStatusSaleOrder(objIData, statusID, statusSalesID, salesOrderIDList, updatedUser);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin đơn hàng", objEx.ToString());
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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void UpdateStatusSaleOrder(IData objIData, int statusID, int statusSalesID, string salesOrderIDList, int updatedUser)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDER_UPDSTA");
                objIData.AddParameter("@SALEORDERIDLIST", salesOrderIDList);
                objIData.AddParameter("@" + SaleOrder.colStatusID, statusID);
                objIData.AddParameter("@" + SaleOrder.colSalesStatusID, statusSalesID);
                objIData.AddParameter("@" + SaleOrder.colUpdatedUser, updatedUser);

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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(SaleOrder objSaleOrder)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objSaleOrder);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin đơn hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_SaleOrder -> Delete", Globals.ModuleName);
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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, SaleOrder objSaleOrder)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDER_DEL");
                objIData.AddParameter("@" + SaleOrder.colSaleOrderID, objSaleOrder.SaleOrderID);
                objIData.AddParameter("@" + SaleOrder.colDeletedUser, objSaleOrder.DeletedUser);
                objIData.AddParameter("@" + SaleOrder.colReasonDeleted, objSaleOrder.ReasonDeleted);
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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage DeleteMany(int deletedUser, string saleOrderIDList, string reasonDeleted)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                DeleteMany(objIData, deletedUser, saleOrderIDList, reasonDeleted);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin đơn hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_SaleOrder -> Delete", Globals.ModuleName);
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
        /// <param name="objSaleOrder">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void DeleteMany(IData objIData, int deletedUser, string saleOrderIDList, string reasonDeleted)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SM_SALEORDER_DELMANY");
                objIData.AddParameter("@SALEORDERIDLIST", saleOrderIDList);
                objIData.AddParameter("@" + SaleOrder.colDeletedUser, deletedUser);
                objIData.AddParameter("@" + SaleOrder.colReasonDeleted, reasonDeleted);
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
                objIData.CreateNewStoredProcedure("SM_SALEORDER_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin đơn hàng", objEx.ToString());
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
