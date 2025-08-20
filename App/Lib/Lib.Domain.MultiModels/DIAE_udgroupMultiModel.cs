using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_udgroupMultiModel
{
	public DIAE_udgroupMapModel DIAE_udgroupMap { get; set; }

	public IEnumerable<DIAE_udgroupdetailMapModel> DIAE_udgroupdetailMaps { get; set; }
}
