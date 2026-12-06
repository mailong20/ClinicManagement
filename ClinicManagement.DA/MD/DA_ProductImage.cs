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
    public partial class DA_ProductImage
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objProductImage">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref ProductImage objProductImage, string strImageID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRODUCT_IMAGE_SEL");
                objIData.AddParameter("@" + ProductImage.colImageID, strImageID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objProductImage == null)
                        objProductImage = new ProductImage();
                    if (!Convert.IsDBNull(reader[ProductImage.colImageID])) objProductImage.ImageID = Convert.ToString(reader[ProductImage.colImageID]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colProductID])) objProductImage.ProductID = Convert.ToInt32(reader[ProductImage.colProductID]);
                    if (!Convert.IsDBNull(reader[ProductImage.colQuantityUnitID])) objProductImage.QuantityUnitID = Convert.ToInt32(reader[ProductImage.colQuantityUnitID]);
                    if (!Convert.IsDBNull(reader[ProductImage.colImageName])) objProductImage.ImageName = Convert.ToString(reader[ProductImage.colImageName]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colImageNameChar])) objProductImage.ImageNameChar = Convert.ToString(reader[ProductImage.colImageNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colLocalPath])) objProductImage.LocalPath = Convert.ToString(reader[ProductImage.colLocalPath]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colUrlPath])) objProductImage.UrlPath = Convert.ToString(reader[ProductImage.colUrlPath]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colDescription])) objProductImage.Description = Convert.ToString(reader[ProductImage.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colIsActive])) objProductImage.IsActive = Convert.ToBoolean(reader[ProductImage.colIsActive]);
                    if (!Convert.IsDBNull(reader[ProductImage.colCreatedUser])) objProductImage.CreatedUser = Convert.ToInt32(reader[ProductImage.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[ProductImage.colCreatedDate])) objProductImage.CreatedDate = Convert.ToDateTime(reader[ProductImage.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[ProductImage.colUpdatedUser])) objProductImage.UpdatedUser = Convert.ToInt32(reader[ProductImage.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[ProductImage.colUpdatedDate])) objProductImage.UpdatedDate = Convert.ToDateTime(reader[ProductImage.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[ProductImage.colIsDeleted])) objProductImage.IsDeleted = Convert.ToBoolean(reader[ProductImage.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[ProductImage.colDeletedUser])) objProductImage.DeletedUser = Convert.ToInt32(reader[ProductImage.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[ProductImage.colDeletedDate])) objProductImage.DeletedDate = Convert.ToDateTime(reader[ProductImage.colDeletedDate]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin hình ảnh sản phẩm", objEx.ToString());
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
		/// <param name="objProductImage">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(ProductImage objProductImage)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objProductImage);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin hình ảnh sản phẩm", objEx.ToString());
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
        /// <param name="objProductImage">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, ProductImage objProductImage)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_IMAGE_ADD");
                objIData.AddParameter("@" + ProductImage.colProductID, objProductImage.ProductID);
                objIData.AddParameter("@" + ProductImage.colQuantityUnitID, objProductImage.QuantityUnitID);
                objIData.AddParameter("@" + ProductImage.colImageName, objProductImage.ImageName);
                objIData.AddParameter("@" + ProductImage.colImageNameChar, objProductImage.ImageNameChar);
                objIData.AddParameter("@" + ProductImage.colLocalPath, objProductImage.LocalPath);
                objIData.AddParameter("@" + ProductImage.colUrlPath, objProductImage.UrlPath);
                objIData.AddParameter("@" + ProductImage.colDescription, objProductImage.Description);
                objIData.AddParameter("@" + ProductImage.colIsActive, objProductImage.IsActive);
                objIData.AddParameter("@" + ProductImage.colCreatedUser, objProductImage.CreatedUser);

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
		/// <param name="objProductImage">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(ProductImage objProductImage)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, objProductImage);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin hình ảnh sản phẩm", objEx.ToString());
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
        /// <param name="objProductImage">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, ProductImage objProductImage)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_IMAGE_UPD");
                objIData.AddParameter("@" + ProductImage.colImageID, objProductImage.ImageID);
                objIData.AddParameter("@" + ProductImage.colProductID, objProductImage.ProductID);
                objIData.AddParameter("@" + ProductImage.colQuantityUnitID, objProductImage.QuantityUnitID);
                objIData.AddParameter("@" + ProductImage.colImageName, objProductImage.ImageName);
                objIData.AddParameter("@" + ProductImage.colImageNameChar, objProductImage.ImageNameChar);
                objIData.AddParameter("@" + ProductImage.colLocalPath, objProductImage.LocalPath);
                objIData.AddParameter("@" + ProductImage.colUrlPath, objProductImage.UrlPath);
                objIData.AddParameter("@" + ProductImage.colDescription, objProductImage.Description);
                objIData.AddParameter("@" + ProductImage.colIsActive, objProductImage.IsActive);
                objIData.AddParameter("@" + ProductImage.colUpdatedUser, objProductImage.UpdatedUser);
                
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
        /// <param name="objProductImage">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(ProductImage objProductImage)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objProductImage);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin hình ảnh sản phẩm", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_ProductImage -> Delete", Globals.ModuleName);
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
        /// <param name="objProductImage">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, ProductImage objProductImage)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_IMAGE_DEL");
                objIData.AddParameter("@" + ProductImage.colImageID, objProductImage.ImageID);
                objIData.AddParameter("@" + ProductImage.colDeletedUser, objProductImage.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_PRODUCT_IMAGE_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin hình ảnh sản phẩm", objEx.ToString());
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
		public ResultMessage SearchDataToList(ref List<ProductImage> lstProductImage, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            
            try
            {
                objIData.Connect();
                SearchDataToList(objIData, ref lstProductImage, objKeywords);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin hình ảnh sản phẩm", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<ProductImage> lstProductImage, params object[] objKeywords)
        {
            ProductImage objProductImage = null;
            if (lstProductImage == null)
                lstProductImage = new List<ProductImage>();
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_IMAGE_SRH");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                while (reader.Read())
                {
                    objProductImage = new ProductImage();
                    if (!Convert.IsDBNull(reader[ProductImage.colImageID])) objProductImage.ImageID = Convert.ToString(reader[ProductImage.colImageID]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colProductID])) objProductImage.ProductID = Convert.ToInt32(reader[ProductImage.colProductID]);
                    if (!Convert.IsDBNull(reader[ProductImage.colQuantityUnitID])) objProductImage.QuantityUnitID = Convert.ToInt32(reader[ProductImage.colQuantityUnitID]);
                    if (!Convert.IsDBNull(reader[ProductImage.colImageName])) objProductImage.ImageName = Convert.ToString(reader[ProductImage.colImageName]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colImageNameChar])) objProductImage.ImageNameChar = Convert.ToString(reader[ProductImage.colImageNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colLocalPath])) objProductImage.LocalPath = Convert.ToString(reader[ProductImage.colLocalPath]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colUrlPath])) objProductImage.UrlPath = Convert.ToString(reader[ProductImage.colUrlPath]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colDescription])) objProductImage.Description = Convert.ToString(reader[ProductImage.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colIsActive])) objProductImage.IsActive = Convert.ToBoolean(reader[ProductImage.colIsActive]);
                    if (!Convert.IsDBNull(reader[ProductImage.colCreatedUser])) objProductImage.CreatedUser = Convert.ToInt32(reader[ProductImage.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[ProductImage.colCreatedDate])) objProductImage.CreatedDate = Convert.ToDateTime(reader[ProductImage.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[ProductImage.colUpdatedUser])) objProductImage.UpdatedUser = Convert.ToInt32(reader[ProductImage.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[ProductImage.colUpdatedDate])) objProductImage.UpdatedDate = Convert.ToDateTime(reader[ProductImage.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[ProductImage.colIsDeleted])) objProductImage.IsDeleted = Convert.ToBoolean(reader[ProductImage.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[ProductImage.colDeletedUser])) objProductImage.DeletedUser = Convert.ToInt32(reader[ProductImage.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[ProductImage.colDeletedDate])) objProductImage.DeletedDate = Convert.ToDateTime(reader[ProductImage.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[ProductImage.colCreatedUserName])) objProductImage.CreatedUserName = Convert.ToString(reader[ProductImage.colCreatedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colUpdatedUserName])) objProductImage.UpdatedUserName = Convert.ToString(reader[ProductImage.colUpdatedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[ProductImage.colDeletedUserName])) objProductImage.DeletedUserName = Convert.ToString(reader[ProductImage.colDeletedUserName]).Trim();

                    lstProductImage.Add(objProductImage);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }
    }
}
