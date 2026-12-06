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
    public partial class DA_Size
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objSize">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Size objSize, int intSizeID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_SIZE_SEL");
                objIData.AddParameter("@" + Size.colSizeID, intSizeID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objSize == null)
                        objSize = new Size();
                    if (!Convert.IsDBNull(reader[Size.colSizeID])) objSize.SizeID = Convert.ToInt32(reader[Size.colSizeID]);
                    if (!Convert.IsDBNull(reader[Size.colSizeName])) objSize.SizeName = Convert.ToString(reader[Size.colSizeName]).Trim();
                    if (!Convert.IsDBNull(reader[Size.colSizeNameChar])) objSize.SizeNameChar = Convert.ToString(reader[Size.colSizeNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Size.colDescription])) objSize.Description = Convert.ToString(reader[Size.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Size.colIsActive])) objSize.IsActive = Convert.ToBoolean(reader[Size.colIsActive]);
                    if (!Convert.IsDBNull(reader[Size.colCreatedUser])) objSize.CreatedUser = Convert.ToInt32(reader[Size.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Size.colCreatedDate])) objSize.CreatedDate = Convert.ToDateTime(reader[Size.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Size.colUpdatedUser])) objSize.UpdatedUser = Convert.ToInt32(reader[Size.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Size.colUpdatedDate])) objSize.UpdatedDate = Convert.ToDateTime(reader[Size.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Size.colIsDeleted])) objSize.IsDeleted = Convert.ToBoolean(reader[Size.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Size.colDeletedUser])) objSize.DeletedUser = Convert.ToInt32(reader[Size.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Size.colDeletedDate])) objSize.DeletedDate = Convert.ToDateTime(reader[Size.colDeletedDate]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin size", objEx.ToString());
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
		/// <param name="objSize">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Size objSize)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objSize);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin size", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Size -> Insert", Globals.ModuleName);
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
        /// <param name="objSize">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Size objSize)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_SIZE_ADD");
                objIData.AddParameter("@" + Size.colSizeName, objSize.SizeName);
                objIData.AddParameter("@" + Size.colSizeNameChar, objSize.SizeNameChar);
                objIData.AddParameter("@" + Size.colDescription, objSize.Description);
                objIData.AddParameter("@" + Size.colIsActive, objSize.IsActive);
                objIData.AddParameter("@" + Size.colCreatedUser, objSize.CreatedUser);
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
		/// <param name="objSize">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Size objSize)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objSize);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin size", objEx.ToString());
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
        /// <param name="objSize">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Size objSize)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_SIZE_UPD");
                objIData.AddParameter("@" + Size.colSizeID, objSize.SizeID);
                objIData.AddParameter("@" + Size.colSizeName, objSize.SizeName);
                objIData.AddParameter("@" + Size.colSizeNameChar, objSize.SizeNameChar);
                objIData.AddParameter("@" + Size.colDescription, objSize.Description);
                objIData.AddParameter("@" + Size.colIsActive, objSize.IsActive);
                objIData.AddParameter("@" + Size.colUpdatedUser, objSize.UpdatedUser);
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
        /// <param name="objSize">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Size objSize)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objSize);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin size", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Size -> Delete", Globals.ModuleName);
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
        /// <param name="objSize">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Size objSize)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_SIZE_DEL");
                objIData.AddParameter("@" + Size.colSizeID, objSize.SizeID);
                objIData.AddParameter("@" + Size.colDeletedUser, objSize.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_SIZE_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin size", objEx.ToString());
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
