using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;
using DiaConst;
using Lib.Domain.MapModels;

public class DiaAM_EBillModel
{
	private enum _TIDX_
	{
		H,
		D,
		M,
		Y
	}

	private readonly string _CONN_ = DaoConst.ConnString;

	private string _kid = string.Empty;

	private int _ctype;

	private int _subtype;

	private double _brcc;

	private double _maxccd;

	private double _maxhpd;

	private double _maxstd;

	private double _maxopd;

	private double? _bfee;

	private double? _cfee;

	private double _mcfee;

	private double _penalty;

	private double? _kwh;

	private double _pkwh;

	private double _hpkwh;

	private double _sthpkwh;

	private double _opkwh;

	private double _pft;

	private double _pfstd;

	private double _pflpct;

	private double _pfhpct;

	private double _pffreepct;

	private string _color = "";

	private DataTable _br = new DataTable();

	private DateTime _stime;

	private DateTime _etime;

	private readonly string[] _TBLTYPES_ = new string[4] { "_h", "_d", "_m", "_y" };

	private string error = "";

	public DiaAM_EBillModel()
	{
	}

	public DiaAM_EBillModel(string kid, int ctype, int subtype)
	{
		_kid = kid;
		_ctype = ctype;
		_subtype = subtype;
		_GenBillingModel();
		_GetOtherParams();
	}

	internal void SetTimeRange(DateTime start, DateTime end)
	{
		_stime = start;
		_etime = end;
	}

	internal void Init()
	{
		double num = 0.0;
		_maxopd = 0.0;
		double maxstd = num;
		num = 0.0;
		_maxstd = maxstd;
		double maxhpd = num;
		num = 0.0;
		_maxhpd = maxhpd;
		_maxccd = num;
		num = 0.0;
		_opkwh = 0.0;
		double sthpkwh = num;
		num = 0.0;
		_sthpkwh = sthpkwh;
		double hpkwh = num;
		num = 0.0;
		_hpkwh = hpkwh;
		_pkwh = num;
		_mcfee = 0.0;
		_penalty = 0.0;
	}

	internal double? GetBscFee()
	{
		return _bfee;
	}

	internal double? GetCurFee()
	{
		return _cfee;
	}

	internal double? GetMonCurFee()
	{
		return _mcfee;
	}

	internal double? GetConsums()
	{
		return _kwh;
	}

	internal string GetColor()
	{
		return _color;
	}

	private void _GetOtherParams()
	{
		string pSql = "SELECT vl FROM DIAE_pmt WHERE pnm = 'PowerFactorValue' ";
		string data = ADODBInterface.GetData(_CONN_, pSql, out error);
		if (data.Trim().Length > 0)
		{
			_pfstd = double.Parse(data);
		}
		pSql = "SELECT vl FROM DIAE_pmt WHERE pnm = 'PowerFactorValueL' ";
		data = ADODBInterface.GetData(_CONN_, pSql, out error);
		if (data.Trim().Length > 0)
		{
			_pflpct = double.Parse(data);
		}
		pSql = "SELECT vl FROM DIAE_pmt WHERE pnm = 'PowerFactorValueH' ";
		data = ADODBInterface.GetData(_CONN_, pSql, out error);
		if (data.Trim().Length > 0)
		{
			_pfhpct = double.Parse(data);
		}
		pSql = "SELECT vl FROM DIAE_pmt WHERE pnm = 'PowerFactorValueFree' ";
		data = ADODBInterface.GetData(_CONN_, pSql, out error);
		if (data.Trim().Length > 0)
		{
			_pffreepct = double.Parse(data);
		}
	}

	private BillTimeMoneyModel _GetParams(int subtype, int ctype)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SELECT * FROM DIAE_eb WHERE ebmapid IN");
		stringBuilder.AppendFormat(" (SELECT ebmapid FROM DIAE_ebmap WHERE ebstyid = {0}", ctype);
		stringBuilder.AppendFormat(" AND ebtyid = {0} )  AND del='0'", subtype);
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		if (DiaDbgUtil.ASRT_RETURN(dataTable != null && 1 == dataTable.Rows.Count))
		{
			return new BillTimeMoneyModel();
		}
		BillTimeMoneyModel val = new BillTimeMoneyModel();
		DataRow dataRow = dataTable.Rows[0];
		PropertyInfo[] properties = ((object)val).GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (dataRow.Table.Columns.Contains(propertyInfo.Name))
			{
				bool flag = DBNull.Value == dataRow[propertyInfo.Name];
				propertyInfo.SetValue(val, flag ? "0.0" : dataRow[propertyInfo.Name].ToString(), null);
			}
		}
		return val;
	}

	private void _GenBillingModel()
	{
		_br = new DataTable();
		_br.Columns.Add("type", typeof(string));
		_br.Columns.Add("value", typeof(string));
		_br.Columns.Add("s_rate", typeof(double));
		_br.Columns.Add("ns_rate", typeof(double));
		BillTimeMoneyModel val = _GetParams(_subtype, _ctype);
		string format = "SELECT pnm, vl FROM DIAE_pmt WHERE pnm LIKE '{0}' ";
		string pSql = string.Format(format, "ContractCapacity%");
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, pSql, out error);
		if (1 == dataTable.Rows.Count && dataTable.Rows[0]["vl"].ToString().Trim().Length > 0)
		{
			DataRow dataRow = dataTable.Rows[0];
			DataRow dataRow2 = _br.NewRow();
			dataRow2[0] = dataRow["pnm"].ToString();
			dataRow2[1] = dataRow["vl"].ToString();
			_brcc = double.Parse(dataRow["vl"].ToString());
			switch (_ctype)
			{
			default:
				dataRow2[2] = 0.0;
				dataRow2[3] = 0.0;
				break;
			case 1:
				dataRow2[2] = double.Parse((val.v1.Trim().Length == 0) ? "0" : val.v1);
				dataRow2[3] = double.Parse((val.v10.Trim().Length == 0) ? "0" : val.v10);
				break;
			case 2:
				dataRow2[2] = double.Parse((val.v1.Trim().Length == 0) ? "0" : val.v1);
				dataRow2[3] = double.Parse((val.v12.Trim().Length == 0) ? "0" : val.v12);
				break;
			case 3:
				dataRow2[2] = double.Parse((val.v1.Trim().Length == 0) ? "0" : val.v1);
				dataRow2[3] = double.Parse((val.v13.Trim().Length == 0) ? "0" : val.v13);
				break;
			}
			_br.Rows.Add(dataRow2);
		}
		else
		{
			DiaDbgUtil.ASRT(condition: false);
		}
		pSql = string.Format(format, "NonSummerContractCapacity%");
		dataTable = ADODBInterface.OpenDataTable(_CONN_, pSql, out error);
		if (1 == dataTable.Rows.Count && dataTable.Rows[0]["vl"].ToString().Trim().Length > 0)
		{
			DataRow dataRow3 = dataTable.Rows[0];
			DataRow dataRow4 = _br.NewRow();
			dataRow4[0] = dataRow3["pnm"].ToString();
			dataRow4[1] = dataRow3["vl"].ToString();
			switch (_ctype)
			{
			default:
				dataRow4[2] = 0.0;
				dataRow4[3] = 0.0;
				break;
			case 1:
				dataRow4[2] = double.Parse((val.v2.Trim().Length == 0) ? "0" : val.v2);
				dataRow4[3] = double.Parse((val.v11.Trim().Length == 0) ? "0" : val.v11);
				break;
			case 2:
				dataRow4[2] = double.Parse((val.v2.Trim().Length == 0) ? "0" : val.v2);
				dataRow4[3] = double.Parse((val.v13.Trim().Length == 0) ? "0" : val.v13);
				break;
			case 3:
				dataRow4[2] = double.Parse((val.v2.Trim().Length == 0) ? "0" : val.v2);
				dataRow4[3] = double.Parse((val.v14.Trim().Length == 0) ? "0" : val.v14);
				break;
			}
			_br.Rows.Add(dataRow4);
		}
		pSql = string.Format(format, "HalfPeakContractCapacity%");
		dataTable = ADODBInterface.OpenDataTable(_CONN_, pSql, out error);
		if (1 == dataTable.Rows.Count && dataTable.Rows[0]["vl"].ToString().Trim().Length > 0)
		{
			DataRow dataRow5 = dataTable.Rows[0];
			DataRow dataRow6 = _br.NewRow();
			dataRow6[0] = dataRow5["pnm"].ToString();
			dataRow6[1] = dataRow5["vl"].ToString();
			switch (_ctype)
			{
			default:
				dataRow6[2] = 0.0;
				dataRow6[3] = 0.0;
				break;
			case 1:
				dataRow6[2] = double.Parse((val.v3.Trim().Length == 0) ? "0" : val.v3);
				dataRow6[3] = double.Parse((val.v12.Trim().Length == 0) ? "0" : val.v12);
				break;
			case 2:
				dataRow6[2] = double.Parse((val.v3.Trim().Length == 0) ? "0" : val.v3);
				dataRow6[3] = double.Parse((val.v14.Trim().Length == 0) ? "0" : val.v14);
				break;
			case 3:
				dataRow6[2] = double.Parse((val.v3.Trim().Length == 0) ? "0" : val.v3);
				dataRow6[3] = double.Parse((val.v15.Trim().Length == 0) ? "0" : val.v15);
				break;
			}
			_br.Rows.Add(dataRow6);
		}
		pSql = string.Format(format, "OffPeakContractCapacity%");
		dataTable = ADODBInterface.OpenDataTable(_CONN_, pSql, out error);
		if (1 == dataTable.Rows.Count && dataTable.Rows[0]["vl"].ToString().Trim().Length > 0)
		{
			DataRow dataRow7 = dataTable.Rows[0];
			DataRow dataRow8 = _br.NewRow();
			dataRow8[0] = dataRow7["pnm"].ToString();
			dataRow8[1] = dataRow7["vl"].ToString();
			switch (_ctype)
			{
			default:
				dataRow8[2] = 0.0;
				dataRow8[3] = 0.0;
				break;
			case 1:
				dataRow8[2] = double.Parse((val.v4.Trim().Length == 0) ? "0" : val.v4);
				dataRow8[3] = double.Parse((val.v13.Trim().Length == 0) ? "0" : val.v13);
				break;
			case 2:
				dataRow8[2] = double.Parse((val.v4.Trim().Length == 0) ? "0" : val.v4);
				dataRow8[3] = double.Parse((val.v15.Trim().Length == 0) ? "0" : val.v15);
				break;
			case 3:
				dataRow8[2] = double.Parse((val.v4.Trim().Length == 0) ? "0" : val.v4);
				dataRow8[3] = double.Parse((val.v16.Trim().Length == 0) ? "0" : val.v16);
				break;
			}
			_br.Rows.Add(dataRow8);
		}
		switch (_ctype)
		{
		case 1:
		{
			string format3 = "SELECT pnm, vl FROM DIAE_pmt WHERE pnm LIKE '{0}'";
			string pSql3 = string.Format(format3, "Summer15_2Peak%");
			foreach (DataRow row in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
			{
				DataRow dataRow34 = _br.NewRow();
				dataRow34[0] = row["pnm"].ToString();
				dataRow34[1] = row["vl"].ToString();
				dataRow34[2] = double.Parse((val.v5.Trim().Length == 0) ? "0" : val.v5);
				dataRow34[3] = double.Parse((val.v20.Trim().Length == 0) ? "0" : val.v20);
				_br.Rows.Add(dataRow34);
			}
			format3 = "SELECT pnm, vl FROM DIAE_pmt WHERE pnm LIKE '{0}'";
			pSql3 = string.Format(format3, "NonSummer15_2Peak%");
			foreach (DataRow row2 in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
			{
				DataRow dataRow36 = _br.NewRow();
				dataRow36[0] = row2["pnm"].ToString();
				dataRow36[1] = row2["vl"].ToString();
				dataRow36[2] = double.Parse((val.v5.Trim().Length == 0) ? "0" : val.v5);
				dataRow36[3] = double.Parse((val.v20.Trim().Length == 0) ? "0" : val.v20);
				_br.Rows.Add(dataRow36);
			}
			pSql3 = string.Format(format3, "Summer15_2OffPeak%");
			foreach (DataRow row3 in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
			{
				DataRow dataRow38 = _br.NewRow();
				dataRow38[0] = row3["pnm"].ToString();
				dataRow38[1] = row3["vl"].ToString();
				dataRow38[2] = double.Parse((val.v6.Trim().Length == 0) ? "0" : val.v6);
				dataRow38[3] = double.Parse((val.v22.Trim().Length == 0) ? "0" : val.v22);
				_br.Rows.Add(dataRow38);
			}
			pSql3 = string.Format(format3, "NonSummer15_2OffPeak%");
			foreach (DataRow row4 in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
			{
				DataRow dataRow40 = _br.NewRow();
				dataRow40[0] = row4["pnm"].ToString();
				dataRow40[1] = row4["vl"].ToString();
				dataRow40[2] = double.Parse((val.v6.Trim().Length == 0) ? "0" : val.v6);
				dataRow40[3] = double.Parse((val.v22.Trim().Length == 0) ? "0" : val.v22);
				_br.Rows.Add(dataRow40);
			}
			pSql3 = string.Format(format3, "Summer6_2HalfPeak%");
			foreach (DataRow row5 in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
			{
				DataRow dataRow42 = _br.NewRow();
				dataRow42[0] = row5["pnm"].ToString();
				dataRow42[1] = row5["vl"].ToString();
				dataRow42[2] = double.Parse((val.v7.Trim().Length == 0) ? "0" : val.v7);
				dataRow42[3] = double.Parse((val.v24.Trim().Length == 0) ? "0" : val.v24);
				_br.Rows.Add(dataRow42);
			}
			pSql3 = string.Format(format3, "NonSummer6_2HalfPeak%");
			foreach (DataRow row6 in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
			{
				DataRow dataRow44 = _br.NewRow();
				dataRow44[0] = row6["pnm"].ToString();
				dataRow44[1] = row6["vl"].ToString();
				dataRow44[2] = double.Parse((val.v7.Trim().Length == 0) ? "0" : val.v7);
				dataRow44[3] = double.Parse((val.v24.Trim().Length == 0) ? "0" : val.v24);
				_br.Rows.Add(dataRow44);
			}
			pSql3 = string.Format(format3, "Summer6_2OffPeak%");
			foreach (DataRow row7 in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
			{
				DataRow dataRow46 = _br.NewRow();
				dataRow46[0] = row7["pnm"].ToString();
				dataRow46[1] = row7["vl"].ToString();
				dataRow46[2] = double.Parse((val.v8.Trim().Length == 0) ? "0" : val.v8);
				dataRow46[3] = double.Parse((val.v26.Trim().Length == 0) ? "0" : val.v26);
				_br.Rows.Add(dataRow46);
			}
			pSql3 = string.Format(format3, "NonSummer6_2OffPeak%");
			foreach (DataRow row8 in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
			{
				DataRow dataRow48 = _br.NewRow();
				dataRow48[0] = row8["pnm"].ToString();
				dataRow48[1] = row8["vl"].ToString();
				dataRow48[2] = double.Parse((val.v8.Trim().Length == 0) ? "0" : val.v8);
				dataRow48[3] = double.Parse((val.v26.Trim().Length == 0) ? "0" : val.v26);
				_br.Rows.Add(dataRow48);
			}
			pSql3 = string.Format(format3, "Summer7_2OffPeak%");
			foreach (DataRow row9 in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
			{
				DataRow dataRow50 = _br.NewRow();
				dataRow50[0] = row9["pnm"].ToString();
				dataRow50[1] = row9["vl"].ToString();
				dataRow50[2] = double.Parse((val.v9.Trim().Length == 0) ? "0" : val.v9);
				dataRow50[3] = double.Parse((val.v18.Trim().Length == 0) ? "0" : val.v18);
				_br.Rows.Add(dataRow50);
			}
			pSql3 = string.Format(format3, "NonSummer7_2OffPeak%");
			{
				foreach (DataRow row10 in ADODBInterface.OpenDataTable(_CONN_, pSql3, out error).Rows)
				{
					DataRow dataRow52 = _br.NewRow();
					dataRow52[0] = row10["pnm"].ToString();
					dataRow52[1] = row10["vl"].ToString();
					dataRow52[2] = double.Parse((val.v9.Trim().Length == 0) ? "0" : val.v9);
					dataRow52[3] = double.Parse((val.v18.Trim().Length == 0) ? "0" : val.v18);
					_br.Rows.Add(dataRow52);
				}
				break;
			}
		}
		case 2:
		{
			string format4 = "SELECT pnm, vl FROM DIAE_pmt WHERE  pnm LIKE '{0}' ";
			string pSql4 = string.Format(format4, "Summer15_Peak%");
			DataTable dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			foreach (DataRow row11 in dataTable3.Rows)
			{
				DataRow dataRow54 = _br.NewRow();
				dataRow54[0] = row11["pnm"].ToString();
				dataRow54[1] = row11["vl"].ToString();
				dataRow54[2] = double.Parse((val.v5.Trim().Length == 0) ? "0" : val.v5);
				dataRow54[3] = double.Parse((val.v16.Trim().Length == 0) ? "0" : val.v16);
				_br.Rows.Add(dataRow54);
			}
			pSql4 = string.Format(format4, "Summer15_HalfPeak%");
			pSql4 += " AND pnm NOT LIKE 'Summer15_HalfPeakE%'";
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			foreach (DataRow row12 in dataTable3.Rows)
			{
				DataRow dataRow56 = _br.NewRow();
				dataRow56[0] = row12["pnm"].ToString();
				dataRow56[1] = row12["vl"].ToString();
				dataRow56[2] = double.Parse((val.v6.Trim().Length == 0) ? "0" : val.v6);
				dataRow56[3] = double.Parse((val.v18.Trim().Length == 0) ? "0" : val.v18);
				_br.Rows.Add(dataRow56);
			}
			pSql4 = string.Format(format4, "NonSummer15_HalfPeak%");
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			if (dataTable3.Rows.Count > 0)
			{
				foreach (DataRow row13 in dataTable3.Rows)
				{
					DataRow dataRow58 = _br.NewRow();
					dataRow58[0] = row13["pnm"].ToString();
					dataRow58[1] = row13["vl"].ToString();
					dataRow58[2] = double.Parse((val.v6.Trim().Length == 0) ? "0" : val.v6);
					dataRow58[3] = double.Parse((val.v18.Trim().Length == 0) ? "0" : val.v18);
					_br.Rows.Add(dataRow58);
				}
			}
			else
			{
				DataRow dataRow59 = _br.NewRow();
				dataRow59[0] = "NonSummer15_HalfPeak1";
				dataRow59[1] = "00:00~00:01";
				dataRow59[2] = double.Parse((val.v6.Trim().Length == 0) ? "0" : val.v6);
				dataRow59[3] = double.Parse((val.v18.Trim().Length == 0) ? "0" : val.v18);
				_br.Rows.Add(dataRow59);
			}
			pSql4 = string.Format(format4, "Summer15_OffPeak%");
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			foreach (DataRow row14 in dataTable3.Rows)
			{
				DataRow dataRow61 = _br.NewRow();
				dataRow61[0] = row14["pnm"].ToString();
				dataRow61[1] = row14["vl"].ToString();
				dataRow61[2] = double.Parse((val.v8.Trim().Length == 0) ? "0" : val.v8);
				dataRow61[3] = double.Parse((val.v24.Trim().Length == 0) ? "0" : val.v24);
				_br.Rows.Add(dataRow61);
			}
			pSql4 = string.Format(format4, "NonSummer15_OffPeak%");
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			foreach (DataRow row15 in dataTable3.Rows)
			{
				DataRow dataRow63 = _br.NewRow();
				dataRow63[0] = row15["pnm"].ToString();
				dataRow63[1] = row15["vl"].ToString();
				dataRow63[2] = double.Parse((val.v8.Trim().Length == 0) ? "0" : val.v8);
				dataRow63[3] = double.Parse((val.v24.Trim().Length == 0) ? "0" : val.v24);
				_br.Rows.Add(dataRow63);
			}
			pSql4 = string.Format(format4, "Summer6_HalfPeak%");
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			foreach (DataRow row16 in dataTable3.Rows)
			{
				DataRow dataRow65 = _br.NewRow();
				dataRow65[0] = row16["pnm"].ToString();
				dataRow65[1] = row16["vl"].ToString();
				dataRow65[2] = double.Parse((val.v9.Trim().Length == 0) ? "0" : val.v9);
				dataRow65[3] = double.Parse((val.v26.Trim().Length == 0) ? "0" : val.v26);
				_br.Rows.Add(dataRow65);
			}
			pSql4 = string.Format(format4, "NonSummer6_HalfPeak%");
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			foreach (DataRow row17 in dataTable3.Rows)
			{
				DataRow dataRow67 = _br.NewRow();
				dataRow67[0] = row17["pnm"].ToString();
				dataRow67[1] = row17["vl"].ToString();
				dataRow67[2] = double.Parse((val.v9.Trim().Length == 0) ? "0" : val.v9);
				dataRow67[3] = double.Parse((val.v26.Trim().Length == 0) ? "0" : val.v26);
				_br.Rows.Add(dataRow67);
			}
			pSql4 = string.Format(format4, "Summer6_OffPeak%");
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			foreach (DataRow row18 in dataTable3.Rows)
			{
				DataRow dataRow69 = _br.NewRow();
				dataRow69[0] = row18["pnm"].ToString();
				dataRow69[1] = row18["vl"].ToString();
				dataRow69[2] = double.Parse((val.v10.Trim().Length == 0) ? "0" : val.v10);
				dataRow69[3] = double.Parse((val.v28.Trim().Length == 0) ? "0" : val.v28);
				_br.Rows.Add(dataRow69);
			}
			pSql4 = string.Format(format4, "NonSummer6_OffPeak%");
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			foreach (DataRow row19 in dataTable3.Rows)
			{
				DataRow dataRow71 = _br.NewRow();
				dataRow71[0] = row19["pnm"].ToString();
				dataRow71[1] = row19["vl"].ToString();
				dataRow71[2] = double.Parse((val.v10.Trim().Length == 0) ? "0" : val.v10);
				dataRow71[3] = double.Parse((val.v28.Trim().Length == 0) ? "0" : val.v28);
				_br.Rows.Add(dataRow71);
			}
			pSql4 = string.Format(format4, "Summer7_OffPeak%");
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			foreach (DataRow row20 in dataTable3.Rows)
			{
				DataRow dataRow73 = _br.NewRow();
				dataRow73[0] = row20["pnm"].ToString();
				dataRow73[1] = row20["vl"].ToString();
				dataRow73[2] = double.Parse((val.v11.Trim().Length == 0) ? "0" : val.v11);
				dataRow73[3] = double.Parse((val.v22.Trim().Length == 0) ? "0" : val.v22);
				_br.Rows.Add(dataRow73);
			}
			pSql4 = string.Format(format4, "NonSummer7_OffPeak%");
			dataTable3 = ADODBInterface.OpenDataTable(_CONN_, pSql4, out error);
			{
				foreach (DataRow row21 in dataTable3.Rows)
				{
					DataRow dataRow75 = _br.NewRow();
					dataRow75[0] = row21["pnm"].ToString();
					dataRow75[1] = row21["vl"].ToString();
					dataRow75[2] = double.Parse((val.v11.Trim().Length == 0) ? "0" : val.v11);
					dataRow75[3] = double.Parse((val.v22.Trim().Length == 0) ? "0" : val.v22);
					_br.Rows.Add(dataRow75);
				}
				break;
			}
		}
		case 3:
		{
			string format2 = "SELECT pnm, vl FROM DIAE_pmt WHERE  pnm LIKE '{0}' ";
			string pSql2 = string.Format(format2, "Summer15_Peak%");
			DataTable dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			if (dataTable2.Rows.Count > 0)
			{
				foreach (DataRow row22 in dataTable2.Rows)
				{
					DataRow dataRow10 = _br.NewRow();
					dataRow10[0] = row22["pnm"].ToString();
					dataRow10[1] = row22["vl"].ToString();
					dataRow10[2] = double.Parse((val.v5.Trim().Length == 0) ? "0" : val.v5);
					dataRow10[3] = double.Parse((val.v17.Trim().Length == 0) ? "0" : val.v17);
					_br.Rows.Add(dataRow10);
				}
			}
			pSql2 = string.Format(format2, "Summer15_HalfPeak%");
			pSql2 += " AND pnm NOT LIKE 'Summer15_HalfPeakE%'";
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row23 in dataTable2.Rows)
			{
				DataRow dataRow12 = _br.NewRow();
				dataRow12[0] = row23["pnm"].ToString();
				dataRow12[1] = row23["vl"].ToString();
				dataRow12[2] = double.Parse((val.v6.Trim().Length == 0) ? "0" : val.v6);
				dataRow12[3] = double.Parse((val.v20.Trim().Length == 0) ? "0" : val.v20);
				_br.Rows.Add(dataRow12);
			}
			pSql2 = string.Format(format2, "Summer15_HalfPeakE%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row24 in dataTable2.Rows)
			{
				DataRow dataRow14 = _br.NewRow();
				dataRow14[0] = row24["pnm"].ToString();
				dataRow14[1] = row24["vl"].ToString();
				dataRow14[2] = double.Parse((val.v7.Trim().Length == 0) ? "0" : val.v7);
				dataRow14[3] = double.Parse((val.v19.Trim().Length == 0) ? "0" : val.v19);
				_br.Rows.Add(dataRow14);
			}
			pSql2 = string.Format(format2, "NonSummer15_HalfPeak%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row25 in dataTable2.Rows)
			{
				DataRow dataRow16 = _br.NewRow();
				dataRow16[0] = row25["pnm"].ToString();
				dataRow16[1] = row25["vl"].ToString();
				dataRow16[2] = double.Parse((val.v6.Trim().Length == 0) ? "0" : val.v6);
				dataRow16[3] = double.Parse((val.v20.Trim().Length == 0) ? "0" : val.v20);
				_br.Rows.Add(dataRow16);
			}
			pSql2 = string.Format(format2, "Summer15_OffPeak%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row26 in dataTable2.Rows)
			{
				DataRow dataRow18 = _br.NewRow();
				dataRow18[0] = row26["pnm"].ToString();
				dataRow18[1] = row26["vl"].ToString();
				dataRow18[2] = double.Parse((val.v9.Trim().Length == 0) ? "0" : val.v9);
				dataRow18[3] = double.Parse((val.v26.Trim().Length == 0) ? "0" : val.v26);
				_br.Rows.Add(dataRow18);
			}
			pSql2 = string.Format(format2, "NonSummer15_OffPeak%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row27 in dataTable2.Rows)
			{
				DataRow dataRow20 = _br.NewRow();
				dataRow20[0] = row27["pnm"].ToString();
				dataRow20[1] = row27["vl"].ToString();
				dataRow20[2] = double.Parse((val.v9.Trim().Length == 0) ? "0" : val.v9);
				dataRow20[3] = double.Parse((val.v26.Trim().Length == 0) ? "0" : val.v26);
				_br.Rows.Add(dataRow20);
			}
			pSql2 = string.Format(format2, "Summer6_HalfPeak%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row28 in dataTable2.Rows)
			{
				DataRow dataRow22 = _br.NewRow();
				dataRow22[0] = row28["pnm"].ToString();
				dataRow22[1] = row28["vl"].ToString();
				dataRow22[2] = double.Parse((val.v10.Trim().Length == 0) ? "0" : val.v10);
				dataRow22[3] = double.Parse((val.v28.Trim().Length == 0) ? "0" : val.v28);
				_br.Rows.Add(dataRow22);
			}
			pSql2 = string.Format(format2, "NonSummer6_HalfPeak%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row29 in dataTable2.Rows)
			{
				DataRow dataRow24 = _br.NewRow();
				dataRow24[0] = row29["pnm"].ToString();
				dataRow24[1] = row29["vl"].ToString();
				dataRow24[2] = double.Parse((val.v10.Trim().Length == 0) ? "0" : val.v10);
				dataRow24[3] = double.Parse((val.v28.Trim().Length == 0) ? "0" : val.v28);
				_br.Rows.Add(dataRow24);
			}
			pSql2 = string.Format(format2, "Summer6_OffPeak%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row30 in dataTable2.Rows)
			{
				DataRow dataRow26 = _br.NewRow();
				dataRow26[0] = row30["pnm"].ToString();
				dataRow26[1] = row30["vl"].ToString();
				dataRow26[2] = double.Parse((val.v11.Trim().Length == 0) ? "0" : val.v11);
				dataRow26[3] = double.Parse((val.v30.Trim().Length == 0) ? "0" : val.v30);
				_br.Rows.Add(dataRow26);
			}
			pSql2 = string.Format(format2, "NonSummer6_OffPeak%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row31 in dataTable2.Rows)
			{
				DataRow dataRow28 = _br.NewRow();
				dataRow28[0] = row31["pnm"].ToString();
				dataRow28[1] = row31["vl"].ToString();
				dataRow28[2] = double.Parse((val.v11.Trim().Length == 0) ? "0" : val.v11);
				dataRow28[3] = double.Parse((val.v30.Trim().Length == 0) ? "0" : val.v30);
				_br.Rows.Add(dataRow28);
			}
			pSql2 = string.Format(format2, "Summer7_OffPeak%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			foreach (DataRow row32 in dataTable2.Rows)
			{
				DataRow dataRow30 = _br.NewRow();
				dataRow30[0] = row32["pnm"].ToString();
				dataRow30[1] = row32["vl"].ToString();
				dataRow30[2] = double.Parse((val.v12.Trim().Length == 0) ? "0" : val.v12);
				dataRow30[3] = double.Parse((val.v24.Trim().Length == 0) ? "0" : val.v24);
				_br.Rows.Add(dataRow30);
			}
			pSql2 = string.Format(format2, "NonSummer7_OffPeak%");
			dataTable2 = ADODBInterface.OpenDataTable(_CONN_, pSql2, out error);
			{
				foreach (DataRow row33 in dataTable2.Rows)
				{
					DataRow dataRow32 = _br.NewRow();
					dataRow32[0] = row33["pnm"].ToString();
					dataRow32[1] = row33["vl"].ToString();
					dataRow32[2] = double.Parse((val.v12.Trim().Length == 0) ? "0" : val.v12);
					dataRow32[3] = double.Parse((val.v24.Trim().Length == 0) ? "0" : val.v24);
					_br.Rows.Add(dataRow32);
				}
				break;
			}
		}
		}
	}

	internal void CalBscFee(DateTime start, int dmode)
	{
		List<DateTime> summerDays = GetSummerDays(_stime.Year, _kid);
		bool flag = start >= summerDays[0] && start <= summerDays[1];
		switch (dmode)
		{
		case 2:
		case 3:
			if (flag)
			{
				DataRow[] array3 = _br.Select("type LIKE 'ContractCapacity%'");
				double num15 = 0.0;
				double num16 = 0.0;
				if (1 == array3.Length)
				{
					num15 = double.Parse(array3[0]["value"].ToString());
					num16 = double.Parse(array3[0]["s_rate"].ToString());
				}
				_bfee = num15 * num16;
				double num17 = 0.0;
				double num18 = 0.0;
				array3 = _br.Select("type LIKE 'NonSummerContractCapacity%'");
				if (1 == array3.Length)
				{
					num17 = double.Parse(array3[0]["value"].ToString());
					num18 = double.Parse(array3[0]["s_rate"].ToString());
				}
				_bfee += num17 * num18;
				double num19 = 0.0;
				double num20 = 0.0;
				array3 = _br.Select("type LIKE 'HalfPeakContractCapacity%'");
				if (1 == array3.Length)
				{
					num19 = double.Parse(array3[0]["value"].ToString());
					num20 = double.Parse(array3[0]["s_rate"].ToString());
				}
				double num21 = 0.0;
				array3 = _br.Select("type LIKE 'OffPeakContractCapacity%'");
				if (1 == array3.Length)
				{
					num21 = double.Parse(array3[0]["value"].ToString());
				}
				double num22 = num19 + num21 - (num15 + num17) * 0.5;
				if (num22 <= 0.0)
				{
					num22 = 0.0;
				}
				_bfee += num22 * num20;
			}
			else
			{
				DataRow[] array4 = _br.Select("type LIKE 'ContractCapacity%'");
				double num23 = 0.0;
				double num24 = 0.0;
				if (1 == array4.Length)
				{
					num23 = double.Parse(array4[0]["value"].ToString());
					num24 = double.Parse(array4[0]["ns_rate"].ToString());
				}
				double num25 = 0.0;
				array4 = _br.Select("type LIKE 'NonSummerContractCapacity%'");
				if (1 == array4.Length)
				{
					num25 = double.Parse(array4[0]["value"].ToString());
				}
				_bfee = (num23 + num25) * num24;
				double num26 = 0.0;
				double num27 = 0.0;
				array4 = _br.Select("type LIKE 'HalfPeakContractCapacity%'");
				if (1 == array4.Length)
				{
					num26 = double.Parse(array4[0]["value"].ToString());
					num27 = double.Parse(array4[0]["ns_rate"].ToString());
				}
				double num28 = 0.0;
				array4 = _br.Select("type LIKE 'OffPeakContractCapacity%'");
				if (1 == array4.Length)
				{
					num28 = double.Parse(array4[0]["value"].ToString());
				}
				double num29 = num26 + num28 - (num23 + num25) * 0.5;
				if (num29 <= 0.0)
				{
					num29 = 0.0;
				}
				_bfee += num29 * num27;
			}
			break;
		case 1:
			if (flag)
			{
				DataRow[] array = _br.Select("type LIKE 'ContractCapacity%'");
				double num = 0.0;
				double num2 = 0.0;
				if (1 == array.Length)
				{
					num = double.Parse(array[0]["value"].ToString());
					num2 = double.Parse(array[0]["s_rate"].ToString());
				}
				_bfee = num * num2;
				double num3 = 0.0;
				array = _br.Select("type LIKE 'NonSummerContractCapacity%'");
				if (1 == array.Length)
				{
					num3 = double.Parse(array[0]["value"].ToString());
				}
				double num4 = 0.0;
				double num5 = 0.0;
				array = _br.Select("type LIKE 'HalfPeakContractCapacity%'");
				if (1 == array.Length)
				{
					num4 = double.Parse(array[0]["value"].ToString());
					num5 = double.Parse(array[0]["s_rate"].ToString());
				}
				double num6 = 0.0;
				array = _br.Select("type LIKE 'OffPeakContractCapacity%'");
				if (1 == array.Length)
				{
					num6 = double.Parse(array[0]["value"].ToString());
				}
				double num7 = num4 + num6 - (num + num3) * 0.5;
				if (num7 <= 0.0)
				{
					num7 = 0.0;
				}
				_bfee += num7 * num5;
			}
			else
			{
				DataRow[] array2 = _br.Select("type LIKE 'ContractCapacity%'");
				double num8 = 0.0;
				double num9 = 0.0;
				if (1 == array2.Length)
				{
					num8 = double.Parse(array2[0]["value"].ToString());
					num9 = double.Parse(array2[0]["ns_rate"].ToString());
				}
				double num10 = 0.0;
				array2 = _br.Select("type LIKE 'NonSummerContractCapacity%'");
				if (1 == array2.Length)
				{
					num10 = double.Parse(array2[0]["value"].ToString());
				}
				_bfee = (num8 + num10) * num9;
				double num11 = 0.0;
				double num12 = 0.0;
				array2 = _br.Select("type LIKE 'HalfPeakContractCapacity%'");
				if (1 == array2.Length)
				{
					num11 = double.Parse(array2[0]["value"].ToString());
					num12 = double.Parse(array2[0]["ns_rate"].ToString());
				}
				double num13 = 0.0;
				array2 = _br.Select("type LIKE 'OffPeakContractCapacity%'");
				if (1 == array2.Length)
				{
					num13 = double.Parse(array2[0]["value"].ToString());
				}
				double num14 = num11 + num13 - (num8 + num10) * 0.5;
				if (num14 <= 0.0)
				{
					num14 = 0.0;
				}
				_bfee += num14 * num12;
			}
			break;
		}
	}

	private bool _IsValidH(double rate, string[] ranges)
	{
		if (DiaDbgUtil.ASRT_RETURN(rate >= 0.0))
		{
			return false;
		}
		if (DiaDbgUtil.ASRT_RETURN(2 == ranges.Length))
		{
			return false;
		}
		TimeSpan timeSpan = TimeSpan.Parse(ranges[0]);
		if ("00:00" == ranges[1])
		{
			ranges[1] = "23:59";
		}
		if ("24:00" == ranges[1])
		{
			ranges[1] = "23:59";
		}
		TimeSpan timeSpan2 = TimeSpan.Parse(ranges[1]);
		TimeSpan timeSpan3 = TimeSpan.Parse(_stime.ToString("HH:mm"));
		if (!(timeSpan > timeSpan3) && !(timeSpan2 <= timeSpan3))
		{
			return true;
		}
		return false;
	}

	private string _GetValH(string eid, string tid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "yyyy-MM-dd HH:mm:ss";
		string format = "SELECT SUM(result) FROM DIAE_vwdata{0} WHERE  tid={1} AND ts BETWEEN '{2}' AND '{3}'";
		stringBuilder.AppendFormat(format, _TBLTYPES_[0], tid, _stime.ToString(text), _stime.AddMinutes(29.0).ToString(text));
		return ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
	}

	internal void CalHour(string eid, string tid, int dmode, bool bPdef)
	{
		List<DateTime> summerDays = GetSummerDays(_stime.Year, _kid);
		if (DiaDbgUtil.ASRT_RETURN((_kid.Trim().Length > 0 && _ctype != 0 && _subtype != 0) ? true : false))
		{
			return;
		}
		_cfee = null;
		_kwh = null;
		_color = "";
		switch (_ctype)
		{
		case 1:
		{
			DataRow[] array2;
			int i;
			if (dmode == 0)
			{
				bool flag7 = _stime >= summerDays[0] && _stime <= summerDays[1];
				DataRow[] array8 = _br.Select("type LIKE 'Summer15_2Peak%'");
				string columnName9 = (flag7 ? "s_rate" : "ns_rate");
				if (array8.Length >= 1 && flag7)
				{
					array2 = array8;
					foreach (DataRow obj20 in array2)
					{
						double num24 = double.Parse(obj20[columnName9].ToString());
						string[] ranges24 = obj20["value"].ToString().Split('~');
						if (_IsValidH(num24, ranges24))
						{
							string text25 = _GetValH(eid, tid);
							if (text25.Trim().Length != 0)
							{
								_kwh = double.Parse(text25);
								_cfee = Math.Round(num24 * _kwh.Value, 2);
								_color = "#FF0000";
								return;
							}
						}
					}
				}
				array8 = _br.Select("type LIKE 'NonSummer15_2Peak%'");
				if (array8.Length >= 1 && !flag7)
				{
					array2 = array8;
					foreach (DataRow obj21 in array2)
					{
						double num25 = double.Parse(obj21[columnName9].ToString());
						string[] ranges25 = obj21["value"].ToString().Split('~');
						if (_IsValidH(num25, ranges25))
						{
							string text26 = _GetValH(eid, tid);
							if (text26.Trim().Length != 0)
							{
								_kwh = double.Parse(text26);
								_cfee = Math.Round(num25 * _kwh.Value, 2);
								_color = "#FF0000";
								return;
							}
						}
					}
				}
				array8 = _br.Select("type LIKE 'Summer15_2OffPeak%'");
				if (array8.Length >= 1 && flag7)
				{
					array2 = array8;
					foreach (DataRow obj22 in array2)
					{
						double num26 = double.Parse(obj22[columnName9].ToString());
						string[] ranges26 = obj22["value"].ToString().Split('~');
						if (_IsValidH(num26, ranges26))
						{
							string text27 = _GetValH(eid, tid);
							if (text27.Trim().Length != 0)
							{
								_kwh = double.Parse(text27);
								_cfee = Math.Round(num26 * _kwh.Value, 2);
								_color = "#008000";
								return;
							}
						}
					}
				}
				array8 = _br.Select("type LIKE 'NonSummer15_2OffPeak%'");
				if (array8.Length < 1 || flag7)
				{
					break;
				}
				array2 = array8;
				i = 0;
				double num27;
				string text28;
				while (true)
				{
					if (i >= array2.Length)
					{
						return;
					}
					DataRow obj23 = array2[i];
					num27 = double.Parse(obj23[columnName9].ToString());
					string[] ranges27 = obj23["value"].ToString().Split('~');
					if (_IsValidH(num27, ranges27))
					{
						text28 = _GetValH(eid, tid);
						if (text28.Trim().Length != 0)
						{
							break;
						}
					}
					i++;
				}
				_kwh = double.Parse(text28);
				_cfee = Math.Round(num27 * _kwh.Value, 2);
				_color = "#008000";
				break;
			}
			if (2 == dmode)
			{
				bool flag8 = _stime >= summerDays[0] && _stime <= summerDays[1];
				DataRow[] array9 = _br.Select("type LIKE 'Summer7_2OffPeak%'");
				if (array9.Length >= 1 && flag8)
				{
					string columnName10 = (flag8 ? "s_rate" : "ns_rate");
					array2 = array9;
					foreach (DataRow obj24 in array2)
					{
						double num28 = double.Parse(obj24[columnName10].ToString());
						string[] ranges28 = obj24["value"].ToString().Split('~');
						if (!_IsValidH(num28, ranges28))
						{
							continue;
						}
						string text29 = _GetValH(eid, tid);
						if (text29.Trim().Length != 0)
						{
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							_kwh = double.Parse(text29);
							_cfee = Math.Round(num28 * _kwh.Value, 2);
							_color = "#008000";
						}
					}
				}
				array9 = _br.Select("type LIKE 'NonSummer7_2OffPeak%'");
				if (array9.Length < 1 || flag8)
				{
					break;
				}
				string columnName11 = (flag8 ? "s_rate" : "ns_rate");
				array2 = array9;
				foreach (DataRow obj25 in array2)
				{
					double num29 = double.Parse(obj25[columnName11].ToString());
					string[] ranges29 = obj25["value"].ToString().Split('~');
					if (!_IsValidH(num29, ranges29))
					{
						continue;
					}
					string text30 = _GetValH(eid, tid);
					if (text30.Trim().Length != 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						_kwh = double.Parse(text30);
						_cfee = Math.Round(num29 * _kwh.Value, 2);
						_color = "#008000";
					}
				}
				break;
			}
			bool flag9 = _stime >= summerDays[0] && _stime <= summerDays[1];
			DataRow[] array10 = _br.Select("type LIKE 'Summer6_2HalfPeak%'");
			string columnName12 = (flag9 ? "s_rate" : "ns_rate");
			if (array10.Length >= 1 && flag9)
			{
				array2 = array10;
				foreach (DataRow obj26 in array2)
				{
					double num30 = double.Parse(obj26[columnName12].ToString());
					string[] ranges30 = obj26["value"].ToString().Split('~');
					if (!_IsValidH(num30, ranges30))
					{
						continue;
					}
					string text31 = _GetValH(eid, tid);
					if (text31.Trim().Length != 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						_kwh = double.Parse(text31);
						_cfee = Math.Round(num30 * _kwh.Value, 2);
						_color = "#FFA500";
						return;
					}
				}
			}
			array10 = _br.Select("type LIKE 'NonSummer6_2HalfPeak%'");
			if (array10.Length >= 1 && !flag9)
			{
				array2 = array10;
				foreach (DataRow obj27 in array2)
				{
					double num31 = double.Parse(obj27[columnName12].ToString());
					string[] ranges31 = obj27["value"].ToString().Split('~');
					if (!_IsValidH(num31, ranges31))
					{
						continue;
					}
					string text32 = _GetValH(eid, tid);
					if (text32.Trim().Length != 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						_kwh = double.Parse(text32);
						_cfee = Math.Round(num31 * _kwh.Value, 2);
						_color = "#FFA500";
						return;
					}
				}
			}
			array10 = _br.Select("type LIKE 'Summer6_2OffPeak%'");
			if (array10.Length >= 1 && flag9)
			{
				array2 = array10;
				foreach (DataRow obj28 in array2)
				{
					double num32 = double.Parse(obj28[columnName12].ToString());
					string[] ranges32 = obj28["value"].ToString().Split('~');
					if (!_IsValidH(num32, ranges32))
					{
						continue;
					}
					string text33 = _GetValH(eid, tid);
					if (text33.Trim().Length != 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						_kwh = double.Parse(text33);
						_cfee = Math.Round(num32 * _kwh.Value, 2);
						_color = "#008000";
						return;
					}
				}
			}
			array10 = _br.Select("type LIKE 'NonSummer6_2OffPeak%'");
			if (array10.Length < 1 || flag9)
			{
				break;
			}
			array2 = array10;
			i = 0;
			double num33;
			string text34;
			while (true)
			{
				if (i >= array2.Length)
				{
					return;
				}
				DataRow obj29 = array2[i];
				num33 = double.Parse(obj29[columnName12].ToString());
				string[] ranges33 = obj29["value"].ToString().Split('~');
				if (_IsValidH(num33, ranges33))
				{
					text34 = _GetValH(eid, tid);
					if (text34.Trim().Length != 0)
					{
						break;
					}
				}
				i++;
			}
			if (!_kwh.HasValue)
			{
				_kwh = 0.0;
			}
			if (!_cfee.HasValue)
			{
				_cfee = 0.0;
			}
			_kwh = double.Parse(text34);
			_cfee = Math.Round(num33 * _kwh.Value, 2);
			_color = "#008000";
			break;
		}
		case 2:
		{
			DataRow[] array2;
			int i;
			if (dmode == 0)
			{
				DataRow[] array5 = _br.Select("type LIKE 'Summer15_Peak%'");
				bool flag4;
				string columnName5 = ((flag4 = _stime >= summerDays[0] && _stime <= summerDays[1]) ? "s_rate" : "ns_rate");
				if (array5.Length >= 1)
				{
					array2 = array5;
					foreach (DataRow dataRow4 in array2)
					{
						if (!flag4)
						{
							continue;
						}
						double num13 = double.Parse(dataRow4[columnName5].ToString());
						string[] ranges13 = dataRow4["value"].ToString().Split('~');
						if (_IsValidH(num13, ranges13))
						{
							string text14 = _GetValH(eid, tid);
							if (text14.Trim().Length != 0)
							{
								_kwh = double.Parse(text14);
								_cfee = Math.Round(num13 * _kwh.Value, 2);
								_color = "#FF0000";
								return;
							}
						}
					}
				}
				array5 = _br.Select("type LIKE 'Summer15_HalfPeak%'");
				if (array5.Length >= 1 && flag4)
				{
					array2 = array5;
					foreach (DataRow obj10 in array2)
					{
						double num14 = double.Parse(obj10[columnName5].ToString());
						string[] ranges14 = obj10["value"].ToString().Split('~');
						if (_IsValidH(num14, ranges14))
						{
							string text15 = _GetValH(eid, tid);
							if (text15.Trim().Length != 0)
							{
								_kwh = double.Parse(text15);
								_cfee = Math.Round(num14 * _kwh.Value, 2);
								_color = "#FFA500";
								return;
							}
						}
					}
				}
				array5 = _br.Select("type LIKE 'NonSummer15_HalfPeak%'");
				if (array5.Length >= 1 && !flag4)
				{
					array2 = array5;
					foreach (DataRow obj11 in array2)
					{
						double num15 = double.Parse(obj11[columnName5].ToString());
						string[] ranges15 = obj11["value"].ToString().Split('~');
						if (_IsValidH(num15, ranges15))
						{
							string text16 = _GetValH(eid, tid);
							if (text16.Trim().Length != 0)
							{
								_kwh = double.Parse(text16);
								_cfee = Math.Round(num15 * _kwh.Value, 2);
								_color = "#FFA500";
								return;
							}
						}
					}
				}
				array5 = _br.Select("type LIKE 'Summer15_OffPeak%'");
				if (array5.Length >= 1 && flag4)
				{
					array2 = array5;
					foreach (DataRow obj12 in array2)
					{
						double num16 = double.Parse(obj12[columnName5].ToString());
						string[] ranges16 = obj12["value"].ToString().Split('~');
						if (_IsValidH(num16, ranges16))
						{
							string text17 = _GetValH(eid, tid);
							if (text17.Trim().Length != 0)
							{
								_kwh = double.Parse(text17);
								_cfee = Math.Round(num16 * _kwh.Value, 2);
								_color = "#008000";
								return;
							}
						}
					}
				}
				array5 = _br.Select("type LIKE 'NonSummer15_OffPeak%'");
				if (array5.Length < 1 || flag4)
				{
					break;
				}
				array2 = array5;
				i = 0;
				double num17;
				string text18;
				while (true)
				{
					if (i >= array2.Length)
					{
						return;
					}
					DataRow obj13 = array2[i];
					num17 = double.Parse(obj13[columnName5].ToString());
					string[] ranges17 = obj13["value"].ToString().Split('~');
					if (_IsValidH(num17, ranges17))
					{
						text18 = _GetValH(eid, tid);
						if (text18.Trim().Length != 0)
						{
							break;
						}
					}
					i++;
				}
				_kwh = double.Parse(text18);
				_cfee = Math.Round(num17 * _kwh.Value, 2);
				_color = "#008000";
				break;
			}
			if (2 == dmode)
			{
				bool flag5 = _stime >= summerDays[0] && _stime <= summerDays[1];
				DataRow[] array6 = _br.Select("type LIKE 'Summer7_OffPeak%'");
				if (array6.Length >= 1)
				{
					string columnName6 = (flag5 ? "s_rate" : "ns_rate");
					if (flag5)
					{
						array2 = array6;
						foreach (DataRow obj14 in array2)
						{
							double num18 = double.Parse(obj14[columnName6].ToString());
							string[] ranges18 = obj14["value"].ToString().Split('~');
							if (!_IsValidH(num18, ranges18))
							{
								continue;
							}
							string text19 = _GetValH(eid, tid);
							if (text19.Trim().Length != 0)
							{
								if (!_kwh.HasValue)
								{
									_kwh = 0.0;
								}
								if (!_cfee.HasValue)
								{
									_cfee = 0.0;
								}
								_kwh = double.Parse(text19);
								_cfee = Math.Round(num18 * _kwh.Value, 2);
								_color = "#008000";
							}
						}
					}
				}
				array6 = _br.Select("type LIKE 'NonSummer7_OffPeak%'");
				if (array6.Length < 1)
				{
					break;
				}
				string columnName7 = (flag5 ? "s_rate" : "ns_rate");
				if (flag5)
				{
					break;
				}
				array2 = array6;
				foreach (DataRow obj15 in array2)
				{
					double num19 = double.Parse(obj15[columnName7].ToString());
					string[] ranges19 = obj15["value"].ToString().Split('~');
					if (!_IsValidH(num19, ranges19))
					{
						continue;
					}
					string text20 = _GetValH(eid, tid);
					if (text20.Trim().Length != 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						_kwh = double.Parse(text20);
						_cfee = Math.Round(num19 * _kwh.Value, 2);
						_color = "#008000";
					}
				}
				break;
			}
			bool flag6 = _stime >= summerDays[0] && _stime <= summerDays[1];
			DataRow[] array7 = _br.Select("type LIKE 'Summer6_HalfPeak%'");
			string columnName8 = (flag6 ? "s_rate" : "ns_rate");
			if (array7.Length >= 1 && flag6)
			{
				array2 = array7;
				foreach (DataRow obj16 in array2)
				{
					double num20 = double.Parse(obj16[columnName8].ToString());
					string[] ranges20 = obj16["value"].ToString().Split('~');
					if (_IsValidH(num20, ranges20))
					{
						string text21 = _GetValH(eid, tid);
						if (text21.Trim().Length != 0)
						{
							_kwh = double.Parse(text21);
							_cfee = Math.Round(num20 * _kwh.Value, 2);
							_color = "#FFA500";
							return;
						}
					}
				}
			}
			array7 = _br.Select("type LIKE 'NonSummer6_HalfPeak%'");
			if (array7.Length >= 1 && !flag6)
			{
				array2 = array7;
				foreach (DataRow obj17 in array2)
				{
					double num21 = double.Parse(obj17[columnName8].ToString());
					string[] ranges21 = obj17["value"].ToString().Split('~');
					if (!_IsValidH(num21, ranges21))
					{
						continue;
					}
					string text22 = _GetValH(eid, tid);
					if (text22.Trim().Length != 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						_kwh = double.Parse(text22);
						_cfee = Math.Round(num21 * _kwh.Value, 2);
						_color = "#FFA500";
						return;
					}
				}
			}
			array7 = _br.Select("type LIKE 'Summer6_OffPeak%'");
			if (array7.Length >= 1 && flag6)
			{
				array2 = array7;
				foreach (DataRow obj18 in array2)
				{
					double num22 = double.Parse(obj18[columnName8].ToString());
					string[] ranges22 = obj18["value"].ToString().Split('~');
					if (!_IsValidH(num22, ranges22))
					{
						continue;
					}
					string text23 = _GetValH(eid, tid);
					if (text23.Trim().Length != 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						_kwh = double.Parse(text23);
						_cfee = Math.Round(num22 * _kwh.Value, 2);
						_color = "#008000";
						return;
					}
				}
			}
			array7 = _br.Select("type LIKE 'NonSummer6_OffPeak%'");
			if (array7.Length < 1 || flag6)
			{
				break;
			}
			array2 = array7;
			i = 0;
			double num23;
			string text24;
			while (true)
			{
				if (i >= array2.Length)
				{
					return;
				}
				DataRow obj19 = array2[i];
				num23 = double.Parse(obj19[columnName8].ToString());
				string[] ranges23 = obj19["value"].ToString().Split('~');
				if (_IsValidH(num23, ranges23))
				{
					text24 = _GetValH(eid, tid);
					if (text24.Trim().Length != 0)
					{
						break;
					}
				}
				i++;
			}
			if (!_kwh.HasValue)
			{
				_kwh = 0.0;
			}
			if (!_cfee.HasValue)
			{
				_cfee = 0.0;
			}
			_kwh = double.Parse(text24);
			_cfee = Math.Round(num23 * _kwh.Value, 2);
			_color = "#008000";
			break;
		}
		case 3:
		{
			DataRow[] array2;
			int i;
			if (dmode == 0)
			{
				DataRow[] array = _br.Select("type LIKE 'Summer15_Peak%'");
				bool flag;
				string columnName = ((flag = _stime >= summerDays[0] && _stime <= summerDays[1]) ? "s_rate" : "ns_rate");
				if (array.Length >= 1)
				{
					array2 = array;
					foreach (DataRow dataRow in array2)
					{
						if (!bPdef || !flag)
						{
							continue;
						}
						double num = double.Parse(dataRow[columnName].ToString());
						string[] ranges = dataRow["value"].ToString().Split('~');
						if (_IsValidH(num, ranges))
						{
							string text = _GetValH(eid, tid);
							if (text.Trim().Length != 0)
							{
								_kwh = double.Parse(text);
								_cfee = Math.Round(num * _kwh.Value, 2);
								_color = "#FF0000";
								return;
							}
						}
					}
				}
				string text2 = "";
				text2 = "type LIKE 'Summer15_HalfPeak%'";
				text2 += " AND type NOT LIKE 'Summer15_HalfPeakE%'";
				array = _br.Select(text2);
				if (array.Length >= 1)
				{
					array2 = array;
					foreach (DataRow dataRow2 in array2)
					{
						if (!bPdef || !flag)
						{
							continue;
						}
						double num2 = double.Parse(dataRow2[columnName].ToString());
						string[] ranges2 = dataRow2["value"].ToString().Split('~');
						if (_IsValidH(num2, ranges2))
						{
							string text3 = _GetValH(eid, tid);
							if (text3.Trim().Length != 0)
							{
								_kwh = double.Parse(text3);
								_cfee = Math.Round(num2 * _kwh.Value, 2);
								_color = "#FFA500";
								return;
							}
						}
					}
				}
				array = _br.Select("type LIKE 'Summer15_HalfPeakE%'");
				if (array.Length >= 1)
				{
					array2 = array;
					foreach (DataRow dataRow3 in array2)
					{
						if (bPdef || !flag)
						{
							continue;
						}
						double num3 = double.Parse(dataRow3[columnName].ToString());
						string[] ranges3 = dataRow3["value"].ToString().Split('~');
						if (_IsValidH(num3, ranges3))
						{
							string text4 = _GetValH(eid, tid);
							if (text4.Trim().Length != 0)
							{
								_kwh = double.Parse(text4);
								_cfee = Math.Round(num3 * _kwh.Value, 2);
								_color = "#FFA500";
								return;
							}
						}
					}
				}
				array = _br.Select("type LIKE 'NonSummer15_HalfPeak%'");
				if (array.Length >= 1 && !flag)
				{
					array2 = array;
					foreach (DataRow obj in array2)
					{
						double num4 = double.Parse(obj[columnName].ToString());
						string[] ranges4 = obj["value"].ToString().Split('~');
						if (_IsValidH(num4, ranges4))
						{
							string text5 = _GetValH(eid, tid);
							if (text5.Trim().Length != 0)
							{
								_kwh = double.Parse(text5);
								_cfee = Math.Round(num4 * _kwh.Value, 2);
								_color = "#FFA500";
								return;
							}
						}
					}
				}
				array = _br.Select("type LIKE 'Summer15_OffPeak%'");
				if (array.Length >= 1 && flag)
				{
					array2 = array;
					foreach (DataRow obj2 in array2)
					{
						double num5 = double.Parse(obj2[columnName].ToString());
						string[] ranges5 = obj2["value"].ToString().Split('~');
						if (_IsValidH(num5, ranges5))
						{
							string text6 = _GetValH(eid, tid);
							if (text6.Trim().Length != 0)
							{
								_kwh = double.Parse(text6);
								_cfee = Math.Round(num5 * _kwh.Value, 2);
								_color = "#008000";
								return;
							}
						}
					}
				}
				array = _br.Select("type LIKE 'NonSummer15_OffPeak%'");
				if (array.Length < 1 || flag)
				{
					break;
				}
				array2 = array;
				i = 0;
				double num6;
				string text7;
				while (true)
				{
					if (i >= array2.Length)
					{
						return;
					}
					DataRow obj3 = array2[i];
					num6 = double.Parse(obj3[columnName].ToString());
					string[] ranges6 = obj3["value"].ToString().Split('~');
					if (_IsValidH(num6, ranges6))
					{
						text7 = _GetValH(eid, tid);
						if (text7.Trim().Length != 0)
						{
							break;
						}
					}
					i++;
				}
				_kwh = double.Parse(text7);
				_cfee = Math.Round(num6 * _kwh.Value, 2);
				_color = "#008000";
				break;
			}
			if (2 == dmode)
			{
				bool flag2 = _stime >= summerDays[0] && _stime <= summerDays[1];
				DataRow[] array3 = _br.Select("type LIKE 'Summer7_OffPeak%'");
				if (array3.Length >= 1 && flag2)
				{
					string columnName2 = (flag2 ? "s_rate" : "ns_rate");
					array2 = array3;
					foreach (DataRow obj4 in array2)
					{
						double num7 = double.Parse(obj4[columnName2].ToString());
						string[] ranges7 = obj4["value"].ToString().Split('~');
						if (!_IsValidH(num7, ranges7))
						{
							continue;
						}
						string text8 = _GetValH(eid, tid);
						if (text8.Trim().Length != 0)
						{
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							_kwh = double.Parse(text8);
							_cfee = Math.Round(num7 * _kwh.Value, 2);
							_color = "#008000";
						}
					}
				}
				array3 = _br.Select("type LIKE 'NonSummer7_OffPeak%'");
				if (array3.Length < 1 || flag2)
				{
					break;
				}
				string columnName3 = (flag2 ? "s_rate" : "ns_rate");
				array2 = array3;
				foreach (DataRow obj5 in array2)
				{
					double num8 = double.Parse(obj5[columnName3].ToString());
					string[] ranges8 = obj5["value"].ToString().Split('~');
					if (!_IsValidH(num8, ranges8))
					{
						continue;
					}
					string text9 = _GetValH(eid, tid);
					if (text9.Trim().Length != 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						_kwh = double.Parse(text9);
						_cfee = Math.Round(num8 * _kwh.Value, 2);
						_color = "#008000";
					}
				}
				break;
			}
			bool flag3 = _stime >= summerDays[0] && _stime <= summerDays[1];
			DataRow[] array4 = _br.Select("type LIKE 'Summer6_HalfPeak%'");
			string columnName4 = (flag3 ? "s_rate" : "ns_rate");
			if (array4.Length >= 1 && flag3)
			{
				array2 = array4;
				foreach (DataRow obj6 in array2)
				{
					double num9 = double.Parse(obj6[columnName4].ToString());
					string[] ranges9 = obj6["value"].ToString().Split('~');
					if (_IsValidH(num9, ranges9))
					{
						string text10 = _GetValH(eid, tid);
						if (text10.Trim().Length != 0)
						{
							_kwh = double.Parse(text10);
							_cfee = Math.Round(num9 * _kwh.Value, 2);
							_color = "#FFA500";
							return;
						}
					}
				}
			}
			array4 = _br.Select("type LIKE 'NonSummer6_HalfPeak%'");
			if (array4.Length >= 1 && !flag3)
			{
				array2 = array4;
				foreach (DataRow obj7 in array2)
				{
					double num10 = double.Parse(obj7[columnName4].ToString());
					string[] ranges10 = obj7["value"].ToString().Split('~');
					if (_IsValidH(num10, ranges10))
					{
						string text11 = _GetValH(eid, tid);
						if (text11.Trim().Length != 0)
						{
							_kwh = double.Parse(text11);
							_cfee = Math.Round(num10 * _kwh.Value, 2);
							_color = "#FFA500";
							return;
						}
					}
				}
			}
			array4 = _br.Select("type LIKE 'Summer6_OffPeak%'");
			if (array4.Length >= 1 && flag3)
			{
				array2 = array4;
				foreach (DataRow obj8 in array2)
				{
					double num11 = double.Parse(obj8[columnName4].ToString());
					string[] ranges11 = obj8["value"].ToString().Split('~');
					if (_IsValidH(num11, ranges11))
					{
						string text12 = _GetValH(eid, tid);
						if (text12.Trim().Length != 0)
						{
							_kwh = double.Parse(text12);
							_cfee = Math.Round(num11 * _kwh.Value, 2);
							_color = "#008000";
							return;
						}
					}
				}
			}
			array4 = _br.Select("type LIKE 'NonSummer6_OffPeak%'");
			if (array4.Length < 1 || flag3)
			{
				break;
			}
			array2 = array4;
			i = 0;
			double num12;
			string text13;
			while (true)
			{
				if (i >= array2.Length)
				{
					return;
				}
				DataRow obj9 = array2[i];
				num12 = double.Parse(obj9[columnName4].ToString());
				string[] ranges12 = obj9["value"].ToString().Split('~');
				if (_IsValidH(num12, ranges12))
				{
					text13 = _GetValH(eid, tid);
					if (text13.Trim().Length != 0)
					{
						break;
					}
				}
				i++;
			}
			_kwh = double.Parse(text13);
			_cfee = Math.Round(num12 * _kwh.Value, 2);
			_color = "#008000";
			break;
		}
		}
	}

	private bool _IsValidD(double rate, string[] ranges)
	{
		if (DiaDbgUtil.ASRT_RETURN(rate >= 0.0))
		{
			return false;
		}
		if (DiaDbgUtil.ASRT_RETURN(2 == ranges.Length))
		{
			return false;
		}
		return true;
	}

	public List<DateTime> GetSummerDays(int year, string kid)
	{
		string pSql = "SELECT vl FROM DIAE_pmt WHERE  pnm = 'SummerDate' AND del='0'";
		string data = ADODBInterface.GetData(_CONN_, pSql, out error);
		List<DateTime> list = new List<DateTime>();
		string[] array = data.Split(':');
		string text = year + "/";
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			list.Add(DateTime.Parse(text + text2));
		}
		return list;
	}

	private string _GetValD(List<string> list)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "yyyy-MM-dd HH:mm:ss";
		string format = "SELECT SUM(result) FROM DIAE_vwdata{0}  WHERE tid = {1} AND ts BETWEEN '{2}' AND '{3}'";
		stringBuilder.AppendFormat(format, _TBLTYPES_[1], list[1], DateTime.Parse(list[2]).ToString(text), DateTime.Parse(list[3]).AddMinutes(-1.0).ToString(text));
		return ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
	}

	private string _GetValM(string eid, string tid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "yyyy-MM-dd HH:mm:ss";
		stringBuilder.AppendFormat("SELECT result FROM DIAE_vwdata{0} ", _TBLTYPES_[2]);
		stringBuilder.AppendFormat(" WHERE tid = {0} AND ts = '{1}'", tid, _stime.ToString(text));
		return ADODBInterface.GetData(_CONN_, stringBuilder.ToString(), out error);
	}

	internal void CalDay(string eid, string tid, int dmode, bool bPdef, string dmdtid, bool bDmd = false)
	{
		List<DateTime> summerDays = GetSummerDays(_stime.Year, _kid);
		if (DiaDbgUtil.ASRT_RETURN((_kid.Trim().Length > 0 && _ctype != 0 && _subtype != 0) ? true : false))
		{
			return;
		}
		_cfee = null;
		_kwh = null;
		string text29;
		string text34;
		int num18;
		string text35;
		string text40;
		int num23;
		string columnName5;
		DataRow[] array13;
		string[] array14;
		string text30;
		string text31;
		string text32;
		string text33;
		string columnName6;
		DataRow[] array15;
		DataRow[] array2;
		string[] array16;
		string text36;
		string text37;
		string text38;
		string text39;
		switch (_ctype)
		{
		case 1:
			if (dmode == 0)
			{
				string[] array17 = new string[0];
				string text41 = "";
				string text42 = "";
				string text43 = "";
				string text44 = "";
				string text45 = "";
				bool flag4;
				text45 = ((flag4 = _stime >= summerDays[0] && _stime <= summerDays[1]) ? "s_rate" : "ns_rate");
				DataRow[] array18 = _br.Select("type LIKE 'Summer15_2Peak%'");
				if (array18.Length >= 1 && flag4)
				{
					array17 = array18[0]["value"].ToString().Split('~');
					if (DiaDbgUtil.ASRT_RETURN(2 == array17.Length))
					{
						break;
					}
					if ("00:00" == array17[1])
					{
						array17[1] = "23:59:59";
					}
					if ("24:00" == array17[1])
					{
						array17[1] = "23:59:59";
					}
					text41 = _stime.ToString("yyyy-MM-dd");
					text42 = $"{text41} {array17[0]}:00";
					text43 = $"{text41} {array17[1]}";
					if (bDmd)
					{
						double maxDemand14 = GetMaxDemand(dmdtid, DateTime.Parse(text42), DateTime.Parse(text43).AddMinutes(-1.0));
						_maxccd = Math.Max(_maxccd, maxDemand14);
					}
					List<string> list13 = new List<string>();
					list13.Add(eid);
					list13.Add(tid);
					list13.Add(text42);
					list13.Add(text43);
					text44 = _GetValD(list13);
					if (text44.Trim().Length > 0)
					{
						double num28 = double.Parse(array18[0][text45].ToString());
						_kwh = double.Parse(text44);
						_cfee = Math.Round(num28 * _kwh.Value, 2);
						_pkwh += double.Parse(text44);
					}
				}
				array18 = _br.Select("type LIKE 'NonSummer15_2Peak%'");
				if (array18.Length >= 1 && !flag4)
				{
					array2 = array18;
					foreach (DataRow dataRow12 in array2)
					{
						array17 = dataRow12["value"].ToString().Split('~');
						if (DiaDbgUtil.ASRT_RETURN(2 == array17.Length))
						{
							return;
						}
						if ("00:00" == array17[1])
						{
							array17[1] = "23:59:59";
						}
						if ("24:00" == array17[1])
						{
							array17[1] = "23:59:59";
						}
						text41 = _stime.ToString("yyyy-MM-dd");
						text42 = $"{text41} {array17[0]}:00";
						text43 = $"{text41} {array17[1]}";
						if (bDmd)
						{
							double maxDemand15 = GetMaxDemand(dmdtid, DateTime.Parse(text42), DateTime.Parse(text43).AddMinutes(-1.0));
							_maxccd = Math.Max(_maxccd, maxDemand15);
						}
						List<string> list14 = new List<string>();
						list14.Add(eid);
						list14.Add(tid);
						list14.Add(text42);
						list14.Add(text43);
						text44 = _GetValD(list14);
						if (text44.Trim().Length > 0)
						{
							double num29 = double.Parse(dataRow12[text45].ToString());
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							double num30 = double.Parse(text44);
							_kwh += num30;
							_cfee += Math.Round(num29 * num30, 2);
							_pkwh += num30;
						}
					}
				}
				array18 = _br.Select("type LIKE 'Summer15_2OffPeak%'");
				if (array18.Length >= 1 && flag4)
				{
					array2 = array18;
					foreach (DataRow dataRow13 in array2)
					{
						if (!bDmd)
						{
							continue;
						}
						array17 = dataRow13["value"].ToString().Split('~');
						if (DiaDbgUtil.ASRT_CONTINUE(2 == array17.Length))
						{
							continue;
						}
						if ("00:00" == array17[1])
						{
							array17[1] = "23:59:59";
						}
						if ("24:00" == array17[1])
						{
							array17[1] = "23:59:59";
						}
						text41 = _stime.ToString("yyyy-MM-dd");
						text42 = $"{text41} {array17[0]}:00";
						text43 = $"{text41} {array17[1]}";
						double maxDemand16 = GetMaxDemand(dmdtid, DateTime.Parse(text42), DateTime.Parse(text43).AddMinutes(-1.0));
						_maxopd = Math.Max(_maxopd, maxDemand16);
						List<string> list15 = new List<string>();
						list15.Add(eid);
						list15.Add(tid);
						list15.Add(text42);
						list15.Add(text43);
						text44 = _GetValD(list15);
						if (text44.Trim().Length > 0)
						{
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							double num31 = double.Parse(text44);
							DiaDbgUtil.ASRT(num31 >= _kwh.Value);
							double num32 = double.Parse(dataRow13[text45].ToString());
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							_cfee += Math.Round(num32 * num31, 2);
							_opkwh += num31;
							_kwh += num31;
						}
					}
				}
				array18 = _br.Select("type LIKE 'NonSummer15_2OffPeak%'");
				if (array18.Length < 1 || flag4)
				{
					break;
				}
				array2 = array18;
				foreach (DataRow dataRow14 in array2)
				{
					if (!bDmd)
					{
						continue;
					}
					array17 = dataRow14["value"].ToString().Split('~');
					if (DiaDbgUtil.ASRT_CONTINUE(2 == array17.Length))
					{
						continue;
					}
					if ("00:00" == array17[1])
					{
						array17[1] = "23:59:59";
					}
					if ("24:00" == array17[1])
					{
						array17[1] = "23:59:59";
					}
					text41 = _stime.ToString("yyyy-MM-dd");
					text42 = $"{text41} {array17[0]}:00";
					text43 = $"{text41} {array17[1]}";
					double maxDemand17 = GetMaxDemand(dmdtid, DateTime.Parse(text42), DateTime.Parse(text43).AddMinutes(-1.0));
					_maxopd = Math.Max(_maxopd, maxDemand17);
					List<string> list16 = new List<string>();
					list16.Add(eid);
					list16.Add(tid);
					list16.Add(text42);
					list16.Add(text43);
					text44 = _GetValD(list16);
					if (text44.Trim().Length > 0)
					{
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						double num33 = double.Parse(text44);
						double num34 = double.Parse(dataRow14[text45].ToString());
						_cfee += Math.Round(num34 * num33, 2);
						_opkwh += num33;
						_kwh += num33;
					}
				}
				break;
			}
			if (2 == dmode)
			{
				bool flag5 = _stime >= summerDays[0] && _stime <= summerDays[1];
				DataRow[] array19 = _br.Select("type LIKE 'Summer7_2OffPeak%'");
				bool flag6 = array19.Length >= 1;
				string text46 = "";
				string text47 = "";
				string text48 = "";
				string[] array20 = new string[0];
				if (flag6 && flag5)
				{
					array2 = array19;
					foreach (DataRow dataRow15 in array2)
					{
						array20 = dataRow15["value"].ToString().Split('~');
						if (DiaDbgUtil.ASRT_CONTINUE(2 == array20.Length))
						{
							continue;
						}
						if ("00:00" == array20[1])
						{
							array20[1] = "23:59:59";
						}
						if ("24:00" == array20[1])
						{
							array20[1] = "23:59:59";
						}
						text46 = _stime.ToString("yyyy-MM-dd");
						text47 = $"{text46} {array20[0]}:00";
						text48 = $"{text46} {array20[1]}";
						if (bDmd)
						{
							double maxDemand18 = GetMaxDemand(dmdtid, DateTime.Parse(text47), DateTime.Parse(text48).AddMinutes(-1.0));
							_maxopd = Math.Max(_maxopd, maxDemand18);
						}
						string text49 = _GetValM(eid, tid);
						if (text49.Trim().Length > 0)
						{
							string columnName7 = (flag5 ? "s_rate" : "ns_rate");
							double num35 = double.Parse(dataRow15[columnName7].ToString());
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							double num36 = double.Parse(text49);
							_kwh = num36;
							_cfee = Math.Round(num35 * num36, 2);
							_opkwh += num36;
						}
					}
				}
				array19 = _br.Select("type LIKE 'NonSummer7_2OffPeak%'");
				if (!(flag6 = array19.Length >= 1) || flag5)
				{
					break;
				}
				array2 = array19;
				foreach (DataRow dataRow16 in array2)
				{
					array20 = dataRow16["value"].ToString().Split('~');
					if (DiaDbgUtil.ASRT_CONTINUE(2 == array20.Length))
					{
						continue;
					}
					if ("00:00" == array20[1])
					{
						array20[1] = "23:59:59";
					}
					if ("24:00" == array20[1])
					{
						array20[1] = "23:59:59";
					}
					text46 = _stime.ToString("yyyy-MM-dd");
					text47 = $"{text46} {array20[0]}:00";
					text48 = $"{text46} {array20[1]}";
					if (bDmd)
					{
						double maxDemand19 = GetMaxDemand(dmdtid, DateTime.Parse(text47), DateTime.Parse(text48).AddMinutes(-1.0));
						_maxopd = Math.Max(_maxopd, maxDemand19);
					}
					string text50 = _GetValM(eid, tid);
					if (text50.Trim().Length > 0)
					{
						string columnName8 = (flag5 ? "s_rate" : "ns_rate");
						double num37 = double.Parse(dataRow16[columnName8].ToString());
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						double num38 = double.Parse(text50);
						_kwh = num38;
						_cfee = Math.Round(num37 * num38, 2);
						_opkwh += num38;
					}
				}
				break;
			}
			text29 = "Summer6_2HalfPeak";
			text34 = "Summer6_2OffPeak";
			if (_stime >= summerDays[0])
			{
				num18 = ((_stime <= summerDays[1]) ? 1 : 0);
				if (num18 != 0)
				{
					goto IL_0e6c;
				}
			}
			else
			{
				num18 = 0;
			}
			text29 = "NonSummer6_2HalfPeak";
			text34 = "NonSummer6_2OffPeak";
			goto IL_0e6c;
		case 2:
			if (dmode == 0)
			{
				DataRow[] array21 = _br.Select("type LIKE 'Summer15_Peak%'");
				bool flag7;
				string columnName9 = ((flag7 = _stime >= summerDays[0] && _stime <= summerDays[1]) ? "s_rate" : "ns_rate");
				if (array21.Length >= 1)
				{
					array2 = array21;
					foreach (DataRow dataRow17 in array2)
					{
						if (!flag7)
						{
							continue;
						}
						double num39 = double.Parse(dataRow17[columnName9].ToString());
						string[] array22 = dataRow17["value"].ToString().Split('~');
						if (!_IsValidD(num39, array22))
						{
							continue;
						}
						if ("00:00" == array22[1])
						{
							array22[1] = "23:59:59";
						}
						if ("24:00" == array22[1])
						{
							array22[1] = "23:59:59";
						}
						string arg9 = _stime.ToString("yyyy-MM-dd");
						string text51 = $"{arg9} {array22[0]}:00";
						string text52 = $"{arg9} {array22[1]}";
						if (bDmd)
						{
							double maxDemand20 = GetMaxDemand(dmdtid, DateTime.Parse(text51), DateTime.Parse(text52).AddMinutes(-1.0));
							_maxccd = Math.Max(_maxccd, maxDemand20);
						}
						List<string> list17 = new List<string>();
						list17.Add(eid);
						list17.Add(tid);
						list17.Add(text51);
						list17.Add(text52);
						string text53 = _GetValD(list17);
						if (text53.Trim().Length != 0)
						{
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							double num40 = double.Parse(text53);
							_kwh += num40;
							_cfee += Math.Round(num39 * num40, 2);
							_pkwh += num40;
						}
					}
				}
				array21 = _br.Select("type LIKE 'Summer15_HalfPeak%'");
				if (array21.Length >= 1)
				{
					array2 = array21;
					foreach (DataRow dataRow18 in array2)
					{
						if (!flag7)
						{
							continue;
						}
						double num41 = double.Parse(dataRow18[columnName9].ToString());
						string[] array23 = dataRow18["value"].ToString().Split('~');
						if (!_IsValidD(num41, array23))
						{
							continue;
						}
						if ("00:00" == array23[1])
						{
							array23[1] = "23:59:59";
						}
						if ("24:00" == array23[1])
						{
							array23[1] = "23:59:59";
						}
						string arg10 = _stime.ToString("yyyy-MM-dd");
						string text54 = $"{arg10} {array23[0]}:00";
						string text55 = $"{arg10} {array23[1]}";
						if (bDmd)
						{
							double maxDemand21 = GetMaxDemand(dmdtid, DateTime.Parse(text54), DateTime.Parse(text55).AddMinutes(-1.0));
							_maxhpd = Math.Max(_maxhpd, maxDemand21);
						}
						List<string> list18 = new List<string>();
						list18.Add(eid);
						list18.Add(tid);
						list18.Add(text54);
						list18.Add(text55);
						string text56 = _GetValD(list18);
						if (text56.Trim().Length != 0)
						{
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							double num42 = double.Parse(text56);
							_kwh += num42;
							_cfee += Math.Round(num41 * num42, 2);
							_hpkwh += num42;
						}
					}
				}
				array21 = _br.Select("type LIKE 'NonSummer15_HalfPeak%'");
				if (array21.Length >= 1)
				{
					array2 = array21;
					foreach (DataRow dataRow19 in array2)
					{
						if (flag7)
						{
							continue;
						}
						double num43 = double.Parse(dataRow19[columnName9].ToString());
						string[] array24 = dataRow19["value"].ToString().Split('~');
						if (!_IsValidD(num43, array24))
						{
							continue;
						}
						if ("00:00" == array24[1])
						{
							array24[1] = "23:59:59";
						}
						if ("24:00" == array24[1])
						{
							array24[1] = "23:59:59";
						}
						string arg11 = _stime.ToString("yyyy-MM-dd");
						string text57 = $"{arg11} {array24[0]}:00";
						string text58 = $"{arg11} {array24[1]}";
						if (bDmd)
						{
							double maxDemand22 = GetMaxDemand(dmdtid, DateTime.Parse(text57), DateTime.Parse(text58).AddMinutes(-1.0));
							_maxhpd = Math.Max(_maxhpd, maxDemand22);
						}
						List<string> list19 = new List<string>();
						list19.Add(eid);
						list19.Add(tid);
						list19.Add(text57);
						list19.Add(text58);
						string text59 = _GetValD(list19);
						if (text59.Trim().Length != 0)
						{
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							double num44 = double.Parse(text59);
							_kwh += num44;
							_cfee += Math.Round(num43 * num44, 2);
							_hpkwh += num44;
						}
					}
				}
				array21 = _br.Select("type LIKE 'Summer15_OffPeak%'");
				if (array21.Length >= 1 && flag7)
				{
					array2 = array21;
					foreach (DataRow dataRow20 in array2)
					{
						if (!bDmd)
						{
							continue;
						}
						string[] array25 = dataRow20["value"].ToString().Split('~');
						if (DiaDbgUtil.ASRT_CONTINUE(2 == array25.Length))
						{
							continue;
						}
						if ("00:00" == array25[1])
						{
							array25[1] = "23:59:59";
						}
						if ("24:00" == array25[1])
						{
							array25[1] = "23:59:59";
						}
						string arg12 = _stime.ToString("yyyy-MM-dd");
						string text60 = $"{arg12} {array25[0]}:00";
						string text61 = $"{arg12} {array25[1]}";
						double maxDemand23 = GetMaxDemand(dmdtid, DateTime.Parse(text60), DateTime.Parse(text61).AddMinutes(-1.0));
						_maxopd = Math.Max(_maxopd, maxDemand23);
						List<string> list20 = new List<string>();
						list20.Add(eid);
						list20.Add(tid);
						list20.Add(text60);
						list20.Add(text61);
						string text62 = _GetValD(list20);
						if (text62.Trim().Length > 0)
						{
							double num45 = double.Parse(text62);
							double num46 = double.Parse(array21[0][columnName9].ToString());
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							_cfee += Math.Round(num46 * num45, 2);
							_opkwh += num45;
							_kwh += num45;
						}
					}
				}
				array21 = _br.Select("type LIKE 'NonSummer15_OffPeak%'");
				if (array21.Length < 1 || flag7)
				{
					break;
				}
				array2 = array21;
				foreach (DataRow dataRow21 in array2)
				{
					if (!bDmd)
					{
						continue;
					}
					string[] array26 = dataRow21["value"].ToString().Split('~');
					if (DiaDbgUtil.ASRT_CONTINUE(2 == array26.Length))
					{
						continue;
					}
					if ("00:00" == array26[1])
					{
						array26[1] = "23:59:59";
					}
					if ("24:00" == array26[1])
					{
						array26[1] = "23:59:59";
					}
					string arg13 = _stime.ToString("yyyy-MM-dd");
					string text63 = $"{arg13} {array26[0]}:00";
					string text64 = $"{arg13} {array26[1]}";
					double maxDemand24 = GetMaxDemand(dmdtid, DateTime.Parse(text63), DateTime.Parse(text64).AddMinutes(-1.0));
					_maxopd = Math.Max(_maxopd, maxDemand24);
					List<string> list21 = new List<string>();
					list21.Add(eid);
					list21.Add(tid);
					list21.Add(text63);
					list21.Add(text64);
					string text65 = _GetValD(list21);
					if (text65.Trim().Length > 0)
					{
						double num47 = double.Parse(text65);
						double num48 = double.Parse(array21[0][columnName9].ToString());
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						_cfee += Math.Round(num48 * num47, 2);
						_opkwh += num47;
						_kwh += num47;
					}
				}
				break;
			}
			if (2 == dmode)
			{
				DataRow[] array27 = _br.Select("type LIKE 'Summer7_OffPeak%'");
				string[] array28 = "".Split('~');
				bool num49 = _stime >= summerDays[0] && _stime <= summerDays[1];
				string text66 = "";
				string text67 = "";
				string text68 = "";
				string columnName10 = (num49 ? "s_rate" : "ns_rate");
				if (array27.Length < 1)
				{
					break;
				}
				array2 = array27;
				foreach (DataRow dataRow22 in array2)
				{
					array28 = dataRow22["value"].ToString().Split('~');
					if (DiaDbgUtil.ASRT_CONTINUE(2 == array28.Length))
					{
						continue;
					}
					if ("00:00" == array28[1])
					{
						array28[1] = "23:59:59";
					}
					if ("24:00" == array28[1])
					{
						array28[1] = "23:59:59";
					}
					text66 = _stime.ToString("yyyy-MM-dd");
					text67 = $"{text66} {array28[0]}:00";
					text68 = $"{text66} {array28[1]}";
					if (bDmd)
					{
						double maxDemand25 = GetMaxDemand(dmdtid, DateTime.Parse(text67), DateTime.Parse(text68).AddMinutes(-1.0));
						_maxopd = Math.Max(_maxopd, maxDemand25);
					}
					double num50 = double.Parse(dataRow22[columnName10].ToString());
					string text69 = _GetValM(eid, tid);
					if (text69.Trim().Length > 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						double num51 = double.Parse(text69);
						_kwh += num51;
						_cfee = Math.Round(num50 * num51, 2);
						_opkwh += num51;
					}
				}
				break;
			}
			text35 = "Summer6_HalfPeak";
			text40 = "Summer6_OffPeak";
			if (_stime >= summerDays[0])
			{
				num23 = ((_stime <= summerDays[1]) ? 1 : 0);
				if (num23 != 0)
				{
					goto IL_2222;
				}
			}
			else
			{
				num23 = 0;
			}
			text35 = "NonSummer6_HalfPeak";
			text40 = "NonSummer6_OffPeak";
			goto IL_2222;
		case 3:
			{
				if (dmode == 0)
				{
					DataRow[] array = _br.Select("type LIKE 'Summer15_Peak%'");
					bool flag;
					string columnName = ((flag = _stime >= summerDays[0] && _stime <= summerDays[1]) ? "s_rate" : "ns_rate");
					if (array.Length >= 1)
					{
						array2 = array;
						foreach (DataRow dataRow in array2)
						{
							if (!bPdef || !flag)
							{
								continue;
							}
							double num = double.Parse(dataRow[columnName].ToString());
							string[] array3 = dataRow["value"].ToString().Split('~');
							if (!_IsValidD(num, array3))
							{
								continue;
							}
							if ("00:00" == array3[1])
							{
								array3[1] = "23:59:59";
							}
							if ("24:00" == array3[1])
							{
								array3[1] = "23:59:59";
							}
							string arg = _stime.ToString("yyyy-MM-dd");
							string text = $"{arg} {array3[0]}:00";
							string text2 = $"{arg} {array3[1]}";
							if (bDmd)
							{
								double maxDemand = GetMaxDemand(dmdtid, DateTime.Parse(text), DateTime.Parse(text2).AddMinutes(-1.0));
								_maxccd = Math.Max(_maxccd, maxDemand);
							}
							List<string> list = new List<string>();
							list.Add(eid);
							list.Add(tid);
							list.Add(text);
							list.Add(text2);
							string text3 = _GetValD(list);
							if (text3.Trim().Length != 0)
							{
								if (!_kwh.HasValue)
								{
									_kwh = 0.0;
								}
								if (!_cfee.HasValue)
								{
									_cfee = 0.0;
								}
								double num2 = double.Parse(text3);
								_kwh += num2;
								_cfee += Math.Round(num * num2, 2);
								_pkwh += num2;
							}
						}
					}
					string text4 = "type LIKE 'Summer15_HalfPeak%'";
					text4 += " AND type NOT LIKE 'Summer15_HalfPeakE%'";
					array = _br.Select(text4);
					if (array.Length >= 1)
					{
						array2 = array;
						foreach (DataRow dataRow2 in array2)
						{
							if (!bPdef || !flag)
							{
								continue;
							}
							double num3 = double.Parse(dataRow2[columnName].ToString());
							string[] array4 = dataRow2["value"].ToString().Split('~');
							if (!_IsValidD(num3, array4))
							{
								continue;
							}
							if ("00:00" == array4[1])
							{
								array4[1] = "23:59:59";
							}
							if ("24:00" == array4[1])
							{
								array4[1] = "23:59:59";
							}
							string arg2 = _stime.ToString("yyyy-MM-dd");
							string text5 = $"{arg2} {array4[0]}:00";
							string text6 = $"{arg2} {array4[1]}";
							if (bDmd)
							{
								double maxDemand2 = GetMaxDemand(dmdtid, DateTime.Parse(text5), DateTime.Parse(text6).AddMinutes(-1.0));
								_maxhpd = Math.Max(_maxhpd, maxDemand2);
							}
							List<string> list2 = new List<string>();
							list2.Add(eid);
							list2.Add(tid);
							list2.Add(text5);
							list2.Add(text6);
							string text7 = _GetValD(list2);
							if (text7.Trim().Length != 0)
							{
								if (!_kwh.HasValue)
								{
									_kwh = 0.0;
								}
								if (!_cfee.HasValue)
								{
									_cfee = 0.0;
								}
								double num4 = double.Parse(text7);
								_kwh += num4;
								_cfee += Math.Round(num3 * num4, 2);
								_hpkwh += num4;
							}
						}
					}
					array = _br.Select("type LIKE 'Summer15_HalfPeakE%'");
					if (array.Length >= 1)
					{
						array2 = array;
						foreach (DataRow dataRow3 in array2)
						{
							if (bPdef || !flag)
							{
								continue;
							}
							double num5 = double.Parse(dataRow3[columnName].ToString());
							string[] array5 = dataRow3["value"].ToString().Split('~');
							if (!_IsValidD(num5, array5))
							{
								continue;
							}
							if ("00:00" == array5[1])
							{
								array5[1] = "23:59:59";
							}
							if ("24:00" == array5[1])
							{
								array5[1] = "23:59:59";
							}
							string arg3 = _stime.ToString("yyyy-MM-dd");
							string text8 = $"{arg3} {array5[0]}:00";
							string text9 = $"{arg3} {array5[1]}";
							if (bDmd)
							{
								double maxDemand3 = GetMaxDemand(dmdtid, DateTime.Parse(text8), DateTime.Parse(text9).AddMinutes(-1.0));
								_maxhpd = Math.Max(_maxhpd, maxDemand3);
							}
							List<string> list3 = new List<string>();
							list3.Add(eid);
							list3.Add(tid);
							list3.Add(text8);
							list3.Add(text9);
							string text10 = _GetValD(list3);
							if (text10.Trim().Length != 0)
							{
								if (!_kwh.HasValue)
								{
									_kwh = 0.0;
								}
								if (!_cfee.HasValue)
								{
									_cfee = 0.0;
								}
								double num6 = double.Parse(text10);
								_kwh += num6;
								_cfee += Math.Round(num5 * num6, 2);
								_hpkwh += num6;
							}
						}
					}
					array = _br.Select("type LIKE 'NonSummer15_HalfPeak%'");
					if (array.Length >= 1)
					{
						array2 = array;
						foreach (DataRow dataRow4 in array2)
						{
							if (flag)
							{
								continue;
							}
							double num7 = double.Parse(dataRow4[columnName].ToString());
							string[] array6 = dataRow4["value"].ToString().Split('~');
							if (!_IsValidD(num7, array6))
							{
								continue;
							}
							if ("00:00" == array6[1])
							{
								array6[1] = "23:59:59";
							}
							if ("24:00" == array6[1])
							{
								array6[1] = "23:59:59";
							}
							string arg4 = _stime.ToString("yyyy-MM-dd");
							string text11 = $"{arg4} {array6[0]}:00";
							string text12 = $"{arg4} {array6[1]}";
							if (bDmd)
							{
								double maxDemand4 = GetMaxDemand(dmdtid, DateTime.Parse(text11), DateTime.Parse(text12).AddMinutes(-1.0));
								_maxhpd = Math.Max(_maxhpd, maxDemand4);
							}
							List<string> list4 = new List<string>();
							list4.Add(eid);
							list4.Add(tid);
							list4.Add(text11);
							list4.Add(text12);
							string text13 = _GetValD(list4);
							if (text13.Trim().Length != 0)
							{
								if (!_kwh.HasValue)
								{
									_kwh = 0.0;
								}
								if (!_cfee.HasValue)
								{
									_cfee = 0.0;
								}
								double num8 = double.Parse(text13);
								_kwh += num8;
								_cfee += Math.Round(num7 * num8, 2);
								_hpkwh += num8;
							}
						}
					}
					array = _br.Select("type LIKE 'Summer15_OffPeak%'");
					if (array.Length >= 1 && flag)
					{
						array2 = array;
						foreach (DataRow dataRow5 in array2)
						{
							if (!bDmd)
							{
								continue;
							}
							string[] array7 = dataRow5["value"].ToString().Split('~');
							if (DiaDbgUtil.ASRT_CONTINUE(2 == array7.Length))
							{
								continue;
							}
							if ("00:00" == array7[1])
							{
								array7[1] = "23:59:59";
							}
							if ("24:00" == array7[1])
							{
								array7[1] = "23:59:59";
							}
							string arg5 = _stime.ToString("yyyy-MM-dd");
							string text14 = $"{arg5} {array7[0]}:00";
							string text15 = $"{arg5} {array7[1]}";
							double maxDemand5 = GetMaxDemand(dmdtid, DateTime.Parse(text14), DateTime.Parse(text15).AddMinutes(-1.0));
							_maxopd = Math.Max(_maxopd, maxDemand5);
							List<string> list5 = new List<string>();
							list5.Add(eid);
							list5.Add(tid);
							list5.Add(text14);
							list5.Add(text15);
							string text16 = _GetValD(list5);
							if (text16.Trim().Length > 0)
							{
								double num9 = double.Parse(text16);
								if (!_kwh.HasValue)
								{
									_kwh = 0.0;
								}
								DiaDbgUtil.ASRT(num9 >= _kwh.Value);
								double num10 = double.Parse(array[0][columnName].ToString());
								if (!_kwh.HasValue)
								{
									_kwh = 0.0;
								}
								if (!_cfee.HasValue)
								{
									_cfee = 0.0;
								}
								_kwh += num9;
								_cfee += Math.Round(num10 * num9, 2);
								_opkwh += num9;
							}
						}
					}
					array = _br.Select("type LIKE 'NonSummer15_OffPeak%'");
					if (array.Length < 1 || flag)
					{
						break;
					}
					array2 = array;
					foreach (DataRow dataRow6 in array2)
					{
						if (!bDmd)
						{
							continue;
						}
						string[] array8 = dataRow6["value"].ToString().Split('~');
						if (DiaDbgUtil.ASRT_CONTINUE(2 == array8.Length))
						{
							continue;
						}
						if ("00:00" == array8[1])
						{
							array8[1] = "23:59:59";
						}
						if ("24:00" == array8[1])
						{
							array8[1] = "23:59:59";
						}
						string arg6 = _stime.ToString("yyyy-MM-dd");
						string text17 = $"{arg6} {array8[0]}:00";
						string text18 = $"{arg6} {array8[1]}";
						double maxDemand6 = GetMaxDemand(dmdtid, DateTime.Parse(text17), DateTime.Parse(text18).AddMinutes(-1.0));
						_maxopd = Math.Max(_maxopd, maxDemand6);
						List<string> list6 = new List<string>();
						list6.Add(eid);
						list6.Add(tid);
						list6.Add(text17);
						list6.Add(text18);
						string text19 = _GetValD(list6);
						if (text19.Trim().Length > 0)
						{
							double num11 = double.Parse(text19);
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							DiaDbgUtil.ASRT(num11 >= _kwh.Value);
							double num12 = double.Parse(array[0][columnName].ToString());
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							_kwh += num11;
							_cfee += Math.Round(num12 * num11, 2);
							_opkwh += num11;
						}
					}
					break;
				}
				if (2 == dmode)
				{
					bool flag2 = _stime >= summerDays[0] && _stime <= summerDays[1];
					DataRow[] array9 = _br.Select("type LIKE 'Summer7_OffPeak%'");
					if (bDmd)
					{
						double maxDemand7 = GetMaxDemand(dmdtid, _stime, _stime.AddDays(1.0).AddSeconds(-1.0));
						_maxopd = Math.Max(_maxopd, maxDemand7);
					}
					if (array9.Length >= 1)
					{
						string text20 = _GetValM(eid, tid);
						if (text20.Trim().Length > 0)
						{
							string columnName2 = (flag2 ? "s_rate" : "ns_rate");
							double num13 = double.Parse(array9[0][columnName2].ToString());
							_kwh = double.Parse(text20);
							_cfee = Math.Round(num13 * _kwh.Value, 2);
							_opkwh += _kwh.Value;
						}
					}
					break;
				}
				string text21 = "Summer6_HalfPeak";
				string text22 = "Summer6_OffPeak";
				bool flag3;
				if (!(flag3 = _stime >= summerDays[0] && _stime <= summerDays[1]))
				{
					text21 = "NonSummer6_HalfPeak";
					text22 = "NonSummer6_OffPeak";
				}
				DataRow[] array10 = _br.Select("type LIKE '" + text21 + "%'");
				array2 = array10;
				int i = 0;
				while (true)
				{
					if (i < array2.Length)
					{
						string[] array11 = array2[i]["value"].ToString().Split('~');
						if (DiaDbgUtil.ASRT_RETURN(2 == array11.Length))
						{
							break;
						}
						string columnName3 = (flag3 ? "s_rate" : "ns_rate");
						double num14 = double.Parse(array10[0][columnName3].ToString());
						if ("00:00" == array11[1])
						{
							array11[1] = "23:59:59";
						}
						if ("24:00" == array11[1])
						{
							array11[1] = "23:59:59";
						}
						string arg7 = _stime.ToString("yyyy-MM-dd");
						string text23 = $"{arg7} {array11[0]}:00";
						string text24 = $"{arg7} {array11[1]}";
						if (bDmd)
						{
							double maxDemand8 = GetMaxDemand(dmdtid, DateTime.Parse(text23), DateTime.Parse(text24).AddMinutes(-1.0));
							_maxstd = Math.Max(_maxstd, maxDemand8);
						}
						List<string> list7 = new List<string>();
						list7.Add(eid);
						list7.Add(tid);
						list7.Add(text23);
						list7.Add(text24);
						string text25 = _GetValD(list7);
						if (text25.Trim().Length > 0)
						{
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							double num15 = double.Parse(text25);
							_kwh += num15;
							_cfee += Math.Round(num14 * num15, 2);
							_sthpkwh += num15;
						}
						i++;
						continue;
					}
					array10 = _br.Select("type LIKE '" + text22 + "%'");
					if (DiaDbgUtil.ASRT_RETURN(array10.Length >= 1))
					{
						_kwh = null;
						_cfee = null;
						break;
					}
					array2 = array10;
					foreach (DataRow dataRow7 in array2)
					{
						if (!bDmd)
						{
							continue;
						}
						string[] array12 = dataRow7["value"].ToString().Split('~');
						if (DiaDbgUtil.ASRT_CONTINUE(2 == array12.Length))
						{
							continue;
						}
						if ("00:00" == array12[1])
						{
							array12[1] = "23:59:59";
						}
						if ("24:00" == array12[1])
						{
							array12[1] = "23:59:59";
						}
						string arg8 = _stime.ToString("yyyy-MM-dd");
						string text26 = $"{arg8} {array12[0]}:00";
						string text27 = $"{arg8} {array12[1]}";
						double maxDemand9 = GetMaxDemand(dmdtid, DateTime.Parse(text26), DateTime.Parse(text27).AddMinutes(-1.0));
						_maxopd = Math.Max(_maxopd, maxDemand9);
						string columnName4 = (flag3 ? "s_rate" : "ns_rate");
						List<string> list8 = new List<string>();
						list8.Add(eid);
						list8.Add(tid);
						list8.Add(text26);
						list8.Add(text27);
						string text28 = _GetValD(list8);
						double num16 = double.Parse(array10[0][columnName4].ToString());
						if (text28.Trim().Length > 0)
						{
							double num17 = double.Parse(text28);
							if (!_kwh.HasValue)
							{
								_kwh = 0.0;
							}
							if (!_cfee.HasValue)
							{
								_cfee = 0.0;
							}
							_cfee += Math.Round(num16 * num17, 2);
							_opkwh += num17;
							_kwh += num17;
						}
					}
					break;
				}
				break;
			}
			IL_0e6c:
			columnName5 = ((num18 != 0) ? "s_rate" : "ns_rate");
			array13 = _br.Select("type LIKE '" + text29 + "%'");
			array14 = "".Split('~');
			text30 = "";
			text31 = "";
			text32 = "";
			text33 = "";
			if (array13.Length >= 1)
			{
				array2 = array13;
				foreach (DataRow dataRow8 in array2)
				{
					array14 = dataRow8["value"].ToString().Split('~');
					if (DiaDbgUtil.ASRT_RETURN(2 == array14.Length))
					{
						return;
					}
					if ("00:00" == array14[1])
					{
						array14[1] = "23:59:59";
					}
					if ("24:00" == array14[1])
					{
						array14[1] = "23:59:59";
					}
					text30 = _stime.ToString("yyyy-MM-dd");
					text31 = $"{text30} {array14[0]}:00";
					text32 = $"{text30} {array14[1]}";
					if (bDmd)
					{
						double maxDemand10 = GetMaxDemand(dmdtid, DateTime.Parse(text31), DateTime.Parse(text32).AddMinutes(-1.0));
						_maxstd = Math.Max(_maxstd, maxDemand10);
					}
					List<string> list9 = new List<string>();
					list9.Add(eid);
					list9.Add(tid);
					list9.Add(text31);
					list9.Add(text32);
					text33 = _GetValD(list9);
					if (text33.Trim().Length > 0)
					{
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						double num19 = double.Parse(text33);
						double num20 = double.Parse(dataRow8[columnName5].ToString());
						_kwh += num19;
						_cfee += Math.Round(num20 * num19, 2);
						_sthpkwh += num19;
					}
				}
			}
			array13 = _br.Select("type LIKE '" + text34 + "%'");
			if (array13.Length < 1)
			{
				break;
			}
			array2 = array13;
			foreach (DataRow dataRow9 in array2)
			{
				if (!bDmd)
				{
					continue;
				}
				array14 = dataRow9["value"].ToString().Split('~');
				if (DiaDbgUtil.ASRT_CONTINUE(2 == array14.Length))
				{
					continue;
				}
				if ("00:00" == array14[1])
				{
					array14[1] = "23:59:59";
				}
				if ("24:00" == array14[1])
				{
					array14[1] = "23:59:59";
				}
				text30 = _stime.ToString("yyyy-MM-dd");
				text31 = $"{text30} {array14[0]}:00";
				text32 = $"{text30} {array14[1]}";
				double maxDemand11 = GetMaxDemand(dmdtid, DateTime.Parse(text31), DateTime.Parse(text32).AddMinutes(-1.0));
				_maxopd = Math.Max(_maxopd, maxDemand11);
				List<string> list10 = new List<string>();
				list10.Add(eid);
				list10.Add(tid);
				list10.Add(text31);
				list10.Add(text32);
				text33 = _GetValD(list10);
				if (text33.Trim().Length > 0)
				{
					if (!_kwh.HasValue)
					{
						_kwh = 0.0;
					}
					if (!_cfee.HasValue)
					{
						_cfee = 0.0;
					}
					double num21 = double.Parse(text33);
					double num22 = double.Parse(dataRow9[columnName5].ToString());
					if (!_kwh.HasValue)
					{
						_kwh = 0.0;
					}
					if (!_cfee.HasValue)
					{
						_cfee = 0.0;
					}
					_cfee += Math.Round(num22 * num21, 2);
					_opkwh += num21;
					_kwh += num21;
				}
			}
			break;
			IL_2222:
			array15 = _br.Select("type LIKE '" + text35 + "%'");
			columnName6 = ((num23 != 0) ? "s_rate" : "ns_rate");
			array16 = "".Split('~');
			text36 = "";
			text37 = "";
			text38 = "";
			text39 = "";
			if (array15.Length >= 1)
			{
				array2 = array15;
				foreach (DataRow dataRow10 in array2)
				{
					array16 = dataRow10["value"].ToString().Split('~');
					if (DiaDbgUtil.ASRT_CONTINUE(2 == array16.Length))
					{
						continue;
					}
					if ("00:00" == array16[1])
					{
						array16[1] = "23:59:59";
					}
					if ("24:00" == array16[1])
					{
						array16[1] = "23:59:59";
					}
					text36 = _stime.ToString("yyyy-MM-dd");
					text37 = $"{text36} {array16[0]}:00";
					text38 = $"{text36} {array16[1]}";
					if (bDmd)
					{
						double maxDemand12 = GetMaxDemand(dmdtid, DateTime.Parse(text37), DateTime.Parse(text38).AddMinutes(-1.0));
						_maxstd = Math.Max(_maxstd, maxDemand12);
					}
					List<string> list11 = new List<string>();
					list11.Add(eid);
					list11.Add(tid);
					list11.Add(text37);
					list11.Add(text38);
					text39 = _GetValD(list11);
					if (text39.Trim().Length > 0)
					{
						double num24 = double.Parse(dataRow10[columnName6].ToString());
						if (!_kwh.HasValue)
						{
							_kwh = 0.0;
						}
						if (!_cfee.HasValue)
						{
							_cfee = 0.0;
						}
						double num25 = double.Parse(text39);
						_kwh += num25;
						_cfee += Math.Round(num24 * num25, 2);
						_sthpkwh += num25;
					}
				}
			}
			array15 = _br.Select("type LIKE '" + text40 + "%'");
			if (array15.Length < 1)
			{
				break;
			}
			array2 = array15;
			foreach (DataRow dataRow11 in array2)
			{
				if (!bDmd)
				{
					continue;
				}
				array16 = dataRow11["value"].ToString().Split('~');
				if (DiaDbgUtil.ASRT_CONTINUE(2 == array16.Length))
				{
					continue;
				}
				if ("00:00" == array16[1])
				{
					array16[1] = "23:59:59";
				}
				if ("24:00" == array16[1])
				{
					array16[1] = "23:59:59";
				}
				text36 = _stime.ToString("yyyy-MM-dd");
				text37 = $"{text36} {array16[0]}:00";
				text38 = $"{text36} {array16[1]}";
				double maxDemand13 = GetMaxDemand(dmdtid, DateTime.Parse(text37), DateTime.Parse(text38).AddMinutes(-1.0));
				_maxopd = Math.Max(_maxopd, maxDemand13);
				List<string> list12 = new List<string>();
				list12.Add(eid);
				list12.Add(tid);
				list12.Add(text37);
				list12.Add(text38);
				text39 = _GetValD(list12);
				if (text39.Trim().Length > 0)
				{
					double num26 = double.Parse(text39);
					double num27 = double.Parse(dataRow11[columnName6].ToString());
					if (!_kwh.HasValue)
					{
						_kwh = 0.0;
					}
					if (!_cfee.HasValue)
					{
						_cfee = 0.0;
					}
					_cfee += Math.Round(num27 * num26, 2);
					_opkwh += num26;
					_kwh += num26;
				}
			}
			break;
		}
	}

	internal void AddCurFee(double fee)
	{
		_mcfee += fee;
	}

	internal void AddPkCons(double cons)
	{
		_pkwh += cons;
	}

	internal void AddHpkCons(double cons)
	{
		_hpkwh += cons;
	}

	internal void AddSthpkCons(double cons)
	{
		_sthpkwh += cons;
	}

	internal void AddOpkCons(double cons)
	{
		_opkwh += cons;
	}

	internal void CalPenalty(DateTime start, int type)
	{
		List<DateTime> summerDays = GetSummerDays(_stime.Year, _kid);
		bool flag = start >= summerDays[0] && start <= summerDays[1];
		double[] array = new double[4];
		double[] array2 = new double[4];
		DataRow[] array3 = _br.Select("type LIKE 'ContractCapacity%'");
		if (array3.Length == 0)
		{
			return;
		}
		string columnName = (flag ? "s_rate" : "ns_rate");
		array[0] = double.Parse(array3[0]["value"].ToString());
		if ((3 == type || 2 == type) && !flag)
		{
			array2[0] = 0.0;
		}
		else
		{
			array2[0] = double.Parse(array3[0][columnName].ToString());
		}
		array3 = _br.Select("type LIKE 'NonSummerContractCapacity%'");
		if (1 == array3.Length)
		{
			array[1] = array[0] + double.Parse(array3[0]["value"].ToString());
			if (1 == type)
			{
				if (flag)
				{
					array2[1] = double.Parse(array3[0][columnName].ToString());
				}
			}
			else
			{
				array2[1] = double.Parse(array3[0][columnName].ToString());
			}
		}
		array3 = _br.Select("type LIKE 'HalfPeakContractCapacity%'");
		if (1 == array3.Length)
		{
			array[2] = array[1] + double.Parse(array3[0]["value"].ToString());
			array2[2] = double.Parse(array3[0][columnName].ToString());
		}
		array3 = _br.Select("type LIKE 'OffPeakContractCapacity%'");
		if (1 == array3.Length)
		{
			array[3] = array[2] + double.Parse(array3[0]["value"].ToString());
			array2[3] = double.Parse(array3[0][columnName].ToString());
		}
		double num = Math.Round(_maxccd) - array[0];
		if (type == 1 && !flag)
		{
			num = Math.Round(_maxccd) - array[1];
		}
		if (num > 0.0)
		{
			if (Math.Round(num / array[0], 2) > 0.1)
			{
				int num2 = (int)(array[0] * 0.1);
				_penalty += (double)num2 * array2[0] * 2.0 + (num - (double)num2) * array2[0] * 3.0;
			}
			else
			{
				_penalty += num * array2[0] * 2.0;
			}
		}
		else
		{
			num = 0.0;
		}
		double num3 = Math.Round(_maxhpd) - array[1] - num;
		if (num3 > 0.0)
		{
			if (Math.Round(num3 / array[1], 2) > 0.1)
			{
				int num4 = (int)(array[1] * 0.1);
				_penalty += (double)num4 * array2[1] * 2.0 + (num3 - (double)num4) * array2[1] * 3.0;
			}
			else
			{
				_penalty += num3 * array2[1] * 2.0;
			}
		}
		else
		{
			num3 = 0.0;
		}
		double num5 = Math.Round(_maxhpd) - array[1] - num - num3;
		if (num5 > 0.0)
		{
			if (Math.Round(num5 / array[2], 2) > 0.1)
			{
				int num6 = (int)(array[2] * 0.1);
				_penalty += (double)num6 * array2[2] * 2.0 + (num5 - (double)num6) * array2[2] * 3.0;
			}
			else
			{
				_penalty += num5 * array2[2] * 2.0;
			}
		}
		else
		{
			num5 = 0.0;
		}
		double num7 = Math.Round(_maxopd) - array[2] - num - num3 - num5;
		if (num7 > 0.0)
		{
			if (Math.Round(num7 / array[3], 2) > 0.1)
			{
				int num8 = (int)(array[3] * 0.1);
				_penalty += (double)num8 * array2[3] * 2.0 + (num7 - (double)num8) * array2[3] * 3.0;
			}
			else
			{
				_penalty += num7 * array2[3] * 2.0;
			}
		}
	}

	internal string GetDetailLog()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("\"hidType1_0_0\": {0},", _brcc);
		stringBuilder.AppendFormat("\"hidType1_1_0\": {0},", Math.Round(_maxccd));
		stringBuilder.AppendFormat("\"hidType1_1_1\": {0},", Math.Round(_maxhpd));
		stringBuilder.AppendFormat("\"hidType1_1_2\": {0},", Math.Round(_maxstd));
		stringBuilder.AppendFormat("\"hidType1_1_3\": {0},", Math.Round(_maxopd));
		stringBuilder.AppendFormat("\"hidType1_2_0\": {0},", _pkwh);
		stringBuilder.AppendFormat("\"hidType1_2_1\": {0},", _hpkwh);
		stringBuilder.AppendFormat("\"hidType1_2_2\": {0},", _sthpkwh);
		stringBuilder.AppendFormat("\"hidType1_2_3\": {0},", _opkwh);
		stringBuilder.AppendFormat("\"hidType1_3\": {0},", Math.Round(_pft * 100.0));
		stringBuilder.AppendFormat("\"hidType2_0\": {0},", _bfee);
		stringBuilder.AppendFormat("\"hidType2_1\": {0},", Math.Round(_mcfee, 1));
		double num = 0.0;
		if (_bfee.HasValue)
		{
			num += _bfee.Value;
		}
		num += Math.Round(_mcfee, 1);
		int num2 = (int)(_pfstd - ((_pft > _pffreepct) ? _pffreepct : _pft) * 100.0);
		double num3 = ((num2 >= 0) ? _pfhpct : _pflpct);
		double num4 = Math.Round((double)num2 * num3 * num, 1);
		stringBuilder.AppendFormat("\"hidType2_2\": {0},", num4);
		stringBuilder.AppendFormat("\"hidType2_3\": {0},", Math.Round(_penalty, 1));
		num += Math.Round(_penalty, 1);
		stringBuilder.AppendFormat("\"hidType2_4\": {0},", 0.0);
		num += num4;
		double num5 = Math.Round(num / 1.05, 1);
		stringBuilder.AppendFormat("\"hidType2_5\": {0},", num5);
		stringBuilder.AppendFormat("\"hidType2_6\": {0},", Math.Round(num - num5, 1));
		stringBuilder.AppendFormat("\"hidType2_7\": {0}", Math.Round(num, 1));
		return "{" + stringBuilder.ToString() + "}";
	}

	internal void SetPFt(string pft)
	{
		_pft = Convert.ToDouble((pft == "") ? "0" : pft);
	}

	internal void GetMonthlyPFt(string kid, string eid, string tid, DateTime time)
	{
		if (tid.Trim() == "")
		{
			_pft = 0.0;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = "yyyy-MM-dd HH:mm:ss";
		stringBuilder.AppendFormat("SELECT result FROM DIAE_vwdata{0} ", _TBLTYPES_[3]);
		stringBuilder.AppendFormat(" WHERE tid={0} AND ts='{1}'", tid, time.ToString(text));
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		bool flag = 1 == dataTable.Rows.Count && dataTable.Rows[0]["result"].ToString().Trim().Length > 0;
		_pft = (flag ? double.Parse(dataTable.Rows[0]["result"].ToString()) : 0.0);
	}

	internal double GetMaxDemand(string tid, DateTime stime, DateTime etime)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "yyyy-MM-dd HH:mm:ss";
		stringBuilder.AppendFormat("SELECT MAX(result) AS val FROM DIAE_vwdata_h WHERE tid='{0}'", tid);
		stringBuilder.AppendFormat(" AND ts BETWEEN '{0}' AND '{1}'", stime.ToString(text), etime.ToString(text));
		DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
		if (1 != dataTable.Rows.Count || dataTable.Rows[0]["val"].ToString().Trim().Length <= 0)
		{
			return 0.0;
		}
		return double.Parse(dataTable.Rows[0]["val"].ToString());
	}
}
