using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_biiSQLRepository
{
	private static readonly string connString = DaoConst.ConnString;

	private const string BII_ID_FIELD = "bii_id";

	private const string BII_TYPE_FIELD = "bii_type";

	private const string KID_FIELD = "kid";

	private const string NAME_FIELD = "name";

	private const string UNIT_FIELD = "unit";

	private const string V_APPEND_FIELD = "v_append";

	private const string TABLE_NAME = "DIAE_bii";

	private const string HIER_ID_FIELD = "hier_id";

	private const string BI_ID_FIELD = "bi_id";

	public static DIAE_bii GetObject(int bii_id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		string queryString = "select bii_id, bii_type, kid, name, unit, v_append \r\n                from DIAE_bii where bii_id=@bii_id";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("@bii_id", bii_id.ToString());
		DIAE_bii result = null;
		try
		{
			DataTable dataWithParameters = ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary);
			if (dataWithParameters.Rows.Count > 0)
			{
				DataRow dataRow = dataWithParameters.Rows[0];
				result = new DIAE_bii
				{
					bii_id = (int)dataRow["bii_id"],
					bii_type = (int)dataRow["bii_type"],
					kid = (string)dataRow["kid"],
					name = (string)dataRow["name"],
					unit = (Convert.IsDBNull(dataRow["unit"]) ? "" : Convert.ToString(dataRow["unit"])),
					v_append = (int)dataRow["v_append"]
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

	public static IEnumerable<DIAE_bii> GetCollectionsBy(DIAE_biiQbeModel qbeObject)
	{
		string text = string.Format("\r\n            SELECT bii_id, bii_type, kid, name, unit, v_append from {0} where 1=1 ", "DIAE_bii");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text2 = string.Empty;
		if (qbeObject.bii_id != 0)
		{
			text2 += string.Format(" and {0}=@{0}", "bii_id");
			dictionary.Add(string.Format("@{0}", "bii_id"), qbeObject.bii_id.ToString());
		}
		if (qbeObject.bii_type >= 0)
		{
			text2 += string.Format(" and {0}=@{0}", "bii_type");
			dictionary.Add(string.Format("@{0}", "bii_type"), qbeObject.bii_type.ToString());
		}
		if (!string.IsNullOrEmpty(qbeObject.kid))
		{
			text2 += string.Format(" and {0}=@{0}", "kid");
			dictionary.Add(string.Format("@{0}", "kid"), qbeObject.kid);
		}
		if (!string.IsNullOrEmpty(qbeObject.name))
		{
			text2 += string.Format(" and {0}=@{0}", "name");
			dictionary.Add(string.Format("@{0}", "name"), qbeObject.name);
		}
		if (!string.IsNullOrEmpty(qbeObject.unit))
		{
			text2 += string.Format(" and {0}=@{0}", "unit");
			dictionary.Add(string.Format("@{0}", "unit"), qbeObject.unit);
		}
		text2 = (string.IsNullOrEmpty(((GenericQbeModel)qbeObject).OrderBy) ? (text2 + string.Format(" order by {0}", "name")) : (text2 + $" order by {((GenericQbeModel)qbeObject).OrderBy}"));
		text += text2;
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(connString, text, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_bii>)((DataRow row) => new DIAE_bii
			{
				bii_id = row.Field<int>("bii_id"),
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

	public static IEnumerable<DIAE_bii> GetBiiItemsBy(int hier_id)
	{
		string queryString = string.Format("\r\n            select bi.bi_id, bi.hier_id, bii.* from DIAE_bi as bi \r\n            inner join DIAE_bii as bii on bii.bii_id=bi.bii_id\r\n            where bi_id in (SELECT MIN(bi_id) FROM DIAE_bi GROUP BY bii_id, hier_id) and {0}=@{0}", "hier_id");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("@hier_id", hier_id.ToString());
		IEnumerable<DIAE_bii> enumerable = null;
		try
		{
			return ADODB_MSSQL.GetDataWithParameters(connString, queryString, dictionary).AsEnumerable().Select((Func<DataRow, DIAE_bii>)((DataRow row) => new DIAE_bii
			{
				bii_id = row.Field<int>("bi_id"),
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
}
