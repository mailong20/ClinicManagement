using ClinicManagement.BO.MD;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Data;

namespace ClinicManagement.DA.MD
{
    public partial class DA_Category
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objCategory">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Category objCategory, int intCategoryID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_CATEGORY_SEL");
                objIData.AddParameter("@" + Category.colCategoryID, intCategoryID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objCategory == null)
                        objCategory = new Category();
                    if (!Convert.IsDBNull(reader[Category.colCategoryID])) objCategory.CategoryID = Convert.ToInt32(reader[Category.colCategoryID]);
                    if (!Convert.IsDBNull(reader[Category.colCategoryCode])) objCategory.CategoryCode = Convert.ToString(reader[Category.colCategoryCode]).Trim();
                    if (!Convert.IsDBNull(reader[Category.colCategoryCodeChar])) objCategory.CategoryCodeChar = Convert.ToString(reader[Category.colCategoryCodeChar]).Trim();
                    if (!Convert.IsDBNull(reader[Category.colCategoryName])) objCategory.CategoryName = Convert.ToString(reader[Category.colCategoryName]).Trim();
                    if (!Convert.IsDBNull(reader[Category.colCategoryNameChar])) objCategory.CategoryNameChar = Convert.ToString(reader[Category.colCategoryNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Category.colDescription])) objCategory.Description = Convert.ToString(reader[Category.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Category.colIsActive])) objCategory.IsActive = Convert.ToBoolean(reader[Category.colIsActive]);
                    if (!Convert.IsDBNull(reader[Category.colCreatedUser])) objCategory.CreatedUser = Convert.ToInt32(reader[Category.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Category.colCreatedDate])) objCategory.CreatedDate = Convert.ToDateTime(reader[Category.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Category.colUpdatedUser])) objCategory.UpdatedUser = Convert.ToInt32(reader[Category.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Category.colUpdatedDate])) objCategory.UpdatedDate = Convert.ToDateTime(reader[Category.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Category.colIsDeleted])) objCategory.IsDeleted = Convert.ToBoolean(reader[Category.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Category.colDeletedUser])) objCategory.DeletedUser = Convert.ToInt32(reader[Category.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Category.colDeletedDate])) objCategory.DeletedDate = Convert.ToDateTime(reader[Category.colDeletedDate]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin ngành hàng", objEx.ToString());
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
		/// <param name="objCategory">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Category objCategory)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objCategory);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin ngành hàng", objEx.ToString());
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
        /// <param name="objCategory">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Category objCategory)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CATEGORY_ADD");
                objIData.AddParameter("@" + Category.colCategoryCode, objCategory.CategoryCode);
                objIData.AddParameter("@" + Category.colCategoryCodeChar, objCategory.CategoryCodeChar);
                objIData.AddParameter("@" + Category.colCategoryName, objCategory.CategoryName);
                objIData.AddParameter("@" + Category.colCategoryNameChar, objCategory.CategoryNameChar);
                objIData.AddParameter("@" + Category.colDescription, objCategory.Description);
                objIData.AddParameter("@" + Category.colIsActive, objCategory.IsActive);
                objIData.AddParameter("@" + Category.colCreatedUser, objCategory.CreatedUser);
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
		/// <param name="objCategory">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Category objCategory)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, objCategory);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin ngành hàng", objEx.ToString());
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
        /// <param name="objCategory">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Category objCategory)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CATEGORY_UPD");
                objIData.AddParameter("@" + Category.colCategoryID, objCategory.CategoryID);
                objIData.AddParameter("@" + Category.colCategoryCode, objCategory.CategoryCode);
                objIData.AddParameter("@" + Category.colCategoryCodeChar, objCategory.CategoryCodeChar);
                objIData.AddParameter("@" + Category.colCategoryName, objCategory.CategoryName);
                objIData.AddParameter("@" + Category.colCategoryNameChar, objCategory.CategoryNameChar);
                objIData.AddParameter("@" + Category.colDescription, objCategory.Description);
                objIData.AddParameter("@" + Category.colIsActive, objCategory.IsActive);
                objIData.AddParameter("@" + Category.colUpdatedUser, objCategory.UpdatedUser);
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
        /// <param name="objCategory">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Category objCategory)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objCategory);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin ngành hàng", objEx.ToString());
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
        /// <param name="objCategory">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Category objCategory)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_CATEGORY_DEL");
                objIData.AddParameter("@" + Category.colCategoryID, objCategory.CategoryID);
                objIData.AddParameter("@" + Category.colDeletedUser, objCategory.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_CATEGORY_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin ngành hàng", objEx.ToString());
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
