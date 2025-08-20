using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public abstract class DiaUiComponentBase
{
	protected class ChartInfo
	{
		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("data")]
		public string[] Data { get; set; }

		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("un")]
		public string Un { get; set; }

		[JsonProperty("min")]
		public double Min { get; set; }

		[JsonProperty("max")]
		public double Max { get; set; }

		[JsonProperty("total")]
		public double Total { get; set; }
	}

	protected class ChartInfoList
	{
		[JsonProperty("chartinfo")]
		public List<ChartInfo> ChartInfo { get; set; }
	}

	protected static readonly string connString = DaoConst.ConnString;

	protected string currentKid = DaoConst.KidValue;

	protected string defaultEmptyJson = "{}";

	protected string defaultEmptyArray = "[]";

	protected string defaultTimeFormat = "yyyy-MM-dd HH:mm:ss";

	private string jsonHeader = "application/json";

	public DiaUiComponentBase()
	{
	}

	protected List<DateTime> GetHolidaysList(DateTime start, DateTime end, bool bInclude)
	{
		List<DateTime> list = new List<DateTime>();
		if (bInclude)
		{
			return list;
		}
		string pError = "";
		string format = "SELECT ts FROM DIAE_hd WHERE ts BETWEEN '{0}' AND '{1}' ORDER BY ts";
		string text = "yyyy-MM-dd HH:mm:ss";
		format = string.Format(format, start.ToString(text), end.ToString(text));
		foreach (DataRow row in ADODBInterface.OpenDataTable(connString, format, out pError).Rows)
		{
			list.Add(DateTime.Parse(row["ts"].ToString()));
		}
		return list;
	}

	protected List<DateTime> GetHolidaysListNew(DateTime start, DateTime end, bool bInclude, short id_cld)
	{
		List<DateTime> list = new List<DateTime>();
		if (bInclude)
		{
			return list;
		}
		string pError = "";
		string format = "SELECT ts FROM DIAE_hd WHERE ts BETWEEN '{0}' AND '{1}' and id_cld={2} ORDER BY ts";
		string text = "yyyy-MM-dd HH:mm:ss";
		format = string.Format(format, start.ToString(text), end.ToString(text), id_cld);
		foreach (DataRow row in ADODBInterface.OpenDataTable(connString, format, out pError).Rows)
		{
			list.Add(DateTime.Parse(row["ts"].ToString()));
		}
		return list;
	}

	protected DataTable GetHierEgyInfoByTid(string tid, string kid)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		IEnumerable<HierEgyMapModel> query = null;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT A.hier_id, A.egy_id, C.tid, C.kid, C.tp, '' as un, B.name as cm");
			stringBuilder.Append(" FROM DIAE_udloopmap A, DIAE_energytype B, DIAE_udlooptagmap C");
			stringBuilder.Append(" WHERE A.egy_id = B.egy_id AND A.udloopmapid = C.udloopmapid");
			stringBuilder.Append(" AND A.udloopmapid = @id AND A.kid = @kid");
			DynamicParameters val = new DynamicParameters();
			val.Add("id", (object)tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("kid", (object)kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			query = SqlMapper.Query<HierEgyMapModel>((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		return DataHandlerCommon.LinqQueryToDataTable(query);
	}

	protected int GetPrecisionByTid(string tid, string kid)
	{
		return DIAE_tagSQLRepository.GetObject(int.Parse(tid), kid).Tag_Decimal;
	}

	protected string GetUnitTypeByName(string name)
	{
		string text = DIAE_unSQLRepository.GetObject(name, "zh-tw").en;
		if (string.IsNullOrEmpty(text))
		{
			text = "0";
		}
		return text;
	}

	protected bool IsValidCondition(DataTable ud)
	{
		if (ud.Rows.Count != 1)
		{
			return false;
		}
		DataRow dataRow = ud.Rows[0];
		if (dataRow["udtp"].ToString().Trim().Length == 0)
		{
			return true;
		}
		if (dataRow["tp"].ToString().Trim().EndsWith("UsrMan_"))
		{
			return true;
		}
		string[] array = dataRow["udtp"].ToString().Trim().Split(';');
		string[] array2 = dataRow["tid"].ToString().Trim().Split(';');
		string[] array3 = dataRow["hl"].ToString().Trim().Split(';');
		string[] array4 = dataRow["kl"].ToString().Trim().Split(';');
		bool flag;
		if (!(flag = array.Length == array2.Length && array2.Length == array3.Length && array3.Length == array4.Length))
		{
			return false;
		}
		int num = 0;
		string[] array5 = array;
		foreach (string text in array5)
		{
			if ("Tag" == text)
			{
				flag = array3[num].Trim().Length > 0;
			}
			if (!(flag = flag && array2[num].Trim().Length > 0 && array4[num].Trim().Length > 0))
			{
				break;
			}
			num++;
		}
		return flag;
	}

	public virtual JArray GetChartInfo(string kid, string pgid, string hid)
	{
		return JArray.Parse(defaultEmptyArray);
	}
}
