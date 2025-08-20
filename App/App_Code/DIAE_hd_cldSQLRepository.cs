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
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_hd_cldSQLRepository
{
	private static string vConnStr = DaoConst.ConnString;

	private static string vKid = DaoConst.KidValue;

	private static string vCty = DaoConst.CTY;

	private static string Hd_CldTableName = "DIAE_hd_cld";

	private static string HdTableName = "DIAE_hd";

	private static string CmFieldName = "cm";

	private static string CtyFieldName = "cty";

	private static string Id_cldFieldName = "id_cld";

	private static string IdFieldName = "id";

	private const string TsFieldName = "ts";

	private const string KidFieldName = "kid";

	public static DIAE_hd_cldMapModel GetObject(short id)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = string.Format("select * from {0}  where {1}= @{1}", Hd_CldTableName, IdFieldName);
		DynamicParameters val = new DynamicParameters();
		val.Add(IdFieldName, (object)id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_hd_cldMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<DIAE_hd_cldMapModel> GetCollectionby(DIAE_hd_cldQbeModel pQbe, out int pTotal)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		pTotal = 0;
		IEnumerable<DIAE_hd_cldMapModel> enumerable = null;
		StringBuilder stringBuilder = new StringBuilder();
		DynamicParameters val = new DynamicParameters();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			stringBuilder.Append("select * from diae_hd_cld where 1=1 ");
			if (!string.IsNullOrEmpty(pQbe.name))
			{
				stringBuilder.Append(" and name=@name ");
				val.Add("name", (object)pQbe.name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.id != 0)
			{
				stringBuilder.Append(" and id =@id ");
				val.Add("id", (object)pQbe.id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.type))
			{
				stringBuilder.Append(" and type=@type ");
				val.Add("type", (object)pQbe.type, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.def))
			{
				stringBuilder.Append(" and def= @def ");
				val.Add("def", (object)pQbe.def, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (!string.IsNullOrEmpty(pQbe.descri))
			{
				stringBuilder.Append(" and descri = @descri");
				val.Add("descri", (object)pQbe.descri, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			if (pQbe.ids != null && pQbe.ids.Count() > 0)
			{
				stringBuilder.AppendFormat(" and id in @ids");
				val.Add("ids", (object)pQbe.ids, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			enumerable = SqlMapper.Query<DIAE_hd_cldMapModel>((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null)
		{
			pTotal = enumerable.Count();
		}
		return enumerable;
	}

	public static MessageModel Delete(int pCid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Delete from  DIAE_hd_cld where id=@id ");
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("id", (object)pCid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			if (SqlMapper.Execute((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null) > 0)
			{
				val.IsCompleted = true;
			}
			else
			{
				val.IsCompleted = false;
			}
		}
		return val;
	}

	public static MessageModel Create(int pYear, DIAE_hd_cldMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		_GetDefaultQueryInfo("insert into DIAE_hd_cld ({0}) values({1}); select scope_identity();", out var queryString, out paraDic, pInstance);
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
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
			sqlTransaction = sqlConnection.BeginTransaction();
			if (pInstance.def == "1")
			{
				SqlCommand sqlCommand2 = new SqlCommand($"update {Hd_CldTableName} set def= '0' where def='1' ", sqlConnection);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			sqlCommand.Transaction = sqlTransaction;
			int num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			val.MessagesDesc = num.ToString();
			foreach (DIAE_hdMapModel item2 in DataHandlerCommon._ReturnHoliday(pYear, pInstance.type))
			{
				SqlCommand sqlCommand3 = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}, {5}) values (@{1}, @{2}, @{3}, @{4}, @{5})", HdTableName, "ts", CmFieldName, CtyFieldName, "kid", Id_cldFieldName), sqlConnection);
				sqlCommand3.Parameters.AddWithValue("ts", item2.ts);
				sqlCommand3.Parameters.AddWithValue(CmFieldName, item2.cm);
				sqlCommand3.Parameters.AddWithValue(CtyFieldName, item2.cty);
				sqlCommand3.Parameters.AddWithValue(Id_cldFieldName, num);
				sqlCommand3.Parameters.AddWithValue("kid", vKid);
				sqlCommand3.Transaction = sqlTransaction;
				sqlCommand3.ExecuteNonQuery();
			}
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

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_hd_cldMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_hd_cldMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, IdFieldName, ignoreCase: true) == 0)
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

	public static MessageModel Modify(int pYear, DIAE_hd_cldMapModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		DIAE_hd_cldMapModel val2 = GetObject(pInstance.id);
		string format = "update DIAE_hd_cld set {0} where id=" + pInstance.id; //@audit-info SQL注入潜在
		string text = string.Empty;
		PropertyInfo[] properties = typeof(DIAE_hd_cldMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, IdFieldName, ignoreCase: true) != 0)
			{
				empty = Convert.ToString(((object)pInstance).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance, null));
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					dictionary.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		IList<DIAE_hdMapModel> list = new List<DIAE_hdMapModel>();
		try
		{
			if (pInstance.def == "1")
			{
				SqlCommand sqlCommand2 = new SqlCommand($"update {Hd_CldTableName} set def= '0' where def='1' ", sqlConnection);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			sqlCommand.ExecuteNonQuery();
			if (pInstance.type != "0" && pInstance.type != val2.type)
			{
				SqlCommand sqlCommand3 = new SqlCommand(string.Format("delete from {0} where id_cld={1} and  ts between '{2}' and '{3}' and cty in('Sat','Sun') ", HdTableName, pInstance.id, pYear + "-01-01 00:00:00", pYear + "-12-31 00:00:00"), sqlConnection);
				sqlCommand3.Transaction = sqlTransaction;
				sqlCommand3.ExecuteNonQuery();
				foreach (DIAE_hdMapModel item2 in DataHandlerCommon._ReturnHoliday(pYear, pInstance.type))
				{
					SqlCommand sqlCommand4 = new SqlCommand(string.Format("select * from DIAE_hd where {0}=@{0} and {1}=@{1}", "ts", Id_cldFieldName), sqlConnection);
					sqlCommand4.Parameters.AddWithValue("ts", item2.ts);
					sqlCommand4.Parameters.AddWithValue(Id_cldFieldName, pInstance.id);
					sqlCommand4.Transaction = sqlTransaction;
					SqlDataReader sqlDataReader = sqlCommand4.ExecuteReader();
					if (!sqlDataReader.HasRows)
					{
						list.Add(item2);
					}
					sqlDataReader.Close();
				}
				foreach (DIAE_hdMapModel item3 in list)
				{
					SqlCommand sqlCommand5 = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}, {5}) values (@{1}, @{2}, @{3}, @{4}, @{5})", HdTableName, "ts", CmFieldName, CtyFieldName, "kid", Id_cldFieldName), sqlConnection);
					sqlCommand5.Parameters.AddWithValue("ts", item3.ts);
					sqlCommand5.Parameters.AddWithValue(CmFieldName, item3.cm);
					sqlCommand5.Parameters.AddWithValue(CtyFieldName, item3.cty);
					sqlCommand5.Parameters.AddWithValue(Id_cldFieldName, pInstance.id);
					sqlCommand5.Parameters.AddWithValue("kid", vKid);
					sqlCommand5.Transaction = sqlTransaction;
					sqlCommand5.ExecuteNonQuery();
				}
			}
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

	public static MessageModel SetDefault(int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string cmdText = "update DIAE_hd_cld set def=1 where id=" + id;
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		try
		{
			if (sqlCommand.ExecuteNonQuery() == 1)
			{
				val.IsCompleted = true;
			}
			else
			{
				val.IsCompleted = false;
			}
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
		return val;
	}
}
