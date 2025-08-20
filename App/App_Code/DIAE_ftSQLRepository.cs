using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_ftSQLRepository : DiaSqlRepositoryBase<DIAE_ft>
{
	private const string tableNAME = "DIAE_ft";

	private const string fieldFTID = "ftid";

	private const string fieldKID = "kid";

	private const string fieldUNM = "unm";

	private const string fieldFTL = "ftl";

	private const string fieldFNM = "fnm";

	private const string fieldPGID = "pgid";

	private const string fieldTS = "ts";

	private const string fieldDEL = "del";

	public override IEnumerable<DIAE_ft> GetCollectionBy(GenericQbeModel qbeObj)
	{
		string text = string.Format("SELECT {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7} FROM {8} WHERE 1=1", "ftid", "kid", "unm", "ftl", "fnm", "pgid", "ts", "del", "DIAE_ft");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>(new string[1] { "ftid" });
		PropertyInfo[] properties = typeof(DIAE_ftv2QbeModel).GetProperties(bindFlags);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = ((object)qbeObj).GetType().GetProperty(propertyInfo.Name).GetValue(qbeObj, null);
			if (value != null && (-1 == list.IndexOf(propertyInfo.Name.ToLower()) || Convert.ToInt32(value) != 0))
			{
				text += string.Format(" AND {0}=@{0}", propertyInfo.Name);
				dictionary.Add("@" + propertyInfo.Name, value.ToString());
			}
		}
		if (!string.IsNullOrEmpty(qbeObj.OrderBy))
		{
			text += $" ORDER BY {qbeObj.OrderBy}";
		}
		return (IEnumerable<DIAE_ft>)ADODB_MSSQL.GetDataWithParameters(DiaSqlRepositoryBase<DIAE_ft>.connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_ftv2MapModel>)((DataRow row) => new DIAE_ftv2MapModel
		{
			ftid = row.Field<int>("ftid"),
			kid = DiaSqlRepositoryBase<DIAE_ft>.currentKid,
			unm = row.Field<string>("unm"),
			ftl = row.Field<string>("ftl"),
			fnm = row.Field<string>("fnm"),
			pgid = row.Field<string>("pgid")
		}));
	}

	public IEnumerable<DIAE_ftv2MapModel> GetCollection(string unm, string fnm, string pgid, string kid, string ftid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<DIAE_ftv2MapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "";
		if (!string.IsNullOrEmpty(kid))
		{
			val.Add("kid", (object)kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And kid = @kid ";
		}
		if (!string.IsNullOrEmpty(unm))
		{
			val.Add("unm", (object)unm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And unm = @unm ";
		}
		if (!string.IsNullOrEmpty(fnm))
		{
			val.Add("fnm", (object)fnm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And fnm = @fnm ";
		}
		if (!string.IsNullOrEmpty(ftid))
		{
			val.Add("ftid", (object)ftid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text += " And ftid = @ftid ";
		}
		string text2 = " order by fnm ";
		val.Add("pgid", (object)pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text3 = "SELECT * FROM DIAE_ft WHERE pgid=@pgid and del='0'";
		return SqlMapper.Query<DIAE_ftv2MapModel>((IDbConnection)sqlConnection, text3 + text + text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public MessageModel InsertFavObject(DIAE_ft obj)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		if (obj == null)
		{
			val.IsCompleted = false;
			return val;
		}
		val.IsCompleted = true;
		SqlTransaction sqlTransaction = null;
		SqlConnection sqlConnection = GetSqlConnection();
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			SqlCommand sqlCommand = new SqlCommand(string.Format("INSERT INTO {0} ({1},{2},{3},{4},{5},{6}) values (@{1},@{2},@{3},@{4},@{5},@{6})", "DIAE_ft", "kid", "unm", "ftl", "fnm", "pgid", "ts"), sqlConnection);
			sqlCommand.Parameters.AddWithValue("kid", obj.kid);
			sqlCommand.Parameters.AddWithValue("unm", obj.unm);
			sqlCommand.Parameters.AddWithValue("ftl", obj.ftl);
			sqlCommand.Parameters.AddWithValue("fnm", obj.fnm);
			sqlCommand.Parameters.AddWithValue("pgid", obj.pgid);
			sqlCommand.Parameters.AddWithValue("ts", DataHandlerDBCommon.GetCurrentTime());
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
			sqlTransaction?.Rollback();
			DiaExcUtil.LogException(ex, MethodBase.GetCurrentMethod().Name);
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public MessageModel UpdateFavObject(string kid, int ftid, string fnm = "", string ftl = "")
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		if (ftid == 0)
		{
			val.IsCompleted = false;
			return val;
		}
		SqlTransaction sqlTransaction = null;
		SqlConnection sqlConnection = GetSqlConnection();
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			string cmdText = ((!string.IsNullOrEmpty(ftl)) ? string.Format("UPDATE {0} SET {1}=@{1}, {2}=@{2},{5}=@{5} WHERE {3}=@{3} AND {4}=@{4}", "DIAE_ft", "ftl", "ts", "ftid", "kid", "fnm") : string.Format("UPDATE {0} SET {1}=@{1}, {2}=@{2},{5}=@{5} WHERE {3}=@{3} AND {4}={4}", "DIAE_ft", "del", "ts", "ftid", "kid", "fnm"));
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			if (string.IsNullOrEmpty(ftl))
			{
				sqlCommand.Parameters.AddWithValue("del", '1');
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("ftl", ftl);
			}
			sqlCommand.Parameters.AddWithValue("ts", DataHandlerDBCommon.GetCurrentTime());
			sqlCommand.Parameters.AddWithValue("ftid", ftid);
			sqlCommand.Parameters.AddWithValue("kid", kid);
			sqlCommand.Parameters.AddWithValue("fnm", fnm);
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			sqlTransaction?.Rollback();
			DiaExcUtil.LogException(ex, MethodBase.GetCurrentMethod().Name);
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}
}
