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
    public partial class DA_OutputType
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objOutputType">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref OutputType objOutputType, int intOutputTypeID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_OUTPUTTYPE_SEL");
                objIData.AddParameter("@" + OutputType.colOutputTypeID, intOutputTypeID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objOutputType == null)
                        objOutputType = new OutputType();
                    if (!Convert.IsDBNull(reader[OutputType.colOutputTypeID])) objOutputType.OutputTypeID = Convert.ToInt32(reader[OutputType.colOutputTypeID]);
                    if (!Convert.IsDBNull(reader[OutputType.colVoucherTypeID])) objOutputType.VoucherTypeID = Convert.ToInt32(reader[OutputType.colVoucherTypeID]);
                    if (!Convert.IsDBNull(reader[OutputType.colOutputTypeName])) objOutputType.OutputTypeName = Convert.ToString(reader[OutputType.colOutputTypeName]).Trim();
                    if (!Convert.IsDBNull(reader[OutputType.colOutputTypeNameChar])) objOutputType.OutputTypeNameChar = Convert.ToString(reader[OutputType.colOutputTypeNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[OutputType.colIsSale])) objOutputType.IsSale = Convert.ToBoolean(reader[OutputType.colIsSale]);
                    if (!Convert.IsDBNull(reader[OutputType.colIsPromotion])) objOutputType.IsPromotion = Convert.ToBoolean(reader[OutputType.colIsPromotion]);
                    if (!Convert.IsDBNull(reader[OutputType.colIsReturn])) objOutputType.IsReturn = Convert.ToBoolean(reader[OutputType.colIsReturn]);
                    if (!Convert.IsDBNull(reader[OutputType.colIsActive])) objOutputType.IsActive = Convert.ToBoolean(reader[OutputType.colIsActive]);
                    if (!Convert.IsDBNull(reader[OutputType.colbolIsRevenue])) objOutputType.IsRevenue = Convert.ToBoolean(reader[OutputType.colbolIsRevenue]);
                    if (!Convert.IsDBNull(reader[OutputType.colCreatedUser])) objOutputType.CreatedUser = Convert.ToInt32(reader[OutputType.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[OutputType.colCreatedDate])) objOutputType.CreatedDate = Convert.ToDateTime(reader[OutputType.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[OutputType.colUpdatedUser])) objOutputType.UpdatedUser = Convert.ToInt32(reader[OutputType.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[OutputType.colUpdatedDate])) objOutputType.UpdatedDate = Convert.ToDateTime(reader[OutputType.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[OutputType.colIsDeleted])) objOutputType.IsDeleted = Convert.ToBoolean(reader[OutputType.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[OutputType.colDeletedUser])) objOutputType.DeletedUser = Convert.ToInt32(reader[OutputType.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[OutputType.colDeletedDate])) objOutputType.DeletedDate = Convert.ToDateTime(reader[OutputType.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[OutputType.colIsStoreChange])) objOutputType.IsStoreChange = Convert.ToBoolean(reader[OutputType.colIsStoreChange]);
                    if (!Convert.IsDBNull(reader[OutputType.colIsAdjusted])) objOutputType.IsAdjusted = Convert.ToBoolean(reader[OutputType.colIsAdjusted]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin hình thức xuất", objEx.ToString());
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
		/// <param name="objOutputType">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(OutputType objOutputType)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objOutputType);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin hình thức xuất", objEx.ToString());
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
        /// <param name="objOutputType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, OutputType objOutputType)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_OUTPUTTYPE_ADD");
                objIData.AddParameter("@" + OutputType.colOutputTypeName, objOutputType.OutputTypeName);
                objIData.AddParameter("@" + OutputType.colOutputTypeNameChar, objOutputType.OutputTypeNameChar);
                objIData.AddParameter("@" + OutputType.colIsSale, objOutputType.IsSale);
                objIData.AddParameter("@" + OutputType.colIsPromotion, objOutputType.IsPromotion);
                objIData.AddParameter("@" + OutputType.colIsReturn, objOutputType.IsReturn);
                objIData.AddParameter("@" + OutputType.colIsActive, objOutputType.IsActive);
                objIData.AddParameter("@" + OutputType.colCreatedUser, objOutputType.CreatedUser);
                objIData.AddParameter("@" + OutputType.colIsStoreChange, objOutputType.IsStoreChange);
                objIData.AddParameter("@" + OutputType.colIsAdjusted, objOutputType.IsAdjusted);
                objIData.AddParameter("@" + OutputType.colVoucherTypeID, objOutputType.VoucherTypeID);
                objIData.AddParameter("@" + OutputType.colbolIsRevenue, objOutputType.IsRevenue);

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
		/// <param name="objOutputType">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(OutputType objOutputType)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, objOutputType);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin hình thức xuất", objEx.ToString());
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
        /// <param name="objOutputType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, OutputType objOutputType)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_OUTPUTTYPE_UPD");
                objIData.AddParameter("@" + OutputType.colOutputTypeID, objOutputType.OutputTypeID);
                objIData.AddParameter("@" + OutputType.colOutputTypeName, objOutputType.OutputTypeName);
                objIData.AddParameter("@" + OutputType.colOutputTypeNameChar, objOutputType.OutputTypeNameChar);
                objIData.AddParameter("@" + OutputType.colIsSale, objOutputType.IsSale);
                objIData.AddParameter("@" + OutputType.colIsPromotion, objOutputType.IsPromotion);
                objIData.AddParameter("@" + OutputType.colIsAdjusted, objOutputType.IsAdjusted);
                objIData.AddParameter("@" + OutputType.colVoucherTypeID, objOutputType.VoucherTypeID);
                objIData.AddParameter("@" + OutputType.colIsStoreChange, objOutputType.IsStoreChange);
                objIData.AddParameter("@" + OutputType.colIsReturn, objOutputType.IsReturn);
                objIData.AddParameter("@" + OutputType.colIsActive, objOutputType.IsActive);
                objIData.AddParameter("@" + OutputType.colUpdatedUser, objOutputType.UpdatedUser);
                objIData.AddParameter("@" + OutputType.colbolIsRevenue, objOutputType.IsRevenue);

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
        /// <param name="objOutputType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(OutputType objOutputType)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objOutputType);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin hình thức xuất", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_OutputType -> Delete", Globals.ModuleName);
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
        /// <param name="objOutputType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, OutputType objOutputType)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_OUTPUTTYPE_DEL");
                objIData.AddParameter("@" + OutputType.colOutputTypeID, objOutputType.OutputTypeID);
                objIData.AddParameter("@" + OutputType.colDeletedUser, objOutputType.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_OUTPUTTYPE_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin hình thức xuất", objEx.ToString());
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

