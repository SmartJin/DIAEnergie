using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_pf_exSQLRepository
{
	private static string connString = DaoConst.ConnString;

	private const string snFieldName = "sn";

	private const string TsFieldName = "ts";

	public static IEnumerable<DIAE_pf_exMapModel> GetCollecgtionBy(DIAE_pf_exQbeModel qbe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_pf_exMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "select  * from DIAE_pf_ex where 1=1";
		if (qbe.pfid != 0)
		{
			val.Add("pfid", (object)qbe.pfid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " and pfid=@pfid ";
		}
		if (qbe.reg_ind_id != 0)
		{
			val.Add("reg_ind_id", (object)qbe.reg_ind_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " and reg_ind_id=@reg_ind_id ";
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_pf_exMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static MessageModel Delete(int pfid)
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
			string text = "Delete FROM DIAE_pf_ex WHERE pfid = @pfid";
			val2.Add("pfid", (object)pfid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		return val;
	}

	public static MessageModel Create(DIAE_pf_exMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		_GetDefaultQueryInfo("insert into DIAE_pf_ex ({0}) values ({1});select scope_identity(); ", out var queryString, out var paraDic, pInstance);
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

	public static MessageModel Modify(DIAE_pf_exMapModel pInstance)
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
		string text = "update DIAE_pf_ex set date=@date,data=@data,reg_ind_id=@reg_ind_id,data_cal=@data_cal,pfid=@pf_id,del=@del where  sn=@sn ";
		dictionary.Add("@date", pInstance.date);
		dictionary.Add("@data", pInstance.data);
		dictionary.Add("@reg_ind_id", pInstance.reg_ind_id.ToString());
		dictionary.Add("@data_cal", pInstance.data_cal);
		dictionary.Add("@pf_id", pInstance.pfid.ToString());
		dictionary.Add("@del", pInstance.del);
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

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_pf_exMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_pf_exMapModel).GetProperties();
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
