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
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_eccoefficientSQLRepository
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private static string EccoefficientTableName = "DIAE_eccoefficient";

	private static string EccidFieldName = "eccid";

	private static string EcchidFieldName = "ecchid";

	private static string EcceidFieldName = "ecceid";

	private static string NameFieldName = "name";

	private static string UnitFieldName = "unit";

	private static string ReferenceFieldName = "ecc_reference";

	private static string KidFieldName = "kid";

	private static string EccKidFieldName = "ecckid";

	private static string EgyKidFieldName = "egykid";

	private static string EgyNameFieldName = "egy_name";

	private static string TsFieldName = "ts";

	private static string EccDateFieldName = "eccdate";

	private static string EgyIdFieldName = "egy_id";

	public static DIAE_eccoefficientMultiModel getMultiObject(int eccid, int year)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		DIAE_eccoefficientMultiModel val = new DIAE_eccoefficientMultiModel();
		IEnumerable<DIAE_eccyearmonthlistmap> enumerable = null;
		IList<DIAE_eccyearmonthlistmap> list = new List<DIAE_eccyearmonthlistmap>();
		val.DIAE_EccoefficientMap = new DIAE_eccoefficientMapModel();
		string text = "";
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			text = "select * from DIAE_eccoefficient where eccid=@eccid";
			DynamicParameters val2 = new DynamicParameters();
			val2.Add("eccid", (object)eccid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.DIAE_EccoefficientMap = SqlMapper.Query<DIAE_eccoefficientMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			text = "select a.*,b.name as egy_name from DIAE_eccenergytypemap a left join DIAE_energytype b on a.egy_id=b.egy_id where eccid=@eccid";
			val2 = new DynamicParameters();
			val2.Add("eccid", (object)eccid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.DIAE_eccenergytypemapMaps = SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			if (val.DIAE_eccenergytypemapMaps != null)
			{
				foreach (DIAE_eccenergytypemapMapModel dIAE_eccenergytypemapMap in val.DIAE_eccenergytypemapMaps)
				{
					text = "select a.*,b.egy_id from DIAE_eccyearmonthlistmap a left join DIAE_eccenergytypemap b on a.ecceid=b.ecceid where a.ecceid=@ecceid and a.year=@year";
					val2 = new DynamicParameters();
					val2.Add("ecceid", (object)dIAE_eccenergytypemapMap.ecceid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					val2.Add("year", (object)year, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					enumerable = SqlMapper.Query<DIAE_eccyearmonthlistmap>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
					if (enumerable == null)
					{
						continue;
					}
					foreach (DIAE_eccyearmonthlistmap item in enumerable)
					{
						list.Add(item);
					}
				}
				val.DIAE_eccyearmonthlistmapMaps = list?.AsEnumerable();
			}
		}
		return val;
	}

	public static IList<DIAE_eccyearmonthlistmap> getByYearEcceid(int year, int ecceid)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		IEnumerable<DIAE_eccyearmonthlistmap> enumerable = null;
		string text = "select val from DIAE_eccyearmonthlistmap where year=@year and ecceid=@ecceid";
		DynamicParameters val = new DynamicParameters();
		val.Add("year", (object)year, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("ecceid", (object)ecceid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_eccyearmonthlistmap>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		return enumerable?.ToList();
	}

	public static DIAE_eccyearmonthlistmap getByYearMonthEcceid(int year, short month, int ecceid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		DIAE_eccyearmonthlistmap val = new DIAE_eccyearmonthlistmap();
		string text = "select val from DIAE_eccyearmonthlistmap where year=@year and ecceid=@ecceid and month=@month";
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("year", (object)year, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("ecceid", (object)ecceid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("month", (object)month, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_eccyearmonthlistmap>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel checkEccYearExisted(int eccid, int year)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("eccid", (object)eccid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("year", (object)year, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "select * from DIAE_eccoefficient a left join DIAE_eccenergytypemap b on  a.eccid=b.eccid left join DIAE_eccyearmonthlistmap c on b.ecceid=c.ecceid where a.eccid=@eccid and c.year=@year ";
			if (SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault() != null)
			{
				val.IsCompleted = true;
			}
		}
		return val;
	}

	public static MessageModel checkEccNameExisted(string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("name", (object)name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = "select * from DIAE_eccoefficient where name=@name ";
			if (SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault() != null)
			{
				val.IsCompleted = true;
			}
		}
		return val;
	}

	public static DIAE_eccenergytypemapMapModel getByNameAndEgyId(string name, int egyid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		DIAE_eccenergytypemapMapModel val = new DIAE_eccenergytypemapMapModel();
		string text = "select ecceid from DIAE_eccenergytypemap where kid=@kid and eccid in(select eccid from DIAE_eccoefficient where kid=@kid and name=@name) and egy_id=@egyid";
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("name", (object)name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("egyid", (object)egyid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("kid", (object)DaoConst.KidValue, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static MessageModel UpdateDIAE_eccyearmonthlistmap(DIAE_eccyearmonthlistmap obj)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string text = "update DIAE_eccyearmonthlistmap set val=@val where ecceid=@ecceid and year=@year and month=@month";
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("ecceid", (object)obj.ecceid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("year", (object)obj.year, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("month", (object)obj.month, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			try
			{
				SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
			}
			catch (Exception ex)
			{
				val.IsCompleted = false;
				val.MessagesDesc = ex.Message.ToString();
			}
		}
		return val;
	}

	public static MessageModel CreateDIAE_eccyearmonthlistmap(DIAE_eccyearmonthlistmap obj)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string queryString = "";
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		_GetDefaultQueryInfo_eccyearmonthlistmap("insert into DIAE_eccyearmonthlistmap ({0}) values ({1}) ", out queryString, out var paraDic, obj);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		SqlTransaction sqlTransaction = null;
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
		try
		{
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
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

	public static MessageModel CreateDIAE_eccenergytypemap(DIAE_eccenergytypemapMapModel obj)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string queryString = "";
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		_GetDefaultQueryInfo_eccenergytypemap("insert into DIAE_eccenergytypemap ({0}) values ({1}) ", out queryString, out var paraDic, obj);
		SqlCommand sqlCommand = new SqlCommand(queryString, sqlConnection);
		SqlTransaction sqlTransaction = null;
		foreach (KeyValuePair<string, string> item in paraDic)
		{
			sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
		}
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
		try
		{
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			sqlTransaction?.Rollback();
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

	public static DIAE_eccenergytypemapMapModel getByEccidAndEgyId(int eccid, int egyid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		DIAE_eccenergytypemapMapModel val = new DIAE_eccenergytypemapMapModel();
		string text = "select * from DIAE_eccenergytypemap where eccid=@eccid and egy_id=@egyid";
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("eccid", (object)eccid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("egyid", (object)egyid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public static IEnumerable<YearMapModel> GetYears(int eccid)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		IEnumerable<YearMapModel> enumerable = null;
		string text = "select distinct year from DIAE_eccyearmonthlistmap where ecceid in(select ecceid from DIAE_eccenergytypemap where eccid=@eccid) order by year desc";
		DynamicParameters val = new DynamicParameters();
		val.Add("eccid", (object)eccid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		return SqlMapper.Query<YearMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
	}

	public static DIAE_eccoefficient GetObject(int pId)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		string pError = "";
		string text = "Select a.eccid,a.name,a.unit,a.ecc_reference,a.kid  ";
		text += " From DIAE_eccoefficient a";
		text += " where a.eccid={0}";
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, string.Format(text, pId), out pError, vDBType);
		DIAE_eccoefficient result = new DIAE_eccoefficient();
		if (dataTable.Rows.Count > 0)
		{
			result = dataTable.AsEnumerable().Select((Func<DataRow, DIAE_eccoefficient>)((DataRow a) => new DIAE_eccoefficient
			{
				eccid = a.Field<int>("eccid"),
				name = a.Field<string>("name"),
				unit = a.Field<string>("unit"),
				kid = a.Field<string>("kid"),
				ecc_reference = a.Field<string>("ecc_reference")
			})).FirstOrDefault();
		}
		return result;
	}

	public static IEnumerable<DIAE_eccoefficient> GetCollectionby(DIAE_eccoefficientQbeModel pQbe, out int pTotal)
	{
		IEnumerable<DIAE_eccoefficient> enumerable = null;
		pTotal = 0;
		string text = "select a.kid,a.eccid,a.name,a.unit,a.ecc_reference From DIAE_eccoefficient a Where 1=1";
		int[] array = ((pQbe == null) ? new int[0] : ((pQbe.eccs != null) ? new int[pQbe.eccs.Count()] : new int[0]));
		if (pQbe != null)
		{
			if (pQbe.eccid != 0)
			{
				text += " And eccid=@eccid";
			}
			if (!string.IsNullOrEmpty(pQbe.kid))
			{
				text += " And a.kid =@kid";
			}
			if (pQbe.eccs != null && pQbe.eccs.Count() > 0)
			{
				array = new int[pQbe.eccs.Count()];
				for (int i = 0; i < pQbe.eccs.Count(); i++)
				{
					array[i] = Convert.ToInt32(pQbe.eccs[i]);
				}
				text += " And eccid in @eccids";
			}
		}
		text = text + " order by   " + ((GenericQbeModel)pQbe).OrderBy;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_eccoefficient>((IDbConnection)sqlConnection, text, (object)new
			{
				eccid = pQbe.eccid,
				kid = pQbe.kid,
				eccids = array
			}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		pTotal = enumerable?.Count() ?? 0;
		return enumerable;
	}

	public static MessageModel Create(DIAE_eccoefficientMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string queryString = "";
		string queryString2 = "";
		int num = 0;
		_GetDefaultQueryInfo("insert into DIAE_eccoefficient ({0}) values ({1});select scope_identity(); ", out queryString, out var paraDic, pInstance.DIAE_EccoefficientMap);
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
			num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			val.MessagesDesc = num.ToString();
			if (pInstance.DIAE_eccenergytypemapMaps != null && pInstance.DIAE_eccenergytypemapMaps.Count() > 0)
			{
				foreach (DIAE_eccenergytypemapMapModel dIAE_eccenergytypemapMap in pInstance.DIAE_eccenergytypemapMaps)
				{
					dIAE_eccenergytypemapMap.eccid = num;
					paraDic.Clear();
					_GetDefaultQueryInfo_eccenergytypemap("insert into DIAE_eccenergytypemap ({0}) values ({1});select scope_identity();  ", out queryString2, out paraDic, dIAE_eccenergytypemapMap);
					SqlCommand sqlCommand2 = new SqlCommand(queryString2, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand2.Transaction = sqlTransaction;
					int ecceid = Convert.ToInt32(sqlCommand2.ExecuteScalar());
					if (pInstance.DIAE_eccyearmonthlistmapMaps == null || pInstance.DIAE_eccyearmonthlistmapMaps.Count() <= 0)
					{
						continue;
					}
					foreach (DIAE_eccyearmonthlistmap dIAE_eccyearmonthlistmapMap in pInstance.DIAE_eccyearmonthlistmapMaps)
					{
						if (dIAE_eccenergytypemapMap.egy_id != dIAE_eccyearmonthlistmapMap.egy_id)
						{
							continue;
						}
						dIAE_eccyearmonthlistmapMap.ecceid = ecceid;
						dIAE_eccyearmonthlistmapMap.eccdate = Convert.ToDateTime(dIAE_eccyearmonthlistmapMap.year + "-" + dIAE_eccyearmonthlistmapMap.month.ToString().PadLeft(2, '0') + "-01 00:00:00");
						paraDic.Clear();
						_GetDefaultQueryInfo_eccyearmonthlistmap("insert into DIAE_eccyearmonthlistmap ({0}) values ({1}) ", out queryString2, out paraDic, dIAE_eccyearmonthlistmapMap);
						SqlCommand sqlCommand3 = new SqlCommand(queryString2, sqlConnection);
						foreach (KeyValuePair<string, string> item3 in paraDic)
						{
							sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
						}
						sqlCommand3.Transaction = sqlTransaction;
						sqlCommand3.ExecuteNonQuery();
					}
				}
			}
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

	public static MessageModel ModifyYear(int eccid, DIAE_eccoefficientMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		string text = string.Empty;
		string queryString = "";
		string format = "update DIAE_eccoefficient set {0} where eccid=@eccid";
		PropertyInfo[] properties = typeof(DIAE_eccoefficient).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, EccidFieldName, ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "DIAE_ecchiermap", ignoreCase: true) != 0)
			{
				empty = ((string.Compare(propertyInfo.Name, KidFieldName, ignoreCase: true) != 0) ? Convert.ToString(((object)pInstance.DIAE_EccoefficientMap).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance.DIAE_EccoefficientMap, null)) : DaoConst.KidValue);
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					paraDic.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		paraDic.Add(string.Format("@{0}", "eccid"), eccid.ToString());
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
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
			int num = 0;
			if (pInstance.DIAE_eccenergytypemapMaps != null && pInstance.DIAE_eccenergytypemapMaps.Count() > 0)
			{
				IEnumerable<DIAE_eccyearmonthlistmap> enumerable = null;
				enumerable = DIAE_eccyearmonthlistmapSQLRepository.GetAllById(eccid);
				List<DIAE_eccyearmonthlistmap> source = enumerable.ToList();
				IEnumerable<DIAE_eccenergytypemapMapModel> enumerable2 = null;
				enumerable2 = DIAE_eccenergytypemapSQLRepository.GetCollectionById(eccid);
				enumerable2.ToList();
				DIAE_eccenergytypemapMapModel val2 = new DIAE_eccenergytypemapMapModel();
				foreach (DIAE_eccenergytypemapMapModel obj in pInstance.DIAE_eccenergytypemapMaps)
				{
					val2 = enumerable2.Where((DIAE_eccenergytypemapMapModel a) => a.egy_id == obj.egy_id).FirstOrDefault();
					if (val2 == null)
					{
						paraDic.Clear();
						_GetDefaultQueryInfo_eccenergytypemap("insert into DIAE_eccenergytypemap ({0}) values ({1});select scope_identity();  ", out queryString, out paraDic, obj);
						SqlCommand sqlCommand2 = new SqlCommand(queryString, sqlConnection);
						foreach (KeyValuePair<string, string> item2 in paraDic)
						{
							sqlCommand2.Parameters.AddWithValue(item2.Key, item2.Value);
						}
						sqlCommand2.Transaction = sqlTransaction;
						num = Convert.ToInt32(sqlCommand2.ExecuteScalar());
					}
					else
					{
						num = val2.ecceid;
					}
					if (pInstance.DIAE_eccyearmonthlistmapMaps.Count() <= 0 || pInstance.DIAE_eccyearmonthlistmapMaps == null)
					{
						continue;
					}
					foreach (DIAE_eccyearmonthlistmap objYear in pInstance.DIAE_eccyearmonthlistmapMaps)
					{
						if (obj.egy_id != objYear.egy_id)
						{
							continue;
						}
						objYear.ecceid = num;
						if (enumerable == null)
						{
							paraDic.Clear();
							_GetDefaultQueryInfo_eccyearmonthlistmap("insert into DIAE_eccyearmonthlistmap ({0}) values ({1}) ", out queryString, out paraDic, objYear);
							SqlCommand sqlCommand3 = new SqlCommand(queryString, sqlConnection);
							foreach (KeyValuePair<string, string> item3 in paraDic)
							{
								sqlCommand3.Parameters.AddWithValue(item3.Key, item3.Value);
							}
							sqlCommand3.Transaction = sqlTransaction;
							sqlCommand3.ExecuteNonQuery();
							continue;
						}
						List<DIAE_eccyearmonthlistmap> list = source.Where((DIAE_eccyearmonthlistmap a) => a.year == objYear.year && a.month == objYear.month && a.ecceid == objYear.ecceid).ToList();
						if (list != null)
						{
							if (list.Count > 0)
							{
								queryString = "update DIAE_eccyearmonthlistmap set val=@val where ecceid=@ecceid and year=@year and month=@month ";
								paraDic.Clear();
								paraDic.Add("@val", (!objYear.val.HasValue) ? null : objYear.val.ToString());
								paraDic.Add("@ecceid", objYear.ecceid.ToString());
								paraDic.Add("@year", objYear.year.ToString());
								paraDic.Add("@month", objYear.month.ToString());
								SqlCommand sqlCommand4 = new SqlCommand(queryString, sqlConnection);
								foreach (KeyValuePair<string, string> item4 in paraDic)
								{
									sqlCommand4.Parameters.AddWithValue(item4.Key, item4.Value);
								}
								sqlCommand4.Transaction = sqlTransaction;
								sqlCommand4.ExecuteNonQuery();
								continue;
							}
							paraDic.Clear();
							_GetDefaultQueryInfo_eccyearmonthlistmap("insert into DIAE_eccyearmonthlistmap ({0}) values ({1}) ", out queryString, out paraDic, objYear);
							SqlCommand sqlCommand5 = new SqlCommand(queryString, sqlConnection);
							foreach (KeyValuePair<string, string> item5 in paraDic)
							{
								sqlCommand5.Parameters.AddWithValue(item5.Key, item5.Value);
							}
							sqlCommand5.Transaction = sqlTransaction;
							sqlCommand5.ExecuteNonQuery();
							continue;
						}
						paraDic.Clear();
						_GetDefaultQueryInfo_eccyearmonthlistmap("insert into DIAE_eccyearmonthlistmap ({0}) values ({1}) ", out queryString, out paraDic, objYear);
						SqlCommand sqlCommand6 = new SqlCommand(queryString, sqlConnection);
						foreach (KeyValuePair<string, string> item6 in paraDic)
						{
							sqlCommand6.Parameters.AddWithValue(item6.Key, item6.Value);
						}
						sqlCommand6.Transaction = sqlTransaction;
						sqlCommand6.ExecuteNonQuery();
					}
				}
			}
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

	public static MessageModel Modify(int eccid, DIAE_eccoefficientMultiModel pInstance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		Dictionary<string, string> paraDic = new Dictionary<string, string>();
		string text = string.Empty;
		string text2 = "";
		string format = "update DIAE_eccoefficient set {0} where eccid=@eccid";
		PropertyInfo[] properties = typeof(DIAE_eccoefficient).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string empty = string.Empty;
			if (string.Compare(propertyInfo.Name, EccidFieldName, ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "DIAE_ecchiermap", ignoreCase: true) != 0)
			{
				empty = ((string.Compare(propertyInfo.Name, KidFieldName, ignoreCase: true) != 0) ? Convert.ToString(((object)pInstance.DIAE_EccoefficientMap).GetType().GetProperty(propertyInfo.Name).GetValue(pInstance.DIAE_EccoefficientMap, null)) : DaoConst.KidValue);
				if (empty != null)
				{
					text += string.Format("{0}=@{0},", propertyInfo.Name);
					paraDic.Add($"@{propertyInfo.Name}", empty);
				}
			}
		}
		paraDic.Add(string.Format("@{0}", "eccid"), eccid.ToString());
		text = text.Remove(text.LastIndexOf(','));
		string cmdText = string.Format(format, text);
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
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
			int num = 0;
			if (pInstance.DIAE_eccenergytypemapMaps != null && pInstance.DIAE_eccenergytypemapMaps.Count() > 0)
			{
				text2 = string.Format("delete DIAE_eccenergytypemap where {0}=@{0}", EccidFieldName);
				SqlCommand sqlCommand2 = new SqlCommand(text2, sqlConnection);
				sqlCommand2.Parameters.AddWithValue(EccidFieldName, eccid);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
				foreach (DIAE_eccenergytypemapMapModel dIAE_eccenergytypemapMap in pInstance.DIAE_eccenergytypemapMaps)
				{
					paraDic.Clear();
					_GetDefaultQueryInfo_eccenergytypemap("insert into DIAE_eccenergytypemap ({0}) values ({1});select scope_identity();  ", out text2, out paraDic, dIAE_eccenergytypemapMap);
					SqlCommand sqlCommand3 = new SqlCommand(text2, sqlConnection);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand3.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					sqlCommand3.Transaction = sqlTransaction;
					num = Convert.ToInt32(sqlCommand3.ExecuteScalar());
					if (pInstance.DIAE_eccyearmonthlistmapMaps.Count() <= 0 || pInstance.DIAE_eccyearmonthlistmapMaps == null)
					{
						continue;
					}
					foreach (DIAE_eccyearmonthlistmap dIAE_eccyearmonthlistmapMap in pInstance.DIAE_eccyearmonthlistmapMaps)
					{
						if (dIAE_eccenergytypemapMap.egy_id != dIAE_eccyearmonthlistmapMap.egy_id)
						{
							continue;
						}
						dIAE_eccyearmonthlistmapMap.ecceid = num;
						paraDic.Clear();
						_GetDefaultQueryInfo_eccyearmonthlistmap("insert into DIAE_eccyearmonthlistmap ({0}) values ({1}) ", out text2, out paraDic, dIAE_eccyearmonthlistmapMap);
						SqlCommand sqlCommand4 = new SqlCommand(text2, sqlConnection);
						foreach (KeyValuePair<string, string> item3 in paraDic)
						{
							sqlCommand4.Parameters.AddWithValue(item3.Key, item3.Value);
						}
						sqlCommand4.Transaction = sqlTransaction;
						sqlCommand4.ExecuteNonQuery();
					}
				}
			}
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

	public static MessageModel DeleteByYear(int id, int year)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			string text = "select * from DIAE_eccenergytypemap where eccid=@eccid";
			IEnumerable<DIAE_eccenergytypemapMapModel> enumerable = SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)new
			{
				eccid = id
			}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			foreach (DIAE_eccenergytypemapMapModel item in enumerable)
			{
				text = "select * from DIAE_eccyearmonthlistmap where ecceid=@ecceid and year=@year";
				if (SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)new { item.ecceid, year }, (IDbTransaction)null, true, (int?)null, (CommandType?)null) != null)
				{
					SqlMapper.Execute((IDbConnection)sqlConnection, "delete  from DIAE_eccyearmonthlistmap where ecceid=@ecceid and year=@year", (object)new { item.ecceid, year }, (IDbTransaction)null, (int?)null, (CommandType?)null);
				}
			}
			bool flag = false;
			foreach (DIAE_eccenergytypemapMapModel item2 in enumerable)
			{
				text = "select * from DIAE_eccyearmonthlistmap where ecceid=@ecceid";
				if (SqlMapper.Query<DIAE_eccenergytypemapMapModel>((IDbConnection)sqlConnection, text, (object)new { item2.ecceid }, (IDbTransaction)null, true, (int?)null, (CommandType?)null) != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				SqlMapper.Execute((IDbConnection)sqlConnection, "delete from diae_coefficient where eccid=@eccid", (object)new
				{
					eccid = id
				}, (IDbTransaction)null, (int?)null, (CommandType?)null);
			}
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
		}
		return val;
	}

	public static MessageModel Delete(int eccid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string cmdText = string.Format("delete DIAE_eccoefficient where {0}=@{0}", EccidFieldName);
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			$"@{EccidFieldName}",
			eccid.ToString()
		} };
		SqlConnection sqlConnection = new SqlConnection(vConnStr);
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
		try
		{
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			sqlCommand.ExecuteNonQuery();
			SqlCommand sqlCommand2 = new SqlCommand(string.Format("select ecceid from  DIAE_eccenergytypemap where {0}=@{0}", EccidFieldName), sqlConnection);
			sqlCommand2.Parameters.AddWithValue(EccidFieldName, eccid);
			sqlCommand2.Transaction = sqlTransaction;
			SqlDataReader sqlDataReader = sqlCommand2.ExecuteReader();
			new SqlCommand();
			while (sqlDataReader.Read())
			{
				SqlCommand sqlCommand3 = new SqlCommand(string.Format("delete DIAE_eccyearmonthlistmap where {0}=@{0}", EcceidFieldName), sqlConnection);
				sqlCommand3.Parameters.AddWithValue(EcceidFieldName, sqlDataReader[0]);
				sqlCommand3.Transaction = sqlTransaction;
				sqlCommand3.ExecuteNonQuery();
			}
			sqlDataReader.Close();
			SqlCommand sqlCommand4 = new SqlCommand(string.Format("delete DIAE_eccenergytypemap where {0}=@{0}", EccidFieldName), sqlConnection);
			sqlCommand4.Parameters.AddWithValue(EccidFieldName, eccid);
			sqlCommand4.Transaction = sqlTransaction;
			sqlCommand4.ExecuteNonQuery();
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

	private static void _GetDefaultQueryInfo(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_eccoefficientMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_eccoefficientMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, EccidFieldName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, KidFieldName, ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_eccyearmonthlistmap(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_eccyearmonthlistmap instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_eccyearmonthlistmap).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, EcchidFieldName, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, EgyIdFieldName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, KidFieldName, ignoreCase: true) == 0) ? DaoConst.KidValue : ((string.Compare(propertyInfo.Name, EccDateFieldName, ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, TsFieldName, ignoreCase: true) == 0) ? $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}" : Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null))));
				paraDic.Add($"@{propertyInfo.Name}", value);
				text += $"{propertyInfo.Name},";
				text2 += $"@{propertyInfo.Name},";
			}
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	private static void _GetDefaultQueryInfo_eccenergytypemap(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_eccenergytypemapMapModel instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_eccenergytypemapMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, EcceidFieldName, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(propertyInfo.Name, EgyNameFieldName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				string value = ((string.Compare(propertyInfo.Name, KidFieldName, ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, EccKidFieldName, ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, EgyKidFieldName, ignoreCase: true) == 0) ? DaoConst.KidValue : Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)));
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
