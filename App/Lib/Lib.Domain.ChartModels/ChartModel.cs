namespace Lib.Domain.ChartModels;

public class ChartModel
{
	public string SeriesName { get; set; }

	public decimal SeriesValue { get; set; }

	public short SeriesStatus { get; set; }

	public short DataSt { get; set; }

	public string DataVal { get; set; }

	public int DataSc { get; set; }

	public string DataClr { get; set; }

	public decimal? TextValue { get; set; }
}
