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
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_weixin_settingsSQLRepository
{
	private static string connStr = DaoConst.ConnString;

	private const string CreatedFieldName = "Created";

	private const string UpdatedFieldName = "Updated";

	private const string IdFieldName = "Id";

	public static IEnumerable<DIAE_weixin_settingsMapModel> GetCollectionby(DIAE_weixin_settingsQbeModel pQbe)
	{
		IEnumerable<DIAE_weixin_settingsMapModel> enumerable = null;
		string text = " select * from DIAE_weixin_settings where 1=1 and Deleted=0 ";
		if (!string.IsNullOrEmpty(pQbe.Name))
		{
			text += $" And Name like '%{pQbe.Name}%'";
		}
		if (!string.IsNullOrEmpty(pQbe.Appid))
		{
			text += $" And Appid like '%{pQbe.Appid}%'";
		}
		if (!string.IsNullOrEmpty(pQbe.Secret))
		{
			text += $" And Secret = '{pQbe.Secret}'";
		}
		if (!string.IsNullOrEmpty(pQbe.TemplateId))
		{
			text += $" And Secret = '{pQbe.TemplateId}'";
		}
		text += ((((GenericQbeModel)pQbe).OrderBy == "") ? "" : $" order by  {((GenericQbeModel)pQbe).OrderBy} ");
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_weixin_settingsMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static MessageModel Modify(DIAE_weixin_settingsMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		_GetDefaultQueryInfo("update DIAE_weixin_settings set {0} where id =" + pInstance.Id, out var queryString, out paraDic, pInstance);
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

	public static MessageModel Create(DIAE_weixin_settingsMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		_GetDefaultQueryInfo_Create("insert into DIAE_weixin_settings ({0}) values({1}); select scope_identity();", out var queryString, out paraDic, pInstance);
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
			val.MessagesDesc = Convert.ToInt32(sqlCommand.ExecuteScalar()).ToString();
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

	public static MessageModel Delete(int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string pError = "";
		string text = "";
		text = $"update  DIAE_weixin_settings  set Deleted =1  where Id={id} ";
		if (ADODBInterface.ExcuteSQL(connStr, text.ToString(), out pError) == -999)
		{
			val.IsCompleted = false;
		}
		val.MessagesDesc = pError;
		return val;
	}

	public static MessageModel DeleteMulti(string ids)
	{//@audit-info SQL注入潜在，但这个路由已经不使用了
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string[] array = ids.Split(';');
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string[] array2 = array;
			foreach (string arg in array2)
			{
				SqlCommand sqlCommand = new SqlCommand($"update DIAE_weixin_settings set deleted=1 where id={arg} ", sqlConnection);
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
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

	public static DIAE_weixin_settingsMapModel GetObject(int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_weixin_settingsMapModel val = new DIAE_weixin_settingsMapModel();
		string text = $"select * from DIAE_weixin_settings where id ={id}";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_weixin_settingsMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	private static void _GetDefaultQueryInfo_Create(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_weixin_settingsMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_weixin_settingsMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string text3;
			if (string.Compare(propertyInfo.Name, "Created", ignoreCase: true) == 0)
			{
				text3 = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else if (string.Compare(propertyInfo.Name, "Updated", ignoreCase: true) == 0)
			{
				text3 = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "Id", ignoreCase: true) == 0)
				{
					continue;
				}
				text3 = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
			}
			if (text3 != null)
			{
				paraDic.Add($"@{propertyInfo.Name}", text3);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_weixin_settingsMapModel instance)
	{
		string text = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_weixin_settingsMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string text2;
			if (string.Compare(propertyInfo.Name, "Created", ignoreCase: true) == 0)
			{
				text2 = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else if (string.Compare(propertyInfo.Name, "Updated", ignoreCase: true) == 0)
			{
				text2 = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "Id", ignoreCase: true) == 0)
				{
					continue;
				}
				text2 = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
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
