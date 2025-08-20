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

public class DIAE_regSQLRepository
{
	private static string connString = DaoConst.ConnString;

	private const string snFieldName = "sn";

	private const string TsFieldName = "ts";

	private const string formulaFieldName = "formula";

	private const string coefficientFieldName = "coefficient";

	private const string constantFieldName = "constant";

	private const string digcoefFieldName = "digcoef";

	public static IEnumerable<DIAE_regMapModel> GetCollectionby(int reg_id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		IEnumerable<DIAE_regMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		DynamicParameters val = new DynamicParameters();
		string text = "select  case CHARINDEX('\u3000', DIAE_reg.sdate) when 0 then DIAE_reg.sdate else cast( substring(DIAE_reg.sdate,1,CHARINDEX('\u3000', DIAE_reg.sdate)) as date)   end as sdate , case CHARINDEX('\u3000', DIAE_reg.edate) when 0 then DIAE_reg.edate else cast( substring(DIAE_reg.edate,1,CHARINDEX('\u3000', DIAE_reg.edate)) as date)   end as edate  ,sn,name,tagtp,tagid,kid,datetp,ts,cm,del,model,yname from DIAE_reg  where sn=@reg_id";
		val.Add("reg_id", (object)reg_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_regMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_regMapModel> GetList()
	{
		IEnumerable<DIAE_regMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "SELECT DIAE_reg.* FROM DIAE_reg inner join DIAE_reg_f on DIAE_reg.sn = DIAE_reg_f.reg_id";
		return SqlMapper.Query<DIAE_regMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_regMapModel> GetListBySn(int sn)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		IEnumerable<DIAE_regMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		DynamicParameters val = new DynamicParameters();
		string text = "SELECT * FROM DIAE_reg inner join DIAE_reg_f  on DIAE_reg.sn = DIAE_reg_f.reg_id WHERE DIAE_reg.sn = @sn";
		val.Add("sn", (object)sn, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_regMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_regMapModel> GetCollectionF(int reg_id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		IEnumerable<DIAE_regMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		DynamicParameters val = new DynamicParameters();
		string text = "select DIAE_reg_f.*,case CHARINDEX('\u3000', DIAE_reg.sdate) when 0 then DIAE_reg.sdate else cast( substring(DIAE_reg.sdate,1,CHARINDEX('\u3000', DIAE_reg.sdate)) as date)   end as sdate , case CHARINDEX('\u3000', DIAE_reg.edate) when 0 then DIAE_reg.edate else cast( substring(DIAE_reg.edate,1,CHARINDEX('\u3000', DIAE_reg.edate)) as date)   end as edate ,DIAE_reg.sn,DIAE_reg.name,DIAE_reg.tagtp,DIAE_reg.tagid,DIAE_reg.kid,DIAE_reg.datetp,DIAE_reg.ts,DIAE_reg.cm,DIAE_reg.del,DIAE_reg.model,DIAE_reg.yname from DIAE_reg_f   inner join DIAE_reg on DIAE_reg.sn = DIAE_reg_f.reg_id where reg_id = @reg_id  order by DIAE_reg.sn";
		val.Add("reg_id", (object)reg_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_regMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_reg_indMapModel> GetCollectionIND(int reg_id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		IEnumerable<DIAE_reg_indMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		DynamicParameters val = new DynamicParameters();
		string text = "select * from DIAE_reg_ind where reg_id = @reg_id  order by sn";
		val.Add("reg_id", (object)reg_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_reg_indMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_regMapModel> GetAll()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<DIAE_regMapModel> enumerable = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		new DynamicParameters();
		string text = "select DIAE_reg.sn as sn , DIAE_reg.name as name,  DIAE_reg.tagid as tagid, DIAE_reg.tagtp as tagtp ,   case CHARINDEX('\u3000', DIAE_reg.sdate) when 0 then DIAE_reg.sdate else cast( substring(DIAE_reg.sdate,1,CHARINDEX('\u3000', DIAE_reg.sdate)) as date)   end as sdate , case CHARINDEX('\u3000', DIAE_reg.edate) when 0 then DIAE_reg.edate else cast( substring(DIAE_reg.edate,1,CHARINDEX('\u3000', DIAE_reg.edate)) as date)   end as edate  ,  DIAE_reg_f.formula as formula , DIAE_reg_f.coefficient as coefficient,  DIAE_reg_f.constant as constant , DIAE_reg_f.verify_r as verify_r, DIAE_reg_f.verify_f as verify_f  from DIAE_reg left join DIAE_reg_f on DIAE_reg.sn = DIAE_reg_f.reg_id  order by DIAE_reg.sn";
		return SqlMapper.Query<DIAE_regMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_regMapModel GetObject(int id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		DIAE_regMapModel val = null;
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		DynamicParameters val2 = new DynamicParameters();
		string text = "SELECT * FROM DIAE_reg WHERE sn = @sn";
		val2.Add("sn", (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_regMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel InsertRegf(DIAE_regMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlCommand sqlCommand = new SqlCommand();
		new SqlCommand();
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(connString);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		string text = "update DIAE_reg set datetp=@datetp,sdate=@sdate,edate=@edate,ts=@ts where  sn=@sn ";
		dictionary.Add("@datetp", pInstance.datetp);
		dictionary.Add("@sdate", $"{Convert.ToDateTime(pInstance.sdate):yyyy-MM-dd}");
		dictionary.Add("@edate", $"{Convert.ToDateTime(pInstance.edate):yyyy-MM-dd}");
		dictionary.Add("@ts", $"{DateTime.Now:yyyy-MM-dd}");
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
			text = "delete FROM DIAE_reg_f WHERE reg_id =@reg_id ";
			SqlCommand sqlCommand3 = new SqlCommand(text, sqlConnection);
			sqlCommand3.Parameters.AddWithValue("@reg_id", pInstance.sn);
			sqlCommand3.Transaction = sqlTransaction;
			sqlCommand3.ExecuteNonQuery();
			text = "Insert into DIAE_reg_f( reg_id , formula , coefficient , constant,verify_r , verify_f , digcoef) Values (@reg_id,@formula,@coefficient,@constant,@verify_r,@verify_f,@digcoef)";
			sqlCommand2.Parameters.AddWithValue("@reg_id", pInstance.sn);
			sqlCommand2.Parameters.AddWithValue("@formula", pInstance.formula);
			sqlCommand2.Parameters.AddWithValue("@coefficient", pInstance.coefficient);
			sqlCommand2.Parameters.AddWithValue("@constant", pInstance.constant);
			sqlCommand2.Parameters.AddWithValue("@verify_r", pInstance.verify_r);
			sqlCommand2.Parameters.AddWithValue("@verify_f", pInstance.verify_f);
			sqlCommand2.Parameters.AddWithValue("@digcoef", pInstance.digcoef);
			sqlCommand2.Transaction = sqlTransaction;
			sqlCommand2.ExecuteNonQuery();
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

	public static MessageModel Delete(int reg_id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		int num = 0;
		DynamicParameters val2 = new DynamicParameters();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "delete  from DIAE_reg where sn = @reg_id ";
			val2.Add("reg_id", (object)reg_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			num = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		if (num != 1)
		{
			val.IsCompleted = false;
		}
		return val;
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_regMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_regMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "sn", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "coefficient", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "constant", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "formula", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "digcoef", StringComparison.OrdinalIgnoreCase) != 0)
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

	private static void _GetDefaultQueryInfo_Regf(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_reg_fMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_reg_fMapModel).GetProperties();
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
