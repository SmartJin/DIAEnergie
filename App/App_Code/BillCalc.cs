using System;
using System.Data;
using System.Linq;
using DiaConst;
using Electricity;
using Lib.Domain.MapModels;
using Newtonsoft.Json;

public class BillCalc
{
	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private static string vKID = DaoConst.KidValue;

	private static string error = "";

	private static string _GetHoliday(string _sdate, string _edate)
	{
		string text = "";
		string text2 = "";
		text2 = ((!(vDBType == "MSSQL")) ? "TO_CHAR(ts,'yyyy/MM/dd')" : "format(ts,'yyyy/MM/dd')");
		string pSql = "SELECT " + text2 + "  as ts FROM DIAE_hd WHERE kid=" + Common._Addquotation(vKID) + " AND cty='TW' AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 00:00:00");
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, pSql, out error);
		if (dataTable.Rows.Count > 0)
		{
			for (int i = 0; i <= dataTable.Rows.Count - 1; i++)
			{
				text = ((i != 0) ? (text + "," + Common._Addquotation(dataTable.Rows[i]["ts"].ToString())) : Common._Addquotation(dataTable.Rows[i]["ts"].ToString()));
			}
		}
		return text;
	}

	private static double _GetPFt(string _tid, string _table, string _eid, string _tagnm, string _sdate, string _edate, string _Source)
	{
		double result = 0.0;
		string pSql = "";
		string text = " AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 23:59:59");
		if (!(_Source == "FB"))
		{
			if (_Source == "Tag")
			{
				pSql = "SELECT avg(result) as total FROM " + _table + "_h WHERE coalesce(result,0) not in (0,1)  and tid=" + _tid + text;
			}
		}
		else
		{
			pSql = "SELECT sum(opt) as total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text;
		}
		double.TryParse(ADODBInterface.GetData(vConnStr, pSql, out error), out result);
		return result;
	}

	private static double _GetKVARH(string _tid, string _table, string _eid, string _tagnm, string _sdate, string _edate, string _Source)
	{
		double result = 0.0;
		string pSql = "";
		string text = " AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 23:59:59");
		if (!(_Source == "FB"))
		{
			if (_Source == "Tag")
			{
				pSql = "SELECT avg(result) as total FROM " + _table + "_h WHERE tid=" + _tid + text;
			}
		}
		else
		{
			pSql = "SELECT sum(opt) as total FROM DIAE_fbst WHERE fid=" + _tid + text;
		}
		double.TryParse(ADODBInterface.GetData(vConnStr, pSql, out error), out result);
		return result;
	}

	private static double _GetKWH_7OffPeak(string _tid, string _table, string _eid, string _tagnm, string _sdate, string _edate, string _stime, string _etime, string _Source, string weektype)
	{
		double result = 0.0;
		string pSql = "";
		string text = _GetHoliday(_sdate, _edate);
		string text2 = "";
		string text3 = "";
		string text4 = " AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 23:59:59");
		if (vDBType == "MSSQL")
		{
			text2 = "format(ts,'HH:mm:ss') BETWEEN " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
			text3 = "DATEPART(dw, ts ) in(" + weektype + ")";
			if (text != "")
			{
				_ = " AND format(ts,'yyyy/MM/dd') in (" + text + ") ";
			}
		}
		else
		{
			text2 = "TO_CHAR(ts, 'HH24:MI:SS') BETWEEN " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
			text3 = "EXTRACT(dow FROM ts ) in(" + weektype + ")";
			if (text != "")
			{
				_ = " AND TO_CHAR(ts,'yyyy/MM/dd') in (" + text + ") ";
			}
		}
		if (!(_Source == "FB"))
		{
			if (_Source == "Tag")
			{
				pSql = "SELECT SUM(result) AS total FROM " + _table + "_h WHERE tid=" + _tid + text4 + " AND " + text2 + " AND " + text3;
			}
		}
		else
		{
			pSql = "SELECT SUM(opt) AS total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text4 + " AND " + text2 + " AND " + text3;
		}
		double.TryParse(ADODBInterface.GetData(vConnStr, pSql, out error), out result);
		return result;
	}

	private static double _GetKWH_OffPeak(string _tid, string _table, string _eid, string _tagnm, string _sdate, string _edate, string _stime, string _etime, string _Source, string weektype)
	{
		double result = 0.0;
		string pSql = "";
		_GetHoliday(_sdate, _edate);
		string text = "";
		string text2 = "";
		string text3 = " AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 23:59:59");
		if (vDBType == "MSSQL")
		{
			text = "format(ts, 'HH:mm:ss') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
			text2 = "datepart(dw , ts ) in(" + weektype + ")";
		}
		else
		{
			text = "TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
			text2 = "EXTRACT(dow FROM ts ) in(" + weektype + ")";
		}
		if (!(_Source == "FB"))
		{
			if (_Source == "Tag")
			{
				pSql = "SELECT SUM(result) AS total FROM " + _table + "_h WHERE tid=" + _tid + text3 + " AND " + text + " AND " + text2;
			}
		}
		else
		{
			pSql = "SELECT SUM(opt) AS total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text3 + " AND " + text + " AND " + text2;
		}
		double.TryParse(ADODBInterface.GetData(vConnStr, pSql, out error), out result);
		return result;
	}

	private static double _GetKWH6(string _tid, string _table, string _eid, string _tagnm, string _sdate, string _edate, string _stime, string _etime, string _Source)
	{
		double result = 0.0;
		string pSql = "";
		string text = "";
		string text2 = "";
		string text3 = " AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 23:59:59");
		if (vDBType == "MSSQL")
		{
			text = "format(ts, 'HH:mm:ss') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
			text2 = "datepart(dw , ts ) =6";
		}
		else
		{
			text = "TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
			text2 = "EXTRACT(dow FROM ts ) =6";
		}
		if (!(_Source == "FB"))
		{
			if (_Source == "Tag")
			{
				pSql = "SELECT sum(result) as total FROM " + _table + "_h WHERE tid=" + _tid + text3 + " AND " + text + " AND " + text2;
			}
		}
		else
		{
			pSql = "SELECT sum(opt) as total FROM DIAE_fbst WHERE fid=" + _tid + text3 + " AND " + text + " AND " + text2;
		}
		double.TryParse(ADODBInterface.GetData(vConnStr, pSql, out error), out result);
		return result;
	}

	private static double _GetKWH(string _tid, string _table, string _eid, string _tagnm, string _sdate, string _edate, string _stime, string _etime, string _Source)
	{
		double result = 0.0;
		string pSql = "";
		string text = "";
		string text2 = "";
		string text3 = " AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 23:59:59");
		if (vDBType == "MSSQL")
		{
			text = "format(ts, 'HH:mm:ss') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
			text2 = "DATEPART(dw,ts) in(2,3,4,5,6)";
		}
		else
		{
			text = "TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
			text2 = "EXTRACT(dow FROM ts ) in (1,2,3,4,5)";
		}
		if (!(_Source == "FB"))
		{
			if (_Source == "Tag")
			{
				pSql = "select sum(result) as total From  " + _table + "_h  where tid =" + _tid + text3 + " AND " + text + " AND " + text2;
			}
		}
		else
		{
			pSql = "SELECT sum(opt) as total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text3 + " AND " + text + " AND " + text2;
		}
		double.TryParse(ADODBInterface.GetData(vConnStr, pSql, out error), out result);
		return result;
	}

	private static double _GetKWH_Assign(string _tid, string _table, string _eid, string _tagnm, string _sdate, string _edate, string _stime, string _etime, string _Source)
	{
		double result = 0.0;
		string pSql = "";
		string text = DataHandlerDBCommon._GetPMTValue("SummerDateFlex", vKID);
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = " AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 23:59:59");
		if (vDBType == "MSSQL")
		{
			text2 = "format(TS,'MM/dd')";
			text3 = "datepart(dw , ts ) in (2,3,4,5,6)";
			text4 = "format(ts, 'HH:mm:ss') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
		}
		else
		{
			text2 = "TO_CHAR(TS,'MM/dd')";
			text3 = "EXTRACT(dow FROM ts ) in (1,2,3,4,5)";
			text4 = "TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
		}
		string text6 = ((text == "") ? " AND 1=1" : (" AND " + text2 + " IN('" + text.Replace(",", "','") + "')"));
		if (!(_Source == "FB"))
		{
			if (_Source == "Tag")
			{
				pSql = "SELECT sum(result) as total FROM " + _table + "_h WHERE tid=" + _tid + text5 + " AND " + text4 + " AND " + text3 + text6;
			}
		}
		else
		{
			pSql = "SELECT sum(opt) as total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + " AND " + text4 + " AND " + text3 + text6;
		}
		double.TryParse(ADODBInterface.GetData(vConnStr, pSql, out error), out result);
		return result;
	}

	private static double _GetKWH_NotAssign(string _tid, string _table, string _eid, string _tagnm, string _sdate, string _edate, string _stime, string _etime, string _Source)
	{
		double result = 0.0;
		string pSql = "";
		string text = DataHandlerDBCommon._GetPMTValue("SummerDateFlex", vKID);
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = " AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 23:59:59");
		if (vDBType == "MSSQL")
		{
			text2 = "format(TS,'MM/dd')";
			text3 = "datepart(dw , ts ) in (2,3,4,5,6)";
			text4 = "format(ts, 'HH:mm:ss') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
		}
		else
		{
			text2 = "TO_CHAR(TS,'MM/dd')";
			text3 = "EXTRACT(dow FROM ts ) in (1,2,3,4,5)";
			text4 = "TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(_stime + ":00") + " AND " + Common._Addquotation(_etime + ":00");
		}
		string text6 = ((text == "") ? " AND 1=1" : (" AND " + text2 + " NOT IN(" + Common._Addquotation(text.Replace(",", "','")) + ")"));
		if (!(_Source == "FB"))
		{
			if (_Source == "Tag")
			{
				pSql = "SELECT sum(result) as total FROM " + _table + "_h WHERE tid=" + _tid + text5 + " AND " + text4 + " AND " + text3 + text6;
			}
		}
		else
		{
			pSql = "SELECT sum(opt) as total FROM DIAE_fbst WHERE fid=" + _tid + text5 + " AND " + text4 + " AND " + text3 + text6;
		}
		double.TryParse(ADODBInterface.GetData(vConnStr, pSql, out error), out result);
		return result;
	}

	private static BillDemandModel _GetDemandInfo(string _tid, string _table, string _eid, string _tagnm, string _sdate, string _edate, string _Source, string subtype)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		BillDemandModel val = new BillDemandModel();
		string text = "";
		string text2 = "";
		string text3 = "";
		double num = 0.0;
		double num2 = 0.0;
		string peakDemandDate = "";
		double num3 = 0.0;
		double num4 = 0.0;
		string offPeakDemandDate = "";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		string text4 = "";
		string text5 = " AND ts BETWEEN " + Common._Addquotation(_sdate + " 00:00:00") + " AND " + Common._Addquotation(_edate + " 23:59:59");
		switch (subtype)
		{
		case "3":
			text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%Summer15_2Peak%' AND kid=" + Common._Addquotation(vKID);
			dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable.Rows.Count > 0)
			{
				for (int m = 0; m <= dataTable.Rows.Count - 1; m++)
				{
					if (dataTable.Rows[m]["vl"].ToString().Split('~').Length != 2)
					{
						continue;
					}
					text2 = dataTable.Rows[m]["vl"].ToString().Split('~')[0];
					text3 = dataTable.Rows[m]["vl"].ToString().Split('~')[1];
					text4 = ((!(vDBType != "MSSQL")) ? (" AND format(ts, 'HH:mm:ss') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")) : (" AND TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")));
					if (!(_Source == "Tag"))
					{
						if (_Source == "FB")
						{
							text = "SELECT MAX(opt) as total,ts FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4;
							text = text + " GROUP BY ts HAVING MAX(opt) =(SELECT MAX(opt) AS total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + ")";
						}
					}
					else
					{
						text = "SELECT MAX(result) AS total ,ts  FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL ";
						text = text + " GROUP BY ts HAVING MAX(result ) =(SELECT MAX(COALESCE(result) AS total   FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL)";
					}
					dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
					if (dataTable2.Rows.Count > 0)
					{
						string text10 = dataTable2.Rows[0]["ts"].ToString();
						num = Convert.ToDouble(dataTable2.Rows[0]["total"].ToString());
						if (num > num2)
						{
							num2 = num;
						}
						peakDemandDate = text10;
					}
				}
			}
			val.PeakDemandKW = num2;
			val.PeakDemandDate = peakDemandDate;
			text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
			dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable.Rows.Count > 0)
			{
				for (int n = 0; n <= dataTable.Rows.Count - 1; n++)
				{
					if (dataTable.Rows[n]["vl"].ToString().Split('~').Length != 2)
					{
						continue;
					}
					text2 = dataTable.Rows[n]["vl"].ToString().Split('~')[0];
					text3 = dataTable.Rows[n]["vl"].ToString().Split('~')[1];
					text4 = ((!(vDBType != "MSSQL")) ? (" AND format(ts, 'HH:mm:ss') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")) : (" AND TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")));
					if (!(_Source == "Tag"))
					{
						if (_Source == "FB")
						{
							text = "SELECT MAX(opt) AS total,ts FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND opt IS NOT NULL ";
							text = text + " GROUP BY ts HAVING MAX(opt) =(SELECT MAX(opt) AS total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND opt IS NOT NULL)";
						}
					}
					else
					{
						text = "SELECT MAX(result) AS total,ts FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL ";
						text = text + " GROUP BY ts HAVING MAX(result ) =(SELECT MAX(result) AS total   FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL)";
					}
					dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
					if (dataTable2.Rows.Count > 0)
					{
						string text11 = dataTable2.Rows[0]["ts"].ToString();
						num3 = Convert.ToDouble(dataTable2.Rows[0]["total"].ToString());
						if (num3 > num4)
						{
							num4 = num3;
						}
						offPeakDemandDate = text11;
					}
				}
			}
			val.OffPeakDemandKW = num4;
			val.OffPeakDemandDate = offPeakDemandDate;
			break;
		case "2":
			text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%Summer15_Peak%' AND kid=" + Common._Addquotation(vKID);
			dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable.Rows.Count > 0)
			{
				for (int k = 0; k <= dataTable.Rows.Count - 1; k++)
				{
					if (dataTable.Rows[k]["vl"].ToString().Split('~').Length != 2)
					{
						continue;
					}
					text2 = dataTable.Rows[k]["vl"].ToString().Split('~')[0];
					text3 = dataTable.Rows[k]["vl"].ToString().Split('~')[1];
					text4 = ((!(vDBType != "MSSQL")) ? (" AND format(ts, 'HH:mm:ss') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")) : (" AND TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")));
					if (!(_Source == "Tag"))
					{
						if (_Source == "FB")
						{
							text = "SELECT MAX(opt) as total,ts FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND OPT IS NOT NULL ";
							text = text + " GROUP BY ts HAVING MAX(opt) =(SELECT MAX(opt) AS total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND OPT IS NOT NULL)";
						}
					}
					else
					{
						text = "SELECT MAX(result) AS total ,ts  FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL ";
						text = text + " GROUP BY ts HAVING MAX(result ) =(SELECT MAX(result) AS total   FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL)";
					}
					dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
					if (dataTable2.Rows.Count > 0)
					{
						string text8 = dataTable2.Rows[0]["ts"].ToString();
						num = Convert.ToDouble(dataTable2.Rows[0]["total"].ToString());
						if (num > num2)
						{
							num2 = num;
						}
						peakDemandDate = text8;
					}
				}
			}
			val.PeakDemandKW = num2;
			val.PeakDemandDate = peakDemandDate;
			text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
			dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable.Rows.Count > 0)
			{
				for (int l = 0; l <= dataTable.Rows.Count - 1; l++)
				{
					if (dataTable.Rows[l]["vl"].ToString().Split('~').Length != 2)
					{
						continue;
					}
					text2 = dataTable.Rows[l]["vl"].ToString().Split('~')[0];
					text3 = dataTable.Rows[l]["vl"].ToString().Split('~')[1];
					text4 = ((!(vDBType != "MSSQL")) ? (" AND format(ts, 'HH:mm:ss') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")) : (" AND TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")));
					if (!(_Source == "Tag"))
					{
						if (_Source == "FB")
						{
							text = "SELECT MAX(opt) AS total,ts FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND opt IS NOT NULL ";
							text = text + " GROUP BY ts HAVING MAX(opt) =(SELECT MAX(opt) AS total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND opt IS NOT NULL)";
						}
					}
					else
					{
						text = "SELECT MAX(result) AS total,ts FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL ";
						text = text + " GROUP BY ts HAVING MAX(result ) =(SELECT MAX(result) AS total   FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL)";
					}
					dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
					if (dataTable2.Rows.Count > 0)
					{
						string text9 = dataTable2.Rows[0]["ts"].ToString();
						num3 = Convert.ToDouble(dataTable2.Rows[0]["total"].ToString());
						if (num3 > num4)
						{
							num4 = num3;
						}
						offPeakDemandDate = text9;
					}
				}
			}
			val.OffPeakDemandKW = num4;
			val.OffPeakDemandDate = offPeakDemandDate;
			break;
		case "1":
			text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%Summer15_Peak%' AND kid=" + Common._Addquotation(vKID);
			dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i <= dataTable.Rows.Count - 1; i++)
				{
					if (dataTable.Rows[i]["vl"].ToString().Split('~').Length != 2)
					{
						continue;
					}
					text2 = dataTable.Rows[i]["vl"].ToString().Split('~')[0];
					text3 = dataTable.Rows[i]["vl"].ToString().Split('~')[1];
					text4 = ((!(vDBType != "MSSQL")) ? (" AND format(ts, 'HH:mm:ss') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")) : (" AND TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")));
					if (!(_Source == "Tag"))
					{
						if (_Source == "FB")
						{
							text = "SELECT MAX(opt) as total,ts FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND OPT IS NOT NULL";
							text = text + " GROUP BY ts HAVING MAX(opt) =(SELECT MAX(opt) AS total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND OPT IS NOT NULL)";
						}
					}
					else
					{
						text = "SELECT MAX(result) AS total ,ts  FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL";
						text = text + " GROUP BY ts HAVING MAX(result ) =(SELECT MAX(result) AS total   FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL)";
					}
					dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
					if (dataTable2.Rows.Count > 0)
					{
						string text6 = dataTable2.Rows[0]["ts"].ToString();
						num = Convert.ToDouble(dataTable2.Rows[0]["total"].ToString());
						if (num > num2)
						{
							num2 = num;
						}
						peakDemandDate = text6;
					}
				}
			}
			val.PeakDemandKW = num2;
			val.PeakDemandDate = peakDemandDate;
			text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
			dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable.Rows.Count > 0)
			{
				for (int j = 0; j <= dataTable.Rows.Count - 1; j++)
				{
					if (dataTable.Rows[j]["vl"].ToString().Split('~').Length != 2)
					{
						continue;
					}
					text2 = dataTable.Rows[j]["vl"].ToString().Split('~')[0];
					text3 = dataTable.Rows[j]["vl"].ToString().Split('~')[1];
					text4 = ((!(vDBType != "MSSQL")) ? (" AND format(ts, 'HH:mm:ss') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")) : (" AND TO_CHAR(ts, 'HH24:MI:SS') between " + Common._Addquotation(text2 + ":00") + " AND " + Common._Addquotation(text3 + ":00")));
					if (!(_Source == "Tag"))
					{
						if (_Source == "FB")
						{
							text = "SELECT MAX(opt) AS total,ts FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND opt IS NOT NULL ";
							text = text + " GROUP BY ts HAVING MAX(opt) =(SELECT MAX(opt) AS total FROM DIAE_fbst WHERE fid=" + Common._Addquotation(_tid) + text5 + text4 + " AND opt IS NOT NULL)";
						}
					}
					else
					{
						text = "SELECT MAX(result) AS total,ts FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL";
						text = text + " GROUP BY ts HAVING MAX(result ) =(SELECT MAX(result) AS total   FROM " + _table + "_h WHERE tid=" + Common._Addquotation(_tid) + text5 + text4 + " AND result IS NOT NULL)";
					}
					dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
					if (dataTable2.Rows.Count > 0)
					{
						string text7 = dataTable2.Rows[0]["ts"].ToString();
						num3 = Convert.ToDouble(dataTable2.Rows[0]["total"].ToString());
						if (num3 > num4)
						{
							num4 = num3;
						}
						offPeakDemandDate = text7;
					}
				}
			}
			val.OffPeakDemandKW = num4;
			val.OffPeakDemandDate = offPeakDemandDate;
			break;
		}
		return val;
	}

	public static string _GetBillValue_Low(string _City, string _SDATE, string _EDATE, string _Source, string _tid, string stype, string subtype, string _kwtid, string _kvarhtid, string hvactid)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected O, but got Unknown
		BillOthers val = _GetBillOtherParameter();
		DateTime value = Convert.ToDateTime(_SDATE);
		DateTime dateTime = Convert.ToDateTime(_EDATE);
		DateTime value2 = Convert.ToDateTime(_SDATE.Substring(0, 4) + "-" + val.SummerDate_S);
		DateTime value3 = Convert.ToDateTime(_SDATE.Substring(0, 4) + "-" + val.SummerDate_E);
		TimeSpan timeSpan = dateTime.Subtract(value3);
		TimeSpan timeSpan2 = dateTime.Subtract(value2);
		TimeSpan timeSpan3 = value.Subtract(value3);
		TimeSpan timeSpan4 = value.Subtract(value2);
		TimeSpan timeSpan5 = dateTime.Subtract(value);
		TimeSpan timeSpan6 = value3.Subtract(value2);
		BillModel val2 = new BillModel();
		double num = Convert.ToDouble(val.ContractCapacity);
		double num2 = Convert.ToDouble(val.NonSummerContractCapacity);
		double num3 = Convert.ToDouble(val.HalfPeakContractCapacity);
		double num4 = Convert.ToDouble(val.OffPeakContractCapacity);
		double value4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		double num13 = 0.0;
		double num14 = 0.0;
		double num15 = 0.0;
		double num16 = 0.0;
		double num17 = 0.0;
		double num18 = 0.0;
		double num19 = 0.0;
		double num20 = 0.0;
		double num21 = 0.0;
		double num22 = 0.0;
		string text = "";
		string table = "";
		string tagnm = "";
		string eid = "";
		string table2 = "";
		string tagnm2 = "";
		string eid2 = "";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		BillTimeMoneyModel val3 = new BillTimeMoneyModel();
		if (_Source == "Tag")
		{
			text = "SELECT tbid,tagnm,eid FROM DIAE_tag WHERE tid=" + Common._Addquotation(_tid);
			dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable2.Rows.Count > 0)
			{
				table = "DIAE_vwdata";
				tagnm = dataTable2.Rows[0]["tagnm"].ToString();
				eid = dataTable2.Rows[0]["eid"].ToString();
			}
		}
		val3 = _GetBillMoneyParameter(stype, "3");
		val2.labelcontract1 = num;
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			double num23 = num * Convert.ToDouble(val3.v10) + num2 * Convert.ToDouble(val3.v11);
			num6 = num3 * Convert.ToDouble(val3.v12) + num4 * Convert.ToDouble(val3.v13) - Convert.ToDouble(val3.v12) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num23 + num6;
			value4 = ((num5 < 0.0) ? 0.0 : num5);
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			double num24 = num * Convert.ToDouble(val3.v1);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num24 + num6;
			value4 = num5;
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			double num25 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num25 + num6;
			double num26 = num * Convert.ToDouble(val3.v10) + num2 * Convert.ToDouble(val3.v11);
			num8 = num3 * Convert.ToDouble(val3.v12) + num4 * Convert.ToDouble(val3.v13) - Convert.ToDouble(val3.v12) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num26 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan3.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan3.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			double num27 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num27 + num6;
			double num28 = num * Convert.ToDouble(val3.v10) + num2 * Convert.ToDouble(val3.v11);
			num8 = num3 * Convert.ToDouble(val3.v12) + num4 * Convert.ToDouble(val3.v13) - Convert.ToDouble(val3.v12) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num28 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan2.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan2.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			double num29 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num29 + num6;
			double num30 = num * Convert.ToDouble(val3.v10) + num2 * Convert.ToDouble(val3.v11);
			num8 = num3 * Convert.ToDouble(val3.v12) + num4 * Convert.ToDouble(val3.v13) - Convert.ToDouble(val3.v12) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num30 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan6.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan6.Days)) / (double)(timeSpan5.Days + 1);
		}
		val2.basicmoney1 = Math.Round(value4, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_2Peak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i <= dataTable.Rows.Count - 1; i++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[i][0].ToString().Split('~')[0], dataTable.Rows[i][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int j = 0; j <= dataTable.Rows.Count - 1; j++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[j][0].ToString().Split('~')[0], dataTable.Rows[j][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int k = 0; k <= dataTable.Rows.Count - 1; k++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[k][0].ToString().Split('~')[0], dataTable.Rows[k][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int l = 0; l <= dataTable.Rows.Count - 1; l++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[l][0].ToString().Split('~')[0], dataTable.Rows[l][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int m = 0; m <= dataTable.Rows.Count - 1; m++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[m][0].ToString().Split('~')[0], dataTable.Rows[m][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int n = 0; n <= dataTable.Rows.Count - 1; n++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[n][0].ToString().Split('~')[0], dataTable.Rows[n][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num31 = 0; num31 <= dataTable.Rows.Count - 1; num31++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num31][0].ToString().Split('~')[0], dataTable.Rows[num31][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num32 = 0; num32 <= dataTable.Rows.Count - 1; num32++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num32][0].ToString().Split('~')[0], dataTable.Rows[num32][0].ToString().Split('~')[1], _Source);
				}
				for (int num33 = 0; num33 <= dataTable.Rows.Count - 1; num33++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num33][0].ToString().Split('~')[0], dataTable.Rows[num33][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num9 = num10 + num11;
		val2.peakkwh1 = num9;
		val2.peakmoney1 = Math.Round(num10 * Convert.ToDouble(val3.v5) + num11 * Convert.ToDouble(val3.v14), 0);
		BillDemandModel val4 = _GetDemandInfo(_kwtid, table, eid, tagnm, _SDATE, _EDATE, _Source, "3");
		val2.peakdemand1 = val4.PeakDemandKW;
		val2.peaktime1 = val4.PeakDemandDate;
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer6_HalfPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num34 = 0; num34 <= dataTable.Rows.Count - 1; num34++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num34][0].ToString().Split('~')[0], dataTable.Rows[num34][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num35 = 0; num35 <= dataTable.Rows.Count - 1; num35++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num35][0].ToString().Split('~')[0], dataTable.Rows[num35][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num36 = 0; num36 <= dataTable.Rows.Count - 1; num36++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num36][0].ToString().Split('~')[0], dataTable.Rows[num36][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num37 = 0; num37 <= dataTable.Rows.Count - 1; num37++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num37][0].ToString().Split('~')[0], dataTable.Rows[num37][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num38 = 0; num38 <= dataTable.Rows.Count - 1; num38++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num38][0].ToString().Split('~')[0], dataTable.Rows[num38][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num39 = 0; num39 <= dataTable.Rows.Count - 1; num39++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num39][0].ToString().Split('~')[0], dataTable.Rows[num39][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num40 = 0; num40 <= dataTable.Rows.Count - 1; num40++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num40][0].ToString().Split('~')[0], dataTable.Rows[num40][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num41 = 0; num41 <= dataTable.Rows.Count - 1; num41++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num41][0].ToString().Split('~')[0], dataTable.Rows[num41][0].ToString().Split('~')[1], _Source);
				}
				for (int num42 = 0; num42 <= dataTable.Rows.Count - 1; num42++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num42][0].ToString().Split('~')[0], dataTable.Rows[num42][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num12 = (val2.halfpeakkwh1 = num13 + num14);
		val2.halfpeakkwh1 = num12;
		val2.halfpeakmoney1 = Math.Round(num13 * Convert.ToDouble(val3.v7) + num14 * Convert.ToDouble(val3.v16), 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num44 = 0; num44 <= dataTable.Rows.Count - 1; num44++)
			{
				if (dataTable.Rows[num44][0].ToString().Split('~').Length == 2)
				{
					if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
					{
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
				}
			}
		}
		num15 = num16 + num18 + num20 + num14;
		val2.offpeakkwh1 = num15;
		val2.offpeakmoney1 = Math.Round(num16 * Convert.ToDouble(val3.v6) + num17 * Convert.ToDouble(val3.v15) + num18 * Convert.ToDouble(val3.v8) + num19 * Convert.ToDouble(val3.v17) + num20 * Convert.ToDouble(val3.v9) + num21 * Convert.ToDouble(val3.v18), 0);
		val2.offpeakdemand1 = val4.OffPeakDemandKW;
		val2.offpeaktime1 = val4.OffPeakDemandDate;
		val2.flowmoney1 = val2.peakmoney1 + val2.halfpeakmoney1 + val2.offpeakmoney1;
		val2.abmoney1 = val2.basicmoney1 + val2.flowmoney1;
		if (_Source == "Tag")
		{
			text = "SELECT tbid,tagnm,eid FROM DIAE_tag WHERE tid=" + Common._Addquotation(_kvarhtid);
			dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable2.Rows.Count > 0)
			{
				table2 = "DIAE_vwdata";
				tagnm2 = dataTable2.Rows[0]["tagnm"].ToString();
				eid2 = dataTable2.Rows[0]["eid"].ToString();
			}
		}
		num22 = _GetPFt(_kvarhtid, table2, eid2, tagnm2, _SDATE, _EDATE, _Source);
		val2.labelpowerfactor1 = Math.Round(num22 * 100.0, 2);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			string[] array = hvactid.Split(';');
			for (int num45 = 0; num45 <= dataTable.Rows.Count - 1; num45++)
			{
				if (dataTable.Rows[num45][0].ToString().Split('~').Length != 2)
				{
					continue;
				}
				for (int num46 = 0; num46 <= array.Length - 1; num46++)
				{
					if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
					{
						num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num16 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num16 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
					}
				}
			}
		}
		val2.hvacmoney1 = Math.Round(0.0 - (num16 * Convert.ToDouble(val3.v6) + num17 * Convert.ToDouble(val3.v15) + num18 * Convert.ToDouble(val3.v8) + num19 * Convert.ToDouble(val3.v17) + num20 * Convert.ToDouble(val3.v9) + num21 * Convert.ToDouble(val3.v18)) * 0.25, 0);
		if (val2.labelpowerfactor1 - val.pfvalue > 0.0)
		{
			val2.pfmoney1 = Math.Round((val.pfvalue - val2.labelpowerfactor1) * val.pfvalueh * (val2.basicmoney1 + val2.flowmoney1 + val2.hvacmoney1), 0);
		}
		else
		{
			val2.pfmoney1 = Math.Round((val.pfvalue - val2.labelpowerfactor1) * val.pfvaluel * (val2.basicmoney1 + val2.flowmoney1 + val2.hvacmoney1), 0);
		}
		val2.totalmoney1 = val2.abmoney1 + val2.hvacmoney1 + val2.pfmoney1;
		val2.labelcontract2 = num;
		val3 = _GetBillMoneyParameter(stype, "2");
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			double num47 = num * Convert.ToDouble(val3.v12) + num2 * Convert.ToDouble(val3.v13);
			num6 = num3 * Convert.ToDouble(val3.v14) + num4 * Convert.ToDouble(val3.v15) - Convert.ToDouble(val3.v14) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num47 + num6;
			value4 = num5;
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			double num48 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num48 + num6;
			value4 = num5;
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			double num49 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num49 + num6;
			double num50 = num * Convert.ToDouble(val3.v12) + num2 * Convert.ToDouble(val3.v13);
			num8 = num3 * Convert.ToDouble(val3.v14) + num4 * Convert.ToDouble(val3.v15) - Convert.ToDouble(val3.v14) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num50 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan3.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan3.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			double num51 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num51 + num6;
			double num52 = num * Convert.ToDouble(val3.v12) + num2 * Convert.ToDouble(val3.v13);
			num8 = num3 * Convert.ToDouble(val3.v14) + num4 * Convert.ToDouble(val3.v15) - Convert.ToDouble(val3.v14) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num52 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan2.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan2.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			double num53 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num53 + num6;
			double num54 = num * Convert.ToDouble(val3.v12) + num2 * Convert.ToDouble(val3.v13);
			num8 = num3 * Convert.ToDouble(val3.v14) + num4 * Convert.ToDouble(val3.v15) - Convert.ToDouble(val3.v14) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num54 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan6.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan6.Days)) / (double)(timeSpan5.Days + 1);
		}
		val2.basicmoney2 = Math.Round(value4, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_Peak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num11 = 0.0;
		num10 = 0.0;
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num55 = 0; num55 <= dataTable.Rows.Count - 1; num55++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num55][0].ToString().Split('~')[0], dataTable.Rows[num55][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num56 = 0; num56 <= dataTable.Rows.Count - 1; num56++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num56][0].ToString().Split('~')[0], dataTable.Rows[num56][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num57 = 0; num57 <= dataTable.Rows.Count - 1; num57++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num57][0].ToString().Split('~')[0], dataTable.Rows[num57][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num58 = 0; num58 <= dataTable.Rows.Count - 1; num58++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num58][0].ToString().Split('~')[0], dataTable.Rows[num58][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num59 = 0; num59 <= dataTable.Rows.Count - 1; num59++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num59][0].ToString().Split('~')[0], dataTable.Rows[num59][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num60 = 0; num60 <= dataTable.Rows.Count - 1; num60++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num60][0].ToString().Split('~')[0], dataTable.Rows[num60][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num61 = 0; num61 <= dataTable.Rows.Count - 1; num61++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num61][0].ToString().Split('~')[0], dataTable.Rows[num61][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num62 = 0; num62 <= dataTable.Rows.Count - 1; num62++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num62][0].ToString().Split('~')[0], dataTable.Rows[num62][0].ToString().Split('~')[1], _Source);
				}
				for (int num63 = 0; num63 <= dataTable.Rows.Count - 1; num63++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num63][0].ToString().Split('~')[0], dataTable.Rows[num63][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num9 = num10 + num11;
		val2.peakkwh2 = num9;
		val2.peakmoney2 = Math.Round(num10 * Convert.ToDouble(val3.v5) + num11 * Convert.ToDouble(val3.v14), 0);
		val4 = _GetDemandInfo(_kwtid, table, eid, tagnm, _SDATE, _EDATE, _Source, "2");
		val2.peakdemand2 = val4.PeakDemandKW;
		val2.peaktime2 = val4.PeakDemandDate;
		text = " SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_HalfPeak%' AND position( 'E' in pnm ) =0 AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num13 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num64 = 0; num64 <= dataTable.Rows.Count - 1; num64++)
			{
				if ((timeSpan4.Days >= 0 || timeSpan2.Days >= 0) && (timeSpan3.Days <= 0 || timeSpan.Days <= 0))
				{
					if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num13 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num64][0].ToString().Split('~')[0], dataTable.Rows[num64][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num13 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num64][0].ToString().Split('~')[0], dataTable.Rows[num64][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num13 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num64][0].ToString().Split('~')[0], dataTable.Rows[num64][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num13 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num64][0].ToString().Split('~')[0], dataTable.Rows[num64][0].ToString().Split('~')[1], _Source);
					}
				}
			}
		}
		text = "SELECT vl FROM DIAE_pmt WHERE pnm like  'NonSummer15_HalfPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num14 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num65 = 0; num65 <= dataTable.Rows.Count - 1; num65++)
			{
				if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
				{
					num14 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days < 0 || timeSpan.Days > 0)
				{
					if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num14 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num14 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num14 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
						num14 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
					}
				}
			}
		}
		val2.half15peakkwh2 = num14 + num13;
		val2.half15peakmoney2 = Math.Round(num14 * Convert.ToDouble(val3.v6) + num13 * Convert.ToDouble(val3.v18), 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer6_HalfPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num14 = 0.0;
		num13 = 0.0;
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num66 = 0; num66 <= dataTable.Rows.Count - 1; num66++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num66][0].ToString().Split('~')[0], dataTable.Rows[num66][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num67 = 0; num67 <= dataTable.Rows.Count - 1; num67++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num67][0].ToString().Split('~')[0], dataTable.Rows[num67][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num68 = 0; num68 <= dataTable.Rows.Count - 1; num68++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num68][0].ToString().Split('~')[0], dataTable.Rows[num68][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num69 = 0; num69 <= dataTable.Rows.Count - 1; num69++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num69][0].ToString().Split('~')[0], dataTable.Rows[num69][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num70 = 0; num70 <= dataTable.Rows.Count - 1; num70++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num70][0].ToString().Split('~')[0], dataTable.Rows[num70][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num71 = 0; num71 <= dataTable.Rows.Count - 1; num71++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num71][0].ToString().Split('~')[0], dataTable.Rows[num71][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num72 = 0; num72 <= dataTable.Rows.Count - 1; num72++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num72][0].ToString().Split('~')[0], dataTable.Rows[num72][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num73 = 0; num73 <= dataTable.Rows.Count - 1; num73++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num73][0].ToString().Split('~')[0], dataTable.Rows[num73][0].ToString().Split('~')[1], _Source);
				}
				for (int num74 = 0; num74 <= dataTable.Rows.Count - 1; num74++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num74][0].ToString().Split('~')[0], dataTable.Rows[num74][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num12 = num13 + num14;
		val2.half6peakkwh2 = num12;
		val2.half6peakmoney2 = Math.Round(num13 * Convert.ToDouble(val3.v9) + num14 * Convert.ToDouble(val3.v20), 0);
		val2.halfpeakkwh2 = val2.half15peakkwh2 + val2.half6peakkwh2;
		val2.halfpeakmoney2 = Math.Round(val2.half15peakmoney2 + val2.half6peakmoney2, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num75 = 0; num75 <= dataTable.Rows.Count - 1; num75++)
			{
				if (dataTable.Rows[num75][0].ToString().Split('~').Length == 2)
				{
					if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
					{
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
				}
			}
		}
		num15 = num16 + num18 + num20 + num14;
		val2.offpeakkwh2 = num15;
		val2.offpeakmoney2 = Math.Round(num16 * Convert.ToDouble(val3.v8) + num17 * Convert.ToDouble(val3.v19) + num18 * Convert.ToDouble(val3.v10) + num19 * Convert.ToDouble(val3.v21) + num20 * Convert.ToDouble(val3.v11) + num21 * Convert.ToDouble(val3.v22), 0);
		val2.offpeakdemand2 = val4.OffPeakDemandKW;
		val2.offpeaktime2 = val4.OffPeakDemandDate;
		val2.flowmoney2 = val2.peakmoney2 + val2.offpeakmoney2 + val2.halfpeakmoney2;
		val2.abmoney2 = val2.basicmoney2 + val2.flowmoney2;
		if (_Source == "Tag")
		{
			text = "SELECT tbid,tagnm,eid FROM DIAE_tag WHERE tid=" + Common._Addquotation(_kvarhtid);
			dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable2.Rows.Count > 0)
			{
				table2 = "DIAE_vwdata";
				tagnm2 = dataTable2.Rows[0]["tagnm"].ToString();
				eid2 = dataTable2.Rows[0]["eid"].ToString();
			}
		}
		num22 = _GetPFt(_kvarhtid, table2, eid2, tagnm2, _SDATE, _EDATE, _Source);
		val2.labelpowerfactor2 = Math.Round(num22 * 100.0, 2);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			string[] array = hvactid.Split(';');
			for (int num76 = 0; num76 <= dataTable.Rows.Count - 1; num76++)
			{
				if (dataTable.Rows[num76][0].ToString().Split('~').Length != 2)
				{
					continue;
				}
				for (int num77 = 0; num77 <= array.Length - 1; num77++)
				{
					if (array[num77] != "")
					{
						if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
						{
							num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
						{
							num16 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
						{
							num16 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
						{
							num16 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
						{
							num16 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
						}
					}
				}
			}
		}
		val2.hvacmoney2 = Math.Round(0.0 - (num16 * Convert.ToDouble(val3.v8) + num17 * Convert.ToDouble(val3.v19) + num18 * Convert.ToDouble(val3.v10) + num19 * Convert.ToDouble(val3.v21) + num20 * Convert.ToDouble(val3.v11) + num21 * Convert.ToDouble(val3.v22)) * 0.25, 0);
		if (val2.labelpowerfactor2 - val.pfvalue > 0.0)
		{
			val2.pfmoney2 = Math.Round((val.pfvalue - val2.labelpowerfactor2) * val.pfvalueh * (val2.basicmoney2 + val2.flowmoney2 + val2.hvacmoney2), 0);
		}
		else
		{
			val2.pfmoney2 = Math.Round((val.pfvalue - val2.labelpowerfactor2) * val.pfvaluel * (val2.basicmoney2 + val2.flowmoney2 + val2.hvacmoney2), 0);
		}
		val2.totalmoney2 = val2.abmoney2 + val2.hvacmoney2 + val2.pfmoney2;
		val2.labelcontract3 = num;
		val3 = _GetBillMoneyParameter(stype, "1");
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			double num78 = num * Convert.ToDouble(val3.v13) + num2 * Convert.ToDouble(val3.v14);
			num6 = num3 * Convert.ToDouble(val3.v15) + num4 * Convert.ToDouble(val3.v16) - Convert.ToDouble(val3.v15) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num78 + num6;
			value4 = ((num5 < 0.0) ? 0.0 : num5);
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			double num79 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num79 + num6;
			value4 = num5;
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			double num80 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num80 + num6;
			double num81 = num * Convert.ToDouble(val3.v13) + num2 * Convert.ToDouble(val3.v14);
			num8 = num3 * Convert.ToDouble(val3.v15) + num4 * Convert.ToDouble(val3.v16) - Convert.ToDouble(val3.v15) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num81 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan3.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan3.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			double num82 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num82 + num6;
			double num83 = num * Convert.ToDouble(val3.v13) + num2 * Convert.ToDouble(val3.v14);
			num8 = num3 * Convert.ToDouble(val3.v15) + num4 * Convert.ToDouble(val3.v16) - Convert.ToDouble(val3.v15) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num83 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan2.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan2.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			double num84 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num84 + num6;
			double num85 = num * Convert.ToDouble(val3.v13) + num2 * Convert.ToDouble(val3.v14);
			num8 = num3 * Convert.ToDouble(val3.v15) + num4 * Convert.ToDouble(val3.v16) - Convert.ToDouble(val3.v15) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num85 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan6.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan6.Days)) / (double)(timeSpan5.Days + 1);
		}
		val2.basicmoney3 = Math.Round(value4, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_Peak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num11 = 0.0;
		num10 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			num11 = 0.0;
			num10 = 0.0;
			for (int num86 = 0; num86 <= dataTable.Rows.Count - 1; num86++)
			{
				if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
				{
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
				{
					num10 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
				{
					num10 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
				{
					num10 += _GetKWH_Assign(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
				{
					num10 += _GetKWH_Assign(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num9 = num10 + num11;
		val2.peakkwh3 = num9;
		val2.peakmoney3 = Math.Round(num10 * Convert.ToDouble(val3.v5) + num11 * Convert.ToDouble(val3.v17), 0);
		val4 = _GetDemandInfo(_kwtid, table, eid, tagnm, _SDATE, _EDATE, _Source, "1");
		val2.peakdemand3 = val4.PeakDemandKW;
		val2.peaktime3 = val4.PeakDemandDate;
		text = " SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_HalfPeak%' AND position( 'E' in pnm ) =0 AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num13 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num87 = 0; num87 <= dataTable.Rows.Count - 1; num87++)
			{
				if ((timeSpan4.Days >= 0 || timeSpan2.Days >= 0) && (timeSpan3.Days <= 0 || timeSpan.Days <= 0))
				{
					if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num13 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num87][0].ToString().Split('~')[0], dataTable.Rows[num87][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num13 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num87][0].ToString().Split('~')[0], dataTable.Rows[num87][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num13 += _GetKWH_Assign(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num87][0].ToString().Split('~')[0], dataTable.Rows[num87][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num13 += _GetKWH_Assign(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num87][0].ToString().Split('~')[0], dataTable.Rows[num87][0].ToString().Split('~')[1], _Source);
					}
				}
			}
			val2.halfpeakkwh3_assign = num13;
		}
		val2.half15peakkwh3 = val2.halfpeakkwh3_assign + val2.halfpeakkwh3_notassign;
		val2.half15peakmoney3 = Math.Round(val2.halfpeakkwh3_assign * Convert.ToDouble(val3.v6) + val2.halfpeakkwh3_notassign * Convert.ToDouble(val3.v7), 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer6_HalfPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num14 = 0.0;
		num13 = 0.0;
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num88 = 0; num88 <= dataTable.Rows.Count - 1; num88++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num88][0].ToString().Split('~')[0], dataTable.Rows[num88][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num89 = 0; num89 <= dataTable.Rows.Count - 1; num89++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num89][0].ToString().Split('~')[0], dataTable.Rows[num89][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num90 = 0; num90 <= dataTable.Rows.Count - 1; num90++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num90][0].ToString().Split('~')[0], dataTable.Rows[num90][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num91 = 0; num91 <= dataTable.Rows.Count - 1; num91++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num91][0].ToString().Split('~')[0], dataTable.Rows[num91][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num92 = 0; num92 <= dataTable.Rows.Count - 1; num92++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num92][0].ToString().Split('~')[0], dataTable.Rows[num92][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num93 = 0; num93 <= dataTable.Rows.Count - 1; num93++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num93][0].ToString().Split('~')[0], dataTable.Rows[num93][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num94 = 0; num94 <= dataTable.Rows.Count - 1; num94++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num94][0].ToString().Split('~')[0], dataTable.Rows[num94][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num95 = 0; num95 <= dataTable.Rows.Count - 1; num95++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num95][0].ToString().Split('~')[0], dataTable.Rows[num95][0].ToString().Split('~')[1], _Source);
				}
				for (int num96 = 0; num96 <= dataTable.Rows.Count - 1; num96++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num96][0].ToString().Split('~')[0], dataTable.Rows[num96][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num12 = num13 + num14;
		val2.half6peakkwh3 = num12;
		val2.half6peakmoney3 = Math.Round(num13 * Convert.ToDouble(val3.v10) + num14 * Convert.ToDouble(val3.v22), 0);
		val2.halfpeakkwh3 = val2.halfpeakkwh3_assign + val2.halfpeakkwh3_notassign + val2.half6peakkwh3;
		val2.halfpeakmoney3 = Math.Round(val2.half15peakmoney3 + val2.half6peakmoney3, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num97 = 0; num97 <= dataTable.Rows.Count - 1; num97++)
			{
				if (dataTable.Rows[num97][0].ToString().Split('~').Length == 2)
				{
					if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
					{
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
				}
			}
		}
		num15 = num16 + num18 + num20 + num14;
		val2.offpeakkwh3 = num15;
		val2.offpeakmoney3 = Math.Round(num16 * Convert.ToDouble(val3.v9) + num17 * Convert.ToDouble(val3.v21) + num18 * Convert.ToDouble(val3.v11) + num19 * Convert.ToDouble(val3.v23) + num20 * Convert.ToDouble(val3.v12) + num21 * Convert.ToDouble(val3.v24), 0);
		val2.offpeakdemand3 = val4.OffPeakDemandKW;
		val2.offpeaktime3 = val4.OffPeakDemandDate;
		val2.flowmoney3 = val2.peakmoney3 + val2.offpeakmoney3 + val2.halfpeakmoney3;
		val2.abmoney3 = val2.basicmoney3 + val2.flowmoney3;
		if (_Source == "Tag")
		{
			text = "SELECT tbid,tagnm,eid FROM DIAE_tag WHERE tid=" + Common._Addquotation(_kvarhtid);
			dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable2.Rows.Count > 0)
			{
				table2 = "DIAE_vwdata";
				tagnm2 = dataTable2.Rows[0]["tagnm"].ToString();
				eid2 = dataTable2.Rows[0]["eid"].ToString();
			}
		}
		num22 = _GetPFt(_kvarhtid, table2, eid2, tagnm2, _SDATE, _EDATE, _Source);
		val2.labelpowerfactor3 = Math.Round(num22 * 100.0, 2);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			string[] array = hvactid.Split(';');
			for (int num98 = 0; num98 <= dataTable.Rows.Count - 1; num98++)
			{
				if (dataTable.Rows[num98][0].ToString().Split('~').Length != 2)
				{
					continue;
				}
				for (int num99 = 0; num99 <= array.Length - 1; num99++)
				{
					if (array[num99] != "")
					{
						if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
						{
							num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
						{
							num16 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
						{
							num16 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
						{
							num16 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
						{
							num16 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
						}
					}
				}
			}
		}
		val2.hvacmoney3 = Math.Round(0.0 - (num16 * Convert.ToDouble(val3.v9) + num17 * Convert.ToDouble(val3.v21) + num18 * Convert.ToDouble(val3.v11) + num19 * Convert.ToDouble(val3.v23) + num20 * Convert.ToDouble(val3.v12) + num21 * Convert.ToDouble(val3.v24)) * 0.25, 0);
		val2.totalmoney2 = val2.abmoney2 + val2.hvacmoney2 + val2.pfmoney2;
		if (val2.labelpowerfactor3 - val.pfvalue > 0.0)
		{
			val2.pfmoney3 = Math.Round((val.pfvalue - val2.labelpowerfactor3) * val.pfvalueh * (val2.basicmoney3 + val2.flowmoney3 + val2.hvacmoney3), 0);
		}
		else
		{
			val2.pfmoney3 = Math.Round((val.pfvalue - val2.labelpowerfactor3) * val.pfvaluel * (val2.basicmoney3 + val2.flowmoney3 + val2.hvacmoney3), 0);
		}
		val2.totalmoney3 = val2.abmoney3 + val2.hvacmoney3 + val2.pfmoney3;
		return JsonConvert.SerializeObject((object)val2);
	}

	public static string _GetBillValue(string _City, string _SDATE, string _EDATE, string _Source, string _tid, string stype, string subtype, string _kwtid, string _kvarhtid, string hvactid)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected O, but got Unknown
		BillOthers val = _GetBillOtherParameter();
		DateTime value = Convert.ToDateTime(_SDATE);
		DateTime dateTime = Convert.ToDateTime(_EDATE);
		DateTime value2 = Convert.ToDateTime(_SDATE.Substring(0, 4) + "-" + val.SummerDate_S);
		DateTime value3 = Convert.ToDateTime(_SDATE.Substring(0, 4) + "-" + val.SummerDate_E);
		TimeSpan timeSpan = dateTime.Subtract(value3);
		TimeSpan timeSpan2 = dateTime.Subtract(value2);
		TimeSpan timeSpan3 = value.Subtract(value3);
		TimeSpan timeSpan4 = value.Subtract(value2);
		TimeSpan timeSpan5 = dateTime.Subtract(value);
		TimeSpan timeSpan6 = value3.Subtract(value2);
		BillModel val2 = new BillModel();
		double num = Convert.ToDouble(val.ContractCapacity);
		double num2 = Convert.ToDouble(val.NonSummerContractCapacity);
		double num3 = Convert.ToDouble(val.HalfPeakContractCapacity);
		double num4 = Convert.ToDouble(val.OffPeakContractCapacity);
		double value4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		double num13 = 0.0;
		double num14 = 0.0;
		double num15 = 0.0;
		double num16 = 0.0;
		double num17 = 0.0;
		double num18 = 0.0;
		double num19 = 0.0;
		double num20 = 0.0;
		double num21 = 0.0;
		double num22 = 0.0;
		string text = "";
		string table = "";
		string tagnm = "";
		string eid = "";
		string table2 = "";
		string tagnm2 = "";
		string eid2 = "";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		BillTimeMoneyModel val3 = new BillTimeMoneyModel();
		if (_Source == "Tag")
		{
			text = "SELECT tbid,tagnm,eid FROM DIAE_tag WHERE tid=" + Common._Addquotation(_tid);
			dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable2.Rows.Count > 0)
			{
				table = "DIAE_vwdata";
				tagnm = dataTable2.Rows[0]["tagnm"].ToString();
				eid = dataTable2.Rows[0]["eid"].ToString();
			}
		}
		val3 = _GetBillMoneyParameter(stype, "3");
		val2.labelcontract1 = num;
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			double num23 = num * Convert.ToDouble(val3.v10) + num2 * Convert.ToDouble(val3.v11);
			num6 = num3 * Convert.ToDouble(val3.v12) + num4 * Convert.ToDouble(val3.v13) - Convert.ToDouble(val3.v12) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num23 + num6;
			value4 = ((num5 < 0.0) ? 0.0 : num5);
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			double num24 = num * Convert.ToDouble(val3.v1);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num24 + num6;
			value4 = num5;
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			double num25 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num25 + num6;
			double num26 = num * Convert.ToDouble(val3.v10) + num2 * Convert.ToDouble(val3.v11);
			num8 = num3 * Convert.ToDouble(val3.v12) + num4 * Convert.ToDouble(val3.v13) - Convert.ToDouble(val3.v12) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num26 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan3.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan3.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			double num27 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num27 + num6;
			double num28 = num * Convert.ToDouble(val3.v10) + num2 * Convert.ToDouble(val3.v11);
			num8 = num3 * Convert.ToDouble(val3.v12) + num4 * Convert.ToDouble(val3.v13) - Convert.ToDouble(val3.v12) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num28 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan2.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan2.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			double num29 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num29 + num6;
			double num30 = num * Convert.ToDouble(val3.v10) + num2 * Convert.ToDouble(val3.v11);
			num8 = num3 * Convert.ToDouble(val3.v12) + num4 * Convert.ToDouble(val3.v13) - Convert.ToDouble(val3.v12) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num30 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan6.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan6.Days)) / (double)(timeSpan5.Days + 1);
		}
		val2.basicmoney1 = Math.Round(value4, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_2Peak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i <= dataTable.Rows.Count - 1; i++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[i][0].ToString().Split('~')[0], dataTable.Rows[i][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int j = 0; j <= dataTable.Rows.Count - 1; j++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[j][0].ToString().Split('~')[0], dataTable.Rows[j][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int k = 0; k <= dataTable.Rows.Count - 1; k++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[k][0].ToString().Split('~')[0], dataTable.Rows[k][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int l = 0; l <= dataTable.Rows.Count - 1; l++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[l][0].ToString().Split('~')[0], dataTable.Rows[l][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int m = 0; m <= dataTable.Rows.Count - 1; m++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[m][0].ToString().Split('~')[0], dataTable.Rows[m][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int n = 0; n <= dataTable.Rows.Count - 1; n++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[n][0].ToString().Split('~')[0], dataTable.Rows[n][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num31 = 0; num31 <= dataTable.Rows.Count - 1; num31++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num31][0].ToString().Split('~')[0], dataTable.Rows[num31][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num32 = 0; num32 <= dataTable.Rows.Count - 1; num32++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num32][0].ToString().Split('~')[0], dataTable.Rows[num32][0].ToString().Split('~')[1], _Source);
				}
				for (int num33 = 0; num33 <= dataTable.Rows.Count - 1; num33++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num33][0].ToString().Split('~')[0], dataTable.Rows[num33][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num9 = num10 + num11;
		val2.peakkwh1 = num9;
		val2.peakmoney1 = Math.Round(num10 * Convert.ToDouble(val3.v5) + num11 * Convert.ToDouble(val3.v14), 0);
		BillDemandModel val4 = _GetDemandInfo(_kwtid, table, eid, tagnm, _SDATE, _EDATE, _Source, "3");
		val2.peakdemand1 = val4.PeakDemandKW;
		val2.peaktime1 = val4.PeakDemandDate;
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer6_HalfPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num34 = 0; num34 <= dataTable.Rows.Count - 1; num34++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num34][0].ToString().Split('~')[0], dataTable.Rows[num34][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num35 = 0; num35 <= dataTable.Rows.Count - 1; num35++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num35][0].ToString().Split('~')[0], dataTable.Rows[num35][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num36 = 0; num36 <= dataTable.Rows.Count - 1; num36++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num36][0].ToString().Split('~')[0], dataTable.Rows[num36][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num37 = 0; num37 <= dataTable.Rows.Count - 1; num37++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num37][0].ToString().Split('~')[0], dataTable.Rows[num37][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num38 = 0; num38 <= dataTable.Rows.Count - 1; num38++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num38][0].ToString().Split('~')[0], dataTable.Rows[num38][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num39 = 0; num39 <= dataTable.Rows.Count - 1; num39++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num39][0].ToString().Split('~')[0], dataTable.Rows[num39][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num40 = 0; num40 <= dataTable.Rows.Count - 1; num40++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num40][0].ToString().Split('~')[0], dataTable.Rows[num40][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num41 = 0; num41 <= dataTable.Rows.Count - 1; num41++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num41][0].ToString().Split('~')[0], dataTable.Rows[num41][0].ToString().Split('~')[1], _Source);
				}
				for (int num42 = 0; num42 <= dataTable.Rows.Count - 1; num42++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num42][0].ToString().Split('~')[0], dataTable.Rows[num42][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num12 = (val2.halfpeakkwh1 = num13 + num14);
		val2.halfpeakkwh1 = num12;
		val2.halfpeakmoney1 = Math.Round(num13 * Convert.ToDouble(val3.v7) + num14 * Convert.ToDouble(val3.v16), 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num44 = 0; num44 <= dataTable.Rows.Count - 1; num44++)
			{
				if (dataTable.Rows[num44][0].ToString().Split('~').Length == 2)
				{
					if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
					{
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num44][0].ToString().Split('~')[0], dataTable.Rows[num44][0].ToString().Split('~')[1], _Source, "0");
					}
				}
			}
		}
		num15 = num16 + num18 + num20 + num14;
		val2.offpeakkwh1 = num15;
		val2.offpeakmoney1 = Math.Round(num16 * Convert.ToDouble(val3.v6) + num17 * Convert.ToDouble(val3.v15) + num18 * Convert.ToDouble(val3.v8) + num19 * Convert.ToDouble(val3.v17) + num20 * Convert.ToDouble(val3.v9) + num21 * Convert.ToDouble(val3.v18), 0);
		val2.offpeakdemand1 = val4.OffPeakDemandKW;
		val2.offpeaktime1 = val4.OffPeakDemandDate;
		val2.flowmoney1 = val2.peakmoney1 + val2.halfpeakmoney1 + val2.offpeakmoney1;
		val2.abmoney1 = val2.basicmoney1 + val2.flowmoney1;
		if (_Source == "Tag")
		{
			text = "SELECT tbid,tagnm,eid FROM DIAE_tag WHERE tid=" + Common._Addquotation(_kvarhtid);
			dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable2.Rows.Count > 0)
			{
				table2 = "DIAE_vwdata";
				tagnm2 = dataTable2.Rows[0]["tagnm"].ToString();
				eid2 = dataTable2.Rows[0]["eid"].ToString();
			}
		}
		num22 = _GetPFt(_kvarhtid, table2, eid2, tagnm2, _SDATE, _EDATE, _Source);
		val2.labelpowerfactor1 = Math.Round(num22 * 100.0, 2);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			string[] array = hvactid.Split(';');
			for (int num45 = 0; num45 <= dataTable.Rows.Count - 1; num45++)
			{
				if (dataTable.Rows[num45][0].ToString().Split('~').Length != 2)
				{
					continue;
				}
				for (int num46 = 0; num46 <= array.Length - 1; num46++)
				{
					if (array[num46] != "")
					{
						if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
						{
							num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
						{
							num16 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
						{
							num16 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
						{
							num16 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
						}
						else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
						{
							num16 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num18 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
							num20 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
							num17 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
							num19 += _GetKWH_OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "6");
							num21 += _GetKWH_7OffPeak(array[num46], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num45][0].ToString().Split('~')[0], dataTable.Rows[num45][0].ToString().Split('~')[1], _Source, "0");
						}
					}
				}
			}
		}
		val2.hvacmoney1 = Math.Round(0.0 - (num16 * Convert.ToDouble(val3.v6) + num17 * Convert.ToDouble(val3.v15) + num18 * Convert.ToDouble(val3.v8) + num19 * Convert.ToDouble(val3.v17) + num20 * Convert.ToDouble(val3.v9) + num21 * Convert.ToDouble(val3.v18)) * 0.25, 0);
		if (val2.labelpowerfactor1 - val.pfvalue > 0.0)
		{
			val2.pfmoney1 = Math.Round((val.pfvalue - val2.labelpowerfactor1) * val.pfvalueh * (val2.basicmoney1 + val2.flowmoney1 + val2.hvacmoney1), 0);
		}
		else
		{
			val2.pfmoney1 = Math.Round((val.pfvalue - val2.labelpowerfactor1) * val.pfvaluel * (val2.basicmoney1 + val2.flowmoney1 + val2.hvacmoney1), 0);
		}
		val2.totalmoney1 = val2.abmoney1 + val2.hvacmoney1 + val2.pfmoney1;
		val2.labelcontract2 = num;
		val3 = _GetBillMoneyParameter(stype, "2");
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			double num47 = num * Convert.ToDouble(val3.v12) + num2 * Convert.ToDouble(val3.v13);
			num6 = num3 * Convert.ToDouble(val3.v14) + num4 * Convert.ToDouble(val3.v15) - Convert.ToDouble(val3.v14) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num47 + num6;
			value4 = num5;
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			double num48 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num48 + num6;
			value4 = num5;
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			double num49 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num49 + num6;
			double num50 = num * Convert.ToDouble(val3.v12) + num2 * Convert.ToDouble(val3.v13);
			num8 = num3 * Convert.ToDouble(val3.v14) + num4 * Convert.ToDouble(val3.v15) - Convert.ToDouble(val3.v14) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num50 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan3.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan3.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			double num51 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num51 + num6;
			double num52 = num * Convert.ToDouble(val3.v12) + num2 * Convert.ToDouble(val3.v13);
			num8 = num3 * Convert.ToDouble(val3.v14) + num4 * Convert.ToDouble(val3.v15) - Convert.ToDouble(val3.v14) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num52 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan2.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan2.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			double num53 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num53 + num6;
			double num54 = num * Convert.ToDouble(val3.v12) + num2 * Convert.ToDouble(val3.v13);
			num8 = num3 * Convert.ToDouble(val3.v14) + num4 * Convert.ToDouble(val3.v15) - Convert.ToDouble(val3.v14) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num54 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan6.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan6.Days)) / (double)(timeSpan5.Days + 1);
		}
		val2.basicmoney2 = Math.Round(value4, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_Peak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num11 = 0.0;
		num10 = 0.0;
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num55 = 0; num55 <= dataTable.Rows.Count - 1; num55++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num55][0].ToString().Split('~')[0], dataTable.Rows[num55][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num56 = 0; num56 <= dataTable.Rows.Count - 1; num56++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num56][0].ToString().Split('~')[0], dataTable.Rows[num56][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num57 = 0; num57 <= dataTable.Rows.Count - 1; num57++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num57][0].ToString().Split('~')[0], dataTable.Rows[num57][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num58 = 0; num58 <= dataTable.Rows.Count - 1; num58++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num58][0].ToString().Split('~')[0], dataTable.Rows[num58][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num59 = 0; num59 <= dataTable.Rows.Count - 1; num59++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num59][0].ToString().Split('~')[0], dataTable.Rows[num59][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num60 = 0; num60 <= dataTable.Rows.Count - 1; num60++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num60][0].ToString().Split('~')[0], dataTable.Rows[num60][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num10 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num61 = 0; num61 <= dataTable.Rows.Count - 1; num61++)
				{
					num10 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num61][0].ToString().Split('~')[0], dataTable.Rows[num61][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num62 = 0; num62 <= dataTable.Rows.Count - 1; num62++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num62][0].ToString().Split('~')[0], dataTable.Rows[num62][0].ToString().Split('~')[1], _Source);
				}
				for (int num63 = 0; num63 <= dataTable.Rows.Count - 1; num63++)
				{
					num11 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num63][0].ToString().Split('~')[0], dataTable.Rows[num63][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num9 = num10 + num11;
		val2.peakkwh2 = num9;
		val2.peakmoney2 = Math.Round(num10 * Convert.ToDouble(val3.v5) + num11 * Convert.ToDouble(val3.v14), 0);
		val4 = _GetDemandInfo(_kwtid, table, eid, tagnm, _SDATE, _EDATE, _Source, "2");
		val2.peakdemand2 = val4.PeakDemandKW;
		val2.peaktime2 = val4.PeakDemandDate;
		text = " SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_HalfPeak%' AND position( 'E' in pnm ) =0 AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num13 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num64 = 0; num64 <= dataTable.Rows.Count - 1; num64++)
			{
				if ((timeSpan4.Days >= 0 || timeSpan2.Days >= 0) && (timeSpan3.Days <= 0 || timeSpan.Days <= 0))
				{
					if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num13 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num64][0].ToString().Split('~')[0], dataTable.Rows[num64][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num13 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num64][0].ToString().Split('~')[0], dataTable.Rows[num64][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num13 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num64][0].ToString().Split('~')[0], dataTable.Rows[num64][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num13 += _GetKWH(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num64][0].ToString().Split('~')[0], dataTable.Rows[num64][0].ToString().Split('~')[1], _Source);
					}
				}
			}
		}
		text = "SELECT vl FROM DIAE_pmt WHERE pnm like  'NonSummer15_HalfPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num14 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num65 = 0; num65 <= dataTable.Rows.Count - 1; num65++)
			{
				if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
				{
					num14 += _GetKWH(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days < 0 || timeSpan.Days > 0)
				{
					if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num14 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num14 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num14 += _GetKWH(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
						num14 += _GetKWH(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num65][0].ToString().Split('~')[0], dataTable.Rows[num65][0].ToString().Split('~')[1], _Source);
					}
				}
			}
		}
		val2.half15peakkwh2 = num14 + num13;
		val2.half15peakmoney2 = Math.Round(num14 * Convert.ToDouble(val3.v6) + num13 * Convert.ToDouble(val3.v18), 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer6_HalfPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num14 = 0.0;
		num13 = 0.0;
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num66 = 0; num66 <= dataTable.Rows.Count - 1; num66++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num66][0].ToString().Split('~')[0], dataTable.Rows[num66][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num67 = 0; num67 <= dataTable.Rows.Count - 1; num67++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num67][0].ToString().Split('~')[0], dataTable.Rows[num67][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num68 = 0; num68 <= dataTable.Rows.Count - 1; num68++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num68][0].ToString().Split('~')[0], dataTable.Rows[num68][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num69 = 0; num69 <= dataTable.Rows.Count - 1; num69++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num69][0].ToString().Split('~')[0], dataTable.Rows[num69][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num70 = 0; num70 <= dataTable.Rows.Count - 1; num70++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num70][0].ToString().Split('~')[0], dataTable.Rows[num70][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num71 = 0; num71 <= dataTable.Rows.Count - 1; num71++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num71][0].ToString().Split('~')[0], dataTable.Rows[num71][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num72 = 0; num72 <= dataTable.Rows.Count - 1; num72++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num72][0].ToString().Split('~')[0], dataTable.Rows[num72][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num73 = 0; num73 <= dataTable.Rows.Count - 1; num73++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num73][0].ToString().Split('~')[0], dataTable.Rows[num73][0].ToString().Split('~')[1], _Source);
				}
				for (int num74 = 0; num74 <= dataTable.Rows.Count - 1; num74++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num74][0].ToString().Split('~')[0], dataTable.Rows[num74][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num12 = num13 + num14;
		val2.half6peakkwh2 = num12;
		val2.half6peakmoney2 = Math.Round(num13 * Convert.ToDouble(val3.v9) + num14 * Convert.ToDouble(val3.v20), 0);
		val2.halfpeakkwh2 = val2.half15peakkwh2 + val2.half6peakkwh2;
		val2.halfpeakmoney2 = Math.Round(val2.half15peakmoney2 + val2.half6peakmoney2, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num75 = 0; num75 <= dataTable.Rows.Count - 1; num75++)
			{
				if (dataTable.Rows[num75][0].ToString().Split('~').Length == 2)
				{
					if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
					{
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num75][0].ToString().Split('~')[0], dataTable.Rows[num75][0].ToString().Split('~')[1], _Source, "0");
					}
				}
			}
		}
		num15 = num16 + num18 + num20 + num14;
		val2.offpeakkwh2 = num15;
		val2.offpeakmoney2 = Math.Round(num16 * Convert.ToDouble(val3.v8) + num17 * Convert.ToDouble(val3.v19) + num18 * Convert.ToDouble(val3.v10) + num19 * Convert.ToDouble(val3.v21) + num20 * Convert.ToDouble(val3.v11) + num21 * Convert.ToDouble(val3.v22), 0);
		val2.offpeakdemand2 = val4.OffPeakDemandKW;
		val2.offpeaktime2 = val4.OffPeakDemandDate;
		val2.flowmoney2 = val2.peakmoney2 + val2.offpeakmoney2 + val2.halfpeakmoney2;
		val2.abmoney2 = val2.basicmoney2 + val2.flowmoney2;
		if (_Source == "Tag")
		{
			text = "SELECT tbid,tagnm,eid FROM DIAE_tag WHERE tid=" + Common._Addquotation(_kvarhtid);
			dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable2.Rows.Count > 0)
			{
				table2 = "DIAE_vwdata";
				tagnm2 = dataTable2.Rows[0]["tagnm"].ToString();
				eid2 = dataTable2.Rows[0]["eid"].ToString();
			}
		}
		num22 = _GetPFt(_kvarhtid, table2, eid2, tagnm2, _SDATE, _EDATE, _Source);
		val2.labelpowerfactor2 = Math.Round(num22 * 100.0, 2);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			string[] array = hvactid.Split(';');
			for (int num76 = 0; num76 <= dataTable.Rows.Count - 1; num76++)
			{
				if (dataTable.Rows[num76][0].ToString().Split('~').Length != 2)
				{
					continue;
				}
				for (int num77 = 0; num77 <= array.Length - 1; num77++)
				{
					if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
					{
						num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num16 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num16 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num77], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num76][0].ToString().Split('~')[0], dataTable.Rows[num76][0].ToString().Split('~')[1], _Source, "0");
					}
				}
			}
		}
		val2.hvacmoney2 = Math.Round(0.0 - (num16 * Convert.ToDouble(val3.v8) + num17 * Convert.ToDouble(val3.v19) + num18 * Convert.ToDouble(val3.v10) + num19 * Convert.ToDouble(val3.v21) + num20 * Convert.ToDouble(val3.v11) + num21 * Convert.ToDouble(val3.v22)) * 0.25, 0);
		if (val2.labelpowerfactor2 - val.pfvalue > 0.0)
		{
			val2.pfmoney2 = Math.Round((val.pfvalue - val2.labelpowerfactor2) * val.pfvalueh * (val2.basicmoney2 + val2.flowmoney2 + val2.hvacmoney2), 0);
		}
		else
		{
			val2.pfmoney2 = Math.Round((val.pfvalue - val2.labelpowerfactor2) * val.pfvaluel * (val2.basicmoney2 + val2.flowmoney2 + val2.hvacmoney2), 0);
		}
		val2.totalmoney2 = val2.abmoney2 + val2.hvacmoney2 + val2.pfmoney2;
		val2.labelcontract3 = num;
		val3 = _GetBillMoneyParameter(stype, "1");
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			double num78 = num * Convert.ToDouble(val3.v13) + num2 * Convert.ToDouble(val3.v14);
			num6 = num3 * Convert.ToDouble(val3.v15) + num4 * Convert.ToDouble(val3.v16) - Convert.ToDouble(val3.v15) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num78 + num6;
			value4 = ((num5 < 0.0) ? 0.0 : num5);
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			double num79 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num79 + num6;
			value4 = num5;
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			double num80 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num80 + num6;
			double num81 = num * Convert.ToDouble(val3.v13) + num2 * Convert.ToDouble(val3.v14);
			num8 = num3 * Convert.ToDouble(val3.v15) + num4 * Convert.ToDouble(val3.v16) - Convert.ToDouble(val3.v15) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num81 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan3.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan3.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			double num82 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num82 + num6;
			double num83 = num * Convert.ToDouble(val3.v13) + num2 * Convert.ToDouble(val3.v14);
			num8 = num3 * Convert.ToDouble(val3.v15) + num4 * Convert.ToDouble(val3.v16) - Convert.ToDouble(val3.v15) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num83 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan2.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan2.Days)) / (double)(timeSpan5.Days + 1);
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			double num84 = num * Convert.ToDouble(val3.v1) + num2 * Convert.ToDouble(val3.v2);
			num6 = num3 * Convert.ToDouble(val3.v3) + num4 * Convert.ToDouble(val3.v4) - Convert.ToDouble(val3.v3) * (num + num2) * 0.5;
			num6 = ((num6 < 0.0) ? 0.0 : num6);
			num5 = num84 + num6;
			double num85 = num * Convert.ToDouble(val3.v13) + num2 * Convert.ToDouble(val3.v14);
			num8 = num3 * Convert.ToDouble(val3.v15) + num4 * Convert.ToDouble(val3.v16) - Convert.ToDouble(val3.v15) * (num + num2) * 0.5;
			num8 = ((num8 < 0.0) ? 0.0 : num8);
			num7 = num85 + num8;
			value4 = num5 * (double)(Math.Abs(timeSpan6.Days) + 1) / (double)(timeSpan5.Days + 1) + num7 * (double)(timeSpan5.Days - Math.Abs(timeSpan6.Days)) / (double)(timeSpan5.Days + 1);
		}
		val2.basicmoney3 = Math.Round(value4, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_Peak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num11 = 0.0;
		num10 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			num11 = 0.0;
			num10 = 0.0;
			for (int num86 = 0; num86 <= dataTable.Rows.Count - 1; num86++)
			{
				if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
				{
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
				{
					num10 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
				{
					num10 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
				{
					num10 += _GetKWH_Assign(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
				else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
				{
					num10 += _GetKWH_Assign(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
					num11 += _GetKWH_Assign(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num86][0].ToString().Split('~')[0], dataTable.Rows[num86][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num9 = num10 + num11;
		val2.peakkwh3 = num9;
		val2.peakmoney3 = Math.Round(num10 * Convert.ToDouble(val3.v5) + num11 * Convert.ToDouble(val3.v17), 0);
		val4 = _GetDemandInfo(_kwtid, table, eid, tagnm, _SDATE, _EDATE, _Source, "1");
		val2.peakdemand3 = val4.PeakDemandKW;
		val2.peaktime3 = val4.PeakDemandDate;
		text = " SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer15_HalfPeak%' AND position( 'E' in pnm ) =0 AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num13 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num87 = 0; num87 <= dataTable.Rows.Count - 1; num87++)
			{
				if ((timeSpan4.Days >= 0 || timeSpan2.Days >= 0) && (timeSpan3.Days <= 0 || timeSpan.Days <= 0))
				{
					if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num13 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num87][0].ToString().Split('~')[0], dataTable.Rows[num87][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num13 += _GetKWH_Assign(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num87][0].ToString().Split('~')[0], dataTable.Rows[num87][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num13 += _GetKWH_Assign(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num87][0].ToString().Split('~')[0], dataTable.Rows[num87][0].ToString().Split('~')[1], _Source);
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num13 += _GetKWH_Assign(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num87][0].ToString().Split('~')[0], dataTable.Rows[num87][0].ToString().Split('~')[1], _Source);
					}
				}
			}
			val2.halfpeakkwh3_assign = num13;
		}
		val2.half15peakkwh3 = val2.halfpeakkwh3_assign + val2.halfpeakkwh3_notassign;
		val2.half15peakmoney3 = Math.Round(val2.halfpeakkwh3_assign * Convert.ToDouble(val3.v6) + val2.halfpeakkwh3_notassign * Convert.ToDouble(val3.v7), 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE 'Summer6_HalfPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num14 = 0.0;
		num13 = 0.0;
		if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
		{
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num88 = 0; num88 <= dataTable.Rows.Count - 1; num88++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num88][0].ToString().Split('~')[0], dataTable.Rows[num88][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num89 = 0; num89 <= dataTable.Rows.Count - 1; num89++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num89][0].ToString().Split('~')[0], dataTable.Rows[num89][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num90 = 0; num90 <= dataTable.Rows.Count - 1; num90++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num90][0].ToString().Split('~')[0], dataTable.Rows[num90][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num91 = 0; num91 <= dataTable.Rows.Count - 1; num91++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num91][0].ToString().Split('~')[0], dataTable.Rows[num91][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num92 = 0; num92 <= dataTable.Rows.Count - 1; num92++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num92][0].ToString().Split('~')[0], dataTable.Rows[num92][0].ToString().Split('~')[1], _Source);
				}
			}
			num11 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num93 = 0; num93 <= dataTable.Rows.Count - 1; num93++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num93][0].ToString().Split('~')[0], dataTable.Rows[num93][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
		{
			num13 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num94 = 0; num94 <= dataTable.Rows.Count - 1; num94++)
				{
					num13 += _GetKWH6(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num94][0].ToString().Split('~')[0], dataTable.Rows[num94][0].ToString().Split('~')[1], _Source);
				}
			}
			num14 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				for (int num95 = 0; num95 <= dataTable.Rows.Count - 1; num95++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num95][0].ToString().Split('~')[0], dataTable.Rows[num95][0].ToString().Split('~')[1], _Source);
				}
				for (int num96 = 0; num96 <= dataTable.Rows.Count - 1; num96++)
				{
					num14 += _GetKWH6(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num96][0].ToString().Split('~')[0], dataTable.Rows[num96][0].ToString().Split('~')[1], _Source);
				}
			}
		}
		num12 = num13 + num14;
		val2.half6peakkwh3 = num12;
		val2.half6peakmoney3 = Math.Round(num13 * Convert.ToDouble(val3.v10) + num14 * Convert.ToDouble(val3.v22), 0);
		val2.halfpeakkwh3 = val2.halfpeakkwh3_assign + val2.halfpeakkwh3_notassign + val2.half6peakkwh3;
		val2.halfpeakmoney3 = Math.Round(val2.half15peakmoney3 + val2.half6peakmoney3, 0);
		text = "SELECT vl FROM DIAE_pmt WHERE pnm LIKE '%OffPeak%' AND kid=" + Common._Addquotation(vKID);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out error);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			for (int num97 = 0; num97 <= dataTable.Rows.Count - 1; num97++)
			{
				if (dataTable.Rows[num97][0].ToString().Split('~').Length == 2)
				{
					if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
					{
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num16 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(_tid, table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num97][0].ToString().Split('~')[0], dataTable.Rows[num97][0].ToString().Split('~')[1], _Source, "0");
					}
				}
			}
		}
		num15 = num16 + num18 + num20 + num14;
		val2.offpeakkwh3 = num15;
		val2.offpeakmoney3 = Math.Round(num16 * Convert.ToDouble(val3.v9) + num17 * Convert.ToDouble(val3.v21) + num18 * Convert.ToDouble(val3.v11) + num19 * Convert.ToDouble(val3.v23) + num20 * Convert.ToDouble(val3.v12) + num21 * Convert.ToDouble(val3.v24), 0);
		val2.offpeakdemand3 = val4.OffPeakDemandKW;
		val2.offpeaktime3 = val4.OffPeakDemandDate;
		val2.flowmoney3 = val2.peakmoney3 + val2.offpeakmoney3 + val2.halfpeakmoney3;
		val2.abmoney3 = val2.basicmoney3 + val2.flowmoney3;
		if (_Source == "Tag")
		{
			text = "SELECT tbid,tagnm,eid FROM DIAE_tag WHERE tid=" + Common._Addquotation(_kvarhtid);
			dataTable2 = ADODBInterface.OpenDataTable(vConnStr, text, out error);
			if (dataTable2.Rows.Count > 0)
			{
				table2 = "DIAE_vwdata";
				tagnm2 = dataTable2.Rows[0]["tagnm"].ToString();
				eid2 = dataTable2.Rows[0]["eid"].ToString();
			}
		}
		num22 = _GetPFt(_kvarhtid, table2, eid2, tagnm2, _SDATE, _EDATE, _Source);
		val2.labelpowerfactor3 = Math.Round(num22 * 100.0, 2);
		num17 = 0.0;
		num19 = 0.0;
		num21 = 0.0;
		num16 = 0.0;
		num18 = 0.0;
		num20 = 0.0;
		if (dataTable.Rows.Count > 0)
		{
			string[] array = hvactid.Split(';');
			for (int num98 = 0; num98 <= dataTable.Rows.Count - 1; num98++)
			{
				if (dataTable.Rows[num98][0].ToString().Split('~').Length != 2)
				{
					continue;
				}
				for (int num99 = 0; num99 <= array.Length - 1; num99++)
				{
					if ((timeSpan4.Days < 0 && timeSpan2.Days < 0) || (timeSpan3.Days > 0 && timeSpan.Days > 0))
					{
						num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days >= 0 && timeSpan.Days >= 0)
					{
						num16 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days <= 0)
					{
						num16 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
					}
					else if (timeSpan4.Days < 0 && timeSpan.Days > 0)
					{
						num16 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num18 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
						num20 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, value2.ToString("yyyy/MM/dd"), value3.ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, _SDATE, value2.AddDays(-1.0).ToString("yyyy/MM/dd"), dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
						num17 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "1,2,3,4,5");
						num19 += _GetKWH_OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "6");
						num21 += _GetKWH_7OffPeak(array[num99], table, eid, tagnm, value3.AddDays(1.0).ToString("yyyy/MM/dd"), _EDATE, dataTable.Rows[num98][0].ToString().Split('~')[0], dataTable.Rows[num98][0].ToString().Split('~')[1], _Source, "0");
					}
				}
			}
		}
		val2.hvacmoney3 = Math.Round(0.0 - (num16 * Convert.ToDouble(val3.v9) + num17 * Convert.ToDouble(val3.v21) + num18 * Convert.ToDouble(val3.v11) + num19 * Convert.ToDouble(val3.v23) + num20 * Convert.ToDouble(val3.v12) + num21 * Convert.ToDouble(val3.v24)) * 0.25, 0);
		val2.totalmoney2 = val2.abmoney2 + val2.hvacmoney2 + val2.pfmoney2;
		if (val2.labelpowerfactor3 - val.pfvalue > 0.0)
		{
			val2.pfmoney3 = Math.Round((val.pfvalue - val2.labelpowerfactor3) * val.pfvalueh * (val2.basicmoney3 + val2.flowmoney3 + val2.hvacmoney3), 0);
		}
		else
		{
			val2.pfmoney3 = Math.Round((val.pfvalue - val2.labelpowerfactor3) * val.pfvaluel * (val2.basicmoney3 + val2.flowmoney3 + val2.hvacmoney3), 0);
		}
		val2.totalmoney3 = val2.abmoney3 + val2.hvacmoney3 + val2.pfmoney3;
		return JsonConvert.SerializeObject((object)val2);
	}

	public static BillOthers _GetBillOtherParameter()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		BillOthers val = new BillOthers();
		string pSql = "SELECT vl,pnm FROM  DIAE_pmt WHERE pnm IN ('SummerDate','ContractCapacity','NonSummerContractCapacity','HalfPeakContractCapacity','OffPeakContractCapacity','PowerFactorValue','PowerFactorValueH','PowerFactorValueL') AND kid = " + Common._Addquotation(vKID);
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, pSql, out error);
		DataRow[] array = dataTable.Select("pnm='ContractCapacity'");
		if (array.Count() > 0)
		{
			val.ContractCapacity = array[0].ItemArray[0].ToString();
		}
		array = dataTable.Select("pnm='SummerDate'");
		if (array.Count() > 0 && array[0].ItemArray[0].ToString().Split(':').Length == 2)
		{
			val.SummerDate_S = array[0].ItemArray[0].ToString().Split(':')[0].Replace("/", "-");
			val.SummerDate_E = array[0].ItemArray[0].ToString().Split(':')[1].Replace("/", "-");
		}
		array = dataTable.Select("pnm='NonSummerContractCapacity'");
		if (array.Count() > 0)
		{
			val.NonSummerContractCapacity = array[0].ItemArray[0].ToString();
		}
		array = dataTable.Select("pnm='HalfPeakContractCapacity'");
		if (array.Count() > 0)
		{
			val.HalfPeakContractCapacity = array[0].ItemArray[0].ToString();
		}
		array = dataTable.Select("pnm='OffPeakContractCapacity'");
		if (array.Count() > 0)
		{
			val.OffPeakContractCapacity = array[0].ItemArray[0].ToString();
		}
		array = dataTable.Select("pnm='PowerFactorValue'");
		if (array.Count() > 0)
		{
			val.pfvalue = Convert.ToDouble(array[0].ItemArray[0].ToString());
		}
		array = dataTable.Select("pnm='PowerFactorValueH'");
		if (array.Count() > 0)
		{
			val.pfvalueh = Convert.ToDouble(array[0].ItemArray[0].ToString());
		}
		array = dataTable.Select("pnm='PowerFactorValueL'");
		if (array.Count() > 0)
		{
			val.pfvaluel = Convert.ToDouble(array[0].ItemArray[0].ToString());
		}
		return val;
	}

	public static BillTimeMoneyModel _GetBillMoneyParameter(string stype, string subtype)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		string pSql = "SELECT * FROM DIAE_eb WHERE ebmapid IN( SELECT ebmapid FROM DIAE_ebmap WHERE ebstyid =" + Common._Addquotation(subtype) + " AND ebtyid=" + Common._Addquotation(stype) + " ) AND cty='TW'";
		dataTable = ADODBInterface.OpenDataTable(vConnStr, pSql, out error);
		return new BillTimeMoneyModel
		{
			v1 = ((dataTable.Rows[0]["v1"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v1"].ToString()),
			v2 = ((dataTable.Rows[0]["v2"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v2"].ToString()),
			v3 = ((dataTable.Rows[0]["v3"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v3"].ToString()),
			v4 = ((dataTable.Rows[0]["v4"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v4"].ToString()),
			v5 = ((dataTable.Rows[0]["v5"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v5"].ToString()),
			v6 = ((dataTable.Rows[0]["v6"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v6"].ToString()),
			v7 = ((dataTable.Rows[0]["v7"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v7"].ToString()),
			v8 = ((dataTable.Rows[0]["v8"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v8"].ToString()),
			v9 = ((dataTable.Rows[0]["v9"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v9"].ToString()),
			v10 = ((dataTable.Rows[0]["v10"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v10"].ToString()),
			v11 = ((dataTable.Rows[0]["v11"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v11"].ToString()),
			v12 = ((dataTable.Rows[0]["v12"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v12"].ToString()),
			v13 = ((dataTable.Rows[0]["v13"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v13"].ToString()),
			v14 = ((dataTable.Rows[0]["v14"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v14"].ToString()),
			v15 = ((dataTable.Rows[0]["v15"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v15"].ToString()),
			v16 = ((dataTable.Rows[0]["v16"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v16"].ToString()),
			v17 = ((dataTable.Rows[0]["v17"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v17"].ToString()),
			v18 = ((dataTable.Rows[0]["v18"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v18"].ToString()),
			v19 = ((dataTable.Rows[0]["v19"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v19"].ToString()),
			v20 = ((dataTable.Rows[0]["v20"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v20"].ToString()),
			v21 = ((dataTable.Rows[0]["v21"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v21"].ToString()),
			v22 = ((dataTable.Rows[0]["v22"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v22"].ToString()),
			v23 = ((dataTable.Rows[0]["v23"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v23"].ToString()),
			v24 = ((dataTable.Rows[0]["v24"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v24"].ToString()),
			v25 = ((dataTable.Rows[0]["v25"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v25"].ToString()),
			v26 = ((dataTable.Rows[0]["v26"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v26"].ToString()),
			v27 = ((dataTable.Rows[0]["v27"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v27"].ToString()),
			v28 = ((dataTable.Rows[0]["v28"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v28"].ToString()),
			v29 = ((dataTable.Rows[0]["v29"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v29"].ToString()),
			v30 = ((dataTable.Rows[0]["v30"] == DBNull.Value) ? "0" : dataTable.Rows[0]["v30"].ToString())
		};
	}
}
