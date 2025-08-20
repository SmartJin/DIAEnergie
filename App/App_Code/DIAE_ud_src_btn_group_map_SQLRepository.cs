using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using DiaConst;
using Lib.Domain;

public class DIAE_ud_src_btn_group_map_SQLRepository
{
	private const string UsbgmTableName = "DIAE_ud_src_btn_group_map";

	private const string GidFieldName = "bgid";

	private const string HidFieldName = "btn_hid";

	private const string KidFieldName = "kid";

	private const string IdFieldName = "id";

	private const string TgidFieldName = "tgid";

	private static readonly string KidValue = DataHandlerDBCommon.GetDeviceID();

	public static IEnumerable<DIAE_ud_src_btn_group_map> GetByBgid(int bgid)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0}, {1}, {2}, {3}, {4} from {5} where {1}=@{1}", "id", "bgid", "btn_hid", "kid", "tgid", "DIAE_ud_src_btn_group_map");
		DynamicParameters val = new DynamicParameters();
		val.Add("bgid", (object)bgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_ud_src_btn_group_map>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_ud_src_btn_group_map> GetById(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0}, {1}, {2}, {3}, {4} from {5} where {0}=@{0}", "id", "bgid", "btn_hid", "kid", "tgid", "DIAE_ud_src_btn_group_map");
		DynamicParameters val = new DynamicParameters();
		val.Add("id", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_ud_src_btn_group_map>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_ud_src_btn_group_map> GetByHid(string hid)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0}, {1}, {2}, {3}, {4} from {5} where {2}=@{2}", "id", "bgid", "btn_hid", "kid", "tgid", "DIAE_ud_src_btn_group_map");
		DynamicParameters val = new DynamicParameters();
		val.Add("btn_hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_ud_src_btn_group_map>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static void Update(DIAE_ud_src_btn_group_map mapObj)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("update {0} set {1}=@{1}, {2}=@{2}, {3}=@{3}, {4}=@{4} where {2}=@{2}", "DIAE_ud_src_btn_group_map", "bgid", "btn_hid", "kid", "tgid");
		DynamicParameters val = new DynamicParameters();
		val.Add("bgid", (object)mapObj.bgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("btn_hid", (object)mapObj.btn_hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)KidValue, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("tgid", (object)mapObj.tgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public static void Create(DIAE_ud_src_btn_group_map btnGroupMapObj)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("insert into {0} ({1}, {2}, {3}, {4}) values (@{1}, @{2}, @{3}, @{4})", "DIAE_ud_src_btn_group_map", "bgid", "btn_hid", "kid", "tgid");
		DynamicParameters val = new DynamicParameters();
		val.Add("bgid", (object)btnGroupMapObj.bgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("btn_hid", (object)btnGroupMapObj.btn_hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)KidValue, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("tgid", (object)btnGroupMapObj.tgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public static void Delete(int btnGroupId, string udComponentId, int tgid)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("delete {0} where {1}=@{1} and {2}=@{2} and {3}=@{3}", "DIAE_ud_src_btn_group_map", "bgid", "btn_hid", "tgid");
		DynamicParameters val = new DynamicParameters();
		val.Add("bgid", (object)btnGroupId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("btn_hid", (object)udComponentId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("tgid", (object)tgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}
}
