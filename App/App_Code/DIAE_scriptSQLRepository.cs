using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_scriptSQLRepository
{
	private enum SourceType : short
	{
		DevTag = 0,
		Constant = 1,
		CalTag = 2,
		FacData = 10,
		EnergyLoop = 20,
		VisualTag = 30
	}

	private const string TABLE_NAME = "DIAE_script";

	private const string TABLE_NAME_PARALIST = "DIAE_paralist";

	private const string TABLE_NAME_TAG = "DIAE_tag";

	private const string FIELD_NAME = "name";

	private const string FIELD_SCRIPT = "script";

	private const string FIELD_KID = "kid";

	private const string FIELD_SCID = "scid";

	private const string FIELD_CM = "cm";

	private const string FIELD_P_SN = "sn";

	private const string FIELD_P_SCID = "scid";

	private const string FIELD_P_NAME = "name";

	private const string FIELD_P_CM = "cm";

	private const string FIELD_P_KID = "kid";

	private const string FIELD_PM_TARGET = "target";

	private static readonly string connString = DaoConst.ConnString;

	private static readonly string gkid = DataHandlerDBCommon.GetDeviceID();

	public static MessageModel Create(DIAE_script instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		string cmdText = string.Format("insert into {0} ({1}, {2}, {3}, {4}) values (@{1}, @{2}, @{3}, @{4}); select scope_identity();", "DIAE_script", "name", "kid", "script", "cm");
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		sqlCommand.Parameters.AddWithValue("name", instance.name);
		sqlCommand.Parameters.AddWithValue("script", instance.script);
		sqlCommand.Parameters.AddWithValue("kid", gkid);
		sqlCommand.Parameters.AddWithValue("cm", instance.cm);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			int num = Convert.ToInt32(sqlCommand.ExecuteScalar());
			foreach (DIAE_paralist item in instance.DIAE_paralist)
			{
				SqlCommand sqlCommand2 = new SqlCommand(string.Format("insert into {0} ({1}, {2}, {3}, {4}) values (@{1}, @{2}, @{3}, @{4})", "DIAE_paralist", "scid", "name", "cm", "kid"), sqlConnection);
				val.MessagesDesc = num.ToString();
				sqlCommand2.Parameters.AddWithValue("scid", num);
				sqlCommand2.Parameters.AddWithValue("name", item.name);
				sqlCommand2.Parameters.AddWithValue("cm", item.cm);
				sqlCommand2.Parameters.AddWithValue("kid", gkid);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
			return val;
		}
		catch (Exception ex)
		{
			val.MessagesDesc = "";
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

	public static MessageModel Update(string targetScid, DIAE_script instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		MessageModel val = new MessageModel
		{
			IsCompleted = true
		};
		string cmdText = string.Format("UPDATE {0} SET {1}=@{1}, {2}=@{2}, {3}=@{3}, {4}=@{4} WHERE {5}=@{5}", "DIAE_script", "script", "name", "kid", "cm", "scid");
		SqlConnection sqlConnection = new SqlConnection(connString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		sqlCommand.Parameters.AddWithValue("name", instance.name);
		sqlCommand.Parameters.AddWithValue("script", instance.script);
		sqlCommand.Parameters.AddWithValue("kid", gkid);
		sqlCommand.Parameters.AddWithValue("cm", instance.cm);
		sqlCommand.Parameters.AddWithValue("scid", targetScid);
		if (sqlConnection.State == ConnectionState.Open)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter($"select sn, scid, name, cm, kid from DIAE_paralist where scid={targetScid}", sqlConnection);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			DataTable dataTable2 = new DataTable();
			DataColumn column = new DataColumn("sn", Type.GetType("System.Int32"))
			{
				AllowDBNull = true
			};
			dataTable2.Columns.Add(column);
			dataTable2.Columns.Add("scid", typeof(int));
			dataTable2.Columns.Add("name", typeof(string));
			dataTable2.Columns.Add("cm", typeof(string));
			dataTable2.Columns.Add("kid", typeof(string));
			HashSet<int> hashSet = new HashSet<int>();
			foreach (DIAE_paralist item in instance.DIAE_paralist)
			{
				DataRow dataRow = dataTable2.NewRow();
				if (item.sn != 0)
				{
					dataRow["sn"] = item.sn;
					hashSet.Add(item.sn);
				}
				dataRow["scid"] = targetScid;
				dataRow["name"] = item.name;
				dataRow["cm"] = item.cm;
				dataRow["kid"] = gkid;
				dataTable2.Rows.Add(dataRow);
			}
			dataTable.Merge(dataTable2, preserveChanges: true);
			foreach (DataRow row in dataTable.Rows)
			{
				object value = row["sn"];
				if (row.RowState == DataRowState.Unchanged)
				{
					if (!Convert.IsDBNull(value) && !hashSet.Contains(Convert.ToInt32(value)))
					{
						row.Delete();
					}
					continue;
				}
				row.AcceptChanges();
				if (!Convert.IsDBNull(value) && Convert.ToInt32(value) != 0)
				{
					row.SetModified();
				}
				else
				{
					row.SetAdded();
				}
			}
			SqlCommandBuilder sqlCommandBuilder = new SqlCommandBuilder(sqlDataAdapter)
			{
				SetAllValues = true,
				ConflictOption = ConflictOption.OverwriteChanges
			};
			sqlDataAdapter.InsertCommand = sqlCommandBuilder.GetInsertCommand(useColumnsForParameterNames: true);
			sqlDataAdapter.UpdateCommand = sqlCommandBuilder.GetUpdateCommand(useColumnsForParameterNames: true);
			sqlDataAdapter.DeleteCommand = sqlCommandBuilder.GetDeleteCommand(useColumnsForParameterNames: true);
			sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
			sqlCommand.ExecuteNonQuery();
			sqlDataAdapter.InsertCommand.Transaction = sqlTransaction;
			sqlDataAdapter.UpdateCommand.Transaction = sqlTransaction;
			sqlDataAdapter.DeleteCommand.Transaction = sqlTransaction;
			sqlDataAdapter.Update(dataTable);
			sqlTransaction.Commit();
			val.MessagesDesc = targetScid;
			return val;
		}
		catch (Exception)
		{
			val.IsCompleted = false;
			sqlTransaction?.Rollback();
			throw;
		}
		finally
		{
			sqlConnection.Close();
			sqlConnection.Dispose();
		}
	}

	public static MessageModel Delete(int scid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string queryString = string.Format("DELETE {0} WHERE {1}=@{1}", "DIAE_script", "scid");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("scid", scid.ToString());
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

	public static IEnumerable<DIAE_script> GetCollectionBy(DIAE_scriptQbeModel qbeObject)
	{
		string text = string.Format("SELECT {0}, {1}, {2}, {3}, {4} FROM {5} WHERE 1=1 ", "scid", "name", "script", "kid", "cm", "DIAE_script");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_scriptQbeModel).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = ((object)qbeObject).GetType().GetProperty(propertyInfo.Name).GetValue(qbeObject, null);
			if (value != null)
			{
				text += string.Format(" AND {0}=@{0}", propertyInfo.Name);
				dictionary.Add("@" + propertyInfo.Name, value.ToString());
			}
		}
		text = (string.IsNullOrEmpty(((GenericQbeModel)qbeObject).OrderBy) ? (text + " ORDER BY name") : (text + $" ORDER BY {((GenericQbeModel)qbeObject).OrderBy}"));
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_script>)((DataRow row) => new DIAE_script
			{
				scid = row.Field<int>("scid"),
				kid = row.Field<string>("kid"),
				name = row.Field<string>("name"),
				script = row.Field<string>("script"),
				cm = row.Field<string>("cm")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static DIAE_script GetObject(string name, string kid)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(kid))
		{
			string queryString = string.Format("\r\n            SELECT s.*, p.sn as psn, p.scid as pscid, p.name as pname, p.cm as pcm, p.kid as pkid \r\n            FROM {0} as s \r\n            LEFT JOIN {1} as p \r\n            on s.scid = p.scid \r\n            WHERE 1=1 AND s.{2}=@{2} AND s.{3}=@{3}", "DIAE_script", "DIAE_paralist", "name", "kid");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("@name", name);
			dictionary.Add("@kid", kid);
			try
			{
				DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary);
				IList<DIAE_paralist> list = new List<DIAE_paralist>();
				if (dataWithParameters.Rows.Count > 0)
				{
					for (int i = 0; i < dataWithParameters.Rows.Count; i++)
					{
						DataRow dataRow = dataWithParameters.Rows[i];
						DIAE_paralist val = new DIAE_paralist();
						val.sn = (Convert.IsDBNull(dataRow["psn"]) ? (-1) : Convert.ToInt32(dataRow["psn"]));
						if (val.sn >= 0)
						{
							val.scid = (Convert.IsDBNull(dataRow["pscid"]) ? (-1) : Convert.ToInt32(dataRow["pscid"]));
							val.name = (Convert.IsDBNull(dataRow["pname"]) ? string.Empty : Convert.ToString(dataRow["pname"]));
							val.cm = (Convert.IsDBNull(dataRow["pcm"]) ? string.Empty : Convert.ToString(dataRow["pcm"]));
							val.kid = (Convert.IsDBNull(dataRow["pkid"]) ? string.Empty : Convert.ToString(dataRow["pkid"]));
							list.Add(val);
						}
					}
					DataRow dataRow2 = dataWithParameters.Rows[0];
					return new DIAE_script
					{
						scid = Convert.ToInt32(dataRow2["scid"]),
						name = dataRow2["name"].ToString(),
						kid = dataRow2["kid"].ToString(),
						script = dataRow2["script"].ToString(),
						cm = dataRow2["cm"].ToString(),
						DIAE_paralist = list
					};
				}
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
				throw;
			}
			return null;
		}
		return null;
	}

	public static List<DIAE_paralistmapMapModel> GetObject(string scid, int target)
	{
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Expected O, but got Unknown
		string queryString = string.Format("\r\n                select pm.[index], pm.tid, pm.sn, pm.type, pm.scantype, pm.interval, \r\n                    p.scid, p.name, p.cm, p.kid \r\n                from DIAE_paralistmap as pm \r\n                inner join DIAE_paralist as p on p.sn=pm.sn \r\n                where p.{0}=@{0} and pm.{1}=@{1}", "scid", "target");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("@scid", scid);
		dictionary.Add("@target", target.ToString());
		try
		{
			List<DIAE_paralistmapMapModel> list = ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_paralistmapMapModel>)((DataRow row2) => new DIAE_paralistmapMapModel
			{
				index = row2.Field<int>("index"),
				tid = row2.Field<int>("tid"),
				sn = row2.Field<int>("sn"),
				type = row2.Field<short>("type"),
				scid = row2.Field<int>("scid"),
				name = row2.Field<string>("name"),
				cm = row2.Field<string>("cm"),
				kid = row2.Field<string>("kid"),
				scantype = row2.Field<short>("scantype"),
				interval = row2.Field<short>("interval"),
				hier = 0
			}))
				.ToList();
			foreach (DIAE_paralistmapMapModel item in list)
			{
				switch (((DIAE_paralistmap)item).type)
				{
				case 10:
				{
					DIAE_biMapModel val4 = DIAE_biSQLRepository.GetObject(((DIAE_paralistmap)item).tid);
					if (val4 != null)
					{
						item.tagnm = val4.DIAE_bii.name;
						item.hier = val4.hier_id;
					}
					else
					{
						item.tagnm = string.Empty;
					}
					break;
				}
				case 2:
				{
					DIAE_TAGMapModel val3 = DIAE_tagSQLRepository.GetObject(((DIAE_paralistmap)item).tid, item.kid);
					if (val3 != null)
					{
						item.tagnm = val3.Tag_Name;
						item.hier = val3.Tag_HierId;
					}
					else
					{
						item.tagnm = string.Empty;
					}
					break;
				}
				case 0:
				case 30:
				{
					DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(((DIAE_paralistmap)item).tid, item.kid);
					item.tagnm = val2.Tag_Name;
					((DIAE_paralistmap)item).type = 0;
					string empty = string.Empty;
					DIAE_EQMapModel eQObject = DIAE_eqSQLRepository.GetEQObject(val2.Tag_Eqid, gkid);
					if (string.IsNullOrEmpty(empty) && !string.IsNullOrEmpty(eQObject.Eq_Name))
					{
						item.eqname = eQObject.Eq_Name;
						item.hier = eQObject.Eq_Hier;
					}
					else
					{
						item.eqname = string.Empty;
					}
					break;
				}
				case 20:
				{
					DIAE_udloopmapMapModel val = DIAE_udloopmapSQLRepository.GetObject(((DIAE_paralistmap)item).tid);
					item.tagnm = val.hier_name + "-" + val.egy_name + "_" + val.hier_id + "-" + val.egy_id;
					break;
				}
				}
			}
			queryString = "\r\n                select  sn, scid, name, cm, kid\r\n                from DIAE_paralist \r\n                where scid=@scid";
			dictionary = new Dictionary<string, string> { { "@scid", scid } };
			foreach (DataRow row in ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary).Rows)
			{
				if (list.Any((DIAE_paralistmapMapModel x) => ((DIAE_paralistmap)x).sn == row.Field<int>("sn")))
				{
					row.Delete();
					continue;
				}
				list.Add(new DIAE_paralistmapMapModel
				{
					index = -1,
					tid = 0,
					sn = row.Field<int>("sn"),
					type = 0,
					scid = row.Field<int>("scid"),
					name = row.Field<string>("name"),
					cm = row.Field<string>("cm"),
					kid = row.Field<string>("kid"),
					scantype = 0,
					interval = 0,
					hier = 0
				});
			}
			return list;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static string GetScriptName(string scid)
	{
		string empty = string.Empty;
		if (!int.TryParse(scid, out var _))
		{
			return empty;
		}
		string queryString = string.Format("select name from DIAE_script where {0}=@{0}", "scid");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("@scid", scid);
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary);
			new List<DIAE_paralistMapModel>();
			return (dataWithParameters.AsEnumerable().FirstOrDefault() == null) ? "" : dataWithParameters.AsEnumerable().FirstOrDefault().Field<string>("name");
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static DIAE_scriptMapModel GetObject(string scid)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		string queryString = string.Format("SELECT s.*, \r\n                p.sn as psn, p.scid as pscid, p.name as pname, p.cm as pcm, \r\n                m.[index] as mdx, m.tid, m.type, m.target, \r\n                t.tagnm \r\n                FROM DIAE_script as s \r\n                inner JOIN DIAE_paralist as p on s.scid = p.scid \r\n                inner join DIAE_paralistmap as m on m.sn = p.sn \r\n                inner JOIN DIAE_tag as t on m.tid = t.tid \r\n                WHERE 1=1 AND s.{0}=@{0} ", "scid");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("@scid", scid);
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary);
			IList<DIAE_paralistMapModel> list = new List<DIAE_paralistMapModel>();
			if (dataWithParameters.Rows.Count > 0)
			{
				for (int i = 0; i < dataWithParameters.Rows.Count; i++)
				{
					DataRow dataRow = dataWithParameters.Rows[i];
					DIAE_paralistMapModel val = new DIAE_paralistMapModel();
					((DIAE_paralist)val).sn = (Convert.IsDBNull(dataRow["psn"]) ? (-1) : Convert.ToInt32(dataRow["psn"]));
					if (((DIAE_paralist)val).sn >= 0)
					{
						((DIAE_paralist)val).scid = (Convert.IsDBNull(dataRow["pscid"]) ? (-1) : Convert.ToInt32(dataRow["pscid"]));
						((DIAE_paralist)val).name = (Convert.IsDBNull(dataRow["pname"]) ? string.Empty : Convert.ToString(dataRow["pname"]));
						((DIAE_paralist)val).cm = (Convert.IsDBNull(dataRow["pcm"]) ? string.Empty : Convert.ToString(dataRow["pcm"]));
						val.tagnm = (Convert.IsDBNull(dataRow["tagnm"]) ? string.Empty : Convert.ToString(dataRow["tagnm"]));
						list.Add(val);
					}
				}
				DataRow dataRow2 = dataWithParameters.Rows[0];
				return new DIAE_scriptMapModel
				{
					scid = Convert.ToInt32(dataRow2["scid"]),
					name = dataRow2["name"].ToString(),
					kid = dataRow2["kid"].ToString(),
					script = dataRow2["script"].ToString(),
					cm = dataRow2["cm"].ToString(),
					paraMapList = list
				};
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		return null;
	}

	public static DIAE_scriptMapModel GetObjectByScidAndTarget(string scid, int target)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected O, but got Unknown
		string queryString = string.Format("SELECT s.*, \r\n                p.sn as psn, p.scid as pscid, p.name as pname, p.cm as pcm, \r\n                m.[index] as mdx, m.tid, m.type, m.target, \r\n                t.tagnm \r\n                FROM DIAE_script as s \r\n                left JOIN DIAE_paralist as p on s.scid = p.scid \r\n                left join DIAE_paralistmap as m on m.sn = p.sn \r\n                left JOIN DIAE_tag as t on m.tid = t.tid \r\n                WHERE 1=1 AND s.{0}=@{0} and m.{1}=@{1}", "scid", "target");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("@scid", scid);
		dictionary.Add("@target", target.ToString());
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary);
			IList<DIAE_paralistMapModel> list = new List<DIAE_paralistMapModel>();
			if (dataWithParameters.Rows.Count > 0)
			{
				for (int i = 0; i < dataWithParameters.Rows.Count; i++)
				{
					DataRow dataRow = dataWithParameters.Rows[i];
					DIAE_paralistMapModel val = new DIAE_paralistMapModel();
					((DIAE_paralist)val).sn = (Convert.IsDBNull(dataRow["psn"]) ? (-1) : Convert.ToInt32(dataRow["psn"]));
					if (((DIAE_paralist)val).sn >= 0)
					{
						((DIAE_paralist)val).scid = (Convert.IsDBNull(dataRow["pscid"]) ? (-1) : Convert.ToInt32(dataRow["pscid"]));
						((DIAE_paralist)val).name = (Convert.IsDBNull(dataRow["pname"]) ? string.Empty : Convert.ToString(dataRow["pname"]));
						((DIAE_paralist)val).cm = (Convert.IsDBNull(dataRow["pcm"]) ? string.Empty : Convert.ToString(dataRow["pcm"]));
						val.tagnm = (Convert.IsDBNull(dataRow["tagnm"]) ? string.Empty : Convert.ToString(dataRow["tagnm"]));
						list.Add(val);
					}
				}
				DataRow dataRow2 = dataWithParameters.Rows[0];
				return new DIAE_scriptMapModel
				{
					scid = Convert.ToInt32(dataRow2["scid"]),
					name = dataRow2["name"].ToString(),
					kid = dataRow2["kid"].ToString(),
					script = dataRow2["script"].ToString(),
					cm = dataRow2["cm"].ToString(),
					paraMapList = list
				};
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
		return null;
	}
}
