using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_astSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private static string AstTableName = "DIAE_ast";

	private static string AhidFieldName = "ahid";

	private static string KidFieldName = "kid";

	public static MessageModel Confirm(int pAhid, string pUnm, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DIAE_usMapModel val2 = DIAE_usSQLRepository.GetObject(pUnm);
		int num = ((val2 != null) ? val2.uid : 0);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Update DIAE_ast set cfm =@cfm,cfm_user=@cfm_user where ahid=@ahid and kid =@kid ");
		DynamicParameters val3 = new DynamicParameters();
		val3.Add(AhidFieldName, (object)pAhid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add(KidFieldName, (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add("cfm", (object)DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add("cfm_user", (object)num, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			try
			{
				SqlMapper.Execute((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val3, (IDbTransaction)null, (int?)null, (CommandType?)null);
			}
			catch (Exception ex)
			{
				val.IsCompleted = false;
				val.MessagesDesc = ex.Message.ToString();
			}
		}
		return val;
	}

	public static DIAE_astMapModel GetObject(int pAhid, string pKid)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select ahid,kid,tid,tp,vl,cfm_user,convert(varchar(30),coalesce(rtn,'9999-12-31 23:59:59'),120) as rtn, convert(varchar(30),coalesce(ack,'9999-12-31 23:59:59'),120)as ack,convert(varchar(30),coalesce(cfm,'9999-12-31 23:59:59'),120) as cfm from {0} where {1}=@{1} and {2}=@{2}", AstTableName, AhidFieldName, KidFieldName);
		DynamicParameters val = new DynamicParameters();
		val.Add(AhidFieldName, (object)pAhid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add(KidFieldName, (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_astMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<DIAE_astMapModel> GetCollection(DIAE_astQbeModel pQbe, string pLang, out int pTotal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Expected O, but got Unknown
		IEnumerable<DIAE_astMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("select a.ahid,a.kid,a.tid,convert(varchar(30),coalesce(a.rtn,'9999-12-31 23:59:59'),120) as rtn,convert(varchar(30),coalesce(a.ack,'9999-12-31 23:59:59'),120)as ack,a.vl,a.tp,convert(varchar(30),coalesce(a.cfm,'9999-12-31 23:59:59'),120) as cfm,b.tagnm,eqnm ,coalesce(a.cfm_user,0) as cfm_user ,coalesce(e.unm,'') as cfmusername ");
		stringBuilder.Append(" from  DIAE_ast a ");
		stringBuilder.Append(" inner join  DIAE_tag b on a.tid = coalesce(b.tid, 0) ");
		stringBuilder.Append(" left join  DIAE_eq  c on b.eid = coalesce(c.eid, 0) ");
		stringBuilder.Append(" inner join  DIAE_hasp  d on a.kid = coalesce(d.kid,N'')");
		stringBuilder.Append(" left join DIAE_us e on a.cfm_user =coalesce(e.uid, 0) ");
		stringBuilder.Append((vDBType == "MSSQL") ? " Where 1=1   " : " Where 1==1  ");
		if (!string.IsNullOrEmpty(pQbe.kid))
		{
			stringBuilder.Append(" And a.kid =@kid ");
			val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.tid != 0)
		{
			stringBuilder.Append(" And a.tid =@tid ");
			val.Add("tid", (object)pQbe.tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.eid != 0)
		{
			stringBuilder.Append(" And b.eid =@eid ");
			val.Add("eid", (object)pQbe.eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.agid != 0)
		{
			stringBuilder.Append(" and exists (select tid +'-' +case almlv when 'HiHi' then 1 when 'Hi' then 2 when 'Lo' then 3 when 'LoLo' then 4 end as tp   from DIAE_agtagmap where agid=@agid and a.tid +'-' +a.tp = tid +'-' +case almlv when 'HiHi' then 1 when 'Hi' then 2 when 'Lo' then 3 when 'LoLo' then 4 end ) ");
			val.Add("agid", (object)pQbe.agid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.tp != 0)
		{
			stringBuilder.Append(" And a.tp =@tp ");
			val.Add("tp", (object)pQbe.tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.hiers))
		{
			string[] array = pQbe.hiers.Split(',');
			stringBuilder.Append(" and ( b.hier_id in @hiers or ( c.pgid in (select pgid from  diae_pg where hier_id in @hiers ))) ");
			val.Add("hiers", (object)array, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.ack_edate))
		{
			stringBuilder.Append("  and  a.ack <=@ack_edate ");
			val.Add("ack_edate", (object)pQbe.ack_edate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.ack_sdate))
		{
			stringBuilder.Append("  and  a.ack >=@ack_sdate ");
			val.Add("ack_sdate", (object)pQbe.ack_sdate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.rtn_edate))
		{
			stringBuilder.Append("  and  a.rtn <=@rtn_edate ");
			val.Add("rtn_edate", (object)pQbe.rtn_edate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.rtn_sdate))
		{
			stringBuilder.Append("  and  a.rtn >=@rtn_sdate ");
			val.Add("rtn_sdate", (object)pQbe.rtn_sdate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.qry_tp == "script")
		{
			stringBuilder.Append(" and b.eid=0 ");
		}
		if (pQbe.qry_tp == "tag")
		{
			stringBuilder.Append(" and b.eid<>0 ");
		}
		if (pQbe.qry_tp == "ag")
		{
			stringBuilder.Append(" and exists (select tid +'-' +case almlv when 'HiHi' then 1 when 'Hi' then 2 when 'Lo' then 3 when 'LoLo' then 4 end as tp   from DIAE_agtagmap where a.tid +'-' +a.tp = tid +'-' +case almlv when 'HiHi' then 1 when 'Hi' then 2 when 'Lo' then 3 when 'LoLo' then 4 end ) ");
		}
		if (pQbe.hier_id != 0)
		{
			DIAE_hierarchyQbeModel val2 = new DIAE_hierarchyQbeModel
			{
				hier_id = pQbe.hier_id,
				OrderBy = "name"
			};
			int pTotal2 = 0;
			IList<short> source = (from a in DIAE_hierarchySQLRepository.GetHierTreeList1(DIAE_hierarchySQLRepository.GetCollectionby(val2, out pTotal2).ToList())
				select a.hier_id).ToList();
			stringBuilder.Append(" And a.tid in ( select tid from DIAE_tag where eid in( select eid from  DIAE_eq where pgid in (select pgid from DIAE_pg where tp='cfg' and hier_id in @hier_ids and kid =@kid) and kid =@kid) and kid =@kid) ");
			val.Add("hier_ids", (object)source.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_astMapModel>((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static IEnumerable<DIAE_astMapModel> GetCollectionby(DIAE_astQbeModel pQbe, string pLang, out int pTotal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Expected O, but got Unknown
		IEnumerable<DIAE_astMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "select a.ahid,a.kid,a.tid,case a.rtn when null then null else CONVERT(VARCHAR, a.rtn, 20) end as rtn,CONVERT(VARCHAR, a.ack, 20) as ack,a.vl,";
		text += " a.tp,case a.cfm when null then null else CONVERT(VARCHAR, a.cfm, 20)  end as cfm,b.tagnm,eqnm ,coalesce(a.cfm_user,0) as cfm_user ,coalesce(e.unm,'') as cfmusername, ";
		text += " case a.tp when '1' then hhc when '2' then hc when '3' then lc when '4' then llc when '5' then hpc when '6' then lpc else '' end as comment ";
		text += " from  DIAE_ast a ";
		text += " inner join  DIAE_tag b on a.tid = coalesce(b.tid, 0) ";
		text += " left join  DIAE_alm f on a.tid = coalesce(f.tid, 0) ";
		text += " left join  DIAE_eq  c on b.eid = coalesce(c.eid, 0) ";
		text += " inner join  DIAE_hasp  d on a.kid = coalesce(d.kid,N'')";
		text += "left join DIAE_us e on a.cfm_user =coalesce(e.uid, 0) ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		if (!string.IsNullOrEmpty(pQbe.kid))
		{
			text += " And a.kid =@kid ";
			val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.tid != 0)
		{
			text += "And a.tid =@tid ";
			val.Add("tid", (object)pQbe.tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.eid != 0)
		{
			text += " And b.eid =@eid ";
			val.Add("eid", (object)pQbe.eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.agid != 0)
		{
			text += " and exists (select tid +'-' +case almlv when 'HiHi' then 1 when 'Hi' then 2 when 'Lo' then 3 when 'LoLo' then 4 end as tp   from DIAE_agtagmap where agid=@agid and a.tid +'-' +a.tp = tid +'-' +case almlv when 'HiHi' then 1 when 'Hi' then 2 when 'Lo' then 3 when 'LoLo' then 4 end ) ";
			val.Add("agid", (object)pQbe.agid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.tp != 0)
		{
			text += " And a.tp =@tp ";
			val.Add("tp", (object)pQbe.tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.hiers))
		{
			string[] array = pQbe.hiers.Split(',');
			text += " and ( b.hier_id in @hiers or ( c.pgid in (select pgid from  diae_pg where hier_id in @hiers ))) ";
			val.Add("hiers", (object)array, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.ack_edate))
		{
			text += "  and  a.ack <=@ack_edate ";
			val.Add("ack_edate", (object)pQbe.ack_edate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.ack_sdate))
		{
			text += "  and  a.ack >=@ack_sdate ";
			val.Add("ack_sdate", (object)pQbe.ack_sdate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.rtn_edate))
		{
			text += "  and  a.rtn <=@rtn_edate ";
			val.Add("rtn_edate", (object)pQbe.rtn_edate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.rtn_sdate))
		{
			text += "  and  a.rtn >=@rtn_sdate ";
			val.Add("rtn_sdate", (object)pQbe.rtn_sdate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (pQbe.qry_tp == "script")
		{
			text += " and b.eid=0 ";
		}
		if (pQbe.qry_tp == "tag")
		{
			text += " and b.eid<>0 ";
		}
		if (pQbe.qry_tp == "ag")
		{
			text += " and exists (select tid +'-' +case almlv when 'HiHi' then 1 when 'Hi' then 2 when 'Lo' then 3 when 'LoLo' then 4 end as tp   from DIAE_agtagmap where a.tid +'-' +a.tp = tid +'-' +case almlv when 'HiHi' then 1 when 'Hi' then 2 when 'Lo' then 3 when 'LoLo' then 4 end ) ";
		}
		if (pQbe.hier_id != 0)
		{
			DIAE_hierarchyQbeModel val2 = new DIAE_hierarchyQbeModel
			{
				hier_id = pQbe.hier_id,
				OrderBy = "name"
			};
			int pTotal2 = 0;
			IList<short> source = (from a in DIAE_hierarchySQLRepository.GetHierTreeList1(DIAE_hierarchySQLRepository.GetCollectionby(val2, out pTotal2).ToList())
				select a.hier_id).ToList();
			text += " And a.tid in ( select tid from DIAE_tag where eid in( select eid from  DIAE_eq where pgid in (select pgid from DIAE_pg where tp='cfg' and hier_id in @hier_ids and kid =@kid) and kid =@kid) and kid =@kid) ";
			val.Add("hier_ids", (object)source.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy))
		{
			text = text + " order by " + ((GenericQbeModel)pQbe).OrderBy;
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_astMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static IEnumerable<AlarmEventMapModel> GetTotalAE()
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		IEnumerable<AlarmEventMapModel> enumerable = null;
		IEnumerable<DIAE_slog> enumerable2 = null;
		IList<AlarmEventMapModel> list = new List<AlarmEventMapModel>();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "SELECT TOP(20) eqnm, ack as ts, tagnm, ";
			text += "CASE ast.tp WHEN 1 THEN hhc WHEN 2 THEN hc WHEN 3 THEN lc WHEN 4 THEN llc WHEN 5 THEN hpc WHEN 6 THEN lpc ELSE '' END as msg ";
			text += "FROM DIAE_ast ast JOIN DIAE_alm alm ON alm.tid=ast.tid JOIN DIAE_tag tag ON tag.tid=ast.tid LEFT JOIN DIAE_eq eq ON eq.eid=tag.eid ";
			text += "WHERE ast.cfm IS NULL  ORDER BY ack DESC";
			enumerable = SqlMapper.Query<AlarmEventMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			text = "select top 20 * from DIAE_slog  order by ts desc ";
			enumerable2 = SqlMapper.Query<DIAE_slog>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null)
		{
			foreach (AlarmEventMapModel item in enumerable)
			{
				list.Add(item);
			}
		}
		if (enumerable2 != null)
		{
			foreach (DIAE_slog item2 in enumerable2)
			{
				AlarmEventMapModel val = new AlarmEventMapModel();
				val.eqnm = "";
				val.tagnm = "";
				val.ts = item2.ts;
				val.msg = item2.msg;
				list.Add(val);
			}
		}
		return list.OrderBy((AlarmEventMapModel a) => a.ts).AsEnumerable();
	}

	public static int GetAlarmCount()
	{
		int result = 0;
		IEnumerable<DIAE_ast> enumerable = null;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "SELECT * FROM DIAE_ast WHERE cfm IS NULL";
			enumerable = SqlMapper.Query<DIAE_ast>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null)
		{
			result = enumerable.Count();
		}
		return result;
	}
}
