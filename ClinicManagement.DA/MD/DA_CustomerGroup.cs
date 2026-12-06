using ClinicManagement.BO.MD;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ClinicManagement.DA.MD
{
    public partial class DA_CustomerGroup
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objCustomerGroup">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadPriceLevel(ref List<CustomerGroupPriceLevelDto> priceLevels)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRICELEVEL_GET");
                Dictionary<int, CustomerGroupPriceLevelDto> dict = new Dictionary<int, CustomerGroupPriceLevelDto>();

                IDataReader rd = objIData.ExecStoreToDataReader();
                while (rd.Read())
                {
                    int groupId = rd.GetInt32(rd.GetOrdinal("CustomerGroupId"));

                    if (!dict.ContainsKey(groupId))
                    {
                        dict[groupId] = new CustomerGroupPriceLevelDto
                        {
                            CustomerGroupId = groupId,
                            CustomerGroupName = rd["CustomerGroupName"].ToString()
                        };
                    }

                    int priceLevel = rd["PriceLevel"] == DBNull.Value ? 0 : Convert.ToInt32(rd["PriceLevel"]);
                    if (priceLevel >= 1 && priceLevel <= 5)
                    {
                        decimal qtyFrom = rd["QtyFrom"] == DBNull.Value ? 0 : Convert.ToDecimal(rd["QtyFrom"]);
                        decimal qtyTo = rd["QtyTo"] == DBNull.Value ? 0 : Convert.ToDecimal(rd["QtyTo"]);

                        dict[groupId].GetType().GetProperty($"Level{priceLevel}QtyFrom").SetValue(dict[groupId], qtyFrom);
                        dict[groupId].GetType().GetProperty($"Level{priceLevel}QtyTo").SetValue(dict[groupId], qtyTo);
                    }
                }
                rd.Close();

                priceLevels = dict.Values.ToList();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin cấu hình mức giá", objEx.ToString());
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
		/// <param name="intUpdatedUser">Đối tượng truyền vào</param>
		/// <param name="jsonData">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage UpdatePriceLevel(int intUpdatedUser, string jsonData)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();
                UpdatePriceLevel(objIData, intUpdatedUser, jsonData);
                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi lưu cấu hình mức giá", objEx.ToString());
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
        /// <param name="intUpdatedUser">Đối tượng truyền vào</param>
        /// <param name="jsonData">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void UpdatePriceLevel(IData objIData, int intUpdatedUser, string jsonData)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRICELEVEL_SAVE");
                objIData.AddParameter("@" + Product.colUpdatedUser, intUpdatedUser);
                objIData.AddParameter("@JSONDATA", jsonData);
                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objCustomerGroup">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref CustomerGroup objCustomerGroup, int intCustomerGroupID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_CUSTOMERGROUP_SEL");
                objIData.AddParameter("@" + CustomerGroup.colCustomerGroupID, intCustomerGroupID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objCustomerGroup == null)
                        objCustomerGroup = new CustomerGroup();
                    if (!Convert.IsDBNull(reader[CustomerGroup.colCustomerGroupID])) objCustomerGroup.CustomerGroupID = Convert.ToInt32(reader[CustomerGroup.colCustomerGroupID]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colCustomerGroupCode])) objCustomerGroup.CustomerGroupCode = Convert.ToString(reader[CustomerGroup.colCustomerGroupCode]).Trim();
                    if (!Convert.IsDBNull(reader[CustomerGroup.colCustomerGroupName])) objCustomerGroup.CustomerGroupName = Convert.ToString(reader[CustomerGroup.colCustomerGroupName]).Trim();
                    if (!Convert.IsDBNull(reader[CustomerGroup.colCustomerGroupNameChar])) objCustomerGroup.CustomerGroupNameChar = Convert.ToString(reader[CustomerGroup.colCustomerGroupNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[CustomerGroup.colCreatedUser])) objCustomerGroup.CreatedUser = Convert.ToInt32(reader[CustomerGroup.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colCreatedDate])) objCustomerGroup.CreatedDate = Convert.ToDateTime(reader[CustomerGroup.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colUpdatedUser])) objCustomerGroup.UpdatedUser = Convert.ToInt32(reader[CustomerGroup.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colUpdatedDate])) objCustomerGroup.UpdatedDate = Convert.ToDateTime(reader[CustomerGroup.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colIsDeleted])) objCustomerGroup.IsDeleted = Convert.ToBoolean(reader[CustomerGroup.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colDeletedUser])) objCustomerGroup.DeletedUser = Convert.ToInt32(reader[CustomerGroup.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colDeletedDate])) objCustomerGroup.DeletedDate = Convert.ToDateTime(reader[CustomerGroup.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colIsActive])) objCustomerGroup.IsActive = Convert.ToBoolean(reader[CustomerGroup.colIsActive]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colCustomerType])) objCustomerGroup.CustomerType = Convert.ToInt32(reader[CustomerGroup.colCustomerType]);
                    if (!Convert.IsDBNull(reader[CustomerGroup.colPriceLevel])) objCustomerGroup.PriceLevel = Convert.ToInt32(reader[CustomerGroup.colPriceLevel]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin nhóm", objEx.ToString());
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
		/// <param name="objCustomerGroup">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(CustomerGroup objCustomerGroup)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objCustomerGroup);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin nhóm", objEx.ToString());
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
        /// <param name="objCustomerGroup">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, CustomerGroup objCustomerGroup)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CUSTOMERGROUP_ADD");
                objIData.AddParameter("@" + CustomerGroup.colCustomerGroupCode, objCustomerGroup.CustomerGroupCode);
                objIData.AddParameter("@" + CustomerGroup.colCustomerGroupName, objCustomerGroup.CustomerGroupName);
                objIData.AddParameter("@" + CustomerGroup.colCustomerGroupNameChar, objCustomerGroup.CustomerGroupNameChar);
                objIData.AddParameter("@" + CustomerGroup.colCustomerType, objCustomerGroup.CustomerType);
                objIData.AddParameter("@" + CustomerGroup.colPriceLevel, objCustomerGroup.PriceLevel);
                objIData.AddParameter("@" + CustomerGroup.colCreatedUser, objCustomerGroup.CreatedUser);
                objIData.AddParameter("@" + CustomerGroup.colIsActive, objCustomerGroup.IsActive);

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
		/// <param name="objCustomerGroup">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(CustomerGroup objCustomerGroup)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objCustomerGroup);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin nhóm", objEx.ToString());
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
        /// <param name="objCustomerGroup">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, CustomerGroup objCustomerGroup)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CUSTOMERGROUP_UPD");
                objIData.AddParameter("@" + CustomerGroup.colCustomerGroupID, objCustomerGroup.CustomerGroupID);
                objIData.AddParameter("@" + CustomerGroup.colCustomerGroupCode, objCustomerGroup.CustomerGroupCode);
                objIData.AddParameter("@" + CustomerGroup.colCustomerGroupName, objCustomerGroup.CustomerGroupName);
                objIData.AddParameter("@" + CustomerGroup.colCustomerGroupNameChar, objCustomerGroup.CustomerGroupNameChar);
                objIData.AddParameter("@" + CustomerGroup.colCustomerType, objCustomerGroup.CustomerType);
                objIData.AddParameter("@" + CustomerGroup.colPriceLevel, objCustomerGroup.PriceLevel);
                objIData.AddParameter("@" + CustomerGroup.colUpdatedUser, objCustomerGroup.UpdatedUser);
                objIData.AddParameter("@" + CustomerGroup.colIsActive, objCustomerGroup.IsActive);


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
        /// <param name="objCustomerGroup">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(CustomerGroup objCustomerGroup)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objCustomerGroup);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin nhóm", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_CustomerGroup -> Delete", Globals.ModuleName);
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
        /// <param name="objCustomerGroup">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, CustomerGroup objCustomerGroup)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CUSTOMERGROUP_DEL");
                objIData.AddParameter("@" + CustomerGroup.colCustomerGroupID, objCustomerGroup.CustomerGroupID);
                objIData.AddParameter("@" + CustomerGroup.colDeletedUser, objCustomerGroup.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_CUSTOMERGROUP_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin nhóm", objEx.ToString());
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
