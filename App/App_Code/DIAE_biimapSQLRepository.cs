using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_biimapSQLRepository
{
	private enum DIFF_TYPE
	{
		DELETE,
		INSERT
	}

	private const string FIELD_BIMAP_ID = "biimap_id";

	private const string FIELD_BII_ID = "bii_id";

	private const string FIELD_HIER_ID = "hier_id";

	private const string FIELD_KID = "kid";

	private const string TABLE_NAME = "DIAE_biimap";

	private static readonly string connString = DaoConst.ConnString;

	private static readonly string gkid = DataHandlerDBCommon.GetDeviceID();

	private static Dictionary<int, DIAE_biimapMapModel> GetDiffBiis(short hier_id, IList<DIAE_biimap> instances, DIFF_TYPE diffType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		Dictionary<int, DIAE_biimapMapModel> dictionary = new Dictionary<int, DIAE_biimapMapModel>();
		DIAE_biimapQbeModel val = new DIAE_biimapQbeModel();
		val.hier_id = hier_id;
		val.kid = gkid;
		try
		{
			IEnumerator<DIAE_biimapMapModel> enumerator = GetCollectionsBy(val).GetEnumerator();
			while (enumerator.MoveNext())
			{
				DIAE_biimapMapModel current = enumerator.Current;
				dictionary.Add(current.bii_id, current);
			}
			if (diffType == DIFF_TYPE.DELETE)
			{
				foreach (DIAE_biimap instance in instances)
				{
					int bii_id = instance.bii_id;
					if (dictionary.ContainsKey(bii_id))
					{
						dictionary.Remove(bii_id);
					}
				}
			}
			else
			{
				Dictionary<int, DIAE_biimapMapModel> dictionary2 = new Dictionary<int, DIAE_biimapMapModel>();
				foreach (DIAE_biimap instance2 in instances)
				{
					if (!dictionary.ContainsKey(instance2.bii_id))
					{
						DIAE_biimapMapModel value = new DIAE_biimapMapModel
						{
							bii_id = instance2.bii_id,
							hier_id = instance2.hier_id,
							kid = instance2.kid
						};
						dictionary2.Add(instance2.bii_id, value);
					}
				}
				dictionary = dictionary2;
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		return dictionary;
	}

	public static void DeleteTransaction(SqlConnection conn, SqlTransaction trans, short hier_id, Dictionary<int, DIAE_biimapMapModel> diffDict)
	{
		string text = string.Join(",", diffDict.Keys);
		string cmdText = string.Format("delete from DIAE_biimap where {0} in ({2}) and {1}={3}", "bii_id", "hier_id", text, hier_id);// @audit-info SQL注入潜在
		try
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, conn);
			sqlCommand.Transaction = trans;
			sqlCommand.ExecuteNonQuery();
			cmdText = string.Format("select bii_id from DIAE_bii where {0} in ({1})", "bii_type", text);
			SqlCommand obj = new SqlCommand(cmdText, conn)
			{
				Transaction = trans
			};
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			SqlDataReader sqlDataReader = obj.ExecuteReader();
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					list2.Add(sqlDataReader.GetInt32(0));
				}
			}
			sqlDataReader.Close();
			if (list2.Count > 0)
			{
				string text2 = string.Join(",", list2);
				cmdText = string.Format("select bi_id from DIAE_bi where {0}={2} and {1} in ({3})", "hier_id", "bii_id", hier_id, text2);
				sqlDataReader = new SqlCommand(cmdText, conn)
				{
					Transaction = trans
				}.ExecuteReader();
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetInt32(0));
					}
				}
				sqlDataReader.Close();
				cmdText = string.Format("delete DIAE_bi where {0}={2} and {1} in ({3})", "hier_id", "bii_id", hier_id, text2);
				SqlCommand sqlCommand2 = new SqlCommand(cmdText, conn);
				sqlCommand2.Transaction = trans;
				sqlCommand2.ExecuteNonQuery();
			}
			if (list.Count <= 0)
			{
				return;
			}
			string text3 = string.Join(",", list);
			cmdText = string.Format("select DISTINCT target from DIAE_paralistmap where {0}={2} and {1} in ({3})", "type", "tid", 10, text3);
			SqlCommand obj2 = new SqlCommand(cmdText, conn)
			{
				Transaction = trans
			};
			List<int> list3 = new List<int>();
			sqlDataReader = obj2.ExecuteReader();
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					list3.Add(sqlDataReader.GetInt32(0));
				}
			}
			sqlDataReader.Close();
			if (list3.Count > 0)
			{
				string arg = string.Join(",", list3);
				cmdText = $"update DIAE_tag set del=1 where tid in ({arg})";
				SqlCommand sqlCommand3 = new SqlCommand(cmdText, conn);
				sqlCommand3.Transaction = trans;
				sqlCommand3.ExecuteNonQuery();
				cmdText = $"delete DIAE_paralistmap where type=10 and target in ({arg})";
				SqlCommand sqlCommand4 = new SqlCommand(cmdText, conn);
				sqlCommand4.Transaction = trans;
				sqlCommand4.ExecuteNonQuery();
			}
		}
		catch (Exception ex)
		{
			trans?.Rollback();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static MessageModel Replace(short hier_id, IList<DIAE_biimap> instances)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		MessageModel val = new MessageModel
		{
			IsCompleted = false
		};
		SqlConnection sqlConnection = new SqlConnection(connString);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			Dictionary<int, DIAE_biimapMapModel> diffBiis = GetDiffBiis(hier_id, instances, DIFF_TYPE.DELETE);
			Dictionary<int, DIAE_biimapMapModel> diffBiis2 = GetDiffBiis(hier_id, instances, DIFF_TYPE.INSERT);
			if (diffBiis.Count > 0)
			{
				DeleteTransaction(sqlConnection, sqlTransaction, hier_id, diffBiis);
			}
			foreach (DIAE_biimap instance in instances)
			{
				if (diffBiis2.ContainsKey(instance.bii_id))
				{
					SqlCommand sqlCommand = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}) values (@{1}, @{2}, @{3})", "DIAE_biimap", "bii_id", "hier_id", "kid"), sqlConnection);
					sqlCommand.Parameters.AddWithValue("bii_id", instance.bii_id);
					sqlCommand.Parameters.AddWithValue("hier_id", instance.hier_id);
					sqlCommand.Parameters.AddWithValue("kid", gkid);
					sqlCommand.Transaction = sqlTransaction;
					sqlCommand.ExecuteNonQuery();
				}
			}
			sqlTransaction.Commit();
			val.IsCompleted = true;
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

	public static MessageModel Create(DIAE_biimap instance)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(string.Format("@{0}", "hier_id"), instance.hier_id.ToString());
		dictionary.Add(string.Format("@{0}", "kid"), gkid);
		dictionary.Add(string.Format("@{0}", "bii_id"), instance.bii_id.ToString());
		string queryString = string.Format("insert into {0} ({1}, {2}, {3}) values (@{1}, @{2}, @{3})", "DIAE_biimap", "bii_id", "hier_id", "kid");
		MessageModel val = new MessageModel
		{
			IsCompleted = false
		};
		try
		{
			int num = ADODB_MSSQL.ExecuteSqlWithParameters(connString, queryString, dictionary);
			val.MessagesDesc = $"Affected Rows: {num}";
			val.IsCompleted = true;
			return val;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static IEnumerable<DIAE_biimapMapModel> GetCollectionsBy(DIAE_biimapQbeModel qbeObject)
	{
		string text = string.Format("\r\n            SELECT m.biimap_id, m.hier_id, m.bii_id, m.kid, b.name, b.bii_type, b.unit, b.v_append \r\n            from DIAE_biimap as m \r\n            inner join DIAE_bii as b on b.bii_id = m.bii_id where 1=1 ", "biimap_id", "bii_id", "hier_id", "kid", "DIAE_biimap");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_biimapQbeModel).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = ((object)qbeObject).GetType().GetProperty(propertyInfo.Name).GetValue(qbeObject, null);
			if (value != null && ((string.Compare(propertyInfo.Name, "biimap_id", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "hier_id", ignoreCase: true) != 0 && string.Compare(propertyInfo.Name, "bii_id", ignoreCase: true) != 0) || Convert.ToInt32(value) != 0))
			{
				text += string.Format(" AND m.{0}=@{0}", propertyInfo.Name);
				dictionary.Add("@" + propertyInfo.Name, value.ToString());
			}
		}
		text += $" order by b.name";
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_biimapMapModel>)((DataRow row) => new DIAE_biimapMapModel
			{
				biimap_id = row.Field<int>("biimap_id"),
				bii_id = row.Field<int>("bii_id"),
				hier_id = row.Field<short>("hier_id"),
				kid = row.Field<string>("kid"),
				name = row.Field<string>("name"),
				bii_type = row.Field<int>("bii_type"),
				unit = row.Field<string>("unit"),
				v_append = row.Field<int>("v_append")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static DIAE_biimap GetObject(int bii_id, string kid)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		string queryString = string.Format("\r\n            SELECT biimap_id , hier_id, bii_id, kid \r\n            FROM {0} \r\n            WHERE {1}=@{1} AND {2}=@{2}", "DIAE_biimap", "bii_id", "kid");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("@bii_id", bii_id.ToString());
		dictionary.Add("@kid", kid);
		DIAE_biimap result = null;
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary);
			if (dataWithParameters.Rows.Count > 0)
			{
				DataRow row = dataWithParameters.Rows[0];
				result = new DIAE_biimap
				{
					biimap_id = row.Field<int>("biimap_id"),
					hier_id = row.Field<short>("hier_id"),
					bii_id = row.Field<int>("bii_id"),
					kid = row.Field<string>("kid")
				};
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		return result;
	}

	public static MessageModel Delete(int bii_id, short hier_id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string queryString = string.Format("DELETE {0} WHERE {1}=@{1} and {2}=@{2}", "DIAE_biimap", "bii_id", "hier_id");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bii_id", bii_id.ToString());
		dictionary.Add("hier_id", hier_id.ToString());
		try
		{
			ADODB_MSSQL.ExecuteSqlWithParameters(connString, queryString, dictionary);
			val.IsCompleted = true;
			return val;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static MessageModel DeleteAll(short hier_id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string queryString = string.Format("DELETE {0} WHERE {1}=@{1}", "DIAE_biimap", "bii_id", "hier_id");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("hier_id", hier_id.ToString());
		try
		{
			ADODB_MSSQL.ExecuteSqlWithParameters(connString, queryString, dictionary);
			val.IsCompleted = true;
			return val;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}
}
