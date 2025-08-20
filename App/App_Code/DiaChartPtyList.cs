using System.Collections.Generic;
using Newtonsoft.Json;

public class DiaChartPtyList
{
	[JsonProperty("chartinfo")]
	public List<DiaChartPtyObj> ChartInfo { get; set; }
}
