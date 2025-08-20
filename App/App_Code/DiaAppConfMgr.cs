using System;
using System.Diagnostics;

public sealed class DiaAppConfMgr
{
	private static readonly DiaAppConfMgr _instance_ = new DiaAppConfMgr();

	private static int _TIMEOUT_ = 60000;

	private static string _LOGPATH_;

	private static string _WEBVER_;

	private static string _DIAEVER_;

	public static DiaAppConfMgr Instance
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

	public static int Timeout => _TIMEOUT_;

	public static string Webversion => _WEBVER_;

	public static string DIAEnergieVersion => _DIAEVER_;

	public static string Logpath => _LOGPATH_;

	public DiaAppConfMgr()
	{
		_SetDefaultTimeout();
		_SetDefaultLogPath();
		_SetDefaultWebVer();
		_SetDefaultDIAEVer();
	}

	private void _SetDefaultTimeout()
	{
		string pError = "";
		string webConfigSetting = DataHandlerCommon.GetWebConfigSetting("CmdTimeOut", out pError);
		if (pError.Trim().Length > 0)
		{
			_DoExceptionHandling(pError.Trim());
		}
		if (webConfigSetting.Length > 0)
		{
			_TIMEOUT_ = Convert.ToInt32(webConfigSetting);
		}
	}

	private void _SetDefaultWebVer()
	{
		string pError = "";
		string webConfigSetting = DataHandlerCommon.GetWebConfigSetting("WebVersion", out pError);
		if (pError.Trim().Length > 0)
		{
			_DoExceptionHandling(pError.Trim());
		}
		_WEBVER_ = ((webConfigSetting.Length <= 0 || !(webConfigSetting != "XXXX")) ? "Test" : webConfigSetting);
	}

	private void _SetDefaultDIAEVer()
	{
		string pError = "";
		string webConfigSetting = DataHandlerCommon.GetWebConfigSetting("DIAEnergieVersion", out pError);
		if (pError.Trim().Length > 0)
		{
			_DoExceptionHandling(pError.Trim());
		}
		_DIAEVER_ = ((webConfigSetting.Length <= 0 || !(webConfigSetting != "XXXX")) ? "Test" : webConfigSetting);
	}

	private void _SetDefaultLogPath()
	{
		string pError = "";
		string webConfigSetting = DataHandlerCommon.GetWebConfigSetting("LogPath", out pError);
		if (pError.Trim().Length > 0)
		{
			_LOGPATH_ = "C:\\ICS_Main\\log\\";
			_DoExceptionHandling(pError.Trim());
		}
		_LOGPATH_ = ((webConfigSetting.Length > 0) ? webConfigSetting : "C:\\ICS_Main\\log\\");
	}

	private void _DoExceptionHandling(string msg)
	{
		StackFrame stackFrame = new StackFrame(1);
		throw new Exception($"Error in {stackFrame.GetMethod()}: {msg}");
	}
}
