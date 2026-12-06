
using ClinicManagement.BO.CL;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Data;

namespace ClinicManagement.DA.CL
{
    public partial class DA_Appointments
    {
        /// <summary>
        /// Nạp thông tin lịch hẹn
        /// </summary>
        /// <param name="objAppointments">Đối tượng trả về</param>
        /// <param name="strAppointmentID">Mã lịch hẹn</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage LoadInfo(ref Appointments objAppointments, string strAppointmentID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("CL_APPOINTMENTS_SEL");
                objIData.AddParameter("@" + Appointments.colAppointmentID, strAppointmentID);

                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objAppointments == null)
                        objAppointments = new Appointments();

                    if (!Convert.IsDBNull(reader[Appointments.colAppointmentID])) objAppointments.AppointmentID = Convert.ToString(reader[Appointments.colAppointmentID]).Trim();
                    if (!Convert.IsDBNull(reader[Appointments.colStoreID])) objAppointments.StoreID = Convert.ToInt32(reader[Appointments.colStoreID]);
                    if (!Convert.IsDBNull(reader[Appointments.colSerialNo])) objAppointments.SerialNo = Convert.ToInt32(reader[Appointments.colSerialNo]);
                    if (!Convert.IsDBNull(reader[Appointments.colCustomerID])) objAppointments.CustomerID = Convert.ToInt32(reader[Appointments.colCustomerID]);
                    if (!Convert.IsDBNull(reader[Appointments.colAppointmentDate])) objAppointments.AppointmentDate = Convert.ToDateTime(reader[Appointments.colAppointmentDate]);
                    if (!Convert.IsDBNull(reader[Appointments.colStartTime])) objAppointments.StartTime = (TimeSpan)reader[Appointments.colStartTime];
                    if (!Convert.IsDBNull(reader[Appointments.colEndTime])) objAppointments.EndTime = (TimeSpan?)reader[Appointments.colEndTime];
                    if (!Convert.IsDBNull(reader[Appointments.colDoctorID])) objAppointments.DoctorID = Convert.ToInt32(reader[Appointments.colDoctorID]);
                    if (!Convert.IsDBNull(reader[Appointments.colDepartmentID])) objAppointments.DepartmentID = Convert.ToInt32(reader[Appointments.colDepartmentID]);
                    if (!Convert.IsDBNull(reader[Appointments.colServiceID])) objAppointments.ServiceID = Convert.ToInt32(reader[Appointments.colServiceID]);
                    if (!Convert.IsDBNull(reader[Appointments.colReason])) objAppointments.Reason = Convert.ToString(reader[Appointments.colReason]).Trim();
                    if (!Convert.IsDBNull(reader[Appointments.colNote])) objAppointments.Note = Convert.ToString(reader[Appointments.colNote]).Trim();
                    if (!Convert.IsDBNull(reader[Appointments.colStatus])) objAppointments.Status = Convert.ToByte(reader[Appointments.colStatus]);
                    if (!Convert.IsDBNull(reader[Appointments.colSource])) objAppointments.Source = Convert.ToByte(reader[Appointments.colSource]);
                    if (!Convert.IsDBNull(reader[Appointments.colConfirmedDate])) objAppointments.ConfirmedDate = Convert.ToDateTime(reader[Appointments.colConfirmedDate]);
                    if (!Convert.IsDBNull(reader[Appointments.colCancelledDate])) objAppointments.CancelledDate = Convert.ToDateTime(reader[Appointments.colCancelledDate]);
                    if (!Convert.IsDBNull(reader[Appointments.colCancelReason])) objAppointments.CancelReason = Convert.ToString(reader[Appointments.colCancelReason]).Trim();
                    if (!Convert.IsDBNull(reader[Appointments.colCreatedUser])) objAppointments.CreatedUser = Convert.ToInt32(reader[Appointments.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Appointments.colCreatedDate])) objAppointments.CreatedDate = Convert.ToDateTime(reader[Appointments.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Appointments.colUpdatedUser])) objAppointments.UpdatedUser = Convert.ToInt32(reader[Appointments.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Appointments.colUpdatedDate])) objAppointments.UpdatedDate = Convert.ToDateTime(reader[Appointments.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Appointments.colIsDeleted])) objAppointments.IsDeleted = Convert.ToBoolean(reader[Appointments.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Appointments.colDeletedUser])) objAppointments.DeletedUser = Convert.ToInt32(reader[Appointments.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Appointments.colDeletedDate])) objAppointments.DeletedDate = Convert.ToDateTime(reader[Appointments.colDeletedDate]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin lịch hẹn", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        /// <summary>
        /// Thêm thông tin lịch hẹn
        /// </summary>
        /// <param name="objAppointments">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Insert(Appointments objAppointments)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objAppointments);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin lịch hẹn", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        /// <summary>
        /// Thêm thông tin lịch hẹn
        /// </summary>
        /// <param name="objIData">Đối tượng kết nối CSDL</param>
        /// <param name="objAppointments">Đối tượng truyền vào</param>
        /// <returns></returns>
        public void Insert(IData objIData, Appointments objAppointments)
        {
            try
            {
                objIData.CreateNewStoredProcedure("CL_APPOINTMENTS_ADD");
                objIData.AddParameter("@" + Appointments.colStoreID, objAppointments.StoreID);
                objIData.AddParameter("@" + Appointments.colCustomerID, objAppointments.CustomerID);
                objIData.AddParameter("@" + Appointments.colAppointmentDate, objAppointments.AppointmentDate);
                objIData.AddParameter("@" + Appointments.colStartTime, objAppointments.StartTime);
                objIData.AddParameter("@" + Appointments.colEndTime, objAppointments.EndTime);
                objIData.AddParameter("@" + Appointments.colDoctorID, objAppointments.DoctorID);
                objIData.AddParameter("@" + Appointments.colDepartmentID, objAppointments.DepartmentID);
                objIData.AddParameter("@" + Appointments.colServiceID, objAppointments.ServiceID);
                objIData.AddParameter("@" + Appointments.colReason, objAppointments.Reason);
                objIData.AddParameter("@" + Appointments.colNote, objAppointments.Note);
                objIData.AddParameter("@" + Appointments.colStatus, objAppointments.Status);
                objIData.AddParameter("@" + Appointments.colSource, objAppointments.Source);
                objIData.AddParameter("@" + Appointments.colCreatedUser, objAppointments.CreatedUser);

                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
        /// Cập nhật thông tin lịch hẹn
        /// </summary>
        /// <param name="objAppointments">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Update(Appointments objAppointments)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objAppointments);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin lịch hẹn", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        /// <summary>
        /// Cập nhật thông tin lịch hẹn
        /// </summary>
        /// <param name="objIData">Đối tượng kết nối CSDL</param>
        /// <param name="objAppointments">Đối tượng truyền vào</param>
        /// <returns></returns>
        public void Update(IData objIData, Appointments objAppointments)
        {
            try
            {
                objIData.CreateNewStoredProcedure("CL_APPOINTMENTS_UPD");
                objIData.AddParameter("@" + Appointments.colAppointmentID, objAppointments.AppointmentID);
                objIData.AddParameter("@" + Appointments.colStoreID, objAppointments.StoreID);
                objIData.AddParameter("@" + Appointments.colCustomerID, objAppointments.CustomerID);
                objIData.AddParameter("@" + Appointments.colAppointmentDate, objAppointments.AppointmentDate);
                objIData.AddParameter("@" + Appointments.colStartTime, objAppointments.StartTime);
                objIData.AddParameter("@" + Appointments.colEndTime, objAppointments.EndTime);
                objIData.AddParameter("@" + Appointments.colDoctorID, objAppointments.DoctorID);
                objIData.AddParameter("@" + Appointments.colDepartmentID, objAppointments.DepartmentID);
                objIData.AddParameter("@" + Appointments.colServiceID, objAppointments.ServiceID);
                objIData.AddParameter("@" + Appointments.colReason, objAppointments.Reason);
                objIData.AddParameter("@" + Appointments.colNote, objAppointments.Note);
                objIData.AddParameter("@" + Appointments.colStatus, objAppointments.Status);
                objIData.AddParameter("@" + Appointments.colSource, objAppointments.Source);
                objIData.AddParameter("@" + Appointments.colConfirmedDate, objAppointments.ConfirmedDate);
                objIData.AddParameter("@" + Appointments.colCancelledDate, objAppointments.CancelledDate);
                objIData.AddParameter("@" + Appointments.colCancelReason, objAppointments.CancelReason);
                objIData.AddParameter("@" + Appointments.colUpdatedUser, objAppointments.UpdatedUser);

                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
        /// Xóa thông tin lịch hẹn
        /// </summary>
        /// <param name="objAppointments">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Appointments objAppointments)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objAppointments);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin lịch hẹn", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        /// <summary>
        /// Xóa thông tin lịch hẹn
        /// </summary>
        /// <param name="objIData">Đối tượng kết nối CSDL</param>
        /// <param name="objAppointments">Đối tượng truyền vào</param>
        /// <returns></returns>
        public void Delete(IData objIData, Appointments objAppointments)
        {
            try
            {
                objIData.CreateNewStoredProcedure("CL_APPOINTMENTS_DEL");
                objIData.AddParameter("@" + Appointments.colAppointmentID, objAppointments.AppointmentID);
                objIData.AddParameter("@" + Appointments.colDeletedUser, objAppointments.DeletedUser);

                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        /// <summary>
        /// Tìm kiếm thông tin lịch hẹn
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
                objIData.CreateNewStoredProcedure("CL_APPOINTMENTS_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin lịch hẹn", objEx.ToString());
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
