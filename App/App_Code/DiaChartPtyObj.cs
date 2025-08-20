using Newtonsoft.Json;

public class DiaChartPtyObj
{
	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("data")]
	public string[] Data { get; set; }

	[JsonProperty("title")]
	public string Title { get; set; }

	[JsonProperty("un")]
	public string Un { get; set; }

	[JsonProperty("min")]
	public double Min { get; set; }

	[JsonProperty("max")]
	public double Max { get; set; }

	[JsonProperty("total")]
	public double Total { get; set; }

	[JsonProperty("color")]
	public string Color { get; set; }

	[JsonProperty("dashstyle")]
	public int DashStyle { get; set; }

	[JsonProperty("charttypes")]
	public int ChartType { get; set; }

	[JsonProperty("threshold")]
	public int Threshold { get; set; }

	[JsonProperty("negativecolor")]
	public string NegativeColor { get; set; }

	[JsonProperty("marker")]
	public string Marker { get; set; }

	[JsonProperty("currency")]
	public string Currency { get; set; }

	[JsonProperty("detail")]
	public string[] Detail { get; set; }
}
