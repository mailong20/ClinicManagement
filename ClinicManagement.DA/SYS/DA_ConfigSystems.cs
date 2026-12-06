using ClinicManagement.BO.SYS;
using Library.DataAccess;
using Library.WebCore;
using System;
using System.Data;

namespace ClinicManagement.DA.SYS
{
    public partial class DA_ConfigSystems
    {
        

        /// <summary>
		/// Nạp thông tin 
		/// </summary>
		/// <param name="objConfigSystems">Đối tượng trả về</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage LoadInfo(ref ConfigSystems objConfigSystems, int intConfigSystemsID)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                objIData.CreateNewStoredProcedure("SYS_CONFIGSYSTEMS_SEL");
                objIData.AddParameter("@" + ConfigSystems.colConfigID, intConfigSystemsID);
                IDataReader reader = objIData.ExecStoreToDataReader();
                if (reader.Read())
                {
                    if (objConfigSystems == null)
                        objConfigSystems = new ConfigSystems();
                    if (!Convert.IsDBNull(reader[ConfigSystems.colConfigID])) objConfigSystems.ConfigID = Convert.ToInt32(reader[ConfigSystems.colConfigID]);
                    if (!Convert.IsDBNull(reader[ConfigSystems.colInactiveWhenClickClose])) objConfigSystems.InactiveWhenClickClose = Convert.ToBoolean(reader[ConfigSystems.colInactiveWhenClickClose]);
                    if (!Convert.IsDBNull(reader[ConfigSystems.colAllowsNegativeValuesOutput])) objConfigSystems.AllowsNegativeValuesOutput = Convert.ToBoolean(reader[ConfigSystems.colAllowsNegativeValuesOutput]);
                    if (!Convert.IsDBNull(reader[ConfigSystems.colVATType])) objConfigSystems.VATType = Convert.ToInt32(reader[ConfigSystems.colVATType]);
                    if (!Convert.IsDBNull(reader[ConfigSystems.colDefaultVATType])) objConfigSystems.DefaultVATType = Convert.ToInt32(reader[ConfigSystems.colDefaultVATType]);
                    if (!Convert.IsDBNull(reader[ConfigSystems.colCustomerIDDefault])) objConfigSystems.CustomerIDDefault = Convert.ToInt32(reader[ConfigSystems.colCustomerIDDefault]);
                    if (!Convert.IsDBNull(reader[ConfigSystems.colProductUnitIDDefault])) objConfigSystems.ProductUnitIDDefault = Convert.ToInt32(reader[ConfigSystems.colProductUnitIDDefault]);
                    if (!Convert.IsDBNull(reader[ConfigSystems.colProductIDDefault])) objConfigSystems.ProductIDDefault = Convert.ToInt32(reader[ConfigSystems.colProductIDDefault]);

                }
                reader.Close();
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.LoadInfo, "Lỗi nạp thông tin cấu hình", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_ConfigSystems -> LoadInfo", Globals.ModuleName);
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
		/// <param name="objConfigSystems">Đối tượng truyền vào</param>
		/// <param name="lstOrderIndex">Danh sách OrderIndex</param>
		/// <returns>Kết quả trả về</returns>
		public ResultMessage Update(ConfigSystems objConfigSystems)
        {
            ResultMessage objResultMessage = new ResultMessage();
            IData objIData = Library.DataAccess.Data.CreateData();
            try
            {
                objIData.Connect();
                Update(objIData, objConfigSystems);
            }
            catch (Exception objEx)
            {
                objResultMessage = new ResultMessage(true, Library.WebCore.SystemError.ErrorTypes.Update, "Lỗi cập nhật thông tin cấu hình hệ thống", objEx.ToString());
                //ErrorLog.Add(objIData, objResultMessage.Message, objResultMessage.MessageDetail, "DA_ConfigSystems -> Update", Globals.ModuleName);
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
        /// <param name="objConfigSystems">Đối tượng truyền vào</param>
        /// <returns>Kết quả trả về</returns>
        public void Update(IData objIData, ConfigSystems objConfigSystems)
        {
            try
            {
                objIData.CreateNewStoredProcedure("SYS_CONFIGSYSTEMS_UPD");
                objIData.AddParameter("@" + ConfigSystems.colInactiveWhenClickClose, objConfigSystems.InactiveWhenClickClose);
                objIData.AddParameter("@" + ConfigSystems.colVATType, objConfigSystems.VATType);
                objIData.AddParameter("@" + ConfigSystems.colDefaultVATType, objConfigSystems.DefaultVATType);
                objIData.AddParameter("@" + ConfigSystems.colAllowsNegativeValuesOutput, objConfigSystems.AllowsNegativeValuesOutput);
                objIData.AddParameter("@" + ConfigSystems.colUpdatedUser, objConfigSystems.UpdatedUser);
                objIData.AddParameter("@" + ConfigSystems.colCustomerIDDefault, objConfigSystems.CustomerIDDefault);
                objIData.AddParameter("@" + ConfigSystems.colProductIDDefault, objConfigSystems.ProductIDDefault);
                objIData.AddParameter("@" + ConfigSystems.colProductUnitIDDefault, objConfigSystems.ProductUnitIDDefault);

                objIData.ExecNonQuery();
            }
            catch (Exception objEx)
            {
                objIData.RollBackTransaction();
                throw (objEx);
            }
        }

    }
}
