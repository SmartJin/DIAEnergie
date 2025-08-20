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
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_hdSQLRepository
{
	private static string vConnStr = DaoConst.ConnString;

	private const string HdTableName = "DIAE_hd";

	private const string TsFieldName = "ts";

	private const string Id_cldFieldName = "id_cld";

	private const string KidFieldName = "kid";

	public static void BatchCreate(IEnumerable<DIAE_hdMapModel> batchInstances)
	{
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			DIAE_hdMapModel val = batchInstances.FirstOrDefault();
			DIAE_hd_cldMapModel val2 = DIAE_hd_cldSQLRepository.GetObject(val.id_cld);
			string text = "";
			if (val2 != null && val2.type != "0")
			{
				text = " and cm  like 'ND;%'";
			}
			sqlTransaction = sqlConnection.BeginTransaction();
			SqlCommand sqlCommand = new SqlCommand(string.Format("delete from DIAE_hd where ts between '{0}' and '{1}' and id_cld={2} " + text, val.ts.ToString("yyyy-01-01 00:00:00"), val.ts.ToString("yyyy-12-31 00:00:00"), val.id_cld), sqlConnection); //@audit-info SQL注入潜在
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			foreach (DIAE_hdMapModel batchInstance in batchInstances)
			{
				string queryString = "";
				SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
				if (new SqlCommand(string.Format("select * from DIAE_hd where id_cld={0} and ts='{1}';", batchInstance.id_cld, batchInstance.ts.ToString("yyyy/MM/dd HH:mm:ss")), sqlConnection)
				{
					Transaction = sqlTransaction
				}.ExecuteScalar() != null)
				{
					queryString = string.Format("UPDATE {0} SET {1}=@{1}, {2}=@{2}   WHERE {3}=@{3} and {4}=@{4} ", "DIAE_hd", "cm", "cty", "id_cld", "ts");
					sqlCommand2 = new SqlCommand(queryString, sqlConnection);
					sqlCommand2.Parameters.Clear();
					sqlCommand2.Parameters.AddWithValue("cm", batchInstance.cm);
					sqlCommand2.Parameters.AddWithValue("cty", batchInstance.cty);
					sqlCommand2.Parameters.AddWithValue("id_cld", batchInstance.id_cld);
					sqlCommand2.Parameters.AddWithValue("ts", batchInstance.ts);
				}
				else
				{
					_GetDefaultQueryInfo("insert into DIAE_hd ({0}) values ({1}); ", out queryString, out var paraDic, batchInstance);
					sqlCommand2 = new SqlCommand(queryString, sqlConnection);
					sqlCommand2.Parameters.Clear();
					foreach (KeyValuePair<string, string> item in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item.Key, item.Value);
					}
				}
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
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

	public static IEnumerable<DIAE_hdMapModel> GetCollectionby(DIAE_hdQbeModel pQbe, out int pTotal)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		pTotal = 0;
		IEnumerable<DIAE_hdMapModel> enumerable = null;
		StringBuilder stringBuilder = new StringBuilder();
		DynamicParameters val = new DynamicParameters();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			stringBuilder.Append("select * from diae_hd where 1=1 ");
			if (pQbe.ctys != null)
			{
				stringBuilder.Append(" and cty in @ctys ");
				val.Add("ctys", (object)pQbe.ctys, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.wotype))
			{
				if (pQbe.wotype == "N")
				{
					stringBuilder.Append(" and (cm like 'ND;%' or cty='TW') ");
				}
				else if (pQbe.wotype == "W")
				{
					stringBuilder.Append(" and cm not like 'ND;%' ");
				}
			}
			if (pQbe.id_cld != 0)
			{
				stringBuilder.Append(" and id_cld =@id_cld ");
				val.Add("id_cld", (object)pQbe.id_cld, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.cm))
			{
				stringBuilder.Append(" and cm like @cm ");
				val.Add("cm", (object)(pQbe.cm + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.s_time))
			{
				stringBuilder.Append(" and ts >= @stime");
				val.Add("stime", (object)pQbe.s_time, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.e_time))
			{
				stringBuilder.Append(" and ts <= @etime");
				val.Add("etime", (object)pQbe.e_time, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.id_clds != null && pQbe.id_clds.Count() > 0)
			{
				stringBuilder.Append(" and id_cld in @id_clds ");
				val.Add("id_clds", (object)pQbe.id_clds.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			enumerable = SqlMapper.Query<DIAE_hdMapModel>((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null)
		{
			pTotal = enumerable.Count();
		}
		return enumerable;
	}

	public static DIAE_hdMapModel GetObject(DateTime ts, short id)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select * from {0}  where {1}= @{1} and {2}=@{2}", "DIAE_hd", "id_cld", "ts");
		DynamicParameters val = new DynamicParameters();
		val.Add("id_cld", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("ts", (object)ts, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_hdMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel Create(DIAE_hdMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		_GetDefaultQueryInfo("insert into DIAE_hd ({0}) values({1})", out var queryString, out paraDic, pInstance);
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
		try
		{
			sqlCommand.ExecuteNonQuery();
			return val;
		}
		catch (Exception ex)
		{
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

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_hdMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_hdMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0) ? ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue) : $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}");
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	public static MessageModel Modify(DIAE_hdMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string format = "update DIAE_hd set {0} where id_cld=" + pInstance.id_cld + " and ts ='" + $"{pInstance.ts:yyyy/MM/dd HH:mm:ss}" + "'"; //@audit-info SQL注入潜在
		string text = string.Empty;
		PropertyInfo[] properties = typeof(DIAE_hdMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "id_cld", ignoreCase: true) != 0)
			{
				empty = Convert.ToString(((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null));
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					dictionary.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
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
		try
		{
			sqlCommand.ExecuteNonQuery();
			return val;
		}
		catch (Exception ex)
		{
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

	public static MessageModel Delete(string pTime, short pId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("ts", (object)pTime, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("id_cld", (object)pId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "Delete from  DIAE_hd where ts=@ts and id_cld=@id_cld";
			if (SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null) <= 0)
			{
				val.IsCompleted = false;
			}
		}
		return val;
	}
}
