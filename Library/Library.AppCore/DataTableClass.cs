using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace Library.AppCore
{
    public class DataTableClass
    {

        #region Select
        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <returns></returns>
        public static DataTable Select(DataTable dtbSource, String strFilterExpression)
        {
            return Select(dtbSource, strFilterExpression, "");
        }

        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        public static DataTable Select(DataTable dtbSource, String strFilterExpression, String strSort)
        {
            try
            {
                DataRow[] objRows = dtbSource.Select(strFilterExpression, strSort);
                DataTable dtbTmp = dtbSource.Clone();

                foreach (DataRow row in objRows)
                    dtbTmp.ImportRow(row);

                return dtbTmp;
            }
            catch (Exception objExce)
            {
                throw objExce;
            }
        }

        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <param name="strSort"></param>
        /// <param name="intTopNumRow">Số dòng lấy Top</param>
        /// <returns></returns>
        public static DataTable Select(DataTable dtbSource, String strFilterExpression, String strSort, int intTopNumRow)
        {
            try
            {
                DataRow[] objRows = dtbSource.Select(strFilterExpression, strSort);
                DataTable dtbTmp = dtbSource.Clone();

                int i = 0;
                foreach (DataRow row in objRows)
                {
                    if (i > intTopNumRow)
                        break;

                    dtbTmp.ImportRow(row);
                    i++;
                }

                return dtbTmp;
            }
            catch (Exception objExce)
            {
                throw objExce;
            }
        }

        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <param name="strSort"></param>
        /// <param name="strColumnUnique"></param>
        /// <returns></returns>
        public static DataTable Select(DataTable dtbSource, String filterExpression, String strSort, String strColumnUnique)
        {
            try
            {
                DataRow[] objRows = dtbSource.Select(filterExpression, strSort);
                DataTable dtbTmp = dtbSource.Clone();
                dtbTmp.Columns[strColumnUnique].Unique = true;

                foreach (DataRow row in objRows)
                    try
                    {
                        dtbTmp.ImportRow(row);
                    }
                    catch
                    {
                    }

                return dtbTmp;
            }
            catch (Exception objExce)
            {
                throw objExce;
            }
        }

        /// <summary>
        /// Truy vấn dữ liệu từ 1 DataTable
        /// </summary>
        /// <param name="dtbSource"></param>
        /// <param name="filterExpression"></param>
        /// <param name="intTopRowNum">Số dòng lấy Top</param>
        /// <returns></returns>
        public static DataTable Select(DataTable dtbSource, String filterExpression, int intTopRowNum)
        {
            return Select(dtbSource, filterExpression, "", intTopRowNum);
        }

        public static DataTable Select2(DataTable dtbSource, String strFilterExpression1, String strFilterExpression2)
        {
            try
            {
                
                DataTable dtbTmp = dtbSource.Clone();
                if (strFilterExpression1.Length > 0)
                {
                    DataRow[] objRows = dtbSource.Select(strFilterExpression1);
                    foreach (DataRow row in objRows)
                    {
                        dtbTmp.ImportRow(row);
                    }
                }

                if (strFilterExpression2.Length > 0)
                {
                    DataRow[] objRows = dtbSource.Select(strFilterExpression2);
                    foreach (DataRow row in objRows)
                    {
                        dtbTmp.ImportRow(row);
                    }
                }


                return dtbTmp;
            }
            catch (Exception objExce)
            {
                FileLogger.LogAction(objExce);
                return null;
            }
        }

        #endregion

        #region SelectDistinct

        public static DataTable SelectDistinct(DataTable dtSourceTable, string strFieldName)
        {
            return SelectDistinct(dtSourceTable, strFieldName, "");
        }

        public static DataTable SelectDistinct(DataTable dtSourceTable, string strFieldName, String strFilterExp)
        {
            DataTable dtResult = new DataTable();
            dtResult = dtSourceTable.Clone();

            object objLastValue = null;
            foreach (DataRow dr in dtSourceTable.Select(strFilterExp, strFieldName))
            {
                if (objLastValue == null || !(ColumnEqual(objLastValue, dr[strFieldName])))
                {
                    objLastValue = dr[strFieldName];
                    dtResult.ImportRow(dr);
                }
            }
            return dtResult;
        }

        private static bool ColumnEqual(object objA, object objB)
        {

            if (objA == DBNull.Value && objB == DBNull.Value) //  both are DBNull.Value
                return true;
            if (objA == DBNull.Value || objB == DBNull.Value) //  only one is DBNull.Value
                return false;
            return (objA.Equals(objB));  // value type standard comparison
        }

        #endregion

       
        public static bool CheckIsExist(DataTable dtbSourceTable, String strSelectExp)
        {
            DataRow[] arrRow = dtbSourceTable.Select(strSelectExp);
            return (arrRow.Length > 0);
        }


        #region GetValue

        public static Object GetValue(DataTable dtbSourceTable, String strSelectExp, String strSort, String strColumnName, object objNullValueReturn)
        {
            if (dtbSourceTable == null) return objNullValueReturn;
            DataRow[] arrRow = dtbSourceTable.Select(strSelectExp, strSort);
            if (arrRow.Length > 0)
                return arrRow[0][strColumnName];
            return objNullValueReturn;
        }

        public static Object GetValue(DataTable dtbSourceTable, String strSelectExp, String strSort, int intColumnIndex, object objNullValueReturn)
        {
            if (dtbSourceTable == null) return objNullValueReturn;
            DataRow[] arrRow = dtbSourceTable.Select(strSelectExp, strSort);
            if (arrRow.Length > 0)
                return arrRow[0][intColumnIndex];
            return objNullValueReturn;
        }

        public static Object GetValue(DataTable dtbSourceTable, String strSelectExp, String strSort, String strColumnName)
        {
            return GetValue(dtbSourceTable, strSelectExp, strSort, strColumnName, null);
        }

        public static Object GetValue(DataTable dtbSourceTable, String strSelectExp, String strColumnName, object objNullValueReturn)
        {
            return GetValue(dtbSourceTable, strSelectExp, "", strColumnName, objNullValueReturn);
        }

        public static Object GetValue(DataTable dtbSourceTable, String strSelectExp, String strColumnName)
        {
            return GetValue(dtbSourceTable, strSelectExp, "", strColumnName, null);
        }

        public static Object GetValue(DataTable dtbSourceTable, String strSelectExp, String strSort, int intColumnIndex)
        {
            return GetValue(dtbSourceTable, strSelectExp, strSort, intColumnIndex, null);
        }

        public static Object DataTableGetValue(DataTable dtbSourceTable, String strSelectExp, int intColumnIndex, object objNullValueReturn)
        {
            return GetValue(dtbSourceTable, strSelectExp, "", intColumnIndex, objNullValueReturn);
        }

        public static Object GetValue(DataTable dtbSourceTable, String strSelectExp, int intColumnIndex)
        {
            return GetValue(dtbSourceTable, strSelectExp, "", intColumnIndex, null);
        }

        #endregion

        #region GetDecimalValue

        public static decimal GetDecimalValue(DataTable dtbSourceTable, String strSelectExp, String strSort, String strColumnName)
        {
            return Convert.ToDecimal(GetValue(dtbSourceTable, strSelectExp, strSort, strColumnName, 0));
        }

        public static decimal GetDecimalValue(DataTable dtbSourceTable, String strSelectExp, String strColumnName)
        {
            return Convert.ToDecimal(GetValue(dtbSourceTable, strSelectExp, "", strColumnName, 0));
        }

        public static decimal GetDecimalValue(DataTable dtbSourceTable, String strSelectExp, String strSort, int intColumnIndex)
        {
            return Convert.ToDecimal(GetValue(dtbSourceTable, strSelectExp, strSort, intColumnIndex, 0));
        }

        public static decimal GetDecimalValue(DataTable dtbSourceTable, String strSelectExp, int intColumnIndex)
        {
            return Convert.ToDecimal(GetValue(dtbSourceTable, strSelectExp, "", intColumnIndex, 0));
        }

        #endregion

        #region GetIntValue

        public static Int32 GetIntValue(DataTable dtbSourceTable, String strSelectExp, String strSort, String strColumnName)
        {
            return Convert.ToInt32(GetValue(dtbSourceTable, strSelectExp, strSort, strColumnName, 0));
        }

        public static Int32 GetIntValue(DataTable dtbSourceTable, String strSelectExp, String strColumnName)
        {
            return Convert.ToInt32(GetValue(dtbSourceTable, strSelectExp, "", strColumnName, 0));
        }

        public static Int32 GetIntValue(DataTable dtbSourceTable, String strSelectExp, String strSort, int intColumnIndex)
        {
            return Convert.ToInt32(GetValue(dtbSourceTable, strSelectExp, strSort, intColumnIndex, 0));
        }

        public static Int32 GetIntValue(DataTable dtbSourceTable, String strSelectExp, int intColumnIndex)
        {
            return Convert.ToInt32(GetValue(dtbSourceTable, strSelectExp, "", intColumnIndex, 0));
        }

        #endregion

        #region GetStringValue

        public static String GetStringValue(DataTable dtbSourceTable, String strSelectExp, String strSort, String strColumnName)
        {
            return Convert.ToString(GetValue(dtbSourceTable, strSelectExp, strSort, strColumnName, "")).Trim();
        }

        public static String GetStringValue(DataTable dtbSourceTable, String strSelectExp, String strColumnName)
        {
            return Convert.ToString(GetValue(dtbSourceTable, strSelectExp, "", strColumnName, "")).Trim();
        }

        public static String GetStringValue(DataTable dtbSourceTable, String strSelectExp, String strSort, int intColumnIndex)
        {
            return Convert.ToString(GetValue(dtbSourceTable, strSelectExp, strSort, intColumnIndex, "")).Trim();
        }

        public static String GetStringValue(DataTable dtbSourceTable, String strSelectExp, int intColumnIndex)
        {
            return Convert.ToString(GetValue(dtbSourceTable, strSelectExp, "", intColumnIndex, "")).Trim();
        }

        #endregion

        public static Object GetComputeValue(DataTable dtbSourceTable, String strExpression, String strFilter, object objNullValueReturn)
        {
            if (dtbSourceTable == null)
                return 0;
            Object objResult = dtbSourceTable.Compute(strExpression, strFilter);
            if (Convert.IsDBNull(objResult))
                return objNullValueReturn;
            else return objResult;
        }

        public static decimal GetDecimalComputeValue(DataTable dtbSourceTable, String strExpression, String strFilter)
        {
            return Convert.ToDecimal(GetComputeValue(dtbSourceTable, strExpression, strFilter, 0));
        }

        public static Int32 GetIntComputeValue(DataTable dtbSourceTable, String strExpression, String strFilter)
        {
            return Convert.ToInt32(GetComputeValue(dtbSourceTable, strExpression, strFilter, 0));
        }

        public static void UpdateValue(DataTable dtbSourceTable, String strExp, String strColumnName, Object objUpdateValue)
        {            
            DataRow[] arrRow = dtbSourceTable.Select(strExp);
            foreach (DataRow objRow in arrRow)
                objRow[strColumnName] = objUpdateValue;
        }

        public static void UpdateValue(DataTable dtbSourceTable, String strExp, int intColumnIndex, Object objUpdateValue)
        {
            DataRow[] arrRow = dtbSourceTable.Select(strExp);
            foreach (DataRow objRow in arrRow)
                objRow[intColumnIndex] = objUpdateValue;
        }
        public static void AddSumRow(DataTable dtbSourceTable, String strValueColumnList, String strSumColumnList)
        {
            AddSumRow(dtbSourceTable, strValueColumnList, strSumColumnList, "");
        }

        public static void AddSumRow(DataTable dtbSourceTable, String strValueColumnList, String strSumColumnList, String strFilterExp)
        {
            DataRow objRow = dtbSourceTable.NewRow();
            String[] arrValueColumnList = strValueColumnList.Split(',');
            for (int i = 0; i < arrValueColumnList.Length/2; i++)
                objRow[arrValueColumnList[i * 2].Trim()] = arrValueColumnList[i * 2 + 1].Trim();

            String[] arrSumColumnList = strSumColumnList.Split(',');
            for (int i = 0; i < arrSumColumnList.Length; i++)
                objRow[arrSumColumnList[i].Trim()] = GetComputeValue(dtbSourceTable, "sum(" + arrSumColumnList[i].Trim() + ")", strFilterExp, 0);

            dtbSourceTable.Rows.Add(objRow);
        }

        public static DataSet ReadXMLToDataSet(String strXML)
        {
            DataSet dsResult = new DataSet();
            try
            {
                dsResult.ReadXml(new StringReader(strXML));
                return dsResult;
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ReadXMLToDataTable(String strXML, String strTableName)
        {
            DataSet dsResult = new DataSet();
            try
            {
                dsResult.ReadXml(new StringReader(strXML));
                return dsResult.Tables[strTableName];
            }
            catch
            {
                return null;
            }
        }

        public static DataTable ReadXMLToDataTable(String strXML)
        {
            DataSet dsResult = new DataSet();
            try
            {
                dsResult.ReadXml(new StringReader(strXML));
                return dsResult.Tables[0];
            }
            catch
            {
                return null;
            }
        }

        public static DataSet ReadEncryptFileToDataSet(String strFileName, String strFileEncryptKey)
        {
            try
            {
                DataSet dsResult = new DataSet();
                String strContent = Files.LoadFile(strFileName);
                if (strContent.Length > 0)
                {
                    strContent = EncryptDecrypt.Decrypt(strContent, strFileEncryptKey);
                    StringReader objStringReader = new StringReader(strContent);
                    dsResult.ReadXml(objStringReader);
                    return dsResult;
                }
                else return null;
            }
            catch (Exception objEx)
            {
                FileLogger.LogAction(objEx);
                return null;
            }
        }

        public static DataTable ReadEncryptFileToDataTable(String strFileName, String strFileEncryptKey)
        {
            DataSet dsResult = ReadEncryptFileToDataSet(strFileName, strFileEncryptKey);
            if (dsResult != null)
                return dsResult.Tables[0];
            return null;
        }

        public static bool WriteDataSetToEncryptFile(DataSet dsData, String strFileName, String strFileEncryptKey)
        {
            try
            {                
                StringWriter obStringWriter = new StringWriter();
                dsData.WriteXml(obStringWriter, XmlWriteMode.WriteSchema);
                String strContent = obStringWriter.ToString();
                strContent = EncryptDecrypt.Encrypt(strContent, strFileEncryptKey);
                Files.SaveFile(strFileName, strContent);
                return true;
            }
            catch (Exception objEx)
            {
                FileLogger.LogAction(objEx);
                return false;
            }
        }

        public static bool WriteDataTableToEncryptFile(DataTable dtData, String strFileName, String strFileEncryptKey)
        {
            try
            {
                StringWriter obStringWriter = new StringWriter();
                dtData.WriteXml(obStringWriter, XmlWriteMode.WriteSchema);
                String strContent = obStringWriter.ToString();
                strContent = EncryptDecrypt.Encrypt(strContent, strFileEncryptKey);
                Files.SaveFile(strFileName, strContent);
                return true;
            }
            catch (Exception objEx)
            {
                FileLogger.LogAction(objEx);
                return false;
            }
        }

        
        public static String ShowOpenDialog(String strDefaultExt, String strFilter)
        {
            String strFilePath = "";
            OpenFileDialog frmOpenDialog = new OpenFileDialog();
            frmOpenDialog.DefaultExt = strDefaultExt;
            frmOpenDialog.Filter = strFilter;

            if (frmOpenDialog.ShowDialog() == DialogResult.OK)
            {
                strFilePath = frmOpenDialog.FileName;

            }
            return strFilePath;
        }


        public static bool IsNullOrEmty(DataTable tblTable)
        {
            if(tblTable == null)
                return true;
            if (tblTable.Rows.Count == 0)
                return true;
            return false;
            
        }

        /// <summary>
        /// Nhóm cột và tính tổng(hoặc không tính tổng)
        /// </summary>
        /// <param name="strGroupByColumn">danh sách cột cần nhóm cách nhau bằng dấu phẩy</param>
        /// <param name="strAggregateColumn">Cột cần sum nếu ko thì để string.Empty</param>
        /// <param name="dtbSourceTable">Dữ liệu cần nhóm</param>
        /// <returns>datatable đã nhóm</returns>
        public static DataTable DataTableGroupBy(string strGroupByColumn, string strAggregateColumn, DataTable dtbSourceTable)
        {
            DataView dv = new DataView(dtbSourceTable);
            string[] strGroupByColumnList = strGroupByColumn.Split(',');
            DataTable dtGroup = dv.ToTable(true, strGroupByColumnList);
            if (strAggregateColumn != null && strAggregateColumn != string.Empty)
            {
                dtGroup.Columns.Add("Sum", typeof(Decimal));
                foreach (DataRow dr in dtGroup.Rows)
                {
                    dr["Sum"] = dtbSourceTable.Compute("Sum(" + strAggregateColumn + ")", strGroupByColumn + " = '" + dr[strGroupByColumn] + "'");
                }
            }
            return dtGroup;
        }
    }
}

