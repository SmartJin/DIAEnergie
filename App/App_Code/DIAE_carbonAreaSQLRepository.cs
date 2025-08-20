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

public class DIAE_carbonAreaSQLRepository
{
	private static string vConnStr = DaoConst.ConnString;

	private const string FIELD_TS = "ts";

	private const string FIELD_ID = "id";

	public static DIAE_carbonAreaMapModel getObject(int Id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DIAE_carbonAreaMapModel val = new DIAE_carbonAreaMapModel();
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("Id", (object)Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from  DIAE_carbonArea where Id=@Id  ";
		return SqlMapper.Query<DIAE_carbonAreaMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel Create(DIAE_carbonAreaMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string queryString = "";
		_GetDefaultQueryInfo("insert into DIAE_carbonArea ({0}) values ({1}); ", out queryString, out var paraDic, pInstance);
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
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

	public static MessageModel Modify(DIAE_carbonAreaMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text = string.Empty;
		string format = "update DIAE_carbonArea set {0} where Id=@Id";
		PropertyInfo[] properties = typeof(DIAE_carbonAreaMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "id", ignoreCase: true) != 0)
			{
				empty = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? Convert.ToString(((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null)) : $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					dictionary.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		dictionary.Add(string.Format("@{0}", "Id"), pInstance.Id.ToString());
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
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

	public static MessageModel Delete(List<int> ids)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand("delete DIAE_carbonArea where Id=@Id ", sqlConnection);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (int id in ids)
			{
				sqlCommand.Parameters.Clear();
				sqlCommand.Parameters.AddWithValue("Id", id.ToString());
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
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

	public static IEnumerable<DIAE_carbonAreaMapModel> GetCollectinBy(DIAE_carbonAreaQbeModel qbe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_carbonAreaMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "";
		if (qbe.Id != 0)
		{
			val.Add("Id", (object)qbe.Id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And a.Id =@Id ";
		}
		if (!string.IsNullOrEmpty(qbe.Name))
		{
			val.Add("Name", (object)(qbe.Name + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And Name like @Name ";
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text2 = "select * from  DIAE_carbonArea  where 1=1 " + text;
		return SqlMapper.Query<DIAE_carbonAreaMapModel>((IDbConnection)sqlConnection, text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_carbonAreaMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_carbonAreaMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}";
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
}
