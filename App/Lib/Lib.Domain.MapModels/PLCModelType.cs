using System.Collections.Generic;

namespace Lib.Domain.MapModels;

public class PLCModelType
{
	public string modelCategory { get; set; }

	public string modelType { get; set; }

	public List<string> modelList { get; set; }
}
