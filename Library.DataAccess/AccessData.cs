using System;
using System.Collections;
using System.Data;
using System.Data.OleDb;
namespace Library.DataAccess
{
    [Serializable]
    class AccessData : Data, IData
    {
        #region Variables

        private OleDbConnection objConnection = null;
        private OleDbCommand objCommand = null;
        private OleDbTransaction objTransaction = null;

        #endregion

        #region Properties

        IDbConnection IData.IConnection
        {
            get { return objConnection; }
            set { objConnection = (OleDbConnection)value; }
        }

        IDbTransaction IData.ITransaction
        {
            get { return objTransaction; }
            set { objTransaction = (OleDbTransaction)value; }
        }

        IDbCommand IData.ICommand
        {
            get { return objCommand; }
            set { objCommand = (OleDbCommand)value; }
        }

        #endregion

        #region Constructors

        public AccessData()
        {

        }

        public AccessData(String strConnect)
        {
            this.strConnect = strConnect;
        }

        ~AccessData()
        {
            // Nếu còn kết nối thì ngắt kết nối
            if (IsConnected())
                Disconnect();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        #endregion

        #region Connect Functions

        public bool Connect()
        {
            if (IsConnected())
                return true;

            if (objConnection == null)
                objConnection = new OleDbConnection(Decrypt(strConnect));

            objConnection.Open();

            return true;
        }

        public bool Disconnect()
        {
            try
            {
                if (this.objCommand != null)
                    this.objCommand.Dispose();
                objConnection.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool IsConnected()
        {
            if (objConnection == null || objConnection.State != System.Data.ConnectionState.Open)
                return false;
            return true;
        }

        #endregion

        #region Private functions

        /// <summary>
        /// Contructing IDbCommand follow DataBase
        /// </summary>
        /// <param name="strSQL"></param>
        /// <returns></returns>
        private OleDbCommand SetCommand(String strSQL)
        {
            if (objTransaction == null)
                objCommand = new OleDbCommand(strSQL, objConnection);
            else
            {
                //objCommand = new OracleCommand(strSQL, objConnection);
                objCommand = new OleDbCommand(strSQL, objConnection, objTransaction);
            }

            return objCommand;
        }

        /// <summary>
        /// Contructing IDataAdapter follow DataBase
        /// </summary>
        /// <param name="strSQL"></param>
        /// <returns></returns>
        private OleDbDataAdapter SetDataAdapter(String strSQL)
        {
            return new OleDbDataAdapter(strSQL, objConnection);
        }

        /// <summary>
        /// Contructing IDataAdapter follow DataBase
        /// </summary>
        /// <param name="iCmd"></param>
        /// <returns></returns>
        private OleDbDataAdapter SetDataAdapter(OleDbCommand objCommand)
        {
            return new OleDbDataAdapter(objCommand);
        }

        /// <summary>
        /// Convert Data Type to OracleDataType
        /// </summary>
        /// <param name="enDataType"></param>
        /// <returns></returns>
        private OleDbType GetOleDBDataType(Globals.DATATYPE enDataType)
        {
            OleDbType enResult = OleDbType.Integer;

            switch (enDataType)
            {
                case Globals.DATATYPE.NUMBER: enResult = OleDbType.Integer;
                    break;
                case Globals.DATATYPE.CHAR: enResult = OleDbType.Char;
                    break;
                case Globals.DATATYPE.VARCHAR: enResult = OleDbType.VarChar;
                    break;
                case Globals.DATATYPE.NVARCHAR: enResult = OleDbType.VarWChar;
                    break;
                case Globals.DATATYPE.NTEXT: enResult = OleDbType.LongVarWChar;
                    break;
                case Globals.DATATYPE.BINARY: enResult = OleDbType.Binary;
                    break;
                case Globals.DATATYPE.BLOB: enResult = OleDbType.LongVarBinary;
                    break;
                case Globals.DATATYPE.CLOB: enResult = OleDbType.LongVarChar;
                    break;
                case Globals.DATATYPE.NCLOB: enResult = OleDbType.LongVarWChar;
                    break;
                default:
                    break;
            }

            return enResult;
        }

        #endregion

        #region Transaction Functions

        public void BeginTransaction()
        {
            if (!IsConnected())
                Connect();

            this.objTransaction = objConnection.BeginTransaction();
        }

        public void CommitTransaction()
        {
            if (objTransaction != null)
                objTransaction.Commit();
        }

        public void RollBackTransaction()
        {
            if (objTransaction != null)
            {
                objTransaction.Rollback();
                objTransaction = null;
            }
        }

        #endregion

        #region Execute Text Queries

        public IDataReader ExecQueryToDataReader(String strSQL)
        {
            return SetCommand(strSQL).ExecuteReader();
        }

        public Hashtable ExecQueryToHashtable(String strSQL)
        {
            IDataReader drReader = ExecQueryToDataReader(strSQL);

            Hashtable hstbItem = Globals.ConvertHashTable(drReader);

            drReader.Close();

            return hstbItem;
        }

        public ArrayList ExecQueryToArrayList(String strSQL)
        {
            IDataReader drReader = ExecQueryToDataReader(strSQL);

            ArrayList arrLstResult = Globals.ConvertArrayList(drReader);

            drReader.Close();

            return arrLstResult;
        }

        public String ExecQueryToString(String strSQL)
        {
            Object objTemp = SetCommand(strSQL).ExecuteScalar();

            if (objTemp == null)
                return String.Empty;

            return objTemp.ToString().Trim();
        }

        public byte[] ExecQueryToBinary(String strSQL)
        {
            return (byte[])(SetCommand(strSQL).ExecuteScalar());
        }

        public void ExecUpdate(String strSQL)
        {
            SetCommand(strSQL).ExecuteNonQuery();
        }

        public void ExecUpdate(String strSQL, params IDataParameter[] objParameters)
        {
            SetCommand(strSQL);

            foreach (IDataParameter objPara in objParameters)
                objCommand.Parameters.Add(objPara);

            objCommand.ExecuteNonQuery();
        }

        public void ExecUpdate(String strSQL, ArrayList arrParameters)
        {
            SetCommand(strSQL);

            foreach (IDataParameter objPara in arrParameters)
                objCommand.Parameters.Add(objPara);

            objCommand.ExecuteNonQuery();
        }

        public IDataAdapter ExecQueryToDataAdapter(String strSQL)
        {
            return SetDataAdapter(strSQL);
        }

        public DataTable ExecQueryToDataTable(String strSQL)
        {
            DataSet dsResult = new DataSet();
            SetDataAdapter(strSQL).Fill(dsResult);
            return dsResult.Tables[0];
        }

        public DataSet ExecQueryToDataSet(String strSQL)
        {
            DataSet dsResult = new DataSet();
            SetDataAdapter(strSQL).Fill(dsResult);
            return dsResult;
        }

        #endregion

        #region Execute Stored Procedures

        public void CreateNewSqlText(String strSQL)
        {
            objCommand = SetCommand(strSQL);
            objCommand.CommandType = System.Data.CommandType.Text;
        }

        public void CreateNewStoredProcedure(String strStoreProName)
        {
            objCommand = SetCommand(strStoreProName);
            objCommand.CommandType = System.Data.CommandType.StoredProcedure;
        }

        public void CreateNewStoredProcedure(String strStoreProName, int intTimeOut)
        {
            objCommand = SetCommand(strStoreProName);
            objCommand.CommandTimeout = intTimeOut;
            objCommand.CommandType = System.Data.CommandType.StoredProcedure;
        }

        public void AddParameter(String strParameterName, object objValue)
        {
            //objCommand.Parameters.Add(strParameterName.Replace("@", "v_"), objValue);
        }

        public void AddParameter(String strParameterName, object objValue, Globals.DATATYPE enDataType)
        {
            OleDbParameter objPara = new OleDbParameter(strParameterName.Replace("@", "v_"), GetOleDBDataType(enDataType));
            objPara.Value = objValue;
            objCommand.Parameters.Add(objPara);
        }

        public void AddParameter(params object[] objArrParam)
        {
            for (int i = 0; i < objArrParam.Length / 2; i++)
                AddParameter(objArrParam[i * 2].ToString().Trim(), objArrParam[i * 2 + 1]);
        }

        public void AddParameter(Hashtable hstParameter)
        {
            IDictionaryEnumerator objDicEn = hstParameter.GetEnumerator();

            while (objDicEn.MoveNext())
            {
                AddParameter(objDicEn.Key.ToString(), objDicEn.Value);
            }
        }

        public IDataReader ExecStoreToDataReader()
        {
            return ExecStoreToDataReader(string.Empty);
        }

        public IDataReader ExecStoreToDataReader(String strOutParameter)
        {
            return objCommand.ExecuteReader();
        }

        public Hashtable ExecStoreToHashtable()
        {
            return ExecStoreToHashtable(string.Empty);
        }

        public Hashtable ExecStoreToHashtable(String strOutParameter)
        {
            return Globals.ConvertHashTable(objCommand.ExecuteReader());
        }

        public ArrayList ExecStoreToArrayList()
        {
            return ExecStoreToArrayList(string.Empty);
        }

        public ArrayList ExecStoreToArrayList(String strOutParameter)
        {
            return Globals.ConvertArrayList(objCommand.ExecuteReader());
        }

        public String ExecStoreToString()
        {
            return ExecStoreToString(string.Empty);
        }

        public String ExecStoreToString(String strOutParameter)
        {
            Object objTemp = objCommand.ExecuteScalar();

            if (objTemp == null)
                return string.Empty;

            return objTemp.ToString().Trim();
        }

        public byte[] ExecStoreToBinary()
        {
            return ExecStoreToBinary(string.Empty);
        }

        public byte[] ExecStoreToBinary(String strOutParameter)
        {
            return (byte[])objCommand.ExecuteScalar();
        }

        public int ExecNonQuery()
        {
            return objCommand.ExecuteNonQuery();
        }

        public IDataAdapter ExecStoreToDataAdapter()
        {
            return ExecStoreToDataAdapter(string.Empty);
        }

        public IDataAdapter ExecStoreToDataAdapter(String strOutParameter)
        {
            return SetDataAdapter(objCommand);
        }

        public DataTable ExecStoreToDataTable()
        {
            return ExecStoreToDataTable(string.Empty);
        }

        public DataTable ExecStoreToDataTable(String strOutParameter)
        {
            DataSet dsResult = new DataSet();
            SetDataAdapter(objCommand).Fill(dsResult);
            return dsResult.Tables[0];
        }

        public DataSet ExecStoreToDataSet()
        {
            return ExecStoreToDataSet(string.Empty);
        }

        public DataSet ExecStoreToDataSet(params String[] strOutParameter)
        {
            DataSet dsResult = new DataSet();
            SetDataAdapter(objCommand).Fill(dsResult);
            return dsResult;
        }

        public bool BulkCopy(DataTable dtb, string strTableName)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
