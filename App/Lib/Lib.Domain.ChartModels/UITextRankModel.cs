using System.Collections.Generic;

namespace Lib.Domain.ChartModels;

public class UITextRankModel
{
	public string lang { get; set; }

	public IEnumerable<UITextRankDetailModel> details { get; set; }
}
