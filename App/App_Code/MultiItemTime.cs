using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Newtonsoft.Json.Linq;

public class MultiItemTime
{
	private static string error = "";

	private static bool _IsValidUD(DataTable ud)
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

	private static List<DateTime> _GetHolidaysList(DateTime start, DateTime end, bool bInclude, string conn)
	{
		List<DateTime> list = new List<DateTime>();
		if (bInclude)
		{
			return list;
		}
		string format = "SELECT ts FROM DIAE_hd WHERE ts BETWEEN '{0}' AND '{1}' ORDER BY ts";
		string text = "yyyy-MM-dd HH:mm:ss";
		format = string.Format(format, start.ToString(text), end.ToString(text));
		foreach (DataRow row in ADODBInterface.OpenDataTable(conn, format, out error).Rows)
		{
			list.Add(DateTime.Parse(row["ts"].ToString()));
		}
		return list;
	}

	private static void _DoTagsConversion(string[] klist, string[] tlist, string conn)
	{
		int num = 0;
		foreach (string text in tlist)
		{
			if (text != "")
			{
				string text2 = "SELECT tid, tp, reg, un FROM DIAE_tag WHERE kid='{0}'";
				text2 += " AND tid={1} AND del='0'";
				text2 = string.Format(text2, klist[num], text);
				DataTable dataTable = ADODBInterface.OpenDataTable(conn, string.Format(text2, klist[num], tlist[num]), out error);
				if (DiaDbgUtil.ASRT_CONTINUE(dataTable.Rows.Count == 1))
				{
					num++;
					continue;
				}
				DataRow dataRow = dataTable.Rows[0];
				string[] collection = new string[1] { "VISUAL" };
				string[] collection2 = new string[2] { "TAG", "SCRIPT" };
				List<string> list = new List<string>(collection);
				if (-1 == list.IndexOf(dataRow["tp"].ToString().ToUpper()))
				{
					num++;
					continue;
				}
				list = new List<string>(collection2);
				if (-1 == list.IndexOf(dataRow["un"].ToString().ToUpper()))
				{
					num++;
					continue;
				}
				tlist[num] = dataRow["reg"].ToString();
			}
			num++;
		}
	}

	public static JArray OPT_GetJArrayItemTime(string kid, string pgid, string hid)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		DIAE_udMapModel val = DIAE_udSQLRepository.GetObject(hid, kid);
		if (val == null)
		{
			return JArray.Parse("[]");
		}
		if (val.hid == "")
		{
			return JArray.Parse("[]");
		}
		new DateTime(1970, 1, 1, 0, 0, 0);
		ChartPropertyModel val2 = new ChartPropertyModel();
		if (!string.IsNullOrEmpty(val.html))
		{
			val2 = DataHandlerCommon.ConvertToJsonObject<ChartPropertyModel>(val.html);
		}
		string[] array = val.udtp.Split(';');
		string[] array2 = val.hl.Split(';');
		string[] array3 = val.tid.Split(';');
		string[] array4 = val.kl.Split(';');
		int[] array5 = new int[0];
		int[] array6 = new int[0];
		string[] array7 = new string[0];
		int[] array8 = new int[0];
		string[] array9 = new string[0];
		string[] array10 = new string[0];
		if (val2.eccs != null)
		{
			array6 = val2.eccs.ToArray();
		}
		if (val2.stacks != null)
		{
			array7 = val2.stacks.ToArray();
		}
		if (val2.grps != null)
		{
			val2.grps.ToArray();
		}
		if (val2.eccs1 != null)
		{
			array8 = val2.eccs1.ToArray();
		}
		if (val2.stacks1 != null)
		{
			array9 = val2.stacks1.ToArray();
		}
		if (val2.grps1 != null)
		{
			array10 = val2.grps1.ToArray();
		}
		DiaQryCondObj diaQryCondObj = new DiaQryCondObj();
		string[] array11 = array4;
		foreach (string kid2 in array11)
		{
			diaQryCondObj.AddKid(kid2);
		}
		array11 = array;
		foreach (string type in array11)
		{
			diaQryCondObj.AddType(type);
		}
		array11 = array2;
		foreach (string eq in array11)
		{
			diaQryCondObj.AddEq(eq);
		}
		array11 = array3;
		foreach (string tag in array11)
		{
			diaQryCondObj.AddTag(tag);
		}
		int[] array12 = array5;
		foreach (int ecc in array12)
		{
			diaQryCondObj.AddEcc(ecc);
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		List<string> list6 = new List<string>();
		dynamic val3 = JObject.Parse(val.html);
		string[] array13 = ((JToken)(JArray)val3.dataclrs).ToObject<string[]>();
		int num = 0;
		array11 = array;
		foreach (string text in array11)
		{
			if ("Tag" == text)
			{
				DIAE_EQMapModel val4 = DIAE_eqSQLRepository.GetObject(Convert.ToInt32(array2[num]));
				string name = "";
				if (val4 != null)
				{
					name = val4.Eq_Name;
				}
				diaQryCondObj.AddName(name);
				diaQryCondObj.AddShift(0);
			}
			else if ("FB" == text)
			{
				DIAE_EQMapModel val5 = DIAE_eqSQLRepository.GetObject(Convert.ToInt32(array2[num]));
				string name2 = "";
				if (val5 != null)
				{
					name2 = val5.Eq_Name;
				}
				DIAE_TAGMapModel val6 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(array3[num]), array4[num]);
				int sht = 0;
				if (val6 != null)
				{
					sht = Convert.ToInt32(val6.Tag_It);
				}
				diaQryCondObj.AddName(name2);
				diaQryCondObj.AddShift(sht);
			}
			else if ("Hier" == text)
			{
				DIAE_hierarchyMapModel val7 = DIAE_hierarchySQLRepository.GetObject(Convert.ToInt16(array3[num]), array4[num]);
				DIAE_energytypeMapModel val8 = DIAE_energytypeSQLRepository.GetObject(Convert.ToInt16(array2[num]), array4[num]);
				short result = 1;
				if (val2 != null)
				{
					short.TryParse(val2.eg, out result);
				}
				diaQryCondObj.AddName(val7.name + "-" + val8.name);
				diaQryCondObj.AddDisplay(result.ToString());
				diaQryCondObj.AddShift(0);
			}
			else if ("Cate" == text)
			{
				DIAE_hierarchyMapModel val9 = DIAE_hierarchySQLRepository.GetObject(Convert.ToInt16(array2[num]), array4[num]);
				DIAE_energytypeMapModel val10 = DIAE_energytypeSQLRepository.GetObject(Convert.ToInt16(array3[num]), array4[num]);
				short result2 = 1;
				if (val2 != null)
				{
					short.TryParse(val2.eg, out result2);
				}
				diaQryCondObj.AddName(val10.name + "-" + val9.name);
				diaQryCondObj.AddDisplay(result2.ToString());
				diaQryCondObj.AddShift(0);
			}
			else if ("Input" == text)
			{
				list.Add($"\"{array2[num]}\"");
				list2.Add(array3[num]);
				list3.Add($"\"{array13[num]}\"");
				diaQryCondObj.AddName(array2[num]);
				diaQryCondObj.AddShift(0);
			}
			num++;
		}
		string pChk = val3.ddtype;
		_ = DateTime.Now;
		string text2 = val3.dtype;
		new List<DateTime>();
		ChartMMBTimeModel vModel = _GetTimeInterval(text2, pChk);
		diaQryCondObj.SetTime(vModel.start, vModel.end);
		diaQryCondObj.SetDataType(vModel.prd);
		string text3 = new DiaAM().GetHisByCondition(diaQryCondObj);
		if (text3 == "" && diaQryCondObj.TypeList.Count() == 1 && diaQryCondObj.TypeList.FirstOrDefault() == "")
		{
			text3 = "{}";
		}
		string text4 = "";
		IList<string> list7 = new List<string>();
		if (array6.Length != 0)
		{
			for (int j = 0; j <= array6.Length - 1; j++)
			{
				IEnumerable<DIAE_biMapModel> enumerable = null;
				enumerable = DIAE_biSQLRepository.GetCollectionsBy(Convert.ToInt32(array7[j]), Convert.ToInt16(array6[j]), 1, vModel.start.Year, vModel.start.Month);
				if (enumerable.Count() != 0)
				{
					list5.Clear();
					int k;
					for (k = 1; k <= 12; k++)
					{
						IEnumerable<double> source = from a in enumerable
							where a.ts.Month == k
							select a.value;
						list5.Add(source.FirstOrDefault().ToString());
						if (k == 12)
						{
							list2.Add(source.FirstOrDefault().ToString());
						}
					}
					list7.Add((list5.Count == 0) ? "" : string.Join(",", list5));
				}
				else
				{
					list2.Add("null");
					list5.Clear();
					for (int num2 = 0; num2 < 12; num2++)
					{
						list5.Add("null");
					}
					list7.Add((list5.Count == 0) ? "" : string.Join(",", list5));
				}
			}
		}
		string text5 = "";
		if (val2.master == "N")
		{
			switch (text2)
			{
			case "D":
				vModel.start = vModel.start.AddDays(-1.0);
				vModel.end = vModel.end.AddDays(-1.0);
				break;
			case "W":
				vModel.start = vModel.start.AddDays(-7.0);
				vModel.end = vModel.end.AddDays(-7.0);
				break;
			case "Q":
				vModel.start = vModel.start.AddMonths(-3);
				vModel.end = vModel.end.AddMonths(-3);
				break;
			case "M":
				vModel.start = vModel.start.AddMonths(-1);
				vModel.end = vModel.end.AddMonths(-1);
				break;
			case "Y":
				vModel.start = vModel.start.AddYears(-1);
				vModel.end = vModel.end.AddYears(-1);
				break;
			}
			diaQryCondObj.SetTime(vModel.start, vModel.end);
			diaQryCondObj.SetDataType(vModel.prd);
			text5 = new DiaAM().GetHisByCondition(diaQryCondObj);
			if (text5 == "" && diaQryCondObj.TypeList.Count() == 1 && diaQryCondObj.TypeList.FirstOrDefault() == "")
			{
				text5 = "{}";
			}
			text5 = text5.Replace("chartinfo", "chartinfo_pre");
		}
		if (array6.Length != 0)
		{
			for (int num3 = 0; num3 <= array6.Length - 1; num3++)
			{
				IEnumerable<DIAE_biMapModel> enumerable2 = null;
				enumerable2 = DIAE_biSQLRepository.GetCollectionsBy(Convert.ToInt32(array7[num3]), Convert.ToInt16(array6[num3]), 1, vModel.start.Year, vModel.start.Month);
				if (enumerable2.Count() != 0)
				{
					IEnumerable<double> source2 = from a in enumerable2
						where a.ts.Month == 12
						select a.value;
					list4.Add(source2.FirstOrDefault().ToString());
				}
				else
				{
					list4.Add("null");
				}
			}
		}
		if (array8.Length != 0)
		{
			for (int num4 = 0; num4 <= array8.Length - 1; num4++)
			{
				text4 = _GetAvgValbyHierBii(Convert.ToInt16(array8[num4]), Convert.ToInt32(array9[num4]), Convert.ToInt32(array10[num4]), vModel.start, "T", 0);
				list6.Add(text4);
			}
		}
		IList<string> list8 = new List<string>();
		IList<string> list9 = new List<string>();
		string text6 = "";
		if (val2.isw == "Y")
		{
			vModel = _GetTimeInterval("W", "0");
			int i2;
			for (i2 = val2.wnm; i2 > 0; i2--)
			{
				text6 = "";
				diaQryCondObj.SetTime(vModel.start.AddDays(1.0).AddDays(-i2 * 7), vModel.start.AddDays(1.0).AddDays(-i2 * 7).AddDays(7.0)
					.AddSeconds(-1.0));
				diaQryCondObj.SetDataType(vModel.prd);
				text6 = new DiaAM().GetHisByCondition(diaQryCondObj);
				if (text3 == "" && diaQryCondObj.TypeList.Count() == 1 && diaQryCondObj.TypeList.FirstOrDefault() == "")
				{
					text6 = "{}";
				}
				list8.Add(text6);
				if (array6.Length == 0)
				{
					continue;
				}
				for (int num5 = 0; num5 <= array6.Length - 1; num5++)
				{
					IEnumerable<DIAE_biMapModel> enumerable3 = null;
					enumerable3 = DIAE_biSQLRepository.GetCollectionsBy(Convert.ToInt32(array7[num5]), Convert.ToInt16(array6[num5]), 1, vModel.start.AddDays(1.0).AddDays(-i2 * 7).Year, vModel.start.AddDays(1.0).AddDays(-i2 * 7).Month);
					if (enumerable3.Count() != 0)
					{
						IEnumerable<double> source3 = from a in enumerable3
							where a.ts.Month == vModel.start.AddDays(1.0).AddDays(-i2 * 7).Month
							select a.value;
						list9.Add(source3.FirstOrDefault().ToString());
					}
				}
			}
		}
		string text7 = "";
		if (list7.Count > 0)
		{
			for (int num6 = 0; num6 < list7.Count; num6++)
			{
				text7 = text7 + ",{\"value\":[" + list7[num6] + "]}";
			}
		}
		string text8 = "";
		string text9 = ((list2.Count == 0) ? "" : string.Join(",", list2));
		string text10 = ((list4.Count == 0) ? "" : string.Join(",", list4));
		string text11 = "{\"targetinfo\":[{\"value\":[" + text9 + "]}";
		text11 = text11 + ((val2.master == "N") ? (",{\"value\":[" + text10 + "]}" + text7) : "") + "]}";
		string text12 = "{\"weekinfo\":[";
		text12 = text12 + ((list8.Count == 0) ? "" : string.Join(",", list8)) + "]}";
		string text13 = "{\"weektargetinfo\":[";
		text13 = text13 + ((list9.Count == 0) ? "" : string.Join(",", list9)) + "]}";
		if (list6.Count > 0)
		{
			for (int num7 = 0; num7 < list6.Count; num7++)
			{
				text8 = ((num7 != list6.Count - 1) ? (text8 + "{\"value\":[" + list6[num7] + "]},") : (text8 + "{\"value\":[" + list6[num7] + "]}"));
			}
		}
		string arg = "{\"finfo\":[ " + ((list6.Count == 0) ? " {\"value\":[]}" : text8) + "]}";
		if (val2.master == "Y")
		{
			return JArray.Parse($"[{text3},{text11},{arg}]");
		}
		if (val2.isw != "Y")
		{
			return JArray.Parse($"[{text3},{text11},{text5}]");
		}
		return JArray.Parse($"[{text3},{text11},{text5},{text12},{text13}]");
	}

	private static ChartMMBTimeModel _GetTimeInterval(string pDtype, string pChk)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ChartMMBTimeModel val = new ChartMMBTimeModel();
		DateTime start = DateTime.Now;
		DateTime end = DateTime.Now;
		DateTime now = DateTime.Now;
		string prd = "";
		switch (pDtype)
		{
		case "Y":
			switch (pChk)
			{
			case "0":
				start = new DateTime(now.Year, 1, 1, 0, 0, 0);
				end = start.AddMonths(12).AddSeconds(-1.0);
				break;
			case "1":
				end = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				start = end.AddMonths(-11);
				end = end.AddMonths(1).AddSeconds(-1.0);
				break;
			case "2":
				start = new DateTime(now.Year - 1, 1, 1, 0, 0, 0);
				end = start.AddMonths(12).AddSeconds(-1.0);
				break;
			}
			prd = "M";
			break;
		case "Q":
			switch (pChk)
			{
			case "0":
				start = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				if (start.Month % 3 == 0)
				{
					start = start.AddMonths(-2);
				}
				else if (2 == start.Month % 3)
				{
					start = start.AddMonths(-1);
				}
				end = start.AddMonths(3).AddSeconds(-1.0);
				break;
			case "1":
				end = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				start = end.AddMonths(-2);
				end = end.AddMonths(1).AddSeconds(-1.0);
				break;
			case "2":
				start = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				start = ((start.Month % 3 == 0) ? start.AddMonths(-5) : ((2 != start.Month % 3) ? start.AddMonths(-3) : start.AddMonths(-4)));
				end = start.AddMonths(3).AddSeconds(-1.0);
				break;
			}
			prd = "M";
			break;
		case "M":
			switch (pChk)
			{
			case "0":
				start = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				end = start.AddMonths(1).AddSeconds(-1.0);
				break;
			case "1":
				end = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				start = end.AddDays(-29.0);
				end = end.AddDays(1.0).AddSeconds(-1.0);
				break;
			case "2":
				start = new DateTime(now.Year, now.Month - 1, 1, 0, 0, 0);
				end = start.AddMonths(1).AddSeconds(-1.0);
				break;
			}
			prd = "D";
			break;
		case "W":
			switch (pChk)
			{
			case "0":
				start = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				start = start.AddDays(-1 * (int)start.DayOfWeek);
				end = start.AddDays(7.0).AddSeconds(-1.0);
				break;
			case "1":
				end = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				start = end.AddDays(-6.0);
				end = end.AddDays(1.0).AddSeconds(-1.0);
				break;
			case "2":
				start = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				start = start.AddDays(-1 * (int)start.DayOfWeek).AddDays(-7.0);
				end = start.AddDays(7.0).AddSeconds(-1.0);
				break;
			}
			prd = "D";
			break;
		case "D":
			switch (pChk)
			{
			case "0":
				start = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				end = start.AddDays(1.0).AddSeconds(-1.0);
				break;
			case "1":
				end = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
				start = end.AddHours(-23.0);
				end = end.AddHours(1.0).AddSeconds(-1.0);
				break;
			case "2":
				start = new DateTime(now.Year, now.Month, now.Day - 1, 0, 0, 0);
				end = start.AddDays(1.0).AddSeconds(-1.0);
				break;
			}
			prd = "Hr";
			break;
		}
		val.start = start;
		val.end = end;
		val.prd = prd;
		return val;
	}

	private static string _GetAvgValbyHierBii(short pHier, int pBii, int pBitp, DateTime pSDate, string pType, int pSubType)
	{
		double num = 0.0;
		string result = "";
		int num2 = 0;
		double num3 = 0.0;
		IEnumerable<DIAE_biMapModel> enumerable = null;
		IList<string> list = new List<string>();
		for (int i = 0; i < 12; i++)
		{
			list.Add("null");
		}
		if (!(pType == "Y"))
		{
			if (pType == "T")
			{
				for (int j = 0; j < list.Count(); j++)
				{
					enumerable = DIAE_biSQLRepository.GetCollectionsBy(pBii, pHier, pSubType, pSDate.Year, pSDate.AddMonths(j).Month);
					if (enumerable.Count() == 0)
					{
						continue;
					}
					num2 = enumerable.Count();
					foreach (DIAE_biMapModel item in enumerable)
					{
						num3 += item.value;
					}
					list[j] = num3.ToString();
				}
				result = ((list.Count == 0) ? "" : string.Join(",", list));
			}
		}
		else if (pSubType != 2)
		{
			enumerable = DIAE_biSQLRepository.GetCollectionsBy(pBii, pHier, pSubType, pSDate.Year, pSDate.Month);
			if (enumerable.Count() != 0)
			{
				num2 = enumerable.Count();
				foreach (DIAE_biMapModel item2 in enumerable)
				{
					num3 += item2.value;
				}
			}
			result = ((num2 != 0) ? Math.Round(num3 / (double)num2, 2).ToString() : "null");
		}
		else
		{
			enumerable = DIAE_biSQLRepository.GetCollectionsBy(pBii, pHier, pSubType, pSDate);
			if (enumerable.Count() != 0)
			{
				num2 = enumerable.Count();
				foreach (DIAE_biMapModel item3 in enumerable)
				{
					num3 += item3.value;
				}
			}
			result = ((num2 != 0) ? Math.Round(num3 / (double)num2, 2).ToString() : "null");
		}
		return result;
	}
}
