using System.Collections.Generic;

namespace Lib.Domain.ChartModels;

public class ChartTagHierModel
{
	public string type { get; set; }

	public List<short> hiers { get; set; }
}
