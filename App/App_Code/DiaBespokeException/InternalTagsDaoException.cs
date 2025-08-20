using System;
using System.Collections.Generic;

namespace DiaBespokeException;

public class InternalTagsDaoException : DiaException
{
	public Dictionary<string, string> HelperParameterDict;

	public InternalTagsDaoException(string msg, Dictionary<string, string> helperParaDict = null)
		: base(msg)
	{
		if (helperParaDict == null)
		{
			helperParaDict = new Dictionary<string, string>();
		}
		HelperParameterDict = helperParaDict;
	}

	public InternalTagsDaoException(string msg, Exception inner)
		: base(msg, inner)
	{
	}
}
