using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Data;


namespace Library.DataAccess
{
    public class Globals
    {
        public enum DATATYPE
        {
            NUMBER,
            CHAR,
            VARCHAR,
            NVARCHAR,
            NTEXT,
            BINARY,
            BLOB,
            CLOB,
            NCLOB
        }
        
        /// <summary>
        /// Convert IDataReader to HashTable
        /// </summary>
        /// <param name="drReader"></param>
        /// <returns></returns>
        public static Hashtable ConvertHashTable(IDataReader drReader)
        {
            Hashtable hstbItem = new Hashtable(); //Biến lưu giá trị trả về

            if (drReader.Read())
                for (int i = 0; i < drReader.FieldCount; i++)
                    if (!hstbItem.Contains(drReader.GetName(i)))
                        if (drReader[i] == null || drReader.IsDBNull(i))
                            hstbItem.Add(drReader.GetName(i).ToUpper(), string.Empty);
                        else
                            hstbItem.Add(drReader.GetName(i), drReader[i]);

            return hstbItem;
        }

        /// <summary>
        /// Convert IDataReader to ArrayList
        /// </summary>
        /// <param name="drReader"></param>
        /// <returns></returns>
        public static ArrayList ConvertArrayList(IDataReader drReader)
        {
            ArrayList arrLstResult = new ArrayList(); //Biến lưu giá trị trả về			

            while (drReader != null && drReader.Read())
            {
                Hashtable hstbItem = new Hashtable();

                for (int i = 0; i < drReader.FieldCount; i++)
                    if (!hstbItem.Contains(drReader.GetName(i)))
                        if (drReader.IsDBNull(i) || drReader[i] == null || drReader[i].ToString() == string.Empty)
                            hstbItem.Add(drReader.GetName(i).ToUpper(), string.Empty);
                        else
                            hstbItem.Add(drReader.GetName(i), drReader[i]);

                arrLstResult.Add(hstbItem);
            }

            return arrLstResult;
        }
        
    }
}
