using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class DIAE_shiftSQLRepository
{
	private const string TABLE_NAME = "DIAE_shift";

	private const string FIELD_ID = "sid";

	private const string FIELD_NAME = "name";

	private const string FIELD_STIME = "start_time";

	private const string FIELD_ETIME = "end_time";

	private const string FIELD_WORK_DAYS = "work_days";

	private const string FIELD_REST_DAYS = "rest_days";

	private const string FIELD_SDATE = "start_date";

	private static readonly string connString = DaoConst.ConnString;

	public static IEnumerable<DIAE_shiftMapModel> GetCollection()
	{
		string queryString = string.Format("SELECT * FROM {0}", "DIAE_shift");
		return ADODB_MSSQL.GetDataWithParameters(connString, queryString, new Dictionary<string, string>()).AsEnumerable().Select((Func<DataRow, DIAE_shiftMapModel>)((DataRow row) => new DIAE_shiftMapModel
		{
			sid = row.Field<short>("sid"),
			name = row.Field<string>("name"),
			start_time = row.Field<short>("start_time"),
			end_time = row.Field<short>("end_time"),
			work_days = row.Field<byte>("work_days"),
			rest_days = row.Field<byte>("rest_days"),
			start_date = row.Field<DateTime?>("start_date")
		}));
	}

	public static IEnumerable<DIAE_shiftMapModel> GetAll(out int pTotal)
	{
		pTotal = 0;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select * from {0} ", "DIAE_shift");
		IEnumerable<DIAE_shiftMapModel> enumerable = SqlMapper.Query<DIAE_shiftMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		if (enumerable != null)
		{
			pTotal = enumerable.Count();
		}
		return enumerable;
	}

	public static DIAE_shiftMapModel Get(short sid)
	{
		string queryString = string.Format("SELECT * FROM {0} WHERE sid={1}", "DIAE_shift", sid);
		return ADODB_MSSQL.GetDataWithParameters(connString, queryString, new Dictionary<string, string>()).AsEnumerable().Select((Func<DataRow, DIAE_shiftMapModel>)((DataRow row) => new DIAE_shiftMapModel
		{
			sid = row.Field<short>("sid"),
			name = row.Field<string>("name"),
			start_time = row.Field<short>("start_time"),
			end_time = row.Field<short>("end_time"),
			work_days = row.Field<byte>("work_days"),
			rest_days = row.Field<byte>("rest_days"),
			start_date = row.Field<DateTime?>("start_date")
		}))
			.SingleOrDefault();
	}

	public static MessageModel Create(DIAE_shiftMapModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		string cmdText = string.Format("INSERT INTO {0} ({1},{2},{3},{4},{5},{6}) VALUES (@{1},@{2},@{3},@{4},@{5},@{6})", "DIAE_shift", "name", "start_time", "end_time", "work_days", "rest_days", "start_date");
		SqlConnection sqlConnection = new SqlConnection(connString);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("name", model.name);
			sqlCommand.Parameters.AddWithValue("start_time", model.start_time);
			sqlCommand.Parameters.AddWithValue("end_time", model.end_time);
			sqlCommand.Parameters.AddWithValue("work_days", model.work_days);
			sqlCommand.Parameters.AddWithValue("rest_days", model.rest_days);
			sqlCommand.Parameters.AddWithValue("start_date", ((object)model.start_date) ?? DBNull.Value);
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

	public static MessageModel Update(DIAE_shiftMapModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		string cmdText = string.Format("UPDATE {0} SET {1}=@{1}, {2}=@{2}, {3}=@{3}, {4}=@{4}, {5}=@{5}, {6}=@{6} WHERE {7}=@{7}", "DIAE_shift", "name", "start_time", "end_time", "work_days", "rest_days", "start_date", "sid");
		SqlConnection sqlConnection = new SqlConnection(connString);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("name", model.name);
			sqlCommand.Parameters.AddWithValue("start_time", model.start_time);
			sqlCommand.Parameters.AddWithValue("end_time", model.end_time);
			sqlCommand.Parameters.AddWithValue("work_days", model.work_days);
			sqlCommand.Parameters.AddWithValue("rest_days", model.rest_days);
			sqlCommand.Parameters.AddWithValue("start_date", ((object)model.start_date) ?? DBNull.Value);
			sqlCommand.Parameters.AddWithValue("sid", model.sid);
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
		string cmdText = string.Format("DELETE FROM {0} WHERE {1} = @{1}", "DIAE_shift", "sid");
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
}
