using System;
using System.Diagnostics;
using System.IO;

public sealed class DiaDbgUtil
{
	private static readonly DiaDbgUtil _instance_ = new DiaDbgUtil();

	private static string _date_;

	private static string _path_;

	private static DiaTraceListener _listener_;

	public static DiaDbgUtil Instance
	{
		get
		{
			try
			{
				return _instance_;
			}
			catch (Exception)
			{
				return null;
			}
		}
	}

	private DiaDbgUtil()
	{
		_path_ = DiaAppConfMgr.Logpath;
		if (_path_.Trim().Length == 0)
		{
			_path_ = Directory.GetCurrentDirectory();
		}
		_path_ = Path.Combine(_path_, "DEBUGS");
		if (!Directory.Exists(_path_))
		{
			Directory.CreateDirectory(_path_);
		}
		_date_ = DateTime.Today.ToString("yyyyMMdd");
		_listener_ = new DiaTraceListener();
		_SetLogName(_date_);
		Trace.Listeners.Add(_listener_);
	}

	public static void ASRT(bool condition, string msg = "")
	{
		string text = DateTime.Today.ToString("yyyyMMdd");
		if (!_date_.Equals(text))
		{
			_SetLogName(text);
		}
		_listener_.SetMode(bHandle: true);
		_listener_.SetMode(bHandle: false);
	}

	public static bool ASRT_CONTINUE(bool condition, string msg = "")
	{
		string text = DateTime.Today.ToString("yyyyMMdd");
		if (!_date_.Equals(text))
		{
			_SetLogName(text);
		}
		_listener_.SetMode(bHandle: true);
		_listener_.SetMode(bHandle: false);
		return !condition;
	}

	public static bool ASRT_BREAK(bool condition, string msg = "")
	{
		string text = DateTime.Today.ToString("yyyyMMdd");
		if (!_date_.Equals(text))
		{
			_SetLogName(text);
		}
		_listener_.SetMode(bHandle: true);
		_listener_.SetMode(bHandle: false);
		return !condition;
	}

	public static bool ASRT_RETURN(bool condition, string msg = "")
	{
		string text = DateTime.Today.ToString("yyyyMMdd");
		if (!_date_.Equals(text))
		{
			_SetLogName(text);
		}
		_listener_.SetMode(bHandle: true);
		_listener_.SetMode(bHandle: false);
		return !condition;
	}

	private static void _SetLogName(string date)
	{
		try
		{
			if (_listener_ != null)
			{
				_date_ = date;
				string path = $"DIA_Assert_{_date_}.log";
				_listener_.LogFileName = Path.Combine(_path_, path);
			}
		}
		catch (Exception innerException)
		{
			throw new Exception("Error in _SetLogName()", innerException);
		}
	}
}
