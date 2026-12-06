using System;
using System.Data;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
namespace Library.AppCore
{
    public class DataMap
    {

        #region Contructors

        public DataMap()
		{
			//
			// TODO: Add constructor logic here
			//
        }

        #endregion

        #region Support Functions

        /// <summary>
        /// Ánh xạ vào các field trong lưới dữ liệu, tạo thành combobox
        /// </summary>
        /// <param name="dtbData"></param>
        /// <returns></returns>
        public static DataTableDictionary BuildDataMap(DataTable dtbData)
        {
            return new DataTableDictionary(dtbData, dtbData.Columns[0].ColumnName, dtbData.Columns[1].ColumnName);
        }

        /// <summary>
        /// Ánh xạ vào các field trong lưới dữ liệu, tạo thành combobox
        /// </summary>
        /// <param name="dtbData"></param>
        /// <param name="strKeyColumn"></param>
        /// <param name="strValueColumn"></param>
        /// <returns></returns>
        public static DataTableDictionary BuildDataMap(DataTable dtbData, String strKeyColumn, String strValueColumn)
        {
            return new DataTableDictionary(dtbData, strKeyColumn, strValueColumn);
        }

        /// <summary>
        /// Ánh xạ vào các field trong lưới dữ liệu, tạo thành combobox
        /// </summary>
        /// <param name="arrData">Mảng chứa dữ liệu</param>        
        /// <returns></returns>
        public static IDictionary BuildDataMap(String [] arrData, bool bolIsDecimalType)
        {
            ListDictionary ld = new ListDictionary();

            try
            {
                for (int i = 0; i < arrData.Length; i++)
                {
                    if(bolIsDecimalType)
                        ld.Add(Convert.ToDecimal(i), arrData[i]);
                    else ld.Add(i, arrData[i]);
                }
                
            }
            catch { }

            return ld;
        }

        /// <summary>
        /// Ánh xạ vào các field trong lưới dữ liệu, tạo thành combobox
        /// </summary>
        /// <param name="arrData">Mảng chứa dữ liệu</param>        
        /// <returns></returns>
        public static IDictionary BuildDataMap(String[] arrData)
        {
            return BuildDataMap(arrData, false);
        }

        #endregion

    }
    // DataTableDictionary
    // IDictionary class for use with C1FlexGrid DataMap property.
    //
    // the constructor takes:
    // 1) a DataTable, 
    // 2) the name of the coloumn that contains the key values, and
    // 3) the name of the column that contains the data values.
    //
    // The dictionary maintains the order present on the table,
    // and is read-only.
    public class DataTableDictionary : IDictionary
    {
        // ** fields
        Hashtable _ht;
        ArrayList _keys;
        ArrayList _values;
        DataView _dv;
        string _keyColumn;
        string _valueColumn;

        // ** ctor
        public DataTableDictionary(DataTable dt, string keyColumn, string valueColumn)
        {
            DataView dv = dt.DefaultView;
            Init(dv, keyColumn, valueColumn);
            dv.ListChanged += new ListChangedEventHandler(list_Changed);
        }
        public DataTableDictionary(DataView dv, string keyColumn, string valueColumn)
        {
            Init(dv, keyColumn, valueColumn);
            dv.ListChanged += new ListChangedEventHandler(list_Changed);
        }
        private void Init(DataView dv, string keyColumn, string valueColumn)
        {
            // store member values
            _dv = dv;
            _keyColumn = keyColumn;
            _valueColumn = valueColumn;

            // (re)build list
            _ht = new Hashtable();
            _keys = new ArrayList();
            _values = new ArrayList();
            for (int index = 0; index < dv.Count; index++)
            {
                object key = dv[index][keyColumn];
                object value = dv[index][valueColumn];
                _ht.Add(key, value);
                _keys.Add(key);
                _values.Add(value);
            }
        }
        private void list_Changed(object sender, ListChangedEventArgs e)
        {
            Init(_dv, _keyColumn, _valueColumn);
        }

        // ** IDictionary
        object IDictionary.this[object key]
        {
            get { return _ht[key]; }
            set { throw new NotImplementedException(); }
        }
        bool IDictionary.IsFixedSize { get { return true; } }
        bool IDictionary.IsReadOnly { get { return true; } }
        ICollection IDictionary.Keys { get { return _keys; } }
        ICollection IDictionary.Values { get { return _values; } }
        void IDictionary.Add(object key, object value) { throw new NotImplementedException(); }
        void IDictionary.Clear() { throw new NotImplementedException(); }
        bool IDictionary.Contains(object key) { return _ht.Contains(key); }
        void IDictionary.Remove(object key) { throw new NotImplementedException(); }
        IDictionaryEnumerator IDictionary.GetEnumerator() { throw new NotImplementedException(); }

        // ** ICollection
        int ICollection.Count { get { return _ht.Count; } }
        bool ICollection.IsSynchronized { get { return _ht.IsSynchronized; } }
        object ICollection.SyncRoot { get { return _ht.SyncRoot; } }
        void ICollection.CopyTo(System.Array arr, int i) { throw new NotImplementedException(); }

        // ** IEnumerable
        IEnumerator IEnumerable.GetEnumerator() { return _keys.GetEnumerator(); }
    }
}
