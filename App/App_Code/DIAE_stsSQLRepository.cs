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

public class DIAE_stsSQLRepository
{
	private static readonly string connString = DaoConst.ConnString;

	private const string StsTableName = "DIAE_sts";

	private const string TinFieldName = "tin";

	public static DIAE_sts GetObject()
	{
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select {0} from {1} ", "tin", "DIAE_sts");
		return SqlMapper.Query<DIAE_sts>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel Modify(DIAE_sts pModel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		string text = "update DIAE_sts set ";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_sts).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = ((object)pModel).GetType().GetProperty(propertyInfo.Name).GetValue(pModel, null);
			if (value != null)
			{
				text += string.Format(" {0}=@{0}", propertyInfo.Name);
				dictionary.Add("@" + propertyInfo.Name, value.ToString());
			}
		}
		try
		{
			ADODB_MSSQL.ExecuteSqlWithParameters(connString, text, dictionary);
			val.IsCompleted = true;
			return val;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static MessageModel triggerIoTHubSts()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string pSql = "update diae_sts set iothub =1;";
		string pError = "";
		if (ADODB_MSSQL.ExcuteSQL(connString, pSql, out pError) == -999)
		{
			val.IsCompleted = false;
			val.MessagesDesc = pError;
		}
		return val;
	}
}
