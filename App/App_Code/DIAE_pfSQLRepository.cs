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

public class DIAE_pfSQLRepository
{
	private static string connString = DaoConst.ConnString;

	private const string snFieldName = "sn";

	private const string TsFieldName = "ts";

	public static IEnumerable<DIAE_pfMapModel> GetAll()
	{
		IEnumerable<DIAE_pfMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "SELECT * FROM DIAE_pf  order by name";
		return SqlMapper.Query<DIAE_pfMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_pfMapModel GetObject(int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		DIAE_pfMapModel val2 = new DIAE_pfMapModel();
		val.Add("sn", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "SELECT * FROM DIAE_pf  where sn=@sn";
		return SqlMapper.Query<DIAE_pfMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel Delete(int sn)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DynamicParameters val2 = new DynamicParameters();
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			string text = "Delete FROM DIAE_pf WHERE sn = @sn";
			val2.Add("sn", (object)sn, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		return val;
	}

	public static MessageModel Create(DIAE_pfMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		_GetDefaultQueryInfo("insert into DIAE_pf ({0}) values ({1});select scope_identity(); ", out var queryString, out var paraDic, pInstance);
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

	public static MessageModel Modify(DIAE_pfMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlCommand sqlCommand = new SqlCommand();
		new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(connString);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		string text = "update DIAE_pf set name=@name,sdate=@sdate,edate=@edate,reg_id=@reg_id,ts=@ts,alarm_ck=@alarm_ck,alarm_val=@alarm_val where  sn=@sn ";
		dictionary.Add("@name", pInstance.name);
		dictionary.Add("@ts", $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}");
		dictionary.Add("@reg_id", pInstance.reg_id.ToString());
		dictionary.Add("@alarm_ck", pInstance.alarm_ck);
		dictionary.Add("@sdate", pInstance.sdate);
		dictionary.Add("@edate", pInstance.edate);
		dictionary.Add("@alarm_val", (!pInstance.alarm_val.HasValue) ? "" : pInstance.alarm_val.ToString());
		dictionary.Add("@sn", pInstance.sn.ToString());
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			sqlCommand = new SqlCommand(text, sqlConnection);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			val.MessagesDesc = pInstance.sn.ToString();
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

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_pfMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_pfMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "sn", StringComparison.OrdinalIgnoreCase) != 0)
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
}
