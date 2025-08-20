using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_slogSQLRepository
{
	private static string connString = DaoConst.ConnString;

	private const string TsFieldName = "ts";

	private const string KidFieldName = "kid";

	private const string MsgFieldName = "msg";

	private const string TpFieldName = "tp";

	private const string SidFieldName = "sid";

	public static IEnumerable<DIAE_slogMapModel> GetCollectionby(DIAE_slogQbeModel pQbe, string pLang, out int pTotal)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		pTotal = 0;
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select a.sid,a.msg,a.tp,a.ts,b.name as tpnm,a.kid From DIAE_slog a left join DIAE_tp_lang b on a.tp =b.tp Where 1=1 and b.lang=@lang ";
		val.Add("lang", (object)pLang, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.msg))
			{
				text += " And COALESCE(a.msg,'') like  @msg";
				val.Add("msg", (object)("%" + pQbe.msg + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.sid != 0L)
			{
				text += " And a.sid =@sid";
				val.Add("sid", (object)pQbe.sid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.tp != 0)
			{
				text += " And a.tp =@tp";
				val.Add("tp", (object)pQbe.tp, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.edate))
			{
				text += " and a.ts <= @edate";
				val.Add("edate", (object)pQbe.edate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.sdate))
			{
				text += " and a.ts >= @sdate";
				val.Add("sdate", (object)pQbe.sdate, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.msgs != null && pQbe.msgs.Count() > 0)
			{
				string[] array = pQbe.msgs.ToArray();
				text += "And (";
				for (int i = 0; i < array.Count(); i++)
				{
					text = ((i != 0) ? (text + " or ( COALESCE(a.msg,'') like @msg" + i + ")") : (text + " ( COALESCE(a.msg,'') like @msg" + i + ")"));
					val.Add("msg" + i, (object)("%" + array[i] + "%"), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
				text += ")";
			}
			if (!string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy))
			{
				text += $" order by  {((GenericQbeModel)pQbe).OrderBy} ";
			}
		}
		return SqlMapper.Query<DIAE_slogMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static MessageModel Create(DIAE_slog pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		_GetDefaultQueryInfo("insert into DIAE_slog ({0}) values ({1}); ", out var queryString, out var paraDic, pInstance);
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

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_slog instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_slog).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "sid", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	public static IEnumerable<DIAE_slogMapModel> getEventList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_slogMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		val.Add("kid", (object)DaoConst.KidValue, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select top 20 * from DIAE_slog where kid=@kid order by ts desc ";
		return SqlMapper.Query<DIAE_slogMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static MessageModel Delete(int pSid)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Delete from  DIAE_slog where sid=@sid ");
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("sid", (object)pSid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			SqlMapper.Execute((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
		}
		return val;
	}
}
