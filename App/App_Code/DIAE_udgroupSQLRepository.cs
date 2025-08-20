using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_udgroupSQLRepository
{
	private static readonly string connString = DaoConst.ConnString;

	private const string UDGroupTableName = "DIAE_udgroup";

	private const string UDGroupDetailTableName = "DIAE_udgroupdetail";

	private const string GroupidFieldName = "groupid";

	private const string GroupnameFieldName = "groupname";

	private const string TsFieldName = "ts";

	private const string TidFieldName = "tid";

	private const string HlFieldName = "hl";

	private const string UdtpFieldName = "udtp";

	private const string HtmlFieldName = "html";

	private const string MapHtmlFieldName = "maphtml";

	private const string CmHtmlFieldName = "cm";

	private const string IdFieldName = "id";

	private const string HidFieldName = "hid";

	private const string KidFieldName = "kid";

	private const string MapidFieldName = "mapid";

	private const string hiersFieldName = "hiers";

	public static DIAE_udgroupMultiModel GetMultiObject(int grpid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		DIAE_udgroupMultiModel val = new DIAE_udgroupMultiModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		DIAE_udgroupMapModel val2 = new DIAE_udgroupMapModel();
		IEnumerable<DIAE_udgroupdetailMapModel> enumerable = null;
		IList<DIAE_udgroupdetailMapModel> list = new List<DIAE_udgroupdetailMapModel>();
		string text = string.Format("select {0}, {1} from {2} where {0}=@{0}", "groupid", "groupname", "DIAE_udgroup");
		DynamicParameters val3 = new DynamicParameters();
		val3.Add("groupid", (object)grpid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2 = SqlMapper.Query<DIAE_udgroupMapModel>((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		if (val2 != null && string.IsNullOrEmpty(val2.groupname))
		{
			val2 = null;
		}
		text = string.Format("select {0}, {1},{2},{3},{4},{5},{6},{7},{8} from {9} where {0}=@{0}", "groupid", "id", "tid", "hl", "html", "maphtml", "cm", "udtp", "ts", "DIAE_udgroupdetail");
		val3 = new DynamicParameters();
		val3.Add("groupid", (object)grpid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		enumerable = SqlMapper.Query<DIAE_udgroupdetailMapModel>((IDbConnection)sqlConnection, text, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null).AsEnumerable();
		val.DIAE_udgroupMap = val2;
		if (enumerable.Count() > 0)
		{
			foreach (DIAE_udgroupdetailMapModel item in enumerable)
			{
				string text2 = "";
				string[] array = item.tid.Split(';');
				IEnumerable<hierstag> tagHierbyId = DIAE_tagSQLRepository.getTagHierbyId(array);
				string[] array2 = array;
				foreach (string tid in array2)
				{
					text2 = ((!(text2 == "")) ? (text2 + ";" + tagHierbyId.Where((hierstag a) => a.tid == Convert.ToInt32(tid)).FirstOrDefault().hier_id) : tagHierbyId.Where((hierstag a) => a.tid == Convert.ToInt32(tid)).FirstOrDefault().hier_id.ToString());
				}
				item.hiers = text2;
				list.Add(item);
			}
		}
		val.DIAE_udgroupdetailMaps = list.AsEnumerable();
		return val;
	}

	public static DIAE_udgroupMapModel GetObject(int grpid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		DIAE_udgroupMapModel val = new DIAE_udgroupMapModel();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = string.Format("select {0}, {1} from {2} where {0}=@{0}", "groupid", "groupname", "DIAE_udgroup");
			DynamicParameters val2 = new DynamicParameters();
			val2.Add("groupid", (object)grpid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val = SqlMapper.Query<DIAE_udgroupMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			if (val != null && string.IsNullOrEmpty(val.groupname))
			{
				val = null;
			}
		}
		return val;
	}

	public static IEnumerable<DIAE_udgroupMapModel> GetAll()
	{
		IEnumerable<DIAE_udgroupMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select * from {0}", "DIAE_udgroup");
		return SqlMapper.Query<DIAE_udgroupMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_udgroupMapModel> GetCollectionby(DIAE_udgroupQbeModel pQbe)
	{
		IEnumerable<DIAE_udgroupMapModel> enumerable = null;
		string text = "";
		if (!string.IsNullOrEmpty(pQbe.hid))
		{
			text = ((text == "") ? $" where groupid in (select groupid from DIAE_udgroupmap where hid ='{pQbe.hid}')" : $" and groupid in (select groupid from DIAE_udgroupmap where hid ='{pQbe.hid}')");
		}
		if (!string.IsNullOrEmpty(pQbe.groupname))
		{
			text = ((text == "") ? $" where groupname ='{pQbe.groupname}'" : $" and groupname ='{pQbe.groupname}'");
		}
		if (pQbe.groupid != 0)
		{
			text = ((text == "") ? $" where groupid ={pQbe.groupid}" : $" and groupid ={pQbe.groupid}");
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text2 = string.Format("select * from {0} " + text, "DIAE_udgroup");
		return SqlMapper.Query<DIAE_udgroupMapModel>((IDbConnection)sqlConnection, text2, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_udgroupMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udgroupMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "groupid", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "hiers", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_detail(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_udgroupdetailMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udgroupdetailMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "id", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "hiers", ignoreCase: true) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_map(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_udgroupmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udgroupmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "mapid", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	public static MessageModel Create(DIAE_udgroupMultiModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		_GetDefaultQueryInfo("insert into DIAE_udgroup ({0}) values ({1}); select scope_identity();", out var queryString, out var paraDic, instance.DIAE_udgroupMap);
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
			int groupid = Convert.ToInt32(sqlCommand.ExecuteScalar());
			if (instance.DIAE_udgroupdetailMaps != null)
			{
				foreach (DIAE_udgroupdetailMapModel dIAE_udgroupdetailMap in instance.DIAE_udgroupdetailMaps)
				{
					dIAE_udgroupdetailMap.groupid = groupid;
					_GetDefaultQueryInfo_detail("insert into DIAE_udgroupdetail({0})values({1})", out queryString, out paraDic, dIAE_udgroupdetailMap);
					SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
			val.MessagesDesc = groupid.ToString();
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

	public static MessageModel Modify(DIAE_udgroupMultiModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		MessageModel val = new MessageModel
		{
			IsCompleted = true
		};
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		string format = "update DIAE_udgroup set {0} where groupid=" + instance.DIAE_udgroupMap.groupid;
		string text = string.Empty;
		PropertyInfo[] properties = typeof(DIAE_udgroupMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "groupid", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "hiers", ignoreCase: true) != 0)
			{
				empty = Convert.ToString(((object)instance.DIAE_udgroupMap).GetType().GetProperty(propertyInfo.Name).GetValue(instance.DIAE_udgroupMap, null));
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					paraDic.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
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
			sqlCommand = new SqlCommand(string.Format("delete DIAE_udgroupdetail where {0}=@{0}", "groupid"), sqlConnection);
			sqlCommand.Parameters.AddWithValue("groupid", instance.DIAE_udgroupMap.groupid);
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			if (instance.DIAE_udgroupdetailMaps.Count() != 0)
			{
				foreach (DIAE_udgroupdetailMapModel dIAE_udgroupdetailMap in instance.DIAE_udgroupdetailMaps)
				{
					format = "insert into DIAE_udgroupdetail ({0}) values({1})";
					_GetDefaultQueryInfo_detail(format, out var queryString, out paraDic, dIAE_udgroupdetailMap);
					SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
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

	public static MessageModel Delete(int groupid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string cmdText = string.Format("delete DIAE_udgroup  where {0}=@{0} ", "groupid");
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			string.Format("@{0}", "groupid"),
			groupid.ToString()
		} };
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

	public static MessageModel UpdateUdMap(IList<DIAE_udgroupmapMapModel> instances)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		SqlTransaction sqlTransaction = null;
		SqlConnection sqlConnection = new SqlConnection(connString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (DIAE_udgroupmapMapModel instance in instances)
			{
				SqlCommand sqlCommand = new SqlCommand(" delete from DIAE_udgroupmap where {0}=@{0} and {1}=@{1} ", sqlConnection);
				sqlCommand.Parameters.AddWithValue("hid", instance.hid);
				sqlCommand.Parameters.AddWithValue("groupid", instance.groupid);
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
				string queryString = "";
				_GetDefaultQueryInfo_map("insert into DIAE_udgroupmap ({0})values({1})", out queryString, out var paraDic, instance);
				sqlCommand = new SqlCommand(queryString, sqlConnection);
				foreach (KeyValuePair<string, string> item in paraDic)
				{
					sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
				}
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
			}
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
}
