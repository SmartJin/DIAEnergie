using System.Collections.Generic;

namespace Lib.Domain.ChartModels;

public class UITextRankRes<UITextRankMapModel>
{
	public int current { get; set; }

	public int rowCount { get; set; }

	public List<UITextRankMapModel> rows { get; set; }

	public int total { get; set; }
}
