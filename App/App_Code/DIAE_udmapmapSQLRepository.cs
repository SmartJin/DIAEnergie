using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class DIAE_udmapmapSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private static string vKid = DataHandlerDBCommon.GetDeviceID();

	private const string UdMapTableName = "DIAE_udmapmap";

	private const string UdMappgMapTableName = "DIAE_udmappgmap";

	private const string UdMaphrefMapTableName = "DIAE_udmaphrefmap";

	private const string HidFieldName = "hid";

	private const string KidFieldName = "kid";

	private const string MidFieldName = "mid";

	private const string PropFieldName = "prop";

	private const string HrefFieldName = "href";

	private const string PgidFieldName = "pgid";

	private const string PgkidFieldName = "pgkid";

	public static MessageModel Delete(string pMid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string pError = "";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Delete from  DIAE_udmapmap where mid='{0}' ", pMid);
		if (ADODBInterface.ExcuteSQL(vConnStr, stringBuilder.ToString(), out pError, vDBType) == -999)
		{
			val.IsCompleted = false;
			val.MessagesDesc = pError;
		}
		return val;
	}

	public static MessageModel Create(DIAE_udmapmapMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string format = "Insert into DIAE_udmapmap({0})values({1});";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text = "";
		string text2 = "";
		PropertyInfo[] properties = typeof(DIAE_udmapmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			empty = Convert.ToString(((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null));
			text += ((text == "") ? propertyInfo.Name : ("," + propertyInfo.Name));
			text2 += ((text2 == "") ? ("@" + propertyInfo.Name) : (",@" + propertyInfo.Name));
			if (empty != null)
			{
				dictionary.Add($"{propertyInfo.Name}", empty);
			}
		}
		SqlTransaction sqlTransaction = null;
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand(string.Format(format, text, text2), sqlConnection);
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

	public static MessageModel Modify(DIAE_udmapmapMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string format = "update DIAE_udmapmap  set {0} where mid='{1}'";
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_udmapmapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			empty = Convert.ToString(((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null));
			if (propertyInfo.Name.ToLower() != "mid" && empty != null)
			{
				dictionary.Add($"{propertyInfo.Name}", empty);
				text += ((text == "") ? (propertyInfo.Name + "=@" + propertyInfo.Name) : ("," + propertyInfo.Name + "=@" + propertyInfo.Name));
			}
		}
		SqlTransaction sqlTransaction = null;
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand(string.Format(format, text, pInstance.mid), sqlConnection);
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
	}

	public static DIAE_udmapmapMapModel GetObject(string pMid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		DIAE_udmapmapMapModel val = new DIAE_udmapmapMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select * from {0} where {1}=@{1} ", "DIAE_udmapmap", "mid");
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("mid", (object)pMid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_udmapmapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}
}
