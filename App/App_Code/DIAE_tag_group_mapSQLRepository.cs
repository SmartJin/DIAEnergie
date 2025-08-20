using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using DiaConst;
using Lib.Domain;

public class DIAE_tag_group_mapSQLRepository
{
	private const string IdFieldName = "id";

	private const string TgidFieldName = "tgid";

	private const string TidFieldName = "tid";

	private const string TgmTableName = "DIAE_tag_group_map";

	public static IEnumerable<DIAE_tag_group_map> GetByGroupId(int groupId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0}, {1} from {2} where {3}=@{3}", "id", "tid", "DIAE_tag_group_map", "tgid");
		DynamicParameters val = new DynamicParameters();
		val.Add("tgid", (object)groupId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_tag_group_map>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static void Create(int groupId, List<int> tidList)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		foreach (int tid in tidList)
		{
			string text = string.Format("insert into {0} ({1}, {2}) values (@{1}, @{2})", "DIAE_tag_group_map", "tgid", "tid");
			DynamicParameters val = new DynamicParameters();
			val.Add("tgid", (object)groupId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("tid", (object)tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
	}

	public static void Delete(int groupId, int tid)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("delete {0} where {1}=@{1} and {2}=@{2}", "DIAE_tag_group_map", "tgid", "tid");
		DynamicParameters val = new DynamicParameters();
		val.Add("tgid", (object)groupId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("tid", (object)tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public static void CreateWithTransaction(int groupId, List<int> tidList, SqlConnection connection, SqlTransaction transaction)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		foreach (int tid in tidList)
		{
			string text = string.Format("insert into {0} ({1}, {2}) values (@{1}, @{2})", "DIAE_tag_group_map", "tgid", "tid");
			DynamicParameters val = new DynamicParameters();
			val.Add("tgid", (object)groupId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("tid", (object)tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			SqlMapper.Execute((IDbConnection)connection, text, (object)val, (IDbTransaction)transaction, (int?)null, (CommandType?)null);
		}
	}
}
