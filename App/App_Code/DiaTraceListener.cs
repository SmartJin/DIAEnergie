using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

internal class DiaTraceListener : DefaultTraceListener
{
	private int _LIMIT_ = 7;

	internal bool _bHandle;

	internal DiaTraceListener()
	{
		DiaXmlParser diaXmlParser = new DiaXmlParser("DIAEnergie.xml");
		if (!diaXmlParser.Valid)
		{
			return;
		}
		diaXmlParser.SetCategory("Debug/DbgUtil");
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

	internal void SetMode(bool bHandle)
	{
		_bHandle = bHandle;
	}

	public override void WriteLine(string msg)
	{
		if (!_bHandle)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("**** {DIAEnergie DEBUG ASSERTION} ****");
		stringBuilder.AppendLine("[Assert Description]");
		List<string> list = new List<string>();
		string[] array = Regex.Split(msg, "\r\n");
		bool flag = false;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Trim().Contains("Assert Long Message") && list.Count > 0)
			{
				flag = true;
			}
			if (!text.StartsWith("----") && text.Trim().Length != 0)
			{
				list.Add(text);
				if (list.Count >= _LIMIT_)
				{
					break;
				}
			}
		}
		stringBuilder.AppendFormat("\t[{0}] {1}\n", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), flag ? list[0] : "");
		if (flag)
		{
			list.RemoveAt(0);
		}
		stringBuilder.AppendLine("[Assert Stacktrace]");
		foreach (string item in list)
		{
			stringBuilder.AppendLine(item);
		}
		Write(stringBuilder.ToString() + "\n");
	}
}
