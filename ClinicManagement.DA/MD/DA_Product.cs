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
    public partial class DA_Product
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objProduct">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Product objProduct, int intProductID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRODUCT_SEL");
                objIData.AddParameter("@" + Product.colProductID, intProductID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objProduct == null)
                        objProduct = new Product();
                    if (!Convert.IsDBNull(reader[Product.colProductID])) objProduct.ProductID = Convert.ToInt32(reader[Product.colProductID]);
                    if (!Convert.IsDBNull(reader[Product.colProductUnitID])) objProduct.ProductUnitID = Convert.ToInt32(reader[Product.colProductUnitID]);
                    if (!Convert.IsDBNull(reader[Product.colProductCode])) objProduct.ProductCode = Convert.ToString(reader[Product.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colProductCodeChar])) objProduct.ProductCodeChar = Convert.ToString(reader[Product.colProductCodeChar]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colProductName])) objProduct.ProductName = Convert.ToString(reader[Product.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colProductNameChar])) objProduct.ProductNameChar = Convert.ToString(reader[Product.colProductNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colSubGroupID])) objProduct.SubGroupID = Convert.ToInt32(reader[Product.colSubGroupID]);
                    if (!Convert.IsDBNull(reader[Product.colVatTypeID])) objProduct.VatTypeID = Convert.ToInt32(reader[Product.colVatTypeID]);
                    if (!Convert.IsDBNull(reader[Product.colVat])) objProduct.Vat = Convert.ToInt32(reader[Product.colVat]);
                    if (!Convert.IsDBNull(reader[Product.colVatTypeName])) objProduct.VatTypeName = Convert.ToString(reader[Product.colVatTypeName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colQuantityUnitID])) objProduct.QuantityUnitID = Convert.ToInt32(reader[Product.colQuantityUnitID]);
                    if (!Convert.IsDBNull(reader[Product.colInvoiceProductName])) objProduct.InvoiceProductName = Convert.ToString(reader[Product.colInvoiceProductName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colMinQuantityInStock])) objProduct.MinQuantityInStock = Convert.ToDecimal(reader[Product.colMinQuantityInStock]);
                    if (!Convert.IsDBNull(reader[Product.colIsScale])) objProduct.IsScale = Convert.ToBoolean(reader[Product.colIsScale]);
                    if (!Convert.IsDBNull(reader[Product.colIsInvoice])) objProduct.IsInvoice = Convert.ToBoolean(reader[Product.colIsInvoice]);
                    if (!Convert.IsDBNull(reader[Product.colDescription])) objProduct.Description = Convert.ToString(reader[Product.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colColorID])) objProduct.ColorID = Convert.ToInt32(reader[Product.colColorID]);
                    if (!Convert.IsDBNull(reader[Product.colSizeID])) objProduct.SizeID = Convert.ToInt32(reader[Product.colSizeID]);
                    if (!Convert.IsDBNull(reader[Product.colSizeName])) objProduct.SizeName = Convert.ToString(reader[Product.colSizeName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colColorName])) objProduct.ColorName = Convert.ToString(reader[Product.colColorName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colDescriptionChar])) objProduct.DescriptionChar = Convert.ToString(reader[Product.colDescriptionChar]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colIsActive])) objProduct.IsActive = Convert.ToBoolean(reader[Product.colIsActive]);
                    if (!Convert.IsDBNull(reader[Product.colIsService])) objProduct.IsService = Convert.ToBoolean(reader[Product.colIsService]);
                    if (!Convert.IsDBNull(reader[Product.colCreatedUser])) objProduct.CreatedUser = Convert.ToInt32(reader[Product.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Product.colCreatedDate])) objProduct.CreatedDate = Convert.ToDateTime(reader[Product.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Product.colUpdatedUser])) objProduct.UpdatedUser = Convert.ToInt32(reader[Product.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Product.colUpdatedDate])) objProduct.UpdatedDate = Convert.ToDateTime(reader[Product.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Product.colIsDeleted])) objProduct.IsDeleted = Convert.ToBoolean(reader[Product.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Product.colDeletedUser])) objProduct.DeletedUser = Convert.ToInt32(reader[Product.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Product.colDeletedDate])) objProduct.DeletedDate = Convert.ToDateTime(reader[Product.colDeletedDate]);
                    
                    if (!Convert.IsDBNull(reader[Product.colCustomerID])) objProduct.CustomerID = Convert.ToInt32(reader[Product.colCustomerID]);
                    if (!Convert.IsDBNull(reader[Product.colCommission])) objProduct.Commision = Convert.ToDecimal(reader[Product.colCommission]);
                    if (!Convert.IsDBNull(reader[Product.colAttribute01])) objProduct.Attribute01 = Convert.ToBoolean(reader[Product.colAttribute01]);
                    if (!Convert.IsDBNull(reader[Product.colAttribute02])) objProduct.Attribute02 = Convert.ToInt32(reader[Product.colAttribute02]);
                    if (!Convert.IsDBNull(reader[Product.colAttribute03])) objProduct.Attribute03 = Convert.ToDecimal(reader[Product.colAttribute03]);
                    if (!Convert.IsDBNull(reader[Product.colAttribute04])) objProduct.Attribute04 = Convert.ToString(reader[Product.colAttribute04]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colAttributeName01])) objProduct.AttributeName01 = Convert.ToString(reader[Product.colAttributeName01]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colAttributeName02])) objProduct.AttributeName02 = Convert.ToString(reader[Product.colAttributeName02]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colAttributeName03])) objProduct.AttributeName03 = Convert.ToString(reader[Product.colAttributeName03]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colAttributeName04])) objProduct.AttributeName04 = Convert.ToString(reader[Product.colAttributeName04]).Trim();

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin sản phẩm", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        /// <summary>
        /// Nạp thông tin 
        /// </summary>
        /// <param name="objProduct">Đối tượng trả về</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage LoadTotalInfo(ref Product objProduct, int intProductID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRODUCT_SEL");
                objIData.AddParameter("@" + Product.colProductID, intProductID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objProduct == null)
                        objProduct = new Product();
                    if (!Convert.IsDBNull(reader[Product.colProductID])) objProduct.ProductID = Convert.ToInt32(reader[Product.colProductID]);
                    if (!Convert.IsDBNull(reader[Product.colProductCode])) objProduct.ProductCode = Convert.ToString(reader[Product.colProductCode]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colProductCodeChar])) objProduct.ProductCodeChar = Convert.ToString(reader[Product.colProductCodeChar]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colProductName])) objProduct.ProductName = Convert.ToString(reader[Product.colProductName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colProductNameChar])) objProduct.ProductNameChar = Convert.ToString(reader[Product.colProductNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colSubGroupID])) objProduct.SubGroupID = Convert.ToInt32(reader[Product.colSubGroupID]);
                    if (!Convert.IsDBNull(reader[Product.colVatTypeID])) objProduct.VatTypeID = Convert.ToInt32(reader[Product.colVatTypeID]);
                    if (!Convert.IsDBNull(reader[Product.colVat])) objProduct.Vat = Convert.ToInt32(reader[Product.colVat]);
                    if (!Convert.IsDBNull(reader[Product.colVatTypeName])) objProduct.VatTypeName = Convert.ToString(reader[Product.colVatTypeName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colQuantityUnitID])) objProduct.QuantityUnitID = Convert.ToInt32(reader[Product.colQuantityUnitID]);
                    if (!Convert.IsDBNull(reader[Product.colInvoiceProductName])) objProduct.InvoiceProductName = Convert.ToString(reader[Product.colInvoiceProductName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colMinQuantityInStock])) objProduct.MinQuantityInStock = Convert.ToDecimal(reader[Product.colMinQuantityInStock]);
                    if (!Convert.IsDBNull(reader[Product.colIsScale])) objProduct.IsScale = Convert.ToBoolean(reader[Product.colIsScale]);
                    if (!Convert.IsDBNull(reader[Product.colIsInvoice])) objProduct.IsInvoice = Convert.ToBoolean(reader[Product.colIsInvoice]);
                    if (!Convert.IsDBNull(reader[Product.colDescription])) objProduct.Description = Convert.ToString(reader[Product.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colColorID])) objProduct.ColorID = Convert.ToInt32(reader[Product.colColorID]);
                    if (!Convert.IsDBNull(reader[Product.colSizeID])) objProduct.SizeID = Convert.ToInt32(reader[Product.colSizeID]);
                    if (!Convert.IsDBNull(reader[Product.colSizeName])) objProduct.SizeName = Convert.ToString(reader[Product.colSizeName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colColorName])) objProduct.ColorName = Convert.ToString(reader[Product.colColorName]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colDescriptionChar])) objProduct.DescriptionChar = Convert.ToString(reader[Product.colDescriptionChar]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colIsActive])) objProduct.IsActive = Convert.ToBoolean(reader[Product.colIsActive]);
                    if (!Convert.IsDBNull(reader[Product.colIsService])) objProduct.IsService = Convert.ToBoolean(reader[Product.colIsService]);
                    if (!Convert.IsDBNull(reader[Product.colCreatedUser])) objProduct.CreatedUser = Convert.ToInt32(reader[Product.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Product.colCreatedDate])) objProduct.CreatedDate = Convert.ToDateTime(reader[Product.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Product.colUpdatedUser])) objProduct.UpdatedUser = Convert.ToInt32(reader[Product.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Product.colUpdatedDate])) objProduct.UpdatedDate = Convert.ToDateTime(reader[Product.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Product.colIsDeleted])) objProduct.IsDeleted = Convert.ToBoolean(reader[Product.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Product.colDeletedUser])) objProduct.DeletedUser = Convert.ToInt32(reader[Product.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Product.colDeletedDate])) objProduct.DeletedDate = Convert.ToDateTime(reader[Product.colDeletedDate]);

                    if (!Convert.IsDBNull(reader[Product.colCustomerID])) objProduct.CustomerID = Convert.ToInt32(reader[Product.colCustomerID]);
                    if (!Convert.IsDBNull(reader[Product.colCommission])) objProduct.Commision = Convert.ToDecimal(reader[Product.colCommission]);
                    if (!Convert.IsDBNull(reader[Product.colAttribute01])) objProduct.Attribute01 = Convert.ToBoolean(reader[Product.colAttribute01]);
                    if (!Convert.IsDBNull(reader[Product.colAttribute02])) objProduct.Attribute02 = Convert.ToInt32(reader[Product.colAttribute02]);
                    if (!Convert.IsDBNull(reader[Product.colAttribute03])) objProduct.Attribute03 = Convert.ToDecimal(reader[Product.colAttribute03]);
                    if (!Convert.IsDBNull(reader[Product.colAttribute04])) objProduct.Attribute04 = Convert.ToString(reader[Product.colAttribute04]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colAttributeName01])) objProduct.AttributeName01 = Convert.ToString(reader[Product.colAttributeName01]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colAttributeName02])) objProduct.AttributeName02 = Convert.ToString(reader[Product.colAttributeName02]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colAttributeName03])) objProduct.AttributeName03 = Convert.ToString(reader[Product.colAttributeName03]).Trim();
                    if (!Convert.IsDBNull(reader[Product.colAttributeName04])) objProduct.AttributeName04 = Convert.ToString(reader[Product.colAttributeName04]).Trim();

                }
                reader.Close();

                if (objProduct != null)
                {
                    List<ProductImage> _lstImage = null;
                    object[] objKeyword = new object[]
                        {
                            "@ISDELETED", 0,
                            "@ISACTIVE", 1,
                            "@PRODUCTID", objProduct.ProductID,
                            "@QUANTITYUNITID", -1,
                            "@KEYWORD", string.Empty
                        };
                    new DA_ProductImage().SearchDataToList(objIData, ref _lstImage, objKeyword);
                    objProduct.ProductImageList = _lstImage;

                    List<ProductUnit> _lstProductUnit = null;
                    object[] objKeyword2 = new object[]
                        {
                            "@ISDELETED", 0,
                            "@ISACTIVE", 1,
                            "@PRODUCTID", objProduct.ProductID,
                            "@QUANTITYUNITID", -1,
                            "@KEYWORD", string.Empty
                        };
                    new DA_ProductUnit().SearchDataToList(objIData, ref _lstProductUnit, objKeyword2);
                    objProduct.ProductUnitList = _lstProductUnit;
                }
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin sản phẩm", objEx.ToString());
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
		/// <param name="objProduct">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Product objProduct)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();

                int intProductID = -1;
                Insert(objIData, objProduct, ref intProductID);

                if (intProductID > 0)
                {
                    objProduct.ProductID = intProductID;

                    if (objProduct.ProductImageList != null && objProduct.ProductImageList.Count() > 0)
                    {
                        foreach (ProductImage objImage in objProduct.ProductImageList)
                        {
                            objImage.CreatedUser = objProduct.CreatedUser;
                            objImage.ProductID = intProductID;
                            new DA_ProductImage().Insert(objIData, objImage);
                        }
                    }

                    if (objProduct.ProductUnitList != null && objProduct.ProductUnitList.Count() > 0)
                    {
                        foreach (ProductUnit objProductUnit in objProduct.ProductUnitList)
                        {
                            objProductUnit.CreatedUser = objProduct.CreatedUser;
                            objProductUnit.ProductID = intProductID;
                            new DA_ProductUnit().Insert(objIData, objProductUnit);
                        }
                    }
                }
                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin sản phẩm", objEx.ToString());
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
        /// <param name="objProduct">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Product objProduct, ref int intProductID)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_ADD");
                objIData.AddParameter("@" + Product.colProductCode, objProduct.ProductCode);
                objIData.AddParameter("@" + Product.colProductCodeChar, objProduct.ProductCodeChar);
                objIData.AddParameter("@" + Product.colProductName, objProduct.ProductName);
                objIData.AddParameter("@" + Product.colProductNameChar, objProduct.ProductNameChar);
                objIData.AddParameter("@" + Product.colSubGroupID, objProduct.SubGroupID);
                objIData.AddParameter("@" + Product.colIsActive, objProduct.IsActive);
                objIData.AddParameter("@" + Product.colDescription, objProduct.Description);
                objIData.AddParameter("@" + Product.colVatTypeID, objProduct.VatTypeID);
                objIData.AddParameter("@" + Product.colQuantityUnitID, objProduct.QuantityUnitID);
                objIData.AddParameter("@" + Product.colInvoiceProductName, objProduct.InvoiceProductName);
                objIData.AddParameter("@" + Product.colMinQuantityInStock, objProduct.MinQuantityInStock);
                objIData.AddParameter("@" + Product.colIsScale, objProduct.IsScale);
                objIData.AddParameter("@" + Product.colIsInvoice, objProduct.IsInvoice);
                objIData.AddParameter("@" + Product.colIsService, objProduct.IsService);
                objIData.AddParameter("@" + Product.colColorID, objProduct.ColorID);
                objIData.AddParameter("@" + Product.colSizeID, objProduct.SizeID);
                objIData.AddParameter("@" + Product.colDescriptionChar, objProduct.DescriptionChar);
                objIData.AddParameter("@" + Product.colCreatedUser, objProduct.CreatedUser);

                objIData.AddParameter("@" + Product.colCustomerID, objProduct.CustomerID);
                objIData.AddParameter("@" + Product.colCommission, objProduct.Commision);
                objIData.AddParameter("@" + Product.colAttribute01, objProduct.Attribute01);
                objIData.AddParameter("@" + Product.colAttribute02, objProduct.Attribute02);
                objIData.AddParameter("@" + Product.colAttribute03, objProduct.Attribute03);
                objIData.AddParameter("@" + Product.colAttribute04, objProduct.Attribute04);
                objIData.AddParameter("@" + Product.colAttributeName01, objProduct.AttributeName01);
                objIData.AddParameter("@" + Product.colAttributeName02, objProduct.AttributeName02);
                objIData.AddParameter("@" + Product.colAttributeName03, objProduct.AttributeName03);
                objIData.AddParameter("@" + Product.colAttributeName04, objProduct.AttributeName04);
                intProductID = Convert.ToInt32(objIData.ExecStoreToString());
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
		/// <param name="objProduct">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Product objProduct, bool isUpdateAll = true)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();
                Update(objIData, objProduct);
                if (isUpdateAll)
                {
                    if (objProduct.ProductImageList != null && objProduct.ProductImageList.Count() > 0)
                    {
                        foreach (ProductImage objImage in objProduct.ProductImageList)
                        {
                            if (string.IsNullOrWhiteSpace(objImage.ImageID))
                            {
                                objImage.CreatedUser = objProduct.CreatedUser;
                                objImage.ProductID = objProduct.ProductID;
                                new DA_ProductImage().Insert(objIData, objImage);
                            }
                            else if (objImage.IsDeleted)
                            {
                                objImage.DeletedUser = objProduct.DeletedUser;
                                new DA_ProductImage().Delete(objIData, objImage);
                            }
                            else
                            {
                                objImage.UpdatedUser = objProduct.UpdatedUser;
                                new DA_ProductImage().Update(objIData, objImage);
                            }
                        }
                    }

                    if (objProduct.ProductUnitList != null && objProduct.ProductUnitList.Count() > 0)
                    {
                        foreach (ProductUnit objProductUnit in objProduct.ProductUnitList)
                        {
                            if (objProductUnit.ProductUnitID < 1)
                            {
                                objProductUnit.CreatedUser = objProduct.CreatedUser;
                                objProductUnit.ProductID = objProduct.ProductID;
                                new DA_ProductUnit().Insert(objIData, objProductUnit);
                            }
                            else if (objProductUnit.IsDeleted)
                            {
                                objProductUnit.DeletedUser = objProduct.DeletedUser;
                                new DA_ProductUnit().Delete(objIData, objProductUnit);
                            }
                            else
                            {
                                objProductUnit.UpdatedUser = objProduct.UpdatedUser;
                                new DA_ProductUnit().Update(objIData, objProductUnit);
                            }
                        }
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
        /// Cập nhật thông tin 
        /// </summary>
        /// <param name="objIData">Đối tượng Kết nối CSDL</param>
        /// <param name="objProduct">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Product objProduct)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_UPD");
                objIData.AddParameter("@" + Product.colProductID, objProduct.ProductID);
                objIData.AddParameter("@" + Product.colProductCode, objProduct.ProductCode);
                objIData.AddParameter("@" + Product.colProductCodeChar, objProduct.ProductCodeChar);
                objIData.AddParameter("@" + Product.colProductName, objProduct.ProductName);
                objIData.AddParameter("@" + Product.colProductNameChar, objProduct.ProductNameChar);
                objIData.AddParameter("@" + Product.colSubGroupID, objProduct.SubGroupID);
                objIData.AddParameter("@" + Product.colIsActive, objProduct.IsActive);
                objIData.AddParameter("@" + Product.colDescription, objProduct.Description);
                objIData.AddParameter("@" + Product.colVatTypeID, objProduct.VatTypeID);
                objIData.AddParameter("@" + Product.colQuantityUnitID, objProduct.QuantityUnitID);
                objIData.AddParameter("@" + Product.colInvoiceProductName, objProduct.InvoiceProductName);
                objIData.AddParameter("@" + Product.colMinQuantityInStock, objProduct.MinQuantityInStock);
                objIData.AddParameter("@" + Product.colIsScale, objProduct.IsScale);
                objIData.AddParameter("@" + Product.colIsInvoice, objProduct.IsInvoice);
                objIData.AddParameter("@" + Product.colIsService, objProduct.IsService);
                objIData.AddParameter("@" + Product.colColorID, objProduct.ColorID);
                objIData.AddParameter("@" + Product.colSizeID, objProduct.SizeID);
                objIData.AddParameter("@" + Product.colDescriptionChar, objProduct.DescriptionChar);
                objIData.AddParameter("@" + Product.colUpdatedUser, objProduct.UpdatedUser);

                objIData.AddParameter("@" + Product.colCustomerID, objProduct.CustomerID);
                objIData.AddParameter("@" + Product.colCommission, objProduct.Commision);
                objIData.AddParameter("@" + Product.colAttribute01, objProduct.Attribute01);
                objIData.AddParameter("@" + Product.colAttribute02, objProduct.Attribute02);
                objIData.AddParameter("@" + Product.colAttribute03, objProduct.Attribute03);
                objIData.AddParameter("@" + Product.colAttribute04, objProduct.Attribute04);
                objIData.AddParameter("@" + Product.colAttributeName01, objProduct.AttributeName01);
                objIData.AddParameter("@" + Product.colAttributeName02, objProduct.AttributeName02);
                objIData.AddParameter("@" + Product.colAttributeName03, objProduct.AttributeName03);
                objIData.AddParameter("@" + Product.colAttributeName04, objProduct.AttributeName04);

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
        /// <param name="objProduct">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Product objProduct)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objProduct);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin sản phẩm", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Product -> Delete", Globals.ModuleName);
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
        /// <param name="objProduct">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Product objProduct)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_DEL");
                objIData.AddParameter("@" + Product.colProductID, objProduct.ProductID);
                objIData.AddParameter("@" + Product.colDeletedUser, objProduct.DeletedUser);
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
        /// <param name="objProduct">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Remove(Product objProduct)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Remove(objIData, objProduct);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin sản phẩm", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Product -> Delete", Globals.ModuleName);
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
        /// <param name="objProduct">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Remove(IData objIData, Product objProduct)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_RMV");
                objIData.AddParameter("@" + Product.colProductID, objProduct.ProductID);
                objIData.AddParameter("@" + Product.colDeletedUser, objProduct.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_PRODUCT_SRH");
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
		public ResultMessage SearchByCode(ref DataTable dtbData, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_PRODUCT_CUSTOMSRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin hàng hóa", objEx.ToString());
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
		public ResultMessage GetNewCode(ref string strProductCode)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                GetNewCode(objIData, ref strProductCode);

            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi tạo mã sản phẩm", objEx.ToString());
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
        public void GetNewCode(IData objIData, ref string strProductCode)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_NEWCODE");
                strProductCode = Convert.ToString(objIData.ExecStoreToString());
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
		/// Thêm thông tin 
		/// </summary>
		/// <param name="objProduct">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage ImportProduct(int intCreatedUser, string jsonData)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();
                ImportProduct(objIData, intCreatedUser, jsonData);
                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi import sản phẩm", objEx.ToString());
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
        /// <param name="objProduct">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void ImportProduct(IData objIData, int intCreatedUser, string jsonData)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_IMPORT");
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

        /// <summary>
		/// Thêm thông tin 
		/// </summary>
		/// <param name="objProduct">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage UpdatePriceList(int intUpdatedUser, string jsonData)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.BeginTransaction();
                UpdatePriceList(objIData, intUpdatedUser, jsonData);
                objIData.CommitTransaction();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi import bảng giá sản phẩm", objEx.ToString());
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
        /// <param name="objProduct">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void UpdatePriceList(IData objIData, int intUpdatedUser, string jsonData)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_PRODUCT_UPD_PRICE");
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
    }
}
