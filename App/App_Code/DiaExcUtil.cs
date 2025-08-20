using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using DiaBespokeException;

public class DiaExcUtil
{
	private static readonly DiaExcUtil _instance_ = new DiaExcUtil();

	private static int _LIMIT_ = 7;

	private static string _date_;

	private static string _path_;

	private static string _file_;

	private static string _ver_;

	public static DiaExcUtil Instance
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

	private DiaExcUtil()
	{
		_path_ = DiaAppConfMgr.Logpath;
		if (_path_.Trim().Length == 0)
		{
			_path_ = Directory.GetCurrentDirectory();
		}
		_path_ = Path.Combine(_path_, "EXCEPTIONS");
		if (!Directory.Exists(_path_))
		{
			Directory.CreateDirectory(_path_);
		}
		_date_ = DateTime.Today.ToString("yyyyMMdd");
		_file_ = Path.Combine(_path_, $"DIA_Exceptions_{_date_}.log");
		_ver_ = DiaAppConfMgr.Webversion;
		DiaXmlParser diaXmlParser = new DiaXmlParser("DIAEnergie.xml");
		if (!diaXmlParser.Valid)
		{
			return;
		}
		diaXmlParser.SetCategory("Debug/ExecUtil");
		foreach (XmlNode node in diaXmlParser.GetNodeList())
		{
			if (1 == node.Attributes.Count)
			{
				XmlAttribute xmlAttribute = node.Attributes[0];
				if (!("COUNT" != xmlAttribute.Name.ToUpper()) && int.TryParse(xmlAttribute.Value, out _LIMIT_))
				{
					break;
				}
			}
		}
	}

	public static void LogException(Exception ex, string src = "")
	{
		string text = DateTime.Today.ToString("yyyyMMdd");
		if (!_date_.Equals(text))
		{
			_date_ = text;
			_file_ = Path.Combine(_path_, $"DIA_Exceptions_{_date_}.log");
		}
		try
		{
			using FileStream stream = new FileStream(_file_, FileMode.Append);
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.WriteLine("**** {DIAEnergie EXCEPTION} ****");
			streamWriter.WriteLine($"[Web Version] {_ver_}");
			streamWriter.WriteLine("[Exception Description]");
			string arg = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			streamWriter.WriteLine("\t[{0}] {1}", arg, ex.GetType().ToString());
			if (src.Trim().Length != 0)
			{
				streamWriter.WriteLine("Source:\n\t{0}", src);
			}
			DiaException ex2 = ex as DiaException;
			bool flag = true;
			if (ex2 != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				Exception innerException = ex2.InnerException;
				if (typeof(SqlException) == innerException.GetType())
				{
					foreach (SqlError error in ((SqlException)innerException).Errors)
					{
						stringBuilder.Append(error.State + " ");
					}
				}
				else if (typeof(OleDbException) == innerException.GetType())
				{
					foreach (OleDbError error2 in ((OleDbException)innerException).Errors)
					{
						stringBuilder.Append(error2.SQLState + " ");
					}
				}
				else
				{
					flag = false;
					DiaDbgUtil.ASRT(condition: false);
				}
				streamWriter.WriteLine("Exception:\n\t{0}", flag ? ex2.InnerException.Message : "");
				streamWriter.WriteLine("Wrong SQL (State):\n\t{0} ({1})", ex2.Message, stringBuilder.ToString().Trim());
			}
			else
			{
				streamWriter.WriteLine("Exception:\n\t{0}", ex.Message);
			}
			if (ex is FileNotFoundException ex3)
			{
				streamWriter.WriteLine("\t({0})", ex3.FileName);
			}
			if (ex.Message.StartsWith("File does not exist"))
			{
				string arg2 = HttpContext.Current.Request.Url.ToString();
				streamWriter.WriteLine($"\t({arg2})");
			}
			if (ex.StackTrace != null)
			{
				List<string> list = new List<string>();
				string[] array = Regex.Split(ex.StackTrace, "\r\n");
				foreach (string item in array)
				{
					list.Add(item);
					if (list.Count >= _LIMIT_)
					{
						break;
					}
				}
				streamWriter.WriteLine("Stack Trace:");
				foreach (string item3 in list)
				{
					streamWriter.WriteLine(item3);
				}
			}
			if (ex.InnerException != null)
			{
				streamWriter.WriteLine("[InnerException]");
				streamWriter.WriteLine("Inner Exception Type:\n\t{0}", ex.InnerException.GetType().ToString());
				streamWriter.WriteLine("Inner Exception:\n\t{0}", ex.InnerException.Message);
				streamWriter.WriteLine("Inner Source:\n\t{0}", ex.InnerException.Source);
				if (ex.InnerException.StackTrace != null)
				{
					List<string> list2 = new List<string>();
					string[] array = Regex.Split(ex.InnerException.StackTrace, "\r\n");
					foreach (string item2 in array)
					{
						list2.Add(item2);
						if (list2.Count >= _LIMIT_)
						{
							break;
						}
					}
					streamWriter.WriteLine("Inner Stack Trace:");
					foreach (string item4 in list2)
					{
						streamWriter.WriteLine(item4);
					}
				}
			}
			streamWriter.WriteLine("");
		}
		catch (IOException innerException2)
		{
			string name = MethodBase.GetCurrentMethod().Name;
			throw new Exception($"IOException in [{name}]", innerException2);
		}
		catch (Exception innerException3)
		{
			string name2 = MethodBase.GetCurrentMethod().Name;
			throw new Exception($"Exception in [{name2}]", innerException3);
		}
	}

	public static void NotifySystemOps(Exception ex)
	{
	}
}
