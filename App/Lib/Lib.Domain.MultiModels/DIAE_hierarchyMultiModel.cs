using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_hierarchyMultiModel
{
	public DIAE_hierarchyMapModel DIAE_hierarchyMap { get; set; }

	public IEnumerable<DIAE_ecchiermapMapModel> DIAE_ecchiermapMaps { get; set; }

	public IEnumerable<DIAE_hierarchyCarbonMapModel> DIAE_hierarchyCarbonMaps { get; set; }
}
