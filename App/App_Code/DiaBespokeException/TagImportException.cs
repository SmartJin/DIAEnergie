using System;
using System.Collections.Generic;

namespace DiaBespokeException;

public class TagImportException : DiaException
{
	public string ClientMessage;

	private const string ExceptMsgTemplateSrc = "ImportExportExp.xml";

	public TagImportException(string msgTemplateCode, ICollection<string> paraList)
		: base("ImportExportExp.xml", msgTemplateCode, paraList)
	{
		ClientMessage = base.CustomizedExMessage;
	}

	public TagImportException(string msgTemplateCode, ICollection<string> paraList, Exception inner)
		: base("ImportExportExp.xml", msgTemplateCode, paraList)
	{
		ClientMessage = base.CustomizedExMessage;
	}

	public TagImportException(string msg, Exception inner)
		: base(msg, inner)
	{
		ClientMessage = msg;
	}

	public TagImportException(string msg)
		: base(msg)
	{
		ClientMessage = msg;
	}

	public TagImportException(string sheetName, string givenMsg)
	{
		string clientMessage = $"[{sheetName}] - {givenMsg}";
		ClientMessage = clientMessage;
	}
}
