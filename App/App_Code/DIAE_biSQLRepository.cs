using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;

public class DIAE_biSQLRepository
{
	private static readonly string connString = DaoConst.ConnString;

	private static readonly string gkid = DataHandlerDBCommon.GetDeviceID();

	private const string BI_ID_FIELD = "bi_id";

	private const string BI_TYPE_FIELD = "bi_type";

	private const string BII_ID_FIELD = "bii_id";

	private const string HIER_ID_FIELD = "hier_id";

	private const string KID_FIELD = "kid";

	private const string TS_FIELD = "ts";

	private const string VALUE_FIELD = "value";

	private const string TABLE_NAME = "DIAE_bi";

	private const string NAME_FIELD = "name";

	public static void Merge(IList<DIAE_biMapModel> instances)
	{
		if (instances.Count <= 0)
		{
			return;
		}
		SqlTransaction sqlTransaction = null;
		SqlConnection sqlConnection = null;
		try
		{
			sqlConnection = new SqlConnection(connString);
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			sqlConnection.Open();
			SqlCommand sqlCommand = new SqlCommand("CREATE TABLE [dbo].[#DIAE_tmpTable](\r\n\t            [bi_id] [int] IDENTITY(1,1) NOT NULL,\r\n\t            [bii_id] [int] NOT NULL,\r\n\t            [kid] [nvarchar](16) NOT NULL,\r\n\t            [value] [float] NULL,\r\n\t            [ts] [datetime] NULL,\r\n\t            [bi_type] [int] NOT NULL,\r\n\t            [hier_id] [smallint] NOT NULL )", sqlConnection);
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			sqlCommand.ExecuteNonQuery();
			foreach (DIAE_biMapModel instance in instances)
			{
				string arg = string.Format("{0}, {1}, {2}, {3}, {4}, {5}", "bii_id", "kid", "value", "ts", "bi_type", "hier_id");
				string arg2 = string.Format("@{0}, @{1}, @{2}, @{3}, @{4}, @{5}", "bii_id", "kid", "value", "ts", "bi_type", "hier_id");
				SqlCommand sqlCommand2 = new SqlCommand(string.Format("insert into {0} ({1}) values ({2})", "#DIAE_tmpTable", arg, arg2), sqlConnection);
				sqlCommand2.Parameters.AddWithValue("bii_id", instance.bii_id);
				sqlCommand2.Parameters.AddWithValue("kid", gkid);
				sqlCommand2.Parameters.AddWithValue("value", instance.value);
				sqlCommand2.Parameters.AddWithValue("ts", instance.ts);
				sqlCommand2.Parameters.AddWithValue("bi_type", instance.bi_type);
				sqlCommand2.Parameters.AddWithValue("hier_id", instance.hier_id);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			SqlCommand sqlCommand3 = new SqlCommand("MERGE INTO DIAE_bi AS Target USING #DIAE_tmpTable AS Source ON Target.bii_id=Source.bii_id AND Target.hier_id = Source.hier_id AND Target.ts = Source.ts AND Target.bi_type =Source.bi_type WHEN MATCHED THEN UPDATE SET Target.value=Source.value, Target.ts = Source.ts, Target.bi_type = Source.bi_type WHEN NOT MATCHED THEN INSERT (bii_id,kid,value,ts,bi_type,hier_id) VALUES (Source.bii_id,Source.kid,Source.value,Source.ts,Source.bi_type,Source.hier_id);", sqlConnection);
			sqlCommand3.Transaction = sqlTransaction;
			sqlCommand3.ExecuteNonQuery();
			sqlCommand3.CommandText = "DROP Table #DIAE_tmpTable";
			sqlCommand3.Transaction = sqlTransaction;
			sqlCommand3.ExecuteNonQuery();
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static IEnumerable<DIAE_biMapModel> GetCollectionsBy(int bii_id, short hier_id, int bi_type, int year, int month)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (bi_type == 0)
		{
			empty = $"{year}-{month}-1 00:00:00";
			empty2 = Convert.ToDateTime(empty).AddMonths(1).ToString("yyyy-MM-dd HH:mm:ss");
		}
		else
		{
			empty = $"{year}-{month}-1 00:00:00";
			empty2 = Convert.ToDateTime(empty).AddYears(1).ToString("yyyy-MM-dd HH:mm:ss");
		}
		string queryString = string.Format("SELECT {0}, {1}, {2}, {3}, {4}, {5}, {6} FROM {7} WHERE {2}=@{2} and {3}=@{3} and {1}=@{1} and ts>='{8}' and ts<'{9}'", "bi_id", "bi_type", "bii_id", "hier_id", "kid", "ts", "value", "DIAE_bi", empty, empty2);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(string.Format("@{0}", "bii_id"), bii_id.ToString());
		dictionary.Add(string.Format("@{0}", "hier_id"), hier_id.ToString());
		dictionary.Add(string.Format("@{0}", "bi_type"), bi_type.ToString());
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_biMapModel>)((DataRow row) => new DIAE_biMapModel
			{
				bi_id = row.Field<int>("bi_id"),
				bii_id = row.Field<int>("bii_id"),
				kid = row.Field<string>("kid"),
				value = row.Field<double>("value"),
				ts = row.Field<DateTime>("ts"),
				bi_type = row.Field<int>("bi_type"),
				hier_id = row.Field<short>("hier_id")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static IEnumerable<DIAE_biMapModel> GetCollectionsBy(int bii_id, short hier_id, int bi_type, DateTime date)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		int year = date.Year;
		int month = date.Month;
		int day = date.Day;
		switch (bi_type)
		{
		case 0:
			text = $"{year}-{month}-1 00:00:00";
			text2 = Convert.ToDateTime(text).AddMonths(1).ToString("yyyy-MM-dd HH:mm:ss");
			break;
		case 1:
			text = $"{year}-{month}-1 00:00:00";
			text2 = Convert.ToDateTime(text).AddYears(1).ToString("yyyy-MM-dd HH:mm:ss");
			break;
		case 2:
			bi_type = 0;
			text = $"{year}-{month}-{day} 00:00:00";
			text2 = Convert.ToDateTime(text).AddDays(7.0).AddSeconds(-1.0)
				.ToString("yyyy-MM-dd HH:mm:ss");
			break;
		}
		string queryString = string.Format("SELECT {0}, {1}, {2}, {3}, {4}, {5}, {6} FROM {7} WHERE {2}=@{2} and {3}=@{3} and {1}=@{1} and ts>='{8}' and ts<'{9}'", "bi_id", "bi_type", "bii_id", "hier_id", "kid", "ts", "value", "DIAE_bi", text, text2);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(string.Format("@{0}", "bii_id"), bii_id.ToString());
		dictionary.Add(string.Format("@{0}", "hier_id"), hier_id.ToString());
		dictionary.Add(string.Format("@{0}", "bi_type"), bi_type.ToString());
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_biMapModel>)((DataRow row) => new DIAE_biMapModel
			{
				bi_id = row.Field<int>("bi_id"),
				bii_id = row.Field<int>("bii_id"),
				kid = row.Field<string>("kid"),
				value = row.Field<double>("value"),
				ts = row.Field<DateTime>("ts"),
				bi_type = row.Field<int>("bi_type"),
				hier_id = row.Field<short>("hier_id")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static IEnumerable<DIAE_bi> GetCollectionByBii(int bii_id)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("SELECT {0}, {1}, {2}, {3}, {4}, {5}, {6} FROM {7} WHERE {1}=@{1}", "bi_id", "bii_id", "kid", "value", "ts", "bi_type", "hier_id", "DIAE_bi");
		DynamicParameters val = new DynamicParameters();
		val.Add("bii_id", (object)bii_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_bi>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_biMapModel GetObject(int bi_id)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0109: Expected O, but got Unknown
		string queryString = string.Format("\r\n            select i.bi_id,i.bii_id,i.kid,i.value,i.ts,i.bi_type,i.hier_id, t.name\r\n            from DIAE_bi as i\r\n            inner join DIAE_bii as t on t.bii_id=i.bii_id \r\n            where i.{0}=@{0} ", "bi_id");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("@bi_id", bi_id.ToString());
		DIAE_biMapModel result = null;
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary);
			if (dataWithParameters.Rows.Count > 0)
			{
				DataRow row = dataWithParameters.Rows[0];
				result = new DIAE_biMapModel
				{
					bi_id = row.Field<int>("bi_id"),
					bii_id = row.Field<int>("bii_id"),
					kid = row.Field<string>("kid"),
					value = row.Field<double>("value"),
					ts = row.Field<DateTime>("ts"),
					bi_type = row.Field<int>("bi_type"),
					hier_id = row.Field<short>("hier_id"),
					DIAE_bii = new DIAE_bii
					{
						bii_id = row.Field<int>("bii_id"),
						name = row.Field<string>("name")
					}
				};
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		return result;
	}
}
