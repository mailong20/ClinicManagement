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
    public partial class DA_Report
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objReport">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref Report objReport, int intReportID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("MD_REPORT_SEL");
                objIData.AddParameter("@" + Report.colReportID, intReportID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objReport == null)
                        objReport = new Report();
                    if (!Convert.IsDBNull(reader[Report.colReportID])) objReport.ReportID = Convert.ToInt32(reader[Report.colReportID]);
                    if (!Convert.IsDBNull(reader[Report.colReportName])) objReport.ReportName = Convert.ToString(reader[Report.colReportName]).Trim();
                    if (!Convert.IsDBNull(reader[Report.colReportNameChar])) objReport.ReportNameChar = Convert.ToString(reader[Report.colReportNameChar]).Trim();
                    if (!Convert.IsDBNull(reader[Report.colFileRDLC])) objReport.FileRDLC = Convert.ToString(reader[Report.colFileRDLC]).Trim();
                    if (!Convert.IsDBNull(reader[Report.colDescription])) objReport.Description = Convert.ToString(reader[Report.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[Report.colPageSize])) objReport.PageSize = Convert.ToString(reader[Report.colPageSize]).Trim();
                    if (!Convert.IsDBNull(reader[Report.colSizeWidth])) objReport.SizeWidth = Convert.ToDecimal(reader[Report.colSizeWidth]);
                    if (!Convert.IsDBNull(reader[Report.colSizeHeigth])) objReport.SizeHeigth = Convert.ToDecimal(reader[Report.colSizeHeigth]);
                    if (!Convert.IsDBNull(reader[Report.colPixelWidth])) objReport.PixelWidth = Convert.ToDecimal(reader[Report.colPixelWidth]);
                    if (!Convert.IsDBNull(reader[Report.colPixelHeigth])) objReport.PixelHeigth = Convert.ToDecimal(reader[Report.colPixelHeigth]);
                    if (!Convert.IsDBNull(reader[Report.colMarginTop])) objReport.MarginTop = Convert.ToDecimal(reader[Report.colMarginTop]);
                    if (!Convert.IsDBNull(reader[Report.colMarginBottom])) objReport.MarginBottom = Convert.ToDecimal(reader[Report.colMarginBottom]);
                    if (!Convert.IsDBNull(reader[Report.colMarginLeft])) objReport.MarginLeft = Convert.ToDecimal(reader[Report.colMarginLeft]);
                    if (!Convert.IsDBNull(reader[Report.colMarginRigth])) objReport.MarginRigth = Convert.ToDecimal(reader[Report.colMarginRigth]);
                    if (!Convert.IsDBNull(reader[Report.colPrinterName])) objReport.PrinterName = Convert.ToString(reader[Report.colPrinterName]).Trim();
                    if (!Convert.IsDBNull(reader[Report.colCreatedUser])) objReport.CreatedUser = Convert.ToInt32(reader[Report.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[Report.colCreatedDate])) objReport.CreatedDate = Convert.ToDateTime(reader[Report.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[Report.colUpdatedUser])) objReport.UpdatedUser = Convert.ToInt32(reader[Report.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[Report.colUpdatedDate])) objReport.UpdatedDate = Convert.ToDateTime(reader[Report.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[Report.colIsDeleted])) objReport.IsDeleted = Convert.ToBoolean(reader[Report.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[Report.colDeletedUser])) objReport.DeletedUser = Convert.ToInt32(reader[Report.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[Report.colDeletedDate])) objReport.DeletedDate = Convert.ToDateTime(reader[Report.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[Report.colIsActive])) objReport.IsActive = Convert.ToBoolean(reader[Report.colIsActive]);
                    if (!Convert.IsDBNull(reader[Report.colCopies])) objReport.Copies = Convert.ToInt32(reader[Report.colCopies]);
                    if (!Convert.IsDBNull(reader[Report.colLandscape])) objReport.Landscape = Convert.ToBoolean(reader[Report.colLandscape]);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin báo cáo", objEx.ToString());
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
		/// <param name="objReport">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(Report objReport)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objReport);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin báo cáo", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Report -> Insert", Globals.ModuleName);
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
        /// <param name="objReport">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, Report objReport)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_REPORT_ADD");
                objIData.AddParameter("@" + Report.colReportName, objReport.ReportName);
                objIData.AddParameter("@" + Report.colReportNameChar, objReport.ReportNameChar);
                objIData.AddParameter("@" + Report.colFileRDLC, objReport.FileRDLC);
                objIData.AddParameter("@" + Report.colDescription, objReport.Description);
                objIData.AddParameter("@" + Report.colPageSize, objReport.PageSize);
                objIData.AddParameter("@" + Report.colSizeWidth, objReport.SizeWidth);
                objIData.AddParameter("@" + Report.colSizeHeigth, objReport.SizeHeigth);
                objIData.AddParameter("@" + Report.colPixelWidth, objReport.PixelWidth);
                objIData.AddParameter("@" + Report.colPixelHeigth, objReport.PixelHeigth);
                objIData.AddParameter("@" + Report.colMarginTop, objReport.MarginTop);
                objIData.AddParameter("@" + Report.colMarginBottom, objReport.MarginBottom);
                objIData.AddParameter("@" + Report.colMarginLeft, objReport.MarginLeft);
                objIData.AddParameter("@" + Report.colMarginRigth, objReport.MarginRigth);
                objIData.AddParameter("@" + Report.colPrinterName, objReport.PrinterName);
                objIData.AddParameter("@" + Report.colCreatedUser, objReport.CreatedUser);
                objIData.AddParameter("@" + Report.colIsActive, objReport.IsActive);
                objIData.AddParameter("@" + Report.colCopies, objReport.Copies);
                objIData.AddParameter("@" + Report.colLandscape, objReport.Landscape);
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
		/// <param name="objReport">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(Report objReport)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objReport);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin báo cáo", objEx.ToString());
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
        /// <param name="objReport">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, Report objReport)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_REPORT_UPD");
                objIData.AddParameter("@" + Report.colReportID, objReport.ReportID);
                objIData.AddParameter("@" + Report.colReportName, objReport.ReportName);
                objIData.AddParameter("@" + Report.colReportNameChar, objReport.ReportNameChar);
                objIData.AddParameter("@" + Report.colFileRDLC, objReport.FileRDLC);
                objIData.AddParameter("@" + Report.colDescription, objReport.Description);
                objIData.AddParameter("@" + Report.colPageSize, objReport.PageSize);
                objIData.AddParameter("@" + Report.colSizeWidth, objReport.SizeWidth);
                objIData.AddParameter("@" + Report.colSizeHeigth, objReport.SizeHeigth);
                objIData.AddParameter("@" + Report.colPixelWidth, objReport.PixelWidth);
                objIData.AddParameter("@" + Report.colPixelHeigth, objReport.PixelHeigth);
                objIData.AddParameter("@" + Report.colMarginTop, objReport.MarginTop);
                objIData.AddParameter("@" + Report.colMarginBottom, objReport.MarginBottom);
                objIData.AddParameter("@" + Report.colMarginLeft, objReport.MarginLeft);
                objIData.AddParameter("@" + Report.colMarginRigth, objReport.MarginRigth);
                objIData.AddParameter("@" + Report.colPrinterName, objReport.PrinterName);
                objIData.AddParameter("@" + Report.colUpdatedUser, objReport.UpdatedUser);
                objIData.AddParameter("@" + Report.colIsActive, objReport.IsActive);
                objIData.AddParameter("@" + Report.colCopies, objReport.Copies);
                objIData.AddParameter("@" + Report.colLandscape, objReport.Landscape);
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
        /// <param name="objReport">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(Report objReport)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objReport);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin báo cáo", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Report -> Delete", Globals.ModuleName);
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
        /// <param name="objReport">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, Report objReport)
        {
            try
            {
                objIData.CreateNewStoredProcedure("MD_REPORT_DEL");
                objIData.AddParameter("@" + Report.colReportID, objReport.ReportID);
                objIData.AddParameter("@" + Report.colDeletedUser, objReport.DeletedUser);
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
                objIData.CreateNewStoredProcedure("MD_REPORT_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin báo cáo", objEx.ToString());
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
