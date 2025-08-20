using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Newtonsoft.Json;

public class HICT_Loop : IHICT_History
{
	private static string cnnstr = DaoConst.ConnString;

	private string _kid = "";

	private string _lid = "";

	private string _hid = "";

	private string _egid = "";

	private string _eccid = "";

	private string _lpun = "";

	private Dictionary<DateTime, double> _ecc = new Dictionary<DateTime, double>();

	private Dictionary<string, List<string>> _tp = new Dictionary<string, List<string>>();

	public HICT_Loop(string lid, string kid, string eccid)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		_kid = kid;
		_lid = lid;
		_eccid = eccid;
		string text = "";
		List<string> value = new List<string>();
		List<string> value2 = new List<string>();
		new DataTable();
		text = "select hier_id as hid, egy_id as egid, tid as tid ,tp as tp from DIAE_udloopmap  inner join DIAE_udlooptagmap on  DIAE_udloopmap.udloopmapid = DIAE_udlooptagmap.udloopmapid where DIAE_udloopmap.udloopmapid=@lid ";
		DynamicParameters val = new DynamicParameters();
		val.Add("lid", (object)lid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		IEnumerable<IHCTLoopMapModel> enumerable = null;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<IHCTLoopMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable.Count() == 0)
		{
			return;
		}
		_tp.Add("positive", value);
		_tp.Add("negative", value2);
		int num = 0;
		foreach (IHCTLoopMapModel item in enumerable)
		{
			_egid = item.egid.ToString();
			_hid = item.hid.ToString();
			if (!string.IsNullOrEmpty(item.tid.ToString()) && !string.IsNullOrEmpty(item.tp.ToString()))
			{
				if (item.tp == 1)
				{
					_tp["positive"].Add(item.tid.ToString());
				}
				else
				{
					_tp["negative"].Add(item.tid.ToString());
				}
				if (num == 0)
				{
					IHICT_Common.GetTagByclmn(item.tid.ToString(), kid, "un", out _lpun);
				}
				num++;
			}
		}
		_GetEccFac();
	}

	public HICT_Loop(string hid, string egid, string kid, string eccid)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		_kid = kid;
		_hid = hid;
		_egid = egid;
		_eccid = eccid;
		string text = "";
		List<string> value = new List<string>();
		List<string> value2 = new List<string>();
		new DataTable();
		text = "select udloopmapid as lid from DIAE_udloopmap  where DIAE_udloopmap.hier_id=@hid and DIAE_udloopmap.egy_id =@egid ";
		DynamicParameters val = new DynamicParameters();
		val.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("egid", (object)egid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		IEnumerable<IHCTLoopMapModel> source = null;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			source = SqlMapper.Query<IHCTLoopMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (source.Count() == 0)
		{
			return;
		}
		_lid = source.FirstOrDefault().lid.ToString();
		val = new DynamicParameters();
		val.Add("lid", (object)_lid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		text = "select udloopmapid as lid, tid as tid ,tp as tp from DIAE_udlooptagmap  where udloopmapid=@lid ";
		source = null;
		using (SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString))
		{
			source = SqlMapper.Query<IHCTLoopMapModel>((IDbConnection)sqlConnection2, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (source.Count() == 0)
		{
			return;
		}
		_tp.Add("positive", value);
		_tp.Add("negative", value2);
		int num = 0;
		foreach (IHCTLoopMapModel item in source)
		{
			if (!string.IsNullOrEmpty(item.tid.ToString()) && !string.IsNullOrEmpty(item.tp.ToString()))
			{
				if (item.tp == 1)
				{
					_tp["positive"].Add(item.tid.ToString());
				}
				else
				{
					_tp["negative"].Add(item.tid.ToString());
				}
				if (num == 0)
				{
					IHICT_Common.GetTagByclmn(item.tid.ToString(), kid, "un", out _lpun);
				}
				num++;
			}
		}
		_GetEccFac();
	}

	public string _GetDataWithCarbon(string sdt, string edt, string tlnm, string carbon)
	{
		UDCarbonMapModel val = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(carbon);
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		int num = 0;
		decimal num2 = 1m;
		DateTime dateTime = Convert.ToDateTime(sdt);
		DateTime etime = Convert.ToDateTime(edt);
		DateTime dateTime2 = dateTime;
		if (val != null)
		{
			enumerable = DIAE_carbonSQLRepository.getDetailbyTime(dateTime, etime, val.carbonId);
			num = enumerable.Count();
			num2 = enumerable.FirstOrDefault().Value;
		}
		string result = "[]";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		Dictionary<DateTime, double> dictionary = new Dictionary<DateTime, double>();
		string pSql = "";
		string pError = "";
		if (_tp.Count <= 0)
		{
			return result;
		}
		foreach (KeyValuePair<string, List<string>> item in _tp)
		{
			dataTable2 = new DataTable();
			int num3 = ((!(item.Key == "negative")) ? 1 : (-1));
			string[] array = item.Value.ToArray();
			int num4 = 0;
			for (int i = 0; i < array.Length; i++)
			{
				num4 = int.Parse(array[i]);
				array[i] = IHICT_Common.GetVisualTag(num4);
			}
			string text = string.Join(",", array);
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			switch (num)
			{
			case 0:
				pSql = string.Format("select  sum(result) as result ,ts  from DIAE_vwdata_" + tlnm + "  where tid IN ({0})  and ts>='{1}' and ts<='{2}'  group by ts  order by ts asc ", text, sdt, edt);
				break;
			case 1:
				num2 = enumerable.FirstOrDefault().Value;
				pSql = string.Format("select  sum(result)*{3} as result ,ts  from DIAE_vwdata_" + tlnm + "  where tid IN ({0})  and ts>='{1}' and ts<='{2}'  group by ts  order by ts asc ", text, sdt, edt, num2);
				break;
			case 2:
			{
				string text2 = "";
				int num5 = 0;
				foreach (DIAE_carbonDetailMapModel item2 in enumerable)
				{
					num5++;
					num2 = item2.Value;
					DateTime dateTime3 = new DateTime(item2.Year, item2.Month, 1).AddMonths(1).AddDays(-1.0);
					text2 = ((!(text2 == "")) ? (text2 + " union " + string.Format("select kid,tid,result*{3} as result ,ts   from DIAE_vwdata_" + tlnm + "  where tid IN ({0})  and ts>'{1}' and ts<='{2}' ", text, dateTime2.ToString("yyyy-MM-dd HH:mm:ss"), dateTime3.ToString("yyyy-MM-dd HH:mm:ss"), num2)) : string.Format("select kid,tid,result*{3} as result ,ts  from DIAE_vwdata_" + tlnm + "  where tid IN ({0})  and ts>='{1}' and ts<='{2}' ", text, dateTime2.ToString("yyyy-MM-dd HH:mm:ss"), dateTime3.ToString("yyyy-MM-dd HH:mm:ss"), num2));
					dateTime2 = dateTime3;
				}
				pSql = $"select * from  ({text2}) as a order by a.ts";
				break;
			}
			}
			dataTable2 = ADODBInterface.OpenDataTable(cnnstr, pSql, out pError);
			if (dataTable2.Rows.Count <= 0)
			{
				continue;
			}
			double num6 = 1.0;
			for (int j = 0; j < dataTable2.Rows.Count; j++)
			{
				if (DateTime.TryParse(dataTable2.Rows[j]["ts"].ToString(), out var result2) && double.TryParse(dataTable2.Rows[j]["result"].ToString(), out var result3))
				{
					if (dictionary.ContainsKey(result2))
					{
						dictionary[result2] += result3 * (double)num3 * num6;
					}
					else
					{
						dictionary.Add(result2, result3 * (double)num3 * num6);
					}
				}
			}
		}
		dataTable.Columns.Add("ts", typeof(DateTime));
		dataTable.Columns.Add("result", typeof(double));
		foreach (KeyValuePair<DateTime, double> item3 in dictionary)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["ts"] = item3.Key;
			dataRow["result"] = item3.Value;
			dataTable.Rows.Add(dataRow);
		}
		return DT_To_Json(dataTable);
	}

	public string _GetData(string sdt, string edt, string tlnm)
	{
		string result = "[]";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		Dictionary<DateTime, double> dictionary = new Dictionary<DateTime, double>();
		string text = "";
		if (_tp.Count <= 0)
		{
			return result;
		}
		string pError = "";
		foreach (KeyValuePair<string, List<string>> item in _tp)
		{
			dataTable2 = new DataTable();
			int num = ((!(item.Key == "negative")) ? 1 : (-1));
			string[] array = item.Value.ToArray();
			int num2 = 0;
			for (int i = 0; i < array.Length; i++)
			{
				num2 = int.Parse(array[i]);
				array[i] = IHICT_Common.GetVisualTag(num2);
			}
			string text2 = string.Join(",", array);
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			text = string.Format("select  sum(result) as result ,ts  from DIAE_vwdata_" + tlnm + "  where tid IN ({0})  and ts>='{1}' and ts<='{2}'  group by ts  order by ts asc ", text2, sdt, edt);
			dataTable2 = ADODBInterface.OpenDataTable(cnnstr, text, out pError);
			if (dataTable2.Rows.Count <= 0)
			{
				continue;
			}
			int num3 = 0;
			double num4 = 1.0;
			for (int j = 0; j < dataTable2.Rows.Count; j++)
			{
				if (DateTime.TryParse(dataTable2.Rows[j]["ts"].ToString(), out var result2) && double.TryParse(dataTable2.Rows[j]["result"].ToString(), out var result3))
				{
					if (result2.Month != num3)
					{
						num3 = result2.Month;
						num4 = _GetEccVal(result2);
					}
					if (dictionary.ContainsKey(result2))
					{
						dictionary[result2] += result3 * (double)num * num4;
					}
					else
					{
						dictionary.Add(result2, result3 * (double)num * num4);
					}
				}
			}
		}
		dataTable.Columns.Add("ts", typeof(DateTime));
		dataTable.Columns.Add("result", typeof(double));
		foreach (KeyValuePair<DateTime, double> item2 in dictionary)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["ts"] = item2.Key;
			dataRow["result"] = item2.Value;
			dataTable.Rows.Add(dataRow);
		}
		return DT_To_Json(dataTable);
	}

	public string _GetAllData(string sdt, string edt, string tlnm)
	{
		string result = "[]";
		string text = "";
		string text2 = "";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		Dictionary<DateTime, double> dictionary = new Dictionary<DateTime, double>();
		string text3 = "";
		string pError = "";
		if (_tp.Count <= 0)
		{
			return result;
		}
		text3 = $"select h.name as hname, e.name as ename from DIAE_udloopmap l  inner join DIAE_hierarchy h on l.hier_id = h.hier_id  inner join DIAE_energytype e on l.egy_id = e.egy_id  where DIAE_udloopmap.udloopmapid='{_lid}' and DIAE_udloopmap.kid ='{_kid}' ";
		dataTable2 = ADODBInterface.OpenDataTable(cnnstr, text3, out pError);
		if (dataTable2.Rows.Count > 0)
		{
			text = dataTable2.Rows[0]["hname"].ToString();
			text2 = dataTable2.Rows[0]["ename"].ToString();
		}
		foreach (KeyValuePair<string, List<string>> item in _tp)
		{
			dataTable2 = new DataTable();
			int num = ((!(item.Key == "negative")) ? 1 : (-1));
			string[] array = item.Value.ToArray();
			int num2 = 0;
			for (int i = 0; i < array.Length; i++)
			{
				num2 = int.Parse(array[i]);
				array[i] = IHICT_Common.GetVisualTag(num2);
			}
			string text4 = string.Join(",", array);
			if (string.IsNullOrEmpty(text4))
			{
				continue;
			}
			text3 = string.Format("select  sum(result) as result ,ts  from DIAE_vwdata_" + tlnm + "  where tid IN ({0})  and ts>='{1}' and ts<='{2}'  group by ts  order by ts asc ", text4, sdt, edt);
			dataTable2 = ADODBInterface.OpenDataTable(cnnstr, text3, out pError);
			if (dataTable2.Rows.Count <= 0)
			{
				continue;
			}
			int num3 = 0;
			double num4 = 1.0;
			for (int j = 0; j < dataTable2.Rows.Count; j++)
			{
				if (DateTime.TryParse(dataTable2.Rows[j]["ts"].ToString(), out var result2) && double.TryParse(dataTable2.Rows[j]["result"].ToString(), out var result3))
				{
					if (result2.Month != num3)
					{
						num3 = result2.Month;
						num4 = _GetEccVal(result2);
					}
					if (dictionary.ContainsKey(result2))
					{
						dictionary[result2] += result3 * (double)num * num4;
					}
					else
					{
						dictionary.Add(result2, result3 * (double)num * num4);
					}
				}
			}
		}
		dataTable.Columns.Add("ts", typeof(DateTime));
		dataTable.Columns.Add("result", typeof(double));
		foreach (KeyValuePair<DateTime, double> item2 in dictionary)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["ts"] = item2.Key;
			dataRow["result"] = item2.Value;
			dataRow["tagnm"] = text + "/" + text2;
			dataTable.Rows.Add(dataRow);
		}
		return DT_To_Json(dataTable);
	}

	public string _GetDdlLst(string[] lst)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string result = "[]";
		string text = "";
		new DataTable();
		DynamicParameters val = new DynamicParameters();
		IEnumerable<PgDropDownMapModel> enumerable = null;
		if (lst.Length != 0 && lst != null)
		{
			text = "select A.eccid as value, B.name as text from DIAE_ecchiermap_tmp A, DIAE_eccoefficient B where A.eccid = B.eccid and A.hier_id in @hiers order by text";
			val.Add("hiers", (object)lst, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				enumerable = SqlMapper.Query<PgDropDownMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			}
			if (enumerable == null)
			{
				return result;
			}
			if (enumerable.Count() == 0)
			{
				return result;
			}
			return DataHandlerCommon.ConvertToJsonString(enumerable);
		}
		return result;
	}

	private static string DT_To_Json(DataTable dt)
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
		string result = "[]";
		DataTable dataTable = new DataTable();
		string text = "";
		if (_lid == "")
		{
			return result;
		}
		int result2 = 0;
		if (!int.TryParse(_lid, out result2))
		{
			return result;
		}
		string pError = "";
		text = string.Format("select udloopmapid, '" + _lpun + "' as un ,   DIAE_hierarchy.hier_id as hier_id , DIAE_energytype.egy_id as egy_id,  DIAE_energytype.name as tagnm ,  DIAE_energytype.name as cm  from DIAE_udloopmap  inner join DIAE_hierarchy on  DIAE_udloopmap.hier_id = DIAE_hierarchy.hier_id inner join DIAE_energytype on  DIAE_udloopmap.egy_id = DIAE_energytype.egy_id where  udloopmapid={0}   ", _lid);
		dataTable = ADODBInterface.OpenDataTable(cnnstr, text, out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return result;
		}
		return DT_To_Json(dataTable);
	}

	public string _GetConfbyCln(string clmn)
	{
		string result = "";
		DataTable dataTable = new DataTable();
		string text = "";
		if (_lid == "")
		{
			return result;
		}
		int result2 = 0;
		string pError = "";
		if (!int.TryParse(_lid, out result2))
		{
			return result;
		}
		text = string.Format("select udloopmapid, '" + _lpun + "' as un ,   DIAE_hierarchy.hier_id as hier_id , DIAE_energytype.egy_id as egy_id,  DIAE_energytype.name as tagnm ,  DIAE_energytype.name as cm  from DIAE_udloopmap  inner join DIAE_hierarchy on  DIAE_udloopmap.hier_id = DIAE_hierarchy.hier_id inner join DIAE_energytype on  DIAE_udloopmap.egy_id = DIAE_energytype.egy_id where  udloopmapid={0}   ", _lid);
		dataTable = ADODBInterface.OpenDataTable(cnnstr, text, out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return result;
		}
		return dataTable.Rows[0][clmn].ToString();
	}

	public string _GetTagParent()
	{
		string result = "[]";
		DataTable dataTable = new DataTable();
		string text = "";
		string pError = "";
		text = $"select hier_id  from DIAE_udloopmap where udloopmapid = {_lid} ";
		dataTable = ADODBInterface.OpenDataTable(cnnstr, text, out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return result;
		}
		return DT_To_Json(dataTable);
	}

	public void _GetEccFac()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		string text = "select *\u3000from diae_carbonDetail  where carbonId=@Id";
		DynamicParameters val = new DynamicParameters();
		if (_eccid == "" || _eccid == null)
		{
			return;
		}
		int result = 0;
		if (!int.TryParse(_eccid, out result))
		{
			return;
		}
		val.Add("Id", (object)result, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			enumerable = SqlMapper.Query<DIAE_carbonDetailMapModel>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable.Count() == 0)
		{
			return;
		}
		foreach (DIAE_carbonDetailMapModel item in enumerable)
		{
			DateTime key = new DateTime(item.Year, item.Month, 1);
			if (double.TryParse(item.Value.ToString(), out var result2))
			{
				if (_ecc.ContainsKey(key))
				{
					_ecc[key] = result2;
				}
				else
				{
					_ecc.Add(key, result2);
				}
			}
		}
	}

	private double _GetEccVal(DateTime ts)
	{
		double num = 1.0;
		foreach (KeyValuePair<DateTime, double> item in _ecc)
		{
			if (DateTime.Compare(item.Key, ts) <= 0)
			{
				num = item.Value;
				if (num == 0.0)
				{
					num = 1.0;
				}
				continue;
			}
			break;
		}
		return num;
	}

	public double _GetEccVal(DateTime ts, short egy_id, int ecc_id)
	{
		_eccid = ecc_id.ToString();
		_egid = egy_id.ToString();
		_GetEccFac();
		return _GetEccVal(ts);
	}
}
