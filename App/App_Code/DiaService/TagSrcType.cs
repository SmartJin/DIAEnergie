using System;
using System.Collections.Generic;
using System.Linq;

namespace DiaService;

public class TagSrcType
{
	private readonly Dictionary<int, string> _srcDict = new Dictionary<int, string>
	{
		{ 0, "Device Tag" },
		{ 1, "Const" },
		{ 2, "Internal Tag" },
		{ 4, "Recursive Tag" },
		{ 10, "Factory Data" },
		{ 20, "Energy Loop" }
	};

	public int TypeCode { get; private set; }

	public string TypeDisp { get; private set; }

	public TagSrcType()
	{
	}

	public TagSrcType(string typeDisp)
	{
		TypeDisp = typeDisp;
		TypeCode = _srcDict.FirstOrDefault((KeyValuePair<int, string> x) => string.Compare(x.Value, typeDisp, StringComparison.OrdinalIgnoreCase) == 0).Key;
	}

	public TagSrcType(int typeCode)
	{
		_srcDict.TryGetValue(typeCode, out var value);
		TypeDisp = value;
		TypeCode = typeCode;
	}

	public Dictionary<int, string> GetTagSrcDict()
	{
		return _srcDict;
	}
}
