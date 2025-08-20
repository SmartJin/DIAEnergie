using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using Lib.Domain.ViewModels.QbeModels;
using Npgsql;

public class ADODBInterface
{
	public static int ExcuteSQL(string pConnStr, string pSql, out string pError, string pDataBase = "MSSQL", bool bRethrow = false)
	{
		//IL_004b: Expected O, but got Unknown
		int result = 0;
		pError = "";
		try
		{
			result = ((pDataBase == "MSSQL") ? ADODB_MSSQL.ExcuteSQL(pConnStr, pSql, out pError) : ((!(pDataBase == "PostgreSQL")) ? ADODB_POSTGRE.ExcuteSQL(pConnStr, pSql, out pError) : ADODB_POSTGRE.ExcuteSQL(pConnStr, pSql, out pError)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			pError = pError + pSql + "-" + ((Exception)(object)ex2).Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (SqlException ex3)
		{
			pError = pError + pSql + "-" + ex3.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			pError += ex4.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex4;
			}
		}
		return result;
	}

	public static List<string> GetList(string pConnStr, string pSql, out string pError, string pDataBase = "MSSQL", bool bRethrow = false)
	{
		//IL_004f: Expected O, but got Unknown
		List<string> result = new List<string>();
		pError = "";
		try
		{
			result = ((pDataBase == "MSSQL") ? ADODB_MSSQL.GetList(pConnStr, pSql, out pError) : ((!(pDataBase == "PostgreSQL")) ? ADODB_MSSQL.GetList(pConnStr, pSql, out pError) : ADODB_MSSQL.GetList(pConnStr, pSql, out pError)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			pError = pError + pSql + "-" + ((Exception)(object)ex2).Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (SqlException ex3)
		{
			pError = pError + pSql + "-" + ex3.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			pError += ex4.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex4;
			}
		}
		return result;
	}

	public static string GetData(string pConnStr, string pSql, out string pError, string DBType = "MSSQL", bool bRethrow = false)
	{
		//IL_004f: Expected O, but got Unknown
		string result = "";
		pError = "";
		try
		{
			result = ((DBType == "MSSQL") ? ADODB_MSSQL.GetData(pConnStr, pSql, out pError) : ((!(DBType == "PostgreSQL")) ? ADODB_MSSQL.GetData(pConnStr, pSql, out pError) : ADODB_MSSQL.GetData(pConnStr, pSql, out pError)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			pError = pError + pSql + "-" + ((Exception)(object)ex2).Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (SqlException ex3)
		{
			pError = pError + pSql + "-" + ex3.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			pError += ex4.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex4;
			}
		}
		return result;
	}

	public static DataTable OpenDataTable(string pConnStr, string pSql, out string pError, string pDataBase = "MSSQL", bool bRethrow = false)
	{
		//IL_004d: Expected O, but got Unknown
		DataTable result = new DataTable();
		pError = "";
		try
		{
			result = ((pDataBase == "MSSQL") ? ADODB_MSSQL.OpenDataTable(pConnStr, pSql, out pError) : ((!(pDataBase == "PostgreSQL")) ? ADODB_POSTGRE.OpenDataTable(pConnStr, pSql) : ADODB_POSTGRE.OpenDataTable(pConnStr, pSql)));
		}
		catch (NpgsqlException ex)
		{
			NpgsqlException ex2 = ex;
			pError = pError + pSql + "-" + ((Exception)(object)ex2).Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex2;
			}
		}
		catch (SqlException ex3)
		{
			pError = pError + pSql + "-" + ex3.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex3;
			}
		}
		catch (Exception ex4)
		{
			pError += ex4.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
			if (bRethrow)
			{
				throw ex4;
			}
		}
		return result;
	}

	public static string ExecSP(string pConnStr, string pName, IList<DIAE_SeqQbeModel> pPara, out string pError, string pDataBase = "MSSQL", bool bRethrow = false)
	{
		pError = "";
		string text = "";
		if (pDataBase == "MSSQL")
		{
			return ADODB_MSSQL.ExecSP(pConnStr, pName, pPara, out pError);
		}
		return ADODB_POSTGRE.ExecSP(pConnStr, pName, pPara, out pError);
	}

	public static int ExecuteSqlWithParameters(string pConnStr, string pSql, Dictionary<string, string> pParaDict, string pDataBase = "MSSQL", bool bRethrow = false)
	{
		int result = 0;
		if (pDataBase == "MSSQL")
		{
			result = ADODB_MSSQL.ExecuteSqlWithParameters(pConnStr, pSql, pParaDict);
		}
		return result;
	}
}
