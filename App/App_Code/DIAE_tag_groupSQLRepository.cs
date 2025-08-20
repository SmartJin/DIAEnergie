using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;
using Dapper;
using DiaConst;
using Lib.Domain;

public class DIAE_tag_groupSQLRepository
{
	private const string TagGroupTableName = "DIAE_tag_group";

	private const string TgidFieldName = "tgid";

	private const string NameFieldName = "name";

	public static void Create(string groupName, List<int> tidList)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (GetByName(groupName) != null)
		{
			throw new DuplicateNameException("Group Name Exist Already.");
		}
		using TransactionScope transactionScope = new TransactionScope();
		int groupId;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = string.Format("insert into {0} ({1}) values (@{1}); select scope_identity();", "DIAE_tag_group", "name");
			DynamicParameters val = new DynamicParameters();
			val.Add("name", (object)groupName, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			groupId = SqlMapper.ExecuteScalar<int>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		DIAE_tag_group_mapSQLRepository.Create(groupId, tidList);
		transactionScope.Complete();
	}

	public static IEnumerable<DIAE_tag_group> GetAll()
	{
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0}, {1} from {2}", "tgid", "name", "DIAE_tag_group");
		return SqlMapper.Query<DIAE_tag_group>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_tag_group GetByName(string groupName)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		DIAE_tag_group val2;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = string.Format("select {0}, {1} from {2} where {1}=@{1}", "tgid", "name", "DIAE_tag_group");
			DynamicParameters val = new DynamicParameters();
			val.Add("name", (object)groupName, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2 = SqlMapper.Query<DIAE_tag_group>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			if (val2 != null && string.IsNullOrEmpty(val2.name))
			{
				val2 = null;
			}
		}
		if (val2 != null)
		{
			val2.DIAE_tag_group_map = DIAE_tag_group_mapSQLRepository.GetByGroupId(val2.tgid).ToList();
		}
		return val2;
	}

	public static DIAE_tag_group GetById(int id)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		DIAE_tag_group val2;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = string.Format("select {0}, {1} from {2} where {0}=@{0}", "tgid", "name", "DIAE_tag_group");
			DynamicParameters val = new DynamicParameters();
			val.Add("tgid", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2 = SqlMapper.Query<DIAE_tag_group>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			if (val2 != null && string.IsNullOrEmpty(val2.name))
			{
				val2 = null;
			}
		}
		if (val2 != null)
		{
			val2.DIAE_tag_group_map = DIAE_tag_group_mapSQLRepository.GetByGroupId(val2.tgid).ToList();
		}
		return val2;
	}

	public static void Delete(string groupName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("delete from {0} where {1}=@{1}", "DIAE_tag_group", "name");
		DynamicParameters val = new DynamicParameters();
		val.Add("name", (object)groupName, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}
}
