using System.Collections.Generic;

namespace DiaService;

public class ScanType
{
	private readonly Dictionary<int, string> _scanTypeDict = new Dictionary<int, string>
	{
		{ 0, "Real Time" },
		{ 1, "Min" },
		{ 2, "Hour" },
		{ 3, "Day" },
		{ 4, "Week" },
		{ 5, "Month" },
		{ 6, "Year" }
	};

	public int TypeCode { get; private set; }

	public string TypeDisp { get; private set; }

	public bool IsAcc { get; private set; }

	public ScanType()
	{
	}

	public ScanType(int typeCode)
	{
		int typeCode2 = typeCode % 10;
		TypeCode = typeCode2;
		_scanTypeDict.TryGetValue(TypeCode, out var value);
		TypeDisp = value;
		IsAcc = typeCode > 10;
	}

	public Dictionary<int, string> GetScanTypeDict()
	{
		return _scanTypeDict;
	}
}
