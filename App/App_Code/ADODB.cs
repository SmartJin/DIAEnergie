using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Text;
using DiaBespokeException;

public class ADODB
{
	public static int ExcuteSQL(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		OleDbConnection oleDbConnection = DBConn(ConnectionString);
		OleDbCommand oleDbCommand = new OleDbCommand(strSQL, oleDbConnection);
		oleDbCommand.CommandTimeout = DiaAppConfMgr.Timeout;
		oleDbCommand.Connection.Open();
		int result;
		try
		{
			result = oleDbCommand.ExecuteNonQuery();
			oleDbCommand.Connection.Close();
			oleDbConnection.Close();
		}
		catch (Exception ex)
		{
			result = -999;
			oleDbCommand.Connection.Close();
			if (oleDbConnection.State == ConnectionState.Open)
			{
				oleDbConnection.Close();
			}
			Common.writeLog("ExcuteSQL", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(OleDbException) == ex.GetType())
				{
					OleDbException ex2 = (OleDbException)ex;
					throw new DiaException(strSQL, ex2);
				}
				throw;
			}
		}
		return result;
	}

	public static int ExecuteScalar(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		OleDbConnection oleDbConnection = DBConn(ConnectionString);
		OleDbCommand oleDbCommand = new OleDbCommand(strSQL, oleDbConnection);
		oleDbCommand.CommandTimeout = DiaAppConfMgr.Timeout;
		oleDbCommand.Connection.Open();
		int result;
		try
		{
			result = Convert.ToInt16(oleDbCommand.ExecuteScalar());
			oleDbCommand.Connection.Close();
			oleDbConnection.Close();
		}
		catch (Exception ex)
		{
			result = -999;
			oleDbCommand.Connection.Close();
			if (oleDbConnection.State == ConnectionState.Open)
			{
				oleDbConnection.Close();
			}
			Common.writeLog("ExcuteSQL", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(OleDbException) == ex.GetType())
				{
					OleDbException ex2 = (OleDbException)ex;
					throw new DiaException(strSQL, ex2);
				}
				throw;
			}
		}
		return result;
	}

	public static int ExcuteSQL(string ConnectionString, string strSQL, out string strMessage, bool bRethrow = false)
	{
		OleDbConnection oleDbConnection = DBConn(ConnectionString);
		OleDbCommand oleDbCommand = new OleDbCommand(strSQL, oleDbConnection);
		oleDbCommand.CommandTimeout = DiaAppConfMgr.Timeout;
		oleDbCommand.Connection.Open();
		int result;
		try
		{
			result = oleDbCommand.ExecuteNonQuery();
			oleDbCommand.Connection.Close();
			oleDbConnection.Close();
			strMessage = "";
		}
		catch (Exception ex)
		{
			result = -999;
			oleDbCommand.Connection.Close();
			if (oleDbConnection.State == ConnectionState.Open)
			{
				oleDbConnection.Close();
			}
			Common.writeLog("ExcuteSQL", strSQL + "-" + ex.Message);
			strMessage = strSQL + "-" + ex.Message;
			if (bRethrow)
			{
				if (typeof(OleDbException) == ex.GetType())
				{
					OleDbException ex2 = (OleDbException)ex;
					throw new DiaException(strSQL, ex2);
				}
				throw;
			}
		}
		return result;
	}

	public static List<string> GetList(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		List<string> list = new List<string>();
		OleDbConnection oleDbConnection = DBConn(ConnectionString);
		if (oleDbConnection.State == ConnectionState.Closed)
		{
			oleDbConnection.Open();
		}
		OleDbCommand oleDbCommand = new OleDbCommand(strSQL, oleDbConnection);
		oleDbCommand.CommandTimeout = DiaAppConfMgr.Timeout;
		OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
		try
		{
			if (oleDbDataReader.Read())
			{
				for (int i = 0; i < oleDbDataReader.FieldCount; i++)
				{
					list.Add(oleDbDataReader[i].ToString().Trim());
				}
			}
			oleDbDataReader.Close();
			oleDbCommand.Dispose();
			oleDbConnection.Close();
		}
		catch (Exception ex)
		{
			if (oleDbConnection.State == ConnectionState.Open)
			{
				oleDbConnection.Close();
			}
			Common.writeLog("GetList", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(OleDbException) == ex.GetType())
				{
					OleDbException ex2 = (OleDbException)ex;
					throw new DiaException(strSQL, ex2);
				}
				throw;
			}
		}
		return list;
	}

	public static OleDbConnection DBConn(string ConnectionString)
	{
		return new OleDbConnection(ConnectionString);
	}

	public static string GetData(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		string result = "";
		OleDbConnection oleDbConnection = DBConn(ConnectionString);
		try
		{
			if (oleDbConnection.State == ConnectionState.Closed)
			{
				oleDbConnection.Open();
			}
			OleDbCommand obj = new OleDbCommand(strSQL.Replace("limit 1", "").Replace("LIMIT 1", ""), oleDbConnection)
			{
				CommandTimeout = DiaAppConfMgr.Timeout
			};
			OleDbDataReader oleDbDataReader = obj.ExecuteReader();
			if (oleDbDataReader.Read())
			{
				result = oleDbDataReader[0].ToString().Trim();
			}
			oleDbDataReader.Close();
			obj.Dispose();
			oleDbConnection.Close();
		}
		catch (Exception ex)
		{
			if (oleDbConnection.State == ConnectionState.Open)
			{
				oleDbConnection.Close();
			}
			Common.writeLog("GetData", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(OleDbException) == ex.GetType())
				{
					OleDbException ex2 = (OleDbException)ex;
					throw new DiaException(strSQL, ex2);
				}
				throw;
			}
		}
		return result;
	}

	public static DataTable OpenDataTable(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		strSQL = strSQL.Replace("limit 1", "").Replace("LIMIT 1", "");
		OleDbConnection oleDbConnection = DBConn(ConnectionString);
		DataTable dataTable = new DataTable();
		if (oleDbConnection.State == ConnectionState.Closed)
		{
			oleDbConnection.Open();
		}
		try
		{
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(strSQL, oleDbConnection);
			oleDbDataAdapter.SelectCommand.CommandTimeout = DiaAppConfMgr.Timeout;
			oleDbDataAdapter.Fill(dataTable);
			oleDbConnection.Close();
		}
		catch (Exception ex)
		{
			if (oleDbConnection.State == ConnectionState.Open)
			{
				oleDbConnection.Close();
			}
			Common.writeLog("OpenDataTable", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(OleDbException) == ex.GetType())
				{
					OleDbException ex2 = (OleDbException)ex;
					throw new DiaException(strSQL, ex2);
				}
				throw;
			}
		}
		return dataTable;
	}

	public static void ExcuteCmds(string ConnectionString, StringBuilder sb)
	{
		using SqlConnection sqlConnection = new SqlConnection(ConnectionString);
		sqlConnection.Open();
		SqlCommand sqlCommand = new SqlCommand(sb.ToString(), sqlConnection);
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.ReadUncommitted);
		sqlCommand.CommandTimeout = DiaAppConfMgr.Timeout;
		sqlCommand.Transaction = sqlTransaction;
		try
		{
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			if (typeof(SqlException) == ex.GetType())
			{
				SqlException ex2 = (SqlException)ex;
				throw new DiaException(sb.ToString(), ex2);
			}
			throw;
		}
		finally
		{
			sqlTransaction.Dispose();
			sqlCommand.Dispose();
		}
	}
}
