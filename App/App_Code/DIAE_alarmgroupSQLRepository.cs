using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_alarmgroupSQLRepository
{
	private static string vConnStr = DaoConst.ConnString;

	private const string TsFieldName = "ts";

	private const string KidFieldName = "kid";

	private const string TkidFieldName = "tkid";

	private const string UkidFieldName = "ukid";

	private const string AgidFieldName = "agid";

	private const string AgtidFieldName = "agtid";

	private const string AgsidFieldName = "agsid";

	private const string AgouttidFieldName = "agouttid";

	private const string AguidFieldName = "aguid";

	private const string HierFieldName = "hier_id";

	private const string CnmFieldName = "cnm";

	private const string DeptFieldName = "dept";

	private const string TagnmFieldName = "tagnm";

	private const string EqnmFieldName = "eqnm";

	private const string IdFieldName = "id";

	private const string EidFieldName = "eid";

	private const string ControlEnabledFieldName = "control_enable";

	public static MessageModel CheckLineUserd(string[] ids)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		IEnumerable<DIAE_alarmgroupLineMapModel> enumerable = new List<DIAE_alarmgroupLineMapModel>();
		string format = "select * from DIAE_alarmGroupLine where lineid in ({0})";
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_alarmgroupLineMapModel>((IDbConnection)sqlConnection, string.Format(format, string.Join(",", ids)), (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null && enumerable.Count() > 0)
		{
			val.IsCompleted = true;
		}
		return val;
	}

	public static MessageModel CheckWeixinUserd(string[] ids)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("lineid", (object)ids, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		IEnumerable<DIAE_alarmgroupLineMapModel> enumerable = new List<DIAE_alarmgroupLineMapModel>();
		string text = "select * from DIAE_alarmGroupLine where lineid in @lineid";
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_alarmgroupLineMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null && enumerable.Count() > 0)
		{
			val.IsCompleted = true;
		}
		return val;
	}

	public static IEnumerable<DIAE_alarmgroupMultiModel> GetCollection(DIAE_alarmgroupQbeModel pQbe, out int pTotal)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		IList<DIAE_alarmgroupMultiModel> list = new List<DIAE_alarmgroupMultiModel>();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = " select * from DIAE_alarmgroup  Where 1=1 ";
			string text2 = "";
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 += " And kid =@kid";
			}
			if (pQbe.agid != 0)
			{
				text2 += " And a.agid =@agid";
			}
			if (!string.IsNullOrEmpty(pQbe.name))
			{
				text2 += " And name =@name";
			}
			string text3 = ((!string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy)) ? $" order by  {((GenericQbeModel)pQbe).OrderBy}" : "");
			DynamicParameters val = new DynamicParameters();
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				val.Add("kid", (object)pQbe.kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.agid != 0)
			{
				val.Add("agid", (object)pQbe.agid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.name))
			{
				val.Add("name", (object)pQbe.name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			IEnumerable<DIAE_alarmgroupMapModel> enumerable = SqlMapper.Query<DIAE_alarmgroupMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			text = " select a.*,b.tagnm,b.eid,c.eqnm from DIAE_agtagmap a left join  DIAE_tag b on a.tid=b.tid  left join DIAE_eq c on b.eid=c.eid ";
			IEnumerable<DIAE_agtagmapMapModel> source = SqlMapper.Query<DIAE_agtagmapMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			IEnumerable<DIAE_agtagmapMapModel> enumerable2 = null;
			DIAE_alarmgroupMultiModel val2 = new DIAE_alarmgroupMultiModel();
			foreach (DIAE_alarmgroupMapModel vAG in enumerable)
			{
				val2 = new DIAE_alarmgroupMultiModel();
				val2.DIAE_alarmgroupMap = vAG;
				enumerable2 = source.Where((DIAE_agtagmapMapModel a) => a.agid == vAG.agid);
				val2.DIAE_agtagmapMaps = enumerable2;
				list.Add(val2);
			}
		}
		pTotal = list.Count();
		return list.AsEnumerable();
	}

	public static IEnumerable<DIAE_alarmgroupMapModel> GetCollectionby(DIAE_alarmgroupQbeModel pQbe, out int pTotal)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		pTotal = 0;
		IEnumerable<DIAE_alarmgroupMapModel> enumerable = null;
		string text = " select * from DIAE_alarmgroup where 1=1 ";
		if (!string.IsNullOrEmpty(pQbe.kid))
		{
			text += " And kid =@kid";
		}
		if (pQbe.agid != 0)
		{
			text += " And a.agid =@agid";
		}
		if (!string.IsNullOrEmpty(pQbe.name))
		{
			text += " And name =@name";
		}
		if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy))
		{
			_ = $" order by  {((GenericQbeModel)pQbe).OrderBy}";
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (!string.IsNullOrEmpty(pQbe.kid))
		{
			dictionary.Add(string.Format("@{0}", "kid"), pQbe.kid);
		}
		if (pQbe.agid != 0)
		{
			dictionary.Add(string.Format("@{0}", "agid"), pQbe.agid);
		}
		if (!string.IsNullOrEmpty(pQbe.name))
		{
			dictionary.Add(string.Format("@{0}", "name"), pQbe.name);
		}
		new DynamicParameters((object)dictionary);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_alarmgroupMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null)
		{
			pTotal = enumerable.Count();
		}
		return enumerable;
	}

	public static IEnumerable<ComboItemModel<int, string>> GetEQList(int pAgid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<ComboItemModel<int, string>> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		val.Add("agid", (object)pAgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select eid,eqnm from DIAE_eq where eid in (select eid from DIAE_tag where tid in(select tid from DIAE_agtagmap where agid=@agid ))";
		return from a in SqlMapper.Query<DIAE_eq>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null)
			select new ComboItemModel<int, string>
			{
				Value = a.eid,
				Text = a.eqnm
			};
	}

	public static DIAE_alarmgroupMultiModel GetMultiObject(int agid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		DIAE_alarmgroupMultiModel val = new DIAE_alarmgroupMultiModel();
		string text = $"select * from DIAE_alarmGroup where agid ={agid}";
		DynamicParameters val2 = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		DIAE_alarmgroupMapModel dIAE_alarmgroupMap = SqlMapper.Query<DIAE_alarmgroupMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		val2.Add("agid", (object)agid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		text = "select * from DIAE_alarmGroupNotifyPeriod where agid =@agid ";
		IEnumerable<DIAE_alarmGroupNotifyPeriodMapModel> dIAE_alarmGroupNotifyPeriods = SqlMapper.Query<DIAE_alarmGroupNotifyPeriodMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		text = " select a.*,b.tagnm,b.eid,c.eqnm from DIAE_agtagmap a left join  DIAE_tag b on a.tid=b.tid  left join DIAE_eq c on b.eid=c.eid  where a.agid =@agid";
		IEnumerable<DIAE_agtagmapMapModel> dIAE_agtagmapMaps = SqlMapper.Query<DIAE_agtagmapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		text = " select a.*,d.hier_id, c.eid from DIAE_agouttagmap a left join  DIAE_tag b on a.tid =b.tid left join DIAE_eq c on b.eid= c.eid left join DIAE_pg d on c.pgid= d.pgid where a.agid =@agid";
		IEnumerable<DIAE_agouttagmapMapModel> dIAE_agouttagmapMaps = SqlMapper.Query<DIAE_agouttagmapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		text = " select a.*,b.cnm,b.dept from DIAE_agusmap a left join DIAE_us b on a.uid =b.uid  where agid =@agid";
		IEnumerable<DIAE_agusmapMapModel> dIAE_agusmapMaps = SqlMapper.Query<DIAE_agusmapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		text = " select * from DIAE_agslogmap   where agid =@agid";
		IEnumerable<DIAE_agslogmapMapModel> dIAE_agslogmapMaps = SqlMapper.Query<DIAE_agslogmapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		text = " select * from DIAE_alarmGroupLine   where agid =@agid";
		IEnumerable<DIAE_alarmgroupLineMapModel> dIAE_alarmgroupLineMaps = SqlMapper.Query<DIAE_alarmgroupLineMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		val.DIAE_agtagmapMaps = dIAE_agtagmapMaps;
		val.DIAE_alarmGroupNotifyPeriods = dIAE_alarmGroupNotifyPeriods;
		val.DIAE_alarmgroupMap = dIAE_alarmgroupMap;
		val.DIAE_agusmapMaps = dIAE_agusmapMaps;
		val.DIAE_agouttagmapMaps = dIAE_agouttagmapMaps;
		val.DIAE_agslogmapMaps = dIAE_agslogmapMaps;
		val.DIAE_alarmgroupLineMaps = dIAE_alarmgroupLineMaps;
		return val;
	}

	public static IEnumerable<ComboItemModel<int, string>> GetTagList(int pAgid, int pEid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<ComboItemModel<int, string>> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		val.Add("agid", (object)pAgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("eid", (object)pEid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select tid,tagnm from DIAE_tag where eid=@eid and  tid in (select tid from DIAE_agtagmap where agid=@agid )";
		return from a in SqlMapper.Query<DIAE_tag>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null)
			select new ComboItemModel<int, string>
			{
				Value = a.tid,
				Text = a.tagnm
			};
	}

	public static MessageModel Modify(DIAE_alarmgroupMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		string pattern = "update DIAE_alarmgroup set {0} where agid =" + pInstance.DIAE_alarmgroupMap.agid;
		_GetDefaultQueryInfo_alarmGroup_Modify(pattern, out var queryString, out paraDic, pInstance.DIAE_alarmgroupMap); //@audit-issues SQL注入
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			sqlCommand.ExecuteNonQuery();
			SqlCommand sqlCommand2 = new SqlCommand($"delete DIAE_agusmap where agid={pInstance.DIAE_alarmgroupMap.agid}", sqlConnection);
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.ExecuteNonQuery();
			if (pInstance.DIAE_agusmapMaps != null && pInstance.DIAE_agusmapMaps.Count() > 0)
			{
				pattern = "insert into DIAE_agusmap ({0}) values({1});";
				foreach (DIAE_agusmapMapModel dIAE_agusmapMap in pInstance.DIAE_agusmapMaps)
				{
					_GetDefaultQueryInfo_agus(pattern, out queryString, out paraDic, dIAE_agusmapMap);
					SqlCommand sqlCommand3 = new SqlCommand(queryString, sqlConnection);
					sqlCommand3.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand3.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand3.ExecuteNonQuery();
				}
			}
			SqlCommand sqlCommand4 = new SqlCommand($"delete DIAE_agtagmap where agid={pInstance.DIAE_alarmgroupMap.agid}", sqlConnection);
			sqlCommand4.Transaction = sqlTransaction;
			sqlCommand4.ExecuteNonQuery();
			if (pInstance.DIAE_agtagmapMaps != null && pInstance.DIAE_agtagmapMaps.Count() > 0)
			{
				pattern = "insert into DIAE_agtagmap ({0}) values({1});";
				foreach (DIAE_agtagmapMapModel dIAE_agtagmapMap in pInstance.DIAE_agtagmapMaps)
				{
					_GetDefaultQueryInfo_agtag(pattern, out queryString, out paraDic, dIAE_agtagmapMap);
					SqlCommand sqlCommand5 = new SqlCommand(queryString, sqlConnection);
					sqlCommand5.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item3 in paraDic)
					{
						sqlCommand5.Parameters.AddWithValue(item3.Key, item3.Value);
					}
					sqlCommand5.ExecuteNonQuery();
				}
			}
			SqlCommand sqlCommand6 = new SqlCommand($"delete DIAE_agouttagmap where agid={pInstance.DIAE_alarmgroupMap.agid}", sqlConnection);
			sqlCommand6.Transaction = sqlTransaction;
			sqlCommand6.ExecuteNonQuery();
			if (pInstance.DIAE_agouttagmapMaps != null && pInstance.DIAE_agouttagmapMaps.Count() > 0 && pInstance.DIAE_agouttagmapMaps.FirstOrDefault().control_enable == "1")
			{
				pattern = "insert into DIAE_agouttagmap ({0}) values({1});";
				foreach (DIAE_agouttagmapMapModel dIAE_agouttagmapMap in pInstance.DIAE_agouttagmapMaps)
				{
					_GetDefaultQueryInfo_agouttag(pattern, out queryString, out paraDic, dIAE_agouttagmapMap);
					SqlCommand sqlCommand7 = new SqlCommand(queryString, sqlConnection);
					sqlCommand7.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item4 in paraDic)
					{
						sqlCommand7.Parameters.AddWithValue(item4.Key, item4.Value);
					}
					sqlCommand7.ExecuteNonQuery();
				}
			}
			SqlCommand sqlCommand8 = new SqlCommand($"delete DIAE_agslogmap where agid={pInstance.DIAE_alarmgroupMap.agid}", sqlConnection);
			sqlCommand8.Transaction = sqlTransaction;
			sqlCommand8.ExecuteNonQuery();
			if (pInstance.DIAE_agslogmapMaps != null && pInstance.DIAE_agslogmapMaps.Count() > 0)
			{
				pattern = "insert into DIAE_agslogmap ({0}) values({1});";
				foreach (DIAE_agslogmapMapModel dIAE_agslogmapMap in pInstance.DIAE_agslogmapMaps)
				{
					_GetDefaultQueryInfo_agslog(pattern, out queryString, out paraDic, dIAE_agslogmapMap);
					SqlCommand sqlCommand9 = new SqlCommand(queryString, sqlConnection);
					sqlCommand9.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item5 in paraDic)
					{
						sqlCommand9.Parameters.AddWithValue(item5.Key, item5.Value);
					}
					sqlCommand9.ExecuteNonQuery();
				}
			}
			SqlCommand sqlCommand10 = new SqlCommand($"delete DIAE_alarmGroupNotifyPeriod where agid={pInstance.DIAE_alarmgroupMap.agid}", sqlConnection);
			sqlCommand10.Transaction = sqlTransaction;
			sqlCommand10.ExecuteNonQuery();
			if (pInstance.DIAE_alarmGroupNotifyPeriods != null && pInstance.DIAE_alarmGroupNotifyPeriods.Count() > 0)
			{
				pattern = "insert into DIAE_alarmGroupNotifyPeriod ({0}) values({1});";
				foreach (DIAE_alarmGroupNotifyPeriodMapModel dIAE_alarmGroupNotifyPeriod in pInstance.DIAE_alarmGroupNotifyPeriods)
				{
					_GetDefaultQueryInfo_alarmGroupNotifyPeriod(pattern, out queryString, out paraDic, dIAE_alarmGroupNotifyPeriod);
					SqlCommand sqlCommand11 = new SqlCommand(queryString, sqlConnection);
					sqlCommand11.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item6 in paraDic)
					{
						sqlCommand11.Parameters.AddWithValue(item6.Key, item6.Value);
					}
					sqlCommand11.ExecuteNonQuery();
				}
			}
			SqlCommand sqlCommand12 = new SqlCommand($"delete DIAE_alarmgroupLine where agid={pInstance.DIAE_alarmgroupMap.agid}", sqlConnection);
			sqlCommand12.Transaction = sqlTransaction;
			sqlCommand12.ExecuteNonQuery();
			if (pInstance.DIAE_alarmgroupLineMaps != null && pInstance.DIAE_alarmgroupLineMaps.Count() > 0)
			{
				pattern = "insert into DIAE_alarmgroupLine ({0}) values({1});";
				foreach (DIAE_alarmgroupLineMapModel dIAE_alarmgroupLineMap in pInstance.DIAE_alarmgroupLineMaps)
				{
					_GetDefaultQueryInfo_line(pattern, out queryString, out paraDic, dIAE_alarmgroupLineMap);
					SqlCommand sqlCommand13 = new SqlCommand(queryString, sqlConnection);
					sqlCommand13.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item7 in paraDic)
					{
						sqlCommand13.Parameters.AddWithValue(item7.Key, item7.Value);
					}
					sqlCommand13.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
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

	public static MessageModel Create(DIAE_alarmgroupMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		string pattern = "insert into DIAE_alarmgroup ({0}) values({1}); select scope_identity();";
		_GetDefaultQueryInfo_alarmGroup(pattern, out var queryString, out paraDic, pInstance.DIAE_alarmgroupMap);
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			int agid = Convert.ToInt32(sqlCommand.ExecuteScalar());
			val.MessagesDesc = agid.ToString();
			if (pInstance.DIAE_agusmapMaps != null && pInstance.DIAE_agusmapMaps.Count() > 0)
			{
				pattern = "insert into DIAE_agusmap ({0}) values({1});";
				foreach (DIAE_agusmapMapModel dIAE_agusmapMap in pInstance.DIAE_agusmapMaps)
				{
					dIAE_agusmapMap.agid = agid;
					_GetDefaultQueryInfo_agus(pattern, out queryString, out paraDic, dIAE_agusmapMap);
					SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
					sqlCommand2.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.ExecuteNonQuery();
				}
			}
			if (pInstance.DIAE_agtagmapMaps != null && pInstance.DIAE_agtagmapMaps.Count() > 0)
			{
				pattern = "insert into DIAE_agtagmap ({0}) values({1});";
				foreach (DIAE_agtagmapMapModel dIAE_agtagmapMap in pInstance.DIAE_agtagmapMaps)
				{
					dIAE_agtagmapMap.agid = agid;
					_GetDefaultQueryInfo_agtag(pattern, out queryString, out paraDic, dIAE_agtagmapMap);
					SqlCommand sqlCommand3 = new SqlCommand(queryString, sqlConnection);
					sqlCommand3.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item3 in paraDic)
					{
						sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
					}
					sqlCommand3.ExecuteNonQuery();
				}
			}
			if (pInstance.DIAE_agouttagmapMaps != null && pInstance.DIAE_agouttagmapMaps.Count() > 0 && pInstance.DIAE_agouttagmapMaps.FirstOrDefault().control_enable == "1")
			{
				pattern = "insert into DIAE_agouttagmap ({0}) values({1});";
				foreach (DIAE_agouttagmapMapModel dIAE_agouttagmapMap in pInstance.DIAE_agouttagmapMaps)
				{
					dIAE_agouttagmapMap.agid = agid;
					_GetDefaultQueryInfo_agouttag(pattern, out queryString, out paraDic, dIAE_agouttagmapMap);
					SqlCommand sqlCommand4 = new SqlCommand(queryString, sqlConnection);
					sqlCommand4.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item4 in paraDic)
					{
						sqlCommand4.Parameters.AddWithValue(item4.Key, item4.Value);
					}
					sqlCommand4.ExecuteNonQuery();
				}
			}
			if (pInstance.DIAE_alarmGroupNotifyPeriods != null && pInstance.DIAE_alarmGroupNotifyPeriods.Count() > 0)
			{
				pattern = "insert into DIAE_alarmGroupNotifyPeriod ({0}) values({1});";
				foreach (DIAE_alarmGroupNotifyPeriodMapModel dIAE_alarmGroupNotifyPeriod in pInstance.DIAE_alarmGroupNotifyPeriods)
				{
					dIAE_alarmGroupNotifyPeriod.agid = agid;
					_GetDefaultQueryInfo_alarmGroupNotifyPeriod(pattern, out queryString, out paraDic, dIAE_alarmGroupNotifyPeriod);
					SqlCommand sqlCommand5 = new SqlCommand(queryString, sqlConnection);
					sqlCommand5.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item5 in paraDic)
					{
						sqlCommand5.Parameters.AddWithValue(item5.Key, item5.Value);
					}
					sqlCommand5.ExecuteNonQuery();
				}
			}
			if (pInstance.DIAE_agslogmapMaps != null && pInstance.DIAE_agslogmapMaps.Count() > 0)
			{
				pattern = "insert into DIAE_agslogmap ({0}) values({1});";
				foreach (DIAE_agslogmapMapModel dIAE_agslogmapMap in pInstance.DIAE_agslogmapMaps)
				{
					dIAE_agslogmapMap.agid = agid;
					_GetDefaultQueryInfo_agslog(pattern, out queryString, out paraDic, dIAE_agslogmapMap);
					SqlCommand sqlCommand6 = new SqlCommand(queryString, sqlConnection);
					sqlCommand6.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item6 in paraDic)
					{
						sqlCommand6.Parameters.AddWithValue(item6.Key, item6.Value);
					}
					sqlCommand6.ExecuteNonQuery();
				}
			}
			if (pInstance.DIAE_alarmgroupLineMaps != null && pInstance.DIAE_alarmgroupLineMaps.Count() > 0)
			{
				pattern = "insert into DIAE_alarmgroupLine ({0}) values({1});";
				foreach (DIAE_alarmgroupLineMapModel dIAE_alarmgroupLineMap in pInstance.DIAE_alarmgroupLineMaps)
				{
					dIAE_alarmgroupLineMap.agid = agid;
					_GetDefaultQueryInfo_line(pattern, out queryString, out paraDic, dIAE_alarmgroupLineMap);
					SqlCommand sqlCommand7 = new SqlCommand(queryString, sqlConnection);
					sqlCommand7.Transaction = sqlTransaction;
					foreach (KeyValuePair<string, string> item7 in paraDic)
					{
						sqlCommand7.Parameters.AddWithValue(item7.Key, item7.Value);
					}
					sqlCommand7.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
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

	public static MessageModel Delete(int agid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand("Delete from  DIAE_alarmgroup where agid=@agid ", sqlConnection);
		sqlCommand.Parameters.AddWithValue("@agid", agid);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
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

	public static IEnumerable<DIAE_alarmGroupNotifyPeriodMapModel> GetNotifyingPeriod(int agid)
	{
		IEnumerable<DIAE_alarmGroupNotifyPeriodMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = $" select * from DIAE_alarmGroupNotifyPeriod   where agid ={agid}";
		return SqlMapper.Query<DIAE_alarmGroupNotifyPeriodMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_agusmapMapModel> GetNotifyingPerson(int agid)
	{
		IEnumerable<DIAE_agusmapMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = $" select a.*,b.cnm,b.dept from DIAE_agusmap a left join DIAE_us b on a.uid =b.uid  where agid ={agid}";
		return SqlMapper.Query<DIAE_agusmapMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_alarmGroupNotificationItemMultiModel GetNotifyingItem(int agid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_alarmGroupNotificationItemMultiModel val = new DIAE_alarmGroupNotificationItemMultiModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = $" select a.*,b.tagnm,b.eid,c.eqnm from DIAE_agtagmap a left join  DIAE_tag b on a.tid=b.tid  left join DIAE_eq c on b.eid=c.eid  where a.agid ={agid}";
		IEnumerable<DIAE_agtagmapMapModel> dIAE_agtagmapMaps = SqlMapper.Query<DIAE_agtagmapMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		text = $" select * from DIAE_agslogmap   where agid ={agid}";
		IEnumerable<DIAE_agslogmapMapModel> dIAE_agslogmapMaps = SqlMapper.Query<DIAE_agslogmapMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		val.DIAE_agtagmapMaps = dIAE_agtagmapMaps;
		val.DIAE_agslogmapMaps = dIAE_agslogmapMaps;
		return val;
	}

	private static void _GetDefaultQueryInfo_alarmGroup(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_alarmgroupMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_alarmgroupMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "agid", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "control_enable", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_agtag(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_agtagmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_agtagmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "agtid", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "tagnm", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "eqnm", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "eid", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) == 0) ? DaoConst.KidValue : ((string.Compare(propertyInfo.Name, "tkid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue));
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_agouttag(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_agouttagmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_agouttagmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "agouttid", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "hier_id", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "eid", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) == 0) ? DaoConst.KidValue : ((string.Compare(propertyInfo.Name, "tkid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue));
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_line(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_alarmgroupLineMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_alarmgroupLineMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else if (string.Compare(propertyInfo.Name, "kid", ignoreCase: true) == 0)
			{
				value = DaoConst.KidValue;
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "id", ignoreCase: true) == 0)
				{
					continue;
				}
				value = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_agus(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_agusmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_agusmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "aguid", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "cnm", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "dept", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) == 0) ? DaoConst.KidValue : ((string.Compare(propertyInfo.Name, "ukid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue));
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_agslog(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_agslogmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_agslogmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "agsid", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_alarmGroupNotifyPeriod(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_alarmGroupNotifyPeriodMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_alarmGroupNotifyPeriodMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "id", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_alarmGroup_Modify(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_alarmgroupMapModel instance)
	{
		string text = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_alarmgroupMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string text2;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				text2 = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "agid", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "control_enable", ignoreCase: true) == 0)
				{
					continue;
				}
				text2 = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
			}
			if (text2 != null)
			{
				text += string.Format("{0}=@{0},", propertyInfo.Name);
				paraDic.Add($"@{propertyInfo.Name}", text2);
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		queryString = string.Format(pattern, text);
	}
}
