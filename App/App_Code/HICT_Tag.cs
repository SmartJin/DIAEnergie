using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Newtonsoft.Json;

public class HICT_Tag : IHICT_History
{
	private static string cnnstr = DaoConst.ConnString;

	public string _kid = "";

	public int _tid;

	private string _tp = "Tag";

	private string _scripttp = "'SCRIPT','DEMAND'";

	private string _eccid = "";

	private string _egid = "";

	public HICT_Tag()
	{
		_kid = "0";
		_tid = 0;
	}

	public HICT_Tag(int tid, string kid)
	{
		_kid = kid;
		_tid = tid;
	}

	public HICT_Tag(int tid, string kid, string tp)
	{
		_kid = kid;
		_tid = tid;
		_tp = tp;
		_scripttp = ((tp == "SCRIPT") ? DataHandlerCommon.GetScriptType() : "");
	}

	public string _GetData(string sdt, string edt, string tlnm)
	{
		string pError = "";
		string result = "[]";
		DataTable dataTable = new DataTable();
		string text = "";
		if (_tid == 0)
		{
			return result;
		}
		string visualTag = IHICT_Common.GetVisualTag(_tid);
		if (visualTag == "")
		{
			return result;
		}
		text = string.Format("select *   from DIAE_vwdata_" + tlnm + "  where tid={0}  and ts>='{1}' and ts<='{2}'  order by ts asc ", visualTag, sdt, edt);
		dataTable = ADODBInterface.OpenDataTable(cnnstr, text, out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return result;
		}
		return DT_To_Json(dataTable);
	}

	public string _GetDataWithCarbon(string sdt, string edt, string tlnm, string carbon)
	{
		UDCarbonMapModel val = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(carbon);
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		int num = 0;
		decimal num2 = 1m;
		DateTime dateTime = Convert.ToDateTime(sdt);
		DateTime dateTime2 = Convert.ToDateTime(edt);
		DateTime dateTime3 = dateTime;
		if (val != null)
		{
			enumerable = DIAE_carbonSQLRepository.getDetailbyTime(dateTime, dateTime2, val.carbonId);
			num = enumerable.Count();
			num2 = enumerable.FirstOrDefault().Value;
		}
		string pError = "";
		string result = "[]";
		DataTable dataTable = new DataTable();
		string pSql = "";
		if (_tid == 0)
		{
			return result;
		}
		string visualTag = IHICT_Common.GetVisualTag(_tid);
		if (visualTag == "")
		{
			return result;
		}
		if (num == 0)
		{
			pSql = string.Format("select kid,tid,result,ts   from DIAE_vwdata_" + tlnm + "  where tid={0}  and ts>='{1}' and ts<='{2}'  order by ts asc ", visualTag, sdt, edt);
		}
		else if (num == 1)
		{
			pSql = string.Format("select kid,tid,result*{3} as result ,ts   from DIAE_vwdata_" + tlnm + "  where tid={0}  and ts>='{1}' and ts<='{2}'  order by ts asc ", visualTag, sdt, edt, num2);
		}
		else if (num >= 2)
		{
			string text = "";
			int num3 = 0;
			foreach (DIAE_carbonDetailMapModel item in enumerable)
			{
				num3++;
				num2 = item.Value;
				DateTime dateTime4 = new DateTime(item.Year, item.Month, 1).AddMonths(1);
				if (text == "")
				{
					text = string.Format("select kid,tid,result*{3} as result ,ts   from DIAE_vwdata_" + tlnm + "  where tid={0}  and ts>='{1}' and ts<'{2}' ", visualTag, dateTime3.ToString("yyyy-MM-dd HH:mm:ss"), dateTime4.ToString("yyyy-MM-dd HH:mm:ss"), num2);
				}
				else if (num3 == enumerable.Count())
				{
					dateTime4 = dateTime2;
					text = text + " union " + string.Format("select kid,tid,result*{3} as result ,ts   from DIAE_vwdata_" + tlnm + "  where tid={0}  and ts>='{1}' and ts<='{2}' ", visualTag, dateTime3.ToString("yyyy-MM-dd HH:mm:ss"), dateTime4.ToString("yyyy-MM-dd HH:mm:ss"), num2);
				}
				else
				{
					text = text + " union " + string.Format("select kid,tid,result*{3} as result ,ts   from DIAE_vwdata_" + tlnm + "  where tid={0}  and ts>='{1}' and ts<'{2}' ", visualTag, dateTime3.ToString("yyyy-MM-dd HH:mm:ss"), dateTime4.ToString("yyyy-MM-dd HH:mm:ss"), num2);
				}
				dateTime3 = dateTime4;
			}
			pSql = $"select * from  ({text}) as a order by a.ts ";
		}
		dataTable = ADODBInterface.OpenDataTable(cnnstr, pSql, out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return result;
		}
		return DT_To_Json(dataTable);
	}

	public string _GetAllData(string sdt, string edt, string tlnm)
	{
		string pError = "";
		string result = "[]";
		DataTable dataTable = new DataTable();
		string text = "";
		if (_tid == 0)
		{
			return result;
		}
		string visualTag = IHICT_Common.GetVisualTag(_tid);
		if (visualTag == "")
		{
			return result;
		}
		text = string.Format("select a.ts,a.result,a.tid,a.kid,b.cm   from DIAE_vwdata_" + tlnm + " a  inner join DIAE_tag b on a.tid = b.tid  where a.tid={0}  and a.ts>='{1}' and a.ts<='{2}'  order by a.ts asc ", visualTag, sdt, edt);
		dataTable = ADODBInterface.OpenDataTable(cnnstr, text, out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return result;
		}
		return DT_To_Json(dataTable);
	}

	public string _GetDdlLst(string[] lst)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		string text = " and coalesce(search,'0')<>'0' ";
		string result = "[]";
		string text2 = "";
		new DataTable();
		DynamicParameters val = new DynamicParameters();
		if (lst.Length != 0 && lst != null)
		{
			text2 = "select tid as value, tagnm as text from DIAE_tag where del='0' and eid IN @eid " + text + " order by text";
			val.Add("eid", (object)lst, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			if (_tp == "SCRIPT")
			{
				val = new DynamicParameters();
				val.Add("tp", (object)_scripttp.Replace("'", "").Split(','), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val.Add("hiers", (object)lst, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text2 = "select tid as value, tagnm as text from DIAE_tag where del='0'  and tp in @tp and hier_id IN @hiers " + text + " order by text";
			}
			IEnumerable<PgDropDownMapModel> pValue = null;
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				pValue = SqlMapper.Query<PgDropDownMapModel>((IDbConnection)sqlConnection, text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			return DataHandlerCommon.ConvertToJsonString(pValue);
		}
		return result;
	}

	public string _GetTagParent()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		string result = "[]";
		new DataTable();
		string text = "";
		if (_tid == 0)
		{
			return result;
		}
		text = "select DIAE_pg.hier_id as hier_id , DIAE_tag.eid as eid, DIAE_eq.eqnm as eqnm from DIAE_tag  inner join DIAE_eq on DIAE_eq.eid = DIAE_tag.eid  inner join DIAE_pg on DIAE_pg.pgid = DIAE_eq.pgid where DIAE_tag.del = '0'   and DIAE_tag.tid = @tid ";
		if (_tp == "SCRIPT")
		{
			text = "select DIAE_tag.hier_id as hier_id  from DIAE_tag  where DIAE_tag.del = '0' and DIAE_tag.tid=@tid ";
		}
		DynamicParameters val = new DynamicParameters();
		val.Add("tid", (object)_tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		DIAE_eqTagHierMapModel val2 = new DIAE_eqTagHierMapModel();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_eqTagHierMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val2 == null)
		{
			return result;
		}
		return DataHandlerCommon.ConvertToJsonString(new List<DIAE_eqTagHierMapModel> { val2 });
	}

	protected static string DT_To_Json(DataTable dt)
	{
		if (dt.Rows.Count == 0)
		{
			DataRow row = dt.NewRow();
			dt.Rows.Add(row);
		}
		return JsonConvert.SerializeObject((object)dt, (Formatting)1);
	}

	public string _GetConf()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		string result = "[]";
		new DataTable();
		string text = "";
		if (_tid == 0 && _kid == "")
		{
			return result;
		}
		DynamicParameters val = new DynamicParameters();
		text = "select * from (select tid,tagnm,eid,tp,reg,un,hier_id,cm from diae_tag where eid =0  union  select  diae_tag.tid,diae_tag.tagnm,diae_tag.eid,diae_tag.tp,diae_tag.reg,diae_tag.un,diae_pg.hier_id,diae_tag.cm from diae_tag left join diae_eq on diae_tag.eid=diae_eq.eid left join diae_pg on diae_pg.pgid= diae_eq.pgid where diae_tag.eid<>0  ) as a where a.tid=@tid";
		val.Add("tid", (object)_tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		DIAE_shifttagMapModel val2 = new DIAE_shifttagMapModel();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val2 == null)
		{
			return result;
		}
		if ("Visual" == val2.tp)
		{
			string Outclmn = val2.un;
			IHICT_Common.GetTagByclmn(val2.reg, _kid, "un", out Outclmn);
			val2.un = Outclmn;
		}
		return DataHandlerCommon.ConvertToJsonString(new List<DIAE_shifttagMapModel> { val2 });
	}

	public string _GetConfbyCln(string clmn)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		string result = "";
		new DataTable();
		string text = "";
		if (_tid == 0 && _kid == "")
		{
			return result;
		}
		text = "select *  from DIAE_tag  where  tid=@tid    order by ts asc ";
		DynamicParameters val = new DynamicParameters();
		val.Add("tid", (object)_tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		DIAE_shifttagMapModel val2 = new DIAE_shifttagMapModel();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val2 == null)
		{
			return result;
		}
		if ("Visual" == val2.tp)
		{
			string Outclmn = val2.un;
			IHICT_Common.GetTagByclmn(val2.reg, _kid, "un", out Outclmn);
			val2.un = Outclmn;
		}
		PropertyInfo[] properties = typeof(DIAE_shifttagMapModel).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, clmn, ignoreCase: true) == 0)
			{
				result = Convert.ToString(((object)val2).GetType().GetProperty(propertyInfo.Name).GetValue(val2, null));
			}
		}
		return result;
	}

	public double _GetEccVal(DateTime ts, short egy_id, int ecc_id)
	{
		throw new NotImplementedException();
	}
}
