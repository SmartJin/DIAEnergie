using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class ChartSeriesMultiModel
{
	public string seriesname { get; set; }

	public List<ChartSeriesMapModel> data { get; set; }
}
