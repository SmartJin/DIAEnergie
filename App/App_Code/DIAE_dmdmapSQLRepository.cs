using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_dmdmapSQLRepository : DiaSqlRepositoryBase<DIAE_dmdmapMapModel>
{
	private const string tableNAME = "DIAE_demand_mapping";

	private const string tableEQNAME = "DIAE_eq";

	private const string tableTAGNAME = "DIAE_tag";

	private const string fieldDMID = "dmid";

	private const string fieldDEMANDTAG = "demand_tag";

	private const string fieldSEQ = "seq";

	private const string fieldCONTROL = "control_tag";

	private const string fieldALARM = "alarm_value";

	private const string fieldLOADTYPE = "load_type";

	private const string fieldACTIONTYPE = "action_type";

	private const string fieldACTIONVALUE = "action_value";

	private const string fieldITV = "interval";

	private const string fieldENABLE = "control_enable";

	private const string fieldHIER = "hier_id";

	private const string fieldKID = "kid";

	private const string fieldDMDTAGNAME = "demand_tag_name";

	private const string fieldCTRLEQNAME = "eq_name";

	private const string fieldCTRLTAGNAME = "control_tag_name";

	private const string fieldEQNAME = "eqnm";

	private const string fieldTAGNAME = "tagnm";

	private const string fieldTID = "tid";

	private const string fieldEID = "eid";

	private const string fieldDEL = "del";

	private const string fieldTS = "ts";

	private static DateTime currentTime;

	public override IEnumerable<DIAE_dmdmapMapModel> GetCollectionBy(GenericQbeModel qbeObj)
	{
		string text = string.Format("SELECT A.{0}, A.{1}, A.{2}, A.{3}, A.{4}, A.{5}, A.{6}, A.{7}, A.{8}, A.{9}, A.{10}, \r\n            B.{11} AS demand_tag_name, C.{12} AS control_tag_name, D.{13} AS eq_name \r\n            FROM {14} A, {15} B, {16} C, {17} D WHERE 1=1", "dmid", "demand_tag", "seq", "control_tag", "alarm_value", "load_type", "action_type", "action_value", "interval", "control_enable", "hier_id", "tagnm", "tagnm", "eqnm", "DIAE_demand_mapping", "DIAE_tag", "DIAE_tag", "DIAE_eq");
		string arg = string.Format("A.{0} = B.{0} AND A.{1} = B.{3} AND B.del = '0' \r\n            AND A.{0} = C.{0} AND A.{2} = C.{3} AND C.del = '0' \r\n            AND C.{0} = D.{0} AND C.{4} = D.{4} AND D.del = '0'", "kid", "demand_tag", "control_tag", "tid", "eid");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>(new string[1] { "hier_id" });
		PropertyInfo[] properties = typeof(DIAE_dmdmapQbeModel).GetProperties(bindFlags);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = ((object)qbeObj).GetType().GetProperty(propertyInfo.Name).GetValue(qbeObj, null);
			if (value != null && (-1 == list.IndexOf(propertyInfo.Name.ToLower()) || Convert.ToInt32(value) != 0))
			{
				text += string.Format(" AND A.{0}=@{0}", propertyInfo.Name);
				dictionary.Add("@" + propertyInfo.Name, value.ToString());
			}
		}
		text += $" AND {arg}";
		if (!string.IsNullOrEmpty(qbeObj.OrderBy))
		{
			text += $" ORDER BY {qbeObj.OrderBy}";
		}
		return ADODB_MSSQL.GetDataWithParameters(DiaSqlRepositoryBase<DIAE_dmdmapMapModel>.connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_dmdmapMapModel>)((DataRow row) => new DIAE_dmdmapMapModel
		{
			dmid = row.Field<int>("dmid"),
			kid = DiaSqlRepositoryBase<DIAE_dmdmapMapModel>.currentKid,
			demand_tag = row.Field<int>("demand_tag"),
			seq = row.Field<short>("seq"),
			control_tag = row.Field<int>("control_tag"),
			alarm_value = row.Field<double>("alarm_value"),
			action_type = row.Field<string>("action_type"),
			action_value = row.Field<double>("action_value"),
			load_type = row.Field<short>("load_type"),
			interval = row.Field<int>("interval"),
			control_enable = row.Field<string>("control_enable"),
			hier_id = row.Field<short>("hier_id"),
			demand_tag_name = row.Field<string>("demand_tag_name"),
			control_tag_name = row.Field<string>("control_tag_name"),
			eq_name = row.Field<string>("eq_name")
		}));
	}

	public static void UpdateCtrlStrategy(IList<DIAE_demand_mappingMapModel> objectSet)
	{
		if (objectSet == null || objectSet.Count == 0)
		{
			return;
		}
		SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		if (ConnectionState.Open == sqlConnection.State)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			currentTime = DataHandlerDBCommon.GetCurrentTime();
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (DIAE_demand_mappingMapModel item in objectSet)
			{
				if (1 == item.del)
				{
					_DelelteCtrlStrategy(item, sqlConnection, sqlTransaction);
				}
				else if (item.dmid == 0)
				{
					_InsertCtrlStrategy(item, sqlConnection, sqlTransaction);
				}
				else
				{
					_UpdateCtrlStrategy(item, sqlConnection, sqlTransaction);
				}
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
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

	private static void _InsertCtrlStrategy(DIAE_demand_mappingMapModel obj, SqlConnection connection, SqlTransaction transaction)
	{
		SqlCommand sqlCommand = new SqlCommand(string.Format("INSERT INTO {0} ({1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12})\r\n                values (@{1},@{2},@{3},@{4},@{5},@{6},@{7},@{8},@{9},@{10},@{11},@{12})", "DIAE_demand_mapping", "kid", "hier_id", "demand_tag", "seq", "control_tag", "alarm_value", "load_type", "action_type", "action_value", "interval", "control_enable", "ts"), connection);
		sqlCommand.Parameters.AddWithValue("kid", DiaSqlRepositoryBase<DIAE_dmdmapMapModel>.currentKid);
		sqlCommand.Parameters.AddWithValue("hier_id", obj.hier_id);
		sqlCommand.Parameters.AddWithValue("demand_tag", obj.demand_tag);
		sqlCommand.Parameters.AddWithValue("seq", obj.seq);
		sqlCommand.Parameters.AddWithValue("control_tag", obj.control_tag);
		sqlCommand.Parameters.AddWithValue("alarm_value", obj.alarm_value);
		sqlCommand.Parameters.AddWithValue("load_type", obj.load_type);
		sqlCommand.Parameters.AddWithValue("action_type", obj.action_type);
		sqlCommand.Parameters.AddWithValue("action_value", obj.action_value);
		sqlCommand.Parameters.AddWithValue("interval", obj.interval);
		sqlCommand.Parameters.AddWithValue("control_enable", obj.control_enable);
		sqlCommand.Parameters.AddWithValue("ts", currentTime);
		sqlCommand.Transaction = transaction;
		sqlCommand.ExecuteNonQuery();
	}

	private static void _UpdateCtrlStrategy(DIAE_demand_mappingMapModel obj, SqlConnection connection, SqlTransaction transaction)
	{
		SqlCommand sqlCommand = new SqlCommand(string.Format("UPDATE {0} SET {1}=@{1}, {2}=@{2}, {3}=@{3} WHERE {4}=@{4} AND {5}={5}", "DIAE_demand_mapping", "seq", "control_enable", "ts", "dmid", "kid"), connection);
		sqlCommand.Parameters.AddWithValue("seq", obj.seq);
		sqlCommand.Parameters.AddWithValue("control_enable", obj.control_enable);
		sqlCommand.Parameters.AddWithValue("ts", currentTime);
		sqlCommand.Parameters.AddWithValue("dmid", obj.dmid);
		sqlCommand.Parameters.AddWithValue("kid", DiaSqlRepositoryBase<DIAE_dmdmapMapModel>.currentKid);
		sqlCommand.Transaction = transaction;
		sqlCommand.ExecuteNonQuery();
	}

	private static void _DelelteCtrlStrategy(DIAE_demand_mappingMapModel obj, SqlConnection connection, SqlTransaction transaction)
	{
		if (obj.dmid != 0)
		{
			SqlCommand sqlCommand = new SqlCommand(string.Format("UPDATE {0} SET {1}=@{1}, {2}=@{2} WHERE {3}=@{3} AND {4}={4}", "DIAE_demand_mapping", "del", "ts", "dmid", "kid"), connection);
			sqlCommand.Parameters.AddWithValue("del", '1');
			sqlCommand.Parameters.AddWithValue("ts", currentTime);
			sqlCommand.Parameters.AddWithValue("dmid", obj.dmid);
			sqlCommand.Parameters.AddWithValue("kid", DiaSqlRepositoryBase<DIAE_dmdmapMapModel>.currentKid);
			sqlCommand.Transaction = transaction;
			sqlCommand.ExecuteNonQuery();
		}
	}
}
