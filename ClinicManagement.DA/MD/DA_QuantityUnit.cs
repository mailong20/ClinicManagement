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
    public partial class DA_QuantityUnit
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objQuantityUnit">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref QuantityUnit objQuantityUnit, int intQuantityUnitID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_QUANTITYUNIT_SEL");
                objIData.AddParameter("@" + QuantityUnit.colQuantityUnitID, intQuantityUnitID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objQuantityUnit == null)
                        objQuantityUnit = new QuantityUnit();
                    if (!Convert.IsDBNull(reader[QuantityUnit.colQuantityUnitID])) objQuantityUnit.QuantityUnitID = Convert.ToInt32(reader[QuantityUnit.colQuantityUnitID]);
                    if (!Convert.IsDBNull(reader[QuantityUnit.colQuantityUnitName])) objQuantityUnit.QuantityUnitName = Convert.ToString(reader[QuantityUnit.colQuantityUnitName]).Trim();
                    if (!Convert.IsDBNull(reader[QuantityUnit.colQuantityUnitNameChar])) objQuantityUnit.QuantityUnitNameChar = Convert.ToString(reader[QuantityUnit.colQuantityUnitNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[QuantityUnit.colCreatedUser])) objQuantityUnit.CreatedUser = Convert.ToInt32(reader[QuantityUnit.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[QuantityUnit.colCreatedDate])) objQuantityUnit.CreatedDate = Convert.ToDateTime(reader[QuantityUnit.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[QuantityUnit.colUpdatedUser])) objQuantityUnit.UpdatedUser = Convert.ToInt32(reader[QuantityUnit.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[QuantityUnit.colUpdatedDate])) objQuantityUnit.UpdatedDate = Convert.ToDateTime(reader[QuantityUnit.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[QuantityUnit.colIsDeleted])) objQuantityUnit.IsDeleted = Convert.ToBoolean(reader[QuantityUnit.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[QuantityUnit.colDeletedUser])) objQuantityUnit.DeletedUser = Convert.ToInt32(reader[QuantityUnit.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[QuantityUnit.colDeletedDate])) objQuantityUnit.DeletedDate = Convert.ToDateTime(reader[QuantityUnit.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[QuantityUnit.colIsActive])) objQuantityUnit.IsActive = Convert.ToBoolean(reader[QuantityUnit.colIsActive]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin đơn vị tính", objEx.ToString());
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
		/// <param name="objQuantityUnit">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(QuantityUnit objQuantityUnit)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objQuantityUnit);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin đơn vị tính", objEx.ToString());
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
        /// <param name="objQuantityUnit">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, QuantityUnit objQuantityUnit)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_QUANTITYUNIT_ADD");
                objIData.AddParameter("@" + QuantityUnit.colQuantityUnitName, objQuantityUnit.QuantityUnitName);
                objIData.AddParameter("@" + QuantityUnit.colQuantityUnitNameChar, objQuantityUnit.QuantityUnitNameChar);
                objIData.AddParameter("@" + QuantityUnit.colCreatedUser, objQuantityUnit.CreatedUser);
                objIData.AddParameter("@" + QuantityUnit.colIsActive, objQuantityUnit.IsActive);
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
		/// <param name="objQuantityUnit">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(QuantityUnit objQuantityUnit)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objQuantityUnit);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin đơn vị tính", objEx.ToString());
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
        /// <param name="objQuantityUnit">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, QuantityUnit objQuantityUnit)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_QUANTITYUNIT_UPD");
                objIData.AddParameter("@" + QuantityUnit.colQuantityUnitID, objQuantityUnit.QuantityUnitID);
                objIData.AddParameter("@" + QuantityUnit.colQuantityUnitName, objQuantityUnit.QuantityUnitName);
                objIData.AddParameter("@" + QuantityUnit.colQuantityUnitNameChar, objQuantityUnit.QuantityUnitNameChar);
                objIData.AddParameter("@" + QuantityUnit.colUpdatedUser, objQuantityUnit.UpdatedUser);
                objIData.AddParameter("@" + QuantityUnit.colIsActive, objQuantityUnit.IsActive);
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
        /// <param name="objQuantityUnit">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(QuantityUnit objQuantityUnit)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objQuantityUnit);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin đơn vị tính", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_QuantityUnit -> Delete", Globals.ModuleName);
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
        /// <param name="objQuantityUnit">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, QuantityUnit objQuantityUnit)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_QUANTITYUNIT_DEL");
                objIData.AddParameter("@" + QuantityUnit.colQuantityUnitID, objQuantityUnit.QuantityUnitID);
                objIData.AddParameter("@" + QuantityUnit.colDeletedUser, objQuantityUnit.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_QUANTITYUNIT_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin đơn vị tính", objEx.ToString());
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
