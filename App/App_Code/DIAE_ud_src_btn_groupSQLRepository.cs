using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain;

public class DIAE_ud_src_btn_groupSQLRepository
{
	private const string NameFieldName = "name";

	private const string BgidFieldName = "bgid";

	private const string ActTgidFieldName = "active_tgid";

	private const string UdSrcBtnGpTableName = "DIAE_ud_src_btn_group";

	public static IEnumerable<DIAE_ud_src_btn_group> GetAll()
	{
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0}, {1}, {2} from {3}", "bgid", "name", "active_tgid", "DIAE_ud_src_btn_group");
		return SqlMapper.Query<DIAE_ud_src_btn_group>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static void Create(DIAE_ud_src_btn_group btnGroup)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("insert into {0} ({1}, {2}) values (@{1}, @{2})", "DIAE_ud_src_btn_group", "name", "active_tgid");
		DynamicParameters val = new DynamicParameters();
		val.Add("name", (object)btnGroup.name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("active_tgid", (object)btnGroup.active_tgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public static DIAE_ud_src_btn_group GetByName(string groupName)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0}, {1}, {2} from {3} where {1}=@{1}", "bgid", "name", "active_tgid", "DIAE_ud_src_btn_group");
		DynamicParameters val = new DynamicParameters();
		val.Add("name", (object)groupName, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_ud_src_btn_group>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static DIAE_ud_src_btn_group GetById(int id)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0}, {1}, {2} from {3} where {0}=@{0}", "bgid", "name", "active_tgid", "DIAE_ud_src_btn_group");
		DynamicParameters val = new DynamicParameters();
		val.Add("bgid", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		DIAE_ud_src_btn_group val2 = SqlMapper.Query<DIAE_ud_src_btn_group>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		if (val2 != null)
		{
			val2.DIAE_ud_src_btn_group_map = DIAE_ud_src_btn_group_map_SQLRepository.GetById(id).ToList();
		}
		return val2;
	}

	public static void Update(DIAE_ud_src_btn_group btnGroup)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("update {0} set {1}=@{1}, {2}=@{2} where {3}=@{3}", "DIAE_ud_src_btn_group", "name", "active_tgid", "bgid");
		DynamicParameters val = new DynamicParameters();
		val.Add("name", (object)btnGroup.name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("active_tgid", (object)btnGroup.active_tgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("bgid", (object)btnGroup.bgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public static void Delete(int gpid)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("delete {0} where {1}=@{1}", "DIAE_ud_src_btn_group", "bgid");
		DynamicParameters val = new DynamicParameters();
		val.Add("bgid", (object)gpid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}
}
