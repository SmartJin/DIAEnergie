using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web;
using Lib.Domain.MapModels;

public class DiaCommUtil
{
	private const int _DEFAULT_SAVE_ITVL = 60;

	private const string _PMT_KEY_SAVE_ITVL = "RCI";

	public static string DoDecode(string pwd)
	{
		if (DiaDbgUtil.ASRT_RETURN(pwd.ToString().Length > 4))
		{
			return "";
		}
		if (DiaDbgUtil.ASRT_RETURN(pwd.Length >= 5))
		{
			return "";
		}
		List<int> list = new List<int>();
		list.Add(0);
		list.Add(2);
		if (5 == pwd.Length)
		{
			list.Add(3);
			list.Add(4);
		}
		else if (6 == pwd.Length)
		{
			list.Add(4);
			list.Add(5);
		}
		else
		{
			list.Add(4);
			list.Add(6);
		}
		List<string> list2 = new List<string>();
		char[] array = pwd.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (list.IndexOf(i) == -1)
			{
				list2.Add(array[i].ToString());
			}
		}
		return string.Join("", list2.ToArray());
	}

	public static int GetHoursBtwnDate(DateTime start, DateTime end)
	{
		if (DiaDbgUtil.ASRT_RETURN(DateTime.Compare(start, end) <= 0))
		{
			return -1;
		}
		if (start.Date == end.Date && start.Hour == end.Hour)
		{
			return 0;
		}
		int num = DateTime.Compare(start.AddMinutes(1.0), end);
		if (end.Hour == start.Hour + 1 && num == 0)
		{
			return 2;
		}
		int num2 = 1;
		start = new DateTime(start.Year, start.Month, start.Day, start.Hour, 0, 0);
		start = start.AddHours(1.0);
		while (DateTime.Compare(start, end) < 0 && DateTime.Compare(start.AddHours(1.0), end) <= 0)
		{
			start = start.AddHours(1.0);
			num2++;
		}
		if ((int)(end - start).TotalHours >= 0)
		{
			num2++;
		}
		return num2;
	}

	public static int GetDaysBtwnDate(DateTime start, DateTime end)
	{
		if (DiaDbgUtil.ASRT_RETURN(DateTime.Compare(start, end) <= 0))
		{
			return -1;
		}
		if (start.Date == end.Date)
		{
			return 0;
		}
		int num = DateTime.Compare(start.AddDays(1.0), end);
		if (end.Day == start.Day + 1 && num == 0)
		{
			return 2;
		}
		int num2 = 1;
		start = new DateTime(start.Year, start.Month, start.Day);
		start = start.AddDays(1.0);
		while (DateTime.Compare(start, end) < 0 && DateTime.Compare(start.AddDays(1.0), end) <= 0)
		{
			start = start.AddDays(1.0);
			num2++;
		}
		if ((int)(end - start).TotalDays >= 0)
		{
			num2++;
		}
		return num2;
	}

	public static int GetWeekNumByDate(DateTime ts)
	{
		if (DiaDbgUtil.ASRT_RETURN(condition: true))
		{
			return -1;
		}
		DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
		return currentInfo.Calendar.GetWeekOfYear(ts, currentInfo.CalendarWeekRule, currentInfo.FirstDayOfWeek);
	}

	public static int GetWeeksBtwnDate(DateTime start, DateTime end)
	{
		if (DiaDbgUtil.ASRT_RETURN(DateTime.Compare(start, end) <= 0))
		{
			return -1;
		}
		int weekNumByDate = GetWeekNumByDate(start);
		int weekNumByDate2 = GetWeekNumByDate(end);
		if (start.Year == end.Year && weekNumByDate == weekNumByDate2)
		{
			return 0;
		}
		if (GetDaysBtwnDate(start, end) <= 7 && weekNumByDate == weekNumByDate2 && 1 == weekNumByDate2 && start.Year + 1 == end.Year)
		{
			return 0;
		}
		int num = DateTime.Compare(start.AddDays(1.0), end);
		if (weekNumByDate2 == weekNumByDate + 1 && num == 0)
		{
			return 2;
		}
		int num2 = 1;
		start = start.AddDays((double)(7 - start.DayOfWeek));
		while (DateTime.Compare(start, end) < 0 && DateTime.Compare(start.AddDays(7.0), end) <= 0)
		{
			start = start.AddDays(7.0);
			num2++;
		}
		if ((int)(end - start).TotalDays >= 0)
		{
			num2++;
		}
		return num2;
	}

	public static int GetMonthsBtwnDate(DateTime start, DateTime end)
	{
		if (DiaDbgUtil.ASRT_RETURN(DateTime.Compare(start, end) <= 0))
		{
			return -1;
		}
		if (start.Year == end.Year && start.Month == end.Month)
		{
			return 0;
		}
		int num = DateTime.Compare(start.AddDays(1.0), end);
		if (end.Month == start.Month + 1 && num == 0)
		{
			return 2;
		}
		int num2 = 1;
		start = new DateTime(start.Year, start.Month, 1);
		start = start.AddMonths(1);
		while (DateTime.Compare(start, end) < 0 && DateTime.Compare(start.AddMonths(1), end) <= 0)
		{
			start = start.AddMonths(1);
			num2++;
		}
		if ((int)(end - start).TotalDays >= 0)
		{
			num2++;
		}
		return num2;
	}

	public static int GetQtrsBtwnDate(DateTime start, DateTime end)
	{
		if (DiaDbgUtil.ASRT_RETURN(DateTime.Compare(start, end) <= 0))
		{
			return -1;
		}
		int num = (start.Month - 1) / 3;
		int num2 = (end.Month - 1) / 3;
		if (start.Year == end.Year && num == num2)
		{
			return 0;
		}
		int num3 = DateTime.Compare(start.AddDays(1.0), end);
		if (num2 == num + 1 && num3 == 0)
		{
			return 2;
		}
		int num4 = 1;
		start = new DateTime(start.Year, num * 3 + 1, 1);
		start = start.AddMonths(3);
		while (DateTime.Compare(start, end) < 0 && DateTime.Compare(start.AddMonths(3), end) <= 0)
		{
			start = start.AddMonths(3);
			num4++;
		}
		if ((int)(end - start).TotalDays >= 0)
		{
			num4++;
		}
		return num4;
	}

	public static int GetSaveDataItvl()
	{
		string text = DataHandlerDBCommon._GetPMTValue("RCI", DataHandlerDBCommon.GetDeviceID());
		if (text.Trim().Length == 0)
		{
			return 60;
		}
		if (!int.TryParse(text, out var result))
		{
			return 60;
		}
		return result;
	}

	public static string GetTypeByTagEn(string en)
	{
		string result = "SUM";
		if (DiaDbgUtil.ASRT_RETURN(en.Trim().Length > 0))
		{
			return result;
		}
		result = (from a in DataHandlerCommon.GetUNType()
			where a.tp == en.Trim()
			select a.tpid).FirstOrDefault();
		return result.ToUpper();
	}

	public string GetRandomRbgaColorString()
	{
		Random random = new Random();
		KnownColor[] array = (KnownColor[])Enum.GetValues(typeof(KnownColor));
		Color color = Color.FromKnownColor(array[random.Next(array.Length)]);
		string text = $"rgba({color.R}, {color.G}, {color.B}, {color.A})";
		Common.writeLog(MethodBase.GetCurrentMethod().Name, text);
		return text;
	}

	public static string GetCookie(string type)
	{
		return HttpContext.Current.Request.Cookies[type].Value ?? "";
	}

	public static void SetLanguageInCookie(string lang)
	{
		HttpCookie cookie = new HttpCookie("_lang")
		{
			Value = lang,
			Path = "/;SameSite=Lax",
			Expires = DateTime.Now.AddDays(90.0)
		};
		HttpContext.Current.Response.Cookies.Add(cookie);
		DataHandlerCommon.SetCulture(lang, out var pError);
		if (pError.Trim().Length > 0)
		{
			throw new Exception(MethodBase.GetCurrentMethod().Name + " Error !");
		}
	}
}
