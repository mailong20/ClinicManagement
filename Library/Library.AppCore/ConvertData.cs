using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Library.AppCore
{
    public class ConvertData
    {

        #region Contructors

        public ConvertData()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        #endregion

        #region

        /// <summary>
        /// Chuyển kiểu dữ liệu từ DataReader sang DataSet
        /// </summary>
        /// <param name="drReader">Đối tượng được chuyển</param>
        /// <returns></returns>
        public static DataSet DataReader2DataSet(IDataReader drReader)
        {
            DataSet dataSet = new DataSet();
            do
            {
                // Create new data table
                DataTable schemaTable = drReader.GetSchemaTable();
                DataTable dataTable = new DataTable();
                if (schemaTable != null)
                {
                    // A query returning records was executed
                    for (int i = 0; i < schemaTable.Rows.Count; i++)
                    {
                        DataRow dataRow = schemaTable.Rows[i];
                        // Create a column name that is unique in the data table
                        string columnName = (string)dataRow["ColumnName"]; //+ "<C" + i + "/>";
                        // Add the column definition to the data table
                        DataColumn column = new DataColumn(columnName, (Type)dataRow["DataType"]);
                        dataTable.Columns.Add(column);
                    }
                    dataSet.Tables.Add(dataTable);

                    // Fill the data table we just created
                    while (drReader.Read())
                    {
                        DataRow dataRow = dataTable.NewRow();
                        for (int i = 0; i < drReader.FieldCount; i++)
                            dataRow[i] = drReader.GetValue(i);
                        dataTable.Rows.Add(dataRow);
                    }
                }

            }
            while (drReader.NextResult());

            return dataSet;
        }

        /// <summary>
        /// Convert from DataAdapter to DataSet
        /// </summary>
        /// <param name="daSource"></param>
        /// <returns></returns>
        public static DataSet Adapter2DataSet(IDataAdapter daSource)
        {
            DataSet dsResult = new DataSet();
            daSource.Fill(dsResult);
            return dsResult;
        }

        /// <summary>
        /// Convert from DataAdapter to DataTable
        /// </summary>
        /// <param name="daSource"></param>
        /// <returns></returns>
        public static DataTable Adapter2DataTable(IDataAdapter daSource)
        {
            DataSet dsResult = new DataSet();
            daSource.Fill(dsResult);
            return dsResult.Tables[0];
        }

        public static DataView Adapter2DataView(IDataAdapter daSource, String strSort)
        {
            DataSet dsResult = new DataSet();
            daSource.Fill(dsResult);
            DataView dvResult = new DataView(dsResult.Tables[0]);
            dvResult.Sort = strSort;
            return dvResult;
        }

        public static DataView DataTable2DataView(DataTable tblSource, String strSort)
        {
            DataView dvResult = new DataView(tblSource);
            dvResult.Sort = strSort;
            return dvResult;
        }


        public static DateTime ConvertStrToDateTime(String strDateTimeStr)
        {
            return ConvertStrToDateTime(strDateTimeStr, "vi-VN");
        }

        public static DateTime ConvertStrToDateTime(String strDateTimeStr, String strCultureName)
        {
            CultureInfo objCultureInfo = new CultureInfo(strCultureName);
            return ConvertStrToDateTime(strDateTimeStr, objCultureInfo);
        }

        public static DateTime ConvertStrToDateTime(String strDateTimeStr, CultureInfo objCultureInfo)
        {
            return Convert.ToDateTime(strDateTimeStr, objCultureInfo.DateTimeFormat);
        }

        public static string ConvertToUnSignString(string strSource)
        {
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            string temp = strSource.Normalize(NormalizationForm.FormD);
            return regex.Replace(temp, String.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
        }  

        #endregion

    }
}
