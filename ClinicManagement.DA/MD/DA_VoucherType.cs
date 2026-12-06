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
    public partial class DA_VoucherType
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objVoucherType">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref VoucherType objVoucherType, int intVoucherTypeID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_VOUCHERTYPE_SEL");
                objIData.AddParameter("@" + VoucherType.colVoucherTypeID, intVoucherTypeID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objVoucherType == null)
                        objVoucherType = new VoucherType();
                    if (!Convert.IsDBNull(reader[VoucherType.colVoucherTypeID])) objVoucherType.VoucherTypeID = Convert.ToInt32(reader[VoucherType.colVoucherTypeID]);
                    if (!Convert.IsDBNull(reader[VoucherType.colVoucherTypeName])) objVoucherType.VoucherTypeName = Convert.ToString(reader[VoucherType.colVoucherTypeName]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherType.colVoucherTypeNameChar])) objVoucherType.VoucherTypeNameChar = Convert.ToString(reader[VoucherType.colVoucherTypeNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherType.colDescription])) objVoucherType.Description = Convert.ToString(reader[VoucherType.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherType.colIsSpend])) objVoucherType.IsSpend = Convert.ToInt32(reader[VoucherType.colIsSpend]);
                    if (!Convert.IsDBNull(reader[VoucherType.colIsActive])) objVoucherType.IsActive = Convert.ToBoolean(reader[VoucherType.colIsActive]);
                    if (!Convert.IsDBNull(reader[VoucherType.colIsRevenue])) objVoucherType.IsRevenue = Convert.ToBoolean(reader[VoucherType.colIsRevenue]);
                    if (!Convert.IsDBNull(reader[VoucherType.colCreatedUser])) objVoucherType.CreatedUser = Convert.ToInt32(reader[VoucherType.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[VoucherType.colCreatedDate])) objVoucherType.CreatedDate = Convert.ToDateTime(reader[VoucherType.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[VoucherType.colUpdatedUser])) objVoucherType.UpdatedUser = Convert.ToInt32(reader[VoucherType.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[VoucherType.colUpdatedDate])) objVoucherType.UpdatedDate = Convert.ToDateTime(reader[VoucherType.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[VoucherType.colIsDeleted])) objVoucherType.IsDeleted = Convert.ToBoolean(reader[VoucherType.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[VoucherType.colDeletedUser])) objVoucherType.DeletedUser = Convert.ToInt32(reader[VoucherType.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[VoucherType.colDeletedDate])) objVoucherType.DeletedDate = Convert.ToDateTime(reader[VoucherType.colDeletedDate]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin loại phiếu", objEx.ToString());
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
		/// <param name="objVoucherType">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(VoucherType objVoucherType)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objVoucherType);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin loại phiếu", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_VoucherType -> Insert", Globals.ModuleName);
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
        /// <param name="objVoucherType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, VoucherType objVoucherType)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_VOUCHERTYPE_ADD");
                objIData.AddParameter("@" + VoucherType.colVoucherTypeName, objVoucherType.VoucherTypeName);
                objIData.AddParameter("@" + VoucherType.colVoucherTypeNameChar, objVoucherType.VoucherTypeNameChar);
                objIData.AddParameter("@" + VoucherType.colDescription, objVoucherType.Description);
                objIData.AddParameter("@" + VoucherType.colIsSpend, objVoucherType.IsSpend);
                objIData.AddParameter("@" + VoucherType.colIsActive, objVoucherType.IsActive);
                objIData.AddParameter("@" + VoucherType.colIsRevenue, objVoucherType.IsRevenue);
                objIData.AddParameter("@" + VoucherType.colCreatedUser, objVoucherType.CreatedUser);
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
		/// <param name="objVoucherType">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(VoucherType objVoucherType)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objVoucherType);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin loại phiếu", objEx.ToString());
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
        /// <param name="objVoucherType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, VoucherType objVoucherType)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_VOUCHERTYPE_UPD");
                objIData.AddParameter("@" + VoucherType.colVoucherTypeID, objVoucherType.VoucherTypeID);
                objIData.AddParameter("@" + VoucherType.colVoucherTypeName, objVoucherType.VoucherTypeName);
                objIData.AddParameter("@" + VoucherType.colVoucherTypeNameChar, objVoucherType.VoucherTypeNameChar);
                objIData.AddParameter("@" + VoucherType.colDescription, objVoucherType.Description);
                objIData.AddParameter("@" + VoucherType.colIsSpend, objVoucherType.IsSpend);
                objIData.AddParameter("@" + VoucherType.colIsActive, objVoucherType.IsActive);
                objIData.AddParameter("@" + VoucherType.colIsRevenue, objVoucherType.IsRevenue);
                objIData.AddParameter("@" + VoucherType.colUpdatedUser, objVoucherType.UpdatedUser);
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
        /// <param name="objVoucherType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(VoucherType objVoucherType)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objVoucherType);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin loại phiếu", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_VoucherType -> Delete", Globals.ModuleName);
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
        /// <param name="objVoucherType">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, VoucherType objVoucherType)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_VOUCHERTYPE_DEL");
                objIData.AddParameter("@" + VoucherType.colVoucherTypeID, objVoucherType.VoucherTypeID);
                objIData.AddParameter("@" + VoucherType.colDeletedUser, objVoucherType.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_VOUCHERTYPE_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin loại phiếu", objEx.ToString());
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
