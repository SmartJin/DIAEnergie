using System.Collections.Generic;

namespace Lib.Domain.MapModels;

public class UIGrpGrid_Res<DIAE_udgroupMapModel>
{
	public int current { get; set; }

	public int rowCount { get; set; }

	public List<DIAE_udgroupMapModel> rows { get; set; }

	public int total { get; set; }
}
