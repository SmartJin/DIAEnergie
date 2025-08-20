using System;
using System.Text;
using Lib.Domain;
using Newtonsoft.Json.Linq;

public class Dia_UtilRate
{
	public static string _GetURData(string kid, string pid, string hid)
	{
		string result = "[]";
		string text = "";
		string text2 = "";
		string text3 = "";
		string eccid = "";
		dynamic val = "";
		DIAE_ud byHid = DIAE_udSQLRepository.GetByHid(hid);
		if (byHid == null)
		{
			return result;
		}
		try
		{
			text = byHid.html;
			text2 = byHid.tid;
			text3 = byHid.udtp;
			val = JObject.Parse(text);
			if (text3 == "")
			{
				return result;
			}
			string text4 = val.dtype;
			string chk = val.chk;
			string[] array = ((text2.IndexOf(';') != -1) ? text2.Split(';') : new string[1] { text2 });
			string[] array2 = ((text3.IndexOf(';') != -1) ? text3.Split(';') : new string[1] { text3 });
			DateTime[] array3 = _GetURDate(text4, chk);
			string sdt = array3[0].ToString("yyyy-MM-dd HH:mm:00");
			string edt = array3[1].ToString("yyyy-MM-dd HH:mm:00");
			if (text4 == "D")
			{
				text4 = "H";
			}
			if (text4 == "W" || text4 == "M")
			{
				text4 = "D";
			}
			if (text4 == "Q" || text4 == "Y")
			{
				text4 = "M";
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				IHICT_History iHICT_History = new HICT_Tag(int.Parse(array[i]), kid);
				if (array2[i] == "LOOP")
				{
					iHICT_History = new HICT_Loop(array[i], kid, eccid);
				}
				stringBuilder.Append(iHICT_History._GetData(sdt, edt, text4));
				if (i != array.Length - 1)
				{
					stringBuilder.Append(',');
				}
			}
			return "[" + stringBuilder.ToString() + "]";
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static DateTime[] _GetURDate(string dtype, string chk)
	{
		DateTime[] array = new DateTime[2];
		DateTime dateTime = DateTime.Now;
		DateTime dateTime2 = DateTime.Now;
		int num = 0;
		bool flag = "Y" == chk;
		DateTime now = DateTime.Now;
		switch (dtype)
		{
		case "D":
			if (flag)
			{
				dateTime = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				dateTime2 = dateTime.AddDays(1.0).AddSeconds(-1.0);
			}
			else
			{
				dateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0).AddDays(-1.0);
				dateTime2 = dateTime.AddDays(1.0).AddSeconds(-1.0);
			}
			break;
		case "PW":
			num = (int)(now.DayOfWeek - 1);
			if (flag)
			{
				now = now.AddDays(-num).AddDays(-7.0);
				dateTime = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				dateTime2 = dateTime.AddDays(7.0).AddSeconds(-1.0);
			}
			else
			{
				dateTime2 = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
				dateTime = dateTime2.AddDays(-7.0);
				dateTime2 = dateTime2.AddSeconds(-1.0);
			}
			break;
		case "PY":
			if (flag)
			{
				dateTime = new DateTime(now.Year, 1, 1, 0, 0, 0);
				dateTime2 = new DateTime(now.Year, now.Month, 1, 0, 0, 0).AddSeconds(-1.0);
			}
			else
			{
				dateTime2 = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				dateTime = dateTime2.AddYears(-1);
				dateTime2 = dateTime2.AddSeconds(-1.0);
			}
			break;
		case "W":
			num = (int)(now.DayOfWeek - 0);
			if (flag)
			{
				now = now.AddDays(-num);
				dateTime = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				dateTime2 = dateTime.AddDays(7.0).AddSeconds(-1.0);
			}
			else
			{
				dateTime2 = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
				dateTime = dateTime2.AddDays(-7.0);
				dateTime2 = dateTime2.AddSeconds(-1.0);
			}
			break;
		case "M":
			if (flag)
			{
				dateTime = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				dateTime2 = dateTime.AddMonths(1).AddSeconds(-1.0);
			}
			else
			{
				dateTime2 = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
				dateTime = dateTime2.AddMonths(-1);
				dateTime2 = dateTime2.AddSeconds(-1.0);
			}
			break;
		case "Y":
			if (flag)
			{
				dateTime = new DateTime(now.Year, 1, 1, 0, 0, 0);
				dateTime2 = dateTime.AddYears(1).AddSeconds(-1.0);
			}
			else
			{
				dateTime2 = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				dateTime = dateTime2.AddYears(-1);
				dateTime2 = dateTime2.AddSeconds(-1.0);
			}
			break;
		case "Q":
			num = (now.Month + 2) / 3 * 3 - 2;
			if (flag)
			{
				now = new DateTime(now.Year, num, 1, 0, 0, 0);
				dateTime = now;
				dateTime2 = dateTime.AddMonths(3).AddSeconds(-1.0);
			}
			else
			{
				dateTime2 = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				dateTime = dateTime2.AddMonths(-3);
				dateTime2 = dateTime2.AddDays(1.0).AddSeconds(-1.0);
			}
			break;
		}
		array[0] = dateTime;
		array[1] = dateTime2;
		return array;
	}
}
