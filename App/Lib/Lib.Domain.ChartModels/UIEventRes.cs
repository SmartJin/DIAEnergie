using System.Collections.Generic;

namespace Lib.Domain.ChartModels;

public class UIEventRes<DIAE_slogMapModel>
{
	public int current { get; set; }

	public int rowCount { get; set; }

	public List<DIAE_slogMapModel> rows { get; set; }

	public int total { get; set; }
}
