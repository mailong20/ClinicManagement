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
    public partial class DA_Color
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objColor">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Color objColor, int intColorID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_COLOR_SEL");
                objIData.AddParameter("@" + Color.colColorID, intColorID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objColor == null)
                        objColor = new Color();
                    if (!Convert.IsDBNull(reader[Color.colColorID])) objColor.ColorID = Convert.ToInt32(reader[Color.colColorID]);
                    if (!Convert.IsDBNull(reader[Color.colColorName])) objColor.ColorName = Convert.ToString(reader[Color.colColorName]).Trim();
                    if (!Convert.IsDBNull(reader[Color.colColorNameChar])) objColor.ColorNameChar = Convert.ToString(reader[Color.colColorNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Color.colDescription])) objColor.Description = Convert.ToString(reader[Color.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Color.colIsActive])) objColor.IsActive = Convert.ToBoolean(reader[Color.colIsActive]);
                    if (!Convert.IsDBNull(reader[Color.colCreatedUser])) objColor.CreatedUser = Convert.ToInt32(reader[Color.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Color.colCreatedDate])) objColor.CreatedDate = Convert.ToDateTime(reader[Color.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Color.colUpdatedUser])) objColor.UpdatedUser = Convert.ToInt32(reader[Color.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Color.colUpdatedDate])) objColor.UpdatedDate = Convert.ToDateTime(reader[Color.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Color.colIsDeleted])) objColor.IsDeleted = Convert.ToBoolean(reader[Color.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Color.colDeletedUser])) objColor.DeletedUser = Convert.ToInt32(reader[Color.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Color.colDeletedDate])) objColor.DeletedDate = Convert.ToDateTime(reader[Color.colDeletedDate]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin màu sắc", objEx.ToString());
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
		/// <param name="objColor">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Color objColor)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objColor);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin màu sắc", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Color -> Insert", Globals.ModuleName);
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
        /// <param name="objColor">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Color objColor)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_COLOR_ADD");
                objIData.AddParameter("@" + Color.colColorName, objColor.ColorName);
                objIData.AddParameter("@" + Color.colColorNameChar, objColor.ColorNameChar);
                objIData.AddParameter("@" + Color.colDescription, objColor.Description);
                objIData.AddParameter("@" + Color.colIsActive, objColor.IsActive);
                objIData.AddParameter("@" + Color.colCreatedUser, objColor.CreatedUser);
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
		/// <param name="objColor">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Color objColor)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objColor);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin màu sắc", objEx.ToString());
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
        /// <param name="objColor">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Color objColor)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_COLOR_UPD");
                objIData.AddParameter("@" + Color.colColorID, objColor.ColorID);
                objIData.AddParameter("@" + Color.colColorName, objColor.ColorName);
                objIData.AddParameter("@" + Color.colColorNameChar, objColor.ColorNameChar);
                objIData.AddParameter("@" + Color.colDescription, objColor.Description);
                objIData.AddParameter("@" + Color.colIsActive, objColor.IsActive);
                objIData.AddParameter("@" + Color.colUpdatedUser, objColor.UpdatedUser);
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
        /// <param name="objColor">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Color objColor)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objColor);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin màu sắc", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Color -> Delete", Globals.ModuleName);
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
        /// <param name="objColor">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Color objColor)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_COLOR_DEL");
                objIData.AddParameter("@" + Color.colColorID, objColor.ColorID);
                objIData.AddParameter("@" + Color.colDeletedUser, objColor.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_COLOR_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin màu sắc", objEx.ToString());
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
