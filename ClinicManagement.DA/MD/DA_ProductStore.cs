using Library.DataAccess;
using Library.WebCore;
using System;
using System.Data;

namespace ClinicManagement.DA.MD
{
    public partial class DA_ProductStore
    {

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
                objIData.CreateNewStoredProcedure("MD_PRODUCT_STORE_SRH");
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
		public ResultMessage SearchDataPrintBarCode(ref DataTable dtbData, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRODUCT_STORE_SRH_BARCODE");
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
		public ResultMessage SearchDataPriceList(ref DataTable dtbData, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRODUCT_STORE_CUSTOM_SRH");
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

        //      /// <summary>
        ///// Tìm kiếm thông tin 
        ///// </summary>
        ///// <param name="dtbData">Dữ liệu trả về</param>
        ///// <param name="objKeywords">Điều kiện tìm kiếm truyền vào</param>
        ///// <returns>Kết quả trả về</returns>
        //public ResultMessage SearchDataToList(ref List<ProductUnit> lstProductUnit, params object[] objKeywords)
        //      {
        //          ResultMessage objResultMessage = new ResultMessage();
        //          IData objIData = Library.DataAccess.Data.CreateData();

        //          try
        //          {
        //              objIData.Connect();
        //              SearchDataToList(objIData, ref lstProductUnit, objKeywords);
        //          }
        //          catch (Exception objEx)
        //          {
        //              objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin hình ảnh sản phẩm", objEx.ToString());
        //              return objResultMessage;
        //          }
        //          finally
        //          {
        //              objIData.Disconnect();
        //          }
        //          return objResultMessage;
        //      }

        //      public void SearchDataToList(IData objIData, ref List<ProductUnit> lstProductUnit, params object[] objKeywords)
        //      {
        //          ProductUnit objProductUnit = null;
        //          try
        //          {
        //              objIData.CreateNewStoredProcedure("MD_PRODUCT_STORE_SRH");
        //              objIData.AddParameter(objKeywords);
        //              IDataReader reader = objIData.ExecStoreToDataReader();
        //              if (lstProductUnit == null)
        //                  lstProductUnit = new List<ProductUnit>();
        //              while (reader.Read())
        //              {
        //                  objProductUnit = new ProductUnit();
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colProductUnitID])) objProductUnit.ProductUnitID = Convert.ToInt32(reader[ProductUnit.colProductUnitID]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colProductID])) objProductUnit.ProductID = Convert.ToInt32(reader[ProductUnit.colProductID]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colQuantityUnitID])) objProductUnit.QuantityUnitID = Convert.ToInt32(reader[ProductUnit.colQuantityUnitID]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colIsDefault])) objProductUnit.IsDefault = Convert.ToBoolean(reader[ProductUnit.colIsDefault]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colRatio])) objProductUnit.Ratio = Convert.ToDecimal(reader[ProductUnit.colRatio]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colBarCode])) objProductUnit.BarCode = Convert.ToString(reader[ProductUnit.colBarCode]).Trim();
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colSalePrice])) objProductUnit.SalePrice = Convert.ToDecimal(reader[ProductUnit.colSalePrice]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colInputPrice])) objProductUnit.InputPrice = Convert.ToDecimal(reader[ProductUnit.colInputPrice]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colWeight])) objProductUnit.Weight = Convert.ToDecimal(reader[ProductUnit.colWeight]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colIsActive])) objProductUnit.IsActive = Convert.ToBoolean(reader[ProductUnit.colIsActive]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colCreatedUser])) objProductUnit.CreatedUser = Convert.ToInt32(reader[ProductUnit.colCreatedUser]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colCreatedDate])) objProductUnit.CreatedDate = Convert.ToDateTime(reader[ProductUnit.colCreatedDate]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colUpdatedUser])) objProductUnit.UpdatedUser = Convert.ToInt32(reader[ProductUnit.colUpdatedUser]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colUpdatedDate])) objProductUnit.UpdatedDate = Convert.ToDateTime(reader[ProductUnit.colUpdatedDate]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colIsDeleted])) objProductUnit.IsDeleted = Convert.ToBoolean(reader[ProductUnit.colIsDeleted]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colDeletedUser])) objProductUnit.DeletedUser = Convert.ToInt32(reader[ProductUnit.colDeletedUser]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colDeletedDate])) objProductUnit.DeletedDate = Convert.ToDateTime(reader[ProductUnit.colDeletedDate]);
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colCreatedUserName])) objProductUnit.CreatedUserName = Convert.ToString(reader[ProductUnit.colCreatedUserName]).Trim();
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colUpdatedUserName])) objProductUnit.UpdatedUserName = Convert.ToString(reader[ProductUnit.colUpdatedUserName]).Trim();
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colDeletedUserName])) objProductUnit.DeletedUserName = Convert.ToString(reader[ProductUnit.colDeletedUserName]).Trim();
        //                  if (!Convert.IsDBNull(reader[ProductUnit.colQuantityUnitName])) objProductUnit.QuantityUnitName = Convert.ToString(reader[ProductUnit.colQuantityUnitName]).Trim();
        //                  lstProductUnit.Add(objProductUnit);
        //              }
        //              reader.Close();
        //          }
        //          catch (Exception objEx)
        //          {
        //              objIData.RollBackTransaction();
        //              throw (objEx);
        //          }
        //      }
    }
}
