using ClinicManagement.BO.SYS;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ClinicManagement.DA.SYS
{
    public partial class DA_PermissionUser
    {
        

        /// <summary>
		/// Thêm thông tin 
		/// </summary>
		/// <param name="objUser">Đối tượng truyền vào</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Insert(int intUserID, int intUpdatedUser, string strPermissionIDList)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Insert(objIData, intUserID, intUpdatedUser, strPermissionIDList);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi phân quyền nhân viên", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_User -> Insert", Globals.ModuleName);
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
        /// <param name="objUser">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Insert(IData objIData, int intUserID, int intUpdatedUser, string strPermissionIDList)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SYS_PERMISSION_USER_ADD");
                objIData.AddParameter("@" + PermissionUser.colUserID, intUserID);
                objIData.AddParameter("@" + PermissionUser.colUpdatedUser, intUpdatedUser);
                objIData.AddParameter("@PERMISSIONIDLIST", strPermissionIDList);
                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

        public ResultMessage GetPermissionUser(ref List<PermissionUser> lstPermissionUser, params object[] objKeywords)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();

            PermissionUser objPermissionUser = null;
            if (lstPermissionUser == null)
                lstPermissionUser = new List<PermissionUser>();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SYS_PERMISSION_USER_GET");
                objIData.AddParameter(objKeywords);
                IDataReader reader = objIData.ExecStoreToDataReader();
                while (reader.Read())
                {
                    objPermissionUser = new PermissionUser();
                    if (!Convert.IsDBNull(reader[PermissionUser.colUserID])) objPermissionUser.UserID = Convert.ToInt32(reader[PermissionUser.colUserID]);
                    if (!Convert.IsDBNull(reader[PermissionUser.colPermissionID])) objPermissionUser.PermissionID = Convert.ToInt32(reader[PermissionUser.colPermissionID]);
                    if (!Convert.IsDBNull(reader[PermissionUser.colParentID])) objPermissionUser.ParentID = Convert.ToInt32(reader[PermissionUser.colParentID]);
                    if (!Convert.IsDBNull(reader[PermissionUser.colPermissionName])) objPermissionUser.PermissionName = Convert.ToString(reader[PermissionUser.colPermissionName]).Trim();
                    if (!Convert.IsDBNull(reader[PermissionUser.colControlName])) objPermissionUser.ControlName = Convert.ToString(reader[PermissionUser.colControlName]).Trim();
                    if (!Convert.IsDBNull(reader[PermissionUser.colPermissionType])) objPermissionUser.PermissionType = Convert.ToInt32(reader[PermissionUser.colPermissionType]);
                    if (!Convert.IsDBNull(reader[PermissionUser.colAction])) objPermissionUser.Action = Convert.ToInt32(reader[PermissionUser.colAction]);
                    if (!Convert.IsDBNull(reader[PermissionUser.colActive])) objPermissionUser.Active = Convert.ToBoolean(reader[PermissionUser.colActive]);
                    if (!Convert.IsDBNull(reader[PermissionUser.colPermissionCode])) objPermissionUser.PermissionCode = Convert.ToInt32(reader[PermissionUser.colPermissionCode]);

                    lstPermissionUser.Add(objPermissionUser);
                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Insert, "Lỗi nạp thông tin phân quyền nhân viên", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_User -> Insert", Globals.ModuleName);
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
