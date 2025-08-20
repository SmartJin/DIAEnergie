using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using DiaConst;

namespace DiaBespokeException;

public class DiaException : Exception
{
	private readonly string _className = typeof(DiaException).Name;

	private const string DefaultExpMessage = "[DiaException] It seems something went wrong...";

	protected string CustomizedExMessage { get; set; }

	public DiaException()
		: base("[DiaException] It seems something went wrong...")
	{
		Common.writeLog(_className, "[DiaException] It seems something went wrong...");
	}

	public DiaException(string sql, SqlException ex)
		: base(sql, ex)
	{
	}

	public DiaException(string sql, OleDbException ex)
		: base(sql, ex)
	{
	}

	public DiaException(string expTranslationFileName, string msgTemplateCode, ICollection<string> paraList)
	{
		string text = DataHandlerDBCommon._GetPMTValue("Lang", DaoConst.KidValue);
		int result;
		string text2 = DataHandlerCommon._GetXMLNode(expTranslationFileName, msgTemplateCode, int.TryParse(text, out result) ? new DiaAM().GetLang(result) : text);
		CustomizedExMessage = "[DiaException] It seems something went wrong...";
		if (string.IsNullOrEmpty(text2) || paraList == null)
		{
			return;
		}
		int num = Regex.Matches(text2, "(?<!\\{)\\{([0-9]+).*?\\}(?!})").Cast<Match>().Max((Match m) => int.Parse(m.Groups[1].Value)) + 1;
		if (num == paraList.Count)
		{
			string[] array = paraList.ToArray();
			for (int num2 = 0; num2 < num; num2++)
			{
				text2 = text2.Replace("{" + $"{num2}" + "}", array[num2]);
			}
			CustomizedExMessage = text2;
			Common.writeLog(_className, CustomizedExMessage);
		}
	}

	public DiaException(string expTranslationFileName, string msgTemplateCode, ICollection<string> paraList, string clientLang)
	{
		string text = DataHandlerCommon._GetXMLNode(expTranslationFileName, msgTemplateCode, clientLang);
		CustomizedExMessage = "[DiaException] It seems something went wrong...";
		if (string.IsNullOrEmpty(text) || paraList == null)
		{
			return;
		}
		int num = Regex.Matches(text, "(?<!\\{)\\{([0-9]+).*?\\}(?!})").Cast<Match>().Max((Match m) => int.Parse(m.Groups[1].Value)) + 1;
		if (num == paraList.Count)
		{
			string[] array = paraList.ToArray();
			for (int num2 = 0; num2 < num; num2++)
			{
				text = text.Replace("{" + $"{num2}" + "}", array[num2]);
			}
			CustomizedExMessage = text;
			Common.writeLog(_className, CustomizedExMessage);
		}
	}

	public DiaException(string msg)
		: base(msg)
	{
		Common.writeLog(_className, msg);
	}

	public DiaException(string msg, Exception inner)
		: base(msg, inner)
	{
		Common.writeLog(_className, inner.ToString());
	}
}
