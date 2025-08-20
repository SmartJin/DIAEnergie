using System.Collections.Generic;

namespace Lib.Domain.MapModels;

public class resultModel
{
	public string tagType { get; set; }

	public List<string> alarms { get; set; }

	public short hier_id { get; set; }
}
