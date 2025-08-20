using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Text;
using Lib.Domain.ViewModels.QbeModels;

public class ADODB_MSSQL
{
	public static int ExecuteSqlWithParameters(string connString, string queryString, Dictionary<string, string> paraDict)
	{
		int result = 0;
		if (queryString.Contains("@") && paraDict.Count > 0)
		{
			using (SqlConnection sqlConnection = new SqlConnection(connString))
			{
				using SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
				sqlCommand.CommandTimeout = DiaAppConfMgr.Timeout;
				sqlConnection.Open();
				foreach (KeyValuePair<string, string> item in paraDict)
				{
					sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
				}
				return sqlCommand.ExecuteNonQuery();
			}
		}
		return result;
	}

	public static DataTable GetDataWithParameters(string connString, string queryString, Dictionary<string, string> paraDict)
	{
		DataTable dataTable = new DataTable();
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(connString);
			using SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
			sqlCommand.CommandTimeout = DiaAppConfMgr.Timeout;
			sqlConnection.Open();
			foreach (KeyValuePair<string, string> item in paraDict)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, "GetDataWithParameters--" + ex.Message);
			throw ex;
		}
	}

	public static int ExcuteSQL(string pConnStr, string pSql, out string pError, bool bRethrow = false)
	{
		pError = "";
		StringBuilder stringBuilder = new StringBuilder();
		SqlConnection sqlConnection = DBConn(pConnStr, out pError);
		SqlCommand sqlCommand = new SqlCommand(pSql, sqlConnection);
		try
		{
			sqlCommand.CommandTimeout = DiaAppConfMgr.Timeout;
		}
		catch (Exception ex)
		{
			stringBuilder.Append("CmdTimeOut--" + ex.Message);
			Common.writeLog(MethodBase.GetCurrentMethod().Name, "CmdTimeOut--" + ex.Message);
		}
		int result = 0;
		sqlCommand.Connection.Open();
		try
		{
			result = sqlCommand.ExecuteNonQuery();
			sqlCommand.Connection.Close();
			sqlConnection.Close();
			pError = "";
		}
		catch (Exception ex2)
		{
			result = -999;
			sqlCommand.Connection.Close();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			pError = pSql + ":" + ex2.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				if (typeof(SqlException) == ex2.GetType())
				{
					throw (SqlException)ex2;
				}
				throw ex2;
			}
		}
		finally
		{
			sqlCommand?.Dispose();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
		if (stringBuilder.Length > 0)
		{
			pError += stringBuilder.ToString();
		}
		return result;
	}

	public static List<string> GetList(string pConnStr, string pSql, out string pError, bool bRethrow = false)
	{
		List<string> list = new List<string>();
		pError = "";
		StringBuilder stringBuilder = new StringBuilder();
		SqlConnection sqlConnection = DBConn(pConnStr, out pError);
		if (sqlConnection.State == ConnectionState.Closed)
		{
			sqlConnection.Open();
		}
		SqlCommand sqlCommand = new SqlCommand(pSql, sqlConnection);
		try
		{
			sqlCommand.CommandTimeout = DiaAppConfMgr.Timeout;
		}
		catch (Exception ex)
		{
			stringBuilder.Append("CmdTimeOut--" + ex.Message);
			Common.writeLog(MethodBase.GetCurrentMethod().Name, "CmdTimeOut--" + ex.Message);
		}
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		try
		{
			if (sqlDataReader.Read())
			{
				for (int i = 0; i < sqlDataReader.FieldCount; i++)
				{
					list.Add(sqlDataReader[i].ToString().Trim());
				}
			}
			sqlDataReader.Close();
			sqlCommand.Dispose();
			sqlConnection.Close();
		}
		catch (Exception ex2)
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			pError = pSql + "--" + ex2.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				if (typeof(SqlException) == ex2.GetType())
				{
					throw (SqlException)ex2;
				}
				throw ex2;
			}
		}
		finally
		{
			sqlCommand?.Dispose();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
		if (stringBuilder.Length > 0)
		{
			pError += stringBuilder.ToString();
		}
		return list;
	}

	public static SqlConnection DBConn(string pConnStr, out string pError, bool bRethrow = false)
	{
		SqlConnection result = null;
		pError = "";
		try
		{
			result = new SqlConnection(pConnStr);
		}
		catch (Exception ex)
		{
			pError = MethodBase.GetCurrentMethod().Name + ":" + ex.Message;
			if (bRethrow)
			{
				if (typeof(SqlException) == ex.GetType())
				{
					throw (SqlException)ex;
				}
				throw ex;
			}
		}
		return result;
	}

	public static string GetData(string pConnStr, string pSql, out string pError, bool bRethrow = false)
	{
		string result = "";
		pError = "";
		StringBuilder stringBuilder = new StringBuilder();
		SqlConnection sqlConnection = DBConn(pConnStr, out pError);
		if (sqlConnection.State == ConnectionState.Closed)
		{
			sqlConnection.Open();
		}
		SqlCommand sqlCommand = new SqlCommand(pSql, sqlConnection);
		try
		{
			sqlCommand.CommandTimeout = DiaAppConfMgr.Timeout;
		}
		catch (Exception ex)
		{
			stringBuilder.Append("CmdTimeOut--" + ex.Message);
			Common.writeLog(MethodBase.GetCurrentMethod().Name, "CmdTimeOut--" + ex.Message);
		}
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		try
		{
			if (sqlDataReader.Read())
			{
				result = sqlDataReader[0].ToString().Trim();
			}
			sqlDataReader.Close();
			sqlCommand.Dispose();
			sqlConnection.Close();
		}
		catch (Exception ex2)
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			pError = pSql + "--" + ex2.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				if (typeof(SqlException) == ex2.GetType())
				{
					throw (SqlException)ex2;
				}
				throw ex2;
			}
		}
		finally
		{
			sqlDataReader?.Dispose();
			sqlCommand?.Dispose();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
		if (stringBuilder.Length > 0)
		{
			pError += stringBuilder.ToString();
		}
		return result;
	}

	public static DataTable OpenDataTable(string pConnStr, string pSql, out string pError, bool bRethrow = false)
	{
		pError = "";
		SqlConnection sqlConnection = DBConn(pConnStr, out pError);
		StringBuilder stringBuilder = new StringBuilder();
		SqlDataAdapter sqlDataAdapter = null;
		DataTable dataTable = new DataTable();
		int commandTimeout = 0;
		try
		{
			commandTimeout = DiaAppConfMgr.Timeout;
		}
		catch (Exception ex)
		{
			stringBuilder.Append("CmdTimeOut--" + ex.Message);
			Common.writeLog(MethodBase.GetCurrentMethod().Name, "CmdTimeOut--" + ex.Message);
		}
		try
		{
			sqlDataAdapter = new SqlDataAdapter(pSql, sqlConnection);
			sqlDataAdapter.SelectCommand.CommandTimeout = commandTimeout;
			sqlDataAdapter.Fill(dataTable);
			sqlConnection.Close();
		}
		catch (Exception ex2)
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			pError = pSql + "--" + ex2.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				if (typeof(SqlException) == ex2.GetType())
				{
					throw (SqlException)ex2;
				}
				throw ex2;
			}
		}
		finally
		{
			sqlDataAdapter?.Dispose();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
		if (stringBuilder.Length > 0)
		{
			pError += stringBuilder.ToString();
		}
		return dataTable;
	}

	public static object SPObject(string pType)
	{
		object result = null;
		if (!(pType == "Int"))
		{
			if (pType == "Varchar")
			{
				result = SqlDbType.VarChar;
			}
		}
		else
		{
			result = SqlDbType.Int;
		}
		return result;
	}

	public static string ExecSP(string pConnStr, string pName, IList<DIAE_SeqQbeModel> pPara, out string pError, bool bRethrow = false)
	{
		pError = "";
		string result = "";
		SqlConnection sqlConnection = DBConn(pConnStr, out pError);
		int commandTimeout = 60000;
		try
		{
			commandTimeout = DiaAppConfMgr.Timeout;
		}
		catch (Exception ex)
		{
			pError = "CmdTimeOut--" + ex.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
		}
		using (SqlCommand sqlCommand = new SqlCommand(pName, sqlConnection))
		{
			sqlConnection.Open();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandTimeout = commandTimeout;
			sqlCommand.Parameters.Clear();
			SqlParameter sqlParameter = null;
			foreach (DIAE_SeqQbeModel item in pPara)
			{
				object value = SPObject(item.Para_Type);
				sqlParameter = new SqlParameter("@" + item.Para_Name, value);
				sqlParameter.Size = item.Para_Size;
				sqlParameter.Value = item.Para_Value;
				if (item.Para_InOut == "In")
				{
					sqlParameter.Direction = ParameterDirection.Input;
				}
				else
				{
					sqlParameter.Direction = ParameterDirection.Output;
				}
				sqlCommand.Parameters.Add(sqlParameter);
			}
			try
			{
				IDataReader dataReader = sqlCommand.ExecuteReader();
				while (dataReader.Read())
				{
				}
				for (int i = 0; i <= sqlCommand.Parameters.Count - 1; i++)
				{
					if (sqlCommand.Parameters[i].Direction == ParameterDirection.Output)
					{
						result = (string)sqlCommand.Parameters[i].Value;
					}
				}
				sqlConnection.Close();
			}
			catch (Exception ex2)
			{
				pError = pName + ":" + ex2.Message;
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
				if (bRethrow)
				{
					if (typeof(SqlException) == ex2.GetType())
					{
						throw (SqlException)ex2;
					}
					throw ex2;
				}
			}
		}
		return result;
	}
}
