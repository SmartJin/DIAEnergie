using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;

public class DIAE_rltSQLRepository
{
	private const string FIELD_TID = "tid";

	private const string FIELD_KID = "kid";

	private const string FIELD_RESULT = "result";

	private const string FIELD_TS = "ts";

	private static readonly string connString = DaoConst.ConnString;

	private static readonly string gkid = DaoConst.KidValue;

	public static DIAE_rltMapModel GetObject(int tid)
	{
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = $"select * from DIAE_rlt where kid='{gkid}' and tid = {tid}";
		return SqlMapper.Query<DIAE_rltMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<DIAE_rltMapModel> GetByTids(string tids, string type)
	{
		string empty = string.Empty;
		empty = ((string.Compare(type, "rlt") != 0) ? $"select * from DIAE_rlt_h where  tid in ({tids})" : $"select * from DIAE_rlt where   tid in ({tids})");
		try
		{
			string pError;
			DataTable source = ADODBInterface.OpenDataTable(connString, empty, out pError);
			if (!string.IsNullOrEmpty(pError))
			{
				throw new Exception(pError);
			}
			return source.AsEnumerable().Select((Func<DataRow, DIAE_rltMapModel>)((DataRow row) => new DIAE_rltMapModel
			{
				kid = row.Field<string>("kid"),
				tid = row.Field<int>("tid"),
				result = row.Field<double?>("result"),
				ts = row.Field<DateTime>("ts").ToUniversalTime(),
				dispText = row.Field<double?>("result").ToString()
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}
}
