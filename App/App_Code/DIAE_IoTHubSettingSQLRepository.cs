using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class DIAE_IoTHubSettingSQLRepository
{
	private const string TABLE_NAME = "DIAE_IoTHubSetting";

	private const string FIELD_ID = "sid";

	private const string FIELD_NAME = "name";

	private const string FIELD_CONNKEY = "connKey";

	private const string FIELD_DEVICEID = "deviceId";

	private const string FIELD_DEF = "def";

	private const string FIELD_CERTENABLE = "certEnable";

	private const string FIELD_CERTPATH = "certPath";

	private const string FIELD_TS = "ts";

	private const string FIELD_USERID = "userId";

	private const string FIELD_URL = "url";

	private const string FIELD_CERTPASSWORD = "certPassword";

	private static readonly string connString = DaoConst.ConnString;

	public static IEnumerable<DIAE_IoTHubSettingMapModel> GetCollection()
	{
		string queryString = string.Format("SELECT * FROM {0}", "DIAE_IoTHubSetting");
		return ADODB_MSSQL.GetDataWithParameters(connString, queryString, new Dictionary<string, string>()).AsEnumerable().Select((Func<DataRow, DIAE_IoTHubSettingMapModel>)((DataRow row) => new DIAE_IoTHubSettingMapModel
		{
			sid = row.Field<int>("sid"),
			name = row.Field<string>("name"),
			connKey = row.Field<string>("connKey"),
			deviceId = row.Field<string>("deviceId"),
			def = row.Field<byte>("def"),
			certEnable = row.Field<byte>("certEnable"),
			certPath = row.Field<string>("certPath"),
			ts = row.Field<DateTime>("ts"),
			userId = row.Field<string>("userId"),
			url = row.Field<string>("url")
		}));
	}

	public static IEnumerable<DIAE_IoTHubSettingMapModel> GetAll()
	{
		using SqlConnection sqlConnection = new SqlConnection(connString);
		string text = string.Format("select * from {0} ", "DIAE_IoTHubSetting");
		return SqlMapper.Query<DIAE_IoTHubSettingMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_IoTHubSettingMapModel Get(short sid)
	{
		string queryString = string.Format("SELECT * FROM {0} WHERE sid={1}", "DIAE_IoTHubSetting", sid); //@audit-info SQL注入潜在
		return ADODB_MSSQL.GetDataWithParameters(connString, queryString, new Dictionary<string, string>()).AsEnumerable().Select((Func<DataRow, DIAE_IoTHubSettingMapModel>)((DataRow row) => new DIAE_IoTHubSettingMapModel
		{
			sid = row.Field<int>("sid"),
			name = row.Field<string>("name"),
			connKey = row.Field<string>("connKey"),
			deviceId = row.Field<string>("deviceId"),
			def = row.Field<byte>("def"),
			certEnable = row.Field<byte>("certEnable"),
			certPath = row.Field<string>("certPath"),
			ts = row.Field<DateTime>("ts"),
			userId = row.Field<string>("userId"),
			url = row.Field<string>("url"),
			certPassword = row.Field<string>("certPassword")
		}))
			.SingleOrDefault();
	}

	public static MessageModel Create(DIAE_IoTHubSettingMapModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		string cmdText = string.Format("INSERT INTO {0} ({1},{2},{3},{4},{5},{6},{7},{8},{9},{10}) VALUES (@{1},@{2},@{3},@{4},@{5},@{6},@{7},@{8},@{9},@{10});select scope_identity();", "DIAE_IoTHubSetting", "name", "connKey", "deviceId", "def", "certEnable", "certPath", "ts", "userId", "url", "certPassword");
		SqlConnection sqlConnection = new SqlConnection(connString);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("name", model.name);
			sqlCommand.Parameters.AddWithValue("connKey", model.connKey);
			sqlCommand.Parameters.AddWithValue("deviceId", model.deviceId);
			sqlCommand.Parameters.AddWithValue("def", model.def);
			sqlCommand.Parameters.AddWithValue("certEnable", model.certEnable);
			sqlCommand.Parameters.AddWithValue("certPath", model.certPath);
			sqlCommand.Parameters.AddWithValue("ts", model.ts);
			sqlCommand.Parameters.AddWithValue("userId", model.userId);
			sqlCommand.Parameters.AddWithValue("url", model.url);
			sqlCommand.Parameters.AddWithValue("certPassword", model.certPassword);
			sqlCommand.Transaction = sqlTransaction;
			int num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			sqlTransaction.Commit();
			val.IsCompleted = true;
			val.MessagesDesc = num.ToString();
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel Update(DIAE_IoTHubSettingMapModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		string cmdText = string.Format("UPDATE {0} SET {1}=@{1}, {2}=@{2}, {3}=@{3}, {4}=@{4}, {5}=@{5}, {6}=@{6}, {7}=@{7}, {8}=@{8}, {9}=@{9},{11}=@{11} WHERE {10}=@{10}", "DIAE_IoTHubSetting", "name", "connKey", "deviceId", "def", "certEnable", "certPath", "ts", "userId", "url", "sid", "certPassword");
		SqlConnection sqlConnection = new SqlConnection(connString);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("name", model.name);
			sqlCommand.Parameters.AddWithValue("connKey", model.connKey);
			sqlCommand.Parameters.AddWithValue("deviceId", model.deviceId);
			sqlCommand.Parameters.AddWithValue("def", model.def);
			sqlCommand.Parameters.AddWithValue("certEnable", model.certEnable);
			sqlCommand.Parameters.AddWithValue("certPath", model.certPath);
			sqlCommand.Parameters.AddWithValue("ts", model.ts);
			sqlCommand.Parameters.AddWithValue("userId", model.userId);
			sqlCommand.Parameters.AddWithValue("url", model.url);
			sqlCommand.Parameters.AddWithValue("sid", model.sid);
			sqlCommand.Parameters.AddWithValue("certPassword", model.certPassword);
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
			val.IsCompleted = true;
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static MessageModel Delete(short sid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		string cmdText = string.Format("DELETE FROM {0} WHERE {1} = @{1}", "DIAE_IoTHubSetting", "sid");
		SqlConnection sqlConnection = new SqlConnection(connString);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("sid", sid);
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
			val.IsCompleted = true;
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static DIAE_IoTHubSettingMapModel CheckIoTHubNameExisted(int sid, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		val.Add("sid", (object)sid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("name", (object)name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		IEnumerable<DIAE_IoTHubSettingMapModel> source;
		using (SqlConnection sqlConnection = new SqlConnection(connString))
		{
			string text = string.Format("select * from {0} WHERE  sid<>@sid and name =@name", "DIAE_IoTHubSetting");
			source = SqlMapper.Query<DIAE_IoTHubSettingMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		return source.FirstOrDefault();
	}

	public static MessageModel updateCertFileName(int sid, string fileName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		string cmdText = string.Format("UPDATE {0} SET {1}=@{1} WHERE {2}=@{2}", "DIAE_IoTHubSetting", "certPath", "sid");
		SqlConnection sqlConnection = new SqlConnection(connString);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("certPath", fileName);
			sqlCommand.Parameters.AddWithValue("sid", sid);
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
			val.IsCompleted = true;
		}
		catch (Exception ex)
		{
			sqlTransaction.Rollback();
			val.IsCompleted = false;
			val.MessagesDesc = ex.StackTrace;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}

	public static DIAE_IoTHubSettingMapModel CheckDef(int sid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		val.Add("sid", (object)sid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		IEnumerable<DIAE_IoTHubSettingMapModel> source;
		using (SqlConnection sqlConnection = new SqlConnection(connString))
		{
			string text = "select * from DIAE_IoTHubSetting WHERE def =1 and sid<>@sid ";
			source = SqlMapper.Query<DIAE_IoTHubSettingMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		return source.FirstOrDefault();
	}
}
