using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using DiaConst;
using DIAEnergieAlgorithm;
using Lib.Domain.MapModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class REG_COP : REG_LINEAR
{
	private DataTable QevapDt = new DataTable();

	private Dictionary<string, int> TimeDic = new Dictionary<string, int>();

	private List<double> Pchiller = new List<double>();

	private List<double> Qevap = new List<double>();

	private List<double> TchwST = new List<double>();

	private List<double> TcwRT = new List<double>();

	public REG_COP(string data, string kid)
		: base(data, kid)
	{
	}

	public override string GetFormula()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected O, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected O, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected O, but got Unknown
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected O, but got Unknown
		_SetFormula();
		string text = "";
		JObject val = new JObject();
		string text2 = "";
		string text3 = "";
		for (int i = 0; i < xvallst.Count; i++)
		{
			if (xvallst.Count != xnmlst.Count && xvallst.Count != 51)
			{
				break;
			}
			if (i == 0)
			{
				text2 += "-1 + (TcwRT/TchwST)";
				text2 += $"+ (-{xvallst[i]}+{xvallst[i + 1]}(TcwRT)-{xvallst[i + 2]}(TcwRT/TchwST))/Qevap";
			}
			text3 = text3 + xnmlst[i] + ":" + xvallst[i] + " ";
		}
		for (int j = 0; j < XYdtX.Count; j++)
		{
			val = new JObject();
			((JContainer)val).Add((object)new JProperty("Xaxis", (object)xnmlst[j]));
			((JContainer)val).Add((object)new JProperty("Yaxis", (object)ynm));
			((JContainer)val).Add((object)new JProperty("Line", (object)text2));
			((JContainer)val).Add((object)new JProperty("FCorr", (object)""));
			((JContainer)val).Add((object)new JProperty("reg_indvar", (object)text3));
			((JContainer)val).Add((object)new JProperty("reg_constant", (object)"-1+ (TcwRT/TchwST)"));
			((JContainer)val).Add((object)new JProperty("Verify_R", (object)""));
			((JContainer)val).Add((object)new JProperty("Verify_F", (object)""));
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

	public override string GetPerFmce(int pfid, out DataTable EnergySave)
	{
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Expected O, but got Unknown
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Expected O, but got Unknown
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Expected O, but got Unknown
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Expected O, but got Unknown
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected O, but got Unknown
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Expected O, but got Unknown
		//IL_0b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Expected O, but got Unknown
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b82: Expected O, but got Unknown
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Expected O, but got Unknown
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Expected O, but got Unknown
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Expected O, but got Unknown
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Expected O, but got Unknown
		//IL_0ee4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efe: Expected O, but got Unknown
		//IL_0efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f14: Expected O, but got Unknown
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Expected O, but got Unknown
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f38: Expected O, but got Unknown
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4a: Expected O, but got Unknown
		//IL_0f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f66: Expected O, but got Unknown
		//IL_0f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7b: Expected O, but got Unknown
		//IL_0f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0898: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Expected O, but got Unknown
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Expected O, but got Unknown
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Expected O, but got Unknown
		//IL_0f9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa9: Expected O, but got Unknown
		//IL_0dee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df5: Expected O, but got Unknown
		//IL_0e1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e27: Expected O, but got Unknown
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
		string digcoef = collectionF.FirstOrDefault().digcoef;
		if (digcoef != "")
		{
			xvallst = Array.ConvertAll(digcoef.Split(','), double.Parse).ToList();
		}
		if (xvallst.Count != XYdtX.Count)
		{
			return result;
		}
		long num = 0L;
		long num2 = 10000L;
		int num3 = 3600000;
		int num4 = 86400000;
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("Dependent", typeof(string));
		dataTable.Columns.Add("INDependent", typeof(string));
		dataTable.Columns.Add("ts", typeof(string));
		string text3 = datetp;
		if (!(text3 == "H"))
		{
			if (text3 == "D")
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
		double result2 = 0.0;
		double result3 = 0.0;
		string text4 = "";
		string text5 = "";
		string text6 = "";
		for (int k = 0; k < XYdtX.Count; k++)
		{
			text5 = "";
			text6 = "";
			for (int l = 0; l <= XYdtX[k].Rows.Count - 1; l++)
			{
				text5 = XYdtX[k].Rows[l]["INDependent"].ToString().Trim();
				text6 = XYdtX[k].Rows[l]["Dependent"].ToString().Trim();
				text4 = XYdtX[k].Rows[l]["ts"].ToString().Trim();
				if (k == 0)
				{
					if (double.TryParse(text6, out result3))
					{
						Pchiller.Add(result3);
					}
					else
					{
						Pchiller.Add(0.0);
					}
					TimeDic.Add(text4, l);
				}
				if (xasfnmlst[k] == "Qevap")
				{
					if (double.TryParse(text5, out result2))
					{
						Qevap.Add(result2);
					}
					else
					{
						Qevap.Add(0.0);
					}
				}
				if (xasfnmlst[k] == "TchwST")
				{
					if (double.TryParse(text5, out result2))
					{
						TchwST.Add(result2);
					}
					else
					{
						TchwST.Add(0.0);
					}
				}
				if (xasfnmlst[k] == "TcwRT")
				{
					if (double.TryParse(text5, out result2))
					{
						TcwRT.Add(result2);
					}
					else
					{
						TcwRT.Add(0.0);
					}
				}
			}
		}
		double num5 = 0.0;
		int value = 0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		if (dataTable.Rows.Count <= 0)
		{
			return result;
		}
		for (int m = 0; m <= dataTable.Rows.Count - 1; m++)
		{
			TimeDic.TryGetValue(dataTable.Rows[m]["ts"].ToString(), out value);
			if (IsNumeric(Qevap[value].ToString()))
			{
				num6 = Qevap[value];
			}
			if (IsNumeric(Pchiller[value].ToString()))
			{
				num7 = Pchiller[value];
			}
			if (IsNumeric(TchwST[value].ToString()))
			{
				num8 = TchwST[value];
			}
			if (IsNumeric(TcwRT[value].ToString()))
			{
				num9 = TcwRT[value];
			}
			if (num8 != 0.0)
			{
				num5 = Math.Round(num9 / num8, 3);
			}
			if (num6 != 0.0)
			{
				dataTable.Rows[m]["Dependent"] = Math.Round(num7 / num6, 3);
				dataTable.Rows[m]["INDependent"] = Math.Round(1.0 / (-1.0 + num5 + (0.0 - xvallst[0] + xvallst[1] * num9 - xvallst[2] * num5) / num6), 3);
			}
		}
		DateTime dateTime = new DateTime(1970, 1, 1);
		JArray val2 = new JArray();
		JArray val3 = new JArray();
		JArray val4 = new JArray();
		TimeSpan timeSpan = new TimeSpan(Convert.ToDateTime(text).Ticks - dateTime.Ticks);
		for (int n = 0; n <= dataTable.Rows.Count - 1; n++)
		{
			TimeSpan timeSpan2 = new TimeSpan(Convert.ToDateTime(dataTable.Rows[n]["ts"]).Ticks - dateTime.Ticks);
			val4 = new JArray();
			val4.Add((JToken)new JValue(timeSpan2.TotalMilliseconds));
			if (Convert.IsDBNull(dataTable.Rows[n]["INDependent"]))
			{
				val4.Add((JToken)new JValue((object)DBNull.Value));
			}
			else if (dataTable.Rows[n]["INDependent"].ToString().Trim() == "")
			{
				val4.Add((JToken)new JValue((object)DBNull.Value));
			}
			else
			{
				val4.Add((JToken)new JValue(Convert.ToDouble(dataTable.Rows[n]["INDependent"])));
			}
			val2.Add((JToken)(object)val4);
			val4 = new JArray();
			val4.Add((JToken)new JValue(timeSpan2.TotalMilliseconds));
			if (Convert.IsDBNull(dataTable.Rows[n]["Dependent"]))
			{
				val4.Add((JToken)new JValue((object)DBNull.Value));
			}
			else if (dataTable.Rows[n]["Dependent"].ToString().Trim() == "")
			{
				val4.Add((JToken)new JValue((object)DBNull.Value));
			}
			else
			{
				val4.Add((JToken)new JValue(Convert.ToDouble(dataTable.Rows[n]["Dependent"])));
			}
			val3.Add((JToken)(object)val4);
			if (timeSpan2 >= timeSpan)
			{
				DataRow dataRow3 = null;
				double num10 = 0.0;
				string text7 = text2;
				string value2 = "--";
				double num11 = 0.0;
				double num12 = 0.0;
				if (dataTable.Rows[n]["INDependent"] != DBNull.Value && dataTable.Rows[n]["INDependent"].ToString().Trim() != "")
				{
					num11 = Convert.ToDouble(dataTable.Rows[n]["INDependent"]);
				}
				if (dataTable.Rows[n]["Dependent"] != DBNull.Value && dataTable.Rows[n]["Dependent"].ToString().Trim() != "")
				{
					num12 = Convert.ToDouble(dataTable.Rows[n]["Dependent"]);
				}
				double num13 = Math.Round(num11 - num12, 2);
				double num14 = num11;
				if (num14 != 0.0 && text7 != "")
				{
					num10 = Math.Round(num13 / num14, 4) * 100.0;
					value2 = ((!(num10 < Convert.ToDouble(text7))) ? ("<font color='blue'>>=" + text7 + "%</font>") : ("<font color='red'><" + text7 + "%</font>"));
				}
				dataRow3 = EnergySave.NewRow();
				dataRow3[0] = dataTable.Rows[n]["ts"].ToString();
				dataRow3[1] = num13 + " (" + num10 + "%)";
				dataRow3[2] = value2;
				EnergySave.Rows.Add(dataRow3);
			}
		}
		string pError = "";
		string pSql = ("select * from DIAE_reg_f where DIAE_reg_f.reg_id=" + fid) ?? "";
		DataTable dataTable2 = ADODBInterface.OpenDataTable(REG_LINEAR._CNNSTR, pSql, out pError);
		JArray val5 = new JArray();
		JArray val6 = new JArray();
		double num15 = 0.0;
		double num16 = 0.0;
		double num17 = 0.0;
		if (dataTable2.Rows.Count > 0)
		{
			DataTable dataTable3 = new DataTable();
			pSql = $" select * from DIAE_reg_ind A, DIAE_pf_ex B  where A.sn=b.reg_ind_id and pfid='{pfid}' ";
			dataTable3 = ADODBInterface.OpenDataTable(REG_LINEAR._CNNSTR, pSql, out pError);
			Dictionary<DateTime, string> dictionary = new Dictionary<DateTime, string>();
			new List<string>();
			double result4 = 0.0;
			DateTime dateTime2 = default(DateTime);
			double num18 = 0.0;
			double num19 = 0.0;
			if (dataTable3.Rows.Count > 0)
			{
				for (int num20 = 0; num20 < dataTable3.Rows.Count; num20++)
				{
					dateTime2 = default(DateTime);
					result4 = 0.0;
					if (DateTime.TryParse(dataTable3.Rows[num20]["date"].ToString(), out dateTime2) && !dictionary.ContainsKey(dateTime2))
					{
						dictionary.Add(dateTime2, dataTable3.Rows[num20]["date"].ToString());
					}
				}
				foreach (KeyValuePair<DateTime, string> item in dictionary)
				{
					DataRow[] obj = (dataTable3.Columns.Contains("date") ? dataTable3.Select("date='" + item.Value + "'") : null);
					num19 = 0.0;
					num18 = 0.0;
					num15 = 0.0;
					num16 = 0.0;
					num17 = 0.0;
					DataRow[] array = obj;
					foreach (DataRow dataRow4 in array)
					{
						switch (dataRow4["xname"].ToString())
						{
						case "TchwST":
							if (double.TryParse(dataRow4["data"].ToString(), out result4))
							{
								num17 = result4;
							}
							break;
						case "TcwRT":
							if (double.TryParse(dataRow4["data"].ToString(), out result4))
							{
								num16 = result4;
							}
							break;
						case "Qevap":
							if (double.TryParse(dataRow4["data"].ToString(), out result4))
							{
								num15 = result4;
							}
							break;
						}
					}
					val6 = new JArray();
					val6.Add((JToken)new JValue(new TimeSpan(item.Key.Ticks - dateTime.Ticks).TotalMilliseconds));
					if (num15 != 0.0 && num17 != 0.0)
					{
						num18 = Math.Round(num16 / num17, 3);
						num19 = Math.Round(-1.0 + num18 + (0.0 - xvallst[0] + xvallst[1] * num16 - xvallst[2] * num18) / num15, 3);
					}
					val6.Add(JToken.op_Implicit(num19));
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

	protected override void _SetXYChartData()
	{
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		_SetQevapData();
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
		if (QevapDt.Rows.Count > 0)
		{
			MergeSqlTable(QevapDt, dataTable);
			DataView defaultView2 = QevapDt.DefaultView;
			defaultView2.Sort = "ts asc";
			QevapDt = defaultView2.ToTable();
		}
		double result2 = 0.0;
		double result3 = 0.0;
		for (int k = 0; k <= dataTable2.Rows.Count - 1; k++)
		{
			string filterExpression = string.Concat("ts='", dataTable2.Rows[k]["ts"], "'");
			DataRow[] array = (QevapDt.Columns.Contains("ts") ? QevapDt.Select(filterExpression) : null);
			if (array == null)
			{
				continue;
			}
			DataRow[] array2 = array;
			foreach (DataRow dataRow4 in array2)
			{
				if (double.TryParse(dataTable2.Rows[k]["Dependent"].ToString(), out result2) && double.TryParse(dataRow4["Qevap"].ToString(), out result3))
				{
					dataTable2.Rows[k]["Dependent"] = Math.Round(result3 / result2, 3).ToString();
				}
			}
		}
		DataTable dataTable3 = new DataTable();
		string text4 = "";
		double result4 = 0.0;
		for (int m = 0; m < xlst.Count; m++)
		{
			IHICT_History iHICT_History2 = new HICT_Tag(xlst[m], xkidlst[m]);
			if (xtplst[m] == "LOOP")
			{
				iHICT_History2 = new HICT_Loop(xlst[m].ToString(), xkidlst[m], "");
			}
			xnmlst.Add(iHICT_History2._GetConfbyCln("cm"));
			text4 = iHICT_History2._GetConfbyCln("un");
			string text5 = iHICT_History2._GetData(sdt, edt, tlnm);
			dataTable3 = new DataTable();
			dataRow3 = null;
			dataTable3.Columns.Add("INDependent", typeof(string));
			dataTable3.Columns.Add("ts", typeof(string));
			foreach (JObject item2 in ((JToken)JArray.Parse(text5)).Children<JObject>())
			{
				dataRow3 = dataTable3.NewRow();
				dataRow3[0] = ((object)item2["result"]).ToString();
				if (double.TryParse(dataRow3[0].ToString(), out result4) && text4 == "C")
				{
					dataRow3[0] = (result4 + 273.15).ToString();
				}
				if (double.TryParse(dataRow3[0].ToString(), out result4) && text4 == "F")
				{
					dataRow3[0] = ((result4 + 459.67) * 0.55).ToString();
				}
				if (DateTime.TryParse(((object)item2["ts"]).ToString(), out result))
				{
					dataRow3[1] = result.ToString(text2);
					dataTable3.Rows.Add(dataRow3);
				}
			}
			if (dataTable3.Rows.Count > 0)
			{
				MergeSqlTable(dataTable3, dataTable);
				DataView defaultView3 = dataTable3.DefaultView;
				defaultView3.Sort = "ts asc";
				dataTable3 = defaultView3.ToTable();
			}
			list.Add(dataTable3.Copy());
		}
		foreach (DataTable item3 in list)
		{
			if (dataTable.Rows.Count <= 0)
			{
				break;
			}
			for (int n = 0; n <= dataTable.Rows.Count - 1; n++)
			{
				string filterExpression2 = string.Concat("ts='", dataTable.Rows[n]["ts"], "'");
				DataRow[] array3 = (dataTable2.Columns.Contains("ts") ? dataTable2.Select(filterExpression2) : null);
				DataRow[] array4 = (item3.Columns.Contains("ts") ? item3.Select(filterExpression2) : null);
				if (array3 != null && array4 != null)
				{
					DataRow[] array2 = array3;
					foreach (DataRow dataRow5 in array2)
					{
						dataTable.Rows[n]["Dependent"] = dataRow5["Dependent"];
					}
					array2 = array4;
					foreach (DataRow dataRow6 in array2)
					{
						dataTable.Rows[n]["INDependent"] = dataRow6["INDependent"];
					}
				}
			}
			XYdtX.Add(dataTable.Copy());
		}
	}

	private void _SetFormula()
	{
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected O, but got Unknown
		double result = 0.0;
		double result2 = 0.0;
		string text = "";
		string text2 = "";
		string text3 = "";
		for (int i = 0; i < XYdtX.Count; i++)
		{
			text2 = "";
			text3 = "";
			for (int j = 0; j <= XYdtX[i].Rows.Count - 1; j++)
			{
				text2 = XYdtX[i].Rows[j]["INDependent"].ToString().Trim();
				text3 = XYdtX[i].Rows[j]["Dependent"].ToString().Trim();
				text = XYdtX[i].Rows[j]["ts"].ToString().Trim();
				if (i == 0)
				{
					if (double.TryParse(text3, out result2))
					{
						Pchiller.Add(result2);
					}
					else
					{
						Pchiller.Add(0.0);
					}
					TimeDic.Add(text, j);
				}
				if (xasfnmlst[i] == "Qevap")
				{
					if (double.TryParse(text2, out result))
					{
						Qevap.Add(result);
					}
					else
					{
						Qevap.Add(0.0);
					}
				}
				if (xasfnmlst[i] == "TchwST")
				{
					if (double.TryParse(text2, out result))
					{
						TchwST.Add(result);
					}
					else
					{
						TchwST.Add(0.0);
					}
				}
				if (xasfnmlst[i] == "TcwRT")
				{
					if (double.TryParse(text2, out result))
					{
						TcwRT.Add(result);
					}
					else
					{
						TcwRT.Add(0.0);
					}
				}
			}
		}
		try
		{
			Class_Reg val = new Class_Reg();
			double[] array = new double[3];
			int count = Pchiller.Count;
			if (count == Qevap.Count && count == TchwST.Count && count == TcwRT.Count)
			{
				array = val.DIA_COP(Pchiller.ToArray(), Qevap.ToArray(), TchwST.ToArray(), TcwRT.ToArray());
			}
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = Math.Round(array[k], 3);
			}
			xvallst = array.ToList();
		}
		catch (Exception ex)
		{
			throw ex;
		}
		string text4 = "";
		for (int l = 0; l < xlst.Count; l++)
		{
			DynamicParameters val2 = new DynamicParameters();
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			val2.Add("coef", (object)Math.Round(xvallst[l], 3).ToString(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2.Add("tagid", (object)xlst[l].ToString(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val2.Add("reg_id", (object)fid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			text4 = "update DIAE_reg_ind set coef =@coef where reg_id=@reg_id and tagid=@tagid ";
			SqlMapper.Execute((IDbConnection)sqlConnection, text4, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
	}

	private void _SetQevapData()
	{
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		QevapDt = new DataTable();
		DataTable dataTable = new DataTable();
		DataRow dataRow = null;
		DateTime result = default(DateTime);
		string sdt = sdate.ToString("yyyy/MM/dd");
		string edt = edate.ToString("yyyy/MM/dd") + " 23:59:59";
		string tlnm = ((datetp == "H") ? "D" : "M");
		string text2 = ((datetp == "H") ? "yyyy/MM/dd HH:mm:ss" : "yyyy/MM/dd");
		string pError = "";
		text = $"select * from DIAE_reg_ind where reg_id={fid}";
		dataTable = ADODBInterface.OpenDataTable(REG_LINEAR._CNNSTR, text, out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		string filterExpression = string.Format("xname in ('{0}')", "Qevap");
		if (dataTable.Select(filterExpression).Length == 0)
		{
			return;
		}
		dataTable = dataTable.Select(filterExpression).CopyToDataTable();
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			IHICT_History iHICT_History = new HICT_Tag(int.Parse(dataTable.Rows[0]["tagid"].ToString()), _STRICS);
			if (dataTable.Rows[0]["tagtp"].ToString() == "LOOP")
			{
				iHICT_History = new HICT_Loop(dataTable.Rows[0]["tagid"].ToString(), _STRICS, "");
			}
			string text3 = iHICT_History._GetData(sdt, edt, tlnm);
			QevapDt = new DataTable();
			dataRow = null;
			QevapDt.Columns.Add("Qevap", typeof(string));
			QevapDt.Columns.Add("ts", typeof(string));
			foreach (JObject item in ((JToken)JArray.Parse(text3)).Children<JObject>())
			{
				dataRow = QevapDt.NewRow();
				dataRow[0] = ((object)item["result"]).ToString();
				if (DateTime.TryParse(((object)item["ts"]).ToString(), out result))
				{
					dataRow[1] = result.ToString(text2);
					QevapDt.Rows.Add(dataRow);
				}
			}
		}
	}
}
