using System;
using System.Collections.Generic;

namespace DiaBespokeException;

public class CaleImportException : DiaException
{
	public string ClientMessage;

	private const string ExceptMsgTemplateSrc = "ImportExportExp.xml";

	public CaleImportException(string msgTemplateCode, ICollection<string> paraList, string clientLang)
		: base("ImportExportExp.xml", msgTemplateCode, paraList, clientLang)
	{
		ClientMessage = base.CustomizedExMessage;
	}

	public CaleImportException(string msgTemplateCode, ICollection<string> paraList, string clientLang, Exception inner)
		: base("ImportExportExp.xml", msgTemplateCode, paraList, clientLang)
	{
		ClientMessage = base.CustomizedExMessage;
	}

	public CaleImportException(string msg, Exception inner)
		: base(msg, inner)
	{
		ClientMessage = msg;
	}

	public CaleImportException(string msg)
		: base(msg)
	{
		ClientMessage = msg;
	}

	public CaleImportException(string sheetName, string givenMsg)
	{
		string clientMessage = $"[{sheetName}] - {givenMsg}";
		ClientMessage = clientMessage;
	}
}
