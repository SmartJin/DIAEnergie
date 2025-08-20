using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Serialization;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Newtonsoft.Json.Linq;

public class DiaComparablesComponent : DiaUiComponentBase
{
	public override JArray GetChartInfo(string kid, string pgid, string hid)
	{
		//IL_1390: Unknown result type (might be due to invalid IL or missing references)
		//IL_1397: Expected O, but got Unknown
		//IL_13a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13aa: Expected O, but got Unknown
		//IL_13aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b1: Expected O, but got Unknown
		//IL_140c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1416: Expected O, but got Unknown
		//IL_141e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1428: Expected O, but got Unknown
		//IL_1431: Unknown result type (might be due to invalid IL or missing references)
		//IL_143b: Expected O, but got Unknown
		DIAE_udMapModel val = DIAE_udSQLRepository.GetObject(hid, kid);
		if (val == null)
		{
			return JArray.Parse(defaultEmptyArray);
		}
		string html = val.html;
		if (html.Length == 0)
		{
			return JArray.Parse(defaultEmptyArray);
		}
		UDCarbonMapModel val2 = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(val.maphtml);
		string text = "";
		text = ((!html.StartsWith("{")) ? html.Split('|')[0] : DataHandlerCommon.ConvertToJsonObject<ChartPropertyModel>(html).dtype);
		string[] array = text.Split(';');
		bool num = 3 == array.Length;
		int result = 0;
		int result2 = 0;
		if (!num || !int.TryParse(array[1], out result) || !int.TryParse(array[2], out result2) || (!("Y" == array[0]) && !("W" == array[0]) && !("M" == array[0]) && !("D" == array[0])))
		{
			return JArray.Parse("[]");
		}
		string[] array2 = ((val.tid == "") ? new string[0] : val.tid.Split(';'));
		if (1 != array2.Length)
		{
			return JArray.Parse("[]");
		}
		DateTime today = DateTime.Today;
		today = new DateTime(today.Year, today.Month, today.Day, 0, 0, 0);
		string text2 = val.udtp.Trim().ToUpper();
		DiaQryCondObj diaQryCondObj = new DiaQryCondObj();
		if (val2 != null && val2.carbonEnable == 1)
		{
			diaQryCondObj.AddEcc(val2.carbonId);
		}
		int sht = 0;
		if ("LOOP" != text2)
		{
			if ("SCRIPT" == text2)
			{
				text2 = "FB";
			}
			diaQryCondObj.AddKid(val.kl.Trim());
			diaQryCondObj.AddType(text2);
			diaQryCondObj.AddEq(val.hl.Trim());
			diaQryCondObj.AddTag(array2[0]);
			diaQryCondObj.AddName("");
			if (text2 == "FB")
			{
				DIAE_TAGMapModel val3 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(array2[0]), val.kl.Trim());
				if (val3 != null && val3.Tag_It == "3")
				{
					sht = Convert.ToInt32(val3.Tag_It);
				}
			}
			diaQryCondObj.AddShift(sht);
		}
		else
		{
			foreach (DataRow row in GetHierEgyInfoByTid(val.tid.Trim(), val.kl.Trim()).Rows)
			{
				sht = 0;
				string tag = row["hier_id"].ToString();
				string eq = row["egy_id"].ToString();
				string disp = (("1" != row["tp"].ToString()) ? "-1" : "1");
				diaQryCondObj.AddKid(val.kl.Trim());
				diaQryCondObj.AddType("HIER");
				diaQryCondObj.AddEq(eq);
				diaQryCondObj.AddTag(tag);
				diaQryCondObj.AddName("");
				diaQryCondObj.AddDisplay(disp);
				diaQryCondObj.AddShift(sht);
			}
		}
		string text3 = "yyyy-MM-dd HH:mm:ss";
		DiaAM diaAM = new DiaAM();
		bool num2 = "W" == array[0];
		bool flag = "M" == array[0];
		bool flag2 = "Y" == array[0];
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (num2)
		{
			int num3 = (int)(Math.Abs(result) * 7 + today.DayOfWeek);
			DateTime dateTime = today.AddDays(-1 * num3);
			dateTime.ToString(text3);
			dateTime.AddDays(7.0).AddSeconds(-1.0).ToString(text3);
			DateTime start = dateTime;
			DateTime end = dateTime.AddDays(7.0).AddSeconds(-1.0);
			num3 = (int)(Math.Abs(result2) * 7 + today.DayOfWeek);
			dateTime = today.AddDays(-1 * num3);
			dateTime.ToString(text3);
			dateTime.AddDays(7.0).AddSeconds(-1.0).ToString(text3);
			DateTime start2 = dateTime;
			DateTime end2 = dateTime.AddDays(7.0).AddSeconds(-1.0);
			diaQryCondObj.SetDataType("D");
			diaQryCondObj.SetTime(start, end);
			list.Add(diaAM.GetHisByCondition(diaQryCondObj));
			diaQryCondObj.SetTime(start2, end2);
			list2.Add(diaAM.GetHisByCondition(diaQryCondObj));
		}
		else if (flag2)
		{
			DateTime dateTime2 = new DateTime(today.Year, 1, 1, 0, 0, 0);
			DateTime dateTime3 = dateTime2.AddYears(result);
			dateTime3.ToString(text3);
			dateTime3.AddYears(1).AddSeconds(-1.0).ToString(text3);
			DateTime start3 = dateTime3;
			DateTime end3 = dateTime3.AddYears(1).AddSeconds(-1.0);
			dateTime3 = dateTime2.AddYears(result2);
			dateTime3.ToString(text3);
			dateTime3.AddYears(1).AddSeconds(-1.0).ToString(text3);
			DateTime start4 = dateTime3;
			DateTime end4 = dateTime3.AddYears(1).AddSeconds(-1.0);
			diaQryCondObj.SetDataType("Y");
			diaQryCondObj.SetTime(start3, end3);
			list.Add(diaAM.GetHisByCondition(diaQryCondObj));
			diaQryCondObj.SetTime(start4, end4);
			list2.Add(diaAM.GetHisByCondition(diaQryCondObj));
		}
		else if (flag)
		{
			DateTime dateTime4 = new DateTime(today.Year, today.Month, 1, 0, 0, 0);
			DateTime dateTime5 = dateTime4.AddMonths(result);
			dateTime5.ToString(text3);
			dateTime5.AddMonths(1).AddSeconds(-1.0).ToString(text3);
			DateTime start5 = dateTime5;
			DateTime end5 = dateTime5.AddMonths(1).AddSeconds(-1.0);
			dateTime5 = dateTime4.AddMonths(result2);
			dateTime5.ToString(text3);
			dateTime5.AddMonths(1).AddSeconds(-1.0).ToString(text3);
			DateTime start6 = dateTime5;
			DateTime end6 = dateTime5.AddMonths(1).AddSeconds(-1.0);
			diaQryCondObj.SetDataType("M");
			diaQryCondObj.SetTime(start5, end5);
			list.Add(diaAM.GetHisByCondition(diaQryCondObj));
			diaQryCondObj.SetTime(start6, end6);
			list2.Add(diaAM.GetHisByCondition(diaQryCondObj));
		}
		else
		{
			DateTime dateTime6 = new DateTime(today.Year, today.Month, today.Day, 0, 0, 0);
			DateTime dateTime7 = dateTime6.AddDays(result);
			dateTime7.ToString(text3);
			dateTime7.AddDays(1.0).AddSeconds(-1.0).ToString(text3);
			DateTime start7 = dateTime7;
			DateTime end7 = dateTime7.AddDays(1.0).AddSeconds(-1.0);
			dateTime7 = dateTime6.AddDays(result2);
			dateTime7.ToString(text3);
			dateTime7.AddDays(1.0).AddSeconds(-1.0).ToString(text3);
			DateTime start8 = dateTime7;
			DateTime end8 = dateTime7.AddDays(1.0).AddSeconds(-1.0);
			diaQryCondObj.SetDataType("D");
			diaQryCondObj.SetTime(start7, end7);
			list.Add(diaAM.GetHisByCondition(diaQryCondObj));
			diaQryCondObj.SetTime(start8, end8);
			list2.Add(diaAM.GetHisByCondition(diaQryCondObj));
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		int precisionByTid = GetPrecisionByTid(array2[0], val.kl);
		double? num4 = null;
		string text4 = "";
		string text5 = "";
		double? num5 = null;
		foreach (string item in list)
		{
			if (item.Trim().Length == 0)
			{
				continue;
			}
			ChartInfoList chartInfoList = javaScriptSerializer.Deserialize<ChartInfoList>(item);
			if (1 != chartInfoList.ChartInfo.Count)
			{
				continue;
			}
			ChartInfo chartInfo = chartInfoList.ChartInfo[0];
			string unitTypeByName = GetUnitTypeByName(chartInfo.Un);
			int num6 = 0;
			switch (unitTypeByName)
			{
			case "6":
			{
				if (chartInfo.Data == null)
				{
					break;
				}
				string[] data = chartInfo.Data;
				for (int i = 0; i < data.Length; i++)
				{
					string[] array5 = data[i].Split(',');
					if (2 == array5.Length && array5[1].Trim().Length > 0 && array5[1].Trim() != "null")
					{
						if (!num4.HasValue)
						{
							num4 = double.MinValue;
						}
						double num8 = Convert.ToDouble(array5[1]);
						num4 = ((num8 > num4) ? new double?(num8) : num4);
					}
				}
				double value4 = Convert.ToDouble(num4);
				num4 = Math.Round(value4, precisionByTid);
				break;
			}
			case "7":
			{
				if (chartInfo.Data == null)
				{
					break;
				}
				string[] data = chartInfo.Data;
				for (int i = 0; i < data.Length; i++)
				{
					string[] array6 = data[i].Split(',');
					if (2 == array6.Length && array6[1].Trim().Length > 0 && array6[1].Trim() != "null")
					{
						if (!num4.HasValue)
						{
							num4 = double.MaxValue;
						}
						double num9 = Convert.ToDouble(array6[1]);
						num4 = ((num9 < num4) ? new double?(num9) : num4);
					}
				}
				double value5 = Convert.ToDouble(num4);
				num4 = Math.Round(value5, precisionByTid);
				break;
			}
			case "0":
			{
				if (chartInfo.Data == null)
				{
					break;
				}
				string[] data = chartInfo.Data;
				for (int i = 0; i < data.Length; i++)
				{
					string[] array4 = data[i].Split(',');
					if (2 == array4.Length && array4[1].Trim().Length > 0 && array4[1].Trim() != "null")
					{
						if (!num4.HasValue)
						{
							num4 = 0.0;
						}
						else
						{
							num6++;
						}
						double value3 = Convert.ToDouble(array4[1]);
						num4 += Math.Round(value3, precisionByTid);
					}
				}
				double num7 = Convert.ToDouble(num4);
				num4 = Math.Round(num7 / (double)((num6 == 0) ? 1 : num6), precisionByTid);
				break;
			}
			case "4":
			case "5":
			case "1":
			case "a":
			case "2":
			case "3":
			{
				if (chartInfo.Data == null)
				{
					break;
				}
				string[] data = chartInfo.Data;
				for (int i = 0; i < data.Length; i++)
				{
					string[] array3 = data[i].Split(',');
					if (2 == array3.Length && array3[1].Trim().Length > 0 && array3[1].Trim() != "null")
					{
						if (!num4.HasValue)
						{
							num4 = 0.0;
						}
						double value = Convert.ToDouble(array3[1]);
						num4 += Math.Round(value, precisionByTid);
					}
				}
				double value2 = Convert.ToDouble(num4);
				num4 = Math.Round(value2, precisionByTid);
				break;
			}
			}
		}
		foreach (string item2 in list2)
		{
			if (item2.Trim().Length == 0)
			{
				continue;
			}
			ChartInfoList chartInfoList2 = javaScriptSerializer.Deserialize<ChartInfoList>(item2);
			if (1 != chartInfoList2.ChartInfo.Count)
			{
				continue;
			}
			ChartInfo chartInfo2 = chartInfoList2.ChartInfo[0];
			string unitTypeByName2 = GetUnitTypeByName(chartInfo2.Un);
			int num10 = 0;
			text4 = chartInfo2.Name;
			text5 = chartInfo2.Un;
			switch (unitTypeByName2)
			{
			case "6":
			{
				if (chartInfo2.Data == null)
				{
					break;
				}
				string[] data = chartInfo2.Data;
				for (int i = 0; i < data.Length; i++)
				{
					string[] array9 = data[i].Split(',');
					if (2 == array9.Length && array9[1].Trim().Length > 0 && array9[1].Trim() != "null")
					{
						if (!num5.HasValue)
						{
							num5 = double.MinValue;
						}
						double num12 = Convert.ToDouble(array9[1]);
						num5 = ((num12 > num5) ? new double?(num12) : num5);
					}
				}
				double value9 = Convert.ToDouble(num5);
				num5 = Math.Round(value9, precisionByTid);
				break;
			}
			case "7":
			{
				if (chartInfo2.Data == null)
				{
					break;
				}
				string[] data = chartInfo2.Data;
				for (int i = 0; i < data.Length; i++)
				{
					string[] array10 = data[i].Split(',');
					if (2 == array10.Length && array10[1].Trim().Length > 0 && array10[1].Trim() != "null")
					{
						if (!num5.HasValue)
						{
							num5 = double.MaxValue;
						}
						double num13 = Convert.ToDouble(array10[1]);
						num5 = ((num13 < num5) ? new double?(num13) : num5);
					}
				}
				double value10 = Convert.ToDouble(num5);
				num5 = Math.Round(value10, precisionByTid);
				break;
			}
			case "0":
			{
				if (chartInfo2.Data == null)
				{
					break;
				}
				string[] data = chartInfo2.Data;
				for (int i = 0; i < data.Length; i++)
				{
					string[] array8 = data[i].Split(',');
					if (2 == array8.Length && array8[1].Trim().Length > 0 && array8[1].Trim() != "null")
					{
						if (!num5.HasValue)
						{
							num5 = 0.0;
						}
						else
						{
							num10++;
						}
						double value8 = Convert.ToDouble(array8[1]);
						num5 += Math.Round(value8, precisionByTid);
					}
				}
				double num11 = Convert.ToDouble(num5);
				num5 = Math.Round(num11 / (double)((num10 == 0) ? 1 : num10), precisionByTid);
				break;
			}
			case "4":
			case "5":
			case "1":
			case "2":
			case "3":
			{
				if (chartInfo2.Data == null)
				{
					break;
				}
				string[] data = chartInfo2.Data;
				for (int i = 0; i < data.Length; i++)
				{
					string[] array7 = data[i].Split(',');
					if (2 == array7.Length && array7[1].Trim().Length > 0 && array7[1].Trim() != "null")
					{
						if (!num5.HasValue)
						{
							num5 = 0.0;
						}
						double value6 = Convert.ToDouble(array7[1]);
						num5 += Math.Round(value6, precisionByTid);
					}
				}
				double value7 = Convert.ToDouble(num5);
				num5 = Math.Round(value7, precisionByTid);
				break;
			}
			}
		}
		DIAE_unMapModel val4 = DIAE_unSQLRepository.GetObject(text5, "en-us");
		if (val4 != null)
		{
			text5 = val4.abbreviation;
		}
		JObject val5 = new JObject();
		((JContainer)val5).Add((object)new JProperty("name", (object)text4));
		JArray val6 = new JArray();
		val6.Add(JToken.op_Implicit((!num4.HasValue) ? "--" : num4.ToString()));
		val6.Add(JToken.op_Implicit((!num5.HasValue) ? "--" : num5.ToString()));
		((JContainer)val5).Add((object)new JProperty("data", (object)val6));
		((JContainer)val5).Add((object)new JProperty("type", (object)text));
		((JContainer)val5).Add((object)new JProperty("un", (object)text5));
		return JArray.Parse("[" + ((object)val5).ToString() + "]");
	}
}
