using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;

public class DIAE_tcvSQLRepository
{
	private static readonly string ConnString = DaoConst.ConnString;

	private static readonly string KidValue = DataHandlerDBCommon.GetDeviceID();

	private const string TidFieldName = "tid";

	private const string KidFieldName = "kid";

	private const string SnFieldName = "sn";

	private const string EidFieldName = "eid";

	private const string ValFieldName = "val";

	private const string MsgFieldName = "msg";

	private const string ImgFieldName = "img";

	private const string TpFieldName = "tp";

	private const string TsFieldName = "ts";

	private const string DelFieldName = "del";

	private const string TcvTableName = "DIAE_tcv";

	public static IEnumerable<DIAE_tcvMapModel> GetCollections(int tid)
	{
		string queryString = string.Format("\r\n            select {2}, {3}, {4}, {5}, {6}, {7}, {8}\r\n            from {9} \r\n            where del='0' and {0}=@{0} and {1}=@{1}", "tid", "kid", "sn", "eid", "tid", "val", "msg", "img", "tp", "DIAE_tcv");
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{
				string.Format("@{0}", "tid"),
				tid.ToString()
			},
			{
				string.Format("@{0}", "kid"),
				KidValue
			}
		};
		return ADODB_MSSQL.GetDataWithParameters(ConnString, queryString, paraDict).AsEnumerable().Select((Func<DataRow, DIAE_tcvMapModel>)((DataRow row) => new DIAE_tcvMapModel
		{
			sn = row.Field<int>("sn"),
			eid = row.Field<int>("eid"),
			tid = row.Field<int>("tid"),
			kid = KidValue,
			val = row.Field<string>("val"),
			msg = row.Field<string>("msg"),
			img = row.Field<byte[]>("img"),
			tp = row.Field<int>("tp")
		}));
	}

	public static void Create(DIAE_tcvMapModel tcv)
	{
		string queryString = string.Format("\r\n                insert into {0} ({1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}) \r\n                values (@{1}, @{2}, @{3}, @{4}, @{5}, @{6}, @{7}, @{8})", "DIAE_tcv", "tid", "eid", "tp", "val", "msg", "kid", "ts", "del");
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{
				string.Format("@{0}", "tid"),
				((DIAE_tcv)tcv).tid.ToString()
			},
			{
				string.Format("@{0}", "eid"),
				((DIAE_tcv)tcv).eid.ToString()
			},
			{
				string.Format("@{0}", "tp"),
				((DIAE_tcv)tcv).tp.ToString()
			},
			{
				string.Format("@{0}", "val"),
				((DIAE_tcv)tcv).val
			},
			{
				string.Format("@{0}", "msg"),
				((DIAE_tcv)tcv).msg
			},
			{
				string.Format("@{0}", "kid"),
				((DIAE_tcv)tcv).kid
			},
			{
				string.Format("@{0}", "ts"),
				$"{DateTime.Now:yyyy/MM/dd HH:mm:ss}"
			},
			{
				string.Format("@{0}", "del"),
				"0"
			}
		};
		ADODB_MSSQL.ExecuteSqlWithParameters(ConnString, queryString, paraDict);
	}

	public static void CreateWithTransaction(DIAE_tcvMapModel tcv, SqlConnection conn, SqlTransaction transaction)
	{
		SqlCommand sqlCommand = new SqlCommand(string.Format("\r\n                insert into {0} ({1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}) \r\n                values (@{1}, @{2}, @{3}, @{4}, @{5}, @{6}, @{7}, @{8})", "DIAE_tcv", "tid", "eid", "tp", "val", "msg", "kid", "ts", "del"), conn);
		sqlCommand.Parameters.AddWithValue(string.Format("@{0}", "tid"), ((DIAE_tcv)tcv).tid);
		sqlCommand.Parameters.AddWithValue(string.Format("@{0}", "eid"), ((DIAE_tcv)tcv).eid);
		sqlCommand.Parameters.AddWithValue(string.Format("@{0}", "tp"), ((DIAE_tcv)tcv).tp);
		sqlCommand.Parameters.AddWithValue(string.Format("@{0}", "val"), ((DIAE_tcv)tcv).val);
		sqlCommand.Parameters.AddWithValue(string.Format("@{0}", "msg"), ((DIAE_tcv)tcv).msg);
		sqlCommand.Parameters.AddWithValue(string.Format("@{0}", "kid"), ((DIAE_tcv)tcv).kid);
		sqlCommand.Parameters.AddWithValue(string.Format("@{0}", "ts"), $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
		sqlCommand.Parameters.AddWithValue(string.Format("@{0}", "del"), "0");
		sqlCommand.Transaction = transaction;
		sqlCommand.ExecuteNonQuery();
	}

	public static int Delete(int tid)
	{
		string queryString = string.Format("\r\n            update {0} \r\n            set del='1' \r\n            where {1}=@{1}", "DIAE_tcv", "tid");
		Dictionary<string, string> paraDict = new Dictionary<string, string> { 
		{
			string.Format("@{0}", "tid"),
			tid.ToString()
		} };
		return ADODB_MSSQL.ExecuteSqlWithParameters(ConnString, queryString, paraDict);
	}
}
