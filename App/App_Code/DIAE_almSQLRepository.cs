using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels;

public class DIAE_almSQLRepository
{
	private const string FieldAid = "aid";

	private const string FieldTs = "ts";

	private const string FieldTid = "tid";

	private const string FieldKid = "kid";

	private const string TableName = "DIAE_alm";

	private const string FieldReserve1 = "reserve1";

	private const string FieldReserve2 = "reserve2";

	private static readonly string ConnString = DaoConst.ConnString;

	public static MessageModel Modify(DIAE_alm instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string format = "update {0} set {1} where {2}=@{2}";
		string text = string.Empty;
		PropertyInfo propertyInfo = typeof(DIAE_alm).GetProperties().Last();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_alm).GetProperties();
		foreach (PropertyInfo propertyInfo2 in properties)
		{
			string name = propertyInfo2.Name;
			if (string.Compare(name, "aid", StringComparison.OrdinalIgnoreCase) == 0)
			{
				dictionary.Add(name, instance.aid.ToString());
				continue;
			}
			string value = ((string.Compare(name, "ts", StringComparison.OrdinalIgnoreCase) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : Convert.ToString(((object)instance).GetType().GetProperty(name).GetValue(instance, null)));
			dictionary.Add(name, value);
			text = ((!(propertyInfo2 == propertyInfo)) ? (text + string.Format("{0}=@{0}, ", name)) : (text + string.Format("{0}=@{0}", name)));
		}
		format = string.Format(format, "DIAE_alm", text, "aid");
		SqlConnection sqlConnection = new SqlConnection(ConnString);
		try
		{
			SqlCommand sqlCommand = new SqlCommand(format, sqlConnection);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			sqlConnection.Open();
			sqlCommand.ExecuteNonQuery();
			return val;
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static MessageModel Create(DIAE_alm instance)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		PropertyInfo[] properties = typeof(DIAE_alm).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string name = propertyInfo.Name;
			if (string.Compare(name, "aid", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(name, "reserve1", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(name, "reserve2", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value;
				if (string.Compare(name, "ts", StringComparison.OrdinalIgnoreCase) == 0)
				{
					list.Add(name);
					list2.Add($"@{name}");
					value = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}";
				}
				else
				{
					list.Add(name);
					list2.Add($"@{name}");
					value = Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null));
				}
				dictionary.Add(name, value);
			}
		}
		string arg = string.Join(",", list);
		string arg2 = string.Join(",", list2);
		string queryString = string.Format("insert into {0} ({1}) values ({2})", "DIAE_alm", arg, arg2);
		MessageModel val = new MessageModel
		{
			IsCompleted = false
		};
		try
		{
			int num = ADODB_MSSQL.ExecuteSqlWithParameters(ConnString, queryString, dictionary);
			val.MessagesDesc = $"Affected Rows: {num}";
			val.IsCompleted = true;
			return val;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static void UpdateWithTransaction(DIAE_alm instance, SqlConnection connection, SqlTransaction transaction)
	{
		string format = "update {0} set {1} where {2}=@{2}";
		string text = string.Empty;
		PropertyInfo propertyInfo = typeof(DIAE_alm).GetProperties().Last();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_alm).GetProperties();
		foreach (PropertyInfo propertyInfo2 in properties)
		{
			string name = propertyInfo2.Name;
			if (string.Compare(name, "aid", StringComparison.OrdinalIgnoreCase) == 0)
			{
				dictionary.Add(name, instance.aid.ToString());
				continue;
			}
			string value = ((string.Compare(name, "ts", StringComparison.OrdinalIgnoreCase) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : Convert.ToString(((object)instance).GetType().GetProperty(name).GetValue(instance, null)));
			dictionary.Add(name, value);
			text = ((!(propertyInfo2 == propertyInfo)) ? (text + string.Format("{0}=@{0}, ", name)) : (text + string.Format("{0}=@{0}", name)));
		}
		format = string.Format(format, "DIAE_alm", text, "aid");
		try
		{
			SqlCommand sqlCommand = new SqlCommand(format, connection);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.Transaction = transaction;
			sqlCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static void CreateWithTransaction(DIAE_alm instance, SqlConnection connection, SqlTransaction transaction)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		try
		{
			PropertyInfo[] properties = typeof(DIAE_alm).GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				string name = propertyInfo.Name;
				if (string.Compare(name, "aid", StringComparison.OrdinalIgnoreCase) != 0)
				{
					string value = ((string.Compare(name, "ts", StringComparison.OrdinalIgnoreCase) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)));
					list.Add(name);
					list2.Add($"@{name}");
					dictionary.Add(name, value);
				}
			}
			string arg = string.Join(",", list);
			string arg2 = string.Join(",", list2);
			SqlCommand sqlCommand = new SqlCommand(string.Format("insert into {0} ({1}) values ({2})", "DIAE_alm", arg, arg2), connection);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
			}
			sqlCommand.Transaction = transaction;
			sqlCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static void DeleteWithTransaction(int aid, SqlConnection connection, SqlTransaction transaction)
	{
		string cmdText = string.Format("delete {0} where {1}=@{1}", "DIAE_alm", "aid");
		try
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
			sqlCommand.Parameters.AddWithValue("aid", aid);
			sqlCommand.Transaction = transaction;
			sqlCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static DIAE_alm GetObject(int tid, string kid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_alm val = new DIAE_alm();
		string queryString = string.Format("select * from {0} where {1}=@{1} and {2}=@{2} and del<>1", "DIAE_alm", "tid", "kid");
		Dictionary<string, string> paraDict = new Dictionary<string, string>
		{
			{
				"tid",
				tid.ToString()
			},
			{ "kid", kid }
		};
		try
		{
			DataRow dataRow = ADODB_MSSQL.GetDataWithParameters(ConnString, queryString, paraDict).Select().FirstOrDefault();
			if (dataRow == null)
			{
				return null;
			}
			PropertyInfo[] properties = typeof(DIAE_alm).GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				dynamic val2 = dataRow.Field<object>(propertyInfo.Name);
				((object)val).GetType().GetProperty(propertyInfo.Name).SetValue(val, val2, null);
			}
			return val;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static IEnumerable<DIAE_almViewModel> GetAlarmList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_almViewModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		val.Add("kid", (object)DaoConst.KidValue, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "SELECT TOP(20) ahid, ack, eqnm, tagnm, ";
		text += "CASE ast.tp WHEN 1 THEN hhc WHEN 2 THEN hc WHEN 3 THEN lc WHEN 4 THEN llc WHEN 5 THEN hpc WHEN 6 THEN lpc ELSE '' END as msg ";
		text += "FROM DIAE_ast ast JOIN DIAE_alm alm ON alm.tid=ast.tid JOIN DIAE_tag tag ON tag.tid=ast.tid LEFT JOIN DIAE_eq eq ON eq.eid=tag.eid ";
		text += "WHERE ast.cfm IS NULL AND ast.kid=@kid ORDER BY ack DESC";
		return SqlMapper.Query<DIAE_almViewModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}
}
