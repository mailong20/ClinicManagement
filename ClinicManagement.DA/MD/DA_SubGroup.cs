using ClinicManagement.BO.MD;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Data;

namespace ClinicManagement.DA.MD
{
    public partial class DA_SubGroup
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objSubGroup">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref SubGroup objSubGroup, int intSubGroupID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_SUBGROUP_SEL");
                objIData.AddParameter("@" + SubGroup.colSubGroupID, intSubGroupID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objSubGroup == null)
                        objSubGroup = new SubGroup();
                    if (!Convert.IsDBNull(reader[SubGroup.colSubGroupID])) objSubGroup.SubGroupID = Convert.ToInt32(reader[SubGroup.colSubGroupID]);
                    if (!Convert.IsDBNull(reader[SubGroup.colSubGroupCode])) objSubGroup.SubGroupCode = Convert.ToString(reader[SubGroup.colSubGroupCode]).Trim();
                    if (!Convert.IsDBNull(reader[SubGroup.colSubGroupCodeChar])) objSubGroup.SubGroupCodeChar = Convert.ToString(reader[SubGroup.colSubGroupCodeChar]).Trim();
                    if (!Convert.IsDBNull(reader[SubGroup.colSubGroupName])) objSubGroup.SubGroupName = Convert.ToString(reader[SubGroup.colSubGroupName]).Trim();
                    if (!Convert.IsDBNull(reader[SubGroup.colSubGroupNameChar])) objSubGroup.SubGroupNameChar = Convert.ToString(reader[SubGroup.colSubGroupNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[SubGroup.colDescription])) objSubGroup.Description = Convert.ToString(reader[SubGroup.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[SubGroup.colIsActive])) objSubGroup.IsActive = Convert.ToBoolean(reader[SubGroup.colIsActive]);
                    if (!Convert.IsDBNull(reader[SubGroup.colCreatedUser])) objSubGroup.CreatedUser = Convert.ToInt32(reader[SubGroup.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[SubGroup.colCreatedDate])) objSubGroup.CreatedDate = Convert.ToDateTime(reader[SubGroup.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[SubGroup.colUpdatedUser])) objSubGroup.UpdatedUser = Convert.ToInt32(reader[SubGroup.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[SubGroup.colUpdatedDate])) objSubGroup.UpdatedDate = Convert.ToDateTime(reader[SubGroup.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[SubGroup.colIsDeleted])) objSubGroup.IsDeleted = Convert.ToBoolean(reader[SubGroup.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[SubGroup.colDeletedUser])) objSubGroup.DeletedUser = Convert.ToInt32(reader[SubGroup.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[SubGroup.colDeletedDate])) objSubGroup.DeletedDate = Convert.ToDateTime(reader[SubGroup.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[SubGroup.colCategoryId])) objSubGroup.CategoryId = Convert.ToInt32(reader[SubGroup.colCategoryId]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin nhóm hàng", objEx.ToString());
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
		/// <param name="objSubGroup">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(SubGroup objSubGroup)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objSubGroup);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin nhóm hàng", objEx.ToString());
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
        /// <param name="objSubGroup">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, SubGroup objSubGroup)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_SUBGROUP_ADD");
                objIData.AddParameter("@" + SubGroup.colCategoryId, objSubGroup.CategoryId);
                objIData.AddParameter("@" + SubGroup.colSubGroupCode, objSubGroup.SubGroupCode);
                objIData.AddParameter("@" + SubGroup.colSubGroupCodeChar, objSubGroup.SubGroupCodeChar);
                objIData.AddParameter("@" + SubGroup.colSubGroupName, objSubGroup.SubGroupName);
                objIData.AddParameter("@" + SubGroup.colSubGroupNameChar, objSubGroup.SubGroupNameChar);
                objIData.AddParameter("@" + SubGroup.colDescription, objSubGroup.Description);
                objIData.AddParameter("@" + SubGroup.colIsActive, objSubGroup.IsActive);
                objIData.AddParameter("@" + SubGroup.colCreatedUser, objSubGroup.CreatedUser);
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
		/// <param name="objSubGroup">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(SubGroup objSubGroup)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, objSubGroup);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin nhóm hàng", objEx.ToString());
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
        /// <param name="objSubGroup">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, SubGroup objSubGroup)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_SUBGROUP_UPD");
                objIData.AddParameter("@" + SubGroup.colCategoryId, objSubGroup.CategoryId);
                objIData.AddParameter("@" + SubGroup.colSubGroupID, objSubGroup.SubGroupID);
                objIData.AddParameter("@" + SubGroup.colSubGroupCode, objSubGroup.SubGroupCode);
                objIData.AddParameter("@" + SubGroup.colSubGroupCodeChar, objSubGroup.SubGroupCodeChar);
                objIData.AddParameter("@" + SubGroup.colSubGroupName, objSubGroup.SubGroupName);
                objIData.AddParameter("@" + SubGroup.colSubGroupNameChar, objSubGroup.SubGroupNameChar);
                objIData.AddParameter("@" + SubGroup.colDescription, objSubGroup.Description);
                objIData.AddParameter("@" + SubGroup.colIsActive, objSubGroup.IsActive);
                objIData.AddParameter("@" + SubGroup.colUpdatedUser, objSubGroup.UpdatedUser);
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
        /// <param name="objSubGroup">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(SubGroup objSubGroup)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objSubGroup);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin nhóm hàng", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_SubGroup -> Delete", Globals.ModuleName);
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
        /// <param name="objSubGroup">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, SubGroup objSubGroup)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_SUBGROUP_DEL");
                objIData.AddParameter("@" + SubGroup.colSubGroupID, objSubGroup.SubGroupID);
                objIData.AddParameter("@" + SubGroup.colDeletedUser, objSubGroup.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_SUBGROUP_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin nhóm hàng", objEx.ToString());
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
