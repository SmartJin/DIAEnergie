using System.Collections.Generic;

namespace Lib.Domain.MultiModels;

public class ChartDownloadMultiModel
{
	public string lang { get; set; }

	public string image { get; set; }

	public string[] datetimes { get; set; }

	public List<ChartSeriesMultiModel> datas { get; set; }

	public string fileName { get; set; }
}
