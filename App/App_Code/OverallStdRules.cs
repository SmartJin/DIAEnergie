using System.Collections.Generic;

public class OverallStdRules
{
	public virtual List<string> GetItlTagsTypeColl()
	{
		return new List<string>(new string[3] { "SCRIPT", "DEMAND", "WEATHER" });
	}

	public virtual List<string> GetPwrConsRelUnitColl()
	{
		return new List<string>(new string[4] { "WH-Relative", "kWH-Relative", "MWH-Relative", "GWH-Relative" });
	}
}
