using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using Lib.Domain;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_dmdsetSQLRepository : DiaSqlRepositoryBase<DIAE_demand_setting>
{
	private const string tableNAME = "DIAE_demand_setting";

	private const string fieldHIER = "hier_id";

	private const string fieldKID = "kid";

	private const string fieldDTYPE = "ds_type";

	private const string fieldDVALUE = "ds_value";

	private const string fieldTS = "ts";

	public override IEnumerable<DIAE_demand_setting> GetCollectionBy(GenericQbeModel qbeObj)
	{
		string text = string.Format("SELECT {0}, {1}, {2}, {3} FROM {4} WHERE 1=1", "kid", "hier_id", "ds_type", "ds_value", "DIAE_demand_setting");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>(new string[1] { "hier_id" });
		PropertyInfo[] properties = typeof(DIAE_dmdsetQbeModel).GetProperties(bindFlags);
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
		return ADODB_MSSQL.GetDataWithParameters(DiaSqlRepositoryBase<DIAE_demand_setting>.connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_demand_setting>)((DataRow row) => new DIAE_demand_setting
		{
			kid = row.Field<string>("kid"),
			hier_id = row.Field<short>("hier_id"),
			ds_type = row.Field<short>("ds_type"),
			ds_value = row.Field<double>("ds_value")
		}));
	}

	public static void SaveDemandSetting(IList<DIAE_demand_setting> objectSet)
	{
		if (objectSet == null || objectSet.Count == 0)
		{
			return;
		}
		SqlConnection sqlConnection = new SqlConnection(DiaSqlRepositoryBase<DIAE_demand_setting>.connString);
		if (ConnectionState.Open == sqlConnection.State)
		{
			sqlConnection.Close();
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = null;
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			SqlCommand sqlCommand = new SqlCommand(string.Format("DELETE FROM {0} WHERE {1}={2} AND {3}='{4}'", "DIAE_demand_setting", "hier_id", objectSet[0].hier_id, "kid", DiaSqlRepositoryBase<DIAE_demand_setting>.currentKid), sqlConnection);
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.ExecuteNonQuery();
			DateTime currentTime = DataHandlerDBCommon.GetCurrentTime();
			foreach (DIAE_demand_setting item in objectSet)
			{
				SqlCommand sqlCommand2 = new SqlCommand(string.Format("INSERT INTO {0} ({1},{2},{3},{4},{5}) values (@{1},@{2},@{3},@{4},@{5})", "DIAE_demand_setting", "kid", "hier_id", "ds_type", "ds_value", "ts"), sqlConnection);
				sqlCommand2.Parameters.AddWithValue("kid", DiaSqlRepositoryBase<DIAE_demand_setting>.currentKid);
				sqlCommand2.Parameters.AddWithValue("hier_id", item.hier_id);
				sqlCommand2.Parameters.AddWithValue("ds_type", item.ds_type);
				sqlCommand2.Parameters.AddWithValue("ds_value", item.ds_value);
				sqlCommand2.Parameters.AddWithValue("ts", currentTime);
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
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
}
