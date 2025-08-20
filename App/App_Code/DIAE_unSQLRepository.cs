using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_unSQLRepository
{
	private static string connString = DaoConst.ConnString;

	private const string UnidFieldName = "unid";

	private const string UnmFieldName = "unm";

	private const string EnFieldName = "en";

	private const string TsFieldName = "ts";

	private const string TpFieldName = "tp";

	private const string CmFieldName = "cm";

	private const string LangFieldName = "lang";

	private const string AbbreviationFieldName = "abbreviation";

	public static IEnumerable<DIAE_unMapModel> GetCollectionby(DIAE_unQbeModel pQbe, out int pTotal)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		pTotal = 0;
		IEnumerable<DIAE_unMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "select * from  (select a.unid,a.unm,a.en,(select cm from DIAE_un_lang where unid=a.unid and lang =@lang) as cm,a.tp ,a.ts,a.abbreviation From DIAE_un a ) as c   Where 1=1 ";
		val.Add("lang", (object)pQbe.lang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.unm))
			{
				text += " And c.unm like @unm";
				val.Add("unm", (object)("%" + pQbe.unm + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.cm))
			{
				text += " And c.cm like @cm";
				val.Add("cm", (object)(pQbe.cm + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.en))
			{
				text += " And c.en =@en";
				val.Add("en", (object)pQbe.en, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.tp))
			{
				text += " And c.tp =@tp";
				val.Add("tp", (object)pQbe.tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			text = text + " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_unMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_unMapModel GetObjectById(int pUnid, string pLang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_unMapModel val = new DIAE_unMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_unMapModel>((IDbConnection)sqlConnection, "Select a.unid,a.unm,a.en,a.tp,(select cm from DIAE_un_lang where unid=a.unid and lang =@lang) as cm ,a.ts,a.abbreviation From DIAE_un a  where a.unid=@unid", (object)new
		{
			unid = pUnid,
			lang = pLang
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static DIAE_unMapModel GetObject(string pUnm, string pLang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_unMapModel val = new DIAE_unMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_unMapModel>((IDbConnection)sqlConnection, "Select a.unid,a.unm,a.en,a.tp,(select cm from DIAE_un_lang where unid=a.unid and lang =@lang) as cm ,a.ts,a.abbreviation From DIAE_un a  where a.unm=@unm", (object)new
		{
			unm = pUnm,
			lang = pLang
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel Create(DIAE_unMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		_GetDefaultQueryInfo("insert into DIAE_un ({0}) values ({1});select scope_identity(); ", out var queryString, out var paraDic, pInstance.DIAE_unMap);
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
			int unid = Convert.ToInt32(sqlCommand.ExecuteScalar());
			if (pInstance.DIAE_unMaps.Count() > 0)
			{
				foreach (DIAE_un_lang dIAE_unMap in pInstance.DIAE_unMaps)
				{
					dIAE_unMap.unid = unid;
					_GetDefaultQueryInfo_lang("insert into DIAE_un_lang ({0}) values ({1}) ", out var queryString2, out paraDic, dIAE_unMap);
					SqlCommand sqlCommand2 = new SqlCommand(queryString2, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel Modify(DIAE_unMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlCommand sqlCommand = new SqlCommand();
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(connString);
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		string text = "update DIAE_un set en=@en,ts=@ts,abbreviation=@abbreviation where  unm=@unm ";
		paraDic.Add("@en", pInstance.DIAE_unMap.en);
		paraDic.Add("@ts", $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
		paraDic.Add("@abbreviation", pInstance.DIAE_unMap.abbreviation);
		paraDic.Add("@unm", pInstance.DIAE_unMap.unm);
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand = new SqlCommand(text, sqlConnection);
			foreach (KeyValuePair<string, string> item in paraDic)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			if (pInstance.DIAE_unMaps.Count() > 0)
			{
				foreach (DIAE_un_lang dIAE_unMap in pInstance.DIAE_unMaps)
				{
					text = "Delete from DIAE_un_lang where unid=@unid and lang=@lang";
					sqlCommand2 = new SqlCommand(text, sqlConnection);
					paraDic.Clear();
					paraDic.Add("@unid", dIAE_unMap.unid.ToString());
					paraDic.Add("@lang", dIAE_unMap.lang);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
					string queryString = "";
					_GetDefaultQueryInfo_lang("insert into DIAE_un_lang ({0}) values ({1}) ", out queryString, out paraDic, dIAE_unMap);
					SqlCommand sqlCommand3 = new SqlCommand(queryString, sqlConnection);
					foreach (KeyValuePair<string, string> item3 in paraDic)
					{
						sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
					}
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
			Common.writeLog("", text + "," + ex.StackTrace);
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel Delete(string pUnm)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlCommand sqlCommand = new SqlCommand();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string cmdText = "Delete from  DIAE_un where unid=@unid";
		dictionary.Add("@unid", pUnm);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand = new SqlCommand(cmdText, sqlConnection);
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
			val.MessagesDesc = ex.Message.ToString();
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_un instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_un).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "unid", StringComparison.OrdinalIgnoreCase) != 0)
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

	private static void _GetDefaultQueryInfo_lang(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_un_lang instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_un_lang).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}
}
