using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json.Linq;

public class DiaAM
{
	private enum _TIDX_
	{
		R,
		H,
		D,
		M,
		W,
		Y
	}

	private class CondModel
	{
		private string _type = string.Empty;

		public bool bHead;

		public bool bBody;

		public bool bTail;

		public int arrlen;

		public int pre1 = -1;

		public int pre2 = -1;

		public int cur = -1;

		public void SetCond(string type)
		{
			_type = type;
		}

		public void SetModel(DateTime dtst, DateTime dtend)
		{
			switch (_type)
			{
			case "MT":
				arrlen = (int)(dtend - dtst).TotalMinutes + 1;
				cur = 1;
				bBody = true;
				break;
			case "BD":
			{
				int daysBtwnDate = DiaCommUtil.GetDaysBtwnDate(dtst, dtend);
				if (!DiaDbgUtil.ASRT_RETURN(daysBtwnDate >= 0))
				{
					arrlen = daysBtwnDate;
					bHead = false;
					bBody = true;
					bTail = false;
				}
				break;
			}
			case "D":
			{
				int daysBtwnDate2 = DiaCommUtil.GetDaysBtwnDate(dtst, dtend);
				if (!DiaDbgUtil.ASRT_RETURN(daysBtwnDate2 >= 0))
				{
					arrlen = ((daysBtwnDate2 == 0) ? 1 : daysBtwnDate2);
					pre1 = 2;
					pre2 = 2;
					cur = 3;
					bHead = true;
					bBody = daysBtwnDate2 >= 2;
					bTail = daysBtwnDate2 >= 1;
				}
				break;
			}
			case "HR":
			{
				int hoursBtwnDate = DiaCommUtil.GetHoursBtwnDate(dtst, dtend);
				if (!DiaDbgUtil.ASRT_RETURN(hoursBtwnDate >= 0))
				{
					arrlen = ((hoursBtwnDate == 0) ? 1 : hoursBtwnDate);
					pre1 = 1;
					pre2 = 1;
					cur = 2;
					bHead = true;
					bBody = hoursBtwnDate >= 2;
					bTail = hoursBtwnDate >= 1;
				}
				break;
			}
			case "H":
				arrlen = (int)(dtend - dtst).TotalHours + 1;
				arrlen *= 2;
				bBody = true;
				break;
			case "M":
			{
				int monthsBtwnDate = DiaCommUtil.GetMonthsBtwnDate(dtst, dtend);
				if (!DiaDbgUtil.ASRT_RETURN(monthsBtwnDate >= 0))
				{
					arrlen = ((monthsBtwnDate == 0) ? 1 : monthsBtwnDate);
					pre1 = 3;
					pre2 = 3;
					cur = 5;
					bHead = true;
					bBody = monthsBtwnDate >= 2;
					bTail = monthsBtwnDate >= 1;
				}
				break;
			}
			case "Y":
			{
				int num2 = dtend.AddSeconds(1.0).Year - dtst.Year;
				if (!DiaDbgUtil.ASRT_RETURN(num2 >= 0))
				{
					arrlen = ((num2 == 0) ? 1 : (num2 + 1));
					pre1 = 3;
					pre2 = 3;
					cur = 5;
					bHead = true;
					bBody = num2 >= 2;
					bTail = num2 >= 1;
				}
				break;
			}
			case "Q":
			{
				int qtrsBtwnDate = DiaCommUtil.GetQtrsBtwnDate(dtst, dtend);
				if (!DiaDbgUtil.ASRT_RETURN(qtrsBtwnDate >= 0))
				{
					arrlen = ((qtrsBtwnDate == 0) ? 1 : qtrsBtwnDate);
					pre1 = 3;
					pre2 = 3;
					cur = 5;
					bHead = true;
					bBody = qtrsBtwnDate >= 2;
					bTail = qtrsBtwnDate >= 1;
				}
				break;
			}
			default:
				DiaDbgUtil.ASRT(condition: false);
				break;
			case "W":
			{
				int num = DiaCommUtil.GetWeeksBtwnDate(end: new DateTime(dtend.Year, dtend.Month, dtend.Day), start: dtst);
				if (!DiaDbgUtil.ASRT_RETURN(num >= 0))
				{
					arrlen = ((num == 0) ? 1 : num);
					pre1 = 2;
					pre2 = 2;
					cur = 4;
					bHead = true;
					bBody = num >= 2;
					bTail = num >= 1;
				}
				break;
			}
			}
		}
	}

	private static string error = "";

	private readonly string _CONN_ = DaoConst.ConnString;

	private readonly string _MSCONN_ = DaoConst.ConnString;

	private readonly string[] _LANS_ = new string[3] { "en-us", "zh-tw", "zh-cn" };

	private readonly string[] _TBLTYPES_ = new string[6] { "", "_h", "_d", "_m", "_w", "_y" };

	public string GetLangCode(string lang)
	{
		List<string> list = new List<string>();
		string[] lANS_ = _LANS_;
		foreach (string item in lANS_)
		{
			list.Add(item);
		}
		int num = list.IndexOf(lang.ToLower());
		if (-1 != num)
		{
			return num.ToString();
		}
		return "1";
	}

	public string GetLang(int code)
	{
		if (code <= _LANS_.Length)
		{
			return _LANS_[code];
		}
		return _LANS_[1];
	}

	public string GetAMMenu(string lang)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<nav>");
		stringBuilder.AppendLine("<div class=\"wrapper\">");
		stringBuilder.AppendLine("<ul id=\"DiaAmMenu\" class=\"clearfix\">");
		string text = "SELECT data1, txt FROM DIAE_pdata WHERE tp = '{0}' AND lang = '{1}'";
		text += " AND data1 LIKE '%_0' AND del='0' ORDER BY data1";
		text = string.Format(text, "DropDown", lang);
		foreach (DataRow row in ADODBInterface.OpenDataTable(_CONN_, text, out error).Rows)
		{
			string format = "<li><a href=\"{0}\">{1}</a>";
			stringBuilder.AppendLine(string.Format(format, "#", row["txt"].ToString()));
			string[] array = row["data1"].ToString().Split('_');
			if (DiaDbgUtil.ASRT_CONTINUE(2 == array.Length))
			{
				stringBuilder.AppendLine("</li>");
				continue;
			}
			text = "SELECT data1, data2, txt FROM DIAE_pdata WHERE tp = '{0}' AND lang = '{1}'";
			text += " AND data1 LIKE '{2}_%' AND del='0' ORDER BY data1";
			text = string.Format(text, "DropDown", lang, array[0]);
			DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, text, out error);
			if (dataTable.Rows.Count > 0)
			{
				stringBuilder.AppendLine("<ul>");
				foreach (DataRow row2 in dataTable.Rows)
				{
					if (!row2["data1"].ToString().EndsWith("0"))
					{
						format = "<li><a href=\"{0}\">{1}</a></li>";
						string arg = row2["data2"].ToString();
						string arg2 = row2["txt"].ToString();
						stringBuilder.AppendLine(string.Format(format, arg, arg2));
					}
				}
				stringBuilder.AppendLine("</ul>");
			}
			stringBuilder.AppendLine("</li>");
		}
		stringBuilder.AppendLine("</ul>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</nav>");
		return stringBuilder.ToString();
	}

	public DataTable GetKidList()
	{
		string pSql = "SELECT kid, nm FROM DIAE_hasp WHERE del='0' ORDER BY sn";
		return ADODBInterface.OpenDataTable(_CONN_, pSql, out error);
	}

	public DataTable GetEqListByKid(string kid, string tp = "")
	{
		if (kid.Trim().Length == 0)
		{
			return new DataTable();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT eid, eqnm FROM DIAE_eq WHERE del='0' AND eid IN");
		string format = " (SELECT eid FROM DIAE_tag WHERE del='0' AND kid='{0}') AND kid='{1}'";
		stringBuilder.Append(string.Format(format, kid, kid));
		if (tp.Trim().Length > 0)
		{
			stringBuilder.AppendFormat(" AND tp='{0}'", tp);
		}
		stringBuilder.Append(" AND search='1' ORDER BY eqnm");
		return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
	}

	public DataTable GetGrpListByKid(string kid, bool bUnit = false)
	{
		if (DiaDbgUtil.ASRT_RETURN(kid.Trim().Length > 0))
		{
			return new DataTable();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT gpid, gpnm, stid FROM DIAE_gp WHERE skid");
		stringBuilder.AppendFormat(" LIKE '{0}%' AND del='0' ORDER BY gpnm", kid);
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		if (!bUnit)
		{
			return dataTable;
		}
		DataTable dataTable2 = new DataTable();
		dataTable2.Columns.Add("gpid", typeof(int));
		dataTable2.Columns.Add("gpnm", typeof(string));
		foreach (DataRow row in dataTable.Rows)
		{
			DataRow dataRow2 = dataTable2.NewRow();
			dataRow2[0] = int.Parse(row["gpid"].ToString());
			if (!DiaDbgUtil.ASRT_CONTINUE(row["stid"].ToString().Length >= 1))
			{
				string[] array = row["stid"].ToString().Split(';');
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("SELECT un FROM DIAE_tag WHERE tid = {0} AND del='0'", array[0]);
				string data = ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
				dataRow2[1] = string.Format("{0} ({1})", row["gpnm"].ToString(), data);
				dataTable2.Rows.Add(dataRow2);
			}
		}
		return dataTable2;
	}

	public DataTable GetTagListByCondition(string kid, string eid, bool bUnit = false, string unit = "")
	{
		if (kid.Trim().Length <= 0 || eid.Trim().Length <= 0)
		{
			return new DataTable();
		}
		int result = 0;
		kid = DaoConst.KidValue;
		if (!int.TryParse(eid, out result))
		{
			return new DataTable();
		}
		StringBuilder stringBuilder = new StringBuilder();
		DataTable dataTable = new DataTable();
		string[] array = new string[2] { "tid", "tagnm" };
		foreach (string columnName in array)
		{
			dataTable.Columns.Add(columnName);
		}
		string format = "SELECT tid, tagnm, un ,tp ,reg FROM DIAE_tag WHERE kid='{0}' AND eid={1}";
		stringBuilder.AppendFormat(format, kid, eid);
		stringBuilder.Append(" AND del='0'  AND coalesce(search,'0')<>'0'");
		stringBuilder.Append(" ORDER BY tagnm");
		foreach (DataRow row in ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error).Rows)
		{
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2[0] = int.Parse(row["tid"].ToString());
			string text = HttpUtility.HtmlEncode(row["tagnm"].ToString());
			string text2 = HttpUtility.UrlEncode(row["un"].ToString());
			string text3 = row["tp"].ToString();
			if (bUnit)
			{
				if (text3.ToUpper() == "VISUAL")
				{
					text2 = DIAE_tagSQLRepository.GetObject(int.Parse(row["reg"].ToString()), kid).Tag_Unit;
				}
				if (unit.Trim().Length > 0 && text2.ToLower() != unit.ToLower())
				{
					continue;
				}
				text += $" ({text2})";
			}
			dataRow2[1] = text;
			dataTable.Rows.Add(dataRow2);
		}
		dataTable.DefaultView.Sort = "tagnm ASC";
		return dataTable;
	}

	public DataTable GetUnitsCollByCategory(string kid, string eid, string type = "")
	{
		DataTable dtUnit = new DataTable();
		new string[2] { "tid", "tagnm" }.ToList().ForEach(delegate(string str)
		{
			dtUnit.Columns.Add(str);
		});
		foreach (string item in new OverallStdRules().GetPwrConsRelUnitColl())
		{
			foreach (DataRow row in GetTagListByCondition(kid, eid, bUnit: true, item).Rows)
			{
				dtUnit.ImportRow(row);
			}
		}
		return dtUnit;
	}

	public string GetHisByCondition(DiaQryCondObj qobj)
	{
		if (DiaDbgUtil.ASRT_RETURN(qobj._Valid))
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		int num = 0;
		using (List<string>.Enumerator enumerator = qobj.TypeList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				QueryResult queryResult;
				switch (enumerator.Current.ToLower())
				{
				default:
					queryResult = new QueryResult(qobj);
					break;
				case "fac":
					queryResult = new QueryFacResult(qobj);
					break;
				case "input":
					queryResult = new QueryResult(new DiaQryCondObj());
					break;
				case "hier":
				case "cate":
					queryResult = new QueryEgyLoopResult(qobj);
					break;
				case "tag":
				case "fb":
					queryResult = new QueryTagResult(qobj);
					break;
				}
				queryResult.SetIndex(num++);
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Restart();
				list.Add(queryResult.GetJsonInfo());
				stopwatch.Stop();
			}
		}
		return "{\"chartinfo\":[" + string.Join(",", list.ToArray()) + "]}";
	}

	private double _GetMultiplicator(string unit)
	{
		if ("WH-RELATIVE" == unit.ToUpper())
		{
			return 0.001;
		}
		if ("MWH-RELATIVE" == unit.ToUpper())
		{
			return 1000.0;
		}
		if ("GWH-RELATIVE" == unit.ToUpper())
		{
			return 1000000.0;
		}
		return 1.0;
	}

	public string GetEBillInfoByCondition(List<string> list, string stime, string etime, int ctype, int subtype, string period)
	{
		//IL_132d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1334: Expected O, but got Unknown
		//IL_134a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1354: Expected O, but got Unknown
		//IL_1361: Unknown result type (might be due to invalid IL or missing references)
		//IL_136b: Expected O, but got Unknown
		//IL_1374: Unknown result type (might be due to invalid IL or missing references)
		//IL_137e: Expected O, but got Unknown
		//IL_138a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1394: Expected O, but got Unknown
		//IL_139d: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a7: Expected O, but got Unknown
		//IL_13b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13be: Expected O, but got Unknown
		if (DiaDbgUtil.ASRT_RETURN(8 <= list.Count))
		{
			return string.Empty;
		}
		string[] array = list[0].Split(';');
		string[] array2 = list[1].Split(';');
		string[] array3 = list[2].Split(';');
		string[] array4 = list[3].Split(';');
		string[] array5 = list[4].Split(';');
		string[] array6 = list[5].Split(';');
		string[] array7 = ((6 < list.Count) ? list[6].Split(';') : "".Split(';'));
		string[] array8 = ((7 < list.Count) ? list[7].Split(';') : "".Split(';'));
		string[] array9 = ((8 < list.Count) ? list[8].Split(';') : "".Split(';'));
		if (DiaDbgUtil.ASRT_RETURN(array.Length == array2.Length))
		{
			return string.Empty;
		}
		if (DiaDbgUtil.ASRT_RETURN(array2.Length == array3.Length))
		{
			return string.Empty;
		}
		if (DiaDbgUtil.ASRT_RETURN(array3.Length == array4.Length))
		{
			return string.Empty;
		}
		if (DiaDbgUtil.ASRT_RETURN(array4.Length == array5.Length))
		{
			return string.Empty;
		}
		if (DiaDbgUtil.ASRT_RETURN(array5.Length == array6.Length))
		{
			return string.Empty;
		}
		DateTime dateTime = DateTime.Parse(stime);
		DateTime dateTime2 = DateTime.Parse(etime);
		CondModel condModel = new CondModel();
		condModel.SetCond(period);
		condModel.SetModel(dateTime, dateTime2);
		if (condModel.arrlen == 0)
		{
			return string.Empty;
		}
		DiaAM_EBillModel diaAM_EBillModel = new DiaAM_EBillModel(array[0], ctype, subtype);
		DataTable dataTable = GetHolidaysByRange(array[0], stime, etime, array3[0]);
		if (array3[0] == "0")
		{
			int result = 0;
			int.TryParse(array4[0], out result);
			DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(result, array[0]);
			dataTable = GetHolidaysByRangeByHierId(array[0], stime, etime, val.Tag_HierId.ToString());
		}
		List<string> pdefSummerDays = GetPdefSummerDays(array[0]);
		int num = 0;
		string text = "";
		string[] array10 = array2;
		int num2 = 0;
		DataTable dataTable2;
		while (true)
		{
			if (num2 < array10.Length)
			{
				string text2 = array10[num2];
				DateTime dateTime3 = dateTime;
				DateTime dateTime4 = dateTime2;
				StringBuilder stringBuilder = new StringBuilder();
				if ("TAG" == text2 || "FB" == text2)
				{
					stringBuilder.Append("SELECT A.tbid, A.tagnm, A.un, A.sc, A.reg, B.en FROM DIAE_tag A,");
					stringBuilder.Append(" DIAE_un B WHERE A.un = B.unm");
					stringBuilder.AppendFormat(" AND A.tid = {0} AND A.kid='{1}'", array4[num], array[num]);
					dataTable2 = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
					if (dataTable2.Rows.Count == 0)
					{
						stringBuilder.Clear();
						stringBuilder.Append("SELECT B.tid, B.tbid, B.tagnm, B.un, B.sc, B.reg, C.en FROM DIAE_tag A,");
						stringBuilder.Append(" DIAE_tag B, DIAE_un c WHERE");
						stringBuilder.AppendFormat(" A.tid = {0} AND A.reg = B.tid AND A.kid='{1}'", array4[num], array[num]);
						stringBuilder.Append(" AND B.un = C.unm");
						dataTable2 = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
						if (dataTable2.Rows.Count == 0)
						{
							break;
						}
						array4[num] = dataTable2.Rows[0]["tid"].ToString().Trim();
					}
					DataRow dataRow = dataTable2.Rows[0];
					stringBuilder.Clear();
					string text3 = dataRow["tagnm"].ToString().Trim();
					string text4 = dataRow["un"].ToString().Trim();
					DateTime value = new DateTime(1970, 1, 1, 0, 0, 0);
					string[] array11 = new string[condModel.arrlen];
					string[] array12 = new string[condModel.arrlen];
					int num3 = 0;
					if (condModel.bHead)
					{
						DateTime dateTime5 = dateTime3;
						if (period == "M")
						{
							DateTime dateTime6 = new DateTime(dateTime5.Year, dateTime5.Month, 1).AddMonths(1);
							dateTime5 = ((condModel.bBody || condModel.bTail) ? dateTime6 : dateTime4);
						}
						else
						{
							DiaDbgUtil.ASRT(condition: false);
						}
						DateTime dateTime7 = dateTime3;
						double? num4 = null;
						while (dateTime7.CompareTo(dateTime5) < 0)
						{
							diaAM_EBillModel.CalBscFee(dateTime7, ctype);
							diaAM_EBillModel.SetTimeRange(dateTime7, dateTime7.AddDays(1.0).AddSeconds(-1.0));
							string filterExpression = string.Format("ts='{0}'", dateTime7.ToString("yyyy-MM-dd"));
							DataRow[] array13 = dataTable.Select(filterExpression);
							int dmode = 0;
							if (_CheckSaturday(dateTime7))
							{
								dmode = 1;
							}
							if (array13 != null && 1 == array13.Length)
							{
								dmode = _GetHolidayType(dateTime7, array13[0]);
							}
							string text5 = dateTime7.Month.ToString();
							if (1 == text5.Length)
							{
								text5 = "0" + text5;
							}
							string text6 = dateTime7.Day.ToString();
							if (1 == text6.Length)
							{
								text6 = "0" + text6;
							}
							bool bPdef = pdefSummerDays.IndexOf(text5 + "/" + text6) >= 0;
							diaAM_EBillModel.CalDay(array3[num], array4[num], dmode, bPdef, array7[num], bDmd: true);
							double? consums = diaAM_EBillModel.GetConsums();
							if (!num4.HasValue && consums.HasValue)
							{
								num4 = 0.0;
							}
							num4 += ((!consums.HasValue) ? 0.0 : consums.Value);
							consums = diaAM_EBillModel.GetCurFee();
							if (consums.HasValue)
							{
								diaAM_EBillModel.AddCurFee(_GetMultiplicator(text4) * consums.Value);
							}
							dateTime7 = dateTime7.AddDays(1.0);
						}
						string text7 = dateTime3.Subtract(value).TotalMilliseconds.ToString();
						double? bscFee = diaAM_EBillModel.GetBscFee();
						double num5 = 0.0;
						string text8 = ((!bscFee.HasValue) ? "null" : bscFee.ToString());
						if (text8 != "null")
						{
							num5 += bscFee.Value;
						}
						double? monCurFee = diaAM_EBillModel.GetMonCurFee();
						string text9 = ((!monCurFee.HasValue) ? "null" : monCurFee.ToString());
						if (text9 != "null")
						{
							num5 += monCurFee.Value;
						}
						string text10 = num5.ToString();
						array11[num3] = new StringBuilder().AppendFormat("{0},{1},{2},{3}", text7, text8, text9, text10).ToString();
						if ("M" == period)
						{
							DateTime time = new DateTime(dateTime3.Year, dateTime3.Month, 1);
							if (array9[num] == "Custom")
							{
								diaAM_EBillModel.SetPFt(array8[num]);
							}
							else
							{
								diaAM_EBillModel.GetMonthlyPFt(array[num], array3[num], array6[num], time);
							}
							diaAM_EBillModel.CalPenalty(dateTime5, ctype);
							array12[num3] = diaAM_EBillModel.GetDetailLog();
						}
						num3++;
						diaAM_EBillModel.Init();
						dateTime3 = dateTime5;
					}
					bool flag = false;
					while (condModel.bBody && dateTime3.CompareTo(dateTime4) < 0)
					{
						DateTime dateTime8 = dateTime3;
						switch (period)
						{
						default:
							DiaDbgUtil.ASRT(condition: false);
							break;
						case "M":
						{
							DateTime t = dateTime4.AddDays(-1.0).AddSeconds(1.0);
							int num6 = DateTime.Compare(dateTime8.AddMonths(1), t);
							if (num6 < 0)
							{
								dateTime8 = dateTime8.AddMonths(1);
							}
							flag = num6 >= 0;
							break;
						}
						case "BD":
							dateTime8 = dateTime8.AddDays(1.0);
							break;
						case "H":
							dateTime8 = dateTime8.AddMinutes(30.0);
							break;
						}
						if (flag)
						{
							break;
						}
						string text11 = dateTime3.Subtract(value).TotalMilliseconds.ToString();
						string text12 = "";
						string text13 = "";
						string text14 = "";
						string text15 = "";
						string text16 = "";
						switch (period)
						{
						default:
							DiaDbgUtil.ASRT(condition: false);
							break;
						case "M":
						{
							DateTime dateTime9 = dateTime3;
							DateTime value2 = dateTime3.AddMonths(1);
							double? num7 = null;
							while (dateTime9.CompareTo(value2) < 0)
							{
								diaAM_EBillModel.CalBscFee(dateTime9, ctype);
								diaAM_EBillModel.SetTimeRange(dateTime9, dateTime9.AddDays(1.0).AddSeconds(-1.0));
								int dmode3 = 0;
								string filterExpression3 = string.Format("ts='{0}'", dateTime9.ToString("yyyy-MM-dd"));
								DataRow[] array15 = dataTable.Select(filterExpression3);
								if (_CheckSaturday(dateTime9))
								{
									dmode3 = 1;
								}
								if (array15 != null && 1 == array15.Length)
								{
									dmode3 = _GetHolidayType(dateTime9, array15[0]);
								}
								string text19 = dateTime9.Month.ToString();
								if (1 == text19.Length)
								{
									text19 = "0" + text19;
								}
								string text20 = dateTime9.Day.ToString();
								if (1 == text20.Length)
								{
									text20 = "0" + text20;
								}
								bool bPdef3 = pdefSummerDays.IndexOf($"{text19}/{text20}") >= 0;
								diaAM_EBillModel.CalDay(array3[num], array4[num], dmode3, bPdef3, array7[num], bDmd: true);
								double? consums3 = diaAM_EBillModel.GetConsums();
								if (!num7.HasValue && consums3.HasValue)
								{
									num7 = 0.0;
								}
								if (consums3.HasValue)
								{
									num7 += consums3.Value;
								}
								consums3 = diaAM_EBillModel.GetCurFee();
								if (consums3.HasValue)
								{
									diaAM_EBillModel.AddCurFee(_GetMultiplicator(text4) * consums3.Value);
								}
								dateTime9 = dateTime9.AddDays(1.0);
							}
							double? bscFee2 = diaAM_EBillModel.GetBscFee();
							double num8 = 0.0;
							text15 = ((!bscFee2.HasValue) ? "null" : bscFee2.ToString());
							if (text15 != "null")
							{
								num8 += bscFee2.Value;
							}
							double? monCurFee2 = diaAM_EBillModel.GetMonCurFee();
							text16 = ((!monCurFee2.HasValue) ? "null" : monCurFee2.ToString());
							if (text16 != "null")
							{
								num8 += monCurFee2.Value;
							}
							text13 = num8.ToString();
							break;
						}
						case "BD":
						{
							diaAM_EBillModel.SetTimeRange(dateTime3, dateTime8);
							string text21 = dateTime3.Month.ToString();
							if (1 == text21.Length)
							{
								text21 = "0" + text21;
							}
							string text22 = dateTime3.Day.ToString();
							if (1 == text22.Length)
							{
								string text18 = "0" + text22;
							}
							bool bPdef4 = pdefSummerDays.IndexOf($"{text21}/{text22}") >= 0;
							int dmode4 = 0;
							string filterExpression4 = string.Format("ts='{0}'", dateTime3.ToString("yyyy-MM-dd"));
							DataRow[] array16 = dataTable.Select(filterExpression4);
							if (_CheckSaturday(dateTime3))
							{
								dmode4 = 1;
							}
							if (array16 != null && 1 == array16.Length)
							{
								dmode4 = _GetHolidayType(dateTime3, array16[0]);
							}
							diaAM_EBillModel.CalDay(array3[num], array4[num], dmode4, bPdef4, array7[num], bDmd: true);
							double? consums4 = diaAM_EBillModel.GetConsums();
							text12 = ((!consums4.HasValue) ? "null" : consums4.ToString());
							consums4 = diaAM_EBillModel.GetCurFee();
							text13 = ((!consums4.HasValue) ? "null" : (_GetMultiplicator(text4) * consums4).ToString());
							text14 = diaAM_EBillModel.GetColor();
							break;
						}
						case "H":
						{
							diaAM_EBillModel.SetTimeRange(dateTime3, dateTime8);
							string text17 = dateTime3.Month.ToString();
							if (1 == text17.Length)
							{
								text17 = "0" + text17;
							}
							string text18 = dateTime3.Day.ToString();
							if (1 == text18.Length)
							{
								text18 = "0" + text18;
							}
							bool bPdef2 = pdefSummerDays.IndexOf($"{text17}/{text18}") >= 0;
							int dmode2 = 0;
							string filterExpression2 = string.Format("ts='{0}'", dateTime3.ToString("yyyy-MM-dd"));
							DataRow[] array14 = dataTable.Select(filterExpression2);
							if (_CheckSaturday(dateTime3))
							{
								dmode2 = 1;
							}
							if (array14 != null && 1 == array14.Length)
							{
								dmode2 = _GetHolidayType(dateTime3, array14[0]);
							}
							diaAM_EBillModel.CalHour(array3[num], array4[num], dmode2, bPdef2);
							double? consums2 = diaAM_EBillModel.GetConsums();
							text12 = ((!consums2.HasValue) ? "null" : consums2.ToString());
							consums2 = diaAM_EBillModel.GetCurFee();
							text13 = ((!consums2.HasValue) ? "null" : (_GetMultiplicator(text4) * consums2).ToString());
							text14 = diaAM_EBillModel.GetColor();
							break;
						}
						}
						if ("H" == period)
						{
							array11[num3++] = new StringBuilder().AppendFormat("{0},{1},{2},{3}", text11, text12, text13, text14).ToString();
						}
						else if ("BD" == period)
						{
							array11[num3++] = new StringBuilder().AppendFormat("{0},{1},{2}", text11, text12, text13).ToString();
						}
						else if ("M" == period)
						{
							array11[num3] = new StringBuilder().AppendFormat("{0},{1},{2},{3}", text11, text15, text16, text13).ToString();
							DateTime time2 = new DateTime(dateTime3.Year, dateTime3.Month, 1);
							if (array9[num] == "Custom")
							{
								diaAM_EBillModel.SetPFt(array8[num]);
							}
							else
							{
								diaAM_EBillModel.GetMonthlyPFt(array[num], array3[num], array6[num], time2);
							}
							diaAM_EBillModel.CalPenalty(dateTime8, ctype);
							array12[num3] = diaAM_EBillModel.GetDetailLog();
							num3++;
							diaAM_EBillModel.Init();
						}
						else
						{
							DiaDbgUtil.ASRT(condition: false);
						}
						dateTime3 = dateTime8;
					}
					if (condModel.bTail)
					{
						double? num9 = null;
						DateTime dateTime10 = dateTime3;
						while (dateTime10.CompareTo(dateTime4) < 0)
						{
							diaAM_EBillModel.CalBscFee(dateTime10, ctype);
							diaAM_EBillModel.SetTimeRange(dateTime10, dateTime10.AddDays(1.0).AddSeconds(-1.0));
							string filterExpression5 = string.Format("ts='{0}'", dateTime10.ToString("yyyy-MM-dd"));
							DataRow[] array17 = dataTable.Select(filterExpression5);
							int dmode5 = 0;
							if (_CheckSaturday(dateTime10))
							{
								dmode5 = 1;
							}
							if (array17 != null && 1 == array17.Length)
							{
								dmode5 = _GetHolidayType(dateTime10, array17[0]);
							}
							string text23 = dateTime10.Month.ToString();
							string text24 = dateTime10.Day.ToString();
							if (1 == text23.Length)
							{
								text23 = "0" + text23;
							}
							if (1 == text24.Length)
							{
								text24 = "0" + text24;
							}
							bool bPdef5 = pdefSummerDays.IndexOf(text23 + "/" + text24) >= 0;
							diaAM_EBillModel.CalDay(array3[num], array4[num], dmode5, bPdef5, array7[num], bDmd: true);
							double? consums5 = diaAM_EBillModel.GetConsums();
							if (!num9.HasValue && consums5.HasValue)
							{
								num9 = 0.0;
							}
							num9 += ((!consums5.HasValue) ? 0.0 : consums5.Value);
							consums5 = diaAM_EBillModel.GetCurFee();
							if (consums5.HasValue)
							{
								diaAM_EBillModel.AddCurFee(_GetMultiplicator(text4) * consums5.Value);
							}
							dateTime10 = dateTime10.AddDays(1.0);
						}
						string text25 = dateTime3.Subtract(value).TotalMilliseconds.ToString();
						double? bscFee3 = diaAM_EBillModel.GetBscFee();
						double num10 = 0.0;
						string text26 = ((!bscFee3.HasValue) ? "null" : bscFee3.ToString());
						if (text26 != "null")
						{
							num10 += bscFee3.Value;
						}
						double? monCurFee3 = diaAM_EBillModel.GetMonCurFee();
						string text27 = ((!monCurFee3.HasValue) ? "null" : monCurFee3.ToString());
						if (text27 != "null")
						{
							num10 += monCurFee3.Value;
						}
						string text28 = num10.ToString();
						array11[num3] = new StringBuilder().AppendFormat("{0},{1},{2},{3}", text25, text26, text27, text28).ToString();
						if ("M" == period)
						{
							DateTime time3 = new DateTime(dateTime3.Year, dateTime3.Month, 1);
							if (array9[num] == "Custom")
							{
								diaAM_EBillModel.SetPFt(array8[num]);
							}
							else
							{
								diaAM_EBillModel.GetMonthlyPFt(array[num], array3[num], array6[num], time3);
							}
							diaAM_EBillModel.CalPenalty(dateTime10, ctype);
							array12[num3] = diaAM_EBillModel.GetDetailLog();
						}
						num3++;
						diaAM_EBillModel.Init();
						dateTime3 = dateTime10;
					}
					JObject val2 = new JObject();
					((JContainer)val2).Add((object)new JProperty("name", (object)$"{array5[num]}"));
					object[] array18 = array11;
					((JContainer)val2).Add((object)new JProperty("data", array18));
					((JContainer)val2).Add((object)new JProperty("un", (object)text4));
					((JContainer)val2).Add((object)new JProperty("currency", (object)"NTD"));
					((JContainer)val2).Add((object)new JProperty("title", (object)text3));
					array18 = array12;
					((JContainer)val2).Add((object)new JProperty("detail", array18));
					text = text + ((object)val2).ToString() + ",";
				}
				num++;
				num2++;
				continue;
			}
			if (text.Length > 0)
			{
				text = text.Remove(text.Length - 1);
			}
			_ = "{\"chartinfo\":[" + text + "]}";
			return "{\"chartinfo\":[" + text + "]}";
		}
		dataTable2.Dispose();
		return string.Empty;
	}

	private int _GetHolidayType(DateTime time, DataRow row)
	{
		if (time.DayOfWeek == DayOfWeek.Sunday)
		{
			return 2;
		}
		if (row["cm"].ToString().Trim().StartsWith("ND"))
		{
			return 2;
		}
		if ("TW" == row["cty"].ToString().Trim())
		{
			return 2;
		}
		return 1;
	}

	private bool _CheckSaturday(DateTime time)
	{
		if (time.DayOfWeek == DayOfWeek.Saturday)
		{
			return true;
		}
		return false;
	}

	public string GetDemandAnalysisByCondition(string stime, string etime, string prd, string kid, string tid, ref string subtitle, ref int contract_value)
	{
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Expected O, but got Unknown
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Expected O, but got Unknown
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Expected O, but got Unknown
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected O, but got Unknown
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Expected O, but got Unknown
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Expected O, but got Unknown
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Expected O, but got Unknown
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Expected O, but got Unknown
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Expected O, but got Unknown
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Expected O, but got Unknown
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Expected O, but got Unknown
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Expected O, but got Unknown
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Expected O, but got Unknown
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Expected O, but got Unknown
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Expected O, but got Unknown
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Expected O, but got Unknown
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Expected O, but got Unknown
		int num = new List<string>(new string[4] { "15m", "H", "D", "M" }).IndexOf(prd);
		if (-1 == num)
		{
			return "";
		}
		string[] array = new string[4] { "_h", "_d", "_m", "_y" };
		string text = "";
		string text2 = "yyyy-MM-dd HH:mm:ss";
		DateTime value = new DateTime(1970, 1, 1, 0, 0, 0);
		contract_value = Convert.ToInt32(GetDemandContractByTid(tid, kid));
		DateTime dateTime = Convert.ToDateTime(stime);
		DateTime value2 = Convert.ToDateTime(etime).AddDays(1.0);
		DateTime dateTime2 = dateTime;
		string format = "SELECT MAX(result) FROM DIAE_vwdata_h WHERE ts>='{2}' AND ts<'{3}' AND tid={0} AND kid='{1}'";
		format = string.Format(format, tid, kid, dateTime.ToString(text2), value2.ToString(text2));
		string data = ADODBInterface.GetData(_CONN_, format, out error);
		if (!string.IsNullOrEmpty(data))
		{
			subtitle = data;
			format = "SELECT ts FROM DIAE_vwdata_h WHERE ts>='{2}' AND ts<'{3}' AND tid={0} AND kid='{1}'";
			format += " AND result>={4}";
			format = string.Format(format, tid, kid, dateTime.ToString(text2), value2.ToString(text2), subtitle);
			data = ADODBInterface.GetData(_CONN_, format, out error);
			if (!string.IsNullOrEmpty(data))
			{
				subtitle = subtitle + "," + Convert.ToDateTime(data).ToString(text2);
			}
		}
		string text3 = "";
		while (dateTime2.CompareTo(value2) < 0)
		{
			switch (prd)
			{
			default:
				DiaDbgUtil.ASRT(condition: false);
				break;
			case "M":
				dateTime2 = dateTime2.AddMonths(1);
				break;
			case "D":
				dateTime2 = dateTime2.AddDays(1.0);
				break;
			case "H":
				dateTime2 = dateTime2.AddHours(1.0);
				break;
			case "15m":
				dateTime2 = dateTime2.AddMinutes(15.0);
				break;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("SELECT MAX(result) FROM DIAE_vwdata{0} WHERE ts>='{1}' AND ts<'{2}' AND tid={3} AND kid='{4}'", array[num], dateTime.ToString(text2), dateTime2.ToString(text2), tid, kid);
			string text4 = ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
			if (string.IsNullOrEmpty(text4))
			{
				text4 = "null";
			}
			text3 = text3 + "," + text4 + ";" + dateTime.ToString(text2);
			dateTime = dateTime2;
		}
		string[] array2 = text3.Substring(1).Split(',');
		string[] array3 = new string[array2.Length];
		int num2 = 0;
		string text5 = "";
		string text6 = "";
		string[] array4 = new string[2];
		string[] array5 = array2;
		for (int i = 0; i < array5.Length; i++)
		{
			string[] array6 = array5[i].Split(';');
			text5 = Convert.ToDateTime(array6[1]).Subtract(value).TotalMilliseconds.ToString();
			text6 = array6[0];
			array3[num2++] = text5 + "," + text6;
		}
		array4[0] = $"{array3[0].Substring(0, array3[0].IndexOf(','))},{contract_value}";
		array4[1] = $"{array3[num2 - 1].Substring(0, array3[num2 - 1].IndexOf(','))},{contract_value}";
		JObject val = new JObject();
		((JContainer)val).Add((object)new JProperty("name", (object)"Demand"));
		JObject obj = val;
		object[] array7 = array3;
		((JContainer)obj).Add((object)new JProperty("data", array7));
		((JContainer)val).Add((object)new JProperty("un", (object)"kW"));
		((JContainer)val).Add((object)new JProperty("title", (object)"Demand"));
		if (num2 > 48)
		{
			((JContainer)val).Add((object)new JProperty("marker", (object)"disable"));
		}
		((JContainer)val).Add((object)new JProperty("color", (object)"#FF0000"));
		((JContainer)val).Add((object)new JProperty("threshold", (object)contract_value));
		((JContainer)val).Add((object)new JProperty("negativecolor", (object)"#3333FF"));
		text = text + ((object)val).ToString() + ",";
		val = new JObject();
		((JContainer)val).Add((object)new JProperty("name", (object)"Contract"));
		JObject obj2 = val;
		array7 = array4;
		((JContainer)obj2).Add((object)new JProperty("data", array7));
		((JContainer)val).Add((object)new JProperty("un", (object)"kW"));
		((JContainer)val).Add((object)new JProperty("title", (object)"Contract"));
		((JContainer)val).Add((object)new JProperty("color", (object)"#FF3333"));
		((JContainer)val).Add((object)new JProperty("marker", (object)"disable"));
		((JContainer)val).Add((object)new JProperty("threshold", (object)0));
		((JContainer)val).Add((object)new JProperty("negativecolor", (object)"#3333FF"));
		text = text + ((object)val).ToString() + ",";
		string text7 = $"\"contract_value\":{contract_value},\"subtitle\":\"{subtitle}\"";
		if (text.Length > 0)
		{
			text = text.Remove(text.Length - 1);
		}
		_ = "{\"chartinfo\":[" + text + "]}";
		return "{\"chartinfo\":[" + text + "], " + text7 + "}";
	}

	public string GetDemandContractByTid(string tid, string kid)
	{
		string text = "SELECT A.contract FROM DIAE_hierarchy A, DIAE_tag B WHERE B.tid = {0}";
		text += " AND B.kid = '{1}' AND A.kid = B.kid AND A.hier_id = B.hier_id";
		string data = ADODBInterface.GetData(_CONN_, string.Format(text, tid, kid), out error);
		if (data.Trim().Length != 0)
		{
			return data;
		}
		return "0";
	}

	public string GetTableNameByTid(string tid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("SELECT tnm FROM {0} INNER JOIN {1} ON {2}.tbid={3}.tbid WHERE tid={4}", "DIAE_tl", "DIAE_tag", "DIAE_tl", "DIAE_tag", tid);
		return ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
	}

	public DataTable GetBiiTypeList(string lang = "", string kid = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT b.bii_id, a.kid, a.nm, b.name, b.name as type FROM DIAE_hasp a, DIAE_bii b WHERE a.kid=b.kid");
		if (kid.Trim().Length > 0)
		{
			stringBuilder.AppendFormat(" AND b.kid='{0}'", kid);
		}
		stringBuilder.AppendFormat(" AND b.bii_type=0 ORDER BY b.bii_id");
		return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
	}

	public bool IsBiiItemExisted(List<string> list)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (DiaDbgUtil.ASRT_RETURN(2 == list.Count || 4 == list.Count, "wrong para count"))
		{
			return false;
		}
		IEnumerable<DIAE_bii> enumerable = null;
		DynamicParameters val = new DynamicParameters();
		val.Add("kid", (object)list[0], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("name", (object)list[1], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		if (list.Count() == 2)
		{
			val.Add("bii_type", (object)"0", (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		else
		{
			val.Add("bii_type", (object)"1", (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			string text = " SELECT * FROM DIAE_bii WHERE kid = @kid  AND name=@name  AND bii_type=@bii_type";
			if (4 == list.Count)
			{
				val.Add("unit", (object)list[2], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val.Add("v_append", (object)list[3], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text += " AND unit=@unit AND v_append=@v_append ";
			}
			enumerable = SqlMapper.Query<DIAE_bii>((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
		}
		if (enumerable != null)
		{
			if (enumerable.Count() <= 0)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public DataTable GetBiiItemList(string language)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT a.nm,b.bii_id,b.kid,b.bii_type, c.name AS 'Type',");
		stringBuilder.Append(" b.name,b.unit,b.v_append");
		stringBuilder.Append(" FROM DIAE_hasp a, DIAE_bii b, DIAE_bii c WHERE a.kid=b.kid");
		stringBuilder.Append(" AND b.bii_type<>0 AND c.bii_type = 0 AND b.bii_type = c.bii_id");
		stringBuilder.Append(" AND a.del='0' ORDER BY b.bii_type");
		return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
	}

	public DataTable GetBiiItemsByType(string kid, string bii_type = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT bii_id AS tid,name,unit,v_append");
		stringBuilder.AppendFormat(" FROM DIAE_bii WHERE kid='{0}'", kid);
		stringBuilder.AppendFormat(" AND bii_type={0}", (bii_type.Trim().Length == 0) ? "0" : bii_type);
		return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
	}

	public double GetBiiValue(string kid, string bii_id)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT bs_value FROM DIAE_BII WHERE");
		stringBuilder.AppendFormat(" kid='{0}' AND bii_type={1} ", kid, bii_id);
		string data = ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
		if (data.Trim().Length == 0)
		{
			return 0.0;
		}
		return double.Parse(data);
	}

	public DataTable GetBiiById(int id)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT * FROM DIAE_BII WHERE");
		stringBuilder.AppendFormat(" bii_id={0} ", id);
		return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
	}

	public void InsertFtyItem(List<string> list)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (DiaDbgUtil.ASRT_RETURN(2 == list.Count || 5 == list.Count))
		{
			return;
		}
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		StringBuilder stringBuilder = new StringBuilder();
		string text = "bii_type,kid,name";
		if (5 == list.Count)
		{
			text += ",unit,v_append";
		}
		stringBuilder.AppendFormat("INSERT INTO DIAE_bii({0})", text);
		string text2 = "@bii_type,@kid,@name";
		if (2 == list.Count)
		{
			text2 = "@bii_type,@kid,@name";
			val.Add("bii_type", (object)"0", (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("kid", (object)list[0], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("name", (object)list[1], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		else
		{
			text2 += ",@unit,@v_append ";
			val.Add("bii_type", (object)list[4], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("kid", (object)list[0], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("name", (object)list[1], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("unit", (object)list[2], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("v_append", (object)list[3], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		stringBuilder.AppendFormat(" VALUES({0})", text2);
		SqlMapper.Execute((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public void UpdateFtyItem(List<string> list)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (DiaDbgUtil.ASRT_RETURN(3 == list.Count || 5 == list.Count))
		{
			return;
		}
		DynamicParameters val = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UPDATE DIAE_bii SET name=@name");
		val.Add("name", (object)list[1], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		if (5 == list.Count)
		{
			stringBuilder.Append(",unit=@unit,v_append=@v_append");
			val.Add("unit", (object)list[2], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("v_append", (object)list[3], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		}
		_ = list.Count;
		stringBuilder.Append(" WHERE bii_id=@bii_id AND kid=@kid ");
		val.Add("bii_id", (object)list[list.Count - 1], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)list[0], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		SqlMapper.Execute((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public void DeleteFtyItem(string kid, string bii_id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		val.Add("bii_id", (object)bii_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "DELETE DIAE_bii WHERE bii_id = @bii_id  AND kid =@kid ";
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public DataTable GetDmdAlarmList(string hiers = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT a.kid, a.nm, b.ds_value, b.hier_id FROM DIAE_hasp a,");
		stringBuilder.Append(" DIAE_demand_setting b WHERE b.ds_type = 2 AND a.kid = b.kid");
		if (hiers.Trim().Length > 0)
		{
			stringBuilder.AppendFormat(" AND b.hier_id in ({0})", hiers);
		}
		stringBuilder.Append(" AND b.del='0' ORDER BY b.kid");
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		DataTable dataTable2 = new DataTable
		{
			Columns = 
			{
				{
					"kid",
					typeof(string)
				},
				{
					"name",
					typeof(string)
				},
				{
					"hier_id",
					typeof(short)
				},
				{
					"hiernm",
					typeof(string)
				},
				{
					"warn_lv1",
					typeof(double)
				},
				{
					"warn_lv2",
					typeof(double)
				},
				{
					"warn_lv3",
					typeof(double)
				},
				{
					"warn_lv4",
					typeof(double)
				},
				{
					"warn_lv5",
					typeof(double)
				}
			}
		};
		foreach (DataRow row in dataTable.Rows)
		{
			string text = row["ds_value"].ToString();
			string[] array = new Regex(";").Split(text);
			if (!DiaDbgUtil.ASRT_CONTINUE(text.Trim().Length > 0 && 5 == array.Length))
			{
				DataRow dataRow2 = dataTable2.NewRow();
				dataRow2[0] = row["kid"].ToString();
				dataRow2[1] = row["nm"].ToString();
				dataRow2[2] = ((!DBNull.Value.Equals(row["hier_id"])) ? short.Parse(row["hier_id"].ToString()) : 0);
				dataRow2[3] = GetHierTxtById(row["hier_id"].ToString());
				dataRow2[4] = double.Parse(array[0]);
				dataRow2[5] = double.Parse(array[1]);
				dataRow2[6] = double.Parse(array[2]);
				dataRow2[7] = double.Parse(array[3]);
				dataRow2[8] = double.Parse(array[4]);
				dataTable2.Rows.Add(dataRow2);
			}
		}
		return dataTable2;
	}

	public void DeleteDmdSetting(string kid, int type, short hier_id = 0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UPDATE DIAE_demand_setting SET del='1', ts = CURRENT_TIMESTAMP WHERE");
		stringBuilder.AppendFormat(" kid = '{0}' AND ds_type = {1} AND hier_id={2} AND del='0'", kid, type, hier_id);
		ADODBInterface.ExcuteSQL(_CONN_, stringBuilder.ToString(), out error);
	}

	public void UpdateDmdSetting(string kid, string value, int type, short hier_id = 0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("UPDATE DIAE_demand_setting SET ds_value = '{0}',", value);
		stringBuilder.AppendFormat(" ts = CURRENT_TIMESTAMP WHERE kid='{0}' AND ds_type={1} AND hier_id={2}", kid, type, hier_id);
		stringBuilder.Append(" AND del='0'");
		ADODBInterface.ExcuteSQL(_CONN_, stringBuilder.ToString(), out error);
	}

	public void InsertDmdSetting(string kid, string value, int type, short hier_id = 0)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("INSERT INTO DIAE_demand_setting(ds_value,ds_type,ts,kid,hier_id)");
		stringBuilder.Append(" VALUES(@ds_value,@ds_type,CURRENT_TIMESTAMP,@kid,@hier_id)");
		DynamicParameters val = new DynamicParameters();
		val.Add("ds_value", (object)value, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("ds_type", (object)type, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("hier_id", (object)hier_id, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlMapper.Execute((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public string GetUnitByTag(string kid, int tid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		string text = "";
		val.Add("tid", (object)tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("kid", (object)kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text2 = "SELECT * FROM DIAE_tag WHERE tid = @tid AND kid=@kid AND del='0'";
		return SqlMapper.Query<DIAE_shifttagMapModel>((IDbConnection)sqlConnection, text2, (object)val, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault().un;
	}

	public string GetDemandData(string period, string kid, string tid)
	{
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected O, but got Unknown
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected O, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected O, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected O, but got Unknown
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Expected O, but got Unknown
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected O, but got Unknown
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Expected O, but got Unknown
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Expected O, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected O, but got Unknown
		if (DiaDbgUtil.ASRT_RETURN("L15M" == period || "L1H" == period))
		{
			return "";
		}
		string s = DataHandlerDBCommon._GetPMTValue("RCI", DaoConst.KidValue);
		int result = 0;
		int.TryParse(s, out result);
		int num = result / 60;
		DateTime currentTime = DataHandlerDBCommon.GetCurrentTime();
		DateTime dateTime = new DateTime(currentTime.Year, currentTime.Month, currentTime.Day, currentTime.Hour, currentTime.Minute, 0);
		dateTime = dateTime.AddMinutes(-(dateTime.Minute % num + 1));
		DateTime dateTime2 = (("L15M" == period) ? dateTime.AddMinutes(-14.0) : dateTime.AddMinutes(-59.0));
		string text = "yyyy-MM-dd HH:mm:ss";
		string text2 = "SELECT result, ts FROM DIAE_vwdata_h WHERE tid={0} AND kid='{1}'";
		text2 += " AND ts BETWEEN '{2}' AND '{3}' ORDER BY ts";
		text2 = string.Format(text2, tid, kid, dateTime2.ToString(text), dateTime.ToString(text));
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, text2, out error);
		string[] array = new string[("L15M" == period) ? (15 / num + 1) : (60 / num + 1)];
		int num2 = 0;
		DateTime value = new DateTime(1970, 1, 1, 0, 0, 0);
		_ = dataTable?.Rows.Count;
		DateTime dttmp = dateTime2;
		while (dttmp.CompareTo(dateTime) <= 0)
		{
			string text3 = dttmp.Subtract(value).TotalMilliseconds.ToString();
			string text4 = "null";
			EnumerableRowCollection<DataRow> enumerableRowCollection = from row in dataTable.AsEnumerable()
				where row.Field<DateTime>("ts") == dttmp
				select row;
			if (enumerableRowCollection.Count() > 0)
			{
				foreach (DataRow item in enumerableRowCollection)
				{
					text4 = item["result"].ToString();
				}
			}
			array[num2++] = text3 + "," + text4;
			dttmp = dttmp.AddMinutes(num);
		}
		JObject val = new JObject();
		((JContainer)val).Add((object)new JProperty("name", (object)"Demand"));
		object[] array2 = array;
		((JContainer)val).Add((object)new JProperty("data", array2));
		((JContainer)val).Add((object)new JProperty("un", (object)"kW"));
		((JContainer)val).Add((object)new JProperty("title", (object)"Demand"));
		((JContainer)val).Add((object)new JProperty("marker", (object)"disable"));
		((JContainer)val).Add((object)new JProperty("threshold", (object)GetDemandContractByTid(tid, kid)));
		((JContainer)val).Add((object)new JProperty("color", (object)"#FF0000"));
		((JContainer)val).Add((object)new JProperty("negativecolor", (object)"#3333FF"));
		return "{\"chartinfo\":[" + ((object)val).ToString() + "]}";
	}

	public DataTable GetPredictDmddByTime(int tid, string kid, DateTime time)
	{
		string text = "SELECT TOP 1 result, ts FROM DIAE_vwrlt WHERE tid={0}";
		text += " AND kid='{1}' AND ts>='{2}'";
		text = string.Format(text, tid, kid, time.ToString("yyyy-MM-dd HH:mm:00"));
		return ADODBInterface.OpenDataTable(_CONN_, text, out error);
	}

	public DataTable GetLatestDmddByTime(string tid, string kid, DateTime time)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("SELECT TOP 1 result, ts FROM DIAE_vwrlt WHERE tid = {0}", tid);
		stringBuilder.AppendFormat(" AND kid ='{0}' AND ts>='{1}' ORDER BY ts DESC", kid, time.ToString("yyyy-MM-dd HH:mm:00"));
		return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
	}

	public string GetCurrentKid()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT kid FROM DIAE_hasp WHERE sn IN");
		stringBuilder.Append(" (SELECT MIN(sn) FROM DIAE_hasp WHERE del='0')");
		return ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
	}

	public int GetTagNoByCondition(string kid, string eid, string name)
	{
		string text = "SELECT tid FROM DIAE_tag WHERE kid='{0}' AND eid={1} AND tagnm='{2}'";
		text += " AND del='0'";
		string data = ADODBInterface.GetData(_CONN_, string.Format(text, kid, eid, name), out error);
		if (DiaDbgUtil.ASRT_RETURN(data.Trim().Length > 0))
		{
			return 0;
		}
		return int.Parse(data);
	}

	public DataTable GetHolidaysByRange(string kid, string start, string end, string eid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string arg = "1";
		stringBuilder.AppendFormat(" SELECT id_cld FROM  DIAE_hierarchy WHERE  hier_id in (SELECT hier_id FROM DIAE_pg WHERE pgid IN(SELECT pgid FROM DIAE_eq WHERE eid={0}))", eid);
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		if (dataTable.Rows.Count > 0)
		{
			arg = dataTable.Rows[0]["id_cld"].ToString();
		}
		stringBuilder.Clear();
		stringBuilder.AppendFormat("SELECT ts, cm, cty FROM DIAE_hd WHERE kid = '{0}'", kid);
		stringBuilder.AppendFormat(" AND ts BETWEEN '{0}' AND '{1}' AND id_cld= {2} ORDER BY ts", start, end, arg);
		return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
	}

	public DataTable GetHolidaysByRangeByHierId(string kid, string start, string end, string hierId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string arg = "1";
		stringBuilder.AppendFormat(" SELECT id_cld FROM  DIAE_hierarchy WHERE  hier_id ={0}", hierId);
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		if (dataTable.Rows.Count > 0)
		{
			arg = dataTable.Rows[0]["id_cld"].ToString();
		}
		stringBuilder.Clear();
		stringBuilder.AppendFormat("SELECT ts, cm, cty FROM DIAE_hd WHERE kid = '{0}'", kid);
		stringBuilder.AppendFormat(" AND ts BETWEEN '{0}' AND '{1}' AND id_cld= {2} ORDER BY ts", start, end, arg);
		return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
	}

	public List<string> GetPdefSummerDays(string kid)
	{
		string text = "SELECT vl FROM DIAE_pmt WHERE kid = '{0}' AND pnm = 'SummerDateFlex'";
		text += " AND del='0'";
		string data = ADODBInterface.GetData(_CONN_, string.Format(text, kid), out error);
		List<string> list = new List<string>();
		if (data.Trim().Length == 0)
		{
			return list;
		}
		string[] array = data.Split(',');
		if (DiaDbgUtil.ASRT_RETURN(array.Length >= 1))
		{
			return list;
		}
		string[] array2 = array;
		foreach (string item in array2)
		{
			list.Add(item);
		}
		return list;
	}

	public DataTable GetDmdSettingByType(string kid, int type, short hier_id = 0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT ds_value FROM DIAE_demand_setting");
		stringBuilder.AppendFormat(" WHERE kid = '{0}' AND ds_type = {1} AND del='0'", kid, type);
		stringBuilder.AppendFormat(" AND hier_id={0}", hier_id);
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		if (dataTable != null && dataTable.Rows.Count != 0)
		{
			return dataTable;
		}
		return null;
	}

	public DataTable GetDmdMappingByAction(int action, string kid = "", short hier_id = 0)
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("kid", typeof(string));
		dataTable.Columns.Add("control_tag", typeof(int));
		dataTable.Columns.Add("seq", typeof(int));
		dataTable.Columns.Add("nm", typeof(string));
		dataTable.Columns.Add("eqnm", typeof(string));
		dataTable.Columns.Add("hier_id", typeof(short));
		dataTable.Columns.Add("hiernm", typeof(string));
		dataTable.Columns.Add("tagnm", typeof(string));
		dataTable.Columns.Add("alarm_value", typeof(double));
		dataTable.Columns.Add("interval", typeof(int));
		dataTable.Columns.Add("control_enable", typeof(string));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT A.kid, A.control_tag, A.seq, D.nm, C.eqnm, A.hier_id,");
		stringBuilder.Append(" B.tagnm, A.alarm_value, A.interval,");
		stringBuilder.Append(" A.control_enable FROM DIAE_demand_mapping A, DIAE_tag B, DIAE_eq C,");
		stringBuilder.AppendFormat(" DIAE_hasp D WHERE A.action_type = {0}", action);
		if (kid.Trim().Length > 0)
		{
			stringBuilder.AppendFormat(" AND A.kid='{0}'", kid);
		}
		stringBuilder.AppendFormat(" AND A.hier_id = {0}", hier_id);
		stringBuilder.Append(" AND A.del='0' AND A.control_tag=B.tid AND B.eid=C.eid AND A.kid=D.kid");
		stringBuilder.Append(" ORDER BY A.seq, A.alarm_value desc");
		foreach (DataRow row in ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error).Rows)
		{
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2[0] = row["kid"].ToString();
			dataRow2[1] = int.Parse(row["control_tag"].ToString());
			dataRow2[2] = int.Parse(row["seq"].ToString());
			dataRow2[3] = row["nm"].ToString();
			dataRow2[4] = row["eqnm"].ToString();
			dataRow2[5] = short.Parse(row["hier_id"].ToString());
			dataRow2[6] = GetHierTxtById(row["hier_id"].ToString());
			dataRow2[7] = row["tagnm"].ToString();
			dataRow2[8] = double.Parse(row["alarm_value"].ToString());
			dataRow2[9] = int.Parse(row["interval"].ToString());
			dataRow2[10] = row["control_enable"].ToString();
			dataTable.Rows.Add(dataRow2);
		}
		return dataTable;
	}

	public void InsertDmdMapping(List<string> list)
	{
		if (!DiaDbgUtil.ASRT_RETURN(7 == list.Count))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT MAX(seq) FROM DIAE_demand_mapping WHERE");
			stringBuilder.AppendFormat(" kid='{0}' AND hier_id={1} AND action_type={2} AND del='0'", list[0], list[1], list[4]);
			string data = ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
			int num = ((data.Length == 0) ? 1 : (int.Parse(data) + 1));
			string text = "kid,seq,control_tag,alarm_value,action_type,ts,interval,control_enable";
			text += ",hier_id";
			stringBuilder.Clear();
			stringBuilder.AppendFormat("INSERT INTO DIAE_demand_mapping({0})", text);
			stringBuilder.AppendFormat(" VALUES(N'{0}',{1},{2},{3},N'{4}',CURRENT_TIMESTAMP,{5},{6},{7})", list[0], num, list[2], list[3], list[4], list[5], list[6], list[1]);
			ADODBInterface.ExcuteSQL(_CONN_, stringBuilder.ToString(), out error);
		}
	}

	public void UpdateDmdMapping(List<string> list)
	{
		if (!DiaDbgUtil.ASRT_RETURN(7 == list.Count))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("UPDATE DIAE_demand_mapping SET alarm_value={0}, interval={1},", list[3], list[5]);
			stringBuilder.AppendFormat(" control_enable={0}, ts=CURRENT_TIMESTAMP WHERE kid='{1}'", list[6], list[0]);
			stringBuilder.AppendFormat(" AND control_tag={0} AND action_type={1} AND del='0'", list[2], list[4]);
			stringBuilder.AppendFormat(" AND hier_id={0}", list[1]);
			ADODBInterface.ExcuteSQL(_CONN_, stringBuilder.ToString(), out error);
		}
	}

	public void UpdateDmdMappingSeq(List<string> klist, List<string> tlist, int type, short hid)
	{
		if (!DiaDbgUtil.ASRT_RETURN(klist.Count == tlist.Count))
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < klist.Count; i++)
			{
				stringBuilder.AppendFormat("UPDATE DIAE_demand_mapping SET seq={0},ts=CURRENT_TIMESTAMP", i + 1);
				stringBuilder.AppendFormat(" WHERE kid='{0}' AND control_tag={1} AND action_type={2}", klist[i], tlist[i], type);
				stringBuilder.AppendFormat(" AND hier_id={0} AND del='0';", hid);
			}
			ADODB.ExcuteCmds(_MSCONN_, stringBuilder);
		}
	}

	public void DeleteDmdMapping(List<string> list)
	{
		if (!DiaDbgUtil.ASRT_RETURN(4 == list.Count))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE DIAE_demand_mapping SET del='1', ts=CURRENT_TIMESTAMP");
			stringBuilder.AppendFormat(" WHERE kid = '{0}' AND control_tag = {1} ", list[0], list[1]);
			stringBuilder.AppendFormat(" AND action_type={0} AND hier_id={1} AND del='0'", list[2], list[3]);
			ADODBInterface.ExcuteSQL(_CONN_, stringBuilder.ToString(), out error);
		}
	}

	public string GetNameByInfo(string type, string kid, string eid, string tid = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = type.ToLower();
		if ("tag" != text && "fb" != text)
		{
			return "";
		}
		stringBuilder.AppendFormat("SELECT cm FROM DIAE_tag WHERE kid = '{0}'", kid);
		stringBuilder.AppendFormat(" AND eid = {0} AND tid = {1} AND del='0'", eid, tid);
		return ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
	}

	public DataTable GetFavListbyId(string ftid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("SELECT ftid, ftl, fnm FROM DIAE_ft WHERE  ftid = '{0}'", ftid);
		return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
	}

	public IEnumerable<DIAE_ftv2MapModel> GetFavList(string unm, string pgid, string ftid = "")
	{
		return new DIAE_ftSQLRepository().GetCollection(unm, "", pgid, "", ftid);
	}

	public int GetFavId(List<string> list)
	{
		if (DiaDbgUtil.ASRT_RETURN(4 == list.Count))
		{
			return -1;
		}
		IEnumerable<DIAE_ftv2MapModel> collection = new DIAE_ftSQLRepository().GetCollection(list[1], list[2], list[3], list[0], "");
		int result = -1;
		if (collection != null)
		{
			result = ((collection.Count() == 0) ? (-1) : ((DIAE_ft)collection.FirstOrDefault()).ftid);
		}
		return result;
	}

	public void InsertFav(List<string> list)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		if (DiaDbgUtil.ASRT_RETURN(5 == list.Count))
		{
			return;
		}
		DynamicParameters val = new DynamicParameters();
		val.Add("kid", (object)list[0], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("unm", (object)list[1], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("ftl", (object)list[2], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("fnm", (object)list[3], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("pgid", (object)list[4], (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("ts", (object)DateTime.Now, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("INSERT INTO DIAE_ft(kid,unm,ftl,fnm,pgid,ts)values(@kid,@unm,@ftl,@fnm,@pgid,@ts)");
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		SqlMapper.Execute((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public void UpdateFav(int ftid, string ftl, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		val.Add("ftid", (object)ftid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("ftl", (object)ftl, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val.Add("fnm", (object)name, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "UPDATE DIAE_ft SET ftl=@ftl,fnm=@fnm WHERE ftid = @ftid";
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public void DeleteFav(int ftid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DynamicParameters val = new DynamicParameters();
		val.Add("ftid", (object)ftid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "DELETE DIAE_ft WHERE ftid = @ftid";
		SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
	}

	public DataTable GenFavView(List<string> cols, string[] favs)
	{
		bool condition = false;
		if (6 == favs[0].Split(':').Length + 1)
		{
			condition = true;
		}
		else if (cols.Count == favs[0].Split(':').Length + 1)
		{
			condition = true;
		}
		if (1 == favs.Length && favs[0].Trim().Length == 0)
		{
			return new DataTable();
		}
		if (DiaDbgUtil.ASRT_RETURN(condition))
		{
			return new DataTable();
		}
		DataTable dataTable = new DataTable();
		foreach (string col in cols)
		{
			dataTable.Columns.Add(col);
		}
		for (int i = 0; i < favs.Length; i++)
		{
			string[] array = favs[i].Split(':');
			string text = array[cols.IndexOf("machine")];
			string format = "SELECT nm FROM DIAE_hasp WHERE kid = '{0}' AND del='0'";
			DataRow dataRow = dataTable.NewRow();
			dataRow["machine"] = ADODBInterface.GetData(_CONN_, string.Format(format, text), out error);
			string text2 = (string)(dataRow["kind"] = array[cols.IndexOf("kind")].ToLower());
			string text4 = array[cols.IndexOf("name")];
			string text5 = array[cols.IndexOf("tag")];
			string text6 = ((cols.IndexOf("dmdtag") <= -1) ? "0" : ((cols.Count > favs[0].Split(':').Length + 1) ? "0" : array[cols.IndexOf("dmdtag") - 1]));
			text6 = ((text6 == "") ? "0" : text6);
			StringBuilder stringBuilder = new StringBuilder();
			DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(text6), text);
			if (cols.IndexOf("dmdtag") > -1)
			{
				dataRow["dmdtag"] = ((val.Tag_id != 0) ? $"{val.Tag_Name} ({val.Tag_Unit})" : "");
			}
			string text7 = "";
			text7 = ((cols.IndexOf("pftp") <= -1) ? "" : ((cols.Count > favs[0].Split(':').Length + 1) ? "" : array[cols.IndexOf("pftp") - 1]));
			if (cols.IndexOf("custpf") > -1 && cols.Count <= favs[0].Split(':').Length + 1)
			{
				_ = array[cols.IndexOf("custpf") - 1];
			}
			if ("tag" == text2)
			{
				stringBuilder.Clear();
				stringBuilder.Append("SELECT A.eqnm, B.hier_id FROM DIAE_eq A, DIAE_pg B");
				stringBuilder.AppendFormat(" WHERE A.kid='{0}' AND A.kid=B.kid AND A.eid={1}", text, text4);
				stringBuilder.Append(" AND A.pgid=B.pgid AND A.del='0' AND B.del='0'");
				DataTable dataTable2 = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
				if (dataTable2.Rows.Count > 0)
				{
					DataRow dataRow2 = dataTable2.Rows[0];
					dataRow["hierarchy"] = GetHierTxtById(dataRow2["hier_id"].ToString());
					dataRow["name"] = dataTable2.Rows[0]["eqnm"];
				}
				else
				{
					dataRow["hierarchy"] = "";
					dataRow["name"] = "";
				}
				stringBuilder.Clear();
				stringBuilder.Append("SELECT tagnm, un FROM DIAE_tag WHERE");
				stringBuilder.AppendFormat(" kid='{0}' AND tid={1} AND del='0'", text, text5);
				dataTable2 = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
				if (dataTable2.Rows.Count > 0)
				{
					DataRow dataRow3 = dataTable2.Rows[0];
					dataRow["tag"] = string.Format("{0} ({1})", dataRow3["tagnm"], dataRow3["un"]);
				}
				else
				{
					dataRow["tag"] = "";
				}
			}
			else if ("fb" == text2)
			{
				stringBuilder.Clear();
				stringBuilder.Append("SELECT tagnm, un, hier_id FROM DIAE_tag WHERE");
				stringBuilder.AppendFormat(" kid='{0}' AND tid={1} AND del='0'", text, text5);
				DataTable dataTable3 = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
				if (dataTable3.Rows.Count > 0)
				{
					DataRow dataRow4 = dataTable3.Rows[0];
					dataRow["hierarchy"] = GetHierTxtById(dataRow4["hier_id"].ToString());
					dataRow["tag"] = string.Format("{0} ({1})", dataRow4["tagnm"].ToString(), dataRow4["un"].ToString());
				}
				else
				{
					dataRow["hierarchy"] = "";
					dataRow["tag"] = "";
				}
				dataRow["name"] = "";
			}
			else if ("hier" == text2)
			{
				dataRow["hierarchy"] = GetHierTxtById(text5);
				dataRow["name"] = "";
				dataRow["tag"] = GetEgyTxtById(text4);
			}
			else
			{
				DiaDbgUtil.ASRT(condition: false);
				dataRow["name"] = "";
				dataRow["hierarchy"] = "";
				dataRow["tag"] = "";
				dataRow["dmdtag"] = "";
			}
			List<string> list = new List<string>();
			list.Add("kind");
			list.Add("name");
			list.Add("tag");
			list.Add("machine");
			list.Add("hierarchy");
			list.Add("dmdtag");
			foreach (string col2 in cols)
			{
				if (-1 == list.IndexOf(col2) && ("tag" == text2 || "fb" == text2) && col2 == "pf")
				{
					if (text7 == "Custom")
					{
						dataRow[col2] = "1";
						continue;
					}
					format = "SELECT tagnm FROM DIAE_tag WHERE kid='{0}' AND eid={1}";
					format += " AND tid={2} AND del='0'";
					dataRow[col2] = ADODBInterface.GetData(_CONN_, string.Format(format, text, text4, (array[cols.IndexOf(col2)] == "") ? "0" : array[cols.IndexOf(col2)]), out error);
				}
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	public DataTable GetEqListByHid(string hid, string kid, string tp = "")
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		if (hid.Trim().Length != 0 && kid.Trim().Length != 0)
		{
			short result = 0;
			if (!short.TryParse(hid, out result))
			{
				return new DataTable();
			}
			string[] array = DaoConst.specialCharactors.Split(',');
			bool flag = false;
			string[] array2 = array;
			foreach (string value in array2)
			{
				if (tp.Contains(value))
				{
					flag = true;
				}
			}
			if (flag)
			{
				return new DataTable();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT eid,eqnm,kid From DIAE_eq WHERE 1=1 AND tp NOT IN ('ICS','Router')");
			if (tp.Trim().Length > 0)
			{
				stringBuilder.AppendFormat(" AND tp='{0}'", tp);
			}
			DIAE_hierarchyQbeModel val = new DIAE_hierarchyQbeModel
			{
				hier_id = result,
				OrderBy = "name"
			};
			int pTotal = 0;
			IList<short> values = (from a in DIAE_hierarchySQLRepository.GetHierTreeList1(DIAE_hierarchySQLRepository.GetCollectionby(val, out pTotal).ToList())
				select a.hier_id).ToList();
			string format = " AND pgid IN (SELECT pgid FROM DIAE_pg WHERE tp='cfg' AND hier_id IN ({0}))";
			stringBuilder.AppendFormat(format, string.Join(",", values));
			stringBuilder.Append(" AND del='0' AND search='1' ORDER BY eqnm");
			return ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		}
		return new DataTable();
	}

	public short GetHierIdByTid(string tid, string kid, bool bSource = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("SELECT tp, reg, hier_id FROM DIAE_tag WHERE tid = {0}", tid);
		stringBuilder.AppendFormat(" AND kid='{0}' AND del='0'", kid);
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		if (DiaDbgUtil.ASRT_RETURN(1 == dataTable.Rows.Count))
		{
			return 0;
		}
		DataRow dataRow = dataTable.Rows[0];
		List<string> list = new List<string>(new string[3] { "DEMAND", "SCRIPT", "VISUAL" });
		string item = dataRow["tp"].ToString().ToUpper();
		if (-1 != list.IndexOf(item))
		{
			string text = dataRow["reg"].ToString().Split(';')[0];
			if (text.Trim().Length == 0)
			{
				DiaDbgUtil.ASRT(condition: false);
				text = "0";
			}
			stringBuilder.Clear();
			if (bSource)
			{
				stringBuilder.AppendFormat("SELECT C.hier_id FROM DIAE_tag A, DIAE_eq B, DIAE_pg C");
				stringBuilder.AppendFormat(" WHERE A.tid={0} AND A.kid='{1}' AND A.eid=B.eid", text, kid);
				stringBuilder.Append(" AND B.pgid=C.pgid AND A.kid=B.kid AND A.del='0'");
				stringBuilder.Append(" AND B.del='0' AND C.del='0'");
				string data = ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
				if (data.Trim().Length == 0)
				{
					return 0;
				}
				return short.Parse(data);
			}
			return short.Parse(dataRow["hier_id"].ToString());
		}
		stringBuilder.Clear();
		stringBuilder.AppendFormat("SELECT hier_id FROM DIAE_tag A, DIAE_eq B, DIAE_pg C");
		stringBuilder.AppendFormat(" WHERE A.tid={0} AND A.kid='{1}'", tid, kid);
		stringBuilder.Append(" AND B.pgid=C.pgid AND A.eid=B.eid AND A.kid=B.kid");
		stringBuilder.Append(" AND A.del='0' AND B.del='0' AND C.del='0'");
		string text2 = ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
		if (text2.Trim().Length == 0)
		{
			text2 = "0";
		}
		return short.Parse(text2);
	}

	public string GetHierTxtById(string hier_id)
	{
		List<string> list = new List<string>();
		string text = hier_id;
		do
		{
			string text2 = _GetParentByHierId(text);
			if ("0" != text.Trim())
			{
				list.Insert(0, _GetNameByHierId(text));
			}
			text = text2;
		}
		while (text.Trim().Length != 0);
		return string.Join("\\", list.ToArray());
	}

	public string GetEgyTxtById(string egy_id)
	{
		List<string> list = new List<string>();
		string text = egy_id;
		do
		{
			string text2 = _GetParentByEgyId(text);
			if ("0" != text.Trim())
			{
				list.Insert(0, _GetNameByEgyId(text));
			}
			text = text2;
		}
		while (text.Trim().Length != 0);
		return string.Join("\\", list.ToArray());
	}

	private string _GetParentByHierId(string hier_id)
	{
		string pSql = "SELECT parent FROM DIAE_hierarchy WHERE hier_id = " + hier_id;
		return ADODBInterface.GetData(_CONN_, pSql, out error);
	}

	private string _GetParentByEgyId(string egy_id)
	{
		string pSql = "SELECT parent FROM DIAE_energytype WHERE egy_id = " + egy_id;
		return ADODBInterface.GetData(_CONN_, pSql, out error);
	}

	private string _GetNameByHierId(string hier_id)
	{
		string pSql = "SELECT name FROM DIAE_hierarchy WHERE hier_id = " + hier_id;
		return ADODBInterface.GetData(_CONN_, pSql, out error);
	}

	private string _GetNameByEgyId(string egy_id)
	{
		string pSql = "SELECT name FROM DIAE_energytype WHERE egy_id = " + egy_id;
		return ADODBInterface.GetData(_CONN_, pSql, out error);
	}
}
