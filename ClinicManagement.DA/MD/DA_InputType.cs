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
    public partial class DA_InputType
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objInputType">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref InputType objInputType, int intInputTypeID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_INPUTTYPE_SEL");
                objIData.AddParameter("@" + InputType.colInputTypeID, intInputTypeID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objInputType == null)
                        objInputType = new InputType();
                    if (!Convert.IsDBNull(reader[InputType.colInputTypeID])) objInputType.InputTypeID = Convert.ToInt32(reader[InputType.colInputTypeID]);
                    if (!Convert.IsDBNull(reader[InputType.colVoucherTypeID])) objInputType.VoucherTypeID = Convert.ToInt32(reader[InputType.colVoucherTypeID]);
                    if (!Convert.IsDBNull(reader[InputType.colInputTypeName])) objInputType.InputTypeName = Convert.ToString(reader[InputType.colInputTypeName]).Trim();
                    if (!Convert.IsDBNull(reader[InputType.colInputTypeNameChar])) objInputType.InputTypeNameChar = Convert.ToString(reader[InputType.colInputTypeNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[InputType.colIsReturn])) objInputType.IsReturn = Convert.ToBoolean(reader[InputType.colIsReturn]);
                    if (!Convert.IsDBNull(reader[InputType.colIsStoreChange])) objInputType.IsStoreChange = Convert.ToBoolean(reader[InputType.colIsStoreChange]);
                    if (!Convert.IsDBNull(reader[InputType.colIsInputNew])) objInputType.IsInputNew = Convert.ToBoolean(reader[InputType.colIsInputNew]);
                    if (!Convert.IsDBNull(reader[InputType.colIsPromotion])) objInputType.IsPromotion = Convert.ToBoolean(reader[InputType.colIsPromotion]);
                    if (!Convert.IsDBNull(reader[InputType.colIsAdjusted])) objInputType.IsAdjusted = Convert.ToBoolean(reader[InputType.colIsAdjusted]);
                    if (!Convert.IsDBNull(reader[InputType.colIsActive])) objInputType.IsActive = Convert.ToBoolean(reader[InputType.colIsActive]);
                    if (!Convert.IsDBNull(reader[InputType.colCreatedUser])) objInputType.CreatedUser = Convert.ToInt32(reader[InputType.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[InputType.colCreatedDate])) objInputType.CreatedDate = Convert.ToDateTime(reader[InputType.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[InputType.colUpdatedUser])) objInputType.UpdatedUser = Convert.ToInt32(reader[InputType.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[InputType.colUpdatedDate])) objInputType.UpdatedDate = Convert.ToDateTime(reader[InputType.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[InputType.colIsDeleted])) objInputType.IsDeleted = Convert.ToBoolean(reader[InputType.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[InputType.colDeletedUser])) objInputType.DeletedUser = Convert.ToInt32(reader[InputType.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[InputType.colDeletedDate])) objInputType.DeletedDate = Convert.ToDateTime(reader[InputType.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[InputType.colbolIsCostPrice])) objInputType.IsCostPrice = Convert.ToBoolean(reader[InputType.colbolIsCostPrice]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin hình thức nhập", objEx.ToString());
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
		/// <param name="objInputType">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(InputType objInputType)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objInputType);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin hình thức nhập", objEx.ToString());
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
        /// <param name="objInputType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, InputType objInputType)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_INPUTTYPE_ADD");
                objIData.AddParameter("@" + InputType.colInputTypeName, objInputType.InputTypeName);
                objIData.AddParameter("@" + InputType.colInputTypeNameChar, objInputType.InputTypeNameChar);
                objIData.AddParameter("@" + InputType.colIsReturn, objInputType.IsReturn);
                objIData.AddParameter("@" + InputType.colIsStoreChange, objInputType.IsStoreChange);
                objIData.AddParameter("@" + InputType.colIsInputNew, objInputType.IsInputNew);
                objIData.AddParameter("@" + InputType.colIsPromotion, objInputType.IsPromotion);
                objIData.AddParameter("@" + InputType.colIsAdjusted, objInputType.IsAdjusted);
                objIData.AddParameter("@" + InputType.colIsActive, objInputType.IsActive);
                objIData.AddParameter("@" + InputType.colCreatedUser, objInputType.CreatedUser);
                objIData.AddParameter("@" + InputType.colVoucherTypeID, objInputType.VoucherTypeID);
                objIData.AddParameter("@" + InputType.colbolIsCostPrice, objInputType.IsCostPrice);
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
		/// <param name="objInputType">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(InputType objInputType)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();

                Update(objIData, objInputType);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin hình thức nhập", objEx.ToString());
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
        /// <param name="objInputType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, InputType objInputType)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_INPUTTYPE_UPD");
                objIData.AddParameter("@" + InputType.colInputTypeID, objInputType.InputTypeID);
                objIData.AddParameter("@" + InputType.colInputTypeName, objInputType.InputTypeName);
                objIData.AddParameter("@" + InputType.colInputTypeNameChar, objInputType.InputTypeNameChar);
                objIData.AddParameter("@" + InputType.colIsReturn, objInputType.IsReturn);
                objIData.AddParameter("@" + InputType.colIsStoreChange, objInputType.IsStoreChange);
                objIData.AddParameter("@" + InputType.colIsInputNew, objInputType.IsInputNew);
                objIData.AddParameter("@" + InputType.colIsPromotion, objInputType.IsPromotion);
                objIData.AddParameter("@" + InputType.colIsAdjusted, objInputType.IsAdjusted);
                objIData.AddParameter("@" + InputType.colIsActive, objInputType.IsActive);
                objIData.AddParameter("@" + InputType.colUpdatedUser, objInputType.UpdatedUser);
                objIData.AddParameter("@" + InputType.colVoucherTypeID, objInputType.VoucherTypeID);
                objIData.AddParameter("@" + InputType.colbolIsCostPrice, objInputType.IsCostPrice);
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
        /// <param name="objInputType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(InputType objInputType)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objInputType);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin hình thức nhập", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_InputType -> Delete", Globals.ModuleName);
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
        /// <param name="objInputType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, InputType objInputType)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_INPUTTYPE_DEL");
                objIData.AddParameter("@" + InputType.colInputTypeID, objInputType.InputTypeID);
                objIData.AddParameter("@" + InputType.colDeletedUser, objInputType.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_INPUTTYPE_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin hình thức nhập", objEx.ToString());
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
