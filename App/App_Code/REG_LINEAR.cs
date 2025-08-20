using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Dapper;
using DiaConst;
using Lib.Domain.MapModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class REG_LINEAR : IREG_WAPI
{
	public class REG_LINEARMODEL
	{
		public int reg_id { get; set; }

		public string datetp { get; set; }

		public DateTime sdate { get; set; }

		public DateTime edate { get; set; }

		public string oneIndtag { get; set; }
	}

	public class REG_LINEARNOINDMODEL
	{
		public int reg_id { get; set; }

		public string datetp { get; set; }

		public DateTime sdate { get; set; }

		public DateTime edate { get; set; }
	}

	protected static string _CNNSTR = DaoConst.ConnString;

	protected string _STRICS = "";

	protected DateTime sdate;

	protected DateTime edate;

	protected int fid;

	protected string datetp = "D";

	protected int? y;

	protected string ykid;

	protected string ynm = "";

	protected string ytp = "";

	protected List<int> xlst = new List<int>();

	protected List<string> xnmlst = new List<string>();

	protected List<string> xasfnmlst = new List<string>();

	protected List<string> xtplst = new List<string>();

	protected List<double> xvallst = new List<double>();

	protected List<string> xkidlst = new List<string>();

	protected List<DataTable> XYdtX = new List<DataTable>();

	private string rtn_F = "0";

	private string rtn_R = "0";

	private string rtn_constant = "";

	private string rtn_LineType = "";

	private int indTotalcnt;

	[DllImport("LinearRegressionDLL.dll", CharSet = CharSet.Ansi)]
	private static extern int MultipleRegression([In][Out] double[,] data, int rows, int cols, [In][Out] double[] Answer, [In][Out] double[] SquarePoor);

	public REG_LINEAR(string data, string kid)
	{
		_STRICS = kid;
		REG_LINEARNOINDMODEL rEG_LINEARNOINDMODEL = DataHandlerCommon.ConvertToJsonObject<REG_LINEARNOINDMODEL>(data);
		REG_LINEARMODEL rEG_LINEARMODEL = DataHandlerCommon.ConvertToJsonObject<REG_LINEARMODEL>(data);
		string oneIndtag = null;
		if (rEG_LINEARMODEL != null)
		{
			fid = rEG_LINEARMODEL.reg_id;
			oneIndtag = rEG_LINEARMODEL.oneIndtag;
			datetp = rEG_LINEARMODEL.datetp;
			sdate = rEG_LINEARMODEL.sdate;
			edate = rEG_LINEARMODEL.edate;
		}
		else
		{
			fid = rEG_LINEARNOINDMODEL.reg_id;
			datetp = rEG_LINEARNOINDMODEL.datetp;
			sdate = rEG_LINEARNOINDMODEL.sdate;
			edate = rEG_LINEARNOINDMODEL.edate;
		}
		_SetXvar(oneIndtag);
		_SetYVar();
		_SetXYChartData();
	}

	public virtual string GetFormula()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected O, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		_SetFormula();
		string text = "";
		JObject val = new JObject();
		string text2 = "";
		string text3 = "";
		for (int i = 0; i < xvallst.Count; i++)
		{
			if (xvallst.Count != xnmlst.Count)
			{
				break;
			}
			if (i == 0)
			{
				text2 += rtn_constant;
			}
			text2 += $"+ {xvallst[i]:F3}*X{i + 1}";
			text3 = text3 + xnmlst[i] + ":" + xvallst[i] + " ";
		}
		for (int j = 0; j < XYdtX.Count; j++)
		{
			val = new JObject();
			((JContainer)val).Add((object)new JProperty("Xaxis", (object)xnmlst[j]));
			((JContainer)val).Add((object)new JProperty("Yaxis", (object)ynm));
			((JContainer)val).Add((object)new JProperty("Line", (object)text2));
			((JContainer)val).Add((object)new JProperty("FCorr", (object)("F:" + rtn_F + " R:" + rtn_R)));
			((JContainer)val).Add((object)new JProperty("reg_indvar", (object)text3));
			((JContainer)val).Add((object)new JProperty("reg_constant", (object)rtn_constant));
			((JContainer)val).Add((object)new JProperty("Verify_R", (object)rtn_R));
			((JContainer)val).Add((object)new JProperty("Verify_F", (object)rtn_F));
			((JContainer)val).Add((object)new JProperty("regmath_indvar", (object)string.Join(",", xvallst.ToArray())));
			if (XYdtX.Count == 1)
			{
				((JContainer)val).Add((object)new JProperty("LineType", (object)"line"));
			}
			else
			{
				((JContainer)val).Add((object)new JProperty("LineType", (object)"multi"));
			}
			text += ((j == XYdtX.Count - 1) ? ((object)val).ToString() : (((object)val).ToString() + ","));
		}
		return text;
	}

	public string GetCoer()
	{
		return xvallst.ToString();
	}

	public string GetChartData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected O, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected O, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		JArray val = new JArray();
		JArray val2 = new JArray();
		string text = "";
		JObject val3 = new JObject();
		for (int i = 0; i < XYdtX.Count; i++)
		{
			val2 = new JArray();
			for (int j = 0; j <= XYdtX[i].Rows.Count - 1; j++)
			{
				JArray val4 = new JArray();
				if (!Convert.IsDBNull(XYdtX[i].Rows[j]["INDependent"]) && !Convert.IsDBNull(XYdtX[i].Rows[j]["Dependent"]))
				{
					string text2 = XYdtX[i].Rows[j]["INDependent"].ToString().Trim();
					string text3 = XYdtX[i].Rows[j]["Dependent"].ToString().Trim();
					if (text2 != "")
					{
						val4.Add((JToken)new JValue(Convert.ToDouble(text2)));
					}
					if (text3 != "")
					{
						val4.Add((JToken)new JValue(Convert.ToDouble(text3)));
					}
					if (((JContainer)val4).Count == 2)
					{
						val2.Add((JToken)(object)val4);
					}
				}
			}
			val.Add((JToken)(object)val2);
		}
		for (int k = 0; k < ((JContainer)val).Count; k++)
		{
			val3 = new JObject();
			((JContainer)val3).Add((object)new JProperty("Xaxis", (object)xnmlst[k]));
			((JContainer)val3).Add((object)new JProperty("Yaxis", (object)ynm));
			((JContainer)val3).Add((object)new JProperty("data", (object)val[k]));
			if (indTotalcnt == 1)
			{
				((JContainer)val3).Add((object)new JProperty("LineType", (object)"line"));
			}
			else
			{
				((JContainer)val3).Add((object)new JProperty("LineType", (object)"multi"));
			}
			text += ((k == ((JContainer)val).Count - 1) ? ((JToken)val3).ToString((Formatting)0, Array.Empty<JsonConverter>()) : (((JToken)val3).ToString((Formatting)0, Array.Empty<JsonConverter>()) + ","));
		}
		return text;
	}

	public virtual string GetPerFmce(int pfid, out DataTable EnergySave)
	{
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Expected O, but got Unknown
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Expected O, but got Unknown
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Expected O, but got Unknown
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Expected O, but got Unknown
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Expected O, but got Unknown
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Expected O, but got Unknown
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Expected O, but got Unknown
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Expected O, but got Unknown
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Expected O, but got Unknown
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Expected O, but got Unknown
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Expected O, but got Unknown
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Expected O, but got Unknown
		//IL_0ca3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbd: Expected O, but got Unknown
		//IL_0cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd3: Expected O, but got Unknown
		//IL_0cd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce5: Expected O, but got Unknown
		//IL_0ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf7: Expected O, but got Unknown
		//IL_0cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d09: Expected O, but got Unknown
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d25: Expected O, but got Unknown
		//IL_0d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3a: Expected O, but got Unknown
		//IL_0d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Expected O, but got Unknown
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Expected O, but got Unknown
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Expected O, but got Unknown
		//IL_0d5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Expected O, but got Unknown
		//IL_0c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1e: Expected O, but got Unknown
		//IL_0c46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c50: Expected O, but got Unknown
		string result = "";
		EnergySave = new DataTable();
		EnergySave.Columns.Add("date", typeof(string));
		EnergySave.Columns.Add("essave", typeof(string));
		EnergySave.Columns.Add("pftarget", typeof(string));
		string text = "";
		string text2 = "";
		DIAE_pfMapModel val = DIAE_pfSQLRepository.GetObject(pfid);
		if (val == null)
		{
			return result;
		}
		if (val.sn == 0)
		{
			return result;
		}
		text = val.sdate;
		_ = val.edate;
		text2 = val.alarm_val.ToString();
		IEnumerable<DIAE_regMapModel> collectionF = DIAE_regSQLRepository.GetCollectionF(val.reg_id);
		if (collectionF == null)
		{
			return result;
		}
		if (collectionF.Count() == 0)
		{
			return result;
		}
		string constant = collectionF.FirstOrDefault().constant;
		double num = (IsNumeric(constant) ? Convert.ToDouble(constant) : 0.0);
		string digcoef = collectionF.FirstOrDefault().digcoef;
		if (digcoef != "")
		{
			xvallst = Array.ConvertAll(digcoef.Split(','), double.Parse).ToList();
		}
		if (xvallst.Count != XYdtX.Count)
		{
			return result;
		}
		long num2 = 0L;
		long num3 = 10000L;
		int num4 = 3600000;
		int num5 = 86400000;
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("Dependent", typeof(string));
		dataTable.Columns.Add("INDependent", typeof(string));
		dataTable.Columns.Add("ts", typeof(string));
		string text3 = datetp;
		if (!(text3 == "H"))
		{
			if (text3 == "D")
			{
				num2 = (edate.Ticks / num3 - sdate.Ticks / num3) / num5;
				for (int i = 0; i <= num2; i++)
				{
					DataRow dataRow = null;
					dataRow = dataTable.NewRow();
					dataRow[0] = null;
					dataRow[1] = null;
					dataRow[2] = sdate.AddDays(i).ToString("yyyy/MM/dd");
					dataTable.Rows.Add(dataRow);
				}
			}
		}
		else
		{
			num2 = (edate.AddDays(1.0).Ticks / num3 - sdate.Ticks / num3) / num4;
			for (int j = 0; j <= num2; j++)
			{
				DataRow dataRow2 = null;
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = null;
				dataRow2[1] = null;
				dataRow2[2] = sdate.AddHours(j).ToString("yyyy/MM/dd HH:mm:ss");
				dataTable.Rows.Add(dataRow2);
			}
		}
		int num6 = 0;
		double num7 = 0.0;
		double num8 = 0.0;
		foreach (DataTable item in XYdtX)
		{
			num7 = (IsNumeric(xvallst[num6].ToString()) ? xvallst[num6] : 0.0);
			if (dataTable.Rows.Count <= 0)
			{
				break;
			}
			for (int k = 0; k <= dataTable.Rows.Count - 1; k++)
			{
				DataRow[] array = (item.Columns.Contains("ts") ? item.Select(string.Concat("ts='", dataTable.Rows[k]["ts"], "'")) : null);
				foreach (DataRow dataRow3 in array)
				{
					dataTable.Rows[k]["Dependent"] = dataRow3["Dependent"];
					if (IsNumeric(dataRow3["INDependent"].ToString()) && dataRow3["Dependent"] != DBNull.Value)
					{
						num8 = 0.0;
						double num9 = 0.0;
						num8 = ((dataTable.Rows[k]["INDependent"] == DBNull.Value) ? 0.0 : Convert.ToDouble(dataTable.Rows[k]["INDependent"]));
						num9 = Convert.ToDouble((dataRow3["INDependent"] == DBNull.Value) ? ((object)0) : dataRow3["INDependent"]);
						if (num6 == 0)
						{
							dataTable.Rows[k]["INDependent"] = num + num9 * num7;
						}
						else
						{
							dataTable.Rows[k]["INDependent"] = num8 + num9 * num7;
						}
					}
				}
			}
			num6++;
		}
		DateTime dateTime = new DateTime(1970, 1, 1);
		JArray val2 = new JArray();
		JArray val3 = new JArray();
		JArray val4 = new JArray();
		TimeSpan timeSpan = new TimeSpan(Convert.ToDateTime(text).Ticks - dateTime.Ticks);
		for (int m = 0; m <= dataTable.Rows.Count - 1; m++)
		{
			TimeSpan timeSpan2 = new TimeSpan(Convert.ToDateTime(dataTable.Rows[m]["ts"]).Ticks - dateTime.Ticks);
			val4 = new JArray();
			val4.Add((JToken)new JValue(timeSpan2.TotalMilliseconds));
			if (Convert.IsDBNull(dataTable.Rows[m]["INDependent"]))
			{
				val4.Add((JToken)new JValue((object)DBNull.Value));
			}
			else if (dataTable.Rows[m]["INDependent"].ToString().Trim() == "")
			{
				val4.Add((JToken)new JValue((object)DBNull.Value));
			}
			else
			{
				val4.Add((JToken)new JValue(Convert.ToDouble(dataTable.Rows[m]["INDependent"])));
			}
			val2.Add((JToken)(object)val4);
			val4 = new JArray();
			val4.Add((JToken)new JValue(timeSpan2.TotalMilliseconds));
			if (Convert.IsDBNull(dataTable.Rows[m]["Dependent"]))
			{
				val4.Add((JToken)new JValue((object)DBNull.Value));
			}
			else if (dataTable.Rows[m]["Dependent"].ToString().Trim() == "")
			{
				val4.Add((JToken)new JValue((object)DBNull.Value));
			}
			else
			{
				val4.Add((JToken)new JValue(Convert.ToDouble(dataTable.Rows[m]["Dependent"])));
			}
			val3.Add((JToken)(object)val4);
			if (timeSpan2 >= timeSpan)
			{
				DataRow dataRow4 = null;
				double num10 = 0.0;
				string text4 = text2;
				string value = "--";
				double num11 = 0.0;
				double num12 = 0.0;
				if (dataTable.Rows[m]["INDependent"] != DBNull.Value && dataTable.Rows[m]["INDependent"].ToString().Trim() != "")
				{
					num11 = Convert.ToDouble(dataTable.Rows[m]["INDependent"]);
				}
				if (dataTable.Rows[m]["Dependent"] != DBNull.Value && dataTable.Rows[m]["Dependent"].ToString().Trim() != "")
				{
					num12 = Convert.ToDouble(dataTable.Rows[m]["Dependent"]);
				}
				double num13 = Math.Round(num11 - num12, 2);
				double num14 = num11;
				if (num14 != 0.0 && text4 != "")
				{
					num10 = Math.Round(num13 / num14, 4) * 100.0;
					value = ((!(num10 < Convert.ToDouble(text4))) ? ("<font color='blue'>>=" + text4 + "%</font>") : ("<font color='red'><" + text4 + "%</font>"));
				}
				dataRow4 = EnergySave.NewRow();
				dataRow4[0] = dataTable.Rows[m]["ts"].ToString();
				dataRow4[1] = num13 + " (" + num10 + "%)";
				dataRow4[2] = value;
				EnergySave.Rows.Add(dataRow4);
			}
		}
		string pError = "";
		string pSql = ("select * from DIAE_reg_f where DIAE_reg_f.reg_id=" + fid) ?? "";
		DataTable dataTable2 = ADODBInterface.OpenDataTable(_CNNSTR, pSql, out pError);
		JArray val5 = new JArray();
		JArray val6 = new JArray();
		double value2 = 0.0;
		if (dataTable2.Rows.Count > 0)
		{
			DataTable dataTable3 = new DataTable();
			pSql = $" select * from DIAE_reg_ind A, DIAE_pf_ex B  where A.sn=b.reg_ind_id and pfid='{pfid}' ";
			dataTable3 = ADODBInterface.OpenDataTable(_CNNSTR, pSql, out pError);
			Dictionary<DateTime, double?> dictionary = new Dictionary<DateTime, double?>();
			double num15 = 0.0;
			DateTime dateTime2 = default(DateTime);
			double num16 = 0.0;
			if (dataTable3.Rows.Count > 0)
			{
				if (IsNumeric(dataTable2.Rows[0]["constant"].ToString()))
				{
					value2 = Convert.ToDouble(dataTable2.Rows[0]["constant"]);
				}
				for (int n = 0; n < dataTable3.Rows.Count; n++)
				{
					dateTime2 = default(DateTime);
					num15 = 0.0;
					num16 = 0.0;
					if (!DateTime.TryParse(dataTable3.Rows[n]["date"].ToString(), out dateTime2))
					{
						continue;
					}
					if (!dictionary.ContainsKey(dateTime2))
					{
						dictionary.Add(dateTime2, null);
					}
					if (!double.TryParse(dataTable3.Rows[n]["data"].ToString(), out num15))
					{
						continue;
					}
					if (!double.TryParse(dataTable3.Rows[n]["coef"].ToString(), out num16))
					{
						num16 = 0.0;
					}
					if (dictionary.ContainsKey(dateTime2))
					{
						if (!dictionary[dateTime2].HasValue)
						{
							dictionary[dateTime2] = value2;
						}
						dictionary[dateTime2] += num15 * num16;
					}
				}
				foreach (KeyValuePair<DateTime, double?> item2 in dictionary)
				{
					val6 = new JArray();
					val6.Add((JToken)new JValue(new TimeSpan(item2.Key.Ticks - dateTime.Ticks).TotalMilliseconds));
					val6.Add(JToken.op_Implicit(item2.Value));
					val5.Add((JToken)(object)val6);
				}
			}
		}
		TimeSpan timeSpan3 = new TimeSpan(DateTime.Parse(text).Ticks - dateTime.Ticks);
		JObject val7 = new JObject();
		((JContainer)val7).Add((object)new JProperty("Xaxis", (object)""));
		((JContainer)val7).Add((object)new JProperty("Yaxis", (object)ynm));
		((JContainer)val7).Add((object)new JProperty("Rawdata", (object)val3));
		((JContainer)val7).Add((object)new JProperty("Regdata", (object)val2));
		((JContainer)val7).Add((object)new JProperty("pf_exdata", (object)val5));
		((JContainer)val7).Add((object)new JProperty("VerfiLine", (object)timeSpan3.TotalMilliseconds));
		((JContainer)val7).Add((object)new JProperty("LineType", (object)"multi"));
		((JContainer)val7).Add((object)new JProperty("EnergySave", (object)((EnergySave.Rows.Count > 0) ? JsonConvert.SerializeObject((object)EnergySave, (Formatting)1) : "[]")));
		return ((JToken)val7).ToString((Formatting)0, Array.Empty<JsonConverter>());
	}

	private void _SetXvar(string oneIndtag)
	{
		string pError = "";
		string text = "";
		DataTable dataTable = new DataTable();
		int result = 0;
		DataTable dataTable2 = new DataTable();
		text = $"select * from DIAE_reg_ind where reg_id={fid}";
		dataTable = ADODBInterface.OpenDataTable(_CNNSTR, text, out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		indTotalcnt = dataTable.Rows.Count;
		string text2 = $"tagid in ({oneIndtag})";
		if (oneIndtag == null)
		{
			text2 = "";
		}
		else
		{
			List<int> list = oneIndtag.Split(',').ToList().ConvertAll<int>(DataHandlerCommon.TransStringToInt);
			text2 = ((list == null) ? "" : string.Format("tagid in ({0})", string.Join(",", list.ToArray())));
		}
		if (dataTable.Select(text2).Length == 0)
		{
			return;
		}
		dataTable2 = dataTable.Select(text2).CopyToDataTable();
		for (int i = 0; i < dataTable2.Rows.Count; i++)
		{
			if (int.TryParse(dataTable2.Rows[i]["tagid"].ToString(), out result))
			{
				xlst.Add(result);
				xasfnmlst.Add(dataTable2.Rows[i]["xname"].ToString());
				xtplst.Add(dataTable2.Rows[i]["tagtp"].ToString());
				xkidlst.Add(_STRICS);
			}
		}
	}

	private void _SetYVar()
	{
		DIAE_regMapModel val = DIAE_regSQLRepository.GetObject(Convert.ToInt32(fid));
		if (val != null && val.sn != 0)
		{
			y = val.tagid;
			ytp = val.tagtp;
			ykid = _STRICS;
		}
	}

	protected virtual void _SetXYChartData()
	{
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		long num = 0L;
		long num2 = 10000L;
		int num3 = 3600000;
		int num4 = 86400000;
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("Dependent", typeof(string));
		dataTable.Columns.Add("INDependent", typeof(string));
		dataTable.Columns.Add("ts", typeof(string));
		string text = datetp;
		if (!(text == "H"))
		{
			if (text == "D")
			{
				num = (edate.Ticks / num2 - sdate.Ticks / num2) / num4;
				for (int i = 0; i <= num; i++)
				{
					DataRow dataRow = null;
					dataRow = dataTable.NewRow();
					dataRow[0] = null;
					dataRow[1] = null;
					dataRow[2] = sdate.AddDays(i).ToString("yyyy/MM/dd");
					dataTable.Rows.Add(dataRow);
				}
			}
		}
		else
		{
			num = (edate.AddDays(1.0).Ticks / num2 - sdate.Ticks / num2) / num3;
			for (int j = 0; j <= num; j++)
			{
				DataRow dataRow2 = null;
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = null;
				dataRow2[1] = null;
				dataRow2[2] = sdate.AddHours(j).ToString("yyyy/MM/dd HH:mm:ss");
				dataTable.Rows.Add(dataRow2);
			}
		}
		string sdt = sdate.ToString("yyyy/MM/dd");
		string edt = edate.ToString("yyyy/MM/dd") + " 23:59:59";
		string tlnm = ((datetp == "H") ? "D" : "M");
		string text2 = ((datetp == "H") ? "yyyy/MM/dd HH:mm:ss" : "yyyy/MM/dd");
		List<DataTable> list = new List<DataTable>();
		DataRow dataRow3 = null;
		DataTable dataTable2 = new DataTable();
		DateTime result = default(DateTime);
		IHICT_History iHICT_History = new HICT_Tag(Convert.ToInt32(y), ykid);
		if (ytp == "LOOP")
		{
			iHICT_History = new HICT_Loop(y.ToString(), ykid, "");
		}
		ynm = iHICT_History._GetConfbyCln("cm");
		string text3 = iHICT_History._GetData(sdt, edt, tlnm);
		dataTable2 = new DataTable();
		dataRow3 = null;
		dataTable2.Columns.Add("Dependent", typeof(string));
		dataTable2.Columns.Add("ts", typeof(string));
		foreach (JObject item in ((JToken)JArray.Parse(text3)).Children<JObject>())
		{
			dataRow3 = dataTable2.NewRow();
			dataRow3[0] = ((object)item["result"]).ToString();
			if (DateTime.TryParse(((object)item["ts"]).ToString(), out result))
			{
				dataRow3[1] = result.ToString(text2);
				dataTable2.Rows.Add(dataRow3);
			}
		}
		if (dataTable2.Rows.Count > 0)
		{
			MergeSqlTable(dataTable2, dataTable);
			DataView defaultView = dataTable2.DefaultView;
			defaultView.Sort = "ts asc";
			dataTable2 = defaultView.ToTable();
		}
		DataTable dataTable3 = new DataTable();
		for (int k = 0; k < xlst.Count; k++)
		{
			IHICT_History iHICT_History2 = new HICT_Tag(xlst[k], xkidlst[k]);
			if (xtplst[k] == "LOOP")
			{
				iHICT_History2 = new HICT_Loop(xlst[k].ToString(), xkidlst[k], "");
			}
			xnmlst.Add(iHICT_History2._GetConfbyCln("cm"));
			string text4 = iHICT_History2._GetData(sdt, edt, tlnm);
			dataTable3 = new DataTable();
			dataRow3 = null;
			dataTable3.Columns.Add("INDependent", typeof(string));
			dataTable3.Columns.Add("ts", typeof(string));
			foreach (JObject item2 in ((JToken)JArray.Parse(text4)).Children<JObject>())
			{
				dataRow3 = dataTable3.NewRow();
				dataRow3[0] = ((object)item2["result"]).ToString();
				if (DateTime.TryParse(((object)item2["ts"]).ToString(), out result))
				{
					dataRow3[1] = result.ToString(text2);
					dataTable3.Rows.Add(dataRow3);
				}
			}
			if (dataTable3.Rows.Count > 0)
			{
				MergeSqlTable(dataTable3, dataTable);
				DataView defaultView2 = dataTable3.DefaultView;
				defaultView2.Sort = "ts asc";
				dataTable3 = defaultView2.ToTable();
			}
			list.Add(dataTable3.Copy());
		}
		foreach (DataTable item3 in list)
		{
			if (dataTable.Rows.Count <= 0)
			{
				break;
			}
			for (int l = 0; l <= dataTable.Rows.Count - 1; l++)
			{
				string filterExpression = string.Concat("ts='", dataTable.Rows[l]["ts"], "'");
				DataRow[] array = (dataTable2.Columns.Contains("ts") ? dataTable2.Select(filterExpression) : null);
				DataRow[] array2 = (item3.Columns.Contains("ts") ? item3.Select(filterExpression) : null);
				if (array != null && array2 != null)
				{
					DataRow[] array3 = array;
					foreach (DataRow dataRow4 in array3)
					{
						dataTable.Rows[l]["Dependent"] = dataRow4["Dependent"];
					}
					array3 = array2;
					foreach (DataRow dataRow5 in array3)
					{
						dataTable.Rows[l]["INDependent"] = dataRow5["INDependent"];
					}
				}
			}
			XYdtX.Add(dataTable.Copy());
		}
	}

	private void _SetFormula()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Expected O, but got Unknown
		new JObject();
		double[,] array = new double[XYdtX[0].Rows.Count, XYdtX.Count + 1];
		new JArray();
		new JArray();
		for (int i = 0; i < XYdtX.Count; i++)
		{
			for (int j = 0; j <= XYdtX[i].Rows.Count - 1; j++)
			{
				string text = XYdtX[i].Rows[j]["INDependent"].ToString().Trim();
				string text2 = XYdtX[i].Rows[j]["Dependent"].ToString().Trim();
				if (Convert.IsDBNull(XYdtX[i].Rows[j]["INDependent"]))
				{
					array[j, i] = 0.0;
				}
				else if (text == "")
				{
					array[j, i] = 0.0;
				}
				else
				{
					array[j, i] = Convert.ToDouble(text);
				}
				if (Convert.IsDBNull(XYdtX[i].Rows[j]["Dependent"]))
				{
					array[j, XYdtX.Count] = 0.0;
				}
				else if (text2 == "")
				{
					array[j, XYdtX.Count] = 0.0;
				}
				else
				{
					array[j, XYdtX.Count] = Convert.ToDouble(text2);
				}
			}
		}
		double[] array2 = new double[XYdtX.Count + 1];
		double[] array3 = new double[4];
		try
		{
			int count = XYdtX[0].Rows.Count;
			int count2 = XYdtX.Count;
			if (MultipleRegression(array, count, count2 + 1, array2, array3) == 0)
			{
				rtn_constant += ((array2[0] < 0.0) ? (Math.Round(Math.Abs(array2[0]), 3) * -1.0) : Math.Round(array2[0], 3));
				for (int k = 1; k < XYdtX.Count + 1; k++)
				{
					xvallst.Add(Math.Round(array2[k], 3));
				}
				rtn_F = Math.Round(array3[2] / array3[3], 2).ToString();
				rtn_R = Math.Round(Math.Sqrt(array3[0] / (array3[0] + array3[1])), 2).ToString();
			}
			else
			{
				rtn_constant += ((array2[0] < 0.0) ? (Math.Round(Math.Abs(array2[0]), 3) * -1.0) : Math.Round(array2[0], 3));
				for (int l = 1; l < count2 + 1; l++)
				{
					xvallst.Add(Math.Round(array2[l], 3));
				}
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		string text3 = "";
		for (int m = 0; m < xlst.Count; m++)
		{
			DynamicParameters val = new DynamicParameters();
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			text3 = "update DIAE_reg_ind set coef =@coef where reg_id=@reg_id and tagid =@tagid ";
			val.Add("reg_id", (object)fid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("tagid", (object)xlst[m].ToString(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("coef", (object)Math.Round(array2[m + 1], 3).ToString(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			SqlMapper.Execute((IDbConnection)sqlConnection, text3, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
	}

	protected DataTable MergeSqlTable(DataTable Sqldt, DataTable Inidt)
	{
		RemoveDuplicateRows(Sqldt, "ts");
		Inidt.PrimaryKey = new DataColumn[1] { Inidt.Columns["ts"] };
		if (Sqldt.Rows.Count != 0)
		{
			try
			{
				Sqldt.Merge(Inidt, preserveChanges: true);
			}
			catch (Exception)
			{
				Sqldt = Inidt;
			}
		}
		else
		{
			Sqldt = Inidt;
		}
		DataView defaultView = Sqldt.DefaultView;
		defaultView.Sort = "ts asc";
		Sqldt = defaultView.ToTable();
		return Sqldt;
	}

	protected DataTable RemoveDuplicateRows(DataTable dTable, string colName)
	{
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		foreach (DataRow row2 in dTable.Rows)
		{
			if (hashtable.Contains(row2[colName]))
			{
				arrayList.Add(row2);
			}
			else
			{
				hashtable.Add(row2[colName], string.Empty);
			}
		}
		foreach (DataRow item in arrayList)
		{
			dTable.Rows.Remove(item);
		}
		return dTable;
	}

	protected bool IsNumeric(string strNumber)
	{
		if (strNumber == "")
		{
			return false;
		}
		return !new Regex("[^0-9.-]").IsMatch(strNumber);
	}
}
