using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DiaConst;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Newtonsoft.Json.Linq;

public class DiaAvgPcComponent : DiaUiComponentBase
{
	public override JArray GetChartInfo(string kid, string pgid, string hid)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected O, but got Unknown
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Expected O, but got Unknown
		//IL_1237: Unknown result type (might be due to invalid IL or missing references)
		//IL_1241: Expected O, but got Unknown
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Expected O, but got Unknown
		//IL_1280: Unknown result type (might be due to invalid IL or missing references)
		//IL_1287: Expected O, but got Unknown
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Expected O, but got Unknown
		//IL_142a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1434: Expected O, but got Unknown
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Expected O, but got Unknown
		//IL_1473: Unknown result type (might be due to invalid IL or missing references)
		//IL_147a: Expected O, but got Unknown
		//IL_0ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de7: Expected O, but got Unknown
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfa: Expected O, but got Unknown
		//IL_0e03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0d: Expected O, but got Unknown
		//IL_0e16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e20: Expected O, but got Unknown
		//IL_16ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f8: Expected O, but got Unknown
		//IL_1701: Unknown result type (might be due to invalid IL or missing references)
		//IL_170b: Expected O, but got Unknown
		//IL_1714: Unknown result type (might be due to invalid IL or missing references)
		//IL_171e: Expected O, but got Unknown
		//IL_1727: Unknown result type (might be due to invalid IL or missing references)
		//IL_1731: Expected O, but got Unknown
		//IL_15f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fe: Expected O, but got Unknown
		//IL_0bb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc3: Expected O, but got Unknown
		//IL_0d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Expected O, but got Unknown
		//IL_1554: Unknown result type (might be due to invalid IL or missing references)
		//IL_155e: Expected O, but got Unknown
		//IL_0bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c05: Expected O, but got Unknown
		//IL_15aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b1: Expected O, but got Unknown
		string pError = "";
		string text = "tp, tid, hl, kl, udtp, html";
		string format = "SELECT {0} FROM DIAE_ud WHERE hid = '{1}' AND kid = '{2}' AND pgid = {3}";
		DataTable dataTable = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, string.Format(format, text, hid, kid, pgid), out pError);
		if (!IsValidCondition(dataTable))
		{
			dataTable.Dispose();
			return JArray.Parse(defaultEmptyArray);
		}
		DataRow dataRow = dataTable.Rows[0];
		string text2 = dataRow["tid"].ToString();
		dataRow["hl"].ToString();
		string text3 = dataRow["kl"].ToString();
		string text4 = dataRow["html"].ToString();
		string text5 = "";
		bool flag = true;
		if (text4.StartsWith("{"))
		{
			ChartPropertyModel val = DataHandlerCommon.ConvertToJsonObject<ChartPropertyModel>(text4);
			flag = "Y" == val.chk;
		}
		else
		{
			string[] array = text4.Split('|');
			flag = 10 != array.Length || (10 == array.Length && "Y" == array[9]);
		}
		JObject val2 = new JObject();
		JArray val3 = new JArray();
		JArray val4 = new JArray();
		DateTime start = DateTime.Today.AddDays(-1 * (int)DateTime.Today.DayOfWeek);
		DateTime end = start.AddDays(7.0).AddSeconds(-1.0);
		JArray val5 = new JArray();
		short id_cld = 0;
		short pHier = 0;
		DIAE_hierarchyMapModel val6 = new DIAE_hierarchyMapModel();
		if (!("Tag" == dataRow["udtp"].ToString()) && !("SCRIPT" == dataRow["udtp"].ToString()))
		{
			if ("LOOP" == dataRow["udtp"].ToString())
			{
				DataTable hierEgyInfoByTid = GetHierEgyInfoByTid(text2, text3);
				if (hierEgyInfoByTid.Rows.Count == 0)
				{
					hierEgyInfoByTid.Dispose();
					return JArray.Parse("[]");
				}
				string text6 = "";
				string text7 = "";
				int digits = 3;
				int num = 1;
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				List<string> list4 = new List<string>();
				List<string> list5 = new List<string>();
				List<int> list6 = new List<int>();
				List<short> list7 = new List<short>();
				for (int i = 0; i < hierEgyInfoByTid.Rows.Count; i++)
				{
					val6 = DIAE_hierarchySQLRepository.GetObject(Convert.ToInt16(hierEgyInfoByTid.Rows[i]["hier_id"].ToString()), DaoConst.KidValue);
					if (val6 != null)
					{
						list7.Add(val6.id_cld);
					}
					else
					{
						list7.Add(0);
					}
					text6 = hierEgyInfoByTid.Rows[i]["un"].ToString();
					text7 = hierEgyInfoByTid.Rows[i]["cm"].ToString();
					list.Add(hierEgyInfoByTid.Rows[i]["kid"].ToString());
					list2.Add("HIER");
					list3.Add("");
					list4.Add(hierEgyInfoByTid.Rows[i]["tid"].ToString());
					list5.Add("");
					num = ((hierEgyInfoByTid.Rows[i]["tp"].ToString() == "1") ? 1 : (-1));
					list6.Add(num);
				}
				string format2 = "SELECT result FROM DIAE_vwdata{0} WHERE tid={1} AND kid='{2}'";
				DateTime today = DateTime.Today;
				DateTime dateTime = today.AddMonths(-1);
				dateTime = new DateTime(dateTime.Year, dateTime.Month, 1, 0, 0, 0);
				DateTime dateTime2 = dateTime.AddMonths(1).AddSeconds(-1.0);
				List<DateTime> list8 = new List<DateTime>();
				int num2 = 0;
				double? num3 = null;
				string text8 = "yyyy-MM-dd HH:mm:ss";
				for (int j = 0; j < list.Count; j++)
				{
					if (string.IsNullOrEmpty(list4[j].ToString()) || string.IsNullOrEmpty(list[j].ToString()))
					{
						continue;
					}
					list8 = new List<DateTime>();
					list8 = GetHolidaysListNew(dateTime, dateTime2, flag, list7[j]);
					format = string.Format(format2, "_y", list4[j].ToString(), list[j].ToString());
					dateTime = today.AddMonths(-1);
					dateTime = new DateTime(dateTime.Year, dateTime.Month, 1, 0, 0, 0);
					string text9 = $" AND ts = '{dateTime.ToString(text8)}'";
					string text10 = ADODBInterface.GetData(DiaUiComponentBase.connString, format + text9, out pError).Trim();
					double? num4 = null;
					if (text10.Length != 0)
					{
						num4 = double.Parse(text10) * (double)list6[j];
					}
					num2 = 0;
					num = list6[j];
					format = string.Format(format2, "_m", list4[j].ToString(), list[j].ToString());
					while (num4.HasValue && dateTime.CompareTo(dateTime2) <= 0)
					{
						if (!list8.Contains(dateTime))
						{
							dateTime = dateTime.AddDays(1.0);
							num2++;
							continue;
						}
						string text11 = $" AND ts = '{dateTime.ToString(text8)}'";
						DataTable dataTable2 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, format + text11, out pError);
						if (dataTable2.Rows.Count <= 0 || dataTable2.Rows[0]["result"] == DBNull.Value)
						{
							dateTime = dateTime.AddDays(1.0);
							continue;
						}
						double num5 = Convert.ToDouble(dataTable2.Rows[0]["result"]);
						num4 -= num5 * (double)num;
						dateTime = dateTime.AddDays(1.0);
						dataTable2.Dispose();
					}
					if (num4.HasValue && num2 != 0)
					{
						if (!num3.HasValue)
						{
							num3 = 0.0;
						}
						num3 += Math.Round(num4.Value / (double)num2, digits);
					}
				}
				val4.Add((JToken)new JValue(""));
				if (num3.HasValue)
				{
					val4.Add(JToken.op_Implicit(num3));
				}
				else
				{
					((JContainer)val4).Add((object)DBNull.Value);
				}
				val3.Add((JToken)(object)val4);
				val4 = new JArray();
				int dayOfWeek = (int)today.DayOfWeek;
				num3 = null;
				for (int k = 0; k < list.Count; k++)
				{
					if (string.IsNullOrEmpty(list4[k].ToString()) || string.IsNullOrEmpty(list[k].ToString()))
					{
						continue;
					}
					dateTime = today.AddDays(-1 * (7 + dayOfWeek));
					dateTime2 = dateTime.AddDays(7.0).AddSeconds(-1.0);
					list8 = GetHolidaysListNew(dateTime, dateTime2, flag, list7[k]);
					format = string.Format(format2, "_m", list4[k].ToString(), list[k].ToString());
					num2 = 0;
					num = list6[k];
					double? num6 = null;
					while (dateTime.CompareTo(dateTime2) <= 0)
					{
						if (list8.Contains(dateTime))
						{
							dateTime = dateTime.AddDays(1.0);
							continue;
						}
						string text12 = $" AND ts = '{dateTime.ToString(text8)}'";
						DataTable dataTable3 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, format + text12, out pError);
						if (dataTable3.Rows.Count <= 0 || dataTable3.Rows[0]["result"] == DBNull.Value)
						{
							dateTime = dateTime.AddDays(1.0);
							continue;
						}
						double num7 = Convert.ToDouble(dataTable3.Rows[0]["result"]);
						if (!num6.HasValue)
						{
							num6 = 0.0;
						}
						num6 += num7 * (double)num;
						num2++;
						dateTime = dateTime.AddDays(1.0);
						dataTable3.Dispose();
					}
					if (num6.HasValue && num2 != 0)
					{
						if (!num3.HasValue)
						{
							num3 = 0.0;
						}
						num3 += Math.Round(num6.Value / (double)num2, digits);
					}
				}
				val4.Add((JToken)new JValue(""));
				if (num3.HasValue)
				{
					val4.Add(JToken.op_Implicit(num3));
				}
				else
				{
					((JContainer)val4).Add((object)DBNull.Value);
				}
				val3.Add((JToken)(object)val4);
				val4 = new JArray();
				string[] array2 = new string[5] { "", "", "", "", "" };
				for (int l = 1; l < dayOfWeek; l++)
				{
					if (l > 5)
					{
						continue;
					}
					num3 = null;
					for (int m = 0; m < list.Count; m++)
					{
						if (string.IsNullOrEmpty(list4[m].ToString()) || string.IsNullOrEmpty(list[m].ToString()))
						{
							continue;
						}
						format = string.Format(format2, "_m", list4[m].ToString(), list[m].ToString());
						string text13 = $" AND ts = '{today.AddDays(-1 * dayOfWeek + l).ToString(text8)}'";
						DataTable dataTable4 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, format + text13, out pError);
						if (dataTable4.Rows.Count <= 0 || dataTable4.Rows[0]["result"] == DBNull.Value)
						{
							dataTable4.Dispose();
							continue;
						}
						double num8 = Convert.ToDouble(dataTable4.Rows[0]["result"]);
						if (!num3.HasValue)
						{
							num3 = 0.0;
						}
						num3 += num8 * (double)list6[m];
						dataTable4.Dispose();
					}
					val4.Add((JToken)new JValue(array2[l - 1]));
					if (num3.HasValue)
					{
						val4.Add(JToken.op_Implicit(Math.Round(num3.Value, digits)));
					}
					else
					{
						((JContainer)val4).Add((object)DBNull.Value);
					}
					val3.Add((JToken)(object)val4);
					val4 = new JArray();
				}
				if (Enumerable.Range(1, 5).Contains(dayOfWeek))
				{
					num3 = null;
					for (int n = 0; n < list.Count; n++)
					{
						if (string.IsNullOrEmpty(list4[n].ToString()) || string.IsNullOrEmpty(list[n].ToString()))
						{
							continue;
						}
						format = string.Format(format2, "_m", list4[n].ToString(), list[n].ToString());
						string text14 = $" AND ts = '{today.ToString(text8)}'";
						DataTable dataTable5 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, format + text14, out pError);
						if (dataTable5.Rows.Count <= 0 || dataTable5.Rows[0]["result"] == DBNull.Value)
						{
							dataTable5.Dispose();
							continue;
						}
						double num9 = Convert.ToDouble(dataTable5.Rows[0]["result"]);
						if (!num3.HasValue)
						{
							num3 = 0.0;
						}
						num3 += num9 * (double)list6[n];
						dataTable5.Dispose();
					}
					val4.Add((JToken)new JValue(array2[dayOfWeek - 1]));
					if (num3.HasValue)
					{
						val4.Add(JToken.op_Implicit(Math.Round(num3.Value, digits)));
					}
					else
					{
						((JContainer)val4).Add((object)DBNull.Value);
					}
					val3.Add((JToken)(object)val4);
				}
				((JContainer)val2).Add((object)new JProperty("data", (object)val3));
				((JContainer)val2).Add((object)new JProperty("un", (object)text6));
				((JContainer)val2).Add((object)new JProperty("title", (object)text7));
				((JContainer)val2).Add((object)new JProperty("hldday", (object)val5));
				text5 = ((object)val2).ToString();
				hierEgyInfoByTid.Dispose();
			}
		}
		else
		{
			format = "SELECT A.tbid, A.tagnm, A.un, A.sc, B.en, A.cm,A.tp,A.reg ,D.hier_id as deviceHier, A.hier_id as scriptHier FROM DIAE_tag A left join DIAE_un B on A.un = B.unm  left join DIAE_eq C on A.eid =C.eid  left join DIAE_pg D on C.pgid =D.pgid ";
			format += " WHERE   A.tid = {0} AND A.kid = '{1}'";
			DataTable dataTable6 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, string.Format(format, text2, text3), out pError);
			if (dataTable6.Rows.Count == 0)
			{
				dataTable6.Dispose();
				return JArray.Parse("[]");
			}
			DataRow dataRow2 = dataTable6.Rows[0];
			if (dataRow2["tp"].ToString().ToLower() == "visual")
			{
				text2 = dataRow2["reg"].ToString();
				format = "SELECT A.tbid, A.tagnm, A.un, A.sc, B.en, A.cm,A.tp,A.reg ,D.hier_id as deviceHier, A.hier_id as scriptHier FROM DIAE_tag A left join DIAE_un B on A.un = B.unm  left join DIAE_eq C on A.eid =C.eid  left join DIAE_pg D on C.pgid =D.pgid ";
				format += " WHERE   A.tid = {0} AND A.kid = '{1}'";
				dataTable6 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, string.Format(format, dataRow2["reg"], text3), out pError);
				dataRow2 = dataTable6.Rows[0];
			}
			if (dataRow2["deviceHier"] != DBNull.Value)
			{
				pHier = Convert.ToInt16(dataRow2["deviceHier"]);
			}
			else if (dataRow2["scriptHier"] != DBNull.Value)
			{
				pHier = Convert.ToInt16(dataRow2["scriptHier"]);
			}
			val6 = DIAE_hierarchySQLRepository.GetObject(pHier, DaoConst.KidValue);
			if (val6 != null)
			{
				id_cld = val6.id_cld;
			}
			format = string.Format("SELECT tnm FROM DIAE_tl WHERE tbid = {0} AND kid = '{1}'", dataRow2["tbid"].ToString().Trim(), text3);
			ADODBInterface.GetData(DiaUiComponentBase.connString, format, out pError);
			List<DateTime> holidaysListNew = GetHolidaysListNew(start, end, flag, id_cld);
			val5.Clear();
			for (int num10 = 0; num10 < holidaysListNew.Count; num10++)
			{
				((JContainer)val5).Add((object)holidaysListNew[num10].DayOfWeek);
			}
			dataRow2["tagnm"].ToString().Trim();
			string text15 = dataRow2["cm"].ToString().Trim();
			string text16 = dataRow2["un"].ToString().Trim();
			DIAE_unMapModel val7 = DIAE_unSQLRepository.GetObject(text16, "en-us");
			if (val7 != null)
			{
				text16 = val7.abbreviation;
			}
			int digits2 = int.Parse(dataRow2["sc"].ToString().Trim());
			string format3 = "SELECT result,ts FROM DIAE_vwdata{0} WHERE tid={1} AND kid='{2}'";
			DateTime today2 = DateTime.Today;
			DateTime dateTime3 = today2.AddMonths(-1);
			dateTime3 = new DateTime(dateTime3.Year, dateTime3.Month, 1, 0, 0, 0);
			DateTime end2 = dateTime3.AddMonths(1).AddSeconds(-1.0);
			List<DateTime> holidaysListNew2 = GetHolidaysListNew(dateTime3, end2, flag, id_cld);
			int num11 = 0;
			double? num12 = null;
			string text17 = "yyyy-MM-dd HH:mm:ss";
			_ = $" AND ts = '{dateTime3.ToString(text17)}'";
			string text18 = $" AND ts >= '{dateTime3.ToString(text17)}' and ts <='{end2.ToString(text17)}'";
			format = string.Format(format3, "_m", text2, text3);
			DataTable dataTable7 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, format + text18, out pError);
			if (dataTable7.Rows.Count > 0)
			{
				num11 = 0;
				for (int num13 = 0; num13 < dataTable7.Rows.Count; num13++)
				{
					if (!holidaysListNew2.Contains(Convert.ToDateTime(dataTable7.Rows[num13]["ts"])) && dataTable7.Rows[num13]["result"] != DBNull.Value)
					{
						if (!num12.HasValue)
						{
							num12 = 0.0;
						}
						num12 += (double)dataTable7.Rows[num13]["result"];
						num11++;
					}
				}
			}
			val4.Add((JToken)new JValue(""));
			if (num12.HasValue)
			{
				val4.Add(JToken.op_Implicit(Math.Round(num12.Value / (double)num11, digits2)));
			}
			else
			{
				((JContainer)val4).Add((object)DBNull.Value);
			}
			val3.Add((JToken)(object)val4);
			val4 = new JArray();
			format = string.Format(format3, "_m", text2, text3);
			int dayOfWeek2 = (int)today2.DayOfWeek;
			dateTime3 = today2.AddDays(-1 * (7 + dayOfWeek2));
			end2 = dateTime3.AddDays(7.0).AddSeconds(-1.0);
			holidaysListNew2 = GetHolidaysListNew(dateTime3, end2, flag, id_cld);
			num11 = 0;
			num12 = null;
			while (dateTime3.CompareTo(end2) <= 0)
			{
				if (holidaysListNew2.Contains(dateTime3))
				{
					dateTime3 = dateTime3.AddDays(1.0);
					continue;
				}
				text18 = $" AND ts = '{dateTime3.ToString(text17)}'";
				dataTable7 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, format + text18, out pError);
				if (dataTable7.Rows.Count <= 0 || dataTable7.Rows[0]["result"] == DBNull.Value)
				{
					dateTime3 = dateTime3.AddDays(1.0);
					continue;
				}
				double num14 = Convert.ToDouble(dataTable7.Rows[0]["result"]);
				if (!num12.HasValue)
				{
					num12 = 0.0;
				}
				num12 += num14;
				num11++;
				dateTime3 = dateTime3.AddDays(1.0);
				dataTable7.Dispose();
			}
			val4.Add((JToken)new JValue(""));
			if (num12.HasValue)
			{
				val4.Add(JToken.op_Implicit(Math.Round(num12.Value / (double)num11, digits2)));
			}
			else
			{
				((JContainer)val4).Add((object)DBNull.Value);
			}
			val3.Add((JToken)(object)val4);
			val4 = new JArray();
			string[] array3 = new string[5] { "", "", "", "", "" };
			for (int num15 = 1; num15 < dayOfWeek2; num15++)
			{
				if (num15 <= 5)
				{
					format = string.Format(format3, "_m", text2, text3);
					text18 = $" AND ts = '{today2.AddDays(-1 * dayOfWeek2 + num15).ToString(text17)}'";
					dataTable7 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, format + text18, out pError);
					bool num16 = dataTable7.Rows.Count > 0 && dataTable7.Rows[0]["result"] != DBNull.Value;
					double num17 = 0.0;
					val4.Add((JToken)new JValue(array3[num15 - 1]));
					if (num16)
					{
						num17 = Convert.ToDouble(dataTable7.Rows[0]["result"]);
						val4.Add(JToken.op_Implicit(Math.Round(num17, digits2)));
					}
					else
					{
						((JContainer)val4).Add((object)DBNull.Value);
					}
					val3.Add((JToken)(object)val4);
					val4 = new JArray();
					dataTable7.Dispose();
				}
			}
			if (Enumerable.Range(1, 5).Contains(dayOfWeek2))
			{
				format = string.Format(format3, "_m", text2, text3);
				val4.Add((JToken)new JValue(array3[dayOfWeek2 - 1]));
				text18 = $" AND ts = '{today2.ToString(text17)}'";
				dataTable7 = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, format + text18, out pError);
				if (dataTable7.Rows.Count > 0 && dataTable7.Rows[0]["result"] != DBNull.Value)
				{
					double value = Convert.ToDouble(dataTable7.Rows[0]["result"]);
					val4.Add(JToken.op_Implicit(Math.Round(value, digits2)));
				}
				else
				{
					((JContainer)val4).Add((object)DBNull.Value);
				}
				val3.Add((JToken)(object)val4);
				dataTable7.Dispose();
			}
			format = "SELECT eqnm FROM DIAE_eq A, DIAE_tag B WHERE A.eid = B.eid AND B.tid = {0}";
			format += " AND B.kid = '{1}'";
			format = string.Format(format, text2, kid);
			ADODBInterface.GetData(DiaUiComponentBase.connString, format, out pError);
			((JContainer)val2).Add((object)new JProperty("data", (object)val3));
			((JContainer)val2).Add((object)new JProperty("un", (object)text16));
			((JContainer)val2).Add((object)new JProperty("title", (object)text15));
			((JContainer)val2).Add((object)new JProperty("hldday", (object)val5));
			text5 = ((object)val2).ToString();
			dataTable6.Dispose();
		}
		dataTable.Dispose();
		return JArray.Parse("[" + text5 + "]");
	}
}
