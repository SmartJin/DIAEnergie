using System.Collections.Generic;

namespace Lib.Domain.ChartModels;

public class UIEventModel
{
	public string lang { get; set; }

	public IEnumerable<UIEventDetailModel> details { get; set; }
}
