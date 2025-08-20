using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_pgSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private const string PgTableName = "DIAE_pg";

	private const string TsFieldName = "ts";

	private const string pgidFieldName = "pgid";

	private const string KidFieldName = "kid";

	private const string PgnmFieldName = "pgnm";

	private const string CmFieldName = "cm";

	private const string HierFieldName = "hier";

	private const string PwFieldName = "pw";

	private const string PhFieldName = "ph";

	private const string TpFieldName = "tp";

	private const string ImgFieldName = "img";

	private const string IdxFieldName = "idx";

	public static MessageModel Delete(int pgid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		MessageModel val2 = new MessageModel();
		val2.IsCompleted = true;
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			val.Add("pgid", (object)pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			SqlMapper.Execute((IDbConnection)sqlConnection, "delete from DIAE_pg where pgid=@pgid", (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		catch (Exception ex)
		{
			val2.IsCompleted = false;
			val2.MessagesDesc = ex.Message.ToString();
		}
		return val2;
	}

	public static DIAE_pgMapModel GetObject(int pPgid, string pKid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_pgMapModel val = new DIAE_pgMapModel();
		string text = "select pgid,pgnm,kid,hier_id,hier_id as hier ,ph,pw,tp,img ";
		text += " From DIAE_pg ";
		text = ((!(vDBType == "MSSQL")) ? (text + " Where 1==1  ") : (text + " Where 1=1   "));
		string text2 = "and pgid =@pgid and kid =@kid";
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_pgMapModel>((IDbConnection)sqlConnection, text + text2, (object)new
		{
			pgid = pPgid,
			kid = pKid
		}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<DIAE_pg> GetCollection(List<int> pgids)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		IEnumerable<DIAE_pg> result = null;
		if (pgids.Count == 0)
		{
			return result;
		}
		DynamicParameters val = new DynamicParameters();
		val.Add("pgid", (object)pgids, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from diae_pg where del='0' and pgid in @pgid ";
		return SqlMapper.Query<DIAE_pg>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<PageConfigurationInfoMapModel> GetPageConfigurationList(DIAE_pgQbeModel pQbe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		IEnumerable<PageConfigurationInfoMapModel> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		string text = "Select a.pgnm,a.pgid,a.cm,a.pw,a.ph,b.pgid as hm from DIAE_pg a left join DIAE_uspgmap b on a.uid =b.uid Where 1=1 ";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.del))
			{
				text += " And a.del=@del";
				val.Add("del", (object)pQbe.del, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.pgnm))
			{
				text += " And a.pgnm like @pgnm";
				val.Add("pgnm", (object)pQbe.pgnm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.tp))
			{
				text += " And a.tp =@tp";
				val.Add("tp", (object)((pQbe.tp == "ud") ? "" : pQbe.tp), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.hier_id != null && pQbe.hier_id.Count() > 0)
			{
				text += " And  a.hier_id in @hier_id";
				val.Add("hier_id", (object)pQbe.hier_id.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			text = (string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy) ? (text + " order by pgnm ") : (text + " order by  " + ((GenericQbeModel)pQbe).OrderBy));
		}
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<PageConfigurationInfoMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static IEnumerable<DIAE_pgMapModel> GetCollectionby(DIAE_pgQbeModel pQbe, out int pTotal)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		IEnumerable<DIAE_pgMapModel> enumerable = null;
		string text = "select pgid,pgnm,kid,hier_id,ph,pw,tp,img,ts,cm From DIAE_pg Where 1=1";
		if (pQbe != null)
		{
			if (!string.IsNullOrEmpty(pQbe.del))
			{
				text += " And del=@del";
				val.Add("del", (object)pQbe.del, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.pgnm))
			{
				text += " And pgnm like @pgnm";
				val.Add("pgnm", (object)pQbe.pgnm, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.tp))
			{
				text += " And tp =@tp";
				val.Add("tp", (object)((pQbe.tp == "ud") ? "" : pQbe.tp), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.hier_id != null && pQbe.hier_id.Count() > 0)
			{
				text += " And  hier_id in @hier_id";
				val.Add("hier_id", (object)pQbe.hier_id.ToArray(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.pgplayuid != 0)
			{
				text += " And pgid in (select pgid from DIAE_pgplay where uid=@pgplayuid and kid = @kid )";
				val.Add("pgplayuid", (object)pQbe.pgplayuid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				if (!val.ParameterNames.Contains("kid"))
				{
					val.Add("kid", (object)DaoConst.KidValue, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
			}
			if (pQbe.uspgmapuid != 0)
			{
				text += " And pgid in (select pgid from DIAE_uspgmap where uid=@uspgmapuid and kid = @kid )";
				val.Add("uspgmapuid", (object)pQbe.uspgmapuid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				if (!val.ParameterNames.Contains("kid"))
				{
					val.Add("kid", (object)DaoConst.KidValue, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				}
			}
			text = (string.IsNullOrEmpty(((GenericQbeModel)pQbe).OrderBy) ? (text + " order by pgnm ") : (text + " order by  " + ((GenericQbeModel)pQbe).OrderBy));
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_pgMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static MessageModel ModifyHeightWidth(int height, int width, int pgid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("pw", (object)width, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("ph", (object)height, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("pgid", (object)pgid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			string text = " update DIAE_pg set pw =@pw,ph=@ph where pgid=@pgid";
			SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
		}
		return val;
	}

	public static MessageModel Modify(DIAE_pgMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string format = "update DIAE_pg set {0} where pgid=" + pInstance.pgid; //@audit-info SQL注入潜在
		string text = string.Empty;
		byte[] array = new byte[0];
		PropertyInfo[] properties = typeof(DIAE_pgMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string text2 = string.Empty;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				text2 = $"{((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else if (string.Compare(propertyInfo.Name, "img", ignoreCase: true) == 0)
			{
				array = (byte[])((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null);
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "pgid", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "idx", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "hier", ignoreCase: true) == 0)
				{
					continue;
				}
				text2 = Convert.ToString(((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null));
			}
			if (text2 != null)
			{
				text += string.Format("{0}=@{0},", propertyInfo.Name);
				dictionary.Add($"@{propertyInfo.Name}", text2);
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			if (item.Key == "@img")
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.VarBinary).Value = ((array == null) ? new byte[0] : array);
			}
			else if (item.Key == "@ts")
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.DateTime).Value = item.Value;
			}
			else
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.NVarChar, 50).Value = item.Value;
			}
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		try
		{
			sqlCommand.ExecuteNonQuery();
			return val;
		}
		catch (Exception ex)
		{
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

	public static MessageModel Create(DIAE_pgMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		string pattern = "insert into DIAE_pg ({0}) values({1});select scope_identity();";
		byte[] array = new byte[0];
		PropertyInfo[] properties = typeof(DIAE_pgMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, "img", ignoreCase: true) == 0)
			{
				array = (byte[])((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null);
			}
		}
		_GetDefaultQueryInfo(pattern, out var queryString, out paraDic, pInstance);
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			if (item.Key == "@img")
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.VarBinary).Value = ((array == null) ? new byte[0] : array);
			}
			else if (item.Key == "@ts")
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.DateTime).Value = item.Value;
			}
			else
			{
				sqlCommand.Parameters.Add(item.Key, SqlDbType.NVarChar, 50).Value = item.Value;
			}
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		try
		{
			val.MessagesDesc = Convert.ToInt32(sqlCommand.ExecuteScalar()).ToString();
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.IsCompleted = false;
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		if (val.IsCompleted)
		{
			pInstance.pgid = Convert.ToInt32(val.MessagesDesc);
			val.MessagesDesc = DataHandlerCommon.ConvertToJsonString(pInstance);
		}
		return val;
	}

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_pgMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_pgMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "pgid", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "idx", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "hier", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static byte[] GetBytes(string str)
	{
		byte[] array = new byte[str.Length * 2];
		Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
		return array;
	}
}
