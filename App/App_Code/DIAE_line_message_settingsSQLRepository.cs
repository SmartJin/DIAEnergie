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

public class DIAE_line_message_settingsSQLRepository
{
	private static string connStr = DaoConst.ConnString;

	private const string CreatedFieldName = "Created";

	private const string UpdatedFieldName = "Updated";

	private const string IdFieldName = "Id";

	public static IEnumerable<DIAE_line_message_settingsMapModel> GetCollectionby(DIAE_line_message_settingsQbeModel pQbe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_line_message_settingsMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = " select * from DIAE_line_message_settings where 1=1 and Deleted=0 ";
		if (!string.IsNullOrEmpty(pQbe.Name))
		{
			text += " And Name like @name";
			val.Add("name", (object)(pQbe.Name + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.EventName))
		{
			text += " And EventName like @eventname";
			val.Add("eventname", (object)(pQbe.EventName + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (!string.IsNullOrEmpty(pQbe.WebhooksToken))
		{
			text += " And WebhooksToken = @token";
			val.Add("token", (object)pQbe.WebhooksToken, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		text += " order by name ";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_line_message_settingsMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static MessageModel Modify(DIAE_line_message_settingsMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		_GetDefaultQueryInfo("update DIAE_line_message_settings set {0} where id =" + pInstance.Id, out var queryString, out paraDic, pInstance); //@audit-info SQL注入潜在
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

	public static MessageModel Create(DIAE_line_message_settingsMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		_GetDefaultQueryInfo_Create("insert into DIAE_line_message_settings ({0}) values({1}); select scope_identity();", out var queryString, out paraDic, pInstance);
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
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string text = "";
		text = "update  DIAE_line_message_settings  set Deleted =1  where Id=@id ";
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("id", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			if (SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null) > 0)
			{
				val.IsCompleted = true;
			}
			else
			{
				val.IsCompleted = false;
			}
		}
		return val;
	}

	public static MessageModel DeleteMulti(string ids)
	{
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
			foreach (string value in array2)
			{
				SqlCommand sqlCommand = new SqlCommand("update DIAE_line_message_settings set deleted=1 where id=@id ", sqlConnection);
				sqlCommand.Parameters.AddWithValue("@id", value);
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

	public static DIAE_line_message_settingsMapModel GetObject(int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		DIAE_line_message_settingsMapModel val = new DIAE_line_message_settingsMapModel();
		string text = "select * from DIAE_line_message_settings where id =@id";
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("id", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_line_message_settingsMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	private static void _GetDefaultQueryInfo_Create(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_line_message_settingsMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_line_message_settingsMapModel).GetProperties();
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

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_line_message_settingsMapModel instance)
	{
		string text = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_line_message_settingsMapModel).GetProperties();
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
