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

public class DIAE_energytypeSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private static string vKid = DataHandlerDBCommon.GetDeviceID();

	private const string TableName = "DIAE_energytype";

	private const string IdFieldName = "egy_id";

	private const string ParentFieldName = "parent";

	private const string NameFieldName = "name";

	private const string TpFieldName = "tp";

	private const string DescrFieldName = "descr";

	private const string TsFieldName = "ts";

	private const string KidFieldName = "kid";

	private const string PathNameFieldName = "path_name";

	private const string ParentNameFieldName = "parentname";

	public static IEnumerable<DIAE_energytypeMapModel> GetRoots()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		new DIAE_energytypeMapModel();
		string queryString = "select * from DIAE_energytype where parent=0";
		IEnumerable<DIAE_energytypeMapModel> enumerable = null;
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(vConnStr, queryString, new Dictionary<string, string>()).AsEnumerable().Select((Func<DataRow, DIAE_energytypeMapModel>)((DataRow row) => new DIAE_energytypeMapModel
			{
				egy_id = row.Field<short>("egy_id"),
				name = row.Field<string>("name"),
				parent = row.Field<short>("parent"),
				tp = row.Field<byte>("tp")
			}));
		}
		catch (Exception ex)
		{
			string name = MethodBase.GetCurrentMethod().Name;
			Common.writeLog(name, name + ":" + ex.Message);
			throw;
		}
	}

	public static DIAE_energytypeMapModel GetObject(short pCateId, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		DIAE_energytypeMapModel val = new DIAE_energytypeMapModel();
		string text = "select a.egy_id,a.name ,a.kid,a.tp,isnull(a.parent,0) as parent,isnull(a.descr,'') as descr, isnull(b.name,'') as parentname ";
		text += " from DIAE_energytype as  a left join DIAE_energytype as b on a.parent =b.egy_id";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		DynamicParameters val2 = new DynamicParameters();
		if (pCateId != 0)
		{
			text2 += " And a.egy_id =@egy_id";
			val2.Add("egy_id", (object)pCateId, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		if (string.IsNullOrEmpty(pKid))
		{
			text2 += " And a.kid =@kid";
			val2.Add("kid", (object)pKid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val = SqlMapper.Query<DIAE_energytypeMapModel>((IDbConnection)sqlConnection, text + text2, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			if (val.egy_id != 0)
			{
				val.path_name = new DiaAM().GetEgyTxtById(val.egy_id.ToString());
			}
		}
		return val;
	}

	public static IEnumerable<DIAE_energytypeMapModel> GetCollectionby(DIAE_energytypeQbeModel pQbe, out int pTotal)
	{
		IEnumerable<DIAE_energytypeMapModel> enumerable = null;
		string pError = "";
		string text = "select egy_id,parent,name,tp,kid,isnull(descr,'') as descr ";
		text += " From DIAE_energytype ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text2 = text2 + " And kid=" + Common._Addquotation(pQbe.kid);
			}
			if (pQbe.egy_id != 0)
			{
				text2 = text2 + " And egy_id =" + pQbe.egy_id;
			}
			if (!string.IsNullOrEmpty(pQbe.name))
			{
				text2 = text2 + " And  name =" + Common._Addquotation(pQbe.name);
			}
			if (pQbe.tp != 0)
			{
				text2 = text2 + " And  tp =" + pQbe.tp;
			}
			if (pQbe.parent != 0)
			{
				text2 = text2 + " And  parent =" + pQbe.parent;
			}
		}
		string text3 = " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		DataTable source = ADODBInterface.OpenDataTable(vConnStr, text + text2 + text3, out pError, vDBType);
		try
		{
			enumerable = source.AsEnumerable().Select((Func<DataRow, DIAE_energytypeMapModel>)((DataRow a) => new DIAE_energytypeMapModel
			{
				tp = a.Field<byte>("tp"),
				name = a.Field<string>("name"),
				egy_id = a.Field<short>("egy_id"),
				parent = a.Field<short>("parent"),
				kid = a.Field<string>("kid"),
				descr = a.Field<string>("descr")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message.ToString());
		}
		pTotal = enumerable.Count();
		return enumerable;
	}

	public static DIAE_energytypeMapModel GetObjectByParentId(short id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_energytypeMapModel val = new DIAE_energytypeMapModel();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_energytypeMapModel>((IDbConnection)sqlConnection, "select * from DIAE_energytype where parent=@parent", (object)new
		{
			parent = id
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel Delete(short id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		int num = 0;
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			val.MessagesDesc = SqlMapper.Execute((IDbConnection)sqlConnection, "delete DIAE_energytype where egy_id=@egy_id", (object)new
			{
				egy_id = id
			}, (IDbTransaction)null, (int?)null, (CommandType?)null).ToString();
		}
		catch (Exception)
		{
			val.IsCompleted = false;
		}
		return val;
	}

	public static MessageModel Create(DIAE_energytypeMapModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		_GetDefaultQueryInfo("insert into DIAE_energytype ({0}) values ({1}); select scope_identity();", out var queryString, out var paraDic, instance);
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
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
			Convert.ToInt32(sqlCommand.ExecuteScalar());
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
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

	public static MessageModel Update(DIAE_energytypeMapModel instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand("update DIAE_energytype set parent=@parent,descr=@descr,tp=@tp,name=@name where egy_id=@egy_id", sqlConnection);
		sqlCommand.Parameters.AddWithValue("parent", instance.parent);
		sqlCommand.Parameters.AddWithValue("descr", instance.descr);
		sqlCommand.Parameters.AddWithValue("tp", instance.tp);
		sqlCommand.Parameters.AddWithValue("name", instance.name);
		sqlCommand.Parameters.AddWithValue("egy_id", instance.egy_id);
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
			return val;
		}
		catch (Exception ex)
		{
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

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_energytypeMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_energytypeMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "egy_id", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "path_name", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, "parentname", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0) ? $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}" : ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : vKid));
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
