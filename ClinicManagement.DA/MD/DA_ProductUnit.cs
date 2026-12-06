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
    public partial class DA_ProductUnit
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objProductUnit">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref ProductUnit objProductUnit, int intProductUnitID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRODUCT_UNIT_SEL");
                objIData.AddParameter("@" + ProductUnit.colProductUnitID, intProductUnitID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objProductUnit == null)
                        objProductUnit = new ProductUnit();
                    if (!Convert.IsDBNull(reader[ProductUnit.colProductUnitID])) objProductUnit.ProductUnitID = Convert.ToInt32(reader[ProductUnit.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colProductID])) objProductUnit.ProductID = Convert.ToInt32(reader[ProductUnit.colProductID]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colQuantityUnitID])) objProductUnit.QuantityUnitID = Convert.ToInt32(reader[ProductUnit.colQuantityUnitID]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colIsDefault])) objProductUnit.IsDefault = Convert.ToBoolean(reader[ProductUnit.colIsDefault]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colRatio])) objProductUnit.Ratio = Convert.ToDecimal(reader[ProductUnit.colRatio]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colBarCode])) objProductUnit.BarCode = Convert.ToString(reader[ProductUnit.colBarCode]).Trim();
                    if (!Convert.IsDBNull(reader[ProductUnit.colSalePrice])) objProductUnit.SalePrice = Convert.ToDecimal(reader[ProductUnit.colSalePrice]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colInputPrice])) objProductUnit.InputPrice = Convert.ToDecimal(reader[ProductUnit.colInputPrice]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colWeight])) objProductUnit.Weight = Convert.ToDecimal(reader[ProductUnit.colWeight]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colIsActive])) objProductUnit.IsActive = Convert.ToBoolean(reader[ProductUnit.colIsActive]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colCreatedUser])) objProductUnit.CreatedUser = Convert.ToInt32(reader[ProductUnit.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colCreatedDate])) objProductUnit.CreatedDate = Convert.ToDateTime(reader[ProductUnit.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colUpdatedUser])) objProductUnit.UpdatedUser = Convert.ToInt32(reader[ProductUnit.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colUpdatedDate])) objProductUnit.UpdatedDate = Convert.ToDateTime(reader[ProductUnit.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colIsDeleted])) objProductUnit.IsDeleted = Convert.ToBoolean(reader[ProductUnit.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colDeletedUser])) objProductUnit.DeletedUser = Convert.ToInt32(reader[ProductUnit.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colDeletedDate])) objProductUnit.DeletedDate = Convert.ToDateTime(reader[ProductUnit.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colProductCode])) objProductUnit.ProductCode = Convert.ToString(reader[ProductUnit.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[ProductUnit.colProductName])) objProductUnit.ProductName = Convert.ToString(reader[ProductUnit.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[ProductUnit.colQuantityUnitName])) objProductUnit.QuantityUnitName = Convert.ToString(reader[ProductUnit.colQuantityUnitName]).Trim();
                    if (!Convert.IsDBNull(reader[ProductUnit.colSubGroupName])) objProductUnit.SubGroupName = Convert.ToString(reader[ProductUnit.colSubGroupName]).Trim();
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
		/// <param name="objProductUnit">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(ProductUnit objProductUnit)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objProductUnit);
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
        /// <param name="objProductUnit">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, ProductUnit objProductUnit)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_UNIT_ADD");
                objIData.AddParameter("@" + ProductUnit.colProductID, objProductUnit.ProductID);
                objIData.AddParameter("@" + ProductUnit.colQuantityUnitID, objProductUnit.QuantityUnitID);
                objIData.AddParameter("@" + ProductUnit.colIsDefault, objProductUnit.IsDefault);
                objIData.AddParameter("@" + ProductUnit.colRatio, objProductUnit.Ratio);
                objIData.AddParameter("@" + ProductUnit.colBarCode, objProductUnit.BarCode);
                objIData.AddParameter("@" + ProductUnit.colSalePrice, objProductUnit.SalePrice);
                objIData.AddParameter("@" + ProductUnit.colSalePrice2, objProductUnit.SalePrice2);
                objIData.AddParameter("@" + ProductUnit.colSalePrice3, objProductUnit.SalePrice3);
                objIData.AddParameter("@" + ProductUnit.colSalePrice4, objProductUnit.SalePrice4);
                objIData.AddParameter("@" + ProductUnit.colSalePrice5, objProductUnit.SalePrice5);
                objIData.AddParameter("@" + ProductUnit.colInputPrice, objProductUnit.InputPrice);
                objIData.AddParameter("@" + ProductUnit.colWeight, objProductUnit.Weight);
                objIData.AddParameter("@" + ProductUnit.colIsActive, objProductUnit.IsActive);
                objIData.AddParameter("@" + ProductUnit.colCreatedUser, objProductUnit.CreatedUser);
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
		/// <param name="objProductUnit">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(ProductUnit objProductUnit)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, objProductUnit);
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
        /// <param name="objProductUnit">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, ProductUnit objProductUnit)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_UNIT_UPD");
                objIData.AddParameter("@" + ProductUnit.colProductUnitID, objProductUnit.ProductUnitID);
                objIData.AddParameter("@" + ProductUnit.colProductID, objProductUnit.ProductID);
                objIData.AddParameter("@" + ProductUnit.colQuantityUnitID, objProductUnit.QuantityUnitID);
                objIData.AddParameter("@" + ProductUnit.colIsDefault, objProductUnit.IsDefault);
                objIData.AddParameter("@" + ProductUnit.colRatio, objProductUnit.Ratio);
                objIData.AddParameter("@" + ProductUnit.colBarCode, objProductUnit.BarCode);
                objIData.AddParameter("@" + ProductUnit.colSalePrice, objProductUnit.SalePrice);
                objIData.AddParameter("@" + ProductUnit.colSalePrice2, objProductUnit.SalePrice2);
                objIData.AddParameter("@" + ProductUnit.colSalePrice3, objProductUnit.SalePrice3);
                objIData.AddParameter("@" + ProductUnit.colSalePrice4, objProductUnit.SalePrice4);
                objIData.AddParameter("@" + ProductUnit.colSalePrice5, objProductUnit.SalePrice5);
                objIData.AddParameter("@" + ProductUnit.colInputPrice, objProductUnit.InputPrice);
                objIData.AddParameter("@" + ProductUnit.colWeight, objProductUnit.Weight);
                objIData.AddParameter("@" + ProductUnit.colIsActive, objProductUnit.IsActive);
                objIData.AddParameter("@" + ProductUnit.colUpdatedUser, objProductUnit.UpdatedUser);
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
        /// <param name="objProductUnit">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(ProductUnit objProductUnit)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objProductUnit);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin hình ảnh sản phẩm", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_ProductUnit -> Delete", Globals.ModuleName);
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
        /// <param name="objProductUnit">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, ProductUnit objProductUnit)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_UNIT_DEL");
                objIData.AddParameter("@" + ProductUnit.colProductUnitID, objProductUnit.ProductUnitID);
                objIData.AddParameter("@" + ProductUnit.colDeletedUser, objProductUnit.DeletedUser);
                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
		/// Get Price
		/// </summary>
		/// <param name="dtbData">Dữ liệu trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage GetPrice(ref DataTable dtbData, 
            int ProductUnitID, 
            int CustomerID, 
            decimal decQuantity = -1,
            int typeId = 0,
            DateTime? OrderDate = null
            )
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                if (!OrderDate.HasValue)
                    OrderDate = DateTime.Now;
                object[] objKeyword = new object[] {
                    "@CUSTOMERID", CustomerID,
                    "@PRODUCTUNITID", ProductUnitID,
                    "@QUANTITY", decQuantity,
                    "@TYPEID", typeId,
                    "@ORDERDATE", OrderDate
                };

                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRODUCT_GETPRICELEVEL");
                objIData.AddParameter(objKeyword);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi lấy giá sản phẩm", objEx.ToString());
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
		public ResultMessage SearchData(ref DataTable dtbData, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRODUCT_UNIT_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin sản phẩm", objEx.ToString());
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
		public ResultMessage SearchDataToList(ref List<ProductUnit> lstProductUnit, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            
            try
            {
                objIData.Connect();
                SearchDataToList(objIData, ref lstProductUnit, objKeywords);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin sản phẩm", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<ProductUnit> lstProductUnit, params object[] objKeywords)
        {
            ProductUnit objProductUnit = null;
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_UNIT_SRH");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (lstProductUnit == null)
                    lstProductUnit = new List<ProductUnit>();
                while (reader.Read())
                {
                    objProductUnit = new ProductUnit();
                    if (!Convert.IsDBNull(reader[ProductUnit.colProductUnitID])) objProductUnit.ProductUnitID = Convert.ToInt32(reader[ProductUnit.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colProductID])) objProductUnit.ProductID = Convert.ToInt32(reader[ProductUnit.colProductID]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colQuantityUnitID])) objProductUnit.QuantityUnitID = Convert.ToInt32(reader[ProductUnit.colQuantityUnitID]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colIsDefault])) objProductUnit.IsDefault = Convert.ToBoolean(reader[ProductUnit.colIsDefault]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colRatio])) objProductUnit.Ratio = Convert.ToDecimal(reader[ProductUnit.colRatio]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colBarCode])) objProductUnit.BarCode = Convert.ToString(reader[ProductUnit.colBarCode]).Trim();
                    if (!Convert.IsDBNull(reader[ProductUnit.colSalePrice])) objProductUnit.SalePrice = Convert.ToDecimal(reader[ProductUnit.colSalePrice]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colSalePrice2])) objProductUnit.SalePrice2 = Convert.ToDecimal(reader[ProductUnit.colSalePrice2]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colSalePrice3])) objProductUnit.SalePrice3 = Convert.ToDecimal(reader[ProductUnit.colSalePrice3]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colSalePrice4])) objProductUnit.SalePrice4 = Convert.ToDecimal(reader[ProductUnit.colSalePrice4]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colSalePrice5])) objProductUnit.SalePrice5 = Convert.ToDecimal(reader[ProductUnit.colSalePrice5]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colInputPrice])) objProductUnit.InputPrice = Convert.ToDecimal(reader[ProductUnit.colInputPrice]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colWeight])) objProductUnit.Weight = Convert.ToDecimal(reader[ProductUnit.colWeight]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colIsActive])) objProductUnit.IsActive = Convert.ToBoolean(reader[ProductUnit.colIsActive]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colCreatedUser])) objProductUnit.CreatedUser = Convert.ToInt32(reader[ProductUnit.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colCreatedDate])) objProductUnit.CreatedDate = Convert.ToDateTime(reader[ProductUnit.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colUpdatedUser])) objProductUnit.UpdatedUser = Convert.ToInt32(reader[ProductUnit.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colUpdatedDate])) objProductUnit.UpdatedDate = Convert.ToDateTime(reader[ProductUnit.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colIsDeleted])) objProductUnit.IsDeleted = Convert.ToBoolean(reader[ProductUnit.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colDeletedUser])) objProductUnit.DeletedUser = Convert.ToInt32(reader[ProductUnit.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colDeletedDate])) objProductUnit.DeletedDate = Convert.ToDateTime(reader[ProductUnit.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[ProductUnit.colCreatedUserName])) objProductUnit.CreatedUserName = Convert.ToString(reader[ProductUnit.colCreatedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[ProductUnit.colUpdatedUserName])) objProductUnit.UpdatedUserName = Convert.ToString(reader[ProductUnit.colUpdatedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[ProductUnit.colDeletedUserName])) objProductUnit.DeletedUserName = Convert.ToString(reader[ProductUnit.colDeletedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[ProductUnit.colQuantityUnitName])) objProductUnit.QuantityUnitName = Convert.ToString(reader[ProductUnit.colQuantityUnitName]).Trim();
                    lstProductUnit.Add(objProductUnit);
                }
                reader.Close();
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
		/// <param name="ProductUnitList">Đối tượng truyền vào</param>
		/// <param name="intUpdatedUser">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(List<ProductUnit> ProductUnitList, int intUpdatedUser)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                if (ProductUnitList != null && ProductUnitList.Count() > 0)
                {
                    foreach (ProductUnit objProductUnit in ProductUnitList)
                    {
                        objProductUnit.UpdatedUser = intUpdatedUser;
                        new DA_ProductUnit().Update(objIData, objProductUnit);
                    }
                }

                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin sản phẩm", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        /// <summary>
        /// Cập nhật nhanh thông tin sản phẩm
        /// </summary>
        /// <param name="intProductUnitID"></param>
        /// <param name="strProductName"></param>
        /// <param name="decSalePrice"></param>
        /// <param name="decInputPrice"></param>
        /// <param name="intUpdatedUser"></param>
        /// <returns></returns>
		public ResultMessage Update(
            int intProductUnitID, 
            int intProductId, 
            string strProductName,
            decimal decSalePrice,
            decimal decSalePrice2,
            decimal decSalePrice3,
            decimal decSalePrice4,
            decimal decSalePrice5,
            decimal decInputPrice, 
            int intUpdatedUser)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, 
                    intProductUnitID, 
                    intProductId, 
                    strProductName, 
                    decSalePrice, 
                    decSalePrice2, 
                    decSalePrice3, 
                    decSalePrice4, 
                    decSalePrice5, 
                    decInputPrice, 
                    intUpdatedUser);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin sản phẩm", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }


        /// <summary>
        /// Cập nhật nhanh thông tin sản phẩm
        /// </summary>
        /// <param name="objIData"></param>
        /// <param name="intProductUnitID"></param>
        /// <param name="strProductName"></param>
        /// <param name="decSalePrice"></param>
        /// <param name="decInputPrice"></param>
        /// <param name="intUpdatedUser"></param>
        public void Update(IData objIData, 
            int intProductUnitID,
            int intProductId, 
            string strProductName, 
            decimal decSalePrice,
            decimal decSalePrice2,
            decimal decSalePrice3,
            decimal decSalePrice4,
            decimal decSalePrice5,
            decimal decInputPrice,
            int intUpdatedUser)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_UPD_PRICE_2");
                objIData.AddParameter("@" + ProductUnit.colUpdatedUser, intUpdatedUser);
                objIData.AddParameter("@" + ProductUnit.colProductUnitID, intProductUnitID);
                objIData.AddParameter("@" + ProductUnit.colProductID, intProductId);
                objIData.AddParameter("@" + ProductUnit.colProductName, strProductName);
                objIData.AddParameter("@" + ProductUnit.colSalePrice, decSalePrice);
                objIData.AddParameter("@" + ProductUnit.colSalePrice2, decSalePrice2);
                objIData.AddParameter("@" + ProductUnit.colSalePrice3, decSalePrice3);
                objIData.AddParameter("@" + ProductUnit.colSalePrice4, decSalePrice4);
                objIData.AddParameter("@" + ProductUnit.colSalePrice5, decSalePrice5);
                objIData.AddParameter("@" + ProductUnit.colInputPrice, decInputPrice);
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
