using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using DiaConst;
using Lib.Domain;

public class DIAE_script_msgSQLRepository
{
	private static readonly string connString = DaoConst.ConnString;

	public static IEnumerable<DIAE_script_msg> GetByTids(string tids)
	{
		if (string.IsNullOrEmpty(tids))
		{
			return null;
		}
		IEnumerable<DIAE_script_msg> enumerable = null;
		try
		{
			string queryString = $"select tid, msg, ts from DIAE_script_msg where status = 1 and tid in ({tids})";
			return ADODB_MSSQL.GetDataWithParameters(connString, queryString, new Dictionary<string, string>()).AsEnumerable().Select((Func<DataRow, DIAE_script_msg>)((DataRow row) => new DIAE_script_msg
			{
				tid = row.Field<int>("tid"),
				msg = row.Field<string>("msg"),
				ts = row.Field<DateTime>("ts").ToUniversalTime()
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static DIAE_script_msg GetObject(int pTid)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		string pError = "";
		string text = "Select tid,msg,ts ,status From DIAE_script_msg";
		text += " Where tid ={0}"; // @audit-info SQL注入潜在,但参数为整形，无隐患
		DataTable dataTable = ADODBInterface.OpenDataTable(connString, string.Format(text, pTid), out pError);
		DIAE_script_msg result = new DIAE_script_msg();
		if (dataTable.Rows.Count > 0)
		{
			result = dataTable.AsEnumerable().Select((Func<DataRow, DIAE_script_msg>)((DataRow a) => new DIAE_script_msg
			{
				msg = a.Field<string>("msg"),
				tid = a.Field<int>("tid"),
				ts = a.Field<DateTime>("ts"),
				status = a.Field<byte>("status")
			})).FirstOrDefault();
		}
		return result;
	}
}
