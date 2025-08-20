using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DiaConst;

internal class QueryResult
{
	private static string error = "";

	protected readonly string _BodySQL_ = "SELECT ROUND(result,{0}) AS result FROM DIAE_vwdata{1} WHERE kid='{2}'\r\n            AND tid={3} AND ts BETWEEN '{4}' AND '{5}' ORDER BY ts";

	protected readonly string _BodySQL_1 = "SELECT ROUND(result,{0}) AS result ,ts FROM DIAE_vwdata{1} WHERE  tid={2} AND ts BETWEEN '{3}' AND '{4}'";

	protected readonly string _BodySQL_2 = "SELECT ROUND(result*{6},{0}) AS result,count(*) as cnum FROM DIAE_vwdata{1} WHERE kid='{2}'\r\n            AND tid={3} AND ts BETWEEN '{4}' AND '{5}' ";

	protected readonly string _BodySQL_3 = "SELECT ROUND(result*{6},{0}) AS result,ts FROM DIAE_vwdata{1} WHERE kid='{2}'\r\n            AND tid={3} AND ts BETWEEN '{4}' AND '{5}' ORDER BY ts";

	protected readonly string _BodySQL_4 = "SELECT ROUND({0}*{6},{1}) AS result FROM DIAE_vwdata{2} WHERE tid={3} AND ts BETWEEN '{4}' AND '{5}' ORDER BY ts";

	protected readonly string _BodySQL_5 = "SELECT ROUND(result*{6},{0}) AS result,1 as cnum, ts FROM DIAE_vwdata{1} WHERE kid='{2}'\r\n            AND tid={3} AND ts BETWEEN '{4}' AND '{5}' and isnull(result,'')<>'' ";

	protected readonly string _BodySQL_6 = "SELECT ROUND({0}*{6},{1}) AS result,count(*) as cnum FROM DIAE_vwdata{2} WHERE tid={3} AND ts BETWEEN '{4}' AND '{5}' and isnull(result,'')<>''";

	protected readonly string _CONN_ = DaoConst.ConnString;

	protected static readonly string _connString = DaoConst.ConnString;

	protected readonly string _Default_ = "{}";

	protected readonly string _HeadOrTailSQL_ = "SELECT ROUND({0}(result),{1}) AS result FROM DIAE_vwdata{2} WHERE kid='{3}'\r\n            AND tid={4} AND ts BETWEEN '{5}' AND '{6}'";

	protected readonly string _HeadOrTailSQL_1 = "SELECT ROUND({0}(result),{1}) AS result FROM DIAE_vwdata{2} WHERE tid={3} AND ts BETWEEN '{4}' AND '{5}'";

	protected readonly string _HeadOrTailSQL_2 = "SELECT ROUND({0},{1}) AS result FROM DIAE_vwdata{2} WHERE tid={3} AND ts BETWEEN '{4}' AND '{5}'";

	protected readonly string _HeadOrTailSQL_3 = "SELECT ROUND({0}(result)*{7},{1}) AS result ,count(*) as cnum FROM DIAE_vwdata{2} WHERE kid='{3}'\r\n            AND tid={4} AND ts BETWEEN '{5}' AND '{6}' and isnull(result,'')<>'' ";

	protected readonly string _HeadOrTailSQL_4 = "SELECT ROUND({0}*{6},{1}) AS result,count(*) as cnum FROM DIAE_vwdata{2} WHERE tid={3} AND ts BETWEEN '{4}' AND '{5}'";

	protected readonly string _HeadOrTailSQL_5 = "SELECT ROUND({0}(result)*{7},{1}) AS result FROM DIAE_vwdata{2} WHERE kid='{3}'\r\n            AND tid={4} AND ts BETWEEN '{5}' AND '{6}'";

	protected readonly string _HeadOrTailSQL_6 = "SELECT ROUND({0}*{6},{1}) AS result FROM DIAE_vwdata{2} WHERE tid={3} AND ts BETWEEN '{4}' AND '{5}'";

	protected readonly string[] _TBLTYPES_ = new string[6] { "", "_h", "_d", "_m", "_w", "_y" };

	private DiaQryCondObj _qobj;

	private int _idx;

	private int _itvl = DiaCommUtil.GetSaveDataItvl();

	protected DiaQryCondObj Qobj => _qobj;

	protected int Idx => _idx;

	protected int Itvl => _itvl;

	protected QueryResult()
	{
	}

	public QueryResult(DiaQryCondObj qobj)
	{
		_qobj = qobj;
	}

	public virtual string GetJsonInfo()
	{
		return _Default_;
	}

	public void SetIndex(int idx)
	{
		_idx = idx;
	}

	protected double _GetDeviation(DiaQryCondObj qobj, string prec, bool bHead)
	{
		DateTime stime = (bHead ? qobj.StartTime : qobj.EndTime);
		DateTime etime = new DateTime(stime.Year, stime.Month, stime.Day);
		bool flag = false;
		string text = "_h";
		switch (qobj.Dtype)
		{
		default:
			flag = true;
			break;
		case "Q":
			if (!bHead)
			{
				stime = stime.AddSeconds(1.0);
			}
			etime = etime.AddDays(1.0).AddSeconds(-1.0);
			new List<int>(new int[4] { 1, 4, 7, 10 });
			flag = stime.Hour == 0 && stime.Minute == 0 && stime.Second == 0;
			break;
		case "M":
			if (!bHead)
			{
				stime = stime.AddSeconds(1.0);
			}
			etime = etime.AddDays(1.0).AddSeconds(-1.0);
			flag = stime.Hour == 0 && stime.Minute == 0 && stime.Second == 0;
			break;
		case "W":
			if (!bHead)
			{
				stime = stime.AddSeconds(1.0);
			}
			etime = etime.AddHours(stime.Hour + 1).AddSeconds(-1.0);
			_ = etime.DayOfWeek;
			flag = stime.Hour == 0 && stime.Minute == 0 && stime.Second == 0;
			break;
		case "D":
			if (!bHead)
			{
				stime = stime.AddSeconds(1.0);
			}
			etime = etime.AddHours(stime.Hour + 1).AddSeconds(-1.0);
			flag = stime.Minute == 0 && stime.Second == 0;
			break;
		case "MT":
		case "HR":
			flag = true;
			break;
		}
		if (flag)
		{
			return 0.0;
		}
		decimal num = 1m;
		if (Qobj.EccList.Count > 0)
		{
			num = DIAE_carbonSQLRepository.getDetailbyTime(stime, etime, Qobj.EccList[Idx]).FirstOrDefault().Value;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "yyyy-MM-dd HH:mm:ss";
		stringBuilder.AppendFormat(_HeadOrTailSQL_3, "SUM", prec, text, qobj.KidList[Idx], qobj.TagList[Idx], stime.ToString(text2), etime.ToString(text2), num);
		string data = ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
		if (data.Trim().Length == 0)
		{
			return 0.0;
		}
		return (double)(bHead ? 1 : (-1)) * double.Parse(data);
	}
}
