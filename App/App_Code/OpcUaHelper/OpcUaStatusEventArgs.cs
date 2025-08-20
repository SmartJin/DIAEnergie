using System;

namespace OpcUaHelper;

public class OpcUaStatusEventArgs
{
	public bool Error { get; set; }

	public DateTime Time { get; set; }

	public string Text { get; set; }

	public override string ToString()
	{
		if (!Error)
		{
			return "[正常]" + Time.ToString("  yyyy-MM-dd HH:mm:ss  ") + Text;
		}
		return "[异常]";
	}
}
