using ClinicManagement.BO.ACC;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ClinicManagement.DA.ACC
{
    public partial class DA_VoucherDetail
    {
        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objVoucher">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref VoucherDetail objVoucherDetail, string strVoucherDetailID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("CM_VOUCHERDETAIL_SEL");
                objIData.AddParameter("@" + VoucherDetail.colVoucherID, strVoucherDetailID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objVoucherDetail == null)
                        objVoucherDetail = new VoucherDetail();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colVoucherDetailID])) objVoucherDetail.VoucherDetailID = Convert.ToString(reader[VoucherDetail.colVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colVoucherID])) objVoucherDetail.VoucherID = Convert.ToString(reader[VoucherDetail.colVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colAmount])) objVoucherDetail.Amount = Convert.ToDecimal(reader[VoucherDetail.colAmount]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colDescription])) objVoucherDetail.Description = Convert.ToString(reader[VoucherDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colVoucherDetailID])) objVoucherDetail.VoucherDetailID = Convert.ToString(reader[VoucherDetail.colVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colOutputVoucherDetailID])) objVoucherDetail.OutputVoucherDetailID = Convert.ToString(reader[VoucherDetail.colOutputVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colInputVoucherDetailID])) objVoucherDetail.InputVoucherDetailID = Convert.ToString(reader[VoucherDetail.colInputVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colCreatedUser])) objVoucherDetail.CreatedUser = Convert.ToInt32(reader[VoucherDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colCreatedDate])) objVoucherDetail.CreatedDate = Convert.ToDateTime(reader[VoucherDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colUpdatedUser])) objVoucherDetail.UpdatedUser = Convert.ToInt32(reader[VoucherDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colUpdatedDate])) objVoucherDetail.UpdatedDate = Convert.ToDateTime(reader[VoucherDetail.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colIsDeleted])) objVoucherDetail.IsDeleted = Convert.ToBoolean(reader[VoucherDetail.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colDeletedUser])) objVoucherDetail.DeletedUser = Convert.ToInt32(reader[VoucherDetail.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colDeletedDate])) objVoucherDetail.DeletedDate = Convert.ToDateTime(reader[VoucherDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colPaid])) objVoucherDetail.Paid = Convert.ToDecimal(reader[VoucherDetail.colPaid]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colContent])) objVoucherDetail.Content = Convert.ToString(reader[VoucherDetail.colContent]).Trim();

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin chi tiết phiếu", objEx.ToString());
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
		/// <param name="objVoucher">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(VoucherDetail objVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, objVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi thêm thông tin chi tiết phiếu", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Voucher -> Insert", Globals.ModuleName);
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
        /// <param name="objVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, VoucherDetail objVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("CM_VOUCHERDETAIL_ADD");
                objIData.AddParameter("@" + VoucherDetail.colVoucherID, objVoucherDetail.VoucherID);
                objIData.AddParameter("@" + VoucherDetail.colAmount, objVoucherDetail.Amount);
                objIData.AddParameter("@" + VoucherDetail.colPaid, objVoucherDetail.Paid);
                objIData.AddParameter("@" + VoucherDetail.colContent, objVoucherDetail.Content);
                objIData.AddParameter("@" + VoucherDetail.colContentChar, objVoucherDetail.ContentChar);
                objIData.AddParameter("@" + VoucherDetail.colDescription, objVoucherDetail.Description);
                objIData.AddParameter("@" + VoucherDetail.colSaleOrderDetailID, objVoucherDetail.SaleOrderDetailID);
                objIData.AddParameter("@" + VoucherDetail.colOutputVoucherDetailID, objVoucherDetail.OutputVoucherDetailID);
                objIData.AddParameter("@" + VoucherDetail.colInputVoucherDetailID, objVoucherDetail.InputVoucherDetailID);
                objIData.AddParameter("@" + VoucherDetail.colCreatedUser, objVoucherDetail.CreatedUser);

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
		/// <param name="objVoucher">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(VoucherDetail objVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin chi tiết phiếu", objEx.ToString());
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
        /// <param name="objVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, VoucherDetail objVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("CM_VOUCHERDETAIL_UPD");
                objIData.AddParameter("@" + VoucherDetail.colVoucherDetailID, objVoucherDetail.VoucherDetailID);
                objIData.AddParameter("@" + VoucherDetail.colVoucherID, objVoucherDetail.VoucherID);
                objIData.AddParameter("@" + VoucherDetail.colAmount, objVoucherDetail.Amount);
                objIData.AddParameter("@" + VoucherDetail.colPaid, objVoucherDetail.Paid);
                objIData.AddParameter("@" + VoucherDetail.colContent, objVoucherDetail.Content);
                objIData.AddParameter("@" + VoucherDetail.colContentChar, objVoucherDetail.ContentChar);
                objIData.AddParameter("@" + VoucherDetail.colDescription, objVoucherDetail.Description);
                objIData.AddParameter("@" + VoucherDetail.colSaleOrderDetailID, objVoucherDetail.SaleOrderDetailID);
                objIData.AddParameter("@" + VoucherDetail.colOutputVoucherDetailID, objVoucherDetail.OutputVoucherDetailID);
                objIData.AddParameter("@" + VoucherDetail.colInputVoucherDetailID, objVoucherDetail.InputVoucherDetailID);
                objIData.AddParameter("@" + VoucherDetail.colUpdatedUser, objVoucherDetail.UpdatedUser);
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
        /// <param name="objVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public ResultMessage Delete(VoucherDetail objVoucherDetail)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Delete(objIData, objVoucherDetail);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Delete, "Lỗi xóa thông tin chi tiết phiếu", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_Voucher -> Delete", Globals.ModuleName);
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
        /// <param name="objVoucher">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Delete(IData objIData, VoucherDetail objVoucherDetail)
        {
            try
            {
                objIData.CreateNewStoredProcedure("CM_VOUCHERDETAIL_DEL");
                objIData.AddParameter("@" + VoucherDetail.colVoucherDetailID, objVoucherDetail.VoucherDetailID);
                objIData.AddParameter("@" + VoucherDetail.colDeletedUser, objVoucherDetail.DeletedUser);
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
                objIData.CreateNewStoredProcedure("CM_VOUCHERDETAIL_SRH");
                objIData.AddParameter(objKeywords);
                dtbData = objIData.ExecStoreToDataTable();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.SearchData, "Lỗi tìm kiếm thông tin chi tiết phiếu", objEx.ToString());
                return objResultMessage;
            }
            finally
            {
                objIData.Disconnect();
            }
            return objResultMessage;
        }

        public void SearchDataToList(IData objIData, ref List<VoucherDetail> voucherDetails, params object[] objKeywords)
        {
            VoucherDetail objVoucherDetail = null;
            if (voucherDetails == null)
                voucherDetails = new List<VoucherDetail>();
            try
            {
                objIData.CreateNewStoredProcedure("CM_VOUCHERDETAIL_GET");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                while (reader.Read())
                {
                    objVoucherDetail = new VoucherDetail();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colVoucherDetailID])) objVoucherDetail.VoucherDetailID = Convert.ToString(reader[VoucherDetail.colVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colVoucherID])) objVoucherDetail.VoucherID = Convert.ToString(reader[VoucherDetail.colVoucherID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colAmount])) objVoucherDetail.Amount = Convert.ToDecimal(reader[VoucherDetail.colAmount]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colDescription])) objVoucherDetail.Description = Convert.ToString(reader[VoucherDetail.colDescription]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colSaleOrderDetailID])) objVoucherDetail.SaleOrderDetailID = Convert.ToString(reader[VoucherDetail.colSaleOrderDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colOutputVoucherDetailID])) objVoucherDetail.OutputVoucherDetailID = Convert.ToString(reader[VoucherDetail.colOutputVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colInputVoucherDetailID])) objVoucherDetail.InputVoucherDetailID = Convert.ToString(reader[VoucherDetail.colInputVoucherDetailID]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colCreatedUser])) objVoucherDetail.CreatedUser = Convert.ToInt32(reader[VoucherDetail.colCreatedUser]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colCreatedDate])) objVoucherDetail.CreatedDate = Convert.ToDateTime(reader[VoucherDetail.colCreatedDate]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colUpdatedUser])) objVoucherDetail.UpdatedUser = Convert.ToInt32(reader[VoucherDetail.colUpdatedUser]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colUpdatedDate])) objVoucherDetail.UpdatedDate = Convert.ToDateTime(reader[VoucherDetail.colUpdatedDate]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colIsDeleted])) objVoucherDetail.IsDeleted = Convert.ToBoolean(reader[VoucherDetail.colIsDeleted]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colDeletedUser])) objVoucherDetail.DeletedUser = Convert.ToInt32(reader[VoucherDetail.colDeletedUser]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colDeletedDate])) objVoucherDetail.DeletedDate = Convert.ToDateTime(reader[VoucherDetail.colDeletedDate]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colPaid])) objVoucherDetail.Paid = Convert.ToDecimal(reader[VoucherDetail.colPaid]);
                    if (!Convert.IsDBNull(reader[VoucherDetail.colContent])) objVoucherDetail.Content = Convert.ToString(reader[VoucherDetail.colContent]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colContentChar])) objVoucherDetail.ContentChar = Convert.ToString(reader[VoucherDetail.colContentChar]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colUpdatedUserName])) objVoucherDetail.UpdatedUserName = Convert.ToString(reader[VoucherDetail.colUpdatedUserName]).Trim();
                    if (!Convert.IsDBNull(reader[VoucherDetail.colCreatedUserName])) objVoucherDetail.CreatedUserName = Convert.ToString(reader[VoucherDetail.colCreatedUserName]).Trim();

                    voucherDetails.Add(objVoucherDetail);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }
    }
}
