using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using Npgsql;

public class ADODB_Common
{
	private static string DBType = DataHandlerCommon.GetDBType();

	public static int ExcuteSQL(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_0046: Expected O, but got Unknown
		int result = 0;
		try
		{
			result = ((DBType == "MSSQL") ? ADODB.ExcuteSQL(ConnectionString, strSQL, bRethrow) : ((!(DBType == "PostgreSQL")) ? ADODB_POSTGRE.ExcuteSQL(ConnectionString, strSQL, bRethrow) : ADODB_POSTGRE.ExcuteSQL(ConnectionString, strSQL, bRethrow)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (OleDbException ex3)
		{
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			if (bRethrow)
			{
				throw ex4;
			}
		}
		return result;
	}

	public static int ExecuteScalar(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_0046: Expected O, but got Unknown
		int num = 0;
		try
		{
			num = ((DBType == "MSSQL") ? ADODB.ExecuteScalar(ConnectionString, strSQL, bRethrow) : ((!(DBType == "PostgreSQL")) ? ADODB_POSTGRE.ExecuteScalar(ConnectionString, strSQL, bRethrow) : ADODB_POSTGRE.ExecuteScalar(ConnectionString, strSQL, bRethrow)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (OleDbException ex3)
		{
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			if (bRethrow)
			{
				throw ex4;
			}
		}
		if (num <= 0)
		{
			throw new Exception("SQL ExecuteScalar faild.\n" + strSQL);
		}
		return num;
	}

	public static int ExcuteSQL(string ConnectionString, string strSQL, out string strMessage, bool bRethrow = false)
	{
		//IL_0049: Expected O, but got Unknown
		int result = 0;
		try
		{
			result = ((DBType == "MSSQL") ? ADODB.ExcuteSQL(ConnectionString, strSQL, out strMessage, bRethrow) : ((!(DBType == "PostgreSQL")) ? ADODB_POSTGRE.ExcuteSQL(ConnectionString, strSQL, out strMessage, bRethrow) : ADODB_POSTGRE.ExcuteSQL(ConnectionString, strSQL, out strMessage, bRethrow)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			strMessage = strSQL + "-" + ((Exception)(object)ex2).Message;
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (OleDbException ex3)
		{
			strMessage = strSQL + "-" + ex3.Message;
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			strMessage = ex4.Message;
			if (bRethrow)
			{
				throw ex4;
			}
		}
		return result;
	}

	public static List<string> GetList(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_004a: Expected O, but got Unknown
		List<string> result = new List<string>();
		try
		{
			result = ((DBType == "MSSQL") ? ADODB.GetList(ConnectionString, strSQL, bRethrow) : ((!(DBType == "PostgreSQL")) ? ADODB_POSTGRE.GetList(ConnectionString, strSQL, bRethrow) : ADODB_POSTGRE.GetList(ConnectionString, strSQL, bRethrow)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (OleDbException ex3)
		{
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			if (bRethrow)
			{
				throw ex4;
			}
		}
		return result;
	}

	public static string GetData(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_004a: Expected O, but got Unknown
		string result = "";
		try
		{
			result = ((DBType == "MSSQL") ? ADODB.GetData(ConnectionString, strSQL, bRethrow) : ((!(DBType == "PostgreSQL")) ? ADODB_POSTGRE.GetData(ConnectionString, strSQL, bRethrow) : ADODB_POSTGRE.GetData(ConnectionString, strSQL, bRethrow)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (OleDbException ex3)
		{
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			if (bRethrow)
			{
				throw ex4;
			}
		}
		return result;
	}

	public static DataTable OpenDataTable(string ConnectionString, string strSQL, bool bRethrow = false)
	{
		//IL_004a: Expected O, but got Unknown
		DataTable result = new DataTable();
		try
		{
			result = ((DBType == "MSSQL") ? ADODB.OpenDataTable(ConnectionString, strSQL, bRethrow) : ((!(DBType == "PostgreSQL")) ? ADODB_POSTGRE.OpenDataTable(ConnectionString, strSQL, bRethrow) : ADODB_POSTGRE.OpenDataTable(ConnectionString, strSQL, bRethrow)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (OleDbException ex3)
		{
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			if (bRethrow)
			{
				throw ex4;
			}
		}
		return result;
	}
}
