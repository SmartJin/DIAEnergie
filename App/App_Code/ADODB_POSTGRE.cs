using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Reflection;
using Lib.Domain.ViewModels.QbeModels;
using Npgsql;

public class ADODB_POSTGRE
{
	public static int ExcuteSQL(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		NpgsqlConnection val = DBConn(ConnectionString);
		NpgsqlCommand val2 = new NpgsqlCommand(strSQL, val);
		((DbCommand)(object)val2).CommandTimeout = 600000;
		((DbConnection)(object)val2.Connection).Open();
		int result;
		try
		{
			result = ((DbCommand)(object)val2).ExecuteNonQuery();
			((DbConnection)(object)val2.Connection).Close();
			((DbConnection)(object)val).Close();
		}
		catch (Exception ex)
		{
			result = -999;
			((DbConnection)(object)val2.Connection).Close();
			if (((DbConnection)(object)val).State == ConnectionState.Open)
			{
				((DbConnection)(object)val).Close();
			}
			Common.writeLog("ExcuteSQL", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(NpgsqlException) == ex.GetType())
				{
					throw (NpgsqlException)ex;
				}
				throw ex;
			}
		}
		return result;
	}

	public static int ExcuteSQL(string ConnectionString, string strSQL, out string strMessage, bool bRethrow = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		NpgsqlConnection val = DBConn(ConnectionString);
		NpgsqlCommand val2 = new NpgsqlCommand(strSQL, val);
		((DbCommand)(object)val2).CommandTimeout = 600000;
		((DbConnection)(object)val2.Connection).Open();
		int result;
		try
		{
			result = ((DbCommand)(object)val2).ExecuteNonQuery();
			((DbConnection)(object)val2.Connection).Close();
			((DbConnection)(object)val).Close();
			strMessage = "";
		}
		catch (Exception ex)
		{
			result = -999;
			((DbConnection)(object)val2.Connection).Close();
			if (((DbConnection)(object)val).State == ConnectionState.Open)
			{
				((DbConnection)(object)val).Close();
			}
			Common.writeLog("ExcuteSQL", strSQL + "-" + ex.Message);
			strMessage = strSQL + "-" + ex.Message;
			if (bRethrow)
			{
				if (typeof(NpgsqlException) == ex.GetType())
				{
					throw (NpgsqlException)ex;
				}
				throw ex;
			}
		}
		return result;
	}

	public static int ExecuteScalar(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		NpgsqlConnection val = DBConn(ConnectionString);
		NpgsqlCommand val2 = new NpgsqlCommand(strSQL, val);
		((DbCommand)(object)val2).CommandTimeout = 600000;
		((DbConnection)(object)val2.Connection).Open();
		int result;
		try
		{
			result = Convert.ToInt16(((DbCommand)(object)val2).ExecuteScalar());
			((DbConnection)(object)val2.Connection).Close();
			((DbConnection)(object)val).Close();
		}
		catch (Exception ex)
		{
			result = -999;
			((DbConnection)(object)val2.Connection).Close();
			if (((DbConnection)(object)val).State == ConnectionState.Open)
			{
				((DbConnection)(object)val).Close();
			}
			Common.writeLog("ExcuteSQL", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(NpgsqlException) == ex.GetType())
				{
					throw (NpgsqlException)ex;
				}
				throw ex;
			}
		}
		return result;
	}

	public static List<string> GetList(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		NpgsqlConnection val = DBConn(ConnectionString);
		if (((DbConnection)(object)val).State == ConnectionState.Closed)
		{
			((DbConnection)(object)val).Open();
		}
		NpgsqlCommand val2 = new NpgsqlCommand(strSQL, val);
		NpgsqlDataReader val3 = val2.ExecuteReader();
		try
		{
			if (((DbDataReader)(object)val3).Read())
			{
				for (int i = 0; i < ((DbDataReader)(object)val3).FieldCount; i++)
				{
					list.Add(((DbDataReader)(object)val3)[i].ToString().Trim());
				}
			}
			((DbDataReader)(object)val3).Close();
			((Component)(object)val2).Dispose();
			((DbConnection)(object)val).Close();
		}
		catch (Exception ex)
		{
			if (((DbConnection)(object)val).State == ConnectionState.Open)
			{
				((DbConnection)(object)val).Close();
			}
			Common.writeLog("GetList", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(NpgsqlException) == ex.GetType())
				{
					throw (NpgsqlException)ex;
				}
				throw ex;
			}
		}
		return list;
	}

	public static NpgsqlConnection DBConn(string ConnectionString)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		try
		{
			return new NpgsqlConnection(ConnectionString);
		}
		catch (Exception ex)
		{
			Common.writeLog("DBConn", ConnectionString + "-" + ex.Message);
			return null;
		}
	}

	public static string GetData(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		string result = "";
		NpgsqlConnection val = DBConn(ConnectionString);
		if (((DbConnection)(object)val).State == ConnectionState.Closed)
		{
			((DbConnection)(object)val).Open();
		}
		NpgsqlCommand val2 = new NpgsqlCommand(strSQL, val);
		((DbCommand)(object)val2).CommandTimeout = 600000;
		NpgsqlDataReader val3 = val2.ExecuteReader();
		try
		{
			if (((DbDataReader)(object)val3).Read())
			{
				result = ((DbDataReader)(object)val3)[0].ToString().Trim();
			}
			((DbDataReader)(object)val3).Close();
			((Component)(object)val2).Dispose();
			((DbConnection)(object)val).Close();
		}
		catch (Exception ex)
		{
			if (((DbConnection)(object)val).State == ConnectionState.Open)
			{
				((DbConnection)(object)val).Close();
			}
			Common.writeLog("GetData", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(NpgsqlException) == ex.GetType())
				{
					throw (NpgsqlException)ex;
				}
				throw ex;
			}
		}
		return result;
	}

	public static DataTable OpenDataTable(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		NpgsqlConnection val = DBConn(ConnectionString);
		DataTable dataTable = new DataTable();
		try
		{
			NpgsqlDataAdapter val2 = new NpgsqlDataAdapter(strSQL, val);
			((DbCommand)(object)val2.SelectCommand).CommandTimeout = 1200;
			((DbDataAdapter)val2).Fill(dataTable);
			((DbConnection)(object)val).Close();
		}
		catch (Exception ex)
		{
			if (((DbConnection)(object)val).State == ConnectionState.Open)
			{
				((DbConnection)(object)val).Close();
			}
			Common.writeLog("OpenDataTable", strSQL + "-" + ex.Message);
			if (bRethrow)
			{
				if (typeof(NpgsqlException) == ex.GetType())
				{
					throw (NpgsqlException)ex;
				}
				throw ex;
			}
		}
		return dataTable;
	}

	public static string ExecSP(string pConnStr, string pName, IList<DIAE_SeqQbeModel> pPara, out string pError, bool bRethrow = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		pError = "";
		string text = "";
		NpgsqlConnection val = DBConn(pConnStr);
		NpgsqlCommand val2 = new NpgsqlCommand(pName, val);
		try
		{
			((DbCommand)(object)val2).CommandType = CommandType.StoredProcedure;
			((DbParameterCollection)(object)val2.Parameters).Clear();
			NpgsqlParameter val3 = null;
			foreach (DIAE_SeqQbeModel item in pPara)
			{
				val3 = new NpgsqlParameter("@" + item.Para_Name, (object)item.Para_Type);
				if (item.Para_InOut == "In")
				{
					((DbParameter)(object)val3).Value = item.Para_Value;
					((DbParameter)(object)val3).Direction = ParameterDirection.Input;
				}
				else
				{
					((DbParameter)(object)val3).Value = text;
					((DbParameter)(object)val3).Direction = ParameterDirection.Output;
				}
				val2.Parameters.Add(val3);
			}
			try
			{
				((DbCommand)(object)val2).ExecuteNonQuery();
				((DbConnection)(object)val).Close();
			}
			catch (Exception ex)
			{
				pError = pName + ":" + ex.Message;
				if (((DbConnection)(object)val).State == ConnectionState.Open)
				{
					((DbConnection)(object)val).Close();
				}
				Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return text;
	}
}
