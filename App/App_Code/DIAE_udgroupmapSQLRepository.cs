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

public class DIAE_udgroupmapSQLRepository
{
	private static readonly string connString = DaoConst.ConnString;

	private const string UDGroupMapTableName = "DIAE_udgroupmap";

	private const string GroupidFieldName = "groupid";

	private const string HidFieldName = "hid";

	private const string TsFieldName = "ts";

	private const string KidFieldName = "kid";

	private const string MapidFieldName = "mapid";

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_udgroupmapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udgroupmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "mapid", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	public static MessageModel Create(IEnumerable<DIAE_udgroupmapMapModel> instances)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string cmdText = string.Format("delete DIAE_udgroupmap where {0}=@{0}", "hid");
		SqlConnection sqlConnection = new SqlConnection(connString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("hid", instances.FirstOrDefault().hid);
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			sqlCommand.ExecuteNonQuery();
			foreach (DIAE_udgroupmapMapModel instance in instances)
			{
				cmdText = "insert into DIAE_udgroupmap ({0}) values ({1}); ";
				_GetDefaultQueryInfo(cmdText, out var queryString, out var paraDic, instance);
				SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
				foreach (KeyValuePair<string, string> item in paraDic)
				{
					sqlCommand2.Parameters.AddWithValue(item.Key, item.Value);
				}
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

	public static IEnumerable<DIAE_udgroupmapMapModel> GetCollectionby(DIAE_udgroupmapQbeModel qbe)
	{
		IEnumerable<DIAE_udgroupmapMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "";
		if (!string.IsNullOrEmpty(qbe.hid))
		{
			text = ((text == "") ? $" where  hid ='{qbe.hid}' " : $" and  hid ='{qbe.hid}' ");
		}
		string text2 = string.Format("select * from {0} " + text, "DIAE_udgroupmap");
		return SqlMapper.Query<DIAE_udgroupmapMapModel>((IDbConnection)sqlConnection, text2, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}
}
