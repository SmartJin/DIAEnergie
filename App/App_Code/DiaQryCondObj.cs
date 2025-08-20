using System;
using System.Collections.Generic;

public class DiaQryCondObj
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

	private List<string> _klist;

	private List<string> _tplist;

	private List<string> _eqlist;

	private List<string> _taglist;

	private List<string> _nmlist;

	private List<string> _dislist;

	private List<int> _ecclist;

	private List<int> _faclist;

	private DateTime _start;

	private DateTime _end;

	private string _dtype = string.Empty;

	private bool _bHead;

	private bool _bBody;

	private bool _bTail;

	private int _arrlen;

	private int _pre1;

	private int _pre2;

	private int _cur;

	private List<int> _shiftlist;

	private List<int> _pre1s;

	private List<int> _pre2s;

	private List<int> _curs;

	public List<string> KidList => _klist;

	public List<string> TypeList => _tplist;

	public List<string> EqList => _eqlist;

	public List<string> TagList => _taglist;

	public List<string> NameList => _nmlist;

	public List<string> DispList => _dislist;

	public List<int> EccList => _ecclist;

	public List<int> FacList => _faclist;

	public string Dtype => _dtype;

	public DateTime StartTime => _start;

	public DateTime EndTime => _end;

	public int DataLength => _arrlen;

	public int HeadTblIdx => _pre1;

	public int BodyTblIdx => _cur;

	public int TailTblIdx => _pre2;

	public bool HasHeadData => _bHead;

	public bool HasBodyData => _bBody;

	public bool HasTailData => _bTail;

	public List<int> HeadTblIdxs => _pre1s;

	public List<int> BodyTblIdxs => _curs;

	public List<int> TailTblIdxs => _pre2s;

	public bool Valid
	{
		get
		{
			if (_klist.Count != _tplist.Count || _tplist.Count != _eqlist.Count || _eqlist.Count != _taglist.Count || _taglist.Count != _nmlist.Count || _dtype.Trim().Length <= 0)
			{
				return false;
			}
			_SetCondition();
			return true;
		}
	}

	public bool _Valid
	{
		get
		{
			if (_klist.Count != _tplist.Count || _tplist.Count != _eqlist.Count || _eqlist.Count != _taglist.Count || _taglist.Count != _nmlist.Count || _dtype.Trim().Length <= 0)
			{
				return false;
			}
			_SetCondition_();
			return true;
		}
	}

	public DiaQryCondObj()
	{
		_Init();
	}

	public DiaQryCondObj(DateTime start, DateTime end, string dtype)
	{
		_Init();
		_start = start;
		_end = end;
		_dtype = dtype.ToUpper();
	}

	private void _Init()
	{
		_klist = new List<string>();
		_tplist = new List<string>();
		_eqlist = new List<string>();
		_taglist = new List<string>();
		_nmlist = new List<string>();
		_dislist = new List<string>();
		_ecclist = new List<int>();
		_shiftlist = new List<int>();
		_pre1s = new List<int>();
		_pre2s = new List<int>();
		_curs = new List<int>();
		_faclist = new List<int>();
	}

	public void AddKid(string kid)
	{
		_klist.Add(kid);
	}

	public void AddType(string type)
	{
		_tplist.Add(type);
	}

	public void AddEq(string eq)
	{
		_eqlist.Add(eq);
	}

	public void AddTag(string tag)
	{
		_taglist.Add(tag);
	}

	public void AddName(string name)
	{
		_nmlist.Add(name);
	}

	public void AddDisplay(string disp)
	{
		_dislist.Add(disp);
	}

	public void AddEcc(int ecc)
	{
		_ecclist.Add(ecc);
	}

	public void AddShift(int sht)
	{
		_shiftlist.Add(sht);
	}

	public void AddFac(int fac)
	{
		_faclist.Add(fac);
	}

	public void SetTime(DateTime start, DateTime end)
	{
		_start = start;
		_end = end;
	}

	public void SetDataType(string dtype)
	{
		_dtype = dtype.ToUpper();
	}

	private void _SetCondition_()
	{
		_SetCondition();
		if (_shiftlist.Count <= 0)
		{
			return;
		}
		_pre1s.Clear();
		_pre2s.Clear();
		_curs.Clear();
		for (int i = 0; i < _shiftlist.Count; i++)
		{
			switch (_dtype)
			{
			case "MT":
			{
				int saveDataItvl = DiaCommUtil.GetSaveDataItvl();
				int num2 = (int)((_end - _start).TotalSeconds / (double)saveDataItvl);
				_arrlen = num2 + 1;
				_cur = 1;
				_bBody = true;
				break;
			}
			case "BD":
			{
				int daysBtwnDate3 = DiaCommUtil.GetDaysBtwnDate(_start, _end);
				if (!DiaDbgUtil.ASRT_RETURN(daysBtwnDate3 >= 0))
				{
					_arrlen = daysBtwnDate3;
					_bHead = false;
					_bBody = true;
					_bTail = false;
					break;
				}
				return;
			}
			case "D":
			{
				int daysBtwnDate2 = DiaCommUtil.GetDaysBtwnDate(_start, _end);
				if (!DiaDbgUtil.ASRT_RETURN(daysBtwnDate2 >= 0))
				{
					_arrlen = ((daysBtwnDate2 == 0) ? 1 : daysBtwnDate2);
					_pre1 = ((_shiftlist[i] == 3) ? 3 : 2);
					_pre2 = ((_shiftlist[i] == 3) ? 3 : 2);
					_cur = 3;
					_bHead = true;
					_bBody = daysBtwnDate2 >= 2;
					_bTail = daysBtwnDate2 >= 1;
					break;
				}
				return;
			}
			case "HR":
			{
				int hoursBtwnDate = DiaCommUtil.GetHoursBtwnDate(_start, _end);
				if (!DiaDbgUtil.ASRT_RETURN(hoursBtwnDate >= 0))
				{
					_arrlen = ((hoursBtwnDate == 0) ? 1 : hoursBtwnDate);
					_pre1 = 1;
					_pre2 = 1;
					_cur = 2;
					_bHead = true;
					_bBody = hoursBtwnDate >= 2;
					_bTail = hoursBtwnDate >= 1;
					break;
				}
				return;
			}
			case "H":
				_arrlen = (int)(_end - _start).TotalHours + 1;
				_arrlen *= 2;
				_bBody = true;
				break;
			case "M":
			{
				int monthsBtwnDate = DiaCommUtil.GetMonthsBtwnDate(_start, _end);
				if (!DiaDbgUtil.ASRT_RETURN(monthsBtwnDate >= 0))
				{
					_arrlen = ((monthsBtwnDate == 0) ? 1 : monthsBtwnDate);
					_pre1 = 3;
					_pre2 = 3;
					_cur = 5;
					_bHead = true;
					_bBody = monthsBtwnDate >= 2;
					_bTail = monthsBtwnDate >= 1;
					break;
				}
				return;
			}
			case "Y":
			{
				int num = _end.AddSeconds(1.0).Year - _start.Year;
				if (!DiaDbgUtil.ASRT_RETURN(num >= 0))
				{
					_arrlen = ((num == 0) ? 1 : (num + 1));
					_pre1 = 3;
					_pre2 = 3;
					_cur = 5;
					_bHead = true;
					_bBody = num >= 2;
					_bTail = num >= 1;
					break;
				}
				return;
			}
			case "Q":
			{
				int qtrsBtwnDate = DiaCommUtil.GetQtrsBtwnDate(_start, _end);
				if (!DiaDbgUtil.ASRT_RETURN(qtrsBtwnDate >= 0))
				{
					_arrlen = ((qtrsBtwnDate == 0) ? 1 : qtrsBtwnDate);
					_pre1 = 3;
					_pre2 = 3;
					_cur = 5;
					_bHead = true;
					_bBody = qtrsBtwnDate >= 2;
					_bTail = qtrsBtwnDate >= 1;
					break;
				}
				return;
			}
			default:
				DiaDbgUtil.ASRT(condition: false);
				break;
			case "W":
			{
				int weeksBtwnDate = DiaCommUtil.GetWeeksBtwnDate(_start, _end);
				if (!DiaDbgUtil.ASRT_RETURN(weeksBtwnDate >= 0))
				{
					int daysBtwnDate = DiaCommUtil.GetDaysBtwnDate(_start, _end);
					if (!DiaDbgUtil.ASRT_RETURN(daysBtwnDate >= 0))
					{
						_arrlen = ((weeksBtwnDate == 0) ? 1 : weeksBtwnDate);
						_pre1 = ((_shiftlist[i] == 3) ? 4 : 2);
						_pre2 = ((_shiftlist[i] == 3) ? 4 : 2);
						_cur = 4;
						_bHead = true;
						_bBody = daysBtwnDate >= 2;
						_bTail = daysBtwnDate >= 1;
						break;
					}
					return;
				}
				return;
			}
			}
			_pre1s.Add(_pre1);
			_pre2s.Add(_pre2);
			_curs.Add(_cur);
		}
	}

	private void _SetCondition()
	{
		switch (_dtype)
		{
		case "MT":
		{
			int saveDataItvl = DiaCommUtil.GetSaveDataItvl();
			int num = (int)((_end - _start).TotalSeconds / (double)saveDataItvl);
			_arrlen = num + 1;
			_cur = 1;
			_bBody = true;
			break;
		}
		case "BD":
		{
			int daysBtwnDate = DiaCommUtil.GetDaysBtwnDate(_start, _end);
			if (!DiaDbgUtil.ASRT_RETURN(daysBtwnDate >= 0))
			{
				_arrlen = daysBtwnDate;
				_bHead = false;
				_bBody = true;
				_bTail = false;
			}
			break;
		}
		case "D":
		{
			int daysBtwnDate2 = DiaCommUtil.GetDaysBtwnDate(_start, _end);
			if (!DiaDbgUtil.ASRT_RETURN(daysBtwnDate2 >= 0))
			{
				_arrlen = ((daysBtwnDate2 == 0) ? 1 : daysBtwnDate2);
				_pre1 = 2;
				_pre2 = 2;
				_cur = 3;
				_bHead = true;
				_bBody = daysBtwnDate2 >= 2;
				_bTail = daysBtwnDate2 >= 1;
			}
			break;
		}
		case "HR":
		{
			int hoursBtwnDate = DiaCommUtil.GetHoursBtwnDate(_start, _end);
			if (!DiaDbgUtil.ASRT_RETURN(hoursBtwnDate >= 0))
			{
				_arrlen = ((hoursBtwnDate == 0) ? 1 : hoursBtwnDate);
				_pre1 = 1;
				_pre2 = 1;
				_cur = 2;
				_bHead = true;
				_bBody = hoursBtwnDate >= 2;
				_bTail = hoursBtwnDate >= 1;
			}
			break;
		}
		case "H":
			_arrlen = (int)(_end - _start).TotalHours + 1;
			_arrlen *= 2;
			_bBody = true;
			break;
		case "M":
		{
			int monthsBtwnDate = DiaCommUtil.GetMonthsBtwnDate(_start, _end);
			if (!DiaDbgUtil.ASRT_RETURN(monthsBtwnDate >= 0))
			{
				_arrlen = ((monthsBtwnDate == 0) ? 1 : monthsBtwnDate);
				_pre1 = 3;
				_pre2 = 3;
				_cur = 5;
				_bHead = true;
				_bBody = monthsBtwnDate >= 2;
				_bTail = monthsBtwnDate >= 1;
			}
			break;
		}
		case "Y":
		{
			int num2 = _end.AddSeconds(1.0).Year - _start.Year;
			if (!DiaDbgUtil.ASRT_RETURN(num2 >= 0))
			{
				_arrlen = ((num2 == 0) ? 1 : (num2 + 1));
				_pre1 = 3;
				_pre2 = 3;
				_cur = 5;
				_bHead = true;
				_bBody = num2 >= 2;
				_bTail = num2 >= 1;
			}
			break;
		}
		case "Q":
		{
			int qtrsBtwnDate = DiaCommUtil.GetQtrsBtwnDate(_start, _end);
			if (!DiaDbgUtil.ASRT_RETURN(qtrsBtwnDate >= 0))
			{
				_arrlen = ((qtrsBtwnDate == 0) ? 1 : qtrsBtwnDate);
				_pre1 = 3;
				_pre2 = 3;
				_cur = 5;
				_bHead = true;
				_bBody = qtrsBtwnDate >= 2;
				_bTail = qtrsBtwnDate >= 1;
			}
			break;
		}
		default:
			DiaDbgUtil.ASRT(condition: false);
			break;
		case "W":
		{
			int weeksBtwnDate = DiaCommUtil.GetWeeksBtwnDate(_start, _end);
			if (!DiaDbgUtil.ASRT_RETURN(weeksBtwnDate >= 0))
			{
				_arrlen = ((weeksBtwnDate == 0) ? 1 : weeksBtwnDate);
				_pre1 = 2;
				_pre2 = 2;
				_cur = 4;
				_bHead = true;
				_bBody = weeksBtwnDate >= 2;
				_bTail = weeksBtwnDate >= 1;
			}
			break;
		}
		}
	}
}
