using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;

public class DIAE_paralistSQLRepository
{
	private const string TABLE_NAME = "DIAE_paralist";

	private const string FIELD_NAME = "name";

	private const string FIELD_KID = "kid";

	private const string FIELD_SCID = "scid";

	private const string FIELD_CM = "cm";

	private const string FIELD_SN = "sn";

	private const string FIELD_LP_EGID = "egy_id";

	private static readonly string connString = DaoConst.ConnString;

	private static readonly string gkid = DataHandlerDBCommon.GetDeviceID();

	public static IEnumerable<DIAE_paralist> GetCollectionBy(DIAE_paralistQbeModel qbeObject)
	{
		string text = string.Format("SELECT {0}, {1}, {2}, {3}, {4} FROM {5} WHERE 1=1 ", "sn", "scid", "name", "cm", "kid", "DIAE_paralist");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_paralistQbeModel).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = ((object)qbeObject).GetType().GetProperty(propertyInfo.Name).GetValue(qbeObject, null);
			if (value != null)
			{
				if (string.Compare(propertyInfo.Name, "sn", ignoreCase: true) == 0 && Convert.ToInt32(value) == 0)
				{
					continue;
				}
				text += string.Format(" AND {0}=@{0}", propertyInfo.Name);
				dictionary.Add("@" + propertyInfo.Name, value.ToString());
			}
			if (!string.IsNullOrEmpty(((GenericQbeModel)qbeObject).OrderBy))
			{
				text += $" ORDER BY {((GenericQbeModel)qbeObject).OrderBy}";
			}
		}
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_paralist>)((DataRow row) => new DIAE_paralist
			{
				scid = row.Field<int>("scid"),
				kid = row.Field<string>("kid"),
				name = row.Field<string>("name"),
				sn = row.Field<int>("sn"),
				cm = row.Field<string>("cm")
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}

	public static MessageModel Create(DIAE_paralist instance)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(string.Format("@{0}", "name"), instance.name);
		dictionary.Add(string.Format("@{0}", "scid"), instance.scid.ToString());
		dictionary.Add(string.Format("@{0}", "kid"), gkid);
		dictionary.Add(string.Format("@{0}", "cm"), instance.cm);
		return ExecuteSql(string.Format("insert into {0} ({1}, {2}, {3}, {4}) values (@{1}, @{2}, @{3}, @{4})", "DIAE_paralist", "scid", "name", "cm", "kid"), dictionary);
	}

	public static string GetDeviceAndTagByEnergyId(string egids)
	{
		string pSql = string.Format("\r\n            select lp.loop_id, lp.egy_id, lp.eid, lp.tid, eq.eqnm, t.tagnm  \r\n            from DIAE_loopmap as lp \r\n            inner join DIAE_eq as eq on eq.eid = lp.eid \r\n            inner join DIAE_tag as t on t.tid = lp.tid \r\n            where lp.{0} in ({1}) and lp.tid <> 0 ", "egy_id", egids);
		string pError;
		DataTable dataTable = ADODBInterface.OpenDataTable(connString, pSql, out pError);
		string empty = string.Empty;
		if (dataTable.Rows.Count <= 0)
		{
			return empty;
		}
		return JsonConvert.SerializeObject((object)dataTable, (Formatting)1);
	}

	public static string GetEqnmByTid(int tid)
	{
		string pSql = $"select eqnm from DIAE_eq where eid=( \r\n                select eid from DIAE_tag where tid={tid})";
		string pError;
		return JsonConvert.SerializeObject((object)ADODBInterface.GetData(connString, pSql, out pError), (Formatting)1);
	}

	public static MessageModel ExecuteSql(string queryString, Dictionary<string, string> paraDic)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		MessageModel val = new MessageModel
		{
			IsCompleted = true
		};
		try
		{
			int num = ADODB_MSSQL.ExecuteSqlWithParameters(connString, queryString, paraDic);
			val.MessagesDesc = $"Affected Rows: {num}";
			return val;
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			throw;
		}
	}
}
