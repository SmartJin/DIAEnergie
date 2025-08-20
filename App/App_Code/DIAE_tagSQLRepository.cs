using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using Dapper;
using DiaBespokeException;
using DiaConst;
using DiaService;
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_tagSQLRepository
{
	private const int DEFAULT_PAGE_SIZE = 20;

	private const int DEFAULT_PAGE_INDEX = 1;

	private static readonly string connString = DaoConst.ConnString;

	private static readonly string gkid = DataHandlerDBCommon.GetDeviceID();

	private const string TagTableName = "DIAE_tag";

	private const string TidFieldName = "tid";

	private const string TagnmFieldName = "tagnm";

	private const string EidFieldName = "eid";

	private const string ScFieldName = "sc";

	private const string CmFieldName = "cm";

	private const string RegFieldName = "reg";

	private const string AeFieldName = "ae";

	private const string RwFieldName = "rw";

	private const string SuFieldName = "su";

	private const string SearchFieldName = "search";

	private const string ItFieldName = "it";

	private const string TbidFieldName = "tbid";

	private const string TsFieldName = "ts";

	private const string UnFieldName = "un";

	private const string TpFieldName = "tp";

	private const string ReFieldName = "re";

	private const string StsFieldName = "sts";

	private const string DelFieldName = "del";

	private const string KidFieldName = "kid";

	private const string AidFieldName = "aid";

	private const string SnFieldName = "sn";

	private const string AFDDSuggestionFieldName = "AFDDSuggestion";

	private const string AFDDAbnormalFieldName = "AFDDAbnormal";

	private const string AFDDClassficationFieldName = "AFDDClassfication";

	private const string FIELD_TID = "tid";

	private const string FIELD_KID = "kid";

	private const string FIELD_TAGNM = "tagnm";

	private const string FIELD_EID = "eid";

	private const string FIELD_REG = "reg";

	private const string FIELD_RD = "rd";

	private const string FIELD_TP = "tp";

	private const string FIELD_SU = "su";

	private const string FIELD_IT = "it";

	private const string FIELD_SC = "sc";

	private const string FIELD_UN = "un";

	private const string FIELD_RW = "rw";

	private const string FIELD_RE = "re";

	private const string FIELD_AE = "ae";

	private const string FIELD_TBID = "tbid";

	private const string FIELD_CM = "cm";

	private const string FIELD_DEL = "del";

	private const string FIELD_STS = "sts";

	private const string FIELD_IUID = "iuid";

	private const string FIELD_SEARCH = "search";

	private const string FIELD_TS = "ts";

	private const string FIELD_RESERVE1 = "reserve1";

	private const string FIELD_RESERVE2 = "reserve2";

	private const string FIELD_HIER_ID = "hier_id";

	private const string FIELD_RECALCULATE = "recalculate";

	private const string FIELD_EN = "en";

	private const string TABLE_TAG = "DIAE_tag";

	private const string TABLE_PARALISTMAP = "DIAE_paralistmap";

	private const string FIELD_PM_SN = "sn";

	private const string FIELD_PM_TID = "tid";

	private const string FIELD_PM_TYPE = "type";

	private const string FIELD_PM_TARGET = "target";

	private const string FIELD_PM_INDEX = "index";

	private const string FIELD_PM_SCANTYPE = "scantype";

	private const string FIELD_PM_INTERVAL = "interval";

	private const string MAP_FIELD_PARALISTMAP = "paralistmap";

	public static int GetUsedCount()
	{
		Dictionary<string, string> paraDict = new Dictionary<string, string> { { "@kid", gkid } };
		int result = 0;
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, "SELECT COUNT(*) FROM DIAE_tag WHERE del='0' AND it='0' AND kid=@kid", paraDict);
			if (dataWithParameters.Rows.Count > 0)
			{
				result = Convert.ToInt32(dataWithParameters.Rows[0][0]);
			}
		}
		catch (Exception)
		{
			result = 0;
		}
		return result;
	}

	public static IEnumerable<ComboItemModel<int, string>> GetTagDDL(DIAE_TAGQbeModel pQbePara, out string pError)
	{
		pError = "";
		return from a in GetTagCollectionBy(pQbePara, out pError)
			select new ComboItemModel<int, string>
			{
				Text = a.Tag_Name,
				Value = a.Tag_id
			};
	}

	public static int TagCount()
	{
		int num = 0;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "SELECT COUNT(*) FROM DIAE_tag WHERE del='0' AND it='0'";
		return SqlMapper.Query<int>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<DIAE_TAGMapModel> GetTagCollectionBy(DIAE_TAGQbeModel pQbePara, out string pError)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		IEnumerable<DIAE_TAGMapModel> result = null;
		string text = "";
		string dbType = DaoConst.dbType;
		pError = "";
		text += " Select kid as Tag_Kid,sc as Tag_Decimal,";
		text += " cm as Tag_Desc,eid as Tag_Eqid,";
		text += " tagnm as Tag_Name, tbid as Tag_Table ,";
		text += " un as Tag_Unit ,tid as Tag_id ";
		text += " From DIAE_tag ";
		text = ((!(dbType == "MSSQL")) ? (text + " Where 1==1 ") : (text + " Where 1=1 "));
		text += " and del<>'1' ";
		string text2 = "";
		DynamicParameters val = new DynamicParameters();
		if (pQbePara != null)
		{
			if (pQbePara.Tag_Eqid != 0)
			{
				text2 += " And eid=@eid ";
				val.Add("eid", (object)pQbePara.Tag_Eqid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbePara.Tag_Unit))
			{
				text2 += " And un =@un ";
				val.Add("un", (object)pQbePara.Tag_Unit, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbePara.Tag_Kid))
			{
				text2 += " And kid =@kid ";
				val.Add("kid", (object)pQbePara.Tag_Kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbePara.Tag_Search))
			{
				text2 += " And COALESCE(search,'0') =@search ";
				val.Add("search", (object)pQbePara.Tag_Search, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbePara.Tag_Agid != 0)
			{
				text2 += " And tid in (select tid from DIAE_agtagmap where agid=@agid )  ";
				val.Add("agid", (object)pQbePara.Tag_Agid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
		}
		string text3 = " order by tagnm ";
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			result = SqlMapper.Query<DIAE_TAGMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		catch (Exception ex)
		{
			pError = ex.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
		}
		return result;
	}

	public static IEnumerable<hierstag> getTagHierbyId(string[] tids)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		List<int> list = new List<int>();
		int result = 0;
		for (int i = 0; i < tids.Length; i++)
		{
			int.TryParse(tids[i], out result);
			list.Add(result);
		}
		val.Add("tids", (object)list.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		IEnumerable<hierstag> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select a.tid,c.hier_id from (select * from diae_tag where eid <>0) a left join diae_eq  b on a.eid=b.eid left join diae_pg c on b.pgid=c.pgid where a.tid in @tids union select tid,hier_id from diae_tag where eid = 0 and tid in @tids";
		return SqlMapper.Query<hierstag>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	private static void _GetDefaultQueryInfo_DeviceTag(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_shifttagMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_shifttagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "tid", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(propertyInfo.Name, "paralistmap", ignoreCase: true) == 0)
			{
				continue;
			}
			string text3;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				text3 = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}";
			}
			else if (string.Compare(propertyInfo.Name, "kid", ignoreCase: true) == 0)
			{
				text3 = gkid;
			}
			else
			{
				text3 = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
				if (string.Compare(propertyInfo.Name, "AFDDSuggestion", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "AFDDAbnormal", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "AFDDClassfication", ignoreCase: true) == 0)
				{
					text3 = text3.Replace(Environment.NewLine, "<br/>").Replace("\n", "<br/>");
				}
			}
			paraDic.Add($"@{propertyInfo.Name}", text3);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_shifttag(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_shifttagMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_shifttagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "tid", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "paralistmap", ignoreCase: true) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : gkid));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_alarm(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_almMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_almMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "aid", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : gkid));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_tcv(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_tcvMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_tcvMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "sn", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : gkid));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_calcTagMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_calcTagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "tid", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "paralistmap", ignoreCase: true) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : gkid));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_Eq(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_shifttagMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_calcTagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "tid", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "paralistmap", ignoreCase: true) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : gkid));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static DIAE_paralistmap _GetParaForVisualTag(DIAE_paralistmap para)
	{
		if (para.type != 0)
		{
			return para;
		}
		if (string.Compare(GetObject(para.tid, gkid).Tag_Tp, "visual", StringComparison.OrdinalIgnoreCase) == 0)
		{
			para.type = 30;
		}
		return para;
	}

	public static int GetCalculatedTagCount(bool isOnlySaved)
	{
		int result = 0;
		string text = "\r\n            select count(tid) as cnt \r\n            from DIAE_tag\r\n            where del<>'1' and tp in ('script', 'demand', 'weather') ";
		text = (isOnlySaved ? (text + " and re = '1'") : text);
		DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, text, new Dictionary<string, string>());
		if (dataWithParameters.Rows.Count > 0)
		{
			result = dataWithParameters.Rows[0].Field<int>("cnt");
		}
		return result;
	}

	public static DIAE_shifttagMapModel GetTagInfoByEidAndTagnm(int equipId, string tagnm)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_shifttagMapModel val = new DIAE_shifttagMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, "select tid from DIAE_tag where tagnm=@tagnm and eid=@eid", (object)new
		{
			tagnm = tagnm,
			eid = equipId
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel CreateWithAlarm(DIAE_calcTagMapModel instance, DIAE_alm alarmInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		_GetDefaultQueryInfo("insert into DIAE_tag ({0}) values ({1}); select scope_identity();", out var queryString, out var paraDic, instance);
		SqlConnection sqlConnection = new SqlConnection(connString);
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
			int num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			foreach (DIAE_paralistmap item2 in instance.paralistmap)
			{
				SqlCommand sqlCommand2 = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}, {5}, {6}) values (@{1}, @{2}, @{3}, @{4}, @{5}, @{6})", "DIAE_paralistmap", "sn", "tid", "type", "target", "scantype", "interval"), sqlConnection);
				sqlCommand2.Parameters.AddWithValue("sn", item2.sn);
				if (item2.tid == -1)
				{
					sqlCommand2.Parameters.AddWithValue("tid", num);
					sqlCommand2.Parameters.AddWithValue("type", 2);
				}
				else
				{
					DIAE_paralistmap val2 = _GetParaForVisualTag(item2);
					sqlCommand2.Parameters.AddWithValue("tid", item2.tid);
					sqlCommand2.Parameters.AddWithValue("type", val2.type);
				}
				sqlCommand2.Parameters.AddWithValue("target", num);
				sqlCommand2.Parameters.AddWithValue("scantype", item2.scantype);
				sqlCommand2.Parameters.AddWithValue("interval", item2.interval);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			if (alarmInstance != null)
			{
				alarmInstance.tid = num;
				alarmInstance.kid = gkid;
				DIAE_almSQLRepository.CreateWithTransaction(alarmInstance, sqlConnection, sqlTransaction);
			}
			sqlTransaction.Commit();
			val.MessagesDesc = num.ToString();
			return val;
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static void BatchCreate(List<Tuple<DIAE_calcTagMapModel, DIAE_alm, List<DIAE_tcvMapModel>>> batchInstances)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		SqlConnection sqlConnection = new SqlConnection(connString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (Tuple<DIAE_calcTagMapModel, DIAE_alm, List<DIAE_tcvMapModel>> batchInstance in batchInstances)
			{
				DIAE_calcTagMapModel item = batchInstance.Item1;
				DIAE_alm item2 = batchInstance.Item2;
				List<DIAE_tcvMapModel> item3 = batchInstance.Item3;
				_GetDefaultQueryInfo("insert into DIAE_tag ({0}) values ({1}); select scope_identity();", out var queryString, out var paraDic, item);
				SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
				foreach (KeyValuePair<string, string> item4 in paraDic)
				{
					sqlCommand.Parameters.AddWithValue(item4.Key, item4.Value);
				}
				sqlCommand.Transaction = sqlTransaction;
				int num = Convert.ToInt32(sqlCommand.ExecuteScalar());
				if (string.Compare(item.tp, "script", StringComparison.OrdinalIgnoreCase) == 0)
				{
					DIAE_paralistQbeModel val = new DIAE_paralistQbeModel();
					val.scid = Convert.ToInt32(item.reg.Split(';')[0]);
					int num2 = DIAE_paralistSQLRepository.GetCollectionBy(val).Count();
					if (item.paralistmap.Count != num2)
					{
						Dictionary<string, string> helperParaDict = new Dictionary<string, string> { { "tag", item.tagnm } };
						throw new InternalTagsDaoException("DiaExp.ParaMissingOrOverflow", helperParaDict);
					}
				}
				foreach (DIAE_paralistmap item5 in item.paralistmap)
				{
					SqlCommand sqlCommand2 = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}, {5}, {6}) values (@{1}, @{2}, @{3}, @{4}, @{5}, @{6})", "DIAE_paralistmap", "sn", "tid", "type", "target", "scantype", "interval"), sqlConnection);
					sqlCommand2.Parameters.AddWithValue("sn", item5.sn);
					if (item5.tid == -1)
					{
						sqlCommand2.Parameters.AddWithValue("tid", num);
						sqlCommand2.Parameters.AddWithValue("type", 2);
					}
					else
					{
						DIAE_paralistmap val2 = _GetParaForVisualTag(item5);
						sqlCommand2.Parameters.AddWithValue("tid", item5.tid);
						sqlCommand2.Parameters.AddWithValue("type", val2.type);
					}
					sqlCommand2.Parameters.AddWithValue("target", num);
					sqlCommand2.Parameters.AddWithValue("scantype", item5.scantype);
					sqlCommand2.Parameters.AddWithValue("interval", item5.interval);
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
				}
				if (item2 != null)
				{
					item2.tid = num;
					item2.kid = gkid;
					DIAE_almSQLRepository.CreateWithTransaction(item2, sqlConnection, sqlTransaction);
				}
				if (item3 == null || item3.Count <= 0)
				{
					continue;
				}
				foreach (DIAE_tcvMapModel item6 in item3)
				{
					((DIAE_tcv)item6).tid = num;
					DIAE_tcvSQLRepository.CreateWithTransaction(item6, sqlConnection, sqlTransaction);
				}
			}
			sqlTransaction.Commit();
		}
		catch (InternalTagsDaoException)
		{
			sqlTransaction?.Rollback();
			throw;
		}
		catch (Exception ex2)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex2.Message);
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static void CreateWithAlarmAndTcv(DIAE_calcTagMapModel instance, DIAE_alm alarmInstance, List<DIAE_tcvMapModel> tcvs)
	{
		_GetDefaultQueryInfo("insert into DIAE_tag ({0}) values ({1}); select scope_identity();", out var queryString, out var paraDic, instance);
		SqlConnection sqlConnection = new SqlConnection(connString);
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
			int num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			foreach (DIAE_paralistmap item2 in instance.paralistmap)
			{
				SqlCommand sqlCommand2 = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}, {5}, {6}) values (@{1}, @{2}, @{3}, @{4}, @{5}, @{6})", "DIAE_paralistmap", "sn", "tid", "type", "target", "scantype", "interval"), sqlConnection);
				sqlCommand2.Parameters.AddWithValue("sn", item2.sn);
				if (item2.tid == -1)
				{
					sqlCommand2.Parameters.AddWithValue("tid", num);
					sqlCommand2.Parameters.AddWithValue("type", 2);
				}
				else
				{
					DIAE_paralistmap val = _GetParaForVisualTag(item2);
					sqlCommand2.Parameters.AddWithValue("tid", item2.tid);
					sqlCommand2.Parameters.AddWithValue("type", val.type);
				}
				sqlCommand2.Parameters.AddWithValue("target", num);
				sqlCommand2.Parameters.AddWithValue("scantype", item2.scantype);
				sqlCommand2.Parameters.AddWithValue("interval", item2.interval);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			if (alarmInstance != null)
			{
				alarmInstance.tid = num;
				alarmInstance.kid = gkid;
				DIAE_almSQLRepository.CreateWithTransaction(alarmInstance, sqlConnection, sqlTransaction);
			}
			if (tcvs != null && tcvs.Count > 0)
			{
				foreach (DIAE_tcvMapModel tcv in tcvs)
				{
					((DIAE_tcv)tcv).tid = num;
					DIAE_tcvSQLRepository.CreateWithTransaction(tcv, sqlConnection, sqlTransaction);
				}
			}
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

	public static MessageModel CreateDeviceTag(DIAE_shifttagMapModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		_GetDefaultQueryInfo_DeviceTag("insert into DIAE_tag ({0}) values ({1}); select scope_identity();", out var queryString, out var paraDic, instance);
		SqlConnection sqlConnection = new SqlConnection(connString);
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
			val.MessagesDesc = Convert.ToInt32(sqlCommand.ExecuteScalar()).ToString();
			sqlTransaction.Commit();
			return val;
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

	public static MessageModel Create(DIAE_calcTagMapModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		_GetDefaultQueryInfo("insert into DIAE_tag ({0}) values ({1}); select scope_identity();", out var queryString, out var paraDic, instance);
		SqlConnection sqlConnection = new SqlConnection(connString);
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
			int num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			foreach (DIAE_paralistmap item2 in instance.paralistmap)
			{
				SqlCommand sqlCommand2 = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}, {5}, {6}) values (@{1}, @{2}, @{3}, @{4}, @{5}, @{6})", "DIAE_paralistmap", "sn", "tid", "type", "target", "scantype", "interval"), sqlConnection);
				sqlCommand2.Parameters.AddWithValue("sn", item2.sn);
				sqlCommand2.Parameters.AddWithValue("tid", item2.tid);
				sqlCommand2.Parameters.AddWithValue("type", item2.type);
				sqlCommand2.Parameters.AddWithValue("target", num);
				sqlCommand2.Parameters.AddWithValue("scantype", item2.scantype);
				sqlCommand2.Parameters.AddWithValue("interval", item2.interval);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
			return val;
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

	public static void UpdateTagStatus(string tid, string status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		new MessageModel().IsCompleted = true;
		string queryString = string.Format("update DIAE_tag set {0}=@{0} where {1}=@{1};", "sts", "tid");
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{
				string.Format("@{0}", "sts"),
				status
			},
			{
				string.Format("@{0}", "tid"),
				tid
			}
		};
		try
		{
			ADODB_MSSQL.ExecuteSqlWithParameters(connString, queryString, paraDict);
		}
		catch (Exception)
		{
			throw;
		}
	}

	private static void SetParameterForSelfAssignTagAndVisialTag(ref SqlCommand cmd, DIAE_paralistmap instance, int selfAssignTid)
	{
		if (instance.tid == -1)
		{
			cmd.Parameters.AddWithValue("tid", selfAssignTid);
			cmd.Parameters.AddWithValue("type", 2);
		}
		else
		{
			DIAE_paralistmap val = _GetParaForVisualTag(instance);
			cmd.Parameters.AddWithValue("tid", instance.tid);
			cmd.Parameters.AddWithValue("type", val.type);
		}
	}

	public static MessageModel UpdateWithAlarm(string tid, DIAE_calcTagMapModel instance, DIAE_alm almInstance, bool isDeleteAlarm)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		MessageModel val = new MessageModel
		{
			IsCompleted = true
		};
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string format = "update DIAE_tag set {0} where tid=" + tid; //@audit-info SQL注入风险
		string text = string.Empty;
		PropertyInfo[] properties = typeof(DIAE_calcTagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "tid", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "paralistmap", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "hier_id", ignoreCase: true) != 0)
			{
				empty = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : gkid));
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					dictionary.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		foreach (KeyValuePair<string, string> item in dictionary)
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
			if (instance.paralistmap.Count == 0)
			{
				sqlCommand = new SqlCommand(string.Format("delete DIAE_paralistmap where {0}=@{0}", "target"), sqlConnection);
				sqlCommand.Parameters.AddWithValue("target", tid);
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
			}
			else if (instance.paralistmap[0].index == 0)
			{
				sqlCommand = new SqlCommand(string.Format("delete DIAE_paralistmap where {0}=@{0}", "target"), sqlConnection);
				sqlCommand.Parameters.AddWithValue("target", tid);
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
				foreach (DIAE_paralistmap item2 in instance.paralistmap)
				{
					SqlCommand cmd = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}, {5}, {6}) values (@{1}, @{2}, @{3}, @{4}, @{5}, @{6})", "DIAE_paralistmap", "sn", "tid", "type", "target", "scantype", "interval"), sqlConnection);
					SetParameterForSelfAssignTagAndVisialTag(ref cmd, item2, Convert.ToInt32(tid));
					cmd.Parameters.AddWithValue("scantype", item2.scantype);
					cmd.Parameters.AddWithValue("interval", item2.interval);
					cmd.Parameters.AddWithValue("sn", item2.sn);
					cmd.Parameters.AddWithValue("target", tid);
					cmd.Transaction = sqlTransaction;
					cmd.ExecuteNonQuery();
				}
			}
			else
			{
				text = string.Format("{0}=@{0}, {1}=@{1}, {2}=@{2}, {3}=@{3}", "tid", "type", "scantype", "interval");
				foreach (DIAE_paralistmap item3 in instance.paralistmap)
				{
					if (item3.index == 0)
					{
						SqlCommand cmd2 = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}, {5}, {6}) values (@{1}, @{2}, @{3}, @{4}, @{5}, @{6})", "DIAE_paralistmap", "sn", "tid", "type", "target", "scantype", "interval"), sqlConnection);
						SetParameterForSelfAssignTagAndVisialTag(ref cmd2, item3, item3.target);
						cmd2.Parameters.AddWithValue("scantype", item3.scantype);
						cmd2.Parameters.AddWithValue("interval", item3.interval);
						cmd2.Parameters.AddWithValue("sn", item3.sn);
						cmd2.Parameters.AddWithValue("target", tid);
						cmd2.Transaction = sqlTransaction;
						cmd2.ExecuteNonQuery();
					}
					else
					{
						SqlCommand cmd2 = new SqlCommand(string.Format("update DIAE_paralistmap set {0} where [{1}]=@{1}", text, "index"), sqlConnection);
						SetParameterForSelfAssignTagAndVisialTag(ref cmd2, item3, item3.target);
						cmd2.Parameters.AddWithValue("scantype", item3.scantype);
						cmd2.Parameters.AddWithValue("interval", item3.interval);
						cmd2.Parameters.AddWithValue("index", item3.index);
						cmd2.Transaction = sqlTransaction;
						cmd2.ExecuteNonQuery();
					}
				}
			}
			if (isDeleteAlarm)
			{
				if (almInstance.aid != 0)
				{
					DIAE_almSQLRepository.DeleteWithTransaction(almInstance.aid, sqlConnection, sqlTransaction);
				}
			}
			else if (almInstance != null)
			{
				almInstance.tid = Convert.ToInt32(tid);
				almInstance.kid = gkid;
				if (almInstance.aid != 0)
				{
					DIAE_almSQLRepository.UpdateWithTransaction(almInstance, sqlConnection, sqlTransaction);
				}
				else
				{
					DIAE_almSQLRepository.CreateWithTransaction(almInstance, sqlConnection, sqlTransaction);
				}
			}
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static MessageModel Update(string tid, DIAE_calcTagMapModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string format = "update DIAE_tag set {0} where tid=" + tid;
		string text = string.Empty;
		PropertyInfo[] properties = typeof(DIAE_calcTagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "tid", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "paralistmap", ignoreCase: true) != 0)
			{
				empty = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : gkid));
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					dictionary.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		foreach (KeyValuePair<string, string> item in dictionary)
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
			text = string.Format("{0}=@{0}, {1}=@{1}, {2}=@{2}, {3}=@{3}", "tid", "type", "scantype", "interval");
			foreach (DIAE_paralistmap item2 in instance.paralistmap)
			{
				SqlCommand sqlCommand2 = new SqlCommand(string.Format("update DIAE_paralistmap set {0} where [{1}]=@{1}", text, "index"), sqlConnection);
				sqlCommand2.Parameters.AddWithValue("tid", item2.tid);
				sqlCommand2.Parameters.AddWithValue("type", item2.type);
				sqlCommand2.Parameters.AddWithValue("scantype", item2.scantype);
				sqlCommand2.Parameters.AddWithValue("interval", item2.interval);
				sqlCommand2.Parameters.AddWithValue("index", item2.index);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static MessageModel Delete(string tid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string cmdText = string.Format("update {0} set {1}=@{1} where {2}=@{2} ", "DIAE_tag", "del", "tid");
		Dictionary<string, string> obj = new Dictionary<string, string>
		{
			{
				string.Format("@{0}", "del"),
				"1"
			},
			{
				string.Format("@{0}", "tid"),
				tid
			}
		};
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		foreach (KeyValuePair<string, string> item in obj)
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
			SqlCommand sqlCommand2 = new SqlCommand(string.Format("delete DIAE_paralistmap where {0}=@{0}", "target"), sqlConnection);
			sqlCommand2.Parameters.AddWithValue("target", tid);
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.ExecuteNonQuery();
			SqlCommand sqlCommand3 = new SqlCommand(string.Format("update DIAE_tcv set del='1' where {0}=@{0}", "tid"), sqlConnection);
			sqlCommand3.Parameters.AddWithValue("tid", tid);
			sqlCommand3.Transaction = sqlTransaction;
			sqlCommand3.ExecuteNonQuery();
			sqlTransaction.Commit();
			return val;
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

	private static void _GetCompndQueryStringAndParaDicByQbeNew(DIAE_TAGQbeModel qbe, out string compondQs, out Dictionary<string, string> dic)
	{
		compondQs = string.Empty;
		dic = new Dictionary<string, string>();
		if (qbe != null)
		{
			if (!string.IsNullOrEmpty(qbe.Tag_Kid))
			{
				compondQs += string.Format(" AND t.{0} = @{0}", "kid");
				dic.Add("@kid", qbe.Tag_Kid);
			}
			if (!string.IsNullOrEmpty(qbe.Tag_Tp))
			{
				compondQs += string.Format(" AND t.{0} in ({1})", "tp", qbe.Tag_Tp);
			}
			if (!string.IsNullOrEmpty(qbe.Tag_It))
			{
				compondQs += string.Format(" AND t.{0}=@{0}", "it");
				dic.Add("@it", qbe.Tag_It);
			}
			if (qbe.Tag_HierId != 0)
			{
				compondQs += string.Format(" AND t.{0}=@{0}", "hier_id");
				dic.Add("@hier_id", qbe.Tag_HierId.ToString());
			}
			else if (qbe.Tag_Hiers != null)
			{
				compondQs += string.Format(" AND t.{0} in @{0}", "hier_id");
				dic.Add("@hier_id", string.Join(",", qbe.Tag_Hiers));
			}
		}
	}

	private static void _GetCompndQueryStringAndParaDicByQbe(DIAE_TAGQbeModel qbe, out string compondQs, out Dictionary<string, string> dic)
	{
		compondQs = string.Empty;
		dic = new Dictionary<string, string>();
		if (qbe != null)
		{
			if (!string.IsNullOrEmpty(qbe.Tag_Kid))
			{
				compondQs += string.Format(" AND {0} = @{0}", "kid");
				dic.Add("@kid", qbe.Tag_Kid);
			}
			if (!string.IsNullOrEmpty(qbe.Tag_Tp))
			{
				compondQs += string.Format(" AND {0} in ({1})", "tp", qbe.Tag_Tp);
			}
			if (!string.IsNullOrEmpty(qbe.Tag_It))
			{
				compondQs += string.Format(" AND {0}=@{0}", "it");
				dic.Add("@it", qbe.Tag_It);
			}
			if (qbe.Tag_HierId != 0)
			{
				compondQs += string.Format(" AND {0}=@{0}", "hier_id");
				dic.Add("@hier_id", qbe.Tag_HierId.ToString());
			}
			else if (qbe.Tag_Hiers != null)
			{
				compondQs += string.Format(" AND {0} in @{0}", "hier_id");
				dic.Add("@hier_id", string.Join(",", qbe.Tag_Hiers));
			}
		}
	}

	public static IEnumerable<ChartMeterViewModel> GetMeterTagWithValueCollectionUD(int eid)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		DIAE_eq equipmentObject = DIAE_eqSQLRepository.GetEquipmentObject(eid);
		if (equipmentObject == null)
		{
			return null;
		}
		if (eid == 0)
		{
			return null;
		}
		IEnumerable<ChartMeterViewModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		val.Add("eid", (object)eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "";
		string text2 = "";
		string text3 = "";
		if (!(equipmentObject.tp.ToUpper() == "VISUAL"))
		{
			text = ((!(equipmentObject.tp.ToUpper() == "METER")) ? "select  a.tid,a.tagnm,d.abbreviation as un,a.sc,a.abbreviation, b.eqnm ,b.dc, c.result as data from DIAE_tag a left join DIAE_eq b on a.eid=b.eid left join DIAE_rlt c on a.tid=c.tid left join DIAE_un as d on a.un =d.unm where a.eid= @eid and a.del='0' " : "select  a.tid,a.tagnm,d.abbreviation as un,a.sc,a.abbreviation, b.eqnm ,b.dc, c.result as data from DIAE_tag a left join DIAE_eq b on a.eid=b.eid   left join diae_mt e on b.fc= e.fc and b.md=e.md and a.tagnm = e.tag left join DIAE_rlt c on a.tid=c.tid left join DIAE_un as d on a.un =d.unm where a.eid= @eid and a.del='0' order by e.mapping_index ");
		}
		else
		{
			text2 = string.Format("select c.tid,c.tagnm,c.un,c.sc,c.eqnm,c.abbreviation,b.dc,d.result as data from {0} as c  left join DIAE_tag a  on c.reg = a.tid  left join DIAE_eq b on a.eid = b.eid  left join diae_rlt d on a.tid = d.tid  where a.eid <> 0  ", "(select  DIAE_tag.tid, DIAE_tag.tagnm, DIAE_un.abbreviation as un, DIAE_tag.sc, DIAE_eq.eqnm, DIAE_tag.reg, DIAE_tag.abbreviation, DIAE_tag.tp, DIAE_tag.eid  from DIAE_tag left join DIAE_eq  on DIAE_tag.eid = DIAE_eq.eid left join DIAE_tag vis on DIAE_tag.reg = vis.tid left join  DIAE_un on vis.un = DIAE_un.unm  where DIAE_tag.eid = @eid and DIAE_tag.del = '0')");
			text3 = string.Format("select c.tid,c.tagnm,c.un,c.sc,c.eqnm,c.abbreviation,isnull(e.status,0) as dc,d.result  as data from {0} as c  left join DIAE_tag a  on c.reg = a.tid  left join diae_vwrlt d on a.tid = d.tid left join DIAE_script_msg e on a.tid = e.tid  where a.eid = 0", "(select  DIAE_tag.tid, DIAE_tag.tagnm, DIAE_un.abbreviation as un, DIAE_tag.sc, DIAE_eq.eqnm, DIAE_tag.reg, DIAE_tag.abbreviation, DIAE_tag.tp, DIAE_tag.eid  from DIAE_tag left join DIAE_eq  on DIAE_tag.eid = DIAE_eq.eid left join DIAE_tag vis on DIAE_tag.reg = vis.tid left join DIAE_un on vis.un = DIAE_un.unm where DIAE_tag.eid = @eid and DIAE_tag.del='0')");
			text = $"{text2} union {text3}  ";
		}
		return SqlMapper.Query<ChartMeterViewModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<ChartMeterViewModel> GetMeterTagWithValueCollection(int eid)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		DIAE_eq equipmentObject = DIAE_eqSQLRepository.GetEquipmentObject(eid);
		if (eid == 0)
		{
			return null;
		}
		IEnumerable<ChartMeterViewModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		val.Add("eid", (object)eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "";
		string text2 = "";
		string text3 = "";
		if (equipmentObject.tp.ToUpper() == "VISUAL")
		{
			text2 = string.Format("select c.tid,c.tagnm,c.un,c.sc,c.eqnm,c.abbreviation,b.dc,d.result as data from {0} as c  left join DIAE_tag a  on c.reg = a.tid  left join DIAE_eq b on a.eid = b.eid  left join diae_rlt d on a.tid = d.tid  where a.eid <> 0  ", "(select  DIAE_tag.tid, DIAE_tag.tagnm, DIAE_un.abbreviation as un, DIAE_tag.sc, DIAE_eq.eqnm, DIAE_tag.reg, DIAE_tag.abbreviation, DIAE_tag.tp, DIAE_tag.eid  from DIAE_tag left join DIAE_eq  on DIAE_tag.eid = DIAE_eq.eid left join DIAE_tag vis on DIAE_tag.reg = vis.tid left join  DIAE_un on vis.un = DIAE_un.unm  where DIAE_tag.eid = @eid and DIAE_tag.del = '0')");
			text3 = string.Format("select c.tid,c.tagnm,c.un,c.sc,c.eqnm,c.abbreviation,isnull(e.status,0) as dc,d.result  as data from {0} as c  left join DIAE_tag a  on c.reg = a.tid  left join diae_vwrlt d on a.tid = d.tid left join DIAE_script_msg e on a.tid = e.tid  where a.eid = 0", "(select  DIAE_tag.tid, DIAE_tag.tagnm, DIAE_un.abbreviation as un, DIAE_tag.sc, DIAE_eq.eqnm, DIAE_tag.reg, DIAE_tag.abbreviation, DIAE_tag.tp, DIAE_tag.eid  from DIAE_tag left join DIAE_eq  on DIAE_tag.eid = DIAE_eq.eid left join DIAE_tag vis on DIAE_tag.reg = vis.tid left join DIAE_un on vis.un = DIAE_un.unm where DIAE_tag.eid = @eid and DIAE_tag.del='0')");
			text = $"{text2} union {text3}  ";
		}
		else
		{
			text = "select  a.tid,a.tagnm,d.abbreviation as un,a.sc,a.abbreviation, b.eqnm ,b.dc, c.result as data from DIAE_tag a left join DIAE_eq b on a.eid=b.eid left join DIAE_rlt c on a.tid=c.tid left join DIAE_un as d on a.un =d.unm where a.eid=@eid and a.del='0' ";
		}
		return SqlMapper.Query<ChartMeterViewModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_TAGMapModel> GetCollectionWithPage(DIAE_TAGQbeModel qbe)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected O, but got Unknown
		int num = ((((GenericQbeModel)qbe).PageSize == 0) ? 20 : ((GenericQbeModel)qbe).PageSize);
		int num2 = ((((GenericQbeModel)qbe).CurrentPage == 0) ? 1 : ((GenericQbeModel)qbe).CurrentPage);
		int num3 = num * num2;
		int num4 = num * (num2 - 1);
		string text = $"select top({num3}) t.tid, t.kid, t.tagnm, t.reg, t.tp, t.sc, t.ae, t.re, t.cm, t.un, t.hier_id, t.del, t.it, t.sts, t.search, t.recalculate ,t.tbid, t.abbreviation , i.itadr \r\n                FROM DIAE_tag t left join DIAE_itnl i on t.tid=i.tfid \r\n                WHERE t.del='0' ";
		_GetCompndQueryStringAndParaDicByQbeNew(qbe, out var compondQs, out var dic);
		text += compondQs;
		text += " ORDER by t.tagnm ";
		IEnumerable<DIAE_TAGMapModel> result = null;
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, text, dic);
			if (dataWithParameters.Rows.Count > num4)
			{
				List<DIAE_TAGMapModel> list = new List<DIAE_TAGMapModel>();
				for (int i = num4; i < dataWithParameters.Rows.Count; i++)
				{
					DataRow row = dataWithParameters.Rows[i];
					DIAE_TAGMapModel item = new DIAE_TAGMapModel
					{
						Tag_id = row.Field<int>("tid"),
						Tag_Kid = row.Field<string>("kid"),
						Tag_Name = row.Field<string>("tagnm"),
						Tag_Reg = row.Field<string>("reg"),
						Tag_Tp = row.Field<string>("tp"),
						Tag_Ae = row.Field<string>("ae"),
						Tag_Desc = row.Field<string>("cm"),
						Tag_Re = row.Field<string>("re"),
						Tag_Unit = row.Field<string>("un"),
						Tag_HierId = row.Field<short>("hier_id"),
						Tag_Sc = row.Field<int>("sc"),
						Tag_Sts = row.Field<int>("sts"),
						Tag_Search = row.Field<string>("search"),
						Tag_Recalculate = row.Field<byte>("recalculate"),
						Tag_Table = row.Field<int>("tbid"),
						Tag_It = row.Field<string>("it"),
						Tag_Abbreviation = row.Field<string>("abbreviation"),
						Tag_ModbusAddr = row.Field<string>("itadr")
					};
					list.Add(item);
				}
				result = list.AsEnumerable();
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		return result;
	}

	public static int GetPageTotalNum(DIAE_TAGQbeModel qbe)
	{
		string text = "select count(tid) as total from DIAE_tag where del='0' ";
		_GetCompndQueryStringAndParaDicByQbe(qbe, out var compondQs, out var dic);
		text += compondQs;
		int result = 0;
		int num = ((((GenericQbeModel)qbe).PageSize == 0) ? 20 : ((GenericQbeModel)qbe).PageSize);
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, text, dic);
			if (dataWithParameters.Rows.Count > 0)
			{
				result = Convert.ToInt32(Math.Ceiling((double)dataWithParameters.AsEnumerable().First().Field<int>("total") / (double)num));
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		return result;
	}

	public static IEnumerable<DIAE_TAGMapModel> GetItlTagCollectionBy(DIAE_TAGQbeModel qbe)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected O, but got Unknown
		DIAE_TAGMapModel val = new DIAE_TAGMapModel();
		List<DIAE_TAGMapModel> list = new List<DIAE_TAGMapModel>();
		IEnumerable<DIAE_shifttagMapModel> enumerable = null;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT tid, kid, tagnm, reg, tp, sc, ae, re, cm, un, hier_id, search ,tbid,it,abbreviation FROM DIAE_tag");
		stringBuilder.Append(("MSSQL" == DataHandlerCommon.GetDBType()) ? " WHERE 1=1" : " WHERE 1==1");
		stringBuilder.Append(" AND del='0'");
		DynamicParameters val2 = new DynamicParameters();
		if (qbe != null)
		{
			if (!string.IsNullOrEmpty(qbe.Tag_Kid))
			{
				stringBuilder.Append(" AND kid = @kid");
				val2.Add("kid", (object)qbe.Tag_Kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(qbe.Tag_Tp))
			{
				string[] array = qbe.Tag_Tp.Replace("'", "").Split(',');
				stringBuilder.Append(" AND tp IN @tps");
				val2.Add("tps", (object)array, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(qbe.Tag_Name))
			{
				stringBuilder.Append(" AND tagnm =@tagnm");
				val2.Add("tagnm", (object)qbe.Tag_Name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(qbe.Tag_It))
			{
				stringBuilder.Append(" AND it=@it");
				val2.Add("it", (object)qbe.Tag_It, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (qbe.Tag_HierId != 0)
			{
				stringBuilder.Append(" AND hier_id = @hier_id");
				val2.Add("hier_id", (object)qbe.Tag_HierId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (qbe.Tag_Hiers != null && qbe.Tag_Hiers.Count > 0)
			{
				stringBuilder.Append(" And hier_id in @hier_ids");
				val2.Add("hier_ids", (object)qbe.Tag_Hiers, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
		}
		stringBuilder.Append(" ORDER BY tagnm");
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null)
		{
			foreach (DIAE_shifttagMapModel item in enumerable)
			{
				val = new DIAE_TAGMapModel();
				val.Tag_id = item.tid;
				val.Tag_Kid = item.kid;
				val.Tag_Name = item.tagnm;
				val.Tag_Reg = item.reg;
				val.Tag_Tp = item.tp;
				val.Tag_Ae = item.ae;
				val.Tag_Desc = item.cm;
				val.Tag_Re = item.re;
				val.Tag_Unit = item.un;
				val.Tag_HierId = item.hier_id.Value;
				val.Tag_Sc = item.sc;
				val.Tag_Search = item.search;
				val.Tag_It = item.it;
				val.Tag_Table = item.tbid;
				val.Tag_Abbreviation = item.abbreviation;
				list.Add(val);
			}
		}
		return list;
	}

	public static IEnumerable<DIAE_TAGMapModel> GetCollectionByFilter(string filter, string keyword, out int total, bool isCalculatedTags = true, int currentPage = 1)
	{
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Expected O, but got Unknown
		IEnumerable<DIAE_TAGMapModel> result = null;
		int num = 20 * currentPage;
		int num2 = 20 * (currentPage - 1);
		string text = (isCalculatedTags ? " and (t.tp in ('SCRIPT', 'DEMAND', 'WEATHER')or(t.it='3')) " : string.Empty);
		string empty = string.Empty;
		string text2 = "t.tid, t.kid, t.tagnm, t.reg, t.tp, t.sc, t.ae, t.re, t.cm, t.un, t.hier_id, t.del, t.it, t.sts, t.search, t.tbid, t.abbreviation, i.itadr ";
		string arg = "t.tid, t.kid, t.tagnm, t.reg, t.tp, t.sc, t.ae, t.re, t.cm, t.un, t.hier_id, t.del, t.it, t.sts, t.search, t.tbid, t.abbreviation, t.itadr ";
		StringComparison comparisonType = StringComparison.OrdinalIgnoreCase;
		try
		{
			string dBType = DataHandlerCommon.GetDBType();
			empty = keyword.Split(Convert.ToChar(" ")).Aggregate(empty, (string current, string eachKw) => current + $"and {filter} like '%{eachKw}%' ");
			string pSql;
			string text3;
			string pError;
			if (filter.IndexOf("t.", StringComparison.Ordinal) == 0)
			{
				if (string.Compare(filter, "t.tp", comparisonType) == 0)
				{
					if ("shift".Contains(keyword.ToLower()))
					{
						text3 = $"select top({num}) {text2} from DIAE_tag as t left join DIAE_itnl i on t.tid=i.tfid where t.del<>1 {text} and t.it ='3'";
						pSql = $"select count(tid) as num\r\n                                                    from DIAE_tag as t\r\n                                                    where del<>1 {text} and t.it='3'";
					}
					else if ("script".Contains(keyword.ToLower()))
					{
						text3 = $"select top({num}) {text2} from DIAE_tag as t left join DIAE_itnl i on t.tid=i.tfid where t.del<>1 {text} and t.tp like '%{keyword}%' and it <>'3' ";
						pSql = $"select count(tid) as num\r\n                                                    from DIAE_tag as t\r\n                                                    where del<>1 {text} and t.tp like '%{keyword}%' and it<>'3' ";
					}
					else
					{
						text3 = $"select top({num}) {text2} from DIAE_tag as t left join DIAE_itnl i on t.tid=i.tfid where t.del<>1 {text} and t.tp like '%{keyword}%'";
						pSql = $"select count(tid) as num\r\n                                                    from DIAE_tag as t\r\n                                                    where del<>1 {text} and t.tp like '%{keyword}%'";
					}
				}
				else if (string.Compare(filter, "t.scname", comparisonType) == 0)
				{
					DataTable dataTable = ADODBInterface.OpenDataTable(pSql: $"select scid from DIAE_script where name like '%{keyword}%'", pConnStr: connString, pError: out pError, pDataBase: dBType, bRethrow: true);
					List<string> list = new List<string>();
					if (dataTable.Rows.Count > 0)
					{
						list.AddRange(from DataRow row2 in dataTable.Rows
							select string.Format(" reg like '{0};%' ", row2.Field<int>("scid")));
					}
					if ("DEMAND,WEATHER,SHIFT".Split(',').Contains(keyword.ToUpper()))
					{
						string text4 = ((list.Count > 0) ? string.Format(" and ({0})", string.Join(" or ", list)) : " and  1 <> 1 ");
						text3 = $"select top({num}) {text2} from DIAE_tag as t left join DIAE_itnl i on t.tid=i.tfid where t.del <> 1 and t.tp ='script' {text4}";
						string text5 = $"select top({num}) {text2} from DIAE_tag as t left join DIAE_itnl i on t.tid=i.tfid where t.del <> 1 and t.tp ='{keyword.ToUpper()}' ";
						string text6 = string.Format("select top({0}) {1} from DIAE_tag as t left join DIAE_itnl i on t.tid=i.tfid where t.del <> 1 and t.it ='{2}' ", num, text2, "3");
						text3 = text3 + " union " + text5;
						if (keyword.ToUpper() == "SHIFT")
						{
							text3 = text3 + " union " + text6;
						}
						text3 = string.Format("select top({0}) {1}  from  (" + text3 + ") as t", num, arg);
						pSql = $"select count(tid) as num from DIAE_tag as t\r\n                        where del <> 1 and tp ='script' {text4} ";
						string text7 = $"select count(tid) as num from DIAE_tag as t\r\n                        where del <> 1 and tp ='{keyword.ToUpper()}' ";
						string text8 = string.Format("select count(tid) as num from DIAE_tag as t\r\n                        where del <> 1 and it ='{0}' ", "3");
						pSql = pSql + " union " + text7;
						if (keyword.ToUpper() == "SHIFT")
						{
							pSql = pSql + " union " + text8;
						}
						pSql = "select sum(num) as num from  (" + pSql + ") as a";
					}
					else
					{
						string text9 = ((list.Count > 0) ? string.Format(" and ({0})", string.Join(" or ", list)) : " and  1 <> 1 ");
						text3 = $"select top({num}) {text2} from DIAE_tag as t  left join DIAE_itnl as i on t.tid=i.tfid where t.del <> 1 and t.tp ='script' {text9}";
						pSql = $"select count(tid) as num from DIAE_tag as t\r\n                        where del <> 1 and tp ='script' {text9}";
					}
				}
				else
				{
					text3 = $"select top({num}) {text2} from DIAE_tag as t left join DIAE_itnl as i on t.tid=i.tfid where t.del<>1 {text} {empty}";
					pSql = $"select count(tid) as num\r\n                    from DIAE_tag as t\r\n                    where del<>1 {text} {empty}";
				}
			}
			else
			{
				string text10 = $"select\r\n                    ROW_NUMBER() over (partition by t.tid order by t.tid) as rownum,\r\n                    {text2},\r\n                    para.name as paraname, ref.tagnm as reftagnm, ref.tp as reftagtp, eq.eqnm, eq.cm as eqcm\r\n                    from DIAE_tag as t\r\n                    left join DIAE_itnl as i on t.tid=i.tfid\r\n                    inner join DIAE_paralistmap as pm on pm.target=t.tid\r\n                    inner join DIAE_paralist as para on para.sn=pm.sn\r\n                    inner join DIAE_tag as ref on ref.tid=pm.tid\r\n                    left join diae_eq as eq on ref.eid=eq.eid\r\n                    where t.del <> 1 {text} {empty}";
				string text11 = string.Format("\r\n                    ;with rte as ( {1} )\r\n                    select top ({0}) * from rte where rownum=1", num, text10);
				string text12 = $"\r\n                    ;with rte as ( {text10} )\r\n                    select count(tid) as num from rte where rownum=1";
				text3 = text11;
				pSql = text12;
			}
			if (string.IsNullOrEmpty(keyword))
			{
				string text13 = $"select top({num}) {text2} from DIAE_tag as t left join DIAE_itnl as i on t.tid=i.tfid where t.del<>1 {text}";
				string text14 = $"select count(tid) as num from DIAE_tag as t \r\n                        where del<>1 {text}";
				text3 = text13;
				pSql = text14;
			}
			text3 += " order by tagnm";
			DataTable dataTable2 = ADODBInterface.OpenDataTable(connString, text3, out pError, dBType, bRethrow: true);
			if (!string.IsNullOrEmpty(pError))
			{
				throw new Exception(pError);
			}
			if (dataTable2.Rows.Count > num2)
			{
				List<DIAE_TAGMapModel> list2 = new List<DIAE_TAGMapModel>();
				for (int num3 = num2; num3 < dataTable2.Rows.Count; num3++)
				{
					DataRow row = dataTable2.Rows[num3];
					DIAE_TAGMapModel item = new DIAE_TAGMapModel
					{
						Tag_id = row.Field<int>("tid"),
						Tag_Kid = row.Field<string>("kid"),
						Tag_Name = row.Field<string>("tagnm"),
						Tag_Reg = row.Field<string>("reg"),
						Tag_Tp = row.Field<string>("tp"),
						Tag_Ae = row.Field<string>("ae"),
						Tag_Desc = row.Field<string>("cm"),
						Tag_Re = row.Field<string>("re"),
						Tag_Unit = row.Field<string>("un"),
						Tag_HierId = row.Field<short>("hier_id"),
						Tag_Sc = row.Field<int>("sc"),
						Tag_Sts = row.Field<int>("sts"),
						Tag_Search = row.Field<string>("search"),
						Tag_It = row.Field<string>("it"),
						Tag_Table = row.Field<int>("tbid"),
						Tag_Abbreviation = row.Field<string>("abbreviation"),
						Tag_ModbusAddr = row.Field<string>("itadr")
					};
					list2.Add(item);
				}
				result = list2.AsEnumerable();
			}
			pError = string.Empty;
			dataTable2 = ADODBInterface.OpenDataTable(connString, pSql, out pError, dBType, bRethrow: true);
			total = 0;
			if (dataTable2.Rows.Count > 0)
			{
				total = dataTable2.Rows[0].Field<int>("num");
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message);
			throw ex;
		}
		return result;
	}

	public static DIAE_TAGMapModel GetObjectForDeviceTagWithHier(int pTid, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		DIAE_TAGMapModel val = new DIAE_TAGMapModel();
		DIAE_shifttagMapModel val2 = new DIAE_shifttagMapModel();
		DynamicParameters val3 = new DynamicParameters();
		val3.Add("tid", (object)pTid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "select tag.tid,tag.tagnm,tag.eid,tag.kid,tag.reg,tag.ae,tag.tp,tag.cm,tag.un,tag.sc, pg.hier_id, tag.sts ,tag.del, tag.recalculate, tag.abbreviation ";
			text += " From DIAE_tag tag ";
			text += " left join DIAE_eq eq on tag.eid=eq.eid ";
			text += " left join DIAE_pg pg on eq.pgid=pg.pgid ";
			text += " Where pg.tp ='cfg' and tag.tid =@tid and tag.kid =@kid order by tagnm";
			val2 = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val2 != null)
		{
			val.Tag_id = val2.tid;
			val.Tag_Kid = val2.kid;
			val.Tag_Name = val2.tagnm;
			val.Tag_Eqid = val2.eid;
			val.Tag_Reg = val2.reg;
			val.Tag_Tp = val2.tp;
			val.Tag_Ae = val2.ae;
			val.Tag_Desc = val2.cm;
			val.Tag_Unit = val2.un;
			val.Tag_Decimal = val2.sc;
			val.Tag_HierId = val2.hier_id.Value;
			val.Tag_Sts = val2.sts;
			val.Tag_Del = val2.del;
			val.Tag_Recalculate = val2.recalculate;
			val.Tag_It = val2.it;
			val.Tag_Table = val2.tbid;
			val.Tag_Abbreviation = val2.abbreviation;
			val.Tag_DIACloudTagId = val2.DIACloudTagId;
			if (val.Tag_id != 0)
			{
				val.Hierarchy_Path = _getHierPathByTagObject(val);
			}
		}
		return val;
	}

	public static DIAE_shifttagMapModel GetObject(int tid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		DIAE_shifttagMapModel result = new DIAE_shifttagMapModel();
		if (tid != 0)
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			string text = "select * from DIAE_tag where tid=@tid ";
			DynamicParameters val = new DynamicParameters();
			val.Add("tid", (object)tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			result = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		return result;
	}

	public static DIAE_TAGMapModel GetObject(int pTid, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		DIAE_TAGMapModel val = new DIAE_TAGMapModel();
		DIAE_shifttagMapModel val2 = new DIAE_shifttagMapModel();
		DynamicParameters val3 = new DynamicParameters();
		val3.Add("tid", (object)pTid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val3.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "select un,tp,tid,tagnm,eid,kid,reg,ae,tp,cm,un,sc, hier_id, sts ,del, recalculate ,it,tbid ,abbreviation,DIACloudTagId From DIAE_tag Where 1=1 and tid=@tid and kid=@kid  order by tagnm";
			val2 = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val2 != null)
		{
			val.Tag_Unit = val2.un;
			val.Tag_id = val2.tid;
			val.Tag_Kid = val2.kid;
			val.Tag_Name = val2.tagnm;
			val.Tag_Eqid = val2.eid;
			val.Tag_Reg = val2.reg;
			val.Tag_Tp = val2.tp;
			val.Tag_Ae = val2.ae;
			val.Tag_Desc = val2.cm;
			val.Tag_Unit = val2.un;
			val.Tag_Decimal = val2.sc;
			val.Tag_HierId = (short)(val2.hier_id.HasValue ? val2.hier_id.Value : 0);
			val.Tag_Sts = val2.sts;
			val.Tag_Del = val2.del;
			val.Tag_Recalculate = val2.recalculate;
			val.Tag_It = val2.it;
			val.Tag_Table = val2.tbid;
			val.Tag_Abbreviation = val2.abbreviation;
			val.Tag_DIACloudTagId = val2.DIACloudTagId;
			if (val.Tag_id != 0)
			{
				if (val.Tag_HierId == 0)
				{
					DIAE_EQMapModel val4 = DIAE_eqSQLRepository.GetObject(val.Tag_Eqid);
					if (val4 != null)
					{
						DIAE_pgMapModel val5 = DIAE_pgSQLRepository.GetObject(val4.Eq_Pgid, val4.Eq_Kid);
						if (val5 != null)
						{
							val.Tag_HierId = val5.hier;
							val.Hierarchy_Path = _getHierPathByTagObject(val);
						}
					}
				}
				else
				{
					val.Hierarchy_Path = _getHierPathByTagObject(val);
				}
			}
		}
		return val;
	}

	private static string _getHierPathByTagObject(DIAE_TAGMapModel obj)
	{
		if (obj.Tag_id == 0)
		{
			return string.Empty;
		}
		string result = string.Empty;
		if (obj.Tag_Eqid == 0)
		{
			List<string> list = new HierarchyService().GetHierarchyStructList(obj.Tag_HierId);
			if (list == null)
			{
				list = new List<string>();
			}
			if (list.Count > 0)
			{
				result = string.Join("\\", list);
			}
		}
		else
		{
			string text = "";
			DIAE_eq equipmentObject = DIAE_eqSQLRepository.GetEquipmentObject(obj.Tag_Eqid);
			if (text.Trim().Length > 0)
			{
				throw new Exception(text);
			}
			if (equipmentObject == null)
			{
				return result;
			}
			if (equipmentObject.eid == 0)
			{
				return result;
			}
			DIAE_pgMapModel val = DIAE_pgSQLRepository.GetObject(Convert.ToInt32(equipmentObject.pgid), obj.Tag_Kid);
			if (val == null || val.pgid == 0)
			{
				return result;
			}
			obj.Tag_HierId = val.hier;
			List<string> list2 = new HierarchyService().GetHierarchyStructList(val.hier);
			if (list2 == null)
			{
				list2 = new List<string>();
			}
			if (list2.Count > 0)
			{
				result = string.Join("\\", list2);
			}
		}
		return result;
	}

	public static IEnumerable<DIAE_devicetagMapModel> GetDeviceTagCollection(DIAE_TAGQbeModel pQbe)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string text = "select a.*,b.eqnm  ";
		text += " From DIAE_tag a left join DIAE_eq b on a.eid =b.eid ";
		text += " left join DIAE_alm c  on a.tid =c.tid";
		string text2 = " where a.del='0'";
		DynamicParameters val = new DynamicParameters();
		if (pQbe != null)
		{
			if (pQbe.Tag_Eqid != 0)
			{
				text2 += " And a.eid =@eid";
				val.Add("eid", (object)pQbe.Tag_Eqid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Unit))
			{
				text2 += " And a.un=@un";
				val.Add("un", (object)pQbe.Tag_Unit, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Tp))
			{
				text2 += " And a.tp = @tp ";
				val.Add("tp", (object)pQbe.Tag_Tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Kid))
			{
				text2 += " And a.kid =@kid";
				val.Add("kid", (object)pQbe.Tag_Kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Name))
			{
				text2 += " And a.tagnm =@tagnm'";
				val.Add("tagnm", (object)pQbe.Tag_Name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_It))
			{
				text2 += " And a.it =@it";
				val.Add("it", (object)pQbe.Tag_It, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Tbid))
			{
				text2 += " And a.tbid=@tbid";
				val.Add("tbid", (object)pQbe.Tag_Tbid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Reg))
			{
				text2 += " And a.reg=@reg";
				val.Add("reg", (object)pQbe.Tag_Reg, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.Tag_Hiers != null && pQbe.Tag_Hiers.Count > 0 && !string.IsNullOrEmpty(pQbe.Tag_Category))
			{
				if (pQbe.Tag_Category == "TAG")
				{
					text2 += "And  a.eid != 0 And b.pgid in ( select pgid from DIAE_pg where  hier_id in @hier_ids)";
					val.Add("hier_ids", (object)pQbe.Tag_Hiers.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
				else
				{
					text2 += " And a.hier_id in @hier_ids";
					val.Add("hier_ids", (object)pQbe.Tag_Hiers.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
			}
			if (pQbe.Tag_Tps != null && pQbe.Tag_Tps.Count > 0)
			{
				text2 += " And a.tp in @tps";
				val.Add("tps", (object)pQbe.Tag_Tps.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Search))
			{
				text2 += " And a.search =@search";
				val.Add("search", (object)pQbe.Tag_Search, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Alarm))
			{
				text2 += string.Format(" And ( c.{0} = {1} ) ", pQbe.Tag_Alarm, "1");
			}
			if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy))
			{
				text2 += $" order by  {((GenericQbeModel)pQbe).OrderBy}";
			}
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_devicetagMapModel>((IDbConnection)sqlConnection, text + text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_shifttagMapModel> GetTags(DIAE_shifttagQbeModel qbe)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		IEnumerable<DIAE_shifttagMapModel> enumerable = new List<DIAE_shifttagMapModel>().AsEnumerable();
		DynamicParameters val = new DynamicParameters();
		string text = "select * From DIAE_tag  Where 1=1 And del='0'";
		if (qbe != null)
		{
			if (qbe.eid != 0)
			{
				if (qbe.eid == -1)
				{
					text += " And eid =@eid";
					val.Add("eid", (object)0, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
				else
				{
					text += " And eid =@eid";
					val.Add("eid", (object)qbe.eid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
			}
			if (!string.IsNullOrEmpty(qbe.un))
			{
				text += " And un=@un";
				val.Add("un", (object)qbe.un, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(qbe.tp))
			{
				text += " And tp = @tp ";
				val.Add("tp", (object)qbe.tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(qbe.tagnm))
			{
				text += " And tagnm =@tagnm";
				val.Add("tagnm", (object)qbe.tagnm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(qbe.it))
			{
				text += " And it =@it";
				val.Add("it", (object)qbe.it, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(qbe.reg))
			{
				text += " And reg=@reg";
				val.Add("reg", (object)qbe.reg, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (qbe.tids.Count() > 0)
			{
				text += " And tid  in @tids";
				val.Add("tids", (object)qbe.tids, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_tag_MultiModel> GetTagCollection(int equipId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		List<DIAE_tag_MultiModel> list = new List<DIAE_tag_MultiModel>();
		DIAE_tag_MultiModel val = new DIAE_tag_MultiModel();
		IEnumerable<DIAE_shifttagMapModel> enumerable = null;
		IEnumerable<DIAE_almMapModel> source = null;
		IEnumerable<DIAE_tcvMapModel> source2 = null;
		List<int> list2 = new List<int>();
		string text = "select a.*  From DIAE_tag a";
		string text2 = $" where a.del='0' And a.eid={equipId} ";
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text + text2, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable.Count() > 0)
			{
				list2 = enumerable.Select((DIAE_shifttagMapModel x) => x.tid).Distinct().ToList();
				string arg = string.Join(",", list2);
				text = $"select a.*  From DIAE_alm a where tid in ({arg})";
				source = SqlMapper.Query<DIAE_almMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				text = $"select a.*  From DIAE_tcv a where tid in ({arg})";
				source2 = SqlMapper.Query<DIAE_tcvMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
		}
		foreach (DIAE_shifttagMapModel tag in enumerable)
		{
			val = new DIAE_tag_MultiModel();
			val.DIAE_shifttagMap = new DIAE_shifttagMapModel();
			val.DIAE_almMap = new DIAE_almMapModel();
			val.DIAE_tcvMaps = null;
			val.DIAE_shifttagMap = tag;
			val.DIAE_almMap = source.Where((DIAE_almMapModel x) => x.tid == tag.tid).FirstOrDefault();
			val.DIAE_tcvMaps = source2.Where((DIAE_tcvMapModel x) => ((DIAE_tcv)x).tid == tag.tid);
			list.Add(val);
		}
		return list.AsEnumerable();
	}

	public static IEnumerable<DIAE_TAGMapModel> GetCollectionby(DIAE_TAGQbeModel pQbe, out int pTotal)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		string dBType = DataHandlerCommon.GetDBType();
		IEnumerable<DIAE_TAGMapModel> enumerable = new List<DIAE_TAGMapModel>().AsEnumerable();
		DynamicParameters val = new DynamicParameters();
		string text = "select kid as Tag_Kid,tid as Tag_id,tagnm as Tag_Name,coalesce(reg,'') as Tag_Reg ,\r\n                            coalesce(un,'') as Tag_Unit,tp as Tag_Tp,coalesce(cm,'') as Tag_Desc ,rw as Tag_Rw,\r\n                            sc as Tag_Decimal ,eid as Tag_Eqid ,cast (coalesce(hier_id,0) as smallint) as Tag_HierId ,isnull(ae,'') as Tag_Ae, abbreviation as Tag_Abbreviation ";
		text += " From DIAE_tag  ";
		text = ((!(dBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = " And del='0'";
		if (pQbe != null)
		{
			if (pQbe.Tag_Eqid != 0)
			{
				if (pQbe.Tag_Eqid == -1)
				{
					text2 += " And eid =@eid";
					val.Add("eid", (object)0, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
				else
				{
					text2 += " And eid =@eid";
					val.Add("eid", (object)pQbe.Tag_Eqid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Unit))
			{
				text2 += " And un=@un";
				val.Add("un", (object)pQbe.Tag_Unit, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Tp))
			{
				text2 += " And tp = @tp ";
				val.Add("tp", (object)pQbe.Tag_Tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Kid))
			{
				text2 += " And kid =@kid";
				val.Add("kid", (object)pQbe.Tag_Kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Name))
			{
				text2 += " And tagnm =@tagnm";
				val.Add("tagnm", (object)pQbe.Tag_Name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_It))
			{
				text2 += " And it =@it";
				val.Add("it", (object)pQbe.Tag_It, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Tbid))
			{
				text2 += " And tbid=@tbid";
				val.Add("tbid", (object)pQbe.Tag_Tbid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Reg))
			{
				text2 += " And reg=@reg";
				val.Add("reg", (object)pQbe.Tag_Reg, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Rw))
			{
				text2 += " And rw IN @rw";
				val.Add("rw", (object)pQbe.Tag_Rw.Split(','), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.Tag_Hiers != null && pQbe.Tag_Hiers.Count > 0)
			{
				text2 += " And hier_id in @hier_id";
				val.Add("hier_id", (object)pQbe.Tag_Hiers.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.Tag_Tps != null && pQbe.Tag_Tps.Count > 0)
			{
				text2 += " And tp in @tps";
				val.Add("tps", (object)pQbe.Tag_Tps.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.Tag_Search))
			{
				text2 += string.Format(" And search =@search", pQbe.Tag_Search);
				val.Add("search", (object)pQbe.Tag_Search, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
		}
		string text3 = (string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy) ? "" : (" order by   " + ((GenericQbeModel)pQbe).OrderBy));
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_TAGMapModel>((IDbConnection)sqlConnection, text + text2 + text3, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static IEnumerable<DIAE_TAGMapModel> GetTagCollectionWithUnit(DIAE_TAGQbeModel qbe)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Expected O, but got Unknown
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected O, but got Unknown
		IList<DIAE_TAGMapModel> list = new List<DIAE_TAGMapModel>();
		IList<DIAE_TAGMapModel> list2 = new List<DIAE_TAGMapModel>();
		IEnumerable<DIAE_TAGMapModel> enumerable = list.AsEnumerable();
		StringBuilder stringBuilder = new StringBuilder();
		DynamicParameters val = new DynamicParameters();
		string arg = "A.tid, A.kid, A.tagnm, A.un, A.sc, B.en, A.cm ,A.reg ,A.tp ";
		stringBuilder.AppendFormat("SELECT {0} FROM DIAE_tag A left join DIAE_un B on  A.un = B.unm ", arg);
		stringBuilder.Append(("MSSQL" == DataHandlerCommon.GetDBType()) ? " WHERE 1=1" : " WHERE 1==1");
		if (qbe != null)
		{
			stringBuilder.Append(" AND A.tid = @tid");
			val.Add("tid", (object)qbe.Tag_ID, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			if (!string.IsNullOrEmpty(qbe.Tag_Kid))
			{
				stringBuilder.Append(" AND A.kid =@kid");
				val.Add("kid", (object)qbe.Tag_Kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
		}
		stringBuilder.Append(" AND A.del='0'");
		stringBuilder.Append(" ORDER BY A.tagnm");
		try
		{
			IEnumerable<DIAE_shifttagextensionMapModel> enumerable2 = null;
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				enumerable2 = SqlMapper.Query<DIAE_shifttagextensionMapModel>((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			if (enumerable2 != null)
			{
				foreach (DIAE_shifttagextensionMapModel item in enumerable2)
				{
					DIAE_TAGMapModel val2 = new DIAE_TAGMapModel();
					val2.Tag_id = ((DIAE_shifttagMapModel)item).tid;
					val2.Tag_Kid = ((DIAE_shifttagMapModel)item).kid;
					val2.Tag_Name = ((DIAE_shifttagMapModel)item).tagnm;
					val2.Tag_Unit = ((DIAE_shifttagMapModel)item).un;
					val2.Tag_Sc = ((DIAE_shifttagMapModel)item).sc;
					val2.Tag_En = item.en;
					val2.Tag_Desc = ((DIAE_shifttagMapModel)item).cm;
					val2.Tag_Tp = ((DIAE_shifttagMapModel)item).tp;
					val2.Tag_Reg = ((DIAE_shifttagMapModel)item).reg;
					list2.Add(val2);
				}
			}
			enumerable = list2.AsEnumerable();
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		if (enumerable.Count() > 0)
		{
			foreach (DIAE_TAGMapModel item2 in enumerable)
			{
				val = new DynamicParameters();
				if (!(item2.Tag_Tp == "Visual"))
				{
					continue;
				}
				stringBuilder = new StringBuilder();
				arg = "A.tid, A.kid, A.tagnm, A.un, A.sc, B.en, A.cm";
				stringBuilder.AppendFormat("SELECT {0} FROM DIAE_tag A left join DIAE_un B on A.un = B.unm ", arg);
				stringBuilder.Append(("MSSQL" == DataHandlerCommon.GetDBType()) ? " WHERE 1=1" : " WHERE 1==1");
				stringBuilder.Append(" AND A.tid =@tid");
				val.Add("tid", (object)item2.Tag_Reg, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				if (!string.IsNullOrEmpty(item2.Tag_Kid))
				{
					stringBuilder.Append(" AND A.kid =@kid");
					val.Add("kid", (object)item2.Tag_Kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
				stringBuilder.Append(" AND A.del='0'");
				stringBuilder.Append(" ORDER BY A.tagnm");
				try
				{
					using SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString);
					foreach (DIAE_shifttagextensionMapModel item3 in SqlMapper.Query<DIAE_shifttagextensionMapModel>((IDbConnection)sqlConnection2, stringBuilder.ToString(), (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null))
					{
						DIAE_TAGMapModel val3 = new DIAE_TAGMapModel();
						val3.Tag_id = ((DIAE_shifttagMapModel)item3).tid;
						val3.Tag_Kid = ((DIAE_shifttagMapModel)item3).kid;
						val3.Tag_Name = ((DIAE_shifttagMapModel)item3).tagnm;
						val3.Tag_Unit = ((DIAE_shifttagMapModel)item3).un;
						val3.Tag_Sc = ((DIAE_shifttagMapModel)item3).sc;
						val3.Tag_En = item3.en;
						val3.Tag_Desc = ((DIAE_shifttagMapModel)item3).cm;
						list.Add(val3);
					}
				}
				catch (Exception ex2)
				{
					Common.writeLog(MethodBase.GetCurrentMethod().Name, ex2.Message);
					throw;
				}
			}
			if (list.Count > 0)
			{
				enumerable = list.AsEnumerable();
			}
		}
		return enumerable;
	}

	public static IEnumerable<deviceTagFilterResultMapModel> getDeviceTagFilter(string key, string keyword, int page, int map_page_size)
	{
		IList<deviceTagFilterResultMapModel> list = new List<deviceTagFilterResultMapModel>();
		IEnumerable<deviceTagFilterResultMapModel> enumerable = null;
		int num = 0;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "";
			int num2 = page;
			if (page >= 0)
			{
				var anon = new
				{
					kid = DaoConst.KidValue,
					key = "a." + key,
					keyword = "%" + keyword + "%"
				};
				text = "select a.tid ,b.itadr as addr ,c.eqnm,c.tp as eqtp ,d.pgnm,a.tagnm,a.reg,a.tp,a.un,a.it,a.ae,a.cm,a.ts from DIAE_tag  a left join DIAE_itnl b on a.tid=b.tfid left join DIAE_eq c on a.eid=c.eid left join DIAE_pg d on c.pgid=d.pgid";
				text += "  where (a.del='0' or a.del='') and a.kid=@kid and (a.tp not in ('SCRIPT', 'DEMAND', 'WEATHER')) and  ";
				string text2 = "";
				text2 = key switch
				{
					"tp" => "a.tp", 
					"un" => "a.un", 
					"cm" => "a.cm", 
					"tagnm" => "a.tagnm", 
					_ => "", 
				};
				text = ((!(text2 == "")) ? (text + " (" + text2 + " LIKE @keyword) ") : (text + " (1<>1) "));
				text += "order by a.tagnm,a.tid";
				enumerable = SqlMapper.Query<deviceTagFilterResultMapModel>((IDbConnection)sqlConnection, text, (object)anon, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				if (enumerable != null && enumerable.Count() > 0)
				{
					num = enumerable.Count() / map_page_size;
					if (enumerable.Count() % map_page_size > 0)
					{
						num++;
					}
					if (num2 > num)
					{
						num2 = num;
					}
					int num3 = (num2 - 1) * map_page_size;
					int num4 = 0;
					num4 = ((num2 * map_page_size <= enumerable.Count()) ? (num2 * map_page_size) : enumerable.Count());
					int num5 = 0;
					foreach (deviceTagFilterResultMapModel item in enumerable)
					{
						item.getpage = num.ToString();
						if (item.eqtp == "Visual")
						{
							DIAE_shifttagMapModel val = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, "select * from DIAE_tag where tid=@tid", (object)new
							{
								tid = item.reg
							}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
							item.un = val.un;
							item.tp = val.tp;
							item.ae = val.ae;
						}
						if (item.un == "script")
						{
							item.eqnm = "Script";
						}
						if (num5 >= num3 && num5 < num4)
						{
							list.Add(item);
						}
						num5++;
					}
				}
			}
		}
		return list.AsEnumerable();
	}

	public static MessageModel CreateTagWithAlm(DIAE_tag_MultiModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlCommand sqlCommand = new SqlCommand();
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlCommand sqlCommand3 = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(connString);
		DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		StringBuilder stringBuilder = new StringBuilder();
		string queryString = "";
		_GetDefaultQueryInfo_shifttag("insert into DIAE_tag ({0}) values ({1});select scope_identity(); ", out queryString, out var paraDic, instance.DIAE_shifttagMap);
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand = new SqlCommand(queryString, sqlConnection);
			foreach (KeyValuePair<string, string> item in paraDic)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Transaction = sqlTransaction;
			Convert.ToInt32(sqlCommand.ExecuteScalar());
			_GetDefaultQueryInfo_alarm("insert into DIAE_alm ({0}) values ({1}); ", out queryString, out paraDic, instance.DIAE_almMap);
			sqlCommand2 = new SqlCommand(queryString, sqlConnection);
			foreach (KeyValuePair<string, string> item2 in paraDic)
			{
				sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
			}
			sqlCommand2.CommandType = CommandType.Text;
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.ExecuteNonQuery();
			if (instance.DIAE_tcvMaps != null)
			{
				foreach (DIAE_tcvMapModel dIAE_tcvMap in instance.DIAE_tcvMaps)
				{
					((DIAE_tcv)dIAE_tcvMap).eid = instance.DIAE_shifttagMap.eid;
					((DIAE_tcv)dIAE_tcvMap).tid = instance.DIAE_shifttagMap.tid;
					((DIAE_tcv)dIAE_tcvMap).kid = instance.DIAE_shifttagMap.kid;
					_GetDefaultQueryInfo_tcv("insert into DIAE_tcv ({0}) values ({1}); ", out queryString, out paraDic, dIAE_tcvMap);
					sqlCommand3 = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item3 in paraDic)
					{
						sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
					}
					sqlCommand3.CommandType = CommandType.Text;
					sqlCommand3.Transaction = sqlTransaction;
					sqlCommand3.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
			Common.writeLog("", stringBuilder.ToString() + "," + ex.StackTrace);
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel CreateTag(DIAE_TAGMapModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(connString);
		DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		string queryString = "";
		sqlConnection.Open();
		StringBuilder stringBuilder = new StringBuilder();
		DIAE_shifttagMapModel val2 = new DIAE_shifttagMapModel();
		val2.eid = instance.Tag_Eqid;
		val2.tbid = instance.Tag_Table;
		val2.reg = instance.Tag_Reg;
		val2.tagnm = instance.Tag_Name;
		val2.un = instance.Tag_Unit;
		val2.sc = instance.Tag_Sc;
		val2.tp = instance.Tag_Tp;
		val2.rw = instance.Tag_Rw;
		val2.search = instance.Tag_Search;
		val2.su = instance.Tag_Su;
		val2.re = instance.Tag_Re;
		val2.ae = instance.Tag_Ae;
		val2.cm = instance.Tag_Desc;
		val2.sts = instance.Tag_Sts;
		val2.it = instance.Tag_It;
		val2.del = instance.Tag_Del;
		val2.ts = Convert.ToDateTime(instance.Tag_ts);
		val2.kid = instance.Tag_Kid;
		val2.abbreviation = instance.Tag_Abbreviation;
		val2.DIACloudTagId = instance.Tag_DIACloudTagId;
		_GetDefaultQueryInfo_shifttag("insert into DIAE_tag ({0}) values ({1});", out queryString, out var paraDic, val2);
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand = new SqlCommand(queryString, sqlConnection);
			foreach (KeyValuePair<string, string> item in paraDic)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
			Common.writeLog("", stringBuilder.ToString() + "," + ex.StackTrace);
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel ModifyTag(DIAE_shifttagMapModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string text = string.Empty;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_shifttagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "tid", ignoreCase: true) == 0 || propertyInfo.Name.Contains("reserve"))
			{
				continue;
			}
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				empty = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}";
			}
			else if (string.Compare(propertyInfo.Name, "kid", ignoreCase: true) == 0)
			{
				empty = gkid;
			}
			else
			{
				empty = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
				if (string.Compare(propertyInfo.Name, "AFDDSuggestion", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "AFDDAbnormal", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "AFDDClassfication", ignoreCase: true) == 0)
				{
					empty = empty.Replace("\n", "<br/>");
				}
			}
			if (empty != null)
			{
				text += string.Format("{0}=@{0},", propertyInfo.Name);
				dictionary.Add($"@{propertyInfo.Name}", empty);
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("update DIAE_tag set ");
		stringBuilder.AppendFormat("{0}", text);
		stringBuilder.AppendFormat(" where tid = {0}", instance.tid);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(connString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
			Common.writeLog("", stringBuilder.ToString() + "," + ex.StackTrace);
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel ModifyTagWithAlm(DIAE_tag_MultiModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string text = string.Empty;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_shifttagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "tid", ignoreCase: true) != 0 && !propertyInfo.Name.Contains("reserve"))
			{
				empty = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance.DIAE_shifttagMap).GetType().GetProperty(propertyInfo.Name).GetValue(instance.DIAE_shifttagMap, null)) : gkid));
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					dictionary.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("update DIAE_tag set ");
		stringBuilder.AppendFormat("{0}", text);
		stringBuilder.AppendFormat(" where tid = {0}", instance.DIAE_shifttagMap.tid);
		SqlCommand sqlCommand = new SqlCommand();
		SqlCommand sqlCommand2 = new SqlCommand();
		new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(connString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			dictionary = new Dictionary<string, string>();
			text = "";
			properties = typeof(DIAE_almMapModel).GetProperties();
			foreach (PropertyInfo propertyInfo2 in properties)
			{
				string empty2 = string.Empty;
				if (string.Compare(propertyInfo2.Name, "tid", ignoreCase: true) != 0 && string.Compare(propertyInfo2.Name, "aid", ignoreCase: true) != 0 && !propertyInfo2.Name.Contains("reserve") && string.Compare(propertyInfo2.Name, "del", ignoreCase: true) != 0)
				{
					empty2 = ((string.Compare(propertyInfo2.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo2.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance.DIAE_almMap).GetType().GetProperty(propertyInfo2.Name).GetValue(instance.DIAE_almMap, null)) : gkid));
					if (empty2 != null)
					{
						text += string.Format("{0}=@{0},", propertyInfo2.Name);
						dictionary.Add($"@{propertyInfo2.Name}", empty2);
					}
				}
			}
			text = text.Remove(text.LastIndexOf(','));
			stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("update DIAE_alm set {0} where {1} ={2} and del='0' ", text, "tid", instance.DIAE_shifttagMap.tid);
			sqlCommand2 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			foreach (KeyValuePair<string, string> item2 in dictionary)
			{
				sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
			}
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.ExecuteNonQuery();
			stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("update DIAE_tcv set del='1' where tid ={0} and del='0' ", instance.DIAE_shifttagMap.tid);
			SqlCommand sqlCommand3 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
			sqlCommand3.Transaction = sqlTransaction;
			sqlCommand3.ExecuteNonQuery();
			if (instance.DIAE_tcvMaps != null)
			{
				foreach (DIAE_tcvMapModel dIAE_tcvMap in instance.DIAE_tcvMaps)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.Append("insert into DIAE_tcv (eid,kid,tid,val,msg,tp,ts,del) values (");
					stringBuilder.AppendFormat("{0},N'{1}',{2},N'{3}',N'{4}',{5},'{6}',{7})", instance.DIAE_shifttagMap.eid, instance.DIAE_shifttagMap.kid, instance.DIAE_shifttagMap.tid, ((DIAE_tcv)dIAE_tcvMap).val, ((DIAE_tcv)dIAE_tcvMap).msg, ((DIAE_tcv)dIAE_tcvMap).tp, $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}", 0);
					SqlCommand sqlCommand4 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
					sqlCommand4.Transaction = sqlTransaction;
					sqlCommand4.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
			Common.writeLog("", stringBuilder.ToString() + "," + ex.StackTrace);
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel BatchCreateTags(IEnumerable<DIAE_tag_MultiModel> tags)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string pattern = "insert into DIAE_tag ({0}) values ({1}); select scope_identity();";
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlCommand sqlCommand = new SqlCommand("", sqlConnection);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (DIAE_tag_MultiModel tag in tags)
			{
				_GetDefaultQueryInfo_Eq(pattern, out var queryString, out var paraDic, tag.DIAE_shifttagMap);
				sqlCommand = new SqlCommand(queryString, sqlConnection);
				sqlCommand.Transaction = sqlTransaction;
				foreach (KeyValuePair<string, string> item in paraDic)
				{
					sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
				}
				Convert.ToInt32(sqlCommand.ExecuteScalar());
			}
			sqlTransaction.Commit();
			return val;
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

	public static DIAE_tag_MultiModel GetTagMultiObject(int pTid, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		DIAE_tag_MultiModel val = new DIAE_tag_MultiModel();
		DIAE_shifttagMapModel dIAE_shifttagMap = new DIAE_shifttagMapModel();
		DIAE_almMapModel dIAE_almMap = new DIAE_almMapModel();
		DynamicParameters val2 = new DynamicParameters();
		IEnumerable<DIAE_tcvMapModel> dIAE_tcvMaps;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = string.Format("select * from DIAE_tag where {0}=@tid and {1} =@kid", "tid", "kid");
			val2.Add("tid", (object)pTid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			dIAE_shifttagMap = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			val2 = new DynamicParameters();
			text = string.Format("select * from  DIAE_alm where {0}=@tid and {1}=@del ", "tid", "del");
			val2.Add("tid", (object)pTid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2.Add("del", (object)"0", (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			dIAE_almMap = SqlMapper.Query<DIAE_almMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			val2 = new DynamicParameters();
			text = string.Format("select * from DIAE_tcv where {0}=@tid and {1}=@del ", "tid", "del");
			val2.Add("tid", (object)pTid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2.Add("del", (object)"0", (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			dIAE_tcvMaps = SqlMapper.Query<DIAE_tcvMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		val.DIAE_almMap = dIAE_almMap;
		val.DIAE_shifttagMap = dIAE_shifttagMap;
		val.DIAE_tcvMaps = dIAE_tcvMaps;
		return val;
	}

	public static MessageModel DeleteTag(string tid, string kid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string cmdText = string.Format("update {0} set {1}=@{1} where {2}=@{2} ", "DIAE_tag", "del", "tid");
		Dictionary<string, string> obj = new Dictionary<string, string>
		{
			{
				string.Format("@{0}", "del"),
				"1"
			},
			{
				string.Format("@{0}", "tid"),
				tid
			}
		};
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		foreach (KeyValuePair<string, string> item in obj)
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
			SqlCommand sqlCommand2 = new SqlCommand(string.Format("update DIAE_alm set del='1' where {0}=@{0}", "tid"), sqlConnection);
			sqlCommand2.Parameters.AddWithValue("target", tid);
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.ExecuteNonQuery();
			SqlCommand sqlCommand3 = new SqlCommand(string.Format("update DIAE_tcv set del='1' where {0}=@{0}", "tid"), sqlConnection);
			sqlCommand3.Parameters.AddWithValue("tid", tid);
			sqlCommand3.Transaction = sqlTransaction;
			sqlCommand3.ExecuteNonQuery();
			sqlTransaction.Commit();
			return val;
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

	public static DIAE_shifttagMapModel GetTagObject(int pTid, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select * from DIAE_tag where {0}=@tid and {1} =@kid", "tid", "kid");
		val.Add("tid", (object)pTid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<DIAE_eqTagHierMapModel> GetEqTagByEqAndTagNames(List<string[]> eqTagNames)
	{
		List<string> list = new List<string>();
		foreach (string[] eqTagName in eqTagNames)
		{
			list.Add($"(eqnm='{eqTagName[0]}' AND tagnm='{eqTagName[1]}')");
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "SELECT tid, tagnm, e.eid, e.eqnm, h.hier_id FROM DIAE_tag t \r\n                        JOIN DIAE_eq e ON t.eid = e.eid\r\n                        JOIN DIAE_pg p ON e.pgid = p.pgid\r\n                        JOIN DIAE_hierarchy h ON p.hier_id = h.hier_id\r\n                        WHERE e.del='0' AND t.del='0' AND t.kid=@kid AND (" + string.Join("OR", list) + ")";
		IEnumerable<DIAE_eqTagHierMapModel> enumerable = SqlMapper.Query<DIAE_eqTagHierMapModel>((IDbConnection)sqlConnection, text, (object)new
		{
			kid = gkid
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		HierarchyService hierarchyService = new HierarchyService();
		foreach (DIAE_eqTagHierMapModel item in enumerable)
		{
			item.hierarchy = string.Join("/", hierarchyService.GetHierarchyStructList(item.hier_id));
		}
		return enumerable;
	}

	public static string CheckTagName(string tagName, int tid, string fieldId, int eid, string editType, string lang)
	{
		string text = "";
		string format = "[\"{0}\",{2},\"* {1}\"]";
		bool flag = false;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			var anon = new
			{
				tagnm = tagName,
				tid = tid,
				eid = eid
			};
			string text2 = "and tid <>@tid";
			string text3 = "Select tagnm from DIAE_tag where tagnm =@tagnm and eid=@eid and del = '0' ";
			if (editType == "Edit")
			{
				text3 += text2;
			}
			IEnumerable<DIAE_shifttagMapModel> enumerable = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text3, (object)anon, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null && enumerable.Count() > 0)
			{
				flag = true;
			}
		}
		string arg = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_name_N", lang);
		string arg2 = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_name_Y", lang);
		if (flag)
		{
			return string.Format(format, fieldId, arg, (!flag).ToString().ToLower());
		}
		return string.Format(format, fieldId, arg2, (!flag).ToString().ToLower());
	}

	public static string CheckTagRegName(string regName, int eid, int tid, string fieldId, string editType, string lang)
	{
		string text = "";
		string format = "[\"{0}\",{2},\"* {1}\"]";
		bool flag = false;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			var anon = new
			{
				reg = regName,
				tid = tid,
				eid = eid
			};
			string text2 = "and tid<>@tid";
			string text3 = "Select reg,eid from DIAE_tag where reg = @reg and eid=@eid and del='0' and it='0' ";
			if (editType == "Edit")
			{
				text3 += text2;
			}
			IEnumerable<DIAE_shifttagMapModel> enumerable = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text3, (object)anon, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null && enumerable.Count() > 0)
			{
				flag = true;
			}
		}
		string arg = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_addr_N", lang);
		string arg2 = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_addr_Y", lang);
		if (flag)
		{
			return string.Format(format, fieldId, arg, (!flag).ToString().ToLower());
		}
		return string.Format(format, fieldId, arg2, (!flag).ToString().ToLower());
	}

	public static DIAE_shifttagMapModel getObjectByEidAndTagname(int eid, string tagnm)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_shifttagMapModel val = new DIAE_shifttagMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, "select * from DIAE_tag where eid=@eid and tagnm=@tagnm", (object)new { eid, tagnm }, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static string CheckTagEngName(string engName, int eid, int tid, string fieldId, string editType, string lang)
	{
		string text = "";
		string format = "[\"{0}\",{2},\"* {1}\"]";
		bool flag = false;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			var anon = new
			{
				tagnm = engName,
				tid = tid,
				eid = eid
			};
			string text2 = "and tid<>@tid";
			string text3 = "Select tagnm,eid from DIAE_tag where tagnm = @tagnm and eid=@eid and del='0' ";
			if (editType == "Edit")
			{
				text3 += text2;
			}
			IEnumerable<DIAE_shifttagMapModel> enumerable = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text3, (object)anon, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null && enumerable.Count() > 0)
			{
				flag = true;
			}
		}
		string arg = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_name_N", lang);
		string arg2 = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_name_Y", lang);
		if (flag)
		{
			return string.Format(format, fieldId, arg, (!flag).ToString().ToLower());
		}
		return string.Format(format, fieldId, arg2, (!flag).ToString().ToLower());
	}

	public static string CheckItadr(string itadr, int itid, string fieldId, string editType, string lang)
	{
		string text = "";
		string format = "[\"{0}\",{2},\"* {1}\"]";
		bool flag = false;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			var anon = new { itadr, itid };
			string text2 = "and itid<>@itid";
			string text3 = "Select itid,tfid from DIAE_itnl where itadr =@itadr ";
			if (editType == "Edit")
			{
				text3 += text2;
			}
			IEnumerable<DIAE_itnlMapModel> enumerable = SqlMapper.Query<DIAE_itnlMapModel>((IDbConnection)sqlConnection, text3, (object)anon, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (enumerable != null && enumerable.Count() > 0)
			{
				flag = true;
			}
		}
		string arg = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_addr_N", lang);
		string arg2 = DataHandlerCommon._GetNode("Errormsg.xml", "Error", "err_addr_Y", lang);
		if (flag)
		{
			return string.Format(format, fieldId, arg, (!flag).ToString().ToLower());
		}
		return string.Format(format, fieldId, arg2, (!flag).ToString().ToLower());
	}

	public static MessageModel DeleteTags(List<int> tids)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string cmdText = string.Format("update {0} set {1}=@{1} where {2}=@{2} ", "DIAE_tag", "del", "tid");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlTransaction sqlTransaction = null;
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (int tid in tids)
			{
				dictionary.Clear();
				dictionary.Add(string.Format("@{0}", "del"), "1");
				dictionary.Add(string.Format("@{0}", "tid"), tid.ToString());
				SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
				}
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
				SqlCommand sqlCommand2 = new SqlCommand(string.Format("update DIAE_alm set del='1' where {0}=@{0}", "tid"), sqlConnection);
				sqlCommand2.Parameters.AddWithValue("@tid", tid);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
				SqlCommand sqlCommand3 = new SqlCommand(string.Format("update DIAE_tcv set del='1' where {0}=@{0}", "tid"), sqlConnection);
				sqlCommand3.Parameters.AddWithValue("@tid", tid);
				sqlCommand3.Transaction = sqlTransaction;
				sqlCommand3.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
			return val;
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
}
